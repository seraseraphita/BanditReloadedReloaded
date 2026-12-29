using UnityEngine;

namespace BanditReloadedReloaded.Components
{
    public class FixLobbyPose : MonoBehaviour
    {
        private void Start()
        {
            Animator animator = GetComponentInChildren<Animator>();
            animator.SetFloat("aimPitchCycle", 0.5f);
            animator.SetFloat("aimYawCycle", 0.5f);
        }
    }

}