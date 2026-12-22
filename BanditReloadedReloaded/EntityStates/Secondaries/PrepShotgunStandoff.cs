using BanditReloadedReloaded;
using EntityStates;
using RoR2;
using RoR2.AsyncManagement;
using RoR2.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EntityStates.BanditReloadedReloaded
{
    public class PrepShotgunStandoff : PrepLightsOut
    {

        public override void SetAnimations()
        {
            base.PlayAnimation("Gesture, Additive", "FireShotgun", "FireShotgun.playbackRate", 0.8f);
            base.PlayAnimation("Gesture, Override", "FireShotgun", "FireShotgun.playbackRate", 0.8f);
        }
        public override void SetCrosshair()
        {
        }

        public override void PlayPrepSound()
        {
            Util.PlaySound("Play_bandit_M2_load", base.gameObject);
        }

        public override void SetNextRevolverState()
        {
            outer.SetNextState(new ShotgunStandoff());
        }
    }
}
