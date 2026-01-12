using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Net;
using Il2CppSystem.Net.Sockets;
using UnityEngine.Networking.Types;

namespace UnityEngine.Networking
{
	// Token: 0x02000039 RID: 57
	public sealed class NetworkTransport
	{
		// Token: 0x060000AA RID: 170 RVA: 0x0000283A File Offset: 0x00000A3A
		public static void Init()
		{
			NetworkTransport.InitializeClass();
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002050 File Offset: 0x00000250
		public static void Init(GlobalConfig config)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002843 File Offset: 0x00000A43
		public static void InitializeClass()
		{
			NetworkTransport.InitializeClassDelegateField();
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00002C68 File Offset: 0x00000E68
		public static void InitializeClassWithConfig(GlobalConfigInternal config)
		{
			NetworkTransport.InitializeClassWithConfigDelegateField(IL2CPP.Il2CppObjectBaseToPtr(config));
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00002C7D File Offset: 0x00000E7D
		public static void Shutdown()
		{
			NetworkTransport.Cleanup();
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00002C88 File Offset: 0x00000E88
		public static string GetAssetId(GameObject go)
		{
			return "";
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00002050 File Offset: 0x00000250
		public static void AddSceneId(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00002050 File Offset: 0x00000250
		public static int GetNextSceneId()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00002CA0 File Offset: 0x00000EA0
		public static int AddHostWithSimulator(HostTopology topology, int minTimeout, int maxTimeout, int port, string ip)
		{
			bool flag = topology == null;
			if (flag)
			{
				throw new NullReferenceException("topology is not defined");
			}
			NetworkTransport.CheckTopology(topology);
			return NetworkTransport.AddHostInternal(new HostTopologyInternal(topology), ip, port, minTimeout, maxTimeout);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00002CDC File Offset: 0x00000EDC
		public static int AddHostWithSimulator(HostTopology topology, int minTimeout, int maxTimeout, int port)
		{
			return NetworkTransport.AddHostWithSimulator(topology, minTimeout, maxTimeout, port, null);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public static int AddHostWithSimulator(HostTopology topology, int minTimeout, int maxTimeout)
		{
			return NetworkTransport.AddHostWithSimulator(topology, minTimeout, maxTimeout, 0, null);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002D14 File Offset: 0x00000F14
		public static int AddHost(HostTopology topology, int port, string ip)
		{
			return NetworkTransport.AddHostWithSimulator(topology, 0, 0, port, ip);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002D30 File Offset: 0x00000F30
		public static int AddHost(HostTopology topology, int port)
		{
			return NetworkTransport.AddHost(topology, port, null);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002D4C File Offset: 0x00000F4C
		public static int AddHost(HostTopology topology)
		{
			return NetworkTransport.AddHost(topology, 0, null);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00002D66 File Offset: 0x00000F66
		public static int AddHostInternal(HostTopologyInternal topologyInt, string ip, int port, int minTimeout, int maxTimeout)
		{
			return NetworkTransport.AddHostInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(topologyInt), IL2CPP.ManagedStringToIl2Cpp(ip), port, minTimeout, maxTimeout);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00002D90 File Offset: 0x00000F90
		public static int AddWebsocketHost(HostTopology topology, int port, string ip)
		{
			bool flag = port != 0;
			if (flag)
			{
				bool flag2 = NetworkTransport.IsPortOpen(ip, port);
				if (flag2)
				{
					throw new InvalidOperationException("Cannot open web socket on port " + port.ToString() + " It has been already occupied.");
				}
			}
			bool flag3 = topology == null;
			if (flag3)
			{
				throw new NullReferenceException("topology is not defined");
			}
			NetworkTransport.CheckTopology(topology);
			return NetworkTransport.AddWsHostInternal(new HostTopologyInternal(topology), ip, port);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00002DFC File Offset: 0x00000FFC
		public static int AddWebsocketHost(HostTopology topology, int port)
		{
			return NetworkTransport.AddWebsocketHost(topology, port, null);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00002E16 File Offset: 0x00001016
		public static int AddWsHostInternal(HostTopologyInternal topologyInt, string ip, int port)
		{
			return NetworkTransport.AddWsHostInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(topologyInt), IL2CPP.ManagedStringToIl2Cpp(ip), port);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00002E38 File Offset: 0x00001038
		public static bool IsPortOpen(string ip, int port)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(500.0);
			string text = ((ip == null) ? "127.0.0.1" : ip);
			TcpClient tcpClient = new TcpClient();
			IAsyncResult asyncResult = tcpClient.BeginConnect(text, port, null, null);
			bool flag = asyncResult.AsyncWaitHandle.WaitOne(timeSpan);
			bool flag2 = !flag;
			bool flag3;
			if (flag2)
			{
				flag3 = false;
			}
			else
			{
				tcpClient.EndConnect(asyncResult);
				flag3 = true;
			}
			return flag3;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00002EBA File Offset: 0x000010BA
		public static void ConnectAsNetworkHost(int hostId, string address, int port, UnityEngine.Networking.Types.NetworkID network, UnityEngine.Networking.Types.SourceID source, UnityEngine.Networking.Types.NodeID node, out byte error)
		{
			NetworkTransport.ConnectAsNetworkHostInternal(hostId, address, port, (ulong)network, (ulong)source, (ushort)node, out error);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00002ECD File Offset: 0x000010CD
		public static void ConnectAsNetworkHostInternal(int hostId, string address, int port, ulong network, ulong source, ushort node, out byte error)
		{
			NetworkTransport.ConnectAsNetworkHostInternalDelegateField(hostId, IL2CPP.ManagedStringToIl2Cpp(address), port, network, source, node, out error);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00002EFA File Offset: 0x000010FA
		public static void DisconnectNetworkHost(int hostId, out byte error)
		{
			NetworkTransport.DisconnectNetworkHostDelegateField(hostId, out error);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002F10 File Offset: 0x00001110
		public static NetworkEventType ReceiveRelayEventFromHost(int hostId, out byte error)
		{
			return (NetworkEventType)NetworkTransport.ReceiveRelayEventFromHostInternal(hostId, out error);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002F29 File Offset: 0x00001129
		public static int ReceiveRelayEventFromHostInternal(int hostId, out byte error)
		{
			return NetworkTransport.ReceiveRelayEventFromHostInternalDelegateField(hostId, out error);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00002F40 File Offset: 0x00001140
		public static int ConnectToNetworkPeer(int hostId, string address, int port, int exceptionConnectionId, int relaySlotId, UnityEngine.Networking.Types.NetworkID network, UnityEngine.Networking.Types.SourceID source, UnityEngine.Networking.Types.NodeID node, int bytesPerSec, float bucketSizeFactor, out byte error)
		{
			return NetworkTransport.ConnectToNetworkPeerInternal(hostId, address, port, exceptionConnectionId, relaySlotId, (ulong)network, (ulong)source, (ushort)node, bytesPerSec, bucketSizeFactor, out error);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002F6C File Offset: 0x0000116C
		public static int ConnectToNetworkPeer(int hostId, string address, int port, int exceptionConnectionId, int relaySlotId, UnityEngine.Networking.Types.NetworkID network, UnityEngine.Networking.Types.SourceID source, UnityEngine.Networking.Types.NodeID node, out byte error)
		{
			return NetworkTransport.ConnectToNetworkPeer(hostId, address, port, exceptionConnectionId, relaySlotId, network, source, node, 0, 0f, out error);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002F98 File Offset: 0x00001198
		public static int ConnectToNetworkPeerInternal(int hostId, string address, int port, int exceptionConnectionId, int relaySlotId, ulong network, ulong source, ushort node, int bytesPerSec, float bucketSizeFactor, out byte error)
		{
			return NetworkTransport.ConnectToNetworkPeerInternalDelegateField(hostId, IL2CPP.ManagedStringToIl2Cpp(address), port, exceptionConnectionId, relaySlotId, network, source, node, bytesPerSec, bucketSizeFactor, out error);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002FE0 File Offset: 0x000011E0
		public static int GetCurrentIncomingMessageAmount()
		{
			return 0;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00002FF4 File Offset: 0x000011F4
		public static int GetCurrentOutgoingMessageAmount()
		{
			return 0;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00003007 File Offset: 0x00001207
		public static int GetIncomingMessageQueueSize(int hostId, out byte error)
		{
			return NetworkTransport.GetIncomingMessageQueueSizeDelegateField(hostId, out error);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000301B File Offset: 0x0000121B
		public static int GetOutgoingMessageQueueSize(int hostId, out byte error)
		{
			return NetworkTransport.GetOutgoingMessageQueueSizeDelegateField(hostId, out error);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0000302F File Offset: 0x0000122F
		public static int GetCurrentRTT(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetCurrentRTTDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00003048 File Offset: 0x00001248
		public static int GetCurrentRtt(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetCurrentRTT(hostId, connectionId, out error);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00003062 File Offset: 0x00001262
		public static int GetIncomingPacketLossCount(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetIncomingPacketLossCountDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0000307C File Offset: 0x0000127C
		public static int GetNetworkLostPacketNum(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetIncomingPacketLossCount(hostId, connectionId, out error);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00003096 File Offset: 0x00001296
		public static int GetIncomingPacketCount(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetIncomingPacketCountDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000030AE File Offset: 0x000012AE
		public static int GetOutgoingPacketNetworkLossPercent(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingPacketNetworkLossPercentDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000030C6 File Offset: 0x000012C6
		public static int GetOutgoingPacketOverflowLossPercent(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingPacketOverflowLossPercentDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000030DE File Offset: 0x000012DE
		public static int GetMaxAllowedBandwidth(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetMaxAllowedBandwidthDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000030F6 File Offset: 0x000012F6
		public static int GetAckBufferCount(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetAckBufferCountDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0000310E File Offset: 0x0000130E
		public static int GetIncomingPacketDropCountForAllHosts()
		{
			return NetworkTransport.GetIncomingPacketDropCountForAllHostsDelegateField();
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0000311A File Offset: 0x0000131A
		public static int GetIncomingPacketCountForAllHosts()
		{
			return NetworkTransport.GetIncomingPacketCountForAllHostsDelegateField();
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003126 File Offset: 0x00001326
		public static int GetOutgoingPacketCount()
		{
			return NetworkTransport.GetOutgoingPacketCountDelegateField();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00003132 File Offset: 0x00001332
		public static int GetOutgoingPacketCountForHost(int hostId, out byte error)
		{
			return NetworkTransport.GetOutgoingPacketCountForHostDelegateField(hostId, out error);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003146 File Offset: 0x00001346
		public static int GetOutgoingPacketCountForConnection(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingPacketCountForConnectionDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000315E File Offset: 0x0000135E
		public static int GetOutgoingMessageCount()
		{
			return NetworkTransport.GetOutgoingMessageCountDelegateField();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000316A File Offset: 0x0000136A
		public static int GetOutgoingMessageCountForHost(int hostId, out byte error)
		{
			return NetworkTransport.GetOutgoingMessageCountForHostDelegateField(hostId, out error);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000317E File Offset: 0x0000137E
		public static int GetOutgoingMessageCountForConnection(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingMessageCountForConnectionDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00003196 File Offset: 0x00001396
		public static int GetOutgoingUserBytesCount()
		{
			return NetworkTransport.GetOutgoingUserBytesCountDelegateField();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000031A2 File Offset: 0x000013A2
		public static int GetOutgoingUserBytesCountForHost(int hostId, out byte error)
		{
			return NetworkTransport.GetOutgoingUserBytesCountForHostDelegateField(hostId, out error);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000031B6 File Offset: 0x000013B6
		public static int GetOutgoingUserBytesCountForConnection(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingUserBytesCountForConnectionDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000031CE File Offset: 0x000013CE
		public static int GetOutgoingSystemBytesCount()
		{
			return NetworkTransport.GetOutgoingSystemBytesCountDelegateField();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000031DA File Offset: 0x000013DA
		public static int GetOutgoingSystemBytesCountForHost(int hostId, out byte error)
		{
			return NetworkTransport.GetOutgoingSystemBytesCountForHostDelegateField(hostId, out error);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000031EE File Offset: 0x000013EE
		public static int GetOutgoingSystemBytesCountForConnection(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingSystemBytesCountForConnectionDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003206 File Offset: 0x00001406
		public static int GetOutgoingFullBytesCount()
		{
			return NetworkTransport.GetOutgoingFullBytesCountDelegateField();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003212 File Offset: 0x00001412
		public static int GetOutgoingFullBytesCountForHost(int hostId, out byte error)
		{
			return NetworkTransport.GetOutgoingFullBytesCountForHostDelegateField(hostId, out error);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003226 File Offset: 0x00001426
		public static int GetOutgoingFullBytesCountForConnection(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.GetOutgoingFullBytesCountForConnectionDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003240 File Offset: 0x00001440
		public static int GetPacketSentRate(int hostId, int connectionId, out byte error)
		{
			error = 0;
			return 0;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003258 File Offset: 0x00001458
		public static int GetPacketReceivedRate(int hostId, int connectionId, out byte error)
		{
			error = 0;
			return 0;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003270 File Offset: 0x00001470
		public static int GetRemotePacketReceivedRate(int hostId, int connectionId, out byte error)
		{
			error = 0;
			return 0;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003288 File Offset: 0x00001488
		public static int GetNetIOTimeuS()
		{
			return 0;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000329C File Offset: 0x0000149C
		public static string GetConnectionInfo(int hostId, int connectionId, out int port, out ulong network, out ushort dstNode, out byte error)
		{
			IntPtr intPtr = NetworkTransport.GetConnectionInfoDelegateField(hostId, connectionId, out port, out network, out dstNode, out error);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000032D8 File Offset: 0x000014D8
		public static void GetConnectionInfo(int hostId, int connectionId, out string address, out int port, out UnityEngine.Networking.Types.NetworkID network, out UnityEngine.Networking.Types.NodeID dstNode, out byte error)
		{
			ulong num;
			ushort num2;
			address = NetworkTransport.GetConnectionInfo(hostId, connectionId, out port, out num, out num2, out error);
			network = (UnityEngine.Networking.Types.NetworkID)num;
			dstNode = (UnityEngine.Networking.Types.NodeID)num2;
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000032FE File Offset: 0x000014FE
		public static int GetNetworkTimestamp()
		{
			return NetworkTransport.GetNetworkTimestampDelegateField();
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000330A File Offset: 0x0000150A
		public static int GetRemoteDelayTimeMS(int hostId, int connectionId, int remoteTime, out byte error)
		{
			return NetworkTransport.GetRemoteDelayTimeMSDelegateField(hostId, connectionId, remoteTime, out error);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003328 File Offset: 0x00001528
		public static bool StartSendMulticast(int hostId, int channelId, Il2CppStructArray<byte> buffer, int size, out byte error)
		{
			return NetworkTransport.StartSendMulticastInternal(hostId, channelId, buffer, size, out error);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003345 File Offset: 0x00001545
		public static bool StartSendMulticastInternal(int hostId, int channelId, [Out] Il2CppStructArray<byte> buffer, int size, out byte error)
		{
			return NetworkTransport.StartSendMulticastInternalDelegateField(hostId, channelId, IL2CPP.Il2CppObjectBaseToPtr(buffer), size, out error);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000336A File Offset: 0x0000156A
		public static bool SendMulticast(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.SendMulticastDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003382 File Offset: 0x00001582
		public static bool FinishSendMulticast(int hostId, out byte error)
		{
			return NetworkTransport.FinishSendMulticastDelegateField(hostId, out error);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00003396 File Offset: 0x00001596
		public static int GetMaxPacketSize()
		{
			return NetworkTransport.GetMaxPacketSizeDelegateField();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000033A2 File Offset: 0x000015A2
		public static bool RemoveHost(int hostId)
		{
			return NetworkTransport.RemoveHostDelegateField(hostId);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000033B4 File Offset: 0x000015B4
		public static bool IsStarted
		{
			get
			{
				return NetworkTransport.IsStartedInternal();
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000033CB File Offset: 0x000015CB
		public static bool IsStartedInternal()
		{
			return NetworkTransport.IsStartedInternalDelegateField();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000033D7 File Offset: 0x000015D7
		public static int Connect(int hostId, string address, int port, int exeptionConnectionId, out byte error)
		{
			return NetworkTransport.ConnectDelegateField(hostId, IL2CPP.ManagedStringToIl2Cpp(address), port, exeptionConnectionId, out error);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000033FC File Offset: 0x000015FC
		public static int ConnectWithSimulatorInternal(int hostId, string address, int port, int exeptionConnectionId, out byte error, ConnectionSimulatorConfigInternal conf)
		{
			return NetworkTransport.ConnectWithSimulatorInternalDelegateField(hostId, IL2CPP.ManagedStringToIl2Cpp(address), port, exeptionConnectionId, out error, IL2CPP.Il2CppObjectBaseToPtr(conf));
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000342C File Offset: 0x0000162C
		public static int ConnectWithSimulator(int hostId, string address, int port, int exeptionConnectionId, out byte error, ConnectionSimulatorConfig conf)
		{
			return NetworkTransport.ConnectWithSimulatorInternal(hostId, address, port, exeptionConnectionId, out error, new ConnectionSimulatorConfigInternal(conf));
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003450 File Offset: 0x00001650
		public static bool Disconnect(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.DisconnectDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003468 File Offset: 0x00001668
		public static int Internal_ConnectEndPoint(int hostId, [Out] Il2CppStructArray<byte> sockAddrStorage, int sockAddrStorageLen, int exceptionConnectionId, out byte error)
		{
			return NetworkTransport.Internal_ConnectEndPointDelegateField(hostId, IL2CPP.Il2CppObjectBaseToPtr(sockAddrStorage), sockAddrStorageLen, exceptionConnectionId, out error);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00003490 File Offset: 0x00001690
		public static bool Send(int hostId, int connectionId, int channelId, Il2CppStructArray<byte> buffer, int size, out byte error)
		{
			bool flag = buffer == null;
			if (flag)
			{
				throw new NullReferenceException("send buffer is not initialized");
			}
			return NetworkTransport.SendWrapper(hostId, connectionId, channelId, buffer, size, out error);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000034C2 File Offset: 0x000016C2
		public static bool SendWrapper(int hostId, int connectionId, int channelId, [Out] Il2CppStructArray<byte> buffer, int size, out byte error)
		{
			return NetworkTransport.SendWrapperDelegateField(hostId, connectionId, channelId, IL2CPP.Il2CppObjectBaseToPtr(buffer), size, out error);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000034EC File Offset: 0x000016EC
		public static bool QueueMessageForSending(int hostId, int connectionId, int channelId, Il2CppStructArray<byte> buffer, int size, out byte error)
		{
			bool flag = buffer == null;
			if (flag)
			{
				throw new NullReferenceException("send buffer is not initialized");
			}
			return NetworkTransport.QueueMessageForSendingWrapper(hostId, connectionId, channelId, buffer, size, out error);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000351E File Offset: 0x0000171E
		public static bool QueueMessageForSendingWrapper(int hostId, int connectionId, int channelId, [Out] Il2CppStructArray<byte> buffer, int size, out byte error)
		{
			return NetworkTransport.QueueMessageForSendingWrapperDelegateField(hostId, connectionId, channelId, IL2CPP.Il2CppObjectBaseToPtr(buffer), size, out error);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003547 File Offset: 0x00001747
		public static bool SendQueuedMessages(int hostId, int connectionId, out byte error)
		{
			return NetworkTransport.SendQueuedMessagesDelegateField(hostId, connectionId, out error);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003560 File Offset: 0x00001760
		public static NetworkEventType Receive(out int hostId, out int connectionId, out int channelId, Il2CppStructArray<byte> buffer, int bufferSize, out int receivedSize, out byte error)
		{
			return (NetworkEventType)NetworkTransport.PopData(out hostId, out connectionId, out channelId, buffer, bufferSize, out receivedSize, out error);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00003581 File Offset: 0x00001781
		public static int PopData(out int hostId, out int connectionId, out int channelId, [Out] Il2CppStructArray<byte> buffer, int bufferSize, out int receivedSize, out byte error)
		{
			return NetworkTransport.PopDataDelegateField(out hostId, out connectionId, out channelId, IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferSize, out receivedSize, out error);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000035B0 File Offset: 0x000017B0
		public static NetworkEventType ReceiveFromHost(int hostId, out int connectionId, out int channelId, Il2CppStructArray<byte> buffer, int bufferSize, out int receivedSize, out byte error)
		{
			return (NetworkEventType)NetworkTransport.PopDataFromHost(hostId, out connectionId, out channelId, buffer, bufferSize, out receivedSize, out error);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000035D1 File Offset: 0x000017D1
		public static int PopDataFromHost(int hostId, out int connectionId, out int channelId, [Out] Il2CppStructArray<byte> buffer, int bufferSize, out int receivedSize, out byte error)
		{
			return NetworkTransport.PopDataFromHostDelegateField(hostId, out connectionId, out channelId, IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferSize, out receivedSize, out error);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000035FE File Offset: 0x000017FE
		public static void SetPacketStat(int direction, int packetStatId, int numMsgs, int numBytes)
		{
			NetworkTransport.SetPacketStatDelegateField(direction, packetStatId, numMsgs, numBytes);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x0000361A File Offset: 0x0000181A
		public static void SetNetworkEventAvailableCallback(Action<int> callback)
		{
			NetworkTransport.SetNetworkEventAvailableCallbackDelegateField(IL2CPP.Il2CppObjectBaseToPtr(callback));
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000362F File Offset: 0x0000182F
		public static void Cleanup()
		{
			NetworkTransport.CleanupDelegateField();
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000363B File Offset: 0x0000183B
		public static bool NotifyWhenConnectionReadyForSend(int hostId, int connectionId, int notificationLevel, out byte error)
		{
			return NetworkTransport.NotifyWhenConnectionReadyForSendDelegateField(hostId, connectionId, notificationLevel, out error);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00003657 File Offset: 0x00001857
		public static int GetHostPort(int hostId)
		{
			return NetworkTransport.GetHostPortDelegateField(hostId);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00003668 File Offset: 0x00001868
		public static bool StartBroadcastDiscoveryWithData(int hostId, int broadcastPort, int key, int version, int subversion, [Out] Il2CppStructArray<byte> buffer, int size, int timeout, out byte error)
		{
			return NetworkTransport.StartBroadcastDiscoveryWithDataDelegateField(hostId, broadcastPort, key, version, subversion, IL2CPP.Il2CppObjectBaseToPtr(buffer), size, timeout, out error);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000036A8 File Offset: 0x000018A8
		public static bool StartBroadcastDiscoveryWithoutData(int hostId, int broadcastPort, int key, int version, int subversion, int timeout, out byte error)
		{
			return NetworkTransport.StartBroadcastDiscoveryWithoutDataDelegateField(hostId, broadcastPort, key, version, subversion, timeout, out error);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000036D0 File Offset: 0x000018D0
		public static bool StartBroadcastDiscovery(int hostId, int broadcastPort, int key, int version, int subversion, Il2CppStructArray<byte> buffer, int size, int timeout, out byte error)
		{
			bool flag = buffer != null;
			if (flag)
			{
				bool flag2 = buffer.Length < size;
				if (flag2)
				{
					throw new ArgumentOutOfRangeException("Size: " + size.ToString() + " > buffer.Length " + buffer.Length.ToString());
				}
				bool flag3 = size == 0;
				if (flag3)
				{
					throw new ArgumentOutOfRangeException("Size is zero while buffer exists, please pass null and 0 as buffer and size parameters");
				}
			}
			bool flag4 = buffer == null;
			bool flag5;
			if (flag4)
			{
				flag5 = NetworkTransport.StartBroadcastDiscoveryWithoutData(hostId, broadcastPort, key, version, subversion, timeout, out error);
			}
			else
			{
				flag5 = NetworkTransport.StartBroadcastDiscoveryWithData(hostId, broadcastPort, key, version, subversion, buffer, size, timeout, out error);
			}
			return flag5;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00003768 File Offset: 0x00001968
		public static void StopBroadcastDiscovery()
		{
			NetworkTransport.StopBroadcastDiscoveryDelegateField();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00003774 File Offset: 0x00001974
		public static bool IsBroadcastDiscoveryRunning()
		{
			return NetworkTransport.IsBroadcastDiscoveryRunningDelegateField();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00003780 File Offset: 0x00001980
		public static void SetBroadcastCredentials(int hostId, int key, int version, int subversion, out byte error)
		{
			NetworkTransport.SetBroadcastCredentialsDelegateField(hostId, key, version, subversion, out error);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000037A0 File Offset: 0x000019A0
		public static string GetBroadcastConnectionInfo(int hostId, out int port, out byte error)
		{
			IntPtr intPtr = NetworkTransport.GetBroadcastConnectionInfoDelegateField(hostId, out port, out error);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000037D0 File Offset: 0x000019D0
		public static void GetBroadcastConnectionInfo(int hostId, out string address, out int port, out byte error)
		{
			address = NetworkTransport.GetBroadcastConnectionInfo(hostId, out port, out error);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000037DD File Offset: 0x000019DD
		public static void GetBroadcastConnectionMessage(int hostId, Il2CppStructArray<byte> buffer, int bufferSize, out int receivedSize, out byte error)
		{
			NetworkTransport.GetBroadcastConnectionMessageInternal(hostId, buffer, bufferSize, out receivedSize, out error);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000037EC File Offset: 0x000019EC
		public static void SetMulticastLock(bool enabled)
		{
			NetworkTransport.SetMulticastLockDelegateField(enabled);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000037FC File Offset: 0x000019FC
		public static void GetBroadcastConnectionMessageInternal(int hostId, [Out] Il2CppStructArray<byte> buffer, int bufferSize, out int receivedSize, out byte error)
		{
			NetworkTransport.GetBroadcastConnectionMessageInternalDelegateField(hostId, IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferSize, out receivedSize, out error);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002050 File Offset: 0x00000250
		public static void CheckTopology(HostTopology topology)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00003821 File Offset: 0x00001A21
		public static bool LoadEncryptionLibraryInternal(string libraryName)
		{
			return NetworkTransport.LoadEncryptionLibraryInternalDelegateField(IL2CPP.ManagedStringToIl2Cpp(libraryName));
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00003838 File Offset: 0x00001A38
		public static bool LoadEncryptionLibrary(string libraryName)
		{
			return NetworkTransport.LoadEncryptionLibraryInternal(libraryName);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00003850 File Offset: 0x00001A50
		public static void UnloadEncryptionLibraryInternal()
		{
			NetworkTransport.UnloadEncryptionLibraryInternalDelegateField();
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000385C File Offset: 0x00001A5C
		public static void UnloadEncryptionLibrary()
		{
			NetworkTransport.UnloadEncryptionLibraryInternal();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00003865 File Offset: 0x00001A65
		public static bool IsEncryptionActiveInternal()
		{
			return NetworkTransport.IsEncryptionActiveInternalDelegateField();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00003874 File Offset: 0x00001A74
		public static bool IsEncryptionActive()
		{
			return NetworkTransport.IsEncryptionActiveInternal();
		}

		// Token: 0x06000119 RID: 281 RVA: 0x0000388B File Offset: 0x00001A8B
		public static short GetEncryptionSafeMaxPacketSizeInternal(short maxPacketSize)
		{
			return NetworkTransport.GetEncryptionSafeMaxPacketSizeInternalDelegateField(maxPacketSize);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000389C File Offset: 0x00001A9C
		public static short GetEncryptionSafeMaxPacketSize(short maxPacketSize)
		{
			return NetworkTransport.GetEncryptionSafeMaxPacketSizeInternal(maxPacketSize);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000038B4 File Offset: 0x00001AB4
		public static bool DoesEndPointUsePlatformProtocols(EndPoint endPoint)
		{
			bool flag = endPoint.GetType().FullName == "UnityEngine.PS4.SceEndPoint";
			if (flag)
			{
				SocketAddress socketAddress = endPoint.Serialize();
				bool flag2 = socketAddress[8] != 0 || socketAddress[9] > 0;
				if (flag2)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002050 File Offset: 0x00000250
		public static int ConnectEndPoint(int hostId, EndPoint endPoint, int exceptionConnectionId, out byte error)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000034 RID: 52
		private static readonly NetworkTransport.InitializeClassDelegate InitializeClassDelegateField = IL2CPP.ResolveICall<NetworkTransport.InitializeClassDelegate>("UnityEngine.Networking.NetworkTransport::InitializeClass");

		// Token: 0x04000035 RID: 53
		private static readonly NetworkTransport.InitializeClassWithConfigDelegate InitializeClassWithConfigDelegateField = IL2CPP.ResolveICall<NetworkTransport.InitializeClassWithConfigDelegate>("UnityEngine.Networking.NetworkTransport::InitializeClassWithConfig");

		// Token: 0x04000036 RID: 54
		private static readonly NetworkTransport.AddHostInternalDelegate AddHostInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.AddHostInternalDelegate>("UnityEngine.Networking.NetworkTransport::AddHostInternal");

		// Token: 0x04000037 RID: 55
		private static readonly NetworkTransport.AddWsHostInternalDelegate AddWsHostInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.AddWsHostInternalDelegate>("UnityEngine.Networking.NetworkTransport::AddWsHostInternal");

		// Token: 0x04000038 RID: 56
		private static readonly NetworkTransport.ConnectAsNetworkHostInternalDelegate ConnectAsNetworkHostInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.ConnectAsNetworkHostInternalDelegate>("UnityEngine.Networking.NetworkTransport::ConnectAsNetworkHostInternal");

		// Token: 0x04000039 RID: 57
		private static readonly NetworkTransport.DisconnectNetworkHostDelegate DisconnectNetworkHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.DisconnectNetworkHostDelegate>("UnityEngine.Networking.NetworkTransport::DisconnectNetworkHost");

		// Token: 0x0400003A RID: 58
		private static readonly NetworkTransport.ReceiveRelayEventFromHostInternalDelegate ReceiveRelayEventFromHostInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.ReceiveRelayEventFromHostInternalDelegate>("UnityEngine.Networking.NetworkTransport::ReceiveRelayEventFromHostInternal");

		// Token: 0x0400003B RID: 59
		private static readonly NetworkTransport.ConnectToNetworkPeerInternalDelegate ConnectToNetworkPeerInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.ConnectToNetworkPeerInternalDelegate>("UnityEngine.Networking.NetworkTransport::ConnectToNetworkPeerInternal");

		// Token: 0x0400003C RID: 60
		private static readonly NetworkTransport.GetIncomingMessageQueueSizeDelegate GetIncomingMessageQueueSizeDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetIncomingMessageQueueSizeDelegate>("UnityEngine.Networking.NetworkTransport::GetIncomingMessageQueueSize");

		// Token: 0x0400003D RID: 61
		private static readonly NetworkTransport.GetOutgoingMessageQueueSizeDelegate GetOutgoingMessageQueueSizeDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingMessageQueueSizeDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingMessageQueueSize");

		// Token: 0x0400003E RID: 62
		private static readonly NetworkTransport.GetCurrentRTTDelegate GetCurrentRTTDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetCurrentRTTDelegate>("UnityEngine.Networking.NetworkTransport::GetCurrentRTT");

		// Token: 0x0400003F RID: 63
		private static readonly NetworkTransport.GetIncomingPacketLossCountDelegate GetIncomingPacketLossCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetIncomingPacketLossCountDelegate>("UnityEngine.Networking.NetworkTransport::GetIncomingPacketLossCount");

		// Token: 0x04000040 RID: 64
		private static readonly NetworkTransport.GetIncomingPacketCountDelegate GetIncomingPacketCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetIncomingPacketCountDelegate>("UnityEngine.Networking.NetworkTransport::GetIncomingPacketCount");

		// Token: 0x04000041 RID: 65
		private static readonly NetworkTransport.GetOutgoingPacketNetworkLossPercentDelegate GetOutgoingPacketNetworkLossPercentDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingPacketNetworkLossPercentDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingPacketNetworkLossPercent");

		// Token: 0x04000042 RID: 66
		private static readonly NetworkTransport.GetOutgoingPacketOverflowLossPercentDelegate GetOutgoingPacketOverflowLossPercentDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingPacketOverflowLossPercentDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingPacketOverflowLossPercent");

		// Token: 0x04000043 RID: 67
		private static readonly NetworkTransport.GetMaxAllowedBandwidthDelegate GetMaxAllowedBandwidthDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetMaxAllowedBandwidthDelegate>("UnityEngine.Networking.NetworkTransport::GetMaxAllowedBandwidth");

		// Token: 0x04000044 RID: 68
		private static readonly NetworkTransport.GetAckBufferCountDelegate GetAckBufferCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetAckBufferCountDelegate>("UnityEngine.Networking.NetworkTransport::GetAckBufferCount");

		// Token: 0x04000045 RID: 69
		private static readonly NetworkTransport.GetIncomingPacketDropCountForAllHostsDelegate GetIncomingPacketDropCountForAllHostsDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetIncomingPacketDropCountForAllHostsDelegate>("UnityEngine.Networking.NetworkTransport::GetIncomingPacketDropCountForAllHosts");

		// Token: 0x04000046 RID: 70
		private static readonly NetworkTransport.GetIncomingPacketCountForAllHostsDelegate GetIncomingPacketCountForAllHostsDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetIncomingPacketCountForAllHostsDelegate>("UnityEngine.Networking.NetworkTransport::GetIncomingPacketCountForAllHosts");

		// Token: 0x04000047 RID: 71
		private static readonly NetworkTransport.GetOutgoingPacketCountDelegate GetOutgoingPacketCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingPacketCountDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingPacketCount");

		// Token: 0x04000048 RID: 72
		private static readonly NetworkTransport.GetOutgoingPacketCountForHostDelegate GetOutgoingPacketCountForHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingPacketCountForHostDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingPacketCountForHost");

		// Token: 0x04000049 RID: 73
		private static readonly NetworkTransport.GetOutgoingPacketCountForConnectionDelegate GetOutgoingPacketCountForConnectionDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingPacketCountForConnectionDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingPacketCountForConnection");

		// Token: 0x0400004A RID: 74
		private static readonly NetworkTransport.GetOutgoingMessageCountDelegate GetOutgoingMessageCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingMessageCountDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingMessageCount");

		// Token: 0x0400004B RID: 75
		private static readonly NetworkTransport.GetOutgoingMessageCountForHostDelegate GetOutgoingMessageCountForHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingMessageCountForHostDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingMessageCountForHost");

		// Token: 0x0400004C RID: 76
		private static readonly NetworkTransport.GetOutgoingMessageCountForConnectionDelegate GetOutgoingMessageCountForConnectionDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingMessageCountForConnectionDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingMessageCountForConnection");

		// Token: 0x0400004D RID: 77
		private static readonly NetworkTransport.GetOutgoingUserBytesCountDelegate GetOutgoingUserBytesCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingUserBytesCountDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingUserBytesCount");

		// Token: 0x0400004E RID: 78
		private static readonly NetworkTransport.GetOutgoingUserBytesCountForHostDelegate GetOutgoingUserBytesCountForHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingUserBytesCountForHostDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingUserBytesCountForHost");

		// Token: 0x0400004F RID: 79
		private static readonly NetworkTransport.GetOutgoingUserBytesCountForConnectionDelegate GetOutgoingUserBytesCountForConnectionDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingUserBytesCountForConnectionDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingUserBytesCountForConnection");

		// Token: 0x04000050 RID: 80
		private static readonly NetworkTransport.GetOutgoingSystemBytesCountDelegate GetOutgoingSystemBytesCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingSystemBytesCountDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingSystemBytesCount");

		// Token: 0x04000051 RID: 81
		private static readonly NetworkTransport.GetOutgoingSystemBytesCountForHostDelegate GetOutgoingSystemBytesCountForHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingSystemBytesCountForHostDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingSystemBytesCountForHost");

		// Token: 0x04000052 RID: 82
		private static readonly NetworkTransport.GetOutgoingSystemBytesCountForConnectionDelegate GetOutgoingSystemBytesCountForConnectionDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingSystemBytesCountForConnectionDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingSystemBytesCountForConnection");

		// Token: 0x04000053 RID: 83
		private static readonly NetworkTransport.GetOutgoingFullBytesCountDelegate GetOutgoingFullBytesCountDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingFullBytesCountDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingFullBytesCount");

		// Token: 0x04000054 RID: 84
		private static readonly NetworkTransport.GetOutgoingFullBytesCountForHostDelegate GetOutgoingFullBytesCountForHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingFullBytesCountForHostDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingFullBytesCountForHost");

		// Token: 0x04000055 RID: 85
		private static readonly NetworkTransport.GetOutgoingFullBytesCountForConnectionDelegate GetOutgoingFullBytesCountForConnectionDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetOutgoingFullBytesCountForConnectionDelegate>("UnityEngine.Networking.NetworkTransport::GetOutgoingFullBytesCountForConnection");

		// Token: 0x04000056 RID: 86
		private static readonly NetworkTransport.GetConnectionInfoDelegate GetConnectionInfoDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetConnectionInfoDelegate>("UnityEngine.Networking.NetworkTransport::GetConnectionInfo");

		// Token: 0x04000057 RID: 87
		private static readonly NetworkTransport.GetNetworkTimestampDelegate GetNetworkTimestampDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetNetworkTimestampDelegate>("UnityEngine.Networking.NetworkTransport::GetNetworkTimestamp");

		// Token: 0x04000058 RID: 88
		private static readonly NetworkTransport.GetRemoteDelayTimeMSDelegate GetRemoteDelayTimeMSDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetRemoteDelayTimeMSDelegate>("UnityEngine.Networking.NetworkTransport::GetRemoteDelayTimeMS");

		// Token: 0x04000059 RID: 89
		private static readonly NetworkTransport.StartSendMulticastInternalDelegate StartSendMulticastInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.StartSendMulticastInternalDelegate>("UnityEngine.Networking.NetworkTransport::StartSendMulticastInternal");

		// Token: 0x0400005A RID: 90
		private static readonly NetworkTransport.SendMulticastDelegate SendMulticastDelegateField = IL2CPP.ResolveICall<NetworkTransport.SendMulticastDelegate>("UnityEngine.Networking.NetworkTransport::SendMulticast");

		// Token: 0x0400005B RID: 91
		private static readonly NetworkTransport.FinishSendMulticastDelegate FinishSendMulticastDelegateField = IL2CPP.ResolveICall<NetworkTransport.FinishSendMulticastDelegate>("UnityEngine.Networking.NetworkTransport::FinishSendMulticast");

		// Token: 0x0400005C RID: 92
		private static readonly NetworkTransport.GetMaxPacketSizeDelegate GetMaxPacketSizeDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetMaxPacketSizeDelegate>("UnityEngine.Networking.NetworkTransport::GetMaxPacketSize");

		// Token: 0x0400005D RID: 93
		private static readonly NetworkTransport.RemoveHostDelegate RemoveHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.RemoveHostDelegate>("UnityEngine.Networking.NetworkTransport::RemoveHost");

		// Token: 0x0400005E RID: 94
		private static readonly NetworkTransport.IsStartedInternalDelegate IsStartedInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.IsStartedInternalDelegate>("UnityEngine.Networking.NetworkTransport::IsStartedInternal");

		// Token: 0x0400005F RID: 95
		private static readonly NetworkTransport.ConnectDelegate ConnectDelegateField = IL2CPP.ResolveICall<NetworkTransport.ConnectDelegate>("UnityEngine.Networking.NetworkTransport::Connect");

		// Token: 0x04000060 RID: 96
		private static readonly NetworkTransport.ConnectWithSimulatorInternalDelegate ConnectWithSimulatorInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.ConnectWithSimulatorInternalDelegate>("UnityEngine.Networking.NetworkTransport::ConnectWithSimulatorInternal");

		// Token: 0x04000061 RID: 97
		private static readonly NetworkTransport.DisconnectDelegate DisconnectDelegateField = IL2CPP.ResolveICall<NetworkTransport.DisconnectDelegate>("UnityEngine.Networking.NetworkTransport::Disconnect");

		// Token: 0x04000062 RID: 98
		private static readonly NetworkTransport.Internal_ConnectEndPointDelegate Internal_ConnectEndPointDelegateField = IL2CPP.ResolveICall<NetworkTransport.Internal_ConnectEndPointDelegate>("UnityEngine.Networking.NetworkTransport::Internal_ConnectEndPoint");

		// Token: 0x04000063 RID: 99
		private static readonly NetworkTransport.SendWrapperDelegate SendWrapperDelegateField = IL2CPP.ResolveICall<NetworkTransport.SendWrapperDelegate>("UnityEngine.Networking.NetworkTransport::SendWrapper");

		// Token: 0x04000064 RID: 100
		private static readonly NetworkTransport.QueueMessageForSendingWrapperDelegate QueueMessageForSendingWrapperDelegateField = IL2CPP.ResolveICall<NetworkTransport.QueueMessageForSendingWrapperDelegate>("UnityEngine.Networking.NetworkTransport::QueueMessageForSendingWrapper");

		// Token: 0x04000065 RID: 101
		private static readonly NetworkTransport.SendQueuedMessagesDelegate SendQueuedMessagesDelegateField = IL2CPP.ResolveICall<NetworkTransport.SendQueuedMessagesDelegate>("UnityEngine.Networking.NetworkTransport::SendQueuedMessages");

		// Token: 0x04000066 RID: 102
		private static readonly NetworkTransport.PopDataDelegate PopDataDelegateField = IL2CPP.ResolveICall<NetworkTransport.PopDataDelegate>("UnityEngine.Networking.NetworkTransport::PopData");

		// Token: 0x04000067 RID: 103
		private static readonly NetworkTransport.PopDataFromHostDelegate PopDataFromHostDelegateField = IL2CPP.ResolveICall<NetworkTransport.PopDataFromHostDelegate>("UnityEngine.Networking.NetworkTransport::PopDataFromHost");

		// Token: 0x04000068 RID: 104
		private static readonly NetworkTransport.SetPacketStatDelegate SetPacketStatDelegateField = IL2CPP.ResolveICall<NetworkTransport.SetPacketStatDelegate>("UnityEngine.Networking.NetworkTransport::SetPacketStat");

		// Token: 0x04000069 RID: 105
		private static readonly NetworkTransport.SetNetworkEventAvailableCallbackDelegate SetNetworkEventAvailableCallbackDelegateField = IL2CPP.ResolveICall<NetworkTransport.SetNetworkEventAvailableCallbackDelegate>("UnityEngine.Networking.NetworkTransport::SetNetworkEventAvailableCallback");

		// Token: 0x0400006A RID: 106
		private static readonly NetworkTransport.CleanupDelegate CleanupDelegateField = IL2CPP.ResolveICall<NetworkTransport.CleanupDelegate>("UnityEngine.Networking.NetworkTransport::Cleanup");

		// Token: 0x0400006B RID: 107
		private static readonly NetworkTransport.NotifyWhenConnectionReadyForSendDelegate NotifyWhenConnectionReadyForSendDelegateField = IL2CPP.ResolveICall<NetworkTransport.NotifyWhenConnectionReadyForSendDelegate>("UnityEngine.Networking.NetworkTransport::NotifyWhenConnectionReadyForSend");

		// Token: 0x0400006C RID: 108
		private static readonly NetworkTransport.GetHostPortDelegate GetHostPortDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetHostPortDelegate>("UnityEngine.Networking.NetworkTransport::GetHostPort");

		// Token: 0x0400006D RID: 109
		private static readonly NetworkTransport.StartBroadcastDiscoveryWithDataDelegate StartBroadcastDiscoveryWithDataDelegateField = IL2CPP.ResolveICall<NetworkTransport.StartBroadcastDiscoveryWithDataDelegate>("UnityEngine.Networking.NetworkTransport::StartBroadcastDiscoveryWithData");

		// Token: 0x0400006E RID: 110
		private static readonly NetworkTransport.StartBroadcastDiscoveryWithoutDataDelegate StartBroadcastDiscoveryWithoutDataDelegateField = IL2CPP.ResolveICall<NetworkTransport.StartBroadcastDiscoveryWithoutDataDelegate>("UnityEngine.Networking.NetworkTransport::StartBroadcastDiscoveryWithoutData");

		// Token: 0x0400006F RID: 111
		private static readonly NetworkTransport.StopBroadcastDiscoveryDelegate StopBroadcastDiscoveryDelegateField = IL2CPP.ResolveICall<NetworkTransport.StopBroadcastDiscoveryDelegate>("UnityEngine.Networking.NetworkTransport::StopBroadcastDiscovery");

		// Token: 0x04000070 RID: 112
		private static readonly NetworkTransport.IsBroadcastDiscoveryRunningDelegate IsBroadcastDiscoveryRunningDelegateField = IL2CPP.ResolveICall<NetworkTransport.IsBroadcastDiscoveryRunningDelegate>("UnityEngine.Networking.NetworkTransport::IsBroadcastDiscoveryRunning");

		// Token: 0x04000071 RID: 113
		private static readonly NetworkTransport.SetBroadcastCredentialsDelegate SetBroadcastCredentialsDelegateField = IL2CPP.ResolveICall<NetworkTransport.SetBroadcastCredentialsDelegate>("UnityEngine.Networking.NetworkTransport::SetBroadcastCredentials");

		// Token: 0x04000072 RID: 114
		private static readonly NetworkTransport.GetBroadcastConnectionInfoDelegate GetBroadcastConnectionInfoDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetBroadcastConnectionInfoDelegate>("UnityEngine.Networking.NetworkTransport::GetBroadcastConnectionInfo");

		// Token: 0x04000073 RID: 115
		private static readonly NetworkTransport.SetMulticastLockDelegate SetMulticastLockDelegateField = IL2CPP.ResolveICall<NetworkTransport.SetMulticastLockDelegate>("UnityEngine.Networking.NetworkTransport::SetMulticastLock");

		// Token: 0x04000074 RID: 116
		private static readonly NetworkTransport.GetBroadcastConnectionMessageInternalDelegate GetBroadcastConnectionMessageInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetBroadcastConnectionMessageInternalDelegate>("UnityEngine.Networking.NetworkTransport::GetBroadcastConnectionMessageInternal");

		// Token: 0x04000075 RID: 117
		private static readonly NetworkTransport.LoadEncryptionLibraryInternalDelegate LoadEncryptionLibraryInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.LoadEncryptionLibraryInternalDelegate>("UnityEngine.Networking.NetworkTransport::LoadEncryptionLibraryInternal");

		// Token: 0x04000076 RID: 118
		private static readonly NetworkTransport.UnloadEncryptionLibraryInternalDelegate UnloadEncryptionLibraryInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.UnloadEncryptionLibraryInternalDelegate>("UnityEngine.Networking.NetworkTransport::UnloadEncryptionLibraryInternal");

		// Token: 0x04000077 RID: 119
		private static readonly NetworkTransport.IsEncryptionActiveInternalDelegate IsEncryptionActiveInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.IsEncryptionActiveInternalDelegate>("UnityEngine.Networking.NetworkTransport::IsEncryptionActiveInternal");

		// Token: 0x04000078 RID: 120
		private static readonly NetworkTransport.GetEncryptionSafeMaxPacketSizeInternalDelegate GetEncryptionSafeMaxPacketSizeInternalDelegateField = IL2CPP.ResolveICall<NetworkTransport.GetEncryptionSafeMaxPacketSizeInternalDelegate>("UnityEngine.Networking.NetworkTransport::GetEncryptionSafeMaxPacketSizeInternal");

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x0600011E RID: 286
		private delegate void InitializeClassDelegate();

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000120 RID: 288
		private delegate void InitializeClassWithConfigDelegate(IntPtr config);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000122 RID: 290
		private delegate int AddHostInternalDelegate(IntPtr topologyInt, IntPtr ip, int port, int minTimeout, int maxTimeout);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000124 RID: 292
		private delegate int AddWsHostInternalDelegate(IntPtr topologyInt, IntPtr ip, int port);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000126 RID: 294
		private delegate void ConnectAsNetworkHostInternalDelegate(int hostId, IntPtr address, int port, ulong network, ulong source, ushort node, [Out] IntPtr error);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x06000128 RID: 296
		private delegate void DisconnectNetworkHostDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x0600012A RID: 298
		private delegate int ReceiveRelayEventFromHostInternalDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x0600012C RID: 300
		private delegate int ConnectToNetworkPeerInternalDelegate(int hostId, IntPtr address, int port, int exceptionConnectionId, int relaySlotId, ulong network, ulong source, ushort node, int bytesPerSec, float bucketSizeFactor, [Out] IntPtr error);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x0600012E RID: 302
		private delegate int GetIncomingMessageQueueSizeDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x06000130 RID: 304
		private delegate int GetOutgoingMessageQueueSizeDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x06000132 RID: 306
		private delegate int GetCurrentRTTDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000134 RID: 308
		private delegate int GetIncomingPacketLossCountDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000136 RID: 310
		private delegate int GetIncomingPacketCountDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x06000138 RID: 312
		private delegate int GetOutgoingPacketNetworkLossPercentDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x0600013A RID: 314
		private delegate int GetOutgoingPacketOverflowLossPercentDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600013C RID: 316
		private delegate int GetMaxAllowedBandwidthDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600013E RID: 318
		private delegate int GetAckBufferCountDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000140 RID: 320
		private delegate int GetIncomingPacketDropCountForAllHostsDelegate();

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000142 RID: 322
		private delegate int GetIncomingPacketCountForAllHostsDelegate();

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x06000144 RID: 324
		private delegate int GetOutgoingPacketCountDelegate();

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000146 RID: 326
		private delegate int GetOutgoingPacketCountForHostDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x06000148 RID: 328
		private delegate int GetOutgoingPacketCountForConnectionDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x0600014A RID: 330
		private delegate int GetOutgoingMessageCountDelegate();

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x0600014C RID: 332
		private delegate int GetOutgoingMessageCountForHostDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x0600014E RID: 334
		private delegate int GetOutgoingMessageCountForConnectionDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x06000150 RID: 336
		private delegate int GetOutgoingUserBytesCountDelegate();

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000152 RID: 338
		private delegate int GetOutgoingUserBytesCountForHostDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000154 RID: 340
		private delegate int GetOutgoingUserBytesCountForConnectionDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000156 RID: 342
		private delegate int GetOutgoingSystemBytesCountDelegate();

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000158 RID: 344
		private delegate int GetOutgoingSystemBytesCountForHostDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x0600015A RID: 346
		private delegate int GetOutgoingSystemBytesCountForConnectionDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x0600015C RID: 348
		private delegate int GetOutgoingFullBytesCountDelegate();

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600015E RID: 350
		private delegate int GetOutgoingFullBytesCountForHostDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x06000160 RID: 352
		private delegate int GetOutgoingFullBytesCountForConnectionDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x06000162 RID: 354
		private delegate IntPtr GetConnectionInfoDelegate(int hostId, int connectionId, [Out] IntPtr port, [Out] IntPtr network, [Out] IntPtr dstNode, [Out] IntPtr error);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x06000164 RID: 356
		private delegate int GetNetworkTimestampDelegate();

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000166 RID: 358
		private delegate int GetRemoteDelayTimeMSDelegate(int hostId, int connectionId, int remoteTime, [Out] IntPtr error);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x06000168 RID: 360
		private delegate bool StartSendMulticastInternalDelegate(int hostId, int channelId, [Out] IntPtr buffer, int size, [Out] IntPtr error);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x0600016A RID: 362
		private delegate bool SendMulticastDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x0600016C RID: 364
		private delegate bool FinishSendMulticastDelegate(int hostId, [Out] IntPtr error);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x0600016E RID: 366
		private delegate int GetMaxPacketSizeDelegate();

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x06000170 RID: 368
		private delegate bool RemoveHostDelegate(int hostId);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x06000172 RID: 370
		private delegate bool IsStartedInternalDelegate();

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000174 RID: 372
		private delegate int ConnectDelegate(int hostId, IntPtr address, int port, int exeptionConnectionId, [Out] IntPtr error);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000176 RID: 374
		private delegate int ConnectWithSimulatorInternalDelegate(int hostId, IntPtr address, int port, int exeptionConnectionId, [Out] IntPtr error, IntPtr conf);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x06000178 RID: 376
		private delegate bool DisconnectDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x0600017A RID: 378
		private delegate int Internal_ConnectEndPointDelegate(int hostId, [Out] IntPtr sockAddrStorage, int sockAddrStorageLen, int exceptionConnectionId, [Out] IntPtr error);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x0600017C RID: 380
		private delegate bool SendWrapperDelegate(int hostId, int connectionId, int channelId, [Out] IntPtr buffer, int size, [Out] IntPtr error);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x0600017E RID: 382
		private delegate bool QueueMessageForSendingWrapperDelegate(int hostId, int connectionId, int channelId, [Out] IntPtr buffer, int size, [Out] IntPtr error);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x06000180 RID: 384
		private delegate bool SendQueuedMessagesDelegate(int hostId, int connectionId, [Out] IntPtr error);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x06000182 RID: 386
		private delegate int PopDataDelegate([Out] IntPtr hostId, [Out] IntPtr connectionId, [Out] IntPtr channelId, [Out] IntPtr buffer, int bufferSize, [Out] IntPtr receivedSize, [Out] IntPtr error);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x06000184 RID: 388
		private delegate int PopDataFromHostDelegate(int hostId, [Out] IntPtr connectionId, [Out] IntPtr channelId, [Out] IntPtr buffer, int bufferSize, [Out] IntPtr receivedSize, [Out] IntPtr error);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x06000186 RID: 390
		private delegate void SetPacketStatDelegate(int direction, int packetStatId, int numMsgs, int numBytes);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x06000188 RID: 392
		private delegate void SetNetworkEventAvailableCallbackDelegate(IntPtr callback);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x0600018A RID: 394
		private delegate void CleanupDelegate();

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x0600018C RID: 396
		private delegate bool NotifyWhenConnectionReadyForSendDelegate(int hostId, int connectionId, int notificationLevel, [Out] IntPtr error);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x0600018E RID: 398
		private delegate int GetHostPortDelegate(int hostId);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x06000190 RID: 400
		private delegate bool StartBroadcastDiscoveryWithDataDelegate(int hostId, int broadcastPort, int key, int version, int subversion, [Out] IntPtr buffer, int size, int timeout, [Out] IntPtr error);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x06000192 RID: 402
		private delegate bool StartBroadcastDiscoveryWithoutDataDelegate(int hostId, int broadcastPort, int key, int version, int subversion, int timeout, [Out] IntPtr error);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x06000194 RID: 404
		private delegate void StopBroadcastDiscoveryDelegate();

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x06000196 RID: 406
		private delegate bool IsBroadcastDiscoveryRunningDelegate();

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x06000198 RID: 408
		private delegate void SetBroadcastCredentialsDelegate(int hostId, int key, int version, int subversion, [Out] IntPtr error);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x0600019A RID: 410
		private delegate IntPtr GetBroadcastConnectionInfoDelegate(int hostId, [Out] IntPtr port, [Out] IntPtr error);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x0600019C RID: 412
		private delegate void SetMulticastLockDelegate(bool enabled);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x0600019E RID: 414
		private delegate void GetBroadcastConnectionMessageInternalDelegate(int hostId, [Out] IntPtr buffer, int bufferSize, [Out] IntPtr receivedSize, [Out] IntPtr error);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x060001A0 RID: 416
		private delegate bool LoadEncryptionLibraryInternalDelegate(IntPtr libraryName);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x060001A2 RID: 418
		private delegate void UnloadEncryptionLibraryInternalDelegate();

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x060001A4 RID: 420
		private delegate bool IsEncryptionActiveInternalDelegate();

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x060001A6 RID: 422
		private delegate short GetEncryptionSafeMaxPacketSizeInternalDelegate(short maxPacketSize);
	}
}
