using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SAIN.Components;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;
using static SAIN.Helpers.Shoot;

namespace SAIN.Patches.Shoot.RateOfFire
{
    public class FullAutoPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ShootData), nameof(ShootData.method_6));
        }

        [PatchPrefix]
        public static bool PatchPrefix(ShootData __instance)
        {
            if (SAINPlugin.IsBotExluded(__instance.Owner))
            {
                return true;
            }
            if (__instance.Owner.AimingManager.CurrentAiming == null)
            {
                return true;
            }

            Weapon weapon = __instance.Owner.WeaponManager.CurrentWeapon;

            if (weapon.SelectedFireMode == Weapon.EFireMode.fullauto)
            {
                float distance = __instance.Owner.AimingManager.CurrentAiming.LastDist2Target;
                float scaledDistance = FullAutoBurstLength(__instance.Owner, distance);

                __instance.NextFingerUpTime = scaledDistance + Time.time;

                return false;
            }

            __instance.NextFingerUpTime = 0.001f + Time.time;

            return true;
        }
    }

    public class SemiAutoPatch3 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass465), nameof(GClass465.method_0));
        }

        [PatchPostfix]
        public static void PatchPostfix(BotOwner ___BotOwner_0, ref float __result)
        {
            if (SAINPlugin.IsBotExluded(___BotOwner_0))
            {
                return;
            }
            if (BotManagerComponent.Instance.GetSAIN(___BotOwner_0, out var component))
            {
                __result = component.Info.WeaponInfo.Firerate.SemiAutoROF();
            }
        }
    }

    public class SemiAutoPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass465), nameof(GClass465.method_1));
        }

        [PatchPostfix]
        public static void PatchPostfix(BotOwner ___BotOwner_0, ref float __result)
        {
            if (SAINPlugin.IsBotExluded(___BotOwner_0))
            {
                return;
            }
            if (BotManagerComponent.Instance.GetSAIN(___BotOwner_0, out var component))
            {
                __result = component.Info.WeaponInfo.Firerate.SemiAutoROF();
            }
        }
    }

    public class SemiAutoPatch2 : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass465), nameof(GClass465.method_6));
        }

        [PatchPostfix]
        public static void PatchPostfix(BotOwner ___BotOwner_0, ref float __result)
        {
            if (SAINPlugin.IsBotExluded(___BotOwner_0))
            {
                return;
            }
            if (BotManagerComponent.Instance.GetSAIN(___BotOwner_0, out var component))
            {
                __result = component.Info.WeaponInfo.Firerate.SemiAutoROF();
            }
        }
    }
}