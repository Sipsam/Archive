#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using TwinEdge.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace TwinEdge.Gameplay
{
    internal sealed class V3DeveloperDebug : MaskableGraphic
    {
        [Flags]
        internal enum View { Colliders = 1, Triggers = 2, Checkpoints = 4, Corridor = 8, Positions = 16, Attacks = 32 }

        internal static string Caption(View view) => view switch
        {
            View.Colliders => "Collider 경계",
            View.Triggers => "Trigger 경계",
            View.Checkpoints => "체크포인트 경계",
            View.Corridor => "회랑 타일 위험 상태와 지지",
            _ => "Host 관측과 로컬 소유 위치"
        };

        Text[] tileLabels;
        readonly int[] visibleIds = new int[24];
        readonly Collider[] nearby = new Collider[256];
        View views;
        V3GameplayBootstrap game;
        GameplayCharacter player;
        Camera lens;
        int count;
        double nextQuery;
        internal bool HasViews => views != 0;

        internal void Toggle(V3GameplayBootstrap bootstrap, UiKit kit, View view)
        {
            game = bootstrap;
            views ^= view;
            nextQuery = 0;
            if ((views & View.Corridor) != 0 && tileLabels == null)
            {
                tileLabels = new Text[24];
                for (int i = 0; i < tileLabels.Length; i++)
                {
                    var label = kit.Text(transform, "", 15, Color.white, TextAnchor.MiddleCenter);
                    label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(.5f, .5f);
                    label.rectTransform.sizeDelta = new Vector2(68, 22);
                    label.gameObject.SetActive(false);
                    tileLabels[i] = label;
                }
            }
            if ((views & View.Corridor) == 0) HideLabels(0);
            SetVerticesDirty();
        }

        internal void Clear()
        {
            views = 0;
            count = 0;
            Array.Clear(nearby, 0, nearby.Length);
            HideLabels(0);
            SetVerticesDirty();
        }

        internal void Refresh(GameplayCharacter local)
        {
            player = local;
            if (!V3DeveloperSession.Explicit || !game.manager.IsHost || !player)
            {
                Clear();
                return;
            }
            lens = game.standbyCamera;
            if (!lens || !lens.isActiveAndEnabled)
                lens = player.GetComponent<PlayerMovement>().DeveloperCamera?.GetComponent<Camera>();
            if (Time.unscaledTimeAsDouble >= nextQuery && (views & (View.Colliders | View.Triggers | View.Checkpoints)) != 0)
            {
                nextQuery = Time.unscaledTimeAsDouble + .25;
                count = Physics.OverlapSphereNonAlloc(player.transform.position, 12, nearby, ~0, QueryTriggerInteraction.Collide);
            }
            RefreshLabels();
            SetVerticesDirty();
        }

        void RefreshLabels()
        {
            if ((views & View.Corridor) == 0 || !lens || game.Corridor == null) return;
            int index = 0;
            foreach (var tile in game.Corridor.Layout.tiles)
            {
                if ((tile.worldCenter - player.transform.position).sqrMagnitude > 15 * 15) continue;
                Vector3 screen = lens.WorldToScreenPoint(tile.worldCenter + Vector3.up * .18f);
                if (screen.z < lens.nearClipPlane || screen.x < 0 || screen.x > Screen.width ||
                    screen.y < 0 || screen.y > Screen.height) continue;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screen, null, out var point);
                Text label = tileLabels[index++];
                label.rectTransform.anchoredPosition = point;
                if (visibleIds[index - 1] != tile.id)
                {
                    visibleIds[index - 1] = tile.id;
                    label.text = tile.id.ToString();
                }
                if (!label.gameObject.activeSelf) label.gameObject.SetActive(true);
                if (index == tileLabels.Length) break;
            }
            HideLabels(index);
        }

        void HideLabels(int from)
        {
            if (tileLabels == null) return;
            for (int i = from; i < tileLabels.Length; i++)
                if (tileLabels[i].gameObject.activeSelf) tileLabels[i].gameObject.SetActive(false);
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (!HasViews || !lens || !player) return;
            for (int i = 0; i < count; i++)
            {
                var collider = nearby[i];
                if (!collider || !collider.enabled || collider.transform.IsChildOf(player.transform)) continue;
                bool checkpoint = collider.TryGetComponent<Checkpoint>(out _);
                if (checkpoint && (views & View.Checkpoints) != 0) ColliderBox(mesh, collider, Color.yellow);
                else if (collider.isTrigger && (views & View.Triggers) != 0) ColliderBox(mesh, collider, Color.magenta);
                else if (!collider.isTrigger && (views & View.Colliders) != 0) ColliderBox(mesh, collider, Color.cyan);
            }

            if ((views & View.Corridor) != 0 && game.Corridor is { } hall)
                for (int i = 0; i < hall.Layout.tiles.Length; i++)
                {
                    var tile = hall.Layout.tiles[i];
                    if ((tile.worldCenter - player.transform.position).sqrMagnitude > 32 * 32) continue;
                    var support = hall.SupportAt(tile.id, game.state.MatchServerTime);
                    Box(mesh, tile.floorBounds, support is CorridorSupportState.Removed or CorridorSupportState.RestorePending ?
                        Color.magenta : hall.ObservedTileDanger(i) ? Color.red : Color.cyan);
                }

            if ((views & View.Attacks) != 0 && game.Corridor is { } combat)
                DrawAttacks(mesh, combat);
            if ((views & View.Positions) != 0)
                foreach (var peer in game.manager.ConnectedClientsList)
                    if (peer.PlayerObject)
                        Box(mesh, new Bounds(peer.PlayerObject.transform.position, Vector3.one * .4f),
                            peer.PlayerObject.IsOwner ? Color.green : Color.yellow);
        }

        void DrawAttacks(VertexHelper mesh, CorridorTrapController hall)
        {
            double now = game.state.MatchServerTime;
            for (int i = 0; i < hall.Layout.tiles.Length; i++)
            {
                var tile = hall.Layout.tiles[i];
                if ((tile.worldCenter - player.transform.position).sqrMagnitude > 32 * 32) continue;
                var activation = hall.DeveloperActivation(i);
                if (activation.Revision == 0 || activation.PhaseAt(now) != CorridorTrapPhase.Active) continue;
                if (activation.Kind == CorridorTrapKind.Blade)
                {
                    Quaternion yaw = Quaternion.Euler(0, CorridorTrapPhysics.BladeAngle(activation, now), 0);
                    Box(mesh, CorridorTrapPhysics.BladeBox(-1), Color.red, new Pose(tile.worldCenter, yaw));
                    Box(mesh, CorridorTrapPhysics.BladeBox(1), Color.red, new Pose(tile.worldCenter, yaw));
                    continue;
                }
                float height = activation.Kind switch
                {
                    CorridorTrapKind.Spike => CorridorTrapDefinition.SpikeHeight,
                    CorridorTrapKind.Flame => CorridorTrapDefinition.FlameHeight,
                    CorridorTrapKind.Falling => CorridorTrapDefinition.FallingHeight,
                    CorridorTrapKind.Shock => 2,
                    _ => 0
                };
                if (height > 0) Box(mesh, CorridorTrapPhysics.TileVolume(tile, height), Color.red);
            }
        }

        void ColliderBox(VertexHelper mesh, Collider collider, Color color)
        {
            if (collider is BoxCollider box)
            {
                var bounds = new Bounds(Vector3.Scale(box.center, box.transform.lossyScale),
                    Vector3.Scale(box.size, box.transform.lossyScale));
                Box(mesh, bounds, color, new Pose(box.transform.position, box.transform.rotation));
            }
            else Box(mesh, collider.bounds, color);
        }

        void Box(VertexHelper mesh, Bounds bounds, Color color, Pose? frame = null)
        {
            Vector3 Corner(int n)
            {
                Vector3 point = bounds.center + Vector3.Scale(bounds.extents,
                    new Vector3((n & 1) == 0 ? -1 : 1, (n & 2) == 0 ? -1 : 1, (n & 4) == 0 ? -1 : 1));
                return frame.HasValue ? frame.Value.position + frame.Value.rotation * point : point;
            }
            for (int n = 0; n < 8; n++)
                for (int axis = 1; axis <= 4; axis <<= 1)
                    if ((n & axis) == 0) Segment(mesh, Corner(n), Corner(n | axis), color);
        }

        void Segment(VertexHelper mesh, Vector3 a, Vector3 b, Color color)
        {
            Vector3 screenA = lens.WorldToScreenPoint(a), screenB = lens.WorldToScreenPoint(b);
            if (screenA.z < lens.nearClipPlane || screenB.z < lens.nearClipPlane) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenA, null, out Vector2 p);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenB, null, out Vector2 q);
            Vector2 direction = (q - p).normalized;
            Vector2 edge = new(-direction.y, direction.x);
            int start = mesh.currentVertCount;
            mesh.AddVert(p - edge, color, Vector2.zero);
            mesh.AddVert(p + edge, color, Vector2.zero);
            mesh.AddVert(q + edge, color, Vector2.zero);
            mesh.AddVert(q - edge, color, Vector2.zero);
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
#endif
