using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EntityStates.BanditReloadedReloaded
{

    public class Scatter : BaseState
    {
        public static GameObject effectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/MuzzleflashBanditPistol.prefab").WaitForCompletion();
        public static GameObject hitEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bandit2/HitsparkBandit.prefab").WaitForCompletion();
        public static GameObject tracerEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/TracerBanditShotgun.prefab").WaitForCompletion();
        public static float baseMaxDuration = 0.625f;
        public static float baseMinDuration = 0.4f;
        public static float damageCoefficient = 0.7f;
        public static string attackSoundString = "Play_commando_M1";
        public static float spreadBloomValue = 0.5f;
        private float maxDuration;
        private float minDuration;
        private static int FireShotgunStateHash = Animator.StringToHash("FireShotgun");
        private static int FireShotgunParamHash = Animator.StringToHash("FireShotgun.playbackRate");
        private bool buttonReleased;

        public override void OnEnter()
        {
            base.OnEnter();
            AddRecoil(-1f, -2f, -0.5f, 0.5f);
            maxDuration = baseMaxDuration / attackSpeedStat;
            minDuration = baseMinDuration / attackSpeedStat;
            Ray aimRay = base.GetAimRay();
            StartAimMode(aimRay);
            Util.PlaySound(attackSoundString, base.gameObject);
            PlayAnimation("Gesture, Additive", FireShotgunStateHash, FireShotgunParamHash, maxDuration * 1.1f);
            PlayAnimation("Gesture, Override", FireShotgunStateHash, FireShotgunParamHash, maxDuration * 1.1f);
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
                bulletAttack.minSpread = 5f;
                bulletAttack.maxSpread = base.characterBody.spreadBloomAngle;
                bulletAttack.bulletCount = 6;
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
                bulletAttack.damageType = DamageTypeCombo.GenericPrimary;
                bulletAttack.Fire();

                BulletAttack mainbullet = new BulletAttack();
                mainbullet.owner = base.gameObject;
                mainbullet.weapon = base.gameObject;
                mainbullet.origin = aimRay.origin;
                mainbullet.aimVector = aimRay.direction;
                mainbullet.minSpread = 0f;
                mainbullet.maxSpread = base.characterBody.spreadBloomAngle;
                mainbullet.bulletCount = 1;
                mainbullet.procCoefficient = 0.6f;
                mainbullet.damage = this.damageStat * damageCoefficient;
                mainbullet.force = 200;
                mainbullet.falloffModel = BulletAttack.FalloffModel.DefaultBullet;
                mainbullet.tracerEffectPrefab = tracerEffectPrefab;
                mainbullet.muzzleName = muzzleName;
                mainbullet.hitEffectPrefab = hitEffectPrefab;
                mainbullet.isCrit = Util.CheckRoll(critStat, base.characterBody.master);
                mainbullet.HitEffectNormal = false;
                mainbullet.radius = 0.3f;
                mainbullet.damageType = DamageTypeCombo.GenericPrimary;
                mainbullet.Fire();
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
            buttonReleased |= !base.inputBank.skill1.down;
            if (base.fixedAge >= maxDuration && base.isAuthority)
            {
                outer.SetNextStateToMain();
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            if (buttonReleased && base.fixedAge >= minDuration)
            {
                return InterruptPriority.Any;
            }
            return InterruptPriority.Skill;
        }
    }
}