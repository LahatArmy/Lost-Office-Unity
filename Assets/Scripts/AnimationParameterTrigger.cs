using UnityEngine;

public class AnimationParameterTrigger : MonoBehaviour
{
    public Animator animator;

    // Enum to specify the type of parameter
    public enum ParameterType { Float, Int, Bool, Trigger }

    [System.Serializable]
    public class AnimatorParameter
    {
        public string parameterName;
        public ParameterType parameterType;
        public float floatValue;
        public int intValue;
        public bool boolValue;
    }

    // List of parameters
    public AnimatorParameter[] parameters;

    // Method to set a specific parameter by name
    public void SetParameterByName(string name)
    {
        foreach (AnimatorParameter param in parameters)
        {
            if (param.parameterName == name && animator != null)
            {
                switch (param.parameterType)
                {
                    case ParameterType.Float:
                        animator.SetFloat(param.parameterName, param.floatValue);
                        break;
                    case ParameterType.Int:
                        animator.SetInteger(param.parameterName, param.intValue);
                        break;
                    case ParameterType.Bool:
                        animator.SetBool(param.parameterName, param.boolValue);
                        break;
                    case ParameterType.Trigger:
                        animator.SetTrigger(param.parameterName);
                        break;
                }
                break; // Stop once we find and set the parameter
            }
        }
    }
}
