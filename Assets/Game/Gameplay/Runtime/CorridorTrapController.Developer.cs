namespace TwinEdge.Gameplay
{
    internal sealed partial class CorridorTrapController
    {
        internal bool DeveloperHoldAdmissions => game.DeveloperHoldAdmissions;
        internal double DeveloperDensity => game.DeveloperDensityPercent / 100d;

        internal bool SetDeveloperSchedule(bool hold, byte density)
        {
            if (!V3DeveloperSession.CanModify(game) || scheduler == null) return false;
            game.SetDeveloperScheduleState(hold, density);
            scheduler.DeveloperDensityScale = density / 100d;
            return true;
        }

        internal void ClearDeveloperSchedule()
        {
            if (scheduler != null) scheduler.DeveloperDensityScale = 1;
        }

        internal bool StartDeveloperHall() =>
            V3DeveloperSession.CanModify(game) && game.Phase == FoundationPhase.Return && lifecycle.FirstDoorCrossing();

        internal bool FireDeveloperTrap(CorridorTrapKind kind, int tileId)
        {
            if (!V3DeveloperSession.CanModify(game) || State != CorridorLifecycle.Running || scheduler == null ||
                (uint)(tileId - 1) >= (uint)layout.tiles.Length || !System.Enum.IsDefined(typeof(CorridorTrapKind), kind)) return false;
            int index = tileId - 1;
            var tile = layout.tiles[index];
            var prior = scheduler.ActivationAt(index);
            double warning = lastServerTick + CorridorTrapScheduler.ScheduleLead;
            if (!supportCheck(index) || prior.RestEnd > lastServerTick ||
                CorridorTrapDefinition.Weight(kind, tile) <= 0 || SafetyCost(index, warning) > 0) return false;
            var activation = new CorridorTrapActivation(kind, tile, game.MatchIdentity, epoch,
                prior.Revision + 1, warning, seed ^ (uint)tileId ^ prior.Revision);
            if (!Admit(activation)) return false;
            scheduler.RecordFixtureActivation(activation);
            return true;
        }

    }
}
