using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(InfoTextObject))]
public class InfoTextObjectEditor : Editor
{
    private string editorOnlyString = "";

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector(); // Draws the default inspector

        InfoTextObject myScript = (InfoTextObject)target;



        GUILayout.Space(10);

        // Add a button to the inspector
        if (GUILayout.Button("New Section"))
        {
            myScript.AddSection();
        }

        GUILayout.Space(10);

        GUILayout.Label("Text String:");

        editorOnlyString = EditorGUILayout.TextField("Editor String", editorOnlyString);

        // Add a button to the inspector
        if (GUILayout.Button("New Text Field"))
        {
            myScript.Editor_AddTextField(editorOnlyString);
        }

        if (GUILayout.Button("New Text Field (right)"))
        {
            myScript.Editor_AddTextField(editorOnlyString, TMPro.TextAlignmentOptions.TopRight);
        }

        // Add a button to the inspector
        if (GUILayout.Button("Line breaker"))
        {
            myScript.AddLineBreaker();
        }
    }
}
