using BanditReloadedReloaded;
using EntityStates;
using RoR2;
using RoR2.AsyncManagement;
using RoR2.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EntityStates.BanditReloadedReloaded
{
    public class PrepLightsOut : BaseState
    {
        public static float baseDuration = 0.7f;
        public static GameObject chargePrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/ChargeBanditPistol.prefab").WaitForCompletion();
        public static GameObject specialCrosshairPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bandit2/Bandit2CrosshairPrepRevolver.prefab").WaitForCompletion();
        private GameObject chargeEffect;
        private float duration;
        private ChildLocator childLocator;
        private CrosshairUtils.OverrideRequest crosshairOverrideRequest;

        private EffectManagerHelper _emh_chargeEffect;

        private static int PrepRevolverStateHash = Animator.StringToHash("PrepRevolver");

        private static int PrepRevolverParamHash = Animator.StringToHash("PrepRevolver.playbackRate");

        public override void Reset()
        {
            base.Reset();
            chargeEffect = null;
            duration = 0f;
            childLocator = null;
            _emh_chargeEffect = null;
        }

        public override void OnEnter()
        {
            base.OnEnter();
            duration = baseDuration / attackSpeedStat;
            SetAnimations();
            PlayPrepSound();
            if (specialCrosshairPrefab)
            {
                SetCrosshair();
            }
            Transform modelTransform = GetModelTransform();
            if ((bool)modelTransform)
            {
                childLocator = modelTransform.GetComponent<ChildLocator>();
                if ((bool)childLocator)
                {
                    Transform transform = childLocator.FindChild("MuzzlePistol");
                    if ((bool)transform && (bool)chargePrefab)
                    {
                        if (!EffectManager.ShouldUsePooledEffect(chargePrefab))
                        {
                            chargeEffect = Object.Instantiate(chargePrefab.gameObject, transform.position, transform.rotation);
                        }
                        else
                        {
                            _emh_chargeEffect = EffectManager.GetAndActivatePooledEffect(chargePrefab, transform.position, transform.rotation);
                            chargeEffect = _emh_chargeEffect.gameObject;
                        }
                        chargeEffect.transform.parent = transform;
                        ScaleParticleSystemDuration component = chargeEffect.GetComponent<ScaleParticleSystemDuration>();
                        if ((bool)component)
                        {
                            component.newDuration = duration;
                        }
                    }
                }
            }
            if ((bool)base.characterBody)
            {
                base.characterBody.SetAimTimer(duration);
            }
            var hide = GetComponent<HidePistolMesh>();
            if (hide)
            {
                hide.CancelHide();
            }
        }

        public virtual void SetAnimations()
        {
            PlayAnimation("Gesture, Additive", PrepRevolverStateHash, PrepRevolverParamHash, duration);
            PlayAnimation("Gesture, Override", PrepRevolverStateHash, PrepRevolverParamHash, duration);
        }
        public virtual void SetCrosshair()
        {
            crosshairOverrideRequest = CrosshairUtils.RequestOverrideForBody(base.characterBody, specialCrosshairPrefab, CrosshairUtils.OverridePriority.Skill);
        }

        public virtual void PlayPrepSound()
        {
            Util.PlaySound("Play_bandit2_R_load", base.gameObject);
        }

        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (base.fixedAge >= duration && base.isAuthority)
            {
                bool inputReleased = inputBank ? !inputBank.skill2.down : true;
                if (inputReleased)
                {
                    SetNextRevolverState();
                    return;
                }
            }

            if (characterBody)
            {
                characterBody.SetAimTimer(0.1f);
            }
        }

        public virtual void SetNextRevolverState()
        {
            outer.SetNextState(new FireLightsOut());
        }

        public override void OnExit()
        {
            PlayAnimation("Gesture, Additive", "Empty 0");
            PlayAnimation("Gesture, Override", "Empty 0");
            if (_emh_chargeEffect != null && _emh_chargeEffect.OwningPool != null)
            {
                _emh_chargeEffect.OwningPool.ReturnObject(_emh_chargeEffect);
            }
            else
            {
                EntityState.Destroy(chargeEffect);
            }
            chargeEffect = null;
            _emh_chargeEffect = null;
            if (this.crosshairOverrideRequest != null)
            {
                this.crosshairOverrideRequest.Dispose();
            }
            base.OnExit();
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            return InterruptPriority.PrioritySkill;
        }
    }
}