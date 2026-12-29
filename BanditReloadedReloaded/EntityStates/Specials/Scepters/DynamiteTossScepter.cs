using UnityEngine;
using BanditReloadedReloaded;

namespace EntityStates.BanditReloadedReloaded
{
    public class DynamiteTossScepter : DynamiteToss
    {
        protected override float GetDamageCoefficient()
        {
            return 10.5f;
        }
        protected override GameObject GetProjectilePrefab()
        {
            return BanditProjectiles.ClassicBanditScepterDynamite;
        }
    }
}