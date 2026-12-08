#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections;
using System.IO;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    public sealed partial class CastleRelayReplay
    {
        IEnumerator EnterFirstRoom(CastleRole room, float offset = 0)
        {
            var plan = castle.RoomPlan(0, CastleGameplay.RoleIndex(room));
            yield return Walk(plan.center.x + offset, host ? 48 : 52);
            yield return Walk(plan.center.x + offset, plan.yMin - 3);
            yield return Walk(plan.center.x + offset, plan.yMin + 3);
        }

        IEnumerator ExitFirstRoom(CastleRole room, float offset = 0)
        {
            var plan = castle.RoomPlan(0, CastleGameplay.RoleIndex(room));
            yield return Walk(plan.center.x + offset, plan.yMin + 3);
            yield return Walk(plan.center.x + offset, 52);
        }

        IEnumerator CheckRoleSelection()
        {
            yield return Rendezvous("before-room-claims");
            if (host)
                Require(castle.CheckSameUpdateRoleClaim(), "two valid current players in the same admission update favor participant slot 0");
            yield return Rendezvous("same-update-claim-checked");

            CastleRole contested = CastleGameplay.RoleForLane(host ? 1 - lane : lane);
            if (host)
                yield return EnterFirstRoom(contested, 1.25f);
            yield return Wait(() => castle.RoleForSlot(host ? slot : 1 - slot) == contested,
                "first arrival reserves the selected room");
            if (!host)
                yield return EnterFirstRoom(contested, -1.25f);
            yield return Rendezvous("both-inside-contested-room");
            Require(castle.RoleForSlot(host ? 1 - slot : slot) == CastleRole.Unassigned &&
                !castle.RolesLocked, "physical access to the occupied room does not grant a second role");
            if (host)
            {
                yield return CaptureRoleHud("role-occupied");
                yield return ExitFirstRoom(contested, 1.25f);
                yield return EnterFirstRoom(PuzzleRole);
            }
            yield return Wait(() => castle.RoleForSlot(slot) == PuzzleRole &&
                castle.RoleForSlot(1 - slot) == CastleGameplay.RoleForLane(1 - lane) && !castle.RolesLocked,
                "leaving before the first operation releases the room and both peers get their chosen roles");
            yield return CaptureRoleHud("role-selected");
            yield return Rendezvous("roles-selected");
        }

        IEnumerator CheckLockedWrongRoom()
        {
            yield return Wait(() => castle.RolesLocked, "first valid operation locks the roles");
            yield return Rendezvous("roles-locked");
            if (PuzzleRole == CastleRole.B)
            {
                yield return ExitFirstRoom(PuzzleRole, -1.25f);
                yield return EnterFirstRoom(CastleRole.A, 1.25f);
                var foreign = Station(CastleGameplay.Action.Pad, 0, 0);
                var p = foreign.transform.position - castle.World(0, 0, 0);
                yield return Walk(p.x, p.z);
                var before = castle.RoomProgress(CastleRole.A);
                Require(!foreign.CanInteract && castle.LocalHint(0) == 0, "foreign room supplies neither input prompt nor private hint");
                castle.UseRpc(foreign.Id, 0, before.Revision);
                yield return new WaitForSeconds(.5f);
                Require(castle.RoleForSlot(slot) == CastleRole.B && castle.RoomProgress(CastleRole.A).Equals(before),
                    "nearby foreign request with the current room revision cannot transfer or change progress");
                yield return CaptureRoleHud("role-locked-foreign-room");
                yield return ExitFirstRoom(CastleRole.A, 1.25f);
                yield return EnterFirstRoom(PuzzleRole);
            }
            yield return Rendezvous("locked-room-check-complete");
        }

        IEnumerator CaptureRoleHud(string label)
        {
            if (!screenshots) yield break;
            var root = V3GameplayBootstrap.Current.Presentation;
            using var target = new PresentationRelaySmoke.CaptureTarget(root.Canvas, Camera.main, 1280, 720);
            yield return null;
            yield return null;
            Canvas.ForceUpdateCanvases();
            target.Save(Path.Combine(output, $"{role}-{label}-hud.png"));
        }

        IEnumerator ReadNumber() => UseAndConfirm(Station(CastleGameplay.Action.Collect, lane, 4),
            () => castle.LocalNumber >= 0, "private four-digit number");

        IEnumerator CheckNumberPrivacy()
        {
            Require(castle.LocalNumber < 0, "no private number before an approved collection");
            yield return Rendezvous("before-private-number");
            if (host) yield return ReadNumber();
            yield return Rendezvous("host-collected-number");
            if (!host)
            {
                Require(castle.LocalNumber < 0, "Host room number did not reach the Client in the other role");
                yield return ReadNumber();
            }
            yield return Rendezvous("both-collected-number");
        }
    }

    public sealed partial class CastleGameplay
    {
        // Sample two eligible Relay players in one server admission update, then restore the foyer
        // before the physical movement test. No puzzle action or progress is injected.
        internal bool CheckSameUpdateRoleClaim()
        {
            if (!TryCurrentCharacter(clientSlot0.Value, 0, out var first) ||
                !TryCurrentCharacter(clientSlot1.Value, 1, out var second)) return false;
            Vector3 firstPosition = first.transform.position, secondPosition = second.transform.position;
            Vector3 center = DeveloperRoom(0).position + Vector3.up * .1f;
            bool passed;
            try
            {
                first.transform.position = center + Vector3.right;
                second.transform.position = center + Vector3.left;
                UpdateRoleSelections();
                passed = RoleForSlot(0) == CastleRole.A && RoleForSlot(1) == CastleRole.Unassigned;
            }
            finally
            {
                first.transform.position = firstPosition;
                second.transform.position = secondPosition;
                UpdateRoleSelections();
            }
            return passed && RoleForSlot(0) == CastleRole.Unassigned && RoleForSlot(1) == CastleRole.Unassigned;
        }
    }
}
#endif
