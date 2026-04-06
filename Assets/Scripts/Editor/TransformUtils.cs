using UnityEditor;
using UnityEngine;

public class TransformUtils : MonoBehaviour
{
    [MenuItem("Tools/Copy World Transform")]
    private static void CopyWorldTransform()
    {
        if (Selection.activeTransform != null)
        {
            Transform source = Selection.activeTransform;
            EditorPrefs.SetString("WorldTransform", JsonUtility.ToJson(new WorldTransform(source)));
        }
        else
        {
            Debug.LogWarning("No object selected to copy transform!");
        }
    }

    [MenuItem("Tools/Paste World Transform")]
    private static void PasteWorldTransform()
    {
        if (Selection.activeTransform != null)
        {
            Transform target = Selection.activeTransform;
            if (EditorPrefs.HasKey("WorldTransform"))
            {
                WorldTransform data = JsonUtility.FromJson<WorldTransform>(EditorPrefs.GetString("WorldTransform"));
                data.ApplyTo(target);
            }
            else
            {
                Debug.LogWarning("No transform data to paste!");
            }
        }
        else
        {
            Debug.LogWarning("No object selected to paste transform!");
        }
    }

    [System.Serializable]
    private class WorldTransform
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 scale;

        public WorldTransform(Transform transform)
        {
            position = transform.position;
            rotation = transform.rotation;
            scale = transform.lossyScale; // Note: lossy scale can't be set directly
        }

        public void ApplyTo(Transform transform)
        {
            transform.position = position;
            transform.rotation = rotation;
            // Transform's lossy scale cannot be set directly in Unity.
            // Additional handling required if exact scaling is important.
        }
    }
}
