using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class TempDumper
{
    [MenuItem("Tools/Dump Bear Prefab")]
    public static void Dump()
    {
        string path = "Assets/DrawForYourKid/Prefabs/Characters/Bear.prefab";
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        
        if (prefab == null) return;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Root Info: Scale={prefab.transform.localScale}");
        
        RectTransform rt = prefab.GetComponent<RectTransform>();
        if (rt != null)
        {
            sb.AppendLine($"Root RectTransform: sizeDelta={rt.sizeDelta}, anchoredPos={rt.anchoredPosition}, pivot={rt.pivot}");
        }

        Transform parts = prefab.transform.Find("Parts");
        if (parts != null)
        {
            sb.AppendLine($"Parts Info: Scale={parts.localScale}, LocalPos={parts.localPosition}");
            foreach (Transform part in parts)
            {
                var sr = part.GetComponent<SpriteRenderer>();
                string spriteInfo = sr != null && sr.sprite != null ? $"Sprite={sr.sprite.name}, PixelsPerUnit={sr.sprite.pixelsPerUnit}, Rect={sr.sprite.rect}" : "No Sprite";
                
                sb.AppendLine($"- {part.name}: Scale={part.localScale}, LocalPos={part.localPosition}, {spriteInfo}");
            }
        }
        
        File.WriteAllText("TempBearDump.txt", sb.ToString());
        Debug.Log("Dumped to TempBearDump.txt");
    }
}
