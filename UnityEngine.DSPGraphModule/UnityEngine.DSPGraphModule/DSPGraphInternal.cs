using System;
using Il2CppInterop.Runtime;
using Unity.Jobs;

namespace Unity.Audio
{
	// Token: 0x02000011 RID: 17
	public struct DSPGraphInternal
	{
		// Token: 0x06000020 RID: 32 RVA: 0x0000220C File Offset: 0x0000040C
		public unsafe static void Internal_InitializeJob(void* jobStructData, void* jobReflectionData, void* resourceContext)
		{
			DSPGraphInternal.Internal_InitializeJobDelegateField(IL2CPP.Il2CppObjectBaseToPtr(jobStructData), IL2CPP.Il2CppObjectBaseToPtr(jobReflectionData), IL2CPP.Il2CppObjectBaseToPtr(resourceContext));
		}

		// Token: 0x06000022 RID: 34 RVA: 0x0000228C File Offset: 0x0000048C
		public unsafe static void Internal_ExecuteJob(void* jobStructData, void* jobReflectionData, void* jobData, void* resourceContext)
		{
			DSPGraphInternal.Internal_ExecuteJobDelegateField(IL2CPP.Il2CppObjectBaseToPtr(jobStructData), IL2CPP.Il2CppObjectBaseToPtr(jobReflectionData), IL2CPP.Il2CppObjectBaseToPtr(jobData), IL2CPP.Il2CppObjectBaseToPtr(resourceContext));
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000022BC File Offset: 0x000004BC
		public unsafe static void Internal_DisposeJob(void* jobStructData, void* jobReflectionData, void* resourceContext)
		{
			DSPGraphInternal.Internal_DisposeJobDelegateField(IL2CPP.Il2CppObjectBaseToPtr(jobStructData), IL2CPP.Il2CppObjectBaseToPtr(jobReflectionData), IL2CPP.Il2CppObjectBaseToPtr(resourceContext));
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000022E3 File Offset: 0x000004E3
		public unsafe static void Internal_ScheduleGraph(JobHandle inputDeps, void* nodes, int nodeCount, int* childTable, void* dependencies)
		{
			DSPGraphInternal.Internal_ScheduleGraph_Injected(ref inputDeps, nodes, nodeCount, childTable, dependencies);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000022F1 File Offset: 0x000004F1
		public static void Internal_SyncFenceNoWorkSteal(JobHandle handle)
		{
			DSPGraphInternal.Internal_SyncFenceNoWorkSteal_Injected(ref handle);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000022FA File Offset: 0x000004FA
		public unsafe static void Internal_ScheduleGraph_Injected(ref JobHandle inputDeps, void* nodes, int nodeCount, int* childTable, void* dependencies)
		{
			DSPGraphInternal.Internal_ScheduleGraph_InjectedDelegateField(ref inputDeps, IL2CPP.Il2CppObjectBaseToPtr(nodes), nodeCount, IL2CPP.Il2CppObjectBaseToPtr(childTable), IL2CPP.Il2CppObjectBaseToPtr(dependencies));
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002329 File Offset: 0x00000529
		public static void Internal_SyncFenceNoWorkSteal_Injected(ref JobHandle handle)
		{
			DSPGraphInternal.Internal_SyncFenceNoWorkSteal_InjectedDelegateField(ref handle);
		}

		// Token: 0x0400000B RID: 11
		private static readonly DSPGraphInternal.Internal_InitializeJobDelegate Internal_InitializeJobDelegateField = IL2CPP.ResolveICall<DSPGraphInternal.Internal_InitializeJobDelegate>("Unity.Audio.DSPGraphInternal::Internal_InitializeJob");

		// Token: 0x0400000C RID: 12
		private static readonly DSPGraphInternal.Internal_ExecuteJobDelegate Internal_ExecuteJobDelegateField = IL2CPP.ResolveICall<DSPGraphInternal.Internal_ExecuteJobDelegate>("Unity.Audio.DSPGraphInternal::Internal_ExecuteJob");

		// Token: 0x0400000D RID: 13
		private static readonly DSPGraphInternal.Internal_DisposeJobDelegate Internal_DisposeJobDelegateField = IL2CPP.ResolveICall<DSPGraphInternal.Internal_DisposeJobDelegate>("Unity.Audio.DSPGraphInternal::Internal_DisposeJob");

		// Token: 0x0400000E RID: 14
		private static readonly DSPGraphInternal.Internal_ScheduleGraph_InjectedDelegate Internal_ScheduleGraph_InjectedDelegateField = IL2CPP.ResolveICall<DSPGraphInternal.Internal_ScheduleGraph_InjectedDelegate>("Unity.Audio.DSPGraphInternal::Internal_ScheduleGraph_Injected");

		// Token: 0x0400000F RID: 15
		private static readonly DSPGraphInternal.Internal_SyncFenceNoWorkSteal_InjectedDelegate Internal_SyncFenceNoWorkSteal_InjectedDelegateField = IL2CPP.ResolveICall<DSPGraphInternal.Internal_SyncFenceNoWorkSteal_InjectedDelegate>("Unity.Audio.DSPGraphInternal::Internal_SyncFenceNoWorkSteal_Injected");

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000029 RID: 41
		private delegate void Internal_InitializeJobDelegate(IntPtr jobStructData, IntPtr jobReflectionData, IntPtr resourceContext);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600002B RID: 43
		private delegate void Internal_ExecuteJobDelegate(IntPtr jobStructData, IntPtr jobReflectionData, IntPtr jobData, IntPtr resourceContext);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600002D RID: 45
		private delegate void Internal_DisposeJobDelegate(IntPtr jobStructData, IntPtr jobReflectionData, IntPtr resourceContext);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600002F RID: 47
		private delegate void Internal_ScheduleGraph_InjectedDelegate(IntPtr inputDeps, IntPtr nodes, int nodeCount, IntPtr childTable, IntPtr dependencies);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000031 RID: 49
		private delegate void Internal_SyncFenceNoWorkSteal_InjectedDelegate(IntPtr handle);
	}
}
