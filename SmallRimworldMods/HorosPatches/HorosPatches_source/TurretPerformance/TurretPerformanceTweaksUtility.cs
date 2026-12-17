using RimWorld;
using Verse;
using Verse.AI;

namespace HoroTweaks.TurretPerformance
{
    public static class TurretPerformanceTweaksUtility
    {
        public static bool IsDangerPresent(Map map)
        {
            bool flag = map == null;
            bool flag2;
            if (flag)
            {
                flag2 = true;
            }
            else
            {
                MapComponent_TurretPerformanceTweaks component = map.GetComponent<MapComponent_TurretPerformanceTweaks>();
                bool flag3 = component == null;
                flag2 = flag3 || component.DangerPresent;
            }
            return flag2;
        }

        public static int GetLastFullScanTick(Map map, Building_TurretGun turret)
        {
            bool flag = map == null || turret == null;
            int num;
            if (flag)
            {
                num = 0;
            }
            else
            {
                MapComponent_TurretPerformanceTweaks component = map.GetComponent<MapComponent_TurretPerformanceTweaks>();
                bool flag2 = component == null;
                if (flag2)
                {
                    num = 0;
                }
                else
                {
                    num = component.GetLastFullScanTick(turret);
                }
            }
            return num;
        }

        public static void SetLastFullScanTick(Map map, Building_TurretGun turret, int tick)
        {
            bool flag = map == null || turret == null;
            if (!flag)
            {
                MapComponent_TurretPerformanceTweaks component = map.GetComponent<MapComponent_TurretPerformanceTweaks>();
                bool flag2 = component == null;
                if (!flag2)
                {
                    component.SetLastFullScanTick(turret, tick);
                }
            }
        }

        public static bool IsTargetStillValid(Building_TurretGun turret, LocalTargetInfo target)
        {
            bool flag = turret == null;
            bool flag2;
            if (flag)
            {
                flag2 = false;
            }
            else
            {
                bool flag3 = !target.IsValid || !target.HasThing;
                if (flag3)
                {
                    flag2 = false;
                }
                else
                {
                    Thing thing = target.Thing;
                    bool flag4 = thing.Destroyed || !thing.Spawned;
                    if (flag4)
                    {
                        flag2 = false;
                    }
                    else
                    {
                        Map map = turret.Map;
                        bool flag5 = map == null || thing.Map != map;
                        if (flag5)
                        {
                            flag2 = false;
                        }
                        else
                        {
                            Verb attackVerb = turret.AttackVerb;
                            bool flag6 = attackVerb == null || !attackVerb.Available();
                            if (flag6)
                            {
                                flag2 = false;
                            }
                            else
                            {
                                bool flag7 = !attackVerb.CanHitTargetFrom(turret.Position, target);
                                if (flag7)
                                {
                                    flag2 = false;
                                }
                                else
                                {
                                    Faction faction = turret.Faction;
                                    bool flag8 = faction != null;
                                    if (flag8)
                                    {
                                        IAttackTarget attackTarget = thing as IAttackTarget;
                                        bool flag9 = attackTarget != null;
                                        if (flag9)
                                        {
                                            bool flag10 = !GenHostility.IsActiveThreatTo(attackTarget, faction, true, false);
                                            if (flag10)
                                            {
                                                return false;
                                            }
                                        }
                                        else
                                        {
                                            bool flag11 = !GenHostility.HostileTo(thing, faction);
                                            if (flag11)
                                            {
                                                return false;
                                            }
                                        }
                                    }
                                    bool flag12 = VerbUtility.IsIncendiary_Ranged(attackVerb) && FireUtility.IsBurning(thing);
                                    if (flag12)
                                    {
                                        flag2 = false;
                                    }
                                    else
                                    {
                                        bool flag13 = VerbUtility.ProjectileFliesOverhead(attackVerb);
                                        bool flag14 = turret.def != null && turret.def.building != null && turret.def.building.IsMortar;
                                        bool flag15 = (flag13 || flag14) && GridsUtility.Roofed(thing.Position, map);
                                        if (flag15)
                                        {
                                            RoofDef roof = GridsUtility.GetRoof(thing.Position, map);
                                            bool flag16 = roof != null && roof.isThickRoof;
                                            if (flag16)
                                            {
                                                return false;
                                            }
                                        }
                                        flag2 = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return flag2;
        }

        public const int DangerCheckIntervalTicks = 500;

        public const int FullScanIntervalTicks = 60;
    }
}
