using UnityEngine;

public class RandomParameterTrigger : MonoBehaviour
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
        [Range(0, 100)] public float chance;  // Weight for random selection
    }

    // List of parameters
    public AnimatorParameter[] parameters;

    // Method to set one parameter from the list based on weighted chance
    public void SetRandomParameter()
    {
        if (parameters.Length == 0 || animator == null)
            return;

        // Calculate the total weight
        float totalChance = 0f;
        foreach (var param in parameters)
        {
            totalChance += param.chance;
        }

        // Pick a random value between 0 and totalChance
        float randomPoint = Random.Range(0, totalChance);
        
        // Determine which parameter to choose based on the random point
        float cumulativeChance = 0f;
        foreach (var param in parameters)
        {
            cumulativeChance += param.chance;
            if (randomPoint <= cumulativeChance)
            {
                // Set the parameter in the Animator based on its type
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
                break; // Exit once the chosen parameter is set
            }
        }
    }
   
}
