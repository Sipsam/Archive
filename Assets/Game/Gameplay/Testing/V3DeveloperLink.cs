#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Text;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Analytics;
using UnityEngine;

namespace TwinEdge.Gameplay
{
    internal sealed class V3DeveloperLink
    {
        internal static Func<ulong, NetworkConnection> ParseConnection()
        {
            var parse = typeof(UnityTransport).GetMethod("ParseClientId",
                System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic,
                null, new[] { typeof(ulong) }, null);
            return parse?.CreateDelegate(typeof(Func<ulong, NetworkConnection>)) as Func<ulong, NetworkConnection>;
        }

        internal static (uint delay, uint jitter, float loss) Profile(char profile) => profile switch
        {
            'B' => (50, 10, 0),
            'C' => (100, 30, 1),
            'D' => (150, 50, 3),
            _ => (0, 0, 0)
        };

        readonly Func<ulong, NetworkConnection> parse = ParseConnection();
        DriverStatistics previous;
        double previousTime;
        NetworkSimulatorParameter original;
        bool haveOriginal;
        internal bool Connected { get; private set; }
        internal bool Available { get; private set; }
        internal ConnectionStatistics Peer { get; private set; }
        internal double Rtt { get; private set; }
        internal double Tx { get; private set; } = double.NaN;
        internal double Rx { get; private set; } = double.NaN;
        internal DriverStatistics Totals { get; private set; }
        internal NetworkSimulatorParameter? Simulator { get; private set; }

        internal void Poll(NetworkManager manager, double now)
        {
            Connected = Available = false;
            Peer = default;
            Simulator = null;
            Rtt = Tx = Rx = double.NaN;
            if (manager.NetworkConfig.NetworkTransport is not UnityTransport transport || !manager.IsListening ||
                !transport.GetNetworkDriver().IsCreated)
            {
                previousTime = 0;
                haveOriginal = false;
                return;
            }
            var driver = transport.GetNetworkDriver();
            var peer = NetworkManager.ServerClientId;
            if (manager.IsHost)
            {
                peer = ulong.MaxValue;
                foreach (var id in manager.ConnectedClientsIds)
                    if (id != manager.LocalClientId) { peer = id; break; }
            }
            if (peer != ulong.MaxValue && manager.IsConnectedClient)
            {
                var linkId = manager.GetTransportIdFromClientId(peer);
                var link = linkId != ulong.MaxValue && parse != null ? parse(linkId) : default;
                Connected = link.IsCreated && driver.GetConnectionState(link) == NetworkConnection.State.Connected;
                if (Connected)
                {
                    Rtt = transport.GetCurrentRtt(peer);
                    Peer = driver.GetConnectionStatistics(link);
                }
            }
            Totals = driver.GetStatistics();
            // A driver with no observed packets provides no throughput baseline yet.
            Available = Totals.TxTotalPackets != 0 || Totals.RxTotalPackets != 0;
            if (Available && previousTime > 0 && now > previousTime &&
                Totals.TxTotalBytes >= previous.TxTotalBytes && Totals.RxTotalBytes >= previous.RxTotalBytes)
            {
                Tx = (Totals.TxTotalBytes - previous.TxTotalBytes) / (now - previousTime);
                Rx = (Totals.RxTotalBytes - previous.RxTotalBytes) / (now - previousTime);
            }
            previousTime = now;
            previous = Totals;
            if (driver.CurrentSettings.TryGet<NetworkSimulatorParameter>(out var simulator)) Simulator = simulator;
        }

        internal bool Configure(NetworkManager manager, (uint delay, uint jitter, float loss)? profile)
        {
            if (!V3DeveloperSession.Explicit || !manager.IsConnectedClient ||
                manager.NetworkConfig.NetworkTransport is not UnityTransport transport) return false;
            var driver = transport.GetNetworkDriver();
            if (!driver.IsCreated || !driver.CurrentSettings.TryGet<NetworkSimulatorParameter>(out var settings)) return false;
            if (!haveOriginal)
            {
                original = settings;
                haveOriginal = true;
            }
            if (profile.HasValue)
                (settings.SendDelayMS, settings.SendJitterMS, settings.SendPacketLossPercent) = profile.Value;
            else settings = original;
            driver.ModifyNetworkSimulatorParameters(settings);
            return driver.CurrentSettings.TryGet<NetworkSimulatorParameter>(out var actual) &&
                actual.SendDelayMS == settings.SendDelayMS && actual.SendJitterMS == settings.SendJitterMS &&
                actual.SendPacketLossPercent == settings.SendPacketLossPercent;
        }

        internal void Restore(NetworkManager manager)
        {
            if (haveOriginal) Configure(manager, null);
            haveOriginal = false;
            previousTime = 0;
        }

        internal void Append(StringBuilder text, NetworkManager manager)
        {
            text.AppendLine($"NGO {(manager.IsConnectedClient ? "연결" : manager.IsListening ? "대기" : "종료")} · UTP 상대 연결 {(Connected ? "확인" : "N/A")} · {manager.NetworkConfig.TickRate} Hz");
            text.AppendLine($"RTT {V3FrameMonitor.Number(Rtt, true)} ms · 평활 RTT {V3FrameMonitor.Number(Peer.Latency.SmoothedCurrent, true)} ms");
            text.AppendLine($"UTP TX/RX {V3FrameMonitor.Number(Tx)} / {V3FrameMonitor.Number(Rx)} B/s · NetworkObject {manager.SpawnManager?.SpawnedObjects.Count.ToString() ?? "N/A"}");
            if (Available) text.AppendLine($"패킷 누계 TX {Totals.TxTotalPackets} / RX {Totals.RxTotalPackets}");
            if (Connected && (Peer.Reliable.PacketsSent > 0 || Peer.Reliable.PacketsReceived > 0))
                text.AppendLine($"신뢰 재전송 {Peer.Reliable.PacketsResent} · 신뢰 시퀀스 간극 {Peer.Reliable.PacketsDropped}");
            else text.AppendLine("신뢰 재전송 / 시퀀스 간극 N/A");
            text.AppendLine("실제 패킷 손실률 · NGO 전체 처리 횟수 N/A");
            if (Simulator is { } settings)
                text.AppendLine($"이 피어 송신 설정 {settings.SendDelayMS} ms ± {settings.SendJitterMS} ms · 손실 설정 {settings.SendPacketLossPercent:F1}%");
        }
    }
}
#endif
