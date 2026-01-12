using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	public class ClusterNetwork
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000215C File Offset: 0x0000035C
		public static bool isMasterOfCluster
		{
			get
			{
				return ClusterNetwork.get_isMasterOfClusterDelegateField();
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000021A6 File Offset: 0x000003A6
		public static bool isDisconnected
		{
			get
			{
				return ClusterNetwork.get_isDisconnectedDelegateField();
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000021B2 File Offset: 0x000003B2
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000021BE File Offset: 0x000003BE
		public static int nodeIndex
		{
			get
			{
				return ClusterNetwork.get_nodeIndexDelegateField();
			}
			set
			{
				ClusterNetwork.set_nodeIndexDelegateField(value);
			}
		}

		// Token: 0x04000007 RID: 7
		private static readonly ClusterNetwork.get_isMasterOfClusterDelegate get_isMasterOfClusterDelegateField = IL2CPP.ResolveICall<ClusterNetwork.get_isMasterOfClusterDelegate>("UnityEngine.ClusterNetwork::get_isMasterOfCluster");

		// Token: 0x04000008 RID: 8
		private static readonly ClusterNetwork.get_isDisconnectedDelegate get_isDisconnectedDelegateField = IL2CPP.ResolveICall<ClusterNetwork.get_isDisconnectedDelegate>("UnityEngine.ClusterNetwork::get_isDisconnected");

		// Token: 0x04000009 RID: 9
		private static readonly ClusterNetwork.get_nodeIndexDelegate get_nodeIndexDelegateField = IL2CPP.ResolveICall<ClusterNetwork.get_nodeIndexDelegate>("UnityEngine.ClusterNetwork::get_nodeIndex");

		// Token: 0x0400000A RID: 10
		private static readonly ClusterNetwork.set_nodeIndexDelegate set_nodeIndexDelegateField = IL2CPP.ResolveICall<ClusterNetwork.set_nodeIndexDelegate>("UnityEngine.ClusterNetwork::set_nodeIndex");

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000020 RID: 32
		private delegate bool get_isMasterOfClusterDelegate();

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000022 RID: 34
		private delegate bool get_isDisconnectedDelegate();

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000024 RID: 36
		private delegate int get_nodeIndexDelegate();

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000026 RID: 38
		private delegate void set_nodeIndexDelegate(int value);
	}
}
