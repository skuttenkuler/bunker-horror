using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class FontSizeHack
{
    static FontSizeHack()
    {
        // Change '15' to whatever size you need
        int targetSize = 30; 
        
        EditorApplication.delayCall += () => {
            foreach (GUIStyle style in GUI.skin.customStyles)
            {
                if (style.fontSize > 0) style.fontSize = targetSize;
            }
            // Specifically target the labels used in Hierarchy/Assets
            EditorStyles.label.fontSize = targetSize;
            EditorStyles.miniLabel.fontSize = targetSize - 2;
            EditorStyles.boldLabel.fontSize = targetSize;
        };
    }
}
