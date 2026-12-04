using UnityEngine;
//this feels really shitty and jank but timesweeper said to do it and he knows a lot more than i do
public class FixLobbyPose : MonoBehaviour
{
    private void Start()
    {
        Animator animator = GetComponentInChildren<Animator>();
        if (animator)
        {
            animator.SetFloat("aimPitchCycle", 0.5f);
            animator.SetFloat("aimYawCycle", 0.5f);
        }
    }
}
