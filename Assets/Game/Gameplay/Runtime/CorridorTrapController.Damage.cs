using Unity.Collections;
using Unity.Profiling;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    internal sealed partial class CorridorTrapController
    {
        internal const string EntranceCheckpoint = "Return corridor entrance";
        static readonly FixedString64Bytes EntranceCheckpointLabel = EntranceCheckpoint;
        static readonly ProfilerMarker DamageCpu = new("TwinEdge.Corridor.Damage");
        readonly Recovery[] recovery = new Recovery[2];
        readonly bool[] resumeAtEntrance = new bool[2];
        ulong lastDetection;

        struct Recovery
        {
            internal GameplayCharacter Character;
            internal uint TeleportRevision;
            internal Vector3 Destination;
            internal double StartedAt;
        }

        internal CorridorDamageRegion DamageRegion(Vector3 feet)
        {
            // Feet can briefly sample below the slab top. Include the actual pit
            // so a fall cannot clear the life before its death is approved.
            if (feet.y < layout.pit.min.y - .5f || feet.y > layout.interior.max.y ||
                feet.x < layout.interior.min.x || feet.x > layout.interior.max.x ||
                feet.z < layout.interior.min.z || feet.z > layout.interior.max.z)
                return CorridorDamageRegion.Outside;
            if (feet.y >= layout.interior.min.y - .3f)
            {
                feet.y = Mathf.Max(feet.y, layout.interior.min.y);
                if (layout.entrySafeZone.Contains(feet)) return CorridorDamageRegion.Entrance;
                if (layout.exitSafeZone.Contains(feet)) return CorridorDamageRegion.Exit;
            }
            return CorridorDamageRegion.Hall;
        }

        bool RecoveryPending(int slot, GameplayCharacter character) => recovery[slot].Character == character;

        void ConfirmCorridorRecoveries()
        {
            for (int slot = 0; slot < samples.Length; slot++)
            {
                if (!seen[slot]) continue;
                var character = samples[slot].Character;
                var pending = recovery[slot];
                if (pending.Character == character)
                {
                    var transform = character.GetComponent<OwnerNetworkTransform>();
                    bool placed = character.IsOwner || transform.ReceivedTeleportRevision != pending.TeleportRevision &&
                        (transform.ReceivedTeleportPosition - pending.Destination).sqrMagnitude < .01f;
                    if (!placed) continue;
                    ObserveRecovery(slot, character.RespawnCount.Value, pending.StartedAt);
                }
                recovery[slot] = default;
            }
        }

        void UpdateDamageRegion(int slot, Vector3 feet, double now)
        {
            ref var sample = ref samples[slot];
            var character = sample.Character;
            if (RecoveryPending(slot, character)) return;
            var region = State is CorridorLifecycle.Running or CorridorLifecycle.Paused && game.Phase == FoundationPhase.Return
                ? DamageRegion(feet) : CorridorDamageRegion.Outside;
            var strike = character.CorridorStrike;
            if (!productionReturn && region is CorridorDamageRegion.Entrance or CorridorDamageRegion.Hall)
                ApproveEntranceCheckpoint(slot, character);
            else if (region == CorridorDamageRegion.Outside && character.CheckpointName.Value != EntranceCheckpointLabel)
                resumeAtEntrance[slot] = false;

            if (strike.Revision == 0 && region == CorridorDamageRegion.Outside) return;
            if (strike.Region == region && strike.Life == sample.Life && strike.Epoch == epoch &&
                (strike.Strikes == 0 || now < strike.ResetAt)) return;
            if (strike.Life != sample.Life || (strike.Region != region && region != CorridorDamageRegion.Hall) ||
                now >= strike.ResetAt)
                strike.Clear();
            strike.Match = game.MatchIdentity;
            strike.Epoch = epoch;
            strike.Life = sample.Life;
            strike.Region = region;
            character.SetCorridorStrikeServer(strike);
        }

        void ApproveEntranceCheckpoint(int slot, GameplayCharacter character)
        {
            if (resumeAtEntrance[slot] || (lifecycle.Bridge & (1 << slot)) != 0) return;
            var point = EntrancePose(slot);
            game.GetComponent<RespawnManager>().SetCheckpoint(character.GetComponent<PlayerMovement>(),
                point.position, point.rotation, EntranceCheckpoint);
            resumeAtEntrance[slot] = true;
        }

        Pose EntrancePose(int slot)
        {
            var anchor = layout.respawnSlots[slot];
            return new Pose(anchor.position + Vector3.up * .12f, anchor.rotation);
        }

        internal bool TryResumeAtEntrance(int slot, out Pose pose)
        {
            pose = default;
            if (!authority || game.Phase != FoundationPhase.Return || State == CorridorLifecycle.Stopped ||
                (uint)slot >= (uint)resumeAtEntrance.Length || !resumeAtEntrance[slot]) return false;
            pose = EntrancePose(slot);
            return true;
        }

        void ProcessDetection(CorridorTrapEvent contact)
        {
            if (!mechanics.IsCurrentDetection(contact) || contact.Sequence <= lastDetection) return;
            lastDetection = contact.Sequence;
            BeginDamageProbe();
            var result = ApproveDetection(contact);
            ObserveDamage(contact, result);
        }

        string ApproveDetection(CorridorTrapEvent contact)
        {
            bool fall = contact.EventKind == CorridorTrapEventKind.FallRecovery;
            if ((uint)contact.Slot >= (uint)samples.Length || game.Phase != FoundationPhase.Return ||
                (!fall && (!game.AcceptsGameplay || State != CorridorLifecycle.Running))) return "inactive";
            ref var sample = ref samples[contact.Slot];
            var character = sample.Character;
            if (!TryParticipant(character, out int slot) || slot != contact.Slot || sample.Life != contact.Life ||
                character.NetworkObjectId != contact.PlayerObject || !character.IsCurrentLifeServer(contact.Life) ||
                RecoveryPending(slot, character)) return "life";
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (!fall && character.DeveloperDamageImmune) return "developer immunity";
#endif
            if (contact.EventKind == CorridorTrapEventKind.Shock)
            {
                bool applied = character.TryApplyCorridorShockServer(contact);
                ObserveShock(applied);
                return applied ? "shock" : "motion";
            }

            float fraction = sample.Time > sample.PreviousTime
                ? (float)((contact.Time - sample.PreviousTime) / (sample.Time - sample.PreviousTime)) : 1;
            Vector3 feet = Vector3.Lerp(sample.PreviousFeet, sample.Feet, fraction);
            if (fall) return RespawnInCorridor(character, slot, feet) ? "collapse" : "life";

            // Swept arrows and blades can hit on either side of a safe-zone edge.
            // Advance that boundary at the sampled contact, then to the final feet after dispatch.
            UpdateDamageRegion(slot, feet, lastServerTick);
            var strike = character.CorridorStrike;
            if (strike.Region == CorridorDamageRegion.Outside) return "outside";
            if (!strike.TryStrike(contact.Activation.Kind, lastServerTick)) return "immune";
            if (strike.Strikes == 3) return RespawnInCorridor(character, slot, feet) ? "strike-3" : "life";

            character.ApplyCorridorStrikeStaminaServer(strike.Strikes);
            character.SetCorridorStrikeServer(strike, notifyOwner: true);
            GemOwnership.Current?.DropForCorridorServer(this, character.OwnerClientId, feet);
            return strike.Strikes == 1 ? "strike-1" : "strike-2";
        }

        internal bool TryHandleRegionalDeath(GameplayCharacter character)
        {
            if (game.Phase != FoundationPhase.Return || !TryParticipant(character, out int slot)) return false;
            if (RecoveryPending(slot, character)) return true;
            var feet = character.transform.position;
            if (State is not (CorridorLifecycle.Running or CorridorLifecycle.Paused) ||
                DamageRegion(feet) == CorridorDamageRegion.Outside) return false;
            RespawnInCorridor(character, slot, feet);
            return true;
        }

        bool RespawnInCorridor(GameplayCharacter character, int slot, Vector3 feet)
        {
            int life = character.RespawnCount.Value;
            if (!character.IsCurrentLifeServer(life) || RecoveryPending(slot, character)) return false;
            var pose = EntrancePose(slot);
            var respawns = game.GetComponent<RespawnManager>();
            var player = character.GetComponent<PlayerMovement>();
            recovery[slot] = new Recovery
            {
                Character = character,
                TeleportRevision = character.GetComponent<OwnerNetworkTransform>().ReceivedTeleportRevision,
                Destination = pose.position,
                StartedAt = lastServerTick
            };
            resumeAtEntrance[slot] = true;
            GemOwnership.Current?.DropForCorridorServer(this, character.OwnerClientId, feet);
            character.SetCorridorStrikeServer(new CorridorStrikeState
            {
                Match = game.MatchIdentity, Epoch = epoch, Life = life + 1, Region = CorridorDamageRegion.Entrance
            });
            respawns.SetCheckpoint(player, pose.position, pose.rotation, EntranceCheckpoint);
            respawns.RespawnCorridorServer(player);
            return true;
        }

        partial void BeginDamageProbe();
        partial void ObserveDamage(CorridorTrapEvent contact, string result);
        partial void ObserveRecovery(int slot, int life, double startedAt);
    }
}
