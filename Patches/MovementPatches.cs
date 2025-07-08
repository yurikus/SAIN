using Comfort.Common;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using SAIN.Preset.GlobalSettings;
using SAIN.SAINComponent;
using SPT.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace SAIN.Patches.Movement
{
    /// <summary>
    /// Disables the check for is ai in movement context. could break things in the future
    /// </summary>
    public class MovementContextIsAIPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.PropertyGetter(typeof(MovementContext), nameof(MovementContext.IsAI));
        }

        [PatchPrefix]
        public static bool Patch(ref bool __result)
        {
            __result = false;
            return false;
        }
    }

    public class GlobalLookPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BotGlobalLookData), nameof(BotGlobalLookData.Update));
        }

        [PatchPostfix]
        public static void PatchPrefix(BotGlobalLookData __instance)
        {
            __instance.SHOOT_FROM_EYES = false;
        }
    }

    public class GlobalShootSettingsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BotGlobalShootData), nameof(BotGlobalShootData.Update));
        }

        [PatchPostfix]
        public static void PatchPrefix(BotGlobalShootData __instance)
        {
            __instance.CAN_STOP_SHOOT_CAUSE_ANIMATOR = false;
            __instance.MAX_DIST_COEF = 100f;
        }
    }

    public class StopShootCauseAnimatorPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ShootData), nameof(ShootData.method_1));
        }

        [PatchPostfix]
        public static bool PatchPostfix(EPlayerState nextstate, ShootData __instance)
        {
            switch (nextstate)
            {
                case EPlayerState.Jump:
                case EPlayerState.FallDown:
                case EPlayerState.Pickup:
                case EPlayerState.Open:
                case EPlayerState.Close:
                case EPlayerState.Unlock:
                case EPlayerState.DoorInteraction:
                case EPlayerState.Prone2Stand:
                case EPlayerState.Transit2Prone:
                    __instance.CanShootByState = true;
                    return false;

                default:
                    break;
            }
            return true;
        }
    }

    public class PoseStaminaPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.ConsumePoseLevelChange));
        }

        [PatchPrefix]
        public static bool PatchPrefix(PlayerPhysicalClass __instance)
        {
            if (__instance.Player_0.IsAI)
            {
                return false;
            }
            return true;
        }
    }

    /// <summary>
    /// Disable specific functions in Manual Update that might be causing erratic movement in sain bots.
    /// </summary>
    public class BotMoverManualUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BotMover), nameof(BotMover.ManualUpdate));
        }

        [PatchPrefix]
        public static bool PatchPrefix(BotMover __instance, BotOwner ___BotOwner_0)
        {
            if (!SAINEnableClass.IsBotInCombat(___BotOwner_0))
            {
                return true;
            }
            __instance.LocalAvoidance.DropOffset();
            __instance.PositionOnWayInner = ___BotOwner_0.Position;

            //__instance.method_16();
            //__instance.method_15();
            __instance.method_14();
            //__instance.LocalAvoidance.ManualUpdate();
            return false;
        }
    }

    /// <summary>
    /// Disable specific functions in Manual Update that might be causing erratic movement in sain bots if they are in combat.
    /// </summary>
    public class BotMoverManualFixedUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BotMover), nameof(BotMover.ManualFixedUpdate));
        }

        [PatchPrefix]
        public static bool PatchPrefix(BotMover __instance, BotOwner ___BotOwner_0)
        {
            if (SAINEnableClass.IsBotInCombat(___BotOwner_0))
            {
                return false;
            }
            return true;
        }
    }

    public class AimStaminaPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PlayerPhysicalClass), nameof(PlayerPhysicalClass.Aim));
        }

        [PatchPrefix]
        public static bool PatchPrefix(PlayerPhysicalClass __instance)
        {
            if (__instance.Player_0.IsAI)
            {
                return false;
            }
            return true;
        }
    }

    public class CrawlPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GClass501), nameof(GClass501.method_0));
        }

        [PatchPrefix]
        public static bool PatchPrefix(GClass501 __instance, BotOwner ___BotOwner_0, Vector3 pos, bool slowAtTheEnd, bool getUpWithCheck)
        {
            if (!SAINEnableClass.IsBotInCombat(___BotOwner_0))
            {
                return true;
            }
            if (___BotOwner_0.BotLay.IsLay &&
                getUpWithCheck)
            {
                Vector3 vector = pos - ___BotOwner_0.Mover.PositionOnWay;
                if (vector.y < 0.5f)
                {
                    vector.y = 0f;
                }
                if (vector.sqrMagnitude > 0.2f)
                {
                    ___BotOwner_0.BotLay.GetUp(getUpWithCheck);
                }
                if (___BotOwner_0.BotLay.IsLay)
                {
                    return false;
                }
            }
            ___BotOwner_0.WeaponManager.Stationary.StartMove();
            __instance.SlowAtTheEnd = slowAtTheEnd;
            return false;
        }
    }

    public class EncumberedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BasePhysicalClass), nameof(BasePhysicalClass.UpdateWeightLimits));
        }

        [PatchPrefix]
        public static bool PatchPrefix(BasePhysicalClass __instance)
        {
            //if (___bool_7)
            //{
            //    return true;
            //}
            IPlayer player = __instance.IobserverToPlayerBridge_0.iPlayer;
            if (player == null)
            {
                Logger.LogWarning($"Player is Null, can't set weight limits for AI.");
                return true;
            }
            if (!player.IsAI)
            {
                return true;
            }
            if (SAINPlugin.IsBotExluded(player.AIData.BotOwner))
            {
                return true;
            }

            // Copy Pasted from original EFT code, there is a check to not enable weight limits for AI
            var stamina = Singleton<BackendConfigSettingsClass>.Instance.Stamina;
            float d = __instance.IobserverToPlayerBridge_0.Skills.CarryingWeightRelativeModifier * __instance.IobserverToPlayerBridge_0.iPlayer.HealthController.CarryingWeightRelativeModifier;
            Vector2 b = new Vector2(__instance.IobserverToPlayerBridge_0.iPlayer.HealthController.CarryingWeightAbsoluteModifier, __instance.IobserverToPlayerBridge_0.iPlayer.HealthController.CarryingWeightAbsoluteModifier);
            BackendConfigSettingsClass.InertiaSettings inertia = Singleton<BackendConfigSettingsClass>.Instance.Inertia;
            Vector3 b2 = new Vector3(inertia.InertiaLimitsStep * (float)__instance.IobserverToPlayerBridge_0.Skills.Strength.SummaryLevel, inertia.InertiaLimitsStep * (float)__instance.IobserverToPlayerBridge_0.Skills.Strength.SummaryLevel, 0f);
            __instance.BaseInertiaLimits = inertia.InertiaLimits + b2;
            __instance.WalkOverweightLimits = stamina.WalkOverweightLimits * d + b;
            __instance.BaseOverweightLimits = stamina.BaseOverweightLimits * d + b;
            __instance.SprintOverweightLimits = stamina.SprintOverweightLimits * d + b;
            __instance.WalkSpeedOverweightLimits = stamina.WalkSpeedOverweightLimits * d + b;
            // End of CopyPaste

            return false;
        }
    }

    /*public class DoorOpenerPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(BotDoorOpener), nameof(BotDoorOpener.ManualUpdate));
        }

        [PatchPrefix]
        public static bool PatchPrefix(BotDoorOpener __instance)
        {
            var settings = GlobalSettingsClass.Instance.General.Doors;
            if (settings.DisableAllDoors)
            {
                __result = false;
                return false;
            }
            if (settings.NewDoorOpening &&
                SAINEnableClass.GetSAIN(__instance.Owner, out var botComponent) &&
                botComponent.SAINLayersActive)
            {
                botComponent.DoorOpener.FindDoorsToOpen();
                return false;
            }
            return true;
        }
    }

    public class DoorDisabledPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(WorldInteractiveObject), nameof(WorldInteractiveObject.GetSqrDistanceToMyPlayer));
        }

        [PatchPrefix]
        public static bool PatchPrefix(WorldInteractiveObject __instance)
        {
            if (!__instance.enabled || !__instance.gameObject.activeInHierarchy)
            {
                return false;
            }
            return true;
        }
    }*/
}