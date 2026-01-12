using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Networking
{
	// Token: 0x0200002B RID: 43
	public class GlobalConfigInternal
	{
		// Token: 0x0600007F RID: 127 RVA: 0x00002050 File Offset: 0x00000250
		public virtual void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00002646 File Offset: 0x00000846
		public override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00002050 File Offset: 0x00000250
		public void Dispose()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000082 RID: 130 RVA: 0x0000265C File Offset: 0x0000085C
		public static IntPtr InternalCreate()
		{
			return GlobalConfigInternal.InternalCreateDelegateField();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00002738 File Offset: 0x00000938
		public static void InternalDestroy(IntPtr ptr)
		{
			GlobalConfigInternal.InternalDestroyDelegateField(ptr);
		}

		// Token: 0x1700001A RID: 26
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002748 File Offset: 0x00000948
		public uint ThreadAwakeTimeout
		{
			set
			{
				GlobalConfigInternal.set_ThreadAwakeTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001B RID: 27
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000275E File Offset: 0x0000095E
		public byte ReactorModel
		{
			set
			{
				GlobalConfigInternal.set_ReactorModelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002774 File Offset: 0x00000974
		public ushort ReactorMaximumReceivedMessages
		{
			set
			{
				GlobalConfigInternal.set_ReactorMaximumReceivedMessagesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001D RID: 29
		// (set) Token: 0x06000088 RID: 136 RVA: 0x0000278A File Offset: 0x0000098A
		public ushort ReactorMaximumSentMessages
		{
			set
			{
				GlobalConfigInternal.set_ReactorMaximumSentMessagesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001E RID: 30
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000027A0 File Offset: 0x000009A0
		public ushort MaxPacketSize
		{
			set
			{
				GlobalConfigInternal.set_MaxPacketSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001F RID: 31
		// (set) Token: 0x0600008A RID: 138 RVA: 0x000027B6 File Offset: 0x000009B6
		public ushort MaxHosts
		{
			set
			{
				GlobalConfigInternal.set_MaxHostsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000027CC File Offset: 0x000009CC
		public byte ThreadPoolSize
		{
			set
			{
				GlobalConfigInternal.set_ThreadPoolSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000021 RID: 33
		// (set) Token: 0x0600008C RID: 140 RVA: 0x000027E2 File Offset: 0x000009E2
		public uint MinTimerTimeout
		{
			set
			{
				GlobalConfigInternal.set_MinTimerTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000027F8 File Offset: 0x000009F8
		public uint MaxTimerTimeout
		{
			set
			{
				GlobalConfigInternal.set_MaxTimerTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000023 RID: 35
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000280E File Offset: 0x00000A0E
		public uint MinNetSimulatorTimeout
		{
			set
			{
				GlobalConfigInternal.set_MinNetSimulatorTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002824 File Offset: 0x00000A24
		public uint MaxNetSimulatorTimeout
		{
			set
			{
				GlobalConfigInternal.set_MaxNetSimulatorTimeoutDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000027 RID: 39
		private static readonly GlobalConfigInternal.InternalCreateDelegate InternalCreateDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.InternalCreateDelegate>("UnityEngine.Networking.GlobalConfigInternal::InternalCreate");

		// Token: 0x04000028 RID: 40
		private static readonly GlobalConfigInternal.InternalDestroyDelegate InternalDestroyDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.InternalDestroyDelegate>("UnityEngine.Networking.GlobalConfigInternal::InternalDestroy");

		// Token: 0x04000029 RID: 41
		private static readonly GlobalConfigInternal.set_ThreadAwakeTimeoutDelegate set_ThreadAwakeTimeoutDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_ThreadAwakeTimeoutDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_ThreadAwakeTimeout");

		// Token: 0x0400002A RID: 42
		private static readonly GlobalConfigInternal.set_ReactorModelDelegate set_ReactorModelDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_ReactorModelDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_ReactorModel");

		// Token: 0x0400002B RID: 43
		private static readonly GlobalConfigInternal.set_ReactorMaximumReceivedMessagesDelegate set_ReactorMaximumReceivedMessagesDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_ReactorMaximumReceivedMessagesDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_ReactorMaximumReceivedMessages");

		// Token: 0x0400002C RID: 44
		private static readonly GlobalConfigInternal.set_ReactorMaximumSentMessagesDelegate set_ReactorMaximumSentMessagesDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_ReactorMaximumSentMessagesDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_ReactorMaximumSentMessages");

		// Token: 0x0400002D RID: 45
		private static readonly GlobalConfigInternal.set_MaxPacketSizeDelegate set_MaxPacketSizeDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_MaxPacketSizeDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_MaxPacketSize");

		// Token: 0x0400002E RID: 46
		private static readonly GlobalConfigInternal.set_MaxHostsDelegate set_MaxHostsDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_MaxHostsDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_MaxHosts");

		// Token: 0x0400002F RID: 47
		private static readonly GlobalConfigInternal.set_ThreadPoolSizeDelegate set_ThreadPoolSizeDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_ThreadPoolSizeDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_ThreadPoolSize");

		// Token: 0x04000030 RID: 48
		private static readonly GlobalConfigInternal.set_MinTimerTimeoutDelegate set_MinTimerTimeoutDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_MinTimerTimeoutDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_MinTimerTimeout");

		// Token: 0x04000031 RID: 49
		private static readonly GlobalConfigInternal.set_MaxTimerTimeoutDelegate set_MaxTimerTimeoutDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_MaxTimerTimeoutDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_MaxTimerTimeout");

		// Token: 0x04000032 RID: 50
		private static readonly GlobalConfigInternal.set_MinNetSimulatorTimeoutDelegate set_MinNetSimulatorTimeoutDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_MinNetSimulatorTimeoutDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_MinNetSimulatorTimeout");

		// Token: 0x04000033 RID: 51
		private static readonly GlobalConfigInternal.set_MaxNetSimulatorTimeoutDelegate set_MaxNetSimulatorTimeoutDelegateField = IL2CPP.ResolveICall<GlobalConfigInternal.set_MaxNetSimulatorTimeoutDelegate>("UnityEngine.Networking.GlobalConfigInternal::set_MaxNetSimulatorTimeout");

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000091 RID: 145
		private delegate IntPtr InternalCreateDelegate();

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000093 RID: 147
		private delegate void InternalDestroyDelegate(IntPtr ptr);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000095 RID: 149
		private delegate void set_ThreadAwakeTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x06000097 RID: 151
		private delegate void set_ReactorModelDelegate(IntPtr @this, byte value);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x06000099 RID: 153
		private delegate void set_ReactorMaximumReceivedMessagesDelegate(IntPtr @this, ushort value);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600009B RID: 155
		private delegate void set_ReactorMaximumSentMessagesDelegate(IntPtr @this, ushort value);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x0600009D RID: 157
		private delegate void set_MaxPacketSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x0600009F RID: 159
		private delegate void set_MaxHostsDelegate(IntPtr @this, ushort value);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x060000A1 RID: 161
		private delegate void set_ThreadPoolSizeDelegate(IntPtr @this, byte value);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060000A3 RID: 163
		private delegate void set_MinTimerTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x060000A5 RID: 165
		private delegate void set_MaxTimerTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x060000A7 RID: 167
		private delegate void set_MinNetSimulatorTimeoutDelegate(IntPtr @this, uint value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x060000A9 RID: 169
		private delegate void set_MaxNetSimulatorTimeoutDelegate(IntPtr @this, uint value);
	}
}
