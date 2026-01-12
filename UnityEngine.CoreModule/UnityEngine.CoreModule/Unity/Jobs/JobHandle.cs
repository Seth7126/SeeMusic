using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace Unity.Jobs
{
	// Token: 0x02000046 RID: 70
	[StructLayout(2)]
	public struct JobHandle
	{
		// Token: 0x06000131 RID: 305 RVA: 0x000052C0 File Offset: 0x000034C0
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 748695, RefRangeEnd = 748720, XrefRangeStart = 748690, XrefRangeEnd = 748695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Complete()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_Complete_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000052F4 File Offset: 0x000034F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748725, RefRangeEnd = 748726, XrefRangeStart = 748720, XrefRangeEnd = 748725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CompleteAll(Unity.Collections.NativeArray<JobHandle> jobs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(jobs));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_CompleteAll_Public_Static_Void_NativeArray_1_JobHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005344 File Offset: 0x00003544
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 748728, RefRangeEnd = 748733, XrefRangeStart = 748726, XrefRangeEnd = 748728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScheduleBatchedJobs()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_ScheduleBatchedJobs_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005378 File Offset: 0x00003578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748733, XrefRangeEnd = 748735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScheduleBatchedJobsAndComplete(ref JobHandle job)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &job;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_ScheduleBatchedJobsAndComplete_Private_Static_Void_byref_JobHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000053C0 File Offset: 0x000035C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748735, XrefRangeEnd = 748737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScheduleBatchedJobsAndCompleteAll(void* jobs, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jobs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_ScheduleBatchedJobsAndCompleteAll_Private_Static_Void_ptr_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005420 File Offset: 0x00003620
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 748739, RefRangeEnd = 748742, XrefRangeStart = 748737, XrefRangeEnd = 748739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JobHandle CombineDependencies(JobHandle job0, JobHandle job1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref job0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref job1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_CombineDependencies_Public_Static_JobHandle_JobHandle_JobHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005488 File Offset: 0x00003688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748742, XrefRangeEnd = 748744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JobHandle CombineDependenciesInternal2(ref JobHandle job0, ref JobHandle job1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &job0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &job1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_CombineDependenciesInternal2_Private_Static_JobHandle_byref_JobHandle_byref_JobHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x000054F0 File Offset: 0x000036F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748744, XrefRangeEnd = 748746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CombineDependenciesInternal2_Injected(ref JobHandle job0, ref JobHandle job1, out JobHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &job0;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &job1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobHandle.NativeMethodInfoPtr_CombineDependenciesInternal2_Injected_Private_Static_Void_byref_JobHandle_byref_JobHandle_byref_JobHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005560 File Offset: 0x00003760
		// Note: this type is marked as 'beforefieldinit'.
		static JobHandle()
		{
			Il2CppClassPointerStore<JobHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Jobs", "JobHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JobHandle>.NativeClassPtr);
			JobHandle.NativeFieldInfoPtr_jobGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, "jobGroup");
			JobHandle.NativeFieldInfoPtr_version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, "version");
			JobHandle.NativeMethodInfoPtr_Complete_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663365);
			JobHandle.NativeMethodInfoPtr_CompleteAll_Public_Static_Void_NativeArray_1_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663366);
			JobHandle.NativeMethodInfoPtr_ScheduleBatchedJobs_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663367);
			JobHandle.NativeMethodInfoPtr_ScheduleBatchedJobsAndComplete_Private_Static_Void_byref_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663368);
			JobHandle.NativeMethodInfoPtr_ScheduleBatchedJobsAndCompleteAll_Private_Static_Void_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663369);
			JobHandle.NativeMethodInfoPtr_CombineDependencies_Public_Static_JobHandle_JobHandle_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663370);
			JobHandle.NativeMethodInfoPtr_CombineDependenciesInternal2_Private_Static_JobHandle_byref_JobHandle_byref_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663371);
			JobHandle.NativeMethodInfoPtr_CombineDependenciesInternal2_Injected_Private_Static_Void_byref_JobHandle_byref_JobHandle_byref_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, 100663372);
			JobHandle.ScheduleBatchedJobsAndIsCompletedDelegateField = IL2CPP.ResolveICall<JobHandle.ScheduleBatchedJobsAndIsCompletedDelegate>("Unity.Jobs.JobHandle::ScheduleBatchedJobsAndIsCompleted");
			JobHandle.CombineDependenciesInternal3_InjectedDelegateField = IL2CPP.ResolveICall<JobHandle.CombineDependenciesInternal3_InjectedDelegate>("Unity.Jobs.JobHandle::CombineDependenciesInternal3_Injected");
			JobHandle.CombineDependenciesInternalPtr_InjectedDelegateField = IL2CPP.ResolveICall<JobHandle.CombineDependenciesInternalPtr_InjectedDelegate>("Unity.Jobs.JobHandle::CombineDependenciesInternalPtr_Injected");
			JobHandle.CheckFenceIsDependencyOrDidSyncFence_InjectedDelegateField = IL2CPP.ResolveICall<JobHandle.CheckFenceIsDependencyOrDidSyncFence_InjectedDelegate>("Unity.Jobs.JobHandle::CheckFenceIsDependencyOrDidSyncFence_Injected");
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005694 File Offset: 0x00003894
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<JobHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000056A8 File Offset: 0x000038A8
		public unsafe static void CompleteAll(ref JobHandle job0, ref JobHandle job1)
		{
			JobHandle* ptr;
			checked
			{
				ptr = stackalloc JobHandle[unchecked((UIntPtr)2) * (UIntPtr)sizeof(JobHandle)];
				*ptr = job0;
			}
			ptr[1] = job1;
			JobHandle.ScheduleBatchedJobsAndCompleteAll((void*)ptr, 2);
			job0 = default(JobHandle);
			job1 = default(JobHandle);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000056F8 File Offset: 0x000038F8
		public unsafe static void CompleteAll(ref JobHandle job0, ref JobHandle job1, ref JobHandle job2)
		{
			JobHandle* ptr;
			checked
			{
				ptr = stackalloc JobHandle[unchecked((UIntPtr)3) * (UIntPtr)sizeof(JobHandle)];
				*ptr = job0;
			}
			ptr[1] = job1;
			ptr[2] = job2;
			JobHandle.ScheduleBatchedJobsAndCompleteAll((void*)ptr, 3);
			job0 = default(JobHandle);
			job1 = default(JobHandle);
			job2 = default(JobHandle);
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00005764 File Offset: 0x00003964
		public bool IsCompleted
		{
			get
			{
				return JobHandle.ScheduleBatchedJobsAndIsCompleted(ref this);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000577C File Offset: 0x0000397C
		public static bool ScheduleBatchedJobsAndIsCompleted(ref JobHandle job)
		{
			return JobHandle.ScheduleBatchedJobsAndIsCompletedDelegateField(ref job);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000578C File Offset: 0x0000398C
		public static JobHandle CombineDependencies(JobHandle job0, JobHandle job1, JobHandle job2)
		{
			return JobHandle.CombineDependenciesInternal3(ref job0, ref job1, ref job2);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000386C File Offset: 0x00001A6C
		public static JobHandle CombineDependencies(Unity.Collections.NativeArray<JobHandle> jobs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000386C File Offset: 0x00001A6C
		public static JobHandle CombineDependencies(Unity.Collections.NativeSlice<JobHandle> jobs)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000057AC File Offset: 0x000039AC
		public static JobHandle CombineDependenciesInternal3(ref JobHandle job0, ref JobHandle job1, ref JobHandle job2)
		{
			JobHandle jobHandle;
			JobHandle.CombineDependenciesInternal3_Injected(ref job0, ref job1, ref job2, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000057C4 File Offset: 0x000039C4
		public unsafe static JobHandle CombineDependenciesInternalPtr(void* jobs, int count)
		{
			JobHandle jobHandle;
			JobHandle.CombineDependenciesInternalPtr_Injected(jobs, count, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000057DB File Offset: 0x000039DB
		public static bool CheckFenceIsDependencyOrDidSyncFence(JobHandle jobHandle, JobHandle dependsOn)
		{
			return JobHandle.CheckFenceIsDependencyOrDidSyncFence_Injected(ref jobHandle, ref dependsOn);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000057E6 File Offset: 0x000039E6
		public static void CombineDependenciesInternal3_Injected(ref JobHandle job0, ref JobHandle job1, ref JobHandle job2, out JobHandle ret)
		{
			JobHandle.CombineDependenciesInternal3_InjectedDelegateField(ref job0, ref job1, ref job2, out ret);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00005802 File Offset: 0x00003A02
		public unsafe static void CombineDependenciesInternalPtr_Injected(void* jobs, int count, out JobHandle ret)
		{
			JobHandle.CombineDependenciesInternalPtr_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(jobs), count, out ret);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000581F File Offset: 0x00003A1F
		public static bool CheckFenceIsDependencyOrDidSyncFence_Injected(ref JobHandle jobHandle, ref JobHandle dependsOn)
		{
			return JobHandle.CheckFenceIsDependencyOrDidSyncFence_InjectedDelegateField(ref jobHandle, ref dependsOn);
		}

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_jobGroup;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr_version;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_Complete_Public_Void_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_CompleteAll_Public_Static_Void_NativeArray_1_JobHandle_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleBatchedJobs_Public_Static_Void_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleBatchedJobsAndComplete_Private_Static_Void_byref_JobHandle_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleBatchedJobsAndCompleteAll_Private_Static_Void_ptr_Void_Int32_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_CombineDependencies_Public_Static_JobHandle_JobHandle_JobHandle_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_CombineDependenciesInternal2_Private_Static_JobHandle_byref_JobHandle_byref_JobHandle_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_CombineDependenciesInternal2_Injected_Private_Static_Void_byref_JobHandle_byref_JobHandle_byref_JobHandle_0;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(0)]
		public IntPtr jobGroup;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(8)]
		public int version;

		// Token: 0x040000D5 RID: 213
		private static readonly JobHandle.ScheduleBatchedJobsAndIsCompletedDelegate ScheduleBatchedJobsAndIsCompletedDelegateField;

		// Token: 0x040000D6 RID: 214
		private static readonly JobHandle.CombineDependenciesInternal3_InjectedDelegate CombineDependenciesInternal3_InjectedDelegateField;

		// Token: 0x040000D7 RID: 215
		private static readonly JobHandle.CombineDependenciesInternalPtr_InjectedDelegate CombineDependenciesInternalPtr_InjectedDelegateField;

		// Token: 0x040000D8 RID: 216
		private static readonly JobHandle.CheckFenceIsDependencyOrDidSyncFence_InjectedDelegate CheckFenceIsDependencyOrDidSyncFence_InjectedDelegateField;

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x06000149 RID: 329
		private delegate bool ScheduleBatchedJobsAndIsCompletedDelegate(IntPtr job);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x0600014B RID: 331
		private delegate void CombineDependenciesInternal3_InjectedDelegate(IntPtr job0, IntPtr job1, IntPtr job2, [Out] IntPtr ret);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600014D RID: 333
		private delegate void CombineDependenciesInternalPtr_InjectedDelegate(IntPtr jobs, int count, [Out] IntPtr ret);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600014F RID: 335
		private delegate bool CheckFenceIsDependencyOrDidSyncFence_InjectedDelegate(IntPtr jobHandle, IntPtr dependsOn);
	}
}
