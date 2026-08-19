using UnityEngine;
using UnityEditor;

namespace NebulaSoft.DrawingAndColoring.DCEditor
{
    public class RaycastPriorityTester : EditorWindow
    {
        [MenuItem("Window/Indie Studio/Test Raycast Priority")]
        public static void ShowWindow()
        {
            GetWindow<RaycastPriorityTester>("Raycast Tester");
        }

        private GameObject targetPrefab;

        void OnGUI()
        {
            GUILayout.Label("Select a Prefab to test Raycast", EditorStyles.boldLabel);
            targetPrefab = (GameObject)EditorGUILayout.ObjectField("Prefab", targetPrefab, typeof(GameObject), false);

            if (GUILayout.Button("Test Raycast (Center)") && targetPrefab != null)
            {
                TestRaycast(targetPrefab);
            }
        }

        private void TestRaycast(GameObject prefab)
        {
            GameObject inst = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            
            // Assume the center of overlapping parts is around (100, 50) for dino_chibi's head/body intersection
            // We use RaycastAll to see the order in which colliders are hit
            Vector2 origin = new Vector2(0, 0); // Need user to specify or we hit center of root
            
            // Let's raycast at the position of Part8 (head)
            Transform part8 = inst.transform.Find("Parts/Part8");
            if (part8 != null)
            {
                origin = part8.position;
            }

            RaycastHit2D[] hits = Physics2D.RaycastAll(origin, Vector2.zero);
            
            Debug.Log($"--- Raycast Test for {prefab.name} at {origin} ---");
            Debug.Log($"Total Hits: {hits.Length}");
            
            for (int i = 0; i < hits.Length; i++)
            {
                Debug.Log($"Hit {i}: {hits[i].collider.name} (Z: {hits[i].collider.transform.position.z}, Order: {hits[i].collider.GetComponent<SpriteRenderer>()?.sortingOrder})");
            }

            DestroyImmediate(inst);
        }
    }
}
