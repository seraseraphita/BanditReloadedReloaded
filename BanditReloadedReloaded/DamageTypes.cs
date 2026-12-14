using R2API;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;
using System;

namespace BanditReloadedReloaded
{
    public class DamageTypes
    {
        public static bool initialized = false;
        public static DamageAPI.ModdedDamageType ClassicBanditBuffOnKill;
        public static void Initialize()
        {
            if (initialized) return;

            ClassicBanditBuffOnKill = DamageAPI.ReserveDamageType();

            initialized = true;
        }
    }

}