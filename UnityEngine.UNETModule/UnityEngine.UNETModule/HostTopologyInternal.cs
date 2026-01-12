using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Networking
{
	// Token: 0x02000021 RID: 33
	public class HostTopologyInternal
	{
		// Token: 0x0600005F RID: 95 RVA: 0x00002050 File Offset: 0x00000250
		public virtual void Dispose(bool disposing)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000024DB File Offset: 0x000006DB
		public override void Finalize()
		{
			this.Dispose(false);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002050 File Offset: 0x00000250
		public void Dispose()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000024F1 File Offset: 0x000006F1
		public static IntPtr InternalCreate(ConnectionConfigInternal config, int maxDefaultConnections)
		{
			return HostTopologyInternal.InternalCreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(config), maxDefaultConnections);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002573 File Offset: 0x00000773
		public static void InternalDestroy(IntPtr ptr)
		{
			HostTopologyInternal.InternalDestroyDelegateField(ptr);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002583 File Offset: 0x00000783
		public ushort AddSpecialConnectionConfig(ConnectionConfigInternal config)
		{
			return HostTopologyInternal.AddSpecialConnectionConfigDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(config));
		}

		// Token: 0x17000017 RID: 23
		// (set) Token: 0x06000066 RID: 102 RVA: 0x0000259E File Offset: 0x0000079E
		public ushort ReceivedMessagePoolSize
		{
			set
			{
				HostTopologyInternal.set_ReceivedMessagePoolSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000018 RID: 24
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000025B4 File Offset: 0x000007B4
		public ushort SentMessagePoolSize
		{
			set
			{
				HostTopologyInternal.set_SentMessagePoolSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000019 RID: 25
		// (set) Token: 0x06000068 RID: 104 RVA: 0x000025CA File Offset: 0x000007CA
		public float MessagePoolSizeGrowthFactor
		{
			set
			{
				HostTopologyInternal.set_MessagePoolSizeGrowthFactorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0400001F RID: 31
		private static readonly HostTopologyInternal.InternalCreateDelegate InternalCreateDelegateField = IL2CPP.ResolveICall<HostTopologyInternal.InternalCreateDelegate>("UnityEngine.Networking.HostTopologyInternal::InternalCreate");

		// Token: 0x04000020 RID: 32
		private static readonly HostTopologyInternal.InternalDestroyDelegate InternalDestroyDelegateField = IL2CPP.ResolveICall<HostTopologyInternal.InternalDestroyDelegate>("UnityEngine.Networking.HostTopologyInternal::InternalDestroy");

		// Token: 0x04000021 RID: 33
		private static readonly HostTopologyInternal.AddSpecialConnectionConfigDelegate AddSpecialConnectionConfigDelegateField = IL2CPP.ResolveICall<HostTopologyInternal.AddSpecialConnectionConfigDelegate>("UnityEngine.Networking.HostTopologyInternal::AddSpecialConnectionConfig");

		// Token: 0x04000022 RID: 34
		private static readonly HostTopologyInternal.set_ReceivedMessagePoolSizeDelegate set_ReceivedMessagePoolSizeDelegateField = IL2CPP.ResolveICall<HostTopologyInternal.set_ReceivedMessagePoolSizeDelegate>("UnityEngine.Networking.HostTopologyInternal::set_ReceivedMessagePoolSize");

		// Token: 0x04000023 RID: 35
		private static readonly HostTopologyInternal.set_SentMessagePoolSizeDelegate set_SentMessagePoolSizeDelegateField = IL2CPP.ResolveICall<HostTopologyInternal.set_SentMessagePoolSizeDelegate>("UnityEngine.Networking.HostTopologyInternal::set_SentMessagePoolSize");

		// Token: 0x04000024 RID: 36
		private static readonly HostTopologyInternal.set_MessagePoolSizeGrowthFactorDelegate set_MessagePoolSizeGrowthFactorDelegateField = IL2CPP.ResolveICall<HostTopologyInternal.set_MessagePoolSizeGrowthFactorDelegate>("UnityEngine.Networking.HostTopologyInternal::set_MessagePoolSizeGrowthFactor");

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x0600006A RID: 106
		private delegate IntPtr InternalCreateDelegate(IntPtr config, int maxDefaultConnections);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x0600006C RID: 108
		private delegate void InternalDestroyDelegate(IntPtr ptr);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x0600006E RID: 110
		private delegate ushort AddSpecialConnectionConfigDelegate(IntPtr @this, IntPtr config);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x06000070 RID: 112
		private delegate void set_ReceivedMessagePoolSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x06000072 RID: 114
		private delegate void set_SentMessagePoolSizeDelegate(IntPtr @this, ushort value);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x06000074 RID: 116
		private delegate void set_MessagePoolSizeGrowthFactorDelegate(IntPtr @this, float value);
	}
}
