#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using TwinEdge.Levels;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TwinEdge.Gameplay
{
    internal sealed class V3DeveloperStations
    {
        internal readonly struct Station
        {
            internal readonly string Name;
            internal readonly Func<int, Pose?> PoseAt;
            internal readonly bool ReturnOnly;

            internal Station(string name, Func<int, Pose?> pose, bool returnOnly = false)
            {
                Name = name;
                PoseAt = pose;
                ReturnOnly = returnOnly;
            }
        }

        readonly V3GameplayBootstrap game;
        readonly List<Station> stations = new();
        internal IReadOnlyList<Station> All => stations;

        internal V3DeveloperStations(V3GameplayBootstrap game)
        {
            this.game = game;
            var markers = new Dictionary<string, Transform>();
            foreach (var root in SceneManager.GetSceneByName(game.levelScene).GetRootGameObjects())
                foreach (var marker in root.GetComponentsInChildren<LevelMarker>())
                    markers.TryAdd(marker.id, marker.transform);
            void Mark(string name, string id, bool returning = false)
            {
                if (markers.TryGetValue(id, out var marker))
                    stations.Add(new Station(name, slot => Offset(marker.position, marker.rotation, slot), returning));
            }

            stations.Add(new Station("산기슭 시작", slot => new Pose(game.spawnPoints[slot].position, game.spawnPoints[slot].rotation)));
            Mark("왕로 막대 출발", "Mountain.V3.Start");
            Mark("Big Summit", "Mountain.V3.Final");
            Mark("왕로 다리 시작", "Valley.V3.BridgeEntrance");
            stations.Add(new Station("복로 다리 시작", slot => BridgeGameplay.Current.DeveloperReturnApproach(slot), true));
            Mark("협곡 산악 접근", "Mountain.V3.BridgeAnchor");
            Mark("협곡 성채 접근", "Valley.V3.CastleEntranceReservation");
            stations.Add(new Station("강 상류 부두", slot => RiverGameplay.Current.Landing(true, slot)));
            stations.Add(new Station("강 하류 부두", slot => RiverGameplay.Current.Landing(false, slot)));
            var castle = CastleGameplay.Current;
            var cavern = UndergroundGameplay.Current;
            var fortress = UnityEngine.Object.FindFirstObjectByType<FortressSectionV3>()?.config;
            if (fortress)
                stations.Add(new Station("성채 정문 접근", slot => Offset(fortress.approach, Quaternion.identity, slot)));
            for (int i = 0; i < Mathf.Min(2, fortress ? fortress.rooms.Length : 0); i++)
            {
                int room = i;
                stations.Add(new Station(i == 0 ? "성채 A 퍼즐방" : "성채 B 퍼즐방", slot =>
                {
                    var pose = castle.DeveloperRoom(room);
                    return Offset(pose.position, pose.rotation, slot);
                }));
            }
            stations.Add(new Station("성채 지하문", slot => castle.DeveloperDoor(slot)));
            stations.Add(new Station("지하 협동 구간", slot => cavern.DeveloperPose(false, slot)));
            stations.Add(new Station("보석 제단", slot => cavern.DeveloperPose(true, slot)));
            var hall = game.Corridor?.Layout;
            var sewer = game.ActiveSewer;
            if (hall)
            {
                stations.Add(new Station("회랑 입구", slot => new Pose(hall.respawnSlots[slot].position, hall.respawnSlots[slot].rotation), true));
                var south = Quaternion.LookRotation(Vector3.back);
                for (int i = 0; i < 3; i++)
                {
                    int section = i;
                    stations.Add(new Station(new[] { "회랑 초반", "회랑 중반", "회랑 후반" }[i],
                        slot => HallTile(hall, section, slot, south), true));
                }
                stations.Add(new Station("회랑 출구", slot => Offset(hall.exitSafeZone.center, south, slot), true));
                if (sewer)
                {
                    stations.Add(new Station("하수도 입구", slot => Offset(sewer.entry.position, south, slot), true));
                    stations.Add(new Station("하수도 중앙", slot =>
                    {
                        Vector3 point = sewer.interior.center;
                        point.y = sewer.bedHeight;
                        return Offset(point, south, slot);
                    }, true));
                    stations.Add(new Station("하수도 출구", slot => Offset(sewer.endpoint.position, south, slot), true));
                }
            }
            Mark("복로 산악 발사 시작", "Mountain.V3.Final", true);
            Mark("결승점", "Mountain.V3.ReturnFinish", true);
            for (int i = 1; i <= 27; i++) Mark($"산악 봉우리 {i:00}", $"Mountain.V3.Peak_{i:00}");
        }

        static Pose Offset(Vector3 position, Quaternion rotation, int slot) =>
            new(position + rotation * Vector3.right * (slot == 0 ? -1.4f : 1.4f), rotation);

        static Pose? HallTile(TrapCorridorLayoutV3 hall, int section, int slot, Quaternion rotation)
        {
            int first = section == 2 ? 15 : section * 5;
            foreach (var tile in hall.tiles)
            {
                if (tile.row <= first || tile.row > first + 5 || tile.column != (slot == 0 ? 4 : 7) ||
                    tile.obstacle || !tile.floorSupport.enabled) continue;
                return new Pose(tile.worldCenter, rotation);
            }
            return null;
        }

        internal static bool GroundedPose(GameplayCharacter player, Pose? source, out Pose destination)
        {
            destination = default;
            if (!source.HasValue) return false;
            var pose = source.Value;
            var shape = player.GetComponent<CharacterController>();
            var origin = pose.position + Vector3.up * 1.5f;
            // Keep the snap short to avoid selecting a roof or a floor below a missing support.
            float distance = 4;
            RaycastHit ground = default;
            foreach (var hit in Physics.RaycastAll(origin, Vector3.down, distance, Physics.DefaultRaycastLayers,
                         QueryTriggerInteraction.Ignore))
            {
                if (hit.distance >= distance || hit.collider.GetComponentInParent<PlayerMovement>() ||
                    hit.normal.y < .68f) continue;
                distance = hit.distance;
                ground = hit;
            }
            if (!ground.collider) return false;
            var feet = ground.point + Vector3.up * .12f;
            float radius = Mathf.Max(.1f, shape.radius - shape.skinWidth);
            var center = feet + pose.rotation * shape.center;
            var height = Vector3.up * Mathf.Max(0, shape.height * .5f - radius);
            foreach (var overlap in Physics.OverlapCapsule(center - height, center + height, radius,
                         Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                if (overlap != shape) return false;
            destination = new Pose(feet, pose.rotation);
            return true;
        }

        internal string Region(Vector3 point)
        {
            if (game.ActiveSewer && game.ActiveSewer.Contains(point)) return "하수도";
            if (game.Corridor?.Layout.interior.Contains(point) == true) return "회랑";
            if (UndergroundGameplay.Current?.Contains(point) == true) return "지하";
            if (CastleGameplay.Current?.Contains(point) == true) return "성채";
            if (RiverGameplay.Current?.InWater(point) == true) return "강";
            if (BridgeGameplay.Current?.InBridgeAirspace(point, 1) == true) return "다리";
            return "월드";
        }
    }
}
#endif
