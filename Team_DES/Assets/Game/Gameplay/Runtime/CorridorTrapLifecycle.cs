namespace TwinEdge.Gameplay
{
    public enum CorridorLifecycle : byte { Inactive, Running, Paused, Stopped }
    public enum CorridorRoute : byte { None, Hall, Sewer }

    /// <summary>Match-scoped progress for the two approved slots.</summary>
    public sealed class CorridorTrapLifecycle
    {
        readonly CorridorRoute[] route = new CorridorRoute[2];
        readonly bool[] endpoint = new bool[2];
        bool reentry;
        byte bridge;

        public CorridorLifecycle State { get; private set; }
        public uint Epoch { get; private set; }
        public byte Completed { get; private set; }
        public byte Bridge => bridge;
        public byte RouteProgress => (byte)(SlotProgress(0) | SlotProgress(1) << 3);

        int SlotProgress(int slot) => (int)route[slot] | (endpoint[slot] ? 4 : 0);
        internal bool HasRoute(int slot, CorridorRoute path) => route[slot] == path;
        internal bool ReachedEndpoint(int slot) => endpoint[slot];

        public bool FirstDoorCrossing()
        {
            if (State != CorridorLifecycle.Inactive) return false;
            Start();
            return true;
        }

        public void Enter(int slot, CorridorRoute path)
        {
            Completed &= (byte)~(1 << slot);
            route[slot] = path;
            endpoint[slot] = false;
            if (path == CorridorRoute.Hall) reentry = true;
        }

        public void ReenterFromExit(int slot)
        {
            Completed &= (byte)~(1 << slot);
            Cancel(slot);
            reentry = true;
        }

        public void End(int slot, CorridorRoute path)
        {
            if (route[slot] == path) endpoint[slot] = true;
        }

        public void Merge(int slot)
        {
            if (!endpoint[slot]) return;
            Completed |= (byte)(1 << slot);
            Cancel(slot);
        }

        public void Cancel(int slot)
        {
            route[slot] = CorridorRoute.None;
            endpoint[slot] = false;
        }

        public void ApproveBridge(int slot) => bridge |= (byte)(1 << slot);

        public bool Resolve()
        {
            bool entered = reentry;
            reentry = false;
            if (State is CorridorLifecycle.Inactive or CorridorLifecycle.Stopped) return false;
            if (bridge == 3)
            {
                State = CorridorLifecycle.Stopped;
                return true;
            }
            if (entered && State == CorridorLifecycle.Paused)
            {
                Start();
                return true;
            }
            if (State == CorridorLifecycle.Running && Completed == 3 && !entered)
            {
                State = CorridorLifecycle.Paused;
                return true;
            }
            return false;
        }

        void Start()
        {
            State = CorridorLifecycle.Running;
            Epoch++;
        }
    }
}
