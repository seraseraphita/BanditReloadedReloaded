using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EntityStates.SS2UStates.Nemmando
{
    public class AssassinateFire : BaseState
    {
        public float charge;

        public static float damageCoefficient = 1.2f;   //was 0.6
        public static float procCoefficient = 0.5f;
        public static uint bulletCountPerShot = 4;  //was 8
        public static float range = 128f;
        public static float maxSpread = 12f; //was 30
        public static int minBulletCount = 2;
        public static int maxBulletCount = 5;   //was 6

        public static float baseDuration = 0.8f;
        public static float minTimeBetweenShots = 0.2f;
        public static float maxTimeBetweenShots = 0.075f;
        public static float recoil = 3f;


        private int totalBulletsFired;
        private int bulletCount;
        public float stopwatchBetweenShots;
        private Animator modelAnimator;
        private Transform modelTransform;
        private float duration;
        private float durationBetweenShots;

        private bool isCrit;

        public static GameObject tracerEffectPrefab;
        public static GameObject muzzleFlashEffect = LegacyResourcesAPI.Load<GameObject>("Prefabs/Effects/ImpactEffects/FusionCellExplosion");
        public static GameObject impactEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Commando/HitsparkCommando.prefab").WaitForCompletion();

        public override void OnEnter()
        {
            base.OnEnter();
            base.characterBody.SetSpreadBloom(0.2f, false);
            base.characterBody.isSprinting = false;
            this.duration = AssassinateFire.baseDuration;
            this.bulletCount = 1;
            this.modelAnimator = base.GetModelAnimator();
            this.modelTransform = base.GetModelTransform();
            base.characterBody.SetAimTimer(2f);
            base.characterBody.outOfCombatStopwatch = 0f;

            isCrit = base.RollCrit();

            this.FireBullet();
        }

        private void FireBullet()
        {
            InputBankTest.AimRayInfo aimRayInfo = GetCameraAimRay();
            Ray aimRay = aimRayInfo.ray;
            string muzzleName = "Muzzle";

            EffectManager.SimpleMuzzleFlash(EntityStates.Commando.CommandoWeapon.FireBarrage.effectPrefab, base.gameObject, muzzleName, false);
            base.PlayCrossfade("UpperBody, Override", "Special", "Special.rate", this.durationBetweenShots, 0.05f);
            Util.PlaySound("SS2UNemmandoSubmissionFire", base.gameObject);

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
                    damage = AssassinateFire.damageCoefficient * this.damageStat,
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
                    falloffModel = BulletAttack.FalloffModel.DefaultBullet,
                    maxDistance = AssassinateFire.range
                };
                bullet.damageType.damageSource = DamageSource.Utility;
                bullet.Fire();
            }

            base.characterBody.AddSpreadBloom(2f * EntityStates.Commando.CommandoWeapon.FireBarrage.spreadBloomValue);
            this.totalBulletsFired++;
        }

        public override void OnExit()
        {
            base.OnExit();
        }


        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.Skill;
        }
    }
}