using System;
using Il2CppInterop.Runtime;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	public static class ClusterSerialization
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static int SaveTimeManagerState(NativeArray<byte> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002050 File Offset: 0x00000250
		public static bool RestoreTimeManagerState(NativeArray<byte> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002050 File Offset: 0x00000250
		public static int SaveInputManagerState(NativeArray<byte> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002050 File Offset: 0x00000250
		public static bool RestoreInputManagerState(NativeArray<byte> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002050 File Offset: 0x00000250
		public static int SaveClusterInputState(NativeArray<byte> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002050 File Offset: 0x00000250
		public static bool RestoreClusterInputState(NativeArray<byte> buffer)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000205D File Offset: 0x0000025D
		public unsafe static int SaveTimeManagerStateInternal(void* intBuffer, int bufferSize)
		{
			return ClusterSerialization.SaveTimeManagerStateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(intBuffer), bufferSize);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000020DF File Offset: 0x000002DF
		public unsafe static bool RestoreTimeManagerStateInternal(void* buffer, int bufferSize)
		{
			return ClusterSerialization.RestoreTimeManagerStateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferSize);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020F8 File Offset: 0x000002F8
		public unsafe static int SaveInputManagerStateInternal(void* intBuffer, int bufferSize)
		{
			return ClusterSerialization.SaveInputManagerStateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(intBuffer), bufferSize);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002111 File Offset: 0x00000311
		public unsafe static bool RestoreInputManagerStateInternal(void* buffer, int bufferSize)
		{
			return ClusterSerialization.RestoreInputManagerStateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferSize);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000212A File Offset: 0x0000032A
		public unsafe static int SaveClusterInputStateInternal(void* intBuffer, int bufferSize)
		{
			return ClusterSerialization.SaveClusterInputStateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(intBuffer), bufferSize);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002143 File Offset: 0x00000343
		public unsafe static bool RestoreClusterInputStateInternal(void* buffer, int bufferSize)
		{
			return ClusterSerialization.RestoreClusterInputStateInternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(buffer), bufferSize);
		}

		// Token: 0x04000001 RID: 1
		private static readonly ClusterSerialization.SaveTimeManagerStateInternalDelegate SaveTimeManagerStateInternalDelegateField = IL2CPP.ResolveICall<ClusterSerialization.SaveTimeManagerStateInternalDelegate>("UnityEngine.ClusterSerialization::SaveTimeManagerStateInternal");

		// Token: 0x04000002 RID: 2
		private static readonly ClusterSerialization.RestoreTimeManagerStateInternalDelegate RestoreTimeManagerStateInternalDelegateField = IL2CPP.ResolveICall<ClusterSerialization.RestoreTimeManagerStateInternalDelegate>("UnityEngine.ClusterSerialization::RestoreTimeManagerStateInternal");

		// Token: 0x04000003 RID: 3
		private static readonly ClusterSerialization.SaveInputManagerStateInternalDelegate SaveInputManagerStateInternalDelegateField = IL2CPP.ResolveICall<ClusterSerialization.SaveInputManagerStateInternalDelegate>("UnityEngine.ClusterSerialization::SaveInputManagerStateInternal");

		// Token: 0x04000004 RID: 4
		private static readonly ClusterSerialization.RestoreInputManagerStateInternalDelegate RestoreInputManagerStateInternalDelegateField = IL2CPP.ResolveICall<ClusterSerialization.RestoreInputManagerStateInternalDelegate>("UnityEngine.ClusterSerialization::RestoreInputManagerStateInternal");

		// Token: 0x04000005 RID: 5
		private static readonly ClusterSerialization.SaveClusterInputStateInternalDelegate SaveClusterInputStateInternalDelegateField = IL2CPP.ResolveICall<ClusterSerialization.SaveClusterInputStateInternalDelegate>("UnityEngine.ClusterSerialization::SaveClusterInputStateInternal");

		// Token: 0x04000006 RID: 6
		private static readonly ClusterSerialization.RestoreClusterInputStateInternalDelegate RestoreClusterInputStateInternalDelegateField = IL2CPP.ResolveICall<ClusterSerialization.RestoreClusterInputStateInternalDelegate>("UnityEngine.ClusterSerialization::RestoreClusterInputStateInternal");

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x0600000F RID: 15
		private delegate int SaveTimeManagerStateInternalDelegate(IntPtr intBuffer, int bufferSize);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000011 RID: 17
		private delegate bool RestoreTimeManagerStateInternalDelegate(IntPtr buffer, int bufferSize);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000013 RID: 19
		private delegate int SaveInputManagerStateInternalDelegate(IntPtr intBuffer, int bufferSize);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000015 RID: 21
		private delegate bool RestoreInputManagerStateInternalDelegate(IntPtr buffer, int bufferSize);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000017 RID: 23
		private delegate int SaveClusterInputStateInternalDelegate(IntPtr intBuffer, int bufferSize);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000019 RID: 25
		private delegate bool RestoreClusterInputStateInternalDelegate(IntPtr buffer, int bufferSize);
	}
}
