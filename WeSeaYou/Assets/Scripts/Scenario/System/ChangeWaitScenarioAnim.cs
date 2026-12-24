using UnityEngine;

public class ChangeWaitScenarioAnim : MonoBehaviour
{
    
    void Start()
    {
       Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.Play("Wait_Scenario_Input_〇");
        }
        else
        {
            Debug.LogWarning("Animator component not found on this GameObject.");
        }
    }

    
    void Update()
    {
        
    }
}
