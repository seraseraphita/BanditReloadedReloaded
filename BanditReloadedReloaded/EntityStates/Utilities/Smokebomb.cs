using EntityStates;
using RoR2;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace EntityStates.BanditReloadedReloaded
{

    public class Smokebomb : BaseState
    {
        public static float duration = 3f;

        public static float minimumStateDuration = 0.3f;

        public static string startCloakSoundString = "Play_bandit_shift_land";

        public static string stopCloakSoundString = "Play_bandit_shift_end";

        public static GameObject smokescreenEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bandit2/Bandit2SmokeBomb.prefab").WaitForCompletion();

        public static Material destealthMaterial = Addressables.LoadAssetAsync<Material>("RoR2/Base/Bandit2/matDestealth.mat").WaitForCompletion();

        public static float damageCoefficient = 2f;

        public static float radius = 12f;

        public static float forceMagnitude = 800f;

        private float stopwatch;


        private Animator animator;

        public override void OnEnter()
        {
            base.OnEnter();
            animator = GetModelAnimator();
            CastSmoke();
            if ((bool)base.characterBody && NetworkServer.active)
            {
                base.characterBody.AddBuff(RoR2Content.Buffs.Cloak);
                base.characterBody.AddBuff(RoR2Content.Buffs.CloakSpeed);
            }
            Util.PlaySound("Play_bandit_shift_land", base.gameObject);

            if (base.isAuthority)
            {
                if (base.inputBank && base.inputBank.moveVector != Vector3.zero)
                {
                    if (base.characterBody)
                    {
                        base.characterBody.isSprinting = true;
                    }
                    if (base.characterMotor && !base.characterMotor.isGrounded && base.characterMotor.velocity.y < 9f)
                    {
                        base.characterMotor.velocity = new Vector3(base.characterMotor.velocity.x, 9f, base.characterMotor.velocity.z);
                    }
                }
            }
        }

        public override void OnExit()
        {
            Util.PlaySound("Play_bandit_shift_end", base.gameObject);
            if ((bool)base.characterBody && NetworkServer.active)
            {
                if (base.characterBody.HasBuff(RoR2Content.Buffs.Cloak))
                {
                    base.characterBody.RemoveBuff(RoR2Content.Buffs.Cloak);
                }
                if (base.characterBody.HasBuff(RoR2Content.Buffs.CloakSpeed))
                {
                    base.characterBody.RemoveBuff(RoR2Content.Buffs.CloakSpeed);
                }
            }
            if (!outer.destroying)
            {
                CastSmoke();
            }
            if ((bool)destealthMaterial)
            {
                TemporaryOverlayInstance temporaryOverlayInstance = TemporaryOverlayManager.AddOverlay(animator.gameObject);
                temporaryOverlayInstance.duration = 1f;
                temporaryOverlayInstance.destroyComponentOnEnd = true;
                temporaryOverlayInstance.originalMaterial = destealthMaterial;
                temporaryOverlayInstance.inspectorCharacterModel = animator.gameObject.GetComponent<CharacterModel>();
                temporaryOverlayInstance.alphaCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);
                temporaryOverlayInstance.animateShaderAlpha = true;
            }
            base.OnExit();
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            stopwatch += GetDeltaTime();
            if (stopwatch >= duration && base.isAuthority)
            {
                outer.SetNextStateToMain();
            }
        }

        private void CastSmoke()
        {
            EffectManager.SpawnEffect(smokescreenEffectPrefab, new EffectData
            {
                origin = base.transform.position
            }, transmit: false);
            int layerIndex = animator.GetLayerIndex("Impact");
            if (layerIndex >= 0)
            {
                animator.SetLayerWeight(layerIndex, 1f);
                animator.PlayInFixedTime("LightImpact", layerIndex, 0f);
            }
            if (NetworkServer.active)
            {
                BlastAttack blastAttack = new BlastAttack();
                blastAttack.attacker = base.gameObject;
                blastAttack.inflictor = base.gameObject;
                blastAttack.teamIndex = TeamComponent.GetObjectTeam(base.gameObject);
                blastAttack.baseDamage = damageStat * damageCoefficient;
                blastAttack.baseForce = forceMagnitude;
                blastAttack.position = base.transform.position;
                blastAttack.radius = radius;
                blastAttack.falloffModel = BlastAttack.FalloffModel.None;
                blastAttack.damageType = DamageType.Stun1s;
                blastAttack.damageType.damageSource = DamageSource.Utility;
                blastAttack.attackerFiltering = AttackerFiltering.NeverHitSelf;
                blastAttack.Fire();
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            if (!(stopwatch > minimumStateDuration))
            {
                return InterruptPriority.PrioritySkill;
            }
            return InterruptPriority.Any;
        }
    }
}