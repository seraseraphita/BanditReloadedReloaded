using EntityStates;
using BanditReloadedReloaded;
using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EntityStates.BanditReloadedReloaded
{
    public class ShotgunStandoff : BaseState
    {
        public static GameObject effectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/MuzzleflashBanditPistol.prefab").WaitForCompletion();
        public static GameObject hitEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bandit2/HitsparkBandit2Pistol.prefab").WaitForCompletion();
        public static GameObject tracerEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/TracerBanditShotgun.prefab").WaitForCompletion();
        public static float baseDuration = 1.1f;
        public static float firePercentTime = 0.5f / 1.1f;
        public static float damageCoefficient = 0.7f;
        public static string attackSoundString = "Play_captain_m1_shootWide";
        public static float spreadBloomValue = 0.5f;
        private float fireTime;
        private float duration;
        private bool hasFired;
        private static int FireShotgunStateHash = Animator.StringToHash("FireShotgun");
        private static int FireShotgunParamHash = Animator.StringToHash("FireShotgun.playbackRate");
        private bool buttonReleased;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = baseDuration / attackSpeedStat;
            fireTime = firePercentTime * duration;
            Util.PlaySound("Play_bandit_M2_load", base.gameObject);
            StartAimMode(base.GetAimRay());
        }

        private void Fire()
        {
            if (hasFired)
            {
                return;
            }
            hasFired = true;

            AddRecoil(-1f, -2f, -0.5f, 0.5f);
            Ray aimRay = base.GetAimRay();
            Util.PlaySound(attackSoundString, base.gameObject);
            PlayAnimation("Gesture, Additive", FireShotgunStateHash, FireShotgunParamHash, duration * 1.1f);
            PlayAnimation("Gesture, Override", FireShotgunStateHash, FireShotgunParamHash, duration * 1.1f);
            string muzzleName = "MuzzleShotgun";
            if ((bool)effectPrefab)
            {
                EffectManager.SimpleMuzzleFlash(effectPrefab, base.gameObject, muzzleName, transmit: false);
            }
            if (base.isAuthority)
            {
                BulletAttack bulletAttack = new BulletAttack();
                bulletAttack.owner = base.gameObject;
                bulletAttack.weapon = base.gameObject;
                bulletAttack.origin = aimRay.origin;
                bulletAttack.aimVector = aimRay.direction;
                bulletAttack.minSpread = 2.5f;
                bulletAttack.maxSpread = base.characterBody.spreadBloomAngle;
                bulletAttack.bulletCount = 7;
                bulletAttack.procCoefficient = 0.6f;
                bulletAttack.damage = this.damageStat * damageCoefficient;
                bulletAttack.force = 200;
                bulletAttack.falloffModel = BulletAttack.FalloffModel.DefaultBullet;
                bulletAttack.tracerEffectPrefab = tracerEffectPrefab;
                bulletAttack.muzzleName = muzzleName;
                bulletAttack.hitEffectPrefab = hitEffectPrefab;
                bulletAttack.isCrit = Util.CheckRoll(critStat, base.characterBody.master);
                bulletAttack.HitEffectNormal = false;
                bulletAttack.radius = 0.3f;
                bulletAttack.stopperMask = LayerIndex.world.mask;
                bulletAttack.damageType = DamageTypeCombo.GenericSecondary | DamageType.BonusToLowHealth;
                bulletAttack.AddModdedDamageType(DamageTypes.ClassicBanditBuffOnKill);
                bulletAttack.Fire();
            }
            base.characterBody.AddSpreadBloom(spreadBloomValue);
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();

            if (fixedAge >= fireTime)
            {
                Fire();
            }

            if (fixedAge >= duration && isAuthority)
            {
                outer.SetNextStateToMain();
                return;
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}