//todo: make it so everything isnt a variable
using BanditReloadedReloaded;
using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BanditReloadedReloaded.EntityStates.Secondaries.LightsOut
{
    public class FireLightsOut : BaseState
    {
        public static GameObject effectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/MuzzleflashBanditPistol.prefab").WaitForCompletion();
        public static GameObject hitEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/HitsparkBanditPistol.prefab").WaitForCompletion();
        public static GameObject tracerEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/TracerBanditShotgun.prefab").WaitForCompletion();
        public static float damageCoefficient = 6f;
        public static float force = 500f;
        public static float baseDuration = 0.5f;
        public static string attackSoundString = "Play_bandit_M2_shot";
        private float duration;

        private static int FireRevolverStateHash = Animator.StringToHash("FireRevolver");

        public override void OnEnter()
        {
            base.OnEnter();
            duration = baseDuration / attackSpeedStat;
            AddRecoil(-3f, -4f, -0.5f, 0.5f);
            Ray aimRay = GetAimRay();
            StartAimMode(aimRay);
            string muzzleName = "MuzzlePistol";
            Util.PlaySound(attackSoundString, base.gameObject);
            PlayAnimation("Gesture, Additive", FireRevolverStateHash);
            PlayAnimation("Gesture, Override", FireRevolverStateHash);
            if ((bool)effectPrefab)
            {
                EffectManager.SimpleMuzzleFlash(effectPrefab, base.gameObject, muzzleName, transmit: false);
            }
            if (base.isAuthority)
            {
                BulletAttack obj = new BulletAttack
                {
                    owner = base.gameObject,
                    weapon = base.gameObject,
                    origin = aimRay.origin,
                    aimVector = aimRay.direction,
                    minSpread = 0,
                    maxSpread = 0,
                    bulletCount = 1,
                    damage = damageCoefficient * damageStat,
                    force = force,
                    falloffModel = BulletAttack.FalloffModel.None,
                    tracerEffectPrefab = tracerEffectPrefab,
                    muzzleName = muzzleName,
                    hitEffectPrefab = hitEffectPrefab,
                    isCrit = Util.CheckRoll(critStat, base.characterBody.master),
                    HitEffectNormal = false,
                    radius = 1f
                };
                obj.damageType.damageType |= DamageType.ResetCooldownsOnKill | DamageType.BonusToLowHealth;
                obj.damageType.damageSource = DamageSource.Secondary;
                obj.smartCollision = true;
                obj.Fire();
                var hide = GetComponent<HidePistolMesh>();
                if (hide)
                {
                    hide.HidePistolAfterDelay(0f);
                }
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            PlayAnimation("Gesture, Additive", "Empty 0");
            PlayAnimation("Gesture, Override", "Empty 0");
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
            return InterruptPriority.Any;
        }
    }
}