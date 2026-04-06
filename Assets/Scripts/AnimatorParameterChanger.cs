using UnityEngine;

public class AnimatorParameterChanger : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void ChangeParameter(string parameterData)
    {
        if (animator == null)
        {
            Debug.LogError("Animator component not found!");
            return;
        }

        string[] parts = parameterData.Split(':');
        if (parts.Length != 3)
        {
            Debug.LogError($"Invalid parameter format: {parameterData}");
            return;
        }

        string paramName = parts[0];
        string paramType = parts[1].ToLower();
        string paramValue = parts[2];

        switch (paramType)
        {
            case "float":
                animator.SetFloat(paramName, float.Parse(paramValue));
                break;
            case "int":
                animator.SetInteger(paramName, int.Parse(paramValue));
                break;
            case "bool":
                animator.SetBool(paramName, bool.Parse(paramValue));
                break;
            case "trigger":
                animator.SetTrigger(paramName);
                break;
            default:
                Debug.LogWarning($"Unsupported parameter type: {paramType}");
                break;
        }
    }
}