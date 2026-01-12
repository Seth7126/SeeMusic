using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine.Networking
{
	// Token: 0x02000002 RID: 2
	public class ConnectionConfigInternal
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public virtual void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000205D File Offset: 0x0000025D
		public override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		public void Dispose()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002073 File Offset: 0x00000273
		public static IntPtr InternalCreate()
		{
			return ConnectionConfigInternal.InternalCreateDelegateField();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000224F File Offset: 0x0000044F
		public static void InternalDestroy(IntPtr ptr)
		{
			ConnectionConfigInternal.InternalDestroyDelegateField(ptr);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000225F File Offset: 0x0000045F
		public byte AddChannel(int value)
		{
			return ConnectionConfigInternal.AddChannelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002275 File Offset: 0x00000475
		public bool SetPacketSize(ushort value)
		{
			return ConnectionConfigInternal.SetPacketSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
		}

		// Token: 0x17000001 RID: 1
		// (set) Token: 0x06000009 RID: 9 RVA: 0x0000228B File Offset: 0x0000048B
		public ushort FragmentSize
		{
			set
			{
				ConnectionConfigInternal.set_FragmentSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000002 RID: 2
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000022A1 File Offset: 0x000004A1
		public uint ResendTimeout
		{
			set
			{
				ConnectionConfigInternal.set_ResendTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000003 RID: 3
		// (set) Token: 0x0600000B RID: 11 RVA: 0x000022B7 File Offset: 0x000004B7
		public uint DisconnectTimeout
		{
			set
			{
				ConnectionConfigInternal.set_DisconnectTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000004 RID: 4
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000022CD File Offset: 0x000004CD
		public uint ConnectTimeout
		{
			set
			{
				ConnectionConfigInternal.set_ConnectTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000022E3 File Offset: 0x000004E3
		public uint MinUpdateTimeout
		{
			set
			{
				ConnectionConfigInternal.set_MinUpdateTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000006 RID: 6
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000022F9 File Offset: 0x000004F9
		public uint PingTimeout
		{
			set
			{
				ConnectionConfigInternal.set_PingTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (set) Token: 0x0600000F RID: 15 RVA: 0x0000230F File Offset: 0x0000050F
		public uint ReducedPingTimeout
		{
			set
			{
				ConnectionConfigInternal.set_ReducedPingTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002325 File Offset: 0x00000525
		public uint AllCostTimeout
		{
			set
			{
				ConnectionConfigInternal.set_AllCostTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (set) Token: 0x06000011 RID: 17 RVA: 0x0000233B File Offset: 0x0000053B
		public byte NetworkDropThreshold
		{
			set
			{
				ConnectionConfigInternal.set_NetworkDropThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002351 File Offset: 0x00000551
		public byte OverflowDropThreshold
		{
			set
			{
				ConnectionConfigInternal.set_OverflowDropThresholdDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000013 RID: 19 RVA: 0x00002367 File Offset: 0x00000567
		public byte MaxConnectionAttempt
		{
			set
			{
				ConnectionConfigInternal.set_MaxConnectionAttemptDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000237D File Offset: 0x0000057D
		public uint AckDelay
		{
			set
			{
				ConnectionConfigInternal.set_AckDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002393 File Offset: 0x00000593
		public uint SendDelay
		{
			set
			{
				ConnectionConfigInternal.set_SendDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000023A9 File Offset: 0x000005A9
		public ushort MaxCombinedReliableMessageSize
		{
			set
			{
				ConnectionConfigInternal.set_MaxCombinedReliableMessageSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000F RID: 15
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000023BF File Offset: 0x000005BF
		public ushort MaxCombinedReliableMessageCount
		{
			set
			{
				ConnectionConfigInternal.set_MaxCombinedReliableMessageCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000023D5 File Offset: 0x000005D5
		public ushort MaxSentMessageQueueSize
		{
			set
			{
				ConnectionConfigInternal.set_MaxSentMessageQueueSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000023EB File Offset: 0x000005EB
		public byte AcksType
		{
			set
			{
				ConnectionConfigInternal.set_AcksTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000012 RID: 18
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002401 File Offset: 0x00000601
		public bool UsePlatformSpecificProtocols
		{
			set
			{
				ConnectionConfigInternal.set_UsePlatformSpecificProtocolsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000013 RID: 19
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002417 File Offset: 0x00000617
		public uint InitialBandwidth
		{
			set
			{
				ConnectionConfigInternal.set_InitialBandwidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000014 RID: 20
		// (set) Token: 0x0600001C RID: 28 RVA: 0x0000242D File Offset: 0x0000062D
		public float BandwidthPeakFactor
		{
			set
			{
				ConnectionConfigInternal.set_BandwidthPeakFactorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000015 RID: 21
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002443 File Offset: 0x00000643
		public ushort WebSocketReceiveBufferMaxSize
		{
			set
			{
				ConnectionConfigInternal.set_WebSocketReceiveBufferMaxSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000016 RID: 22
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002459 File Offset: 0x00000659
		public uint UdpSocketReceiveBufferMaxSize
		{
			set
			{
				ConnectionConfigInternal.set_UdpSocketReceiveBufferMaxSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x0000246F File Offset: 0x0000066F
		public int SetSSLCertFilePath(string value)
		{
			return ConnectionConfigInternal.SetSSLCertFilePathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000248A File Offset: 0x0000068A
		public int SetSSLPrivateKeyFilePath(string value)
		{
			return ConnectionConfigInternal.SetSSLPrivateKeyFilePathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000024A5 File Offset: 0x000006A5
		public int SetSSLCAFilePath(string value)
		{
			return ConnectionConfigInternal.SetSSLCAFilePathDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(value));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000024C0 File Offset: 0x000006C0
		public bool MakeChannelsSharedOrder(Il2CppStructArray<byte> values)
		{
			return ConnectionConfigInternal.MakeChannelsSharedOrderDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(values));
		}

		// Token: 0x04000001 RID: 1
		private static readonly ConnectionConfigInternal.InternalCreateDelegate InternalCreateDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.InternalCreateDelegate>("UnityEngine.Networking.ConnectionConfigInternal::InternalCreate");

		// Token: 0x04000002 RID: 2
		private static readonly ConnectionConfigInternal.InternalDestroyDelegate InternalDestroyDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.InternalDestroyDelegate>("UnityEngine.Networking.ConnectionConfigInternal::InternalDestroy");

		// Token: 0x04000003 RID: 3
		private static readonly ConnectionConfigInternal.AddChannelDelegate AddChannelDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.AddChannelDelegate>("UnityEngine.Networking.ConnectionConfigInternal::AddChannel");

		// Token: 0x04000004 RID: 4
		private static readonly ConnectionConfigInternal.SetPacketSizeDelegate SetPacketSizeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.SetPacketSizeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::SetPacketSize");

		// Token: 0x04000005 RID: 5
		private static readonly ConnectionConfigInternal.set_FragmentSizeDelegate set_FragmentSizeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_FragmentSizeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_FragmentSize");

		// Token: 0x04000006 RID: 6
		private static readonly ConnectionConfigInternal.set_ResendTimeoutDelegate set_ResendTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_ResendTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_ResendTimeout");

		// Token: 0x04000007 RID: 7
		private static readonly ConnectionConfigInternal.set_DisconnectTimeoutDelegate set_DisconnectTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_DisconnectTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_DisconnectTimeout");

		// Token: 0x04000008 RID: 8
		private static readonly ConnectionConfigInternal.set_ConnectTimeoutDelegate set_ConnectTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_ConnectTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_ConnectTimeout");

		// Token: 0x04000009 RID: 9
		private static readonly ConnectionConfigInternal.set_MinUpdateTimeoutDelegate set_MinUpdateTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_MinUpdateTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_MinUpdateTimeout");

		// Token: 0x0400000A RID: 10
		private static readonly ConnectionConfigInternal.set_PingTimeoutDelegate set_PingTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_PingTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_PingTimeout");

		// Token: 0x0400000B RID: 11
		private static readonly ConnectionConfigInternal.set_ReducedPingTimeoutDelegate set_ReducedPingTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_ReducedPingTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_ReducedPingTimeout");

		// Token: 0x0400000C RID: 12
		private static readonly ConnectionConfigInternal.set_AllCostTimeoutDelegate set_AllCostTimeoutDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_AllCostTimeoutDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_AllCostTimeout");

		// Token: 0x0400000D RID: 13
		private static readonly ConnectionConfigInternal.set_NetworkDropThresholdDelegate set_NetworkDropThresholdDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_NetworkDropThresholdDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_NetworkDropThreshold");

		// Token: 0x0400000E RID: 14
		private static readonly ConnectionConfigInternal.set_OverflowDropThresholdDelegate set_OverflowDropThresholdDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_OverflowDropThresholdDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_OverflowDropThreshold");

		// Token: 0x0400000F RID: 15
		private static readonly ConnectionConfigInternal.set_MaxConnectionAttemptDelegate set_MaxConnectionAttemptDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_MaxConnectionAttemptDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_MaxConnectionAttempt");

		// Token: 0x04000010 RID: 16
		private static readonly ConnectionConfigInternal.set_AckDelayDelegate set_AckDelayDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_AckDelayDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_AckDelay");

		// Token: 0x04000011 RID: 17
		private static readonly ConnectionConfigInternal.set_SendDelayDelegate set_SendDelayDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_SendDelayDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_SendDelay");

		// Token: 0x04000012 RID: 18
		private static readonly ConnectionConfigInternal.set_MaxCombinedReliableMessageSizeDelegate set_MaxCombinedReliableMessageSizeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_MaxCombinedReliableMessageSizeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_MaxCombinedReliableMessageSize");

		// Token: 0x04000013 RID: 19
		private static readonly ConnectionConfigInternal.set_MaxCombinedReliableMessageCountDelegate set_MaxCombinedReliableMessageCountDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_MaxCombinedReliableMessageCountDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_MaxCombinedReliableMessageCount");

		// Token: 0x04000014 RID: 20
		private static readonly ConnectionConfigInternal.set_MaxSentMessageQueueSizeDelegate set_MaxSentMessageQueueSizeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_MaxSentMessageQueueSizeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_MaxSentMessageQueueSize");

		// Token: 0x04000015 RID: 21
		private static readonly ConnectionConfigInternal.set_AcksTypeDelegate set_AcksTypeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_AcksTypeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_AcksType");

		// Token: 0x04000016 RID: 22
		private static readonly ConnectionConfigInternal.set_UsePlatformSpecificProtocolsDelegate set_UsePlatformSpecificProtocolsDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_UsePlatformSpecificProtocolsDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_UsePlatformSpecificProtocols");

		// Token: 0x04000017 RID: 23
		private static readonly ConnectionConfigInternal.set_InitialBandwidthDelegate set_InitialBandwidthDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_InitialBandwidthDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_InitialBandwidth");

		// Token: 0x04000018 RID: 24
		private static readonly ConnectionConfigInternal.set_BandwidthPeakFactorDelegate set_BandwidthPeakFactorDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_BandwidthPeakFactorDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_BandwidthPeakFactor");

		// Token: 0x04000019 RID: 25
		private static readonly ConnectionConfigInternal.set_WebSocketReceiveBufferMaxSizeDelegate set_WebSocketReceiveBufferMaxSizeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_WebSocketReceiveBufferMaxSizeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_WebSocketReceiveBufferMaxSize");

		// Token: 0x0400001A RID: 26
		private static readonly ConnectionConfigInternal.set_UdpSocketReceiveBufferMaxSizeDelegate set_UdpSocketReceiveBufferMaxSizeDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.set_UdpSocketReceiveBufferMaxSizeDelegate>("UnityEngine.Networking.ConnectionConfigInternal::set_UdpSocketReceiveBufferMaxSize");

		// Token: 0x0400001B RID: 27
		private static readonly ConnectionConfigInternal.SetSSLCertFilePathDelegate SetSSLCertFilePathDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.SetSSLCertFilePathDelegate>("UnityEngine.Networking.ConnectionConfigInternal::SetSSLCertFilePath");

		// Token: 0x0400001C RID: 28
		private static readonly ConnectionConfigInternal.SetSSLPrivateKeyFilePathDelegate SetSSLPrivateKeyFilePathDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.SetSSLPrivateKeyFilePathDelegate>("UnityEngine.Networking.ConnectionConfigInternal::SetSSLPrivateKeyFilePath");

		// Token: 0x0400001D RID: 29
		private static readonly ConnectionConfigInternal.SetSSLCAFilePathDelegate SetSSLCAFilePathDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.SetSSLCAFilePathDelegate>("UnityEngine.Networking.ConnectionConfigInternal::SetSSLCAFilePath");

		// Token: 0x0400001E RID: 30
		private static readonly ConnectionConfigInternal.MakeChannelsSharedOrderDelegate MakeChannelsSharedOrderDelegateField = IL2CPP.ResolveICall<ConnectionConfigInternal.MakeChannelsSharedOrderDelegate>("UnityEngine.Networking.ConnectionConfigInternal::MakeChannelsSharedOrder");

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000024 RID: 36
		private delegate IntPtr InternalCreateDelegate();

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000026 RID: 38
		private delegate void InternalDestroyDelegate(IntPtr ptr);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000028 RID: 40
		private delegate byte AddChannelDelegate(IntPtr @this, int value);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600002A RID: 42
		private delegate bool SetPacketSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600002C RID: 44
		private delegate void set_FragmentSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600002E RID: 46
		private delegate void set_ResendTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000030 RID: 48
		private delegate void set_DisconnectTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000032 RID: 50
		private delegate void set_ConnectTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000034 RID: 52
		private delegate void set_MinUpdateTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000036 RID: 54
		private delegate void set_PingTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000038 RID: 56
		private delegate void set_ReducedPingTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600003A RID: 58
		private delegate void set_AllCostTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600003C RID: 60
		private delegate void set_NetworkDropThresholdDelegate(IntPtr @this, byte value);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x0600003E RID: 62
		private delegate void set_OverflowDropThresholdDelegate(IntPtr @this, byte value);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000040 RID: 64
		private delegate void set_MaxConnectionAttemptDelegate(IntPtr @this, byte value);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000042 RID: 66
		private delegate void set_AckDelayDelegate(IntPtr @this, uint value);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000044 RID: 68
		private delegate void set_SendDelayDelegate(IntPtr @this, uint value);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000046 RID: 70
		private delegate void set_MaxCombinedReliableMessageSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000048 RID: 72
		private delegate void set_MaxCombinedReliableMessageCountDelegate(IntPtr @this, ushort value);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600004A RID: 74
		private delegate void set_MaxSentMessageQueueSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600004C RID: 76
		private delegate void set_AcksTypeDelegate(IntPtr @this, byte value);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x0600004E RID: 78
		private delegate void set_UsePlatformSpecificProtocolsDelegate(IntPtr @this, bool value);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x06000050 RID: 80
		private delegate void set_InitialBandwidthDelegate(IntPtr @this, uint value);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000052 RID: 82
		private delegate void set_BandwidthPeakFactorDelegate(IntPtr @this, float value);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000054 RID: 84
		private delegate void set_WebSocketReceiveBufferMaxSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000056 RID: 86
		private delegate void set_UdpSocketReceiveBufferMaxSizeDelegate(IntPtr @this, uint value);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000058 RID: 88
		private delegate int SetSSLCertFilePathDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x0600005A RID: 90
		private delegate int SetSSLPrivateKeyFilePathDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600005C RID: 92
		private delegate int SetSSLCAFilePathDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x0600005E RID: 94
		private delegate bool MakeChannelsSharedOrderDelegate(IntPtr @this, IntPtr values);
	}
}
