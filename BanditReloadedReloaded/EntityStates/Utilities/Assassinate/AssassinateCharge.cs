using EntityStates;
using RoR2;
using UnityEngine;

namespace EntityStates.BanditReloadedReloaded
{
    public class AssassinateCharge : BaseSkillState
    {
        public static float baseChargeDuration = 1.5f;

        private float chargeDuration;
        private uint chargePlayID;
        private bool hasFinishedCharging;
        private GameObject chargeEffect;

        public override void OnEnter()
        {
            base.OnEnter();
            base.StartAimMode(3f);
            this.chargeDuration = AssassinateCharge.baseChargeDuration / this.attackSpeedStat;
            base.PlayAnimation("Gesture, Additive", "FireShotgun", "FireShotgun.playbackRate", this.chargeDuration * 1.5f);
            base.PlayAnimation("Gesture, Override", "FireShotgun", "FireShotgun.playbackRate", this.chargeDuration * 1.5f);
            this.hasFinishedCharging = false; 
            this.chargePlayID = Util.PlaySound("Play_item_use_lighningArm", base.gameObject);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            float charge = this.CalcCharge();

            if (charge >= 1f)
            {
                if (!this.hasFinishedCharging)
                {
                    this.hasFinishedCharging = true;
                    Util.PlaySound("Play_item_proc_crit_cooldown", base.gameObject);
                }
            }

            if (base.isAuthority && ((!base.IsKeyDownAuthority() && base.fixedAge >= 0.1f)))
            {
                AssassinateFire nextState = new AssassinateFire();
                nextState.charge = charge;
                this.outer.SetNextState(nextState);
            }
        }

        protected float CalcCharge()
        {
            return Mathf.Clamp01(base.fixedAge / this.chargeDuration);
        }

        public override void OnExit()
        {
            AkSoundEngine.StopPlayingID(this.chargePlayID);
            base.OnExit();

            if (this.chargeEffect) this.chargeEffect.SetActive(false);
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Frozen;
        }
    }
}