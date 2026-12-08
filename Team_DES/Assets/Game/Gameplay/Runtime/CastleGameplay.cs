using TwinEdge.Audio;
using System;
using TwinEdge.Levels;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TwinEdge.Gameplay
{
    [RequireComponent(typeof(GameStateManager), typeof(RespawnManager))]
    public sealed partial class CastleGameplay : NetworkBehaviour
    {
        internal enum Action : byte { Pad, ReadHint, Signal, ClearSignal, Collect, Keypad, SewerPad, ClearSewer }

        internal struct ParticipantProgress : INetworkSerializable, IEquatable<ParticipantProgress>
        {
            public int Revision, SewerLength;
            public bool Injured;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref Revision);
                serializer.SerializeValue(ref SewerLength);
                serializer.SerializeValue(ref Injured);
            }

            public bool Equals(ParticipantProgress other) => Revision == other.Revision &&
                SewerLength == other.SewerLength && Injured == other.Injured;
        }

        internal struct PuzzleProgress : INetworkSerializable, IEquatable<PuzzleProgress>
        {
            public int Revision, Steps, Feedback;
            public byte PressedGlyphs;

            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref Revision);
                serializer.SerializeValue(ref Steps);
                serializer.SerializeValue(ref Feedback);
                serializer.SerializeValue(ref PressedGlyphs);
            }

            public bool Equals(PuzzleProgress other) => Revision == other.Revision && Steps == other.Steps &&
                Feedback == other.Feedback && PressedGlyphs == other.PressedGlyphs;
        }

        const int Stages = 4, Both = 3;
        internal static readonly string[] Glyphs = { "Rock", "Spike", "Water" };

        [SerializeField] bool randomizeNumbers = true;
        [SerializeField, Range(0, 9999)] int configuredA = 2718, configuredB = 6043;
        [SerializeField, Range(.1f, 1f)] float injuredSpeed = .55f;
        [SerializeField, Min(.1f)] float respawnGrace = 2f;
        [SerializeField] bool clearInjuryOnRespawn = true, clearInjuryOnExit = true;

        readonly NetworkVariable<int> stage = new(), signal = new(), collected = new(), accepted = new(), crossed = new();
        readonly NetworkVariable<int> solvedGlyphs = new();
        readonly NetworkVariable<bool> sewerOpen = new();
        readonly NetworkVariable<double> returnStart = new();
        readonly NetworkVariable<ulong> clientSlot0 = new(ulong.MaxValue), clientSlot1 = new(ulong.MaxValue);
        readonly byte[] answer = new byte[Stages * 3];
        readonly int[] numbers = new int[2];
        readonly double[] graceUntil = new double[2];
        readonly bool[] resumeAtCastle = new bool[2];
        readonly Crossing[] crossings = new Crossing[2];
        readonly ulong[] occupants = { ulong.MaxValue, ulong.MaxValue };
        readonly int[] occupantLives = new int[2];
        NetworkList<ParticipantProgress> participantProgress;
        NetworkList<PuzzleProgress> puzzleProgress;

        struct Crossing
        {
            public bool Armed;
            public Vector3 Last;
        }

        GameStateManager game;
        RespawnManager respawns;
        NetworkSpawnCoordinator spawns;
        FortressConfigV3 config;
        readonly Pose[] dockPoses = new Pose[2];
        Checkpoint outboundBasement, returnBasement;
        Scene boundScene;

        bool ready;

        public static CastleGameplay Current { get; private set; }
        internal int Stage => stage.Value;
        internal bool DoorOpen => accepted.Value == Both;
        internal bool PartitionsOpen => crossed.Value == Both;
        internal bool Returning => returnStart.Value > 0;
        internal bool SewerOpen => sewerOpen.Value;
        internal bool IsReady => ready;
        internal int Crossed => crossed.Value;
        internal int Signal => signal.Value;
        internal int SolvedCode(int index) => (solvedGlyphs.Value >> (index * 6)) & 63;
        internal Vector3 World(float x, float y, float z) => config.origin + new Vector3(x, y, z);
        internal double Now => NetworkManager.ServerTime.Time;
        internal int ParticipantSlot(ulong client) =>
            client == ulong.MaxValue ? -1 : client == clientSlot0.Value ? 0 : client == clientSlot1.Value ? 1 : -1;
        internal ParticipantProgress Progress(int slot) =>
            IsSpawned && (uint)slot < participantProgress.Count ? participantProgress[slot] : default;
        internal PuzzleProgress RoomProgress(CastleRole role) =>
            IsSpawned && (uint)RoleIndex(role) < puzzleProgress.Count ? puzzleProgress[RoleIndex(role)] : default;
        public float SpeedScale(PlayerMovement player) =>
            Returning && Contains(player.transform.position) && Progress(ParticipantSlot(player.OwnerClientId)).Injured ? injuredSpeed : 1;
        public bool SprintBlocked(PlayerMovement player) =>
            Returning && Contains(player.transform.position) && Progress(ParticipantSlot(player.OwnerClientId)).Injured;

        void Awake()
        {
            Current = this;
            game = GetComponent<GameStateManager>();
            respawns = GetComponent<RespawnManager>();
            participantProgress = new NetworkList<ParticipantProgress>();
            puzzleProgress = new NetworkList<PuzzleProgress>();
            selections = new NetworkList<RoleSelection>();
            activations = new NetworkList<double>();
            sewerPressTimes = new NetworkList<double>();
        }

        public override void OnDestroy()
        {
            if (Current == this) Current = null;
            if (labelMaterial != null) Destroy(labelMaterial);
            base.OnDestroy();
        }

        public override void OnNetworkSpawn()
        {
            ClearLocalPrivateState();
            for (int i = 0; i < traps.Length; i++)
            {
                if (traps[i] == null) continue;
                double start = !IsServer && i < activations.Count && activations[i] >= 0
                    ? activations[i] : double.NegativeInfinity;
                traps[i].Audio.Seed(Now, start, trapWarning);
            }
            stage.OnValueChanged += OnPuzzleStageAudio;
            accepted.OnValueChanged += OnCastleDoorAudio;
            sewerOpen.OnValueChanged += OnSewerDoorAudio;
            if (!IsServer) return;
            spawns = NetworkManager.GetComponent<NetworkSpawnCoordinator>();
            stage.Value = signal.Value = collected.Value = accepted.Value = crossed.Value = 0;
            solvedGlyphs.Value = 0;
            returnStart.Value = 0;
            sewerOpen.Value = false;
            clientSlot0.Value = clientSlot1.Value = ulong.MaxValue;
            participantProgress.Clear();
            puzzleProgress.Clear();
            selections.Clear();
            rolesLocked.Value = false;
            sewerPressTimes.Clear();
            foreach (string glyph in Glyphs) sewerPressTimes.Add(-1);
            for (int slot = 0; slot < 2; slot++)
            {
                participantProgress.Add(default);
                puzzleProgress.Add(default);
                selections.Add(default);
                occupants[slot] = ulong.MaxValue;
                crossings[slot] = default;
                graceUntil[slot] = 0;
                resumeAtCastle[slot] = false;
                numbers[slot] = randomizeNumbers ? UnityEngine.Random.Range(0, 10000) : slot == 0 ? configuredA : configuredB;
            }
            if (randomizeNumbers)
                while (numbers[1] == numbers[0]) numbers[1] = UnityEngine.Random.Range(0, 10000);
            for (int offset = 0; offset < answer.Length; offset += 3)
            {
                for (byte i = 0; i < 3; i++) answer[offset + i] = i;
                for (int i = 2; i > 0; i--)
                {
                    int j = UnityEngine.Random.Range(0, i + 1);
                    (answer[offset + i], answer[offset + j]) = (answer[offset + j], answer[offset + i]);
                }
            }
            ResetTraps();
        }

        internal bool Contains(Vector3 position)
        {
            if (!ready) return false;
            Vector3 p = position - config.origin;
            return p.y >= -3 && p.z >= config.keep.yMin - 5 && p.z <= config.keep.yMax + 5 &&
                p.x >= config.keep.xMin - 1 && p.x <= config.keep.xMax + 1 && p.y <= 13;
        }

        internal bool TryResume(int slot, out Pose pose, out string label)
        {
            pose = default;
            label = null;
            if (!ready || !IsServer || slot < 0 || slot >= resumeAtCastle.Length || !resumeAtCastle[slot]) return false;
            pose = Returning ? ReturnPose(slot) : DockPose(slot);
            label = Returning ? "Castle basement door" : "Upper dock / castle rooms";
            return true;
        }

        internal bool DeveloperUnlockPuzzle()
        {
            if (!ready || !V3DeveloperSession.CanModify(game) || game.Phase != FoundationPhase.Outbound) return false;
            RecordSolvedPuzzle(crossBridge: false);
            return true;
        }

        internal void RecordSolvedPuzzle(bool crossBridge)
        {
            if (!IsServer) return;
            stage.Value = Stages;
            accepted.Value = Both;
            if (crossBridge) crossed.Value = Both;
            for (int i = 0; i < Stages; i++) solvedGlyphs.Value |= CodeForStage(i) << (i * 6);
        }

        internal Pose DeveloperDoor(int slot) => ReturnPose(slot);

        internal Pose DeveloperRoom(int room)
        {
            var space = puzzleRooms[0, room].plan.center;
            return new Pose(World(space.x, 0, space.y), Quaternion.identity);
        }
        Pose DockPose(int slot) => dockPoses[slot];

        Pose ReturnPose(int slot) => new(World(slot == 0 ? 2.3f : -2.3f, .15f, config.undergroundDoor.z + 4),
            Quaternion.Euler(0, 180, 0));

        internal bool AssignDeathCheckpoint(PlayerMovement player)
        {
            int slot = ParticipantSlot(player.OwnerClientId);
            if (!IsSpawned || !IsServer || slot < 0 || !Contains(player.transform.position)) return false;
            Checkpoint basement = game.Phase == FoundationPhase.Return ? returnBasement : outboundBasement;
            string checkpoint = player.GetComponent<GameplayCharacter>().CheckpointName.Value.ToString();
            bool reachedBasement = basement != null && checkpoint == basement.name ||
                commissionedReturn && Returning && checkpoint == CorridorTrapController.EntranceCheckpoint;
            if (!reachedBasement)
            {
                Pose pose = Returning ? ReturnPose(slot) : DockPose(slot);
                respawns.SetCheckpoint(player, pose.position, pose.rotation,
                    Returning ? "Castle basement door" : "Upper dock / castle rooms");
            }
            var p = participantProgress[slot];
            if (clearInjuryOnRespawn) p.Injured = false;
            p.SewerLength = 0;
            p.Revision++;
            participantProgress[slot] = p;
            ClearKeypadOccupant(RoleForSlot(slot));
            if (!rolesLocked.Value) SetRole(slot, CastleRole.Unassigned);
            ResetCrossing(slot);
            graceUntil[slot] = Now + respawnGrace;
            return true;
        }

        void Update()
        {
            if (!ready || !boundScene.isLoaded) return;
            if (IsSpawned && IsServer) TickServer();
            ApplyViews();
        }

        void TickServer()
        {
            for (int slot = 0; slot < 2; slot++)
            {
                var binding = slot == 0 ? clientSlot0 : clientSlot1;
                if (binding.Value == ulong.MaxValue || NetworkManager.ConnectedClients.ContainsKey(binding.Value)) continue;
                ClearKeypadOccupant(RoleForSlot(slot));
                if (!rolesLocked.Value) SetRole(slot, CastleRole.Unassigned);
                binding.Value = ulong.MaxValue;
                var p = participantProgress[slot];
                p.Revision++;
                p.SewerLength = 0;
                participantProgress[slot] = p;
                ResetCrossing(slot);
            }

            foreach (var peer in NetworkManager.ConnectedClientsList)
            {
                if (peer.PlayerObject == null || !spawns.TryGetSlot(peer.ClientId, out int slot) || slot >= 2) continue;
                var binding = slot == 0 ? clientSlot0 : clientSlot1;
                binding.Value = peer.ClientId;
                Vector3 position = peer.PlayerObject.transform.position;
                bool inside = Contains(position);
                var p = participantProgress[slot];
                if (game.CanPlay) resumeAtCastle[slot] = inside;
                if (clearInjuryOnExit && Returning && !inside && position.z < config.origin.z + config.keep.yMin - 5 && p.Injured)
                {
                    p.Injured = false;
                    participantProgress[slot] = p;
                }

                int lane = RoleIndex(RoleForSlot(slot));
                if (lane >= 0 && occupants[lane] == peer.ClientId &&
                    (!game.AcceptsGameplay || !Near(peer.PlayerObject, keypads[lane])))
                    occupants[lane] = ulong.MaxValue;
                if (!game.CanPlay) continue;
                if (game.Phase == FoundationPhase.Outbound && DoorOpen && !Returning)
                    TrackCrossing(slot, position - config.origin);
            }

            UpdateRoleSelections();
            if (!Returning && PartitionsOpen && game.Phase == FoundationPhase.Return)
                returnStart.Value = Now;
            if (!commissionedReturn && Returning && game.CanPlay) TickTrapDamage();
        }

        internal bool ApprovesCorridorDoorCrossing(Vector3 before, Vector3 after)
        {
            if (!ready || !IsServer || !Returning || !PartitionsOpen || !game.FirstGemPickupApproved ||
                game.Phase != FoundationPhase.Return || game.TransitionBlocksInput) return false;
            Vector3 threshold = config.origin + config.undergroundDoor;
            if (before.z <= threshold.z || after.z > threshold.z) return false;
            Vector3 at = Vector3.Lerp(before, after, (before.z - threshold.z) / (before.z - after.z));
            return Mathf.Abs(at.x - threshold.x) < 3.5f && at.y - threshold.y is >= -.3f and < 4f;
        }

        void ResetCrossing(int slot)
        {
            crossings[slot] = default;
            if (!PartitionsOpen) crossed.Value &= ~(1 << slot);
        }

        void TrackCrossing(int slot, Vector3 position)
        {
            if (PartitionsOpen) return;
            ref var track = ref crossings[slot];
            Vector3 delta = position - config.undergroundDoor;
            bool inOpening = Mathf.Abs(delta.x) < 3.5f && delta.y >= -.3f && delta.y < 4;
            if (inOpening && delta.z >= -3 && delta.z < -.6f)
            {
                track.Armed = true;
                crossed.Value &= ~(1 << slot);
            }
            if (!inOpening || Mathf.Abs(delta.z) > 4 || Vector3.Distance(track.Last, position) > 3f)
                track.Armed = inOpening && delta.z >= -3 && delta.z < -.6f;
            else if (track.Armed && delta.z >= .65f)
                crossed.Value |= 1 << slot;
            track.Last = position;
        }

        void ClearKeypadOccupant(CastleRole role)
        {
            int lane = RoleIndex(role);
            if (lane >= 0) occupants[lane] = ulong.MaxValue;
        }

        internal void InterruptContestServer(ulong client)
        {
            if (!IsSpawned || !IsServer) return;
            int slot = ParticipantSlot(client);
            int lane = RoleIndex(RoleForSlot(slot));
            if (lane < 0 || occupants[lane] != client || !TryCurrentCharacter(client, slot, out var character)) return;
            occupants[lane] = ulong.MaxValue;
            CloseKeypadRpc(PrivateContext(character, slot), RpcTarget.Single(client, RpcTargetUse.Temp));
        }

        [Rpc(SendTo.SpecifiedInParams, InvokePermission = RpcInvokePermission.Server)]
        void CloseKeypadRpc(PuzzleContext context, RpcParams rpc = default)
        {
            if (keypadContext.Equals(context)) CloseLocalKeypad();
        }

        internal bool TryReadLocalKeypad(NetworkObject player, out PuzzleProgress state)
        {
            state = default;
            if (!IsKeypadOpen || !ready || !boundScene.isLoaded || !player || !player.IsSpawned ||
                !player.IsOwner || player.GetComponent<GameplayCharacter>()?.BlocksOwnerInteraction == true ||
                !CanUse(keypads[RoleIndex(keypadContext.Role)], ParticipantSlot(player.OwnerClientId)) ||
                !Near(player, keypads[RoleIndex(keypadContext.Role)])) return false;
            state = RoomProgress(keypadContext.Role);
            return true;
        }

        bool TryPlayer(ulong sender, int life, bool renewalStation, out GameplayCharacter character, out int slot)
        {
            slot = ParticipantSlot(sender);
            character = null;
            if (!ready || !IsServer || !game.AcceptsGameplay ||
                !TryCurrentCharacter(sender, slot, out character) ||
                character.RespawnCount.Value != life || character.BlocksServerInteraction) return false;
            Vector3 position = character.transform.position;
            return renewalStation ? NearRenewalPanel(position) : Contains(position);
        }

        static bool Near(NetworkObject player, CastleStation station)
        {
            Vector3 feet = player.transform.position;
            Vector3 target = station.transform.position;
            return Mathf.Abs(feet.y - target.y) <= 2 && (feet + Vector3.up - target).sqrMagnitude <= 3.25f * 3.25f;
        }

        internal void Interact(CastleStation station, PlayerInteraction player)
        {
            int slot = ParticipantSlot(player.OwnerClientId);
            if (!player.IsOwner || !CanUse(station, slot)) return;
            int revision = station.Role == CastleRole.Unassigned ? Progress(slot).Revision : RoomProgress(station.Role).Revision;
            UseRpc(station.Id, Stage, revision);
        }

        internal bool CanUse(CastleStation station, int slot)
        {
            if (!IsSpawned || !game.AcceptsGameplay || (uint)slot >= 2) return false;
            if (station.Role == CastleRole.Unassigned)
                return Returning && game.Phase == FoundationPhase.Return && !SewerOpen &&
                    (!IsRenewalStation(station) || renewalPanel && renewalPanel.gameObject.activeSelf);
            if (Returning || game.Phase != FoundationPhase.Outbound || station.Role != RoleForSlot(slot)) return false;
            if (station.Kind == Action.Collect) return Stage == Stages;
            if (station.Kind == Action.Keypad)
                return Stage == Stages && !DoorOpen && (accepted.Value & (1 << RoleIndex(station.Role))) == 0;
            return station.Stage == Stage && (station.Kind != Action.Pad || RoomProgress(station.Role).Steps < 3);
        }

        public override void OnNetworkDespawn()
        {
            ClearLocalPrivateState();
            stage.OnValueChanged -= OnPuzzleStageAudio;
            accepted.OnValueChanged -= OnCastleDoorAudio;
            sewerOpen.OnValueChanged -= OnSewerDoorAudio;
        }

        void OnPuzzleStageAudio(int before, int after)
        {
            if (after <= before || !game.HasLiveAudio || NetworkManager.LocalClient?.PlayerObject == null) return;
            int lane = RoleIndex(RoleForSlot(ParticipantSlot(NetworkManager.LocalClientId)));
            if (lane < 0) return;
            var gates = unlockedGroups[after - 1];
            if (!gates || lane >= gates.transform.childCount) return;
            game.PlayLiveCue(after == Stages ? AudioCueId.PuzzleComplete : AudioCueId.DoorOpen,
                gates.transform.GetChild(lane).position);
        }

        void OnCastleDoorAudio(int before, int after)
        {
            if (after == Both && basementGate)
                game.PlayLiveCue(AudioCueId.DoorOpen, basementGate.transform.position);
        }

        void OnSewerDoorAudio(bool before, bool after)
        {
            if (!after) return;
            foreach (var door in sewerDoors)
                if (door) game.PlayLiveCue(AudioCueId.DoorOpen, door.transform.position);
            if (SewerRouteOpen)
                foreach (var gate in sewerRenewal.gates) game.PlayLiveCue(AudioCueId.DoorOpen, gate.transform.position);
        }

        void EmitPrivatePuzzleCue(NetworkObject player, bool acceptedInput, Vector3 position) =>
            game.EmitWorldCue(acceptedInput ? AudioCueId.PuzzleAccept : AudioCueId.PuzzleError,
                position, player.OwnerClientId);

        internal void UseRpc(int id, int expectedStage, int revision)
        {
            if (!TryLocalCharacter(out var character, out int slot)) return;
            RequestStationUseRpc(id, expectedStage, revision, character.RespawnCount.Value, Selection(slot).Revision,
                game.MatchIdentity, game.ActionRevision);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        void RequestStationUseRpc(int id, int expectedStage, int revision, int life, uint roleRevision,
            ulong match, uint action, RpcParams rpc = default)
        {
            if (match != game.MatchIdentity || !game.AcceptsAction(action) ||
                id < 0 || id >= stations.Count || Stage != expectedStage) return;
            CastleStation station = stations[id];
            if (!TryPlayer(rpc.Receive.SenderClientId, life, IsRenewalStation(station), out var character, out int slot) ||
                !CanUse(station, slot) || !Near(character.NetworkObject, station)) return;
            if (station.Role == CastleRole.Unassigned)
            {
                UseSewerStation(station, character, slot, revision);
                return;
            }

            CastleRole role = station.Role;
            int lane = RoleIndex(role);
            var p = puzzleProgress[lane];
            if (Selection(slot).Revision != roleRevision || p.Revision != revision ||
                (Stage < Stages && !RoomContains(character.transform.position, Stage, role))) return;
            rolesLocked.Value = true;
            var context = PrivateContext(character, slot);
            var target = RpcTarget.Single(character.OwnerClientId, RpcTargetUse.Temp);
            switch (station.Kind)
            {
                case Action.Pad:
                    character.PresentStationServer(station.transform.position);
                    bool correct = station.Value == answer[Stage * 3 + p.Steps];
                    p.Steps = correct ? p.Steps + 1 : 0;
                    p.PressedGlyphs = correct ? (byte)(p.PressedGlyphs | (1 << station.Value)) : (byte)0;
                    p.Feedback = correct ? 1 : -1;
                    EmitPrivatePuzzleCue(character.NetworkObject, correct, station.transform.position);
                    break;
                case Action.ReadHint:
                    ShowHintRpc(context, Stage, CodeForStage(Stage), target);
                    return;
                case Action.Signal:
                    character.PresentStationServer(station.transform.position);
                    int count = SignalLength(signal.Value);
                    if (count == 3) count = 0;
                    int existing = count == 0 ? 0 : signal.Value;
                    signal.Value = existing | ((station.Value + 1) << (count * 2));
                    break;
                case Action.ClearSignal:
                    character.PresentStationServer(station.transform.position);
                    signal.Value = 0;
                    break;
                case Action.Collect:
                    collected.Value |= 1 << lane;
                    ShowNumberRpc(context, numbers[lane], target);
                    return;
                case Action.Keypad:
                    occupants[lane] = character.OwnerClientId;
                    occupantLives[lane] = life;
                    p.Revision++;
                    puzzleProgress[lane] = p;
                    OpenKeypadRpc(context, target);
                    return;
            }
            p.Revision++;
            puzzleProgress[lane] = p;
            if (puzzleProgress[0].Steps == 3 && puzzleProgress[1].Steps == 3)
            {
                solvedGlyphs.Value |= CodeForStage(Stage) << (Stage * 6);
                signal.Value = 0;
                for (int i = 0; i < 2; i++)
                    puzzleProgress[i] = new PuzzleProgress { Revision = puzzleProgress[i].Revision + 1 };
                stage.Value++;
            }
        }

        void UseSewerStation(CastleStation station, GameplayCharacter character, int slot, int revision)
        {
            var p = participantProgress[slot];
            if (p.Revision != revision) return;
            character.PresentStationServer(station.transform.position);
            if (station.Kind == Action.SewerPad)
            {
                bool correct = station.Value == answer[p.SewerLength];
                EmitPrivatePuzzleCue(character.NetworkObject, correct, station.transform.position);
                if (!correct) return;
                sewerPressTimes[station.Value] = Now;
                p.SewerLength++;
                if (p.SewerLength == answer.Length) sewerOpen.Value = true;
            }
            else p.SewerLength = 0;
            p.Revision++;
            participantProgress[slot] = p;
        }

        internal void SubmitNumberRpc(int value, int revision)
        {
            if (!IsKeypadOpen) return;
            RequestKeypadSubmitRpc(value, revision, Stage, keypadContext);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
        void RequestKeypadSubmitRpc(int value, int revision, int expectedStage, PuzzleContext context, RpcParams rpc = default)
        {
            ulong sender = rpc.Receive.SenderClientId;
            if (value < 0 || value > 9999 || Stage != expectedStage || context.Match != game.MatchIdentity ||
                !game.AcceptsAction(context.Action) || context.Client != sender ||
                !TryPlayer(sender, context.Life, false, out var character, out int slot) ||
                !PrivateContext(character, slot).Equals(context)) return;
            int lane = RoleIndex(context.Role);
            if (lane < 0 || occupants[lane] != sender || occupantLives[lane] != context.Life ||
                !CanUse(keypads[lane], slot) || !Near(character.NetworkObject, keypads[lane])) return;
            var p = puzzleProgress[lane];
            if (p.Revision != revision) return;
            bool valid = (collected.Value & (1 << lane)) != 0 && value == numbers[lane];
            p.Feedback = valid ? 1 : -1;
            p.Revision++;
            puzzleProgress[lane] = p;
            EmitPrivatePuzzleCue(character.NetworkObject, valid, keypads[lane].transform.position);
            if (!valid) return;
            accepted.Value |= 1 << lane;
            occupants[lane] = ulong.MaxValue;
        }

        void Damage(NetworkObject player, int slot)
        {
            var p = participantProgress[slot];
            if (p.Injured)
            {
                var movement = player.GetComponent<PlayerMovement>();
                AssignDeathCheckpoint(movement);
                respawns.RespawnPlayer(movement, useAssignedCheckpoint: true);
            }
            else
            {
                p.Injured = true;
                participantProgress[slot] = p;
            }
        }

        int CodeForStage(int index) => (answer[index * 3] + 1) | ((answer[index * 3 + 1] + 1) << 2) |
            ((answer[index * 3 + 2] + 1) << 4);
        internal static int SignalLength(int code) => code >= 16 ? 3 : code >= 4 ? 2 : code > 0 ? 1 : 0;
    }
}
