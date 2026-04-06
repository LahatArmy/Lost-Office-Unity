using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public class PositionCopyTool : EditorWindow
{
    private GameObject sourceParent;
    private GameObject targetParent;

    [MenuItem("Tools/Position and Rotation Copy Tool")]
    public static void ShowWindow()
    {
        GetWindow<PositionCopyTool>("Position and Rotation Copy Tool");
    }

    void OnGUI()
    {
        GUILayout.Label("Copy Positions and Rotations Tool", EditorStyles.boldLabel);

        sourceParent = EditorGUILayout.ObjectField("Source Parent", sourceParent, typeof(GameObject), true) as GameObject;
        targetParent = EditorGUILayout.ObjectField("Target Parent", targetParent, typeof(GameObject), true) as GameObject;

        if (GUILayout.Button("Copy Positions and Rotations"))
        {
            CopyTransforms();
        }
    }

    void CopyTransforms()
    {
        if (sourceParent == null || targetParent == null)
        {
            Debug.LogError("Please assign both Source and Target parents.");
            return;
        }

        Dictionary<string, Transform> targetChildren = new Dictionary<string, Transform>();
        foreach (Transform child in targetParent.GetComponentsInChildren<Transform>())
        {
            if (child != targetParent.transform)
            {
                targetChildren[child.name] = child;
            }
        }

        int copiedCount = 0;
        foreach (Transform sourceChild in sourceParent.GetComponentsInChildren<Transform>())
        {
            if (sourceChild != sourceParent.transform && targetChildren.TryGetValue(sourceChild.name, out Transform targetChild))
            {
                Vector3 worldPosition = sourceChild.position;
                Quaternion worldRotation = sourceChild.rotation;
                
                targetChild.SetPositionAndRotation(worldPosition, worldRotation);
                
                copiedCount++;
                Debug.Log($"Copied transform for {sourceChild.name}: Position {worldPosition}, Rotation {worldRotation.eulerAngles}");
            }
        }

        Debug.Log($"Finished copying transforms. Copied {copiedCount} objects.");
    }
}