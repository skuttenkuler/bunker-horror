using UnityEngine;
using System.Collections;
//test 
public class AnimatorManager : MonoBehaviour
{
    Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void HandleAnimatorValues(float horizontalMovement, float verticalMovement)
    {
        float snappedHorizontal = horizontalMovement switch
        {
            > 0 => 1,
            < 0 => -1,
            _ => 0
        };
       float snappedVertical = verticalMovement switch
       {
           > 0 => 1,
           < 0 => -1,
           _ => 0
       };
       
        animator.SetFloat("Horizontal", snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat("Vertical", snappedVertical, 0.1f, Time.deltaTime);
    }
}
