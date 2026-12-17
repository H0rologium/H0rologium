using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using Verse;
using Verse.AI;
using HoroTweaks.TurretPerformance;

namespace HoroTweaks
{
    public class HarmonyPatches
    {
        public HarmonyPatches()
        {
            Log.Message("[HoroTweaks] Constructing Patches");
            return;
        }


        [StaticConstructorOnStartup]
        public static class HarmonyInit
        {
            static HarmonyInit()
            {
                HarmonyInit.harmonyInstance.PatchAll(Assembly.GetExecutingAssembly());
            }

            public static Harmony harmonyInstance = new Harmony("HoroTweaks.HoroTweaks_HarmonyPatches");
        }


    }
    #region Patches
    [HarmonyPatch(typeof(FloatMenuMakerMap), "AddHumanlikeOrders")]
    public static class Patch_FloatMenu
    {
        public static void Postfix(Vector3 clickPos, Pawn pawn, List<FloatMenuOption> opts)
        {
            if (!CaravanFormingUtility.IsFormingCaravan(pawn) && pawn.Map.IsPlayerHome)
            {
                using (IEnumerator<Thing> enumerator = GridsUtility.GetItems(IntVec3Utility.ToIntVec3(clickPos), pawn.Map).GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        Thing item = enumerator.Current;
                        if (item.def.EverHaulable && item.def.orderedTakeGroup == null)
                        {
                            if (!ReachabilityUtility.CanReach(pawn, item, Verse.AI.PathEndMode.ClosestTouch, Danger.Deadly, false, false, 0))
                            {
                                opts.Add(new FloatMenuOption(TranslatorFormattedStringExtensions.Translate("CannotPickUp", item.Label, item) + ": " + Translator.Translate("NoPath").CapitalizeFirst(), null, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
                            }
                            else if (MassUtility.WillBeOverEncumberedAfterPickingUp(pawn, item, 1))
                            {
                                opts.Add(new FloatMenuOption(TranslatorFormattedStringExtensions.Translate("CannotPickUp", item.Label, item) + ": " + Translator.Translate("TooHeavy"), null, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
                            }
                            else if (item.stackCount == 1)
                            {
                                opts.Add(FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(TranslatorFormattedStringExtensions.Translate("PickUpOne", item.LabelNoCount, item), delegate
                                {
                                    ForbidUtility.SetForbidden(item, false, false);
                                    Job job = JobMaker.MakeJob(JobDefOf.TakeInventory, item);
                                    job.count = 1;
                                    job.checkEncumbrance = true;
                                    job.takeInventoryDelay = 120;
                                    pawn.jobs.TryTakeOrderedJob(job, new JobTag?(0), false);
                                }, MenuOptionPriority.High, null, null, 0f, null, null, true, 0), pawn, item, "ReservedBy", null));
                            }
                            else
                            {
                                if (MassUtility.WillBeOverEncumberedAfterPickingUp(pawn, item, item.stackCount))
                                {
                                    opts.Add(new FloatMenuOption(TranslatorFormattedStringExtensions.Translate("CannotPickUpAll", item.Label, item) + ": " + Translator.Translate("TooHeavy"), null, MenuOptionPriority.Default, null, null, 0f, null, null, true, 0));
                                }
                                else
                                {
                                    opts.Add(FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(TranslatorFormattedStringExtensions.Translate("PickUpAll", item.Label, item), delegate
                                    {
                                        ForbidUtility.SetForbidden(item, false, false);
                                        Job job2 = JobMaker.MakeJob(JobDefOf.TakeInventory, item);
                                        job2.count = item.stackCount;
                                        job2.checkEncumbrance = true;
                                        job2.takeInventoryDelay = 120;
                                        pawn.jobs.TryTakeOrderedJob(job2, new JobTag?(0), false);
                                    }, MenuOptionPriority.High, null, null, 0f, null, null, true, 0), pawn, item, "ReservedBy", null));
                                }
                                opts.Add(FloatMenuUtility.DecoratePrioritizedTask(new FloatMenuOption(TranslatorFormattedStringExtensions.Translate("PickUpSome", item.LabelNoCount, item), delegate
                                {
                                    int num = Mathf.Min(MassUtility.CountToPickUpUntilOverEncumbered(pawn, item), item.stackCount);
                                    Dialog_Slider dialog_Slider = new Dialog_Slider(TranslatorFormattedStringExtensions.Translate("PickUpCount", item.LabelNoCount, item), 1, num, delegate (int count)
                                    {
                                        ForbidUtility.SetForbidden(item, false, false);
                                        Job job3 = JobMaker.MakeJob(JobDefOf.TakeInventory, item);
                                        job3.count = count;
                                        job3.checkEncumbrance = true;
                                        job3.takeInventoryDelay = 120;
                                        pawn.jobs.TryTakeOrderedJob(job3, new JobTag?(0), false);
                                    }, int.MinValue, 1f);
                                    Find.WindowStack.Add(dialog_Slider);
                                }, MenuOptionPriority.High, null, null, 0f, null, null, true, 0), pawn, item, "ReservedBy", null));
                            }
                        }
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(Building_TurretGun))]
    [HarmonyPatch("TryFindNewTarget")]
    public static class Patch_Building_TurretGun_TryFindNewTarget
    {
        public static bool Prefix(Building_TurretGun __instance, ref LocalTargetInfo __result)
        {
            bool flag = __instance == null;
            bool flag2;
            if (flag)
            {
                flag2 = true;
            }
            else
            {
                Map map = __instance.Map;
                bool flag3 = map == null;
                if (flag3)
                {
                    flag2 = true;
                }
                else
                {
                    LocalTargetInfo currentTarget = __instance.CurrentTarget;
                    bool flag4 = TurretPerformanceTweaksUtility.IsTargetStillValid(__instance, currentTarget);
                    if (flag4)
                    {
                        __result = currentTarget;
                        flag2 = false;
                    }
                    else
                    {
                        int ticksGame = Find.TickManager.TicksGame;
                        int lastFullScanTick = TurretPerformanceTweaksUtility.GetLastFullScanTick(map, __instance);
                        bool flag5 = ticksGame - lastFullScanTick < 60;
                        if (flag5)
                        {
                            __result = LocalTargetInfo.Invalid;
                            flag2 = false;
                        }
                        else
                        {
                            TurretPerformanceTweaksUtility.SetLastFullScanTick(map, __instance, ticksGame);
                            flag2 = true;
                        }
                    }
                }
            }
            return flag2;
        }

        [HarmonyPatch(typeof(Building_TurretGun))]
        [HarmonyPatch("TryStartShootSomething")]
        public static class Patch_Building_TurretGun_TryStartShootSomething
        {
            // Token: 0x06000013 RID: 19 RVA: 0x000027D0 File Offset: 0x000009D0
            public static bool Prefix(Building_TurretGun __instance, bool canBeginBurstImmediately)
            {
                bool flag = __instance == null;
                bool flag2;
                if (flag)
                {
                    flag2 = true;
                }
                else
                {
                    Map map = __instance.Map;
                    bool flag3 = map == null;
                    if (flag3)
                    {
                        flag2 = true;
                    }
                    else
                    {
                        bool isValid = __instance.ForcedTarget.IsValid;
                        if (isValid)
                        {
                            flag2 = true;
                        }
                        else
                        {
                            bool flag4 = !TurretPerformanceTweaksUtility.IsDangerPresent(map);
                            if (flag4)
                            {
                                flag2 = false;
                            }
                            else
                            {
                                flag2 = true;
                            }
                        }
                    }
                }
                return flag2;
            }
        }
    }
    #endregion
}
