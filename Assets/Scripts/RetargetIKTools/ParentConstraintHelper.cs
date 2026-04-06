using UnityEngine;
using UnityEngine.Animations;

public class ParentConstraintHelper : MonoBehaviour
{
    public void AddConstraintSource(ParentConstraint constraint, Transform sourceTransform, float weight)
    {
        ConstraintSource source = new ConstraintSource();
        source.sourceTransform = sourceTransform;
        source.weight = weight;
        
        constraint.AddSource(source);
        constraint.constraintActive = true;
    }
}