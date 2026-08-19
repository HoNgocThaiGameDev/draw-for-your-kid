using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEditor;
using System.Collections.Generic;
using NebulaSoft.DrawingAndColoring.Logic;

/// <summary>
/// Editor tool to create Shape prefabs for Drawing & Coloring mode.
/// Menu: Tools > Drawing & Coloring > Create Shape From Image
/// </summary>
public class ShapeCreatorEditor : EditorWindow
{
    private Sprite mainSprite;        // The outline image for the shape
    private Texture2D partsTexture;   // Optional: sprite sheet for fill parts
    private string shapeName = "";
    private bool addToShapesManager = true;
    private Vector2 scrollPos;

    // Paths
    private const string PREFABS_PATH = "Assets/DrawForYourKid/Prefabs/Characters/";
    private const string SHAPES_MANAGER_PREFAB_PATH = "Assets/DrawForYourKid/Prefabs/ShapesManager.prefab";

    [MenuItem("Tools/Drawing & Coloring/Create Shape From Image")]
    public static void ShowWindow()
    {
        var window = GetWindow<ShapeCreatorEditor>("Shape Creator");
        window.minSize = new Vector2(400, 350);
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        EditorGUILayout.LabelField("Create New Shape Prefab", EditorStyles.boldLabel);
        EditorGUILayout.Space(10);

        // Shape Name
        shapeName = EditorGUILayout.TextField("Shape Name", shapeName);
        EditorGUILayout.Space(5);

        // Main Sprite (outline image)
        EditorGUILayout.LabelField("Main Image (Outline Sprite)", EditorStyles.miniLabel);
        mainSprite = (Sprite)EditorGUILayout.ObjectField("Sprite", mainSprite, typeof(Sprite), false);
        EditorGUILayout.Space(5);

        // Auto-fill name from sprite
        if (mainSprite != null && string.IsNullOrEmpty(shapeName))
        {
            shapeName = mainSprite.name;
        }

        // Parts texture (optional)
        EditorGUILayout.LabelField("Parts Sprite Sheet (Optional - for Fill feature)", EditorStyles.miniLabel);
        partsTexture = (Texture2D)EditorGUILayout.ObjectField("Parts Texture", partsTexture, typeof(Texture2D), false);
        EditorGUILayout.Space(5);

        // Option to add to ShapesManager
        addToShapesManager = EditorGUILayout.Toggle("Add to ShapesManager", addToShapesManager);

        EditorGUILayout.Space(20);

        // Validation
        bool canCreate = mainSprite != null && !string.IsNullOrEmpty(shapeName);

        EditorGUI.BeginDisabledGroup(!canCreate);
        if (GUILayout.Button("Create Shape Prefab", GUILayout.Height(40)))
        {
            CreateShapePrefab();
        }
        EditorGUI.EndDisabledGroup();

        if (!canCreate)
        {
            EditorGUILayout.HelpBox("Please provide a Shape Name and Main Sprite to create a prefab.", MessageType.Info);
        }

        EditorGUILayout.Space(20);
        EditorGUILayout.LabelField("Instructions", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "1. Set the Shape Name (e.g., 'Dog')\n" +
            "2. Drag main outline image to 'Sprite' field\n" +
            "3. (Optional) Drag parts sprite sheet to 'Parts Texture' field\n" +
            "4. Click 'Create Shape Prefab'\n" +
            "5. The prefab will be created in Prefabs/Characters/\n" +
            "6. If 'Add to ShapesManager' is checked, it will be automatically added",
            MessageType.None);

        EditorGUILayout.EndScrollView();
    }

    private void CreateShapePrefab()
    {
        // Check if prefab already exists
        string prefabPath = PREFABS_PATH + shapeName + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
        {
            if (!EditorUtility.DisplayDialog("Prefab Exists",
                $"A prefab named '{shapeName}' already exists. Do you want to overwrite it?",
                "Overwrite", "Cancel"))
            {
                return;
            }
        }

        // ==========================================
        // Create Root GameObject
        // ==========================================
        GameObject root = new GameObject(shapeName);

        // Add RectTransform
        RectTransform rootRect = root.AddComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(0.5f, 0.5f);
        rootRect.anchorMax = new Vector2(0.5f, 0.5f);
        rootRect.pivot = new Vector2(0.5f, 0.5f);
        rootRect.anchoredPosition = Vector2.zero;
        rootRect.sizeDelta = new Vector2(mainSprite.rect.width, mainSprite.rect.height);

        // Set Layer and Tag to match working assets (e.g., Zebra)
        int middleCameraLayer = LayerMask.NameToLayer("MiddleCamera");
        if (middleCameraLayer != -1)
        {
            root.layer = middleCameraLayer;
        }
        root.tag = "Untagged"; // Zebra root is Untagged

        // Add Image component with the main sprite
        Image image = root.AddComponent<Image>();
        image.sprite = mainSprite;
        image.preserveAspect = true;
        image.raycastTarget = true;

        // Add UIEvents component
        root.AddComponent<UIEvents>();

        // Add EventTrigger with 3 events
        EventTrigger eventTrigger = root.AddComponent<EventTrigger>();
        eventTrigger.triggers = new List<EventTrigger.Entry>();

        // Event 1: PointerExit -> UIEvents.ChangeCursorToArrow
        AddEventTriggerEntry(eventTrigger, EventTriggerType.PointerExit, "ChangeCursorToArrow");

        // Event 2: PointerDown -> UIEvents.OnDrawAreaClickDown + UIEvents.EnableGameManager
        AddEventTriggerEntry(eventTrigger, EventTriggerType.PointerDown, "OnDrawAreaClickDown", "EnableGameManager");

        // Event 3: PointerUp -> UIEvents.OnDrawAreaClickUp
        AddEventTriggerEntry(eventTrigger, EventTriggerType.PointerUp, "OnDrawAreaClickUp");

        // ==========================================
        // Create "Parts" child (for fill feature)
        // ==========================================
        if (partsTexture != null)
        {
            GameObject partsObj = new GameObject("Parts");
            if (middleCameraLayer != -1)
            {
                partsObj.layer = middleCameraLayer;
            }
            partsObj.transform.SetParent(root.transform, false);

            // Fetch the sprites from the parts texture
            string partsPath = AssetDatabase.GetAssetPath(partsTexture);
            Object[] allAssets = AssetDatabase.LoadAllAssetsAtPath(partsPath);
            List<Sprite> partSprites = new List<Sprite>();
            foreach (Object asset in allAssets)
            {
                if (asset is Sprite sprite)
                {
                    partSprites.Add(sprite);
                }
            }

            // Sort by name
            partSprites.Sort((a, b) => a.name.CompareTo(b.name));

            // Set natively sized rect for parent to ensure it matches the image pixels exactly
            image.SetNativeSize();

            // Zebra Pattern: Parts container uses scale (1, 1, 1) and children use raw pixel offsets.
            partsObj.transform.localScale = Vector3.one;

            // Calculate the absolute pivot of the main outline sprite in the texture
            float mainPivotX_abs = mainSprite.rect.x + mainSprite.pivot.x;
            float mainPivotY_abs = mainSprite.rect.y + mainSprite.pivot.y;
            float ppu = mainSprite.pixelsPerUnit;

            for (int i = 0; i < partSprites.Count; i++)
            {
                GameObject partObj = new GameObject("Part" + i);
                if (middleCameraLayer != -1)
                {
                    partObj.layer = middleCameraLayer;
                }
                partObj.tag = "CharacterPart";
                partObj.transform.SetParent(partsObj.transform, false);

                Sprite sprite = partSprites[i];

                // Calculate the original position of the sliced sprite
                float partPivotX_abs = sprite.rect.x + sprite.pivot.x;
                float partPivotY_abs = sprite.rect.y + sprite.pivot.y;

                // Offset relative to the main outline sprite's pivot
                float offsetX_pixels = partPivotX_abs - mainPivotX_abs;
                float offsetY_pixels = partPivotY_abs - mainPivotY_abs;

                // Zebra Pattern: Use raw pixel offsets relative to the main outline sprite's pivot.
                // Original assets use Z=0 for all parts, relying on PolygonCollider precision and draw order.
                partObj.transform.localPosition = new Vector3(offsetX_pixels, offsetY_pixels, 0f);
                partObj.transform.localScale = new Vector3(ppu, ppu, ppu);

                // Add SpriteRenderer
                SpriteRenderer sr = partObj.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = 0; // Set to 0 to match working assets; Z-depth handles prioritization
                sr.color = Color.white;

                // Add ShapePart
                partObj.AddComponent<ShapePart>();

                // Add PolygonCollider2D for accurate fill raycast detection
                partObj.AddComponent<PolygonCollider2D>();
            }
        }
        else 
        {
            // Even if no parts, it's safe to set native size for the outline
            image.SetNativeSize();
        }

        // ==========================================
        // Save as Prefab
        // ==========================================

        // Ensure directory exists
        if (!AssetDatabase.IsValidFolder("Assets/DrawForYourKid/Prefabs/Characters"))
        {
            AssetDatabase.CreateFolder("Assets/DrawForYourKid/Prefabs", "Characters");
        }

        // Save prefab
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);

        // Clean up the scene object
        DestroyImmediate(root);

        if (prefab != null)
        {
            Debug.Log($"[Shape Creator] Successfully created prefab: {prefabPath}");

            // Add to ShapesManager if requested
            if (addToShapesManager)
            {
                AddToShapesManager(prefab);
            }

            // Highlight the created prefab in Project window
            EditorGUIUtility.PingObject(prefab);
            Selection.activeObject = prefab;

            EditorUtility.DisplayDialog("Success",
                $"Shape prefab '{shapeName}' has been created!\n\n" +
                (addToShapesManager ? "It has been added to ShapesManager.\n" : "") +
                $"Location: {prefabPath}",
                "OK");

            // Reset fields
            shapeName = "";
            mainSprite = null;
            partsTexture = null;
        }
        else
        {
            EditorUtility.DisplayDialog("Error", "Failed to create prefab.", "OK");
        }
    }

    private void AddToShapesManager(GameObject shapePrefab)
    {
        // Load the ShapesManager prefab
        GameObject smPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SHAPES_MANAGER_PREFAB_PATH);
        if (smPrefab == null)
        {
            Debug.LogError("[Shape Creator] ShapesManager prefab not found at: " + SHAPES_MANAGER_PREFAB_PATH);
            return;
        }

        // Open the prefab for editing
        string assetPath = AssetDatabase.GetAssetPath(smPrefab);
        GameObject prefabRoot = PrefabUtility.LoadPrefabContents(assetPath);
        ShapesManager sm = prefabRoot.GetComponent<ShapesManager>();

        if (sm == null)
        {
            Debug.LogError("[Shape Creator] ShapesManager component not found on prefab.");
            PrefabUtility.UnloadPrefabContents(prefabRoot);
            return;
        }

        // Check if already in the list
        foreach (var existingShape in sm.shapes)
        {
            if (existingShape.gamePrefab != null && existingShape.gamePrefab.name == shapePrefab.name)
            {
                Debug.LogWarning($"[Shape Creator] Shape '{shapePrefab.name}' already exists in ShapesManager.");
                PrefabUtility.UnloadPrefabContents(prefabRoot);
                return;
            }
        }

        // Add new shape
        ShapesManager.Shape newShape = new ShapesManager.Shape();
        newShape.gamePrefab = shapePrefab;
        newShape.showContents = true;
        sm.shapes.Add(newShape);

        // Save
        PrefabUtility.SaveAsPrefabAsset(prefabRoot, assetPath);
        PrefabUtility.UnloadPrefabContents(prefabRoot);

        Debug.Log($"[Shape Creator] Added '{shapePrefab.name}' to ShapesManager (total shapes: {sm.shapes.Count})");
    }

    private void AddEventTriggerEntry(EventTrigger trigger, EventTriggerType type, params string[] methodNames)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        // Note: The actual event callbacks are set up at runtime by the UIEvents component
        // The EventTrigger entries are configured here as placeholders
        // They will be properly wired in the Unity Inspector
        trigger.triggers.Add(entry);
    }
}
