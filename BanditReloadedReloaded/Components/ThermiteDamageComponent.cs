using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.Networking;

namespace BanditReloadedReloaded
{
    [RequireComponent(typeof(ProjectileDamage), typeof(ProjectileController))]
    public class ThermiteDamageComponent : MonoBehaviour
    {
        public float blastRadius = 3f;
        public float ticksPerSecond = 2f;
        public GameObject blastEffectPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/Effects/ImpactEffects/ExplosionVFX");

        private bool stuckOnce;
        private float timer;

        private ProjectileDamage projectileDamage;
        private ProjectileController projectileController;
        private ProjectileStickOnImpact psi;

        private void OnEnable()
        {
            if (!projectileDamage) projectileDamage = GetComponent<ProjectileDamage>();
            if (!projectileController) projectileController = GetComponent<ProjectileController>();

            psi = GetComponent<ProjectileStickOnImpact>();
            if (psi)
            {
                stuckOnce = psi.stuck;
            }
            else
            {
                stuckOnce = true;
            }
        }

        private void FixedUpdate()
        {
            if (!NetworkServer.active) return;

            if (!stuckOnce && psi.stuck) stuckOnce = true;

            timer += Time.fixedDeltaTime;
            if (timer >= 1f / ticksPerSecond)
            {
                timer = 0f;
                DoBlastAttackServer();
            }
        }

        public void DoBlastAttackServer()
        {
            if (!stuckOnce) return;
            DamageTypeCombo damageType = DamageType.Generic;
            damageType.damageSource = DamageSource.Special;
            new BlastAttack()
            {
                attacker = projectileController.owner,
                baseDamage = projectileDamage.damage / ticksPerSecond,
                baseForce = 0f,
                bonusForce = Vector3.zero,
                crit = projectileDamage.crit,
                damageType = DamageType.Generic,
                position = transform.position,
                falloffModel = BlastAttack.FalloffModel.None,
                inflictor = gameObject,
                procChainMask = default,
                procCoefficient = 1f,
                radius = blastRadius,
                damageColorIndex = DamageColorIndex.Default,
                teamIndex = projectileController.teamFilter ? projectileController.teamFilter.teamIndex : TeamIndex.None,
            }.Fire();

            if (blastEffectPrefab)
            {
                EffectManager.SpawnEffect(blastEffectPrefab, new EffectData()
                {
                    origin = transform.position,
                    scale = blastRadius
                }, true);
            }
        }
    }
}