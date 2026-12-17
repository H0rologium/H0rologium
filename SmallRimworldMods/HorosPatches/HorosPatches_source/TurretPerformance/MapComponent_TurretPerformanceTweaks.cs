using RimWorld;
using System.Collections.Generic;
using Verse;

namespace HoroTweaks.TurretPerformance
{
    public class MapComponent_TurretPerformanceTweaks : MapComponent
    {
        public bool DangerPresent
        {
            get
            {
                return this.dangerPresent;
            }
        }

        public MapComponent_TurretPerformanceTweaks(Map map)
            : base(map)
        {
        }

        public override void FinalizeInit()
        {
            base.FinalizeInit();
            this.UpdateDanger();
            this.lastDangerUpdateTick = Find.TickManager.TicksGame;
        }

        public override void MapComponentTick()
        {
            base.MapComponentTick();
            int ticksGame = Find.TickManager.TicksGame;
            bool flag = this.lastDangerUpdateTick < 0 || ticksGame - this.lastDangerUpdateTick >= 500;
            if (flag)
            {
                this.lastDangerUpdateTick = ticksGame;
                this.UpdateDanger();
            }
            bool flag2 = ticksGame % 2500 == 0;
            if (flag2)
            {
                this.CleanupDeadTurrets();
            }
        }

        public override void MapRemoved()
        {
            base.MapRemoved();
            this.lastFullScanTick.Clear();
        }

        public int GetLastFullScanTick(Building_TurretGun turret)
        {
            bool flag = turret == null;
            int num;
            if (flag)
            {
                num = 0;
            }
            else
            {
                int num2;
                bool flag2 = this.lastFullScanTick.TryGetValue(turret, out num2);
                if (flag2)
                {
                    num = num2;
                }
                else
                {
                    num = 0;
                }
            }
            return num;
        }

        public void SetLastFullScanTick(Building_TurretGun turret, int tick)
        {
            bool flag = turret == null;
            if (!flag)
            {
                this.lastFullScanTick[turret] = tick;
            }
        }

        private void UpdateDanger()
        {
            bool flag = GenHostility.AnyHostileActiveThreatToPlayer(this.map, false, false);
            bool flag2 = flag != this.dangerPresent;
            if (flag2)
            {
                this.dangerPresent = flag;
            }
            else
            {
                this.dangerPresent = flag;
            }
        }

        private void CleanupDeadTurrets()
        {
            bool flag = this.lastFullScanTick.Count == 0;
            if (!flag)
            {
                List<Building_TurretGun> list = null;
                foreach (KeyValuePair<Building_TurretGun, int> keyValuePair in this.lastFullScanTick)
                {
                    Building_TurretGun key = keyValuePair.Key;
                    bool flag2 = key == null || ThingUtility.DestroyedOrNull(key) || key.Map != this.map;
                    if (flag2)
                    {
                        bool flag3 = list == null;
                        if (flag3)
                        {
                            list = new List<Building_TurretGun>();
                        }
                        list.Add(key);
                    }
                }
                bool flag4 = list != null;
                if (flag4)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        this.lastFullScanTick.Remove(list[i]);
                    }
                }
            }
        }

        private bool dangerPresent;
        private int lastDangerUpdateTick = -1;
        private readonly Dictionary<Building_TurretGun, int> lastFullScanTick = new Dictionary<Building_TurretGun, int>();
    }
}
