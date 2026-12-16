using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EntityStates.BanditReloadedReloaded
{
    public class AssassinateFire : BaseState
    {
        public static GameObject tracerEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/TracerBanditShotgun.prefab").WaitForCompletion();
        public static GameObject muzzleFlashEffect = LegacyResourcesAPI.Load<GameObject>("Prefabs/Effects/ImpactEffects/FusionCellExplosion");
        public static GameObject impactEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bandit2/HitsparkBandit2Pistol.prefab").WaitForCompletion();
        public float charge;
        public static float minDamageCoefficient = 5f;
        public static float maxDamageCoefficient = 15f;
        public static float minSelfKnockback = -1800f;
        public static float maxSelfKnockback = -3600f;
        public static float range = 2000f;
        public static float maxSpread = 0f;
        public static float baseDuration = 0.8f;
        public static float recoil = 3f;

        public float stopwatchBetweenShots;
        private float duration;

        private bool isCrit;

        public override void OnEnter()
        {
            base.OnEnter();
            base.characterBody.isSprinting = false;
            this.duration = baseDuration / attackSpeedStat;
            base.characterBody.SetAimTimer(2f);
            ApplySelfKnockback();

            isCrit = base.RollCrit();

            this.FireBullet();
        }

        public void ApplySelfKnockback()
        {
            if (base.isAuthority && base.characterBody && base.characterMotor && !base.characterMotor.isGrounded)
            {
                if (base.characterMotor.velocity.y < 0f) base.characterMotor.velocity.y = 0f;
                base.characterMotor.ApplyForce(Mathf.Lerp(minSelfKnockback, maxSelfKnockback, charge) * base.GetAimRay().direction, true, false);
            }
            
        }

        private void FireBullet()
        {
            Ray aimRay = GetAimRay();
            string muzzleName = "MuzzleShotgun";

            EffectManager.SimpleMuzzleFlash(EntityStates.Commando.CommandoWeapon.FireBarrage.effectPrefab, base.gameObject, muzzleName, false);
            base.PlayAnimation("Gesture, Additive", "FireShotgun", "FireShotgun.playbackRate", this.duration * 0.8f);
            base.PlayAnimation("Gesture, Override", "FireShotgun", "FireShotgun.playbackRate", this.duration * 0.8f);
            Util.PlaySound("Play_bandit_M2_shot", base.gameObject);

            base.AddRecoil(-0.8f * AssassinateFire.recoil, -1f * AssassinateFire.recoil, -0.1f * AssassinateFire.recoil, 0.15f * AssassinateFire.recoil);

            if (base.isAuthority)
            {

                var bullet = new BulletAttack
                {
                    owner = base.gameObject,
                    weapon = base.gameObject,
                    origin = aimRay.origin,
                    aimVector = aimRay.direction,
                    minSpread = 0,
                    maxSpread = AssassinateFire.maxSpread,
                    bulletCount = 1,
                    damage = Mathf.Lerp(AssassinateFire.minDamageCoefficient, AssassinateFire.maxDamageCoefficient, charge) * this.damageStat,
                    force = 500,
                    tracerEffectPrefab = AssassinateFire.tracerEffectPrefab,
                    muzzleName = muzzleName,
                    hitEffectPrefab = AssassinateFire.impactEffectPrefab,
                    isCrit = isCrit,
                    radius = 1f,
                    smartCollision = true,
                    damageType = DamageType.Generic,
                    spreadPitchScale = 0.5f,
                    spreadYawScale = 0.5f,
                    procChainMask = default(ProcChainMask),
                    procCoefficient = 1f,
                    falloffModel = BulletAttack.FalloffModel.None,
                    maxDistance = AssassinateFire.range
                };
                bullet.damageType.damageSource = DamageSource.Utility;
                bullet.Fire();
            }

            base.characterBody.AddSpreadBloom(2f);
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (base.fixedAge >= duration && base.isAuthority)
            {
                outer.SetNextStateToMain();
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Skill;
        }
    }
}