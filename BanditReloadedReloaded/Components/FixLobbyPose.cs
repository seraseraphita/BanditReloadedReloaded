using UnityEngine;
namespace BanditReloadedReloaded
{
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

}