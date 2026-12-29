using BanditReloadedReloaded;
using EntityStates;
using RoR2;
using RoR2.Projectile;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EntityStates.BanditReloadedReloaded
{
    public class DynamiteToss : BaseState
    {
        public static GameObject projectilePrefab;
        public static float damageCoefficient = 7f;
        public static float baseDuration = 0.3f;
        private float duration;

        public override void OnEnter()
        {
            base.OnEnter();
            duration = baseDuration / attackSpeedStat;
            Ray aimRay = GetAimRay();
            StartAimMode(aimRay, 2f, false);
            PlayAnimation("Gesture, Additive", "FireRevolver");
            PlayAnimation("Gesture, Override", "FireRevolver");
            Util.PlaySound("Play_engi_M2_throw", base.gameObject);
            if (isAuthority)
            {
                if (characterMotor && !characterMotor.isGrounded)
                {
                    characterMotor.velocity = new Vector3(characterMotor.velocity.x, Mathf.Max(characterMotor.velocity.y, 6), characterMotor.velocity.z);   //Bandit2 FireShiv Shorthop Velocity = 6
                }

                ProjectileManager.instance.FireProjectile(GetProjectilePrefab(),
                    aimRay.origin, Util.QuaternionSafeLookRotation(aimRay.direction), base.gameObject,
                    damageStat * GetDamageCoefficient(), 0f, RollCrit(),
                    DamageColorIndex.Default, null, -1f,
                    (DamageTypeCombo)DamageType.IgniteOnHit | DamageSource.Special);
            }
        }
        protected virtual float GetDamageCoefficient()
        {
            return damageCoefficient;
        }

        protected virtual GameObject GetProjectilePrefab()
        {
            return projectilePrefab;
        }
        public override void FixedUpdate()
        {
            base.FixedUpdate();
            if (fixedAge >= duration && isAuthority)
            {
                outer.SetNextStateToMain();
                return;
            }
        }

        public override InterruptPriority GetMinimumInterruptPriority()
        {
            if (inputBank && inputBank.skill4.down)
            {
                return InterruptPriority.PrioritySkill;
            }
            return InterruptPriority.Skill;
        }
    }
}