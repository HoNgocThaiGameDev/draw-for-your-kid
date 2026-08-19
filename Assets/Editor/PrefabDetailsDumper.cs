using UnityEngine;
using UnityEditor;
using System.Text;
using System.IO;

namespace NebulaSoft.DrawingAndColoring.DCEditor
{
    public class PrefabDetailsDumper : EditorWindow
    {
        [MenuItem("Window/Indie Studio/Prefab Details Dumper")]
        public static void ShowWindow()
        {
            GetWindow<PrefabDetailsDumper>("Prefab Dumper");
        }

        private GameObject targetPrefab;

        void OnGUI()
        {
            GUILayout.Label("Select a Prefab to dump details", EditorStyles.boldLabel);
            targetPrefab = (GameObject)EditorGUILayout.ObjectField("Prefab", targetPrefab, typeof(GameObject), false);

            if (GUILayout.Button("Dump Details") && targetPrefab != null)
            {
                Dump(targetPrefab);
            }
        }

        private void Dump(GameObject root)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"--- Dump for {root.name} ---");
            sb.AppendLine($"Layer: {LayerMask.LayerToName(root.layer)} ({root.layer})");
            sb.AppendLine($"Tag: {root.tag}");
            
            foreach (Component comp in root.GetComponents<Component>())
            {
                if (comp == null) continue;
                sb.AppendLine($"Comp: {comp.GetType().Name}");
            }

            DumpRecursive(root.transform, sb, 1);

            string path = Path.Combine(Application.temporaryCachePath, root.name + "_dump.txt");
            File.WriteAllText(path, sb.ToString());
            Debug.Log($"Dumped details to {path}");
            EditorUtility.RevealInFinder(path);
        }

        private void DumpRecursive(Transform trans, StringBuilder sb, int indent)
        {
            string space = new string(' ', indent * 2);
            foreach (Transform child in trans)
            {
                sb.AppendLine($"{space}- {child.name}");
                sb.AppendLine($"{space}  Pos: {child.localPosition}");
                sb.AppendLine($"{space}  Layer: {LayerMask.LayerToName(child.gameObject.layer)}");
                sb.AppendLine($"{space}  Tag: {child.gameObject.tag}");

                SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sb.AppendLine($"{space}  SR Order: {sr.sortingOrder}");
                    sb.AppendLine($"{space}  SR Mask: {sr.maskInteraction}");
                }

                foreach (Component comp in child.GetComponents<Component>())
                {
                    if (comp == null || comp is Transform || comp is SpriteRenderer) continue;
                    sb.AppendLine($"{space}  Comp: {comp.GetType().Name}");
                }

                DumpRecursive(child, sb, indent + 1);
            }
        }
    }
}
