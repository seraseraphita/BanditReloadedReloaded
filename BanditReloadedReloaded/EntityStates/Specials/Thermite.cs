using EntityStates;
using RoR2;
using RoR2.Projectile;
using UnityEngine;

namespace EntityStates.BanditReloadedReloaded
{

    public class Thermite : BaseState
    {
        public static GameObject effectPrefab;
        public static GameObject projectilePrefab;
        public static float damageCoefficient = 2.4f;
        public static float force = 0;
        public static float selfForce = 0;
        public static float baseDuration = 0.5f;
        private float duration;


        public override void OnEnter()
        {
            base.OnEnter();
            duration = baseDuration / attackSpeedStat;
            Ray aimRay = base.GetAimRay();
            StartAimMode(aimRay);
            PlayAnimation("Gesture, Additive", "FireRevolver");
            PlayAnimation("Gesture, Override", "FireRevolver");
            string muzzleName = "MuzzleCenter";
            if ((bool)effectPrefab)
            {
                EffectManager.SimpleMuzzleFlash(effectPrefab, base.gameObject, muzzleName, transmit: false);
            }
            if (base.isAuthority)
            {
                ProjectileManager.instance.FireProjectileWithoutDamageType(projectilePrefab, aimRay.origin, Util.QuaternionSafeLookRotation(aimRay.direction), base.gameObject, damageStat * damageCoefficient, 0f, Util.CheckRoll(critStat, base.characterBody.master));
            }
            if ((bool)base.characterMotor && !base.characterMotor.isGrounded)
            {
                Vector3 vector = -aimRay.direction * selfForce;
                vector.y *= 0.5f;
                base.characterMotor.ApplyForce(vector, alwaysApply: true);

                if (isAuthority)
                {
                    if (characterMotor && !characterMotor.isGrounded && characterMotor.velocity.y < 6f)
                    {
                        characterMotor.velocity = new Vector3(characterMotor.velocity.x, 6f, characterMotor.velocity.z);   //Bandit2 FireShiv Shorthop Velocity = 6
                    }
                }

            }
            Util.PlaySound("Play_engi_M2_throw", gameObject);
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
            return InterruptPriority.PrioritySkill;
        }
    }
}