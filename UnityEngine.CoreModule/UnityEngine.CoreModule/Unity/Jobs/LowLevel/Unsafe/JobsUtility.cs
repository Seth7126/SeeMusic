using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x0200004E RID: 78
	public static class JobsUtility : Object
	{
		// Token: 0x06000158 RID: 344 RVA: 0x00005A08 File Offset: 0x00003C08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748751, RefRangeEnd = 748752, XrefRangeStart = 748750, XrefRangeEnd = 748751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetJobRange(ref JobRanges ranges, int jobIndex, out int beginIndex, out int endIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ranges;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jobIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &beginIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_GetJobRange_Public_Static_Void_byref_JobRanges_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005A8C File Offset: 0x00003C8C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 748754, RefRangeEnd = 748760, XrefRangeStart = 748752, XrefRangeEnd = 748754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetWorkStealingRange(ref JobRanges ranges, int jobIndex, out int beginIndex, out int endIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ranges;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jobIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &beginIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &endIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_GetWorkStealingRange_Public_Static_Boolean_byref_JobRanges_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005B1C File Offset: 0x00003D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748762, RefRangeEnd = 748763, XrefRangeStart = 748760, XrefRangeEnd = 748762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JobHandle Schedule(ref JobsUtility.JobScheduleParameters parameters)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_Schedule_Public_Static_JobHandle_byref_JobScheduleParameters_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005B70 File Offset: 0x00003D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748765, RefRangeEnd = 748766, XrefRangeStart = 748763, XrefRangeEnd = 748765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JobHandle ScheduleParallelFor(ref JobsUtility.JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref innerloopBatchCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_ScheduleParallelFor_Public_Static_JobHandle_byref_JobScheduleParameters_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005BEC File Offset: 0x00003DEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 748768, RefRangeEnd = 748769, XrefRangeStart = 748766, XrefRangeEnd = 748768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JobHandle ScheduleParallelForTransform(ref JobsUtility.JobScheduleParameters parameters, IntPtr transfromAccesssArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transfromAccesssArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_ScheduleParallelForTransform_Public_Static_JobHandle_byref_JobScheduleParameters_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005C54 File Offset: 0x00003E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748769, XrefRangeEnd = 748771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateJobReflectionData(Type wrapperJobType, Type userJobType, Object managedJobFunction0, Object managedJobFunction1, Object managedJobFunction2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrapperJobType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userJobType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(managedJobFunction0);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(managedJobFunction1);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(managedJobFunction2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_CreateJobReflectionData_Private_Static_IntPtr_Type_Type_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00005D0C File Offset: 0x00003F0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 748773, RefRangeEnd = 748775, XrefRangeStart = 748771, XrefRangeEnd = 748773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateJobReflectionData(Type type, Object managedJobFunction0, Object managedJobFunction1 = null, Object managedJobFunction2 = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(managedJobFunction0);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(managedJobFunction1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(managedJobFunction2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_CreateJobReflectionData_Public_Static_IntPtr_Type_Object_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006294 File Offset: 0x00004494
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00005DAC File Offset: 0x00003FAC
		public unsafe static bool JobCompilerEnabled
		{
			get
			{
				return JobsUtility.get_JobCompilerEnabledDelegateField();
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 748777, RefRangeEnd = 748779, XrefRangeStart = 748775, XrefRangeEnd = 748777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_set_JobCompilerEnabled_Public_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005DF4 File Offset: 0x00003FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748779, XrefRangeEnd = 748781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokePanicFunction()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_InvokePanicFunction_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005E28 File Offset: 0x00004028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748781, XrefRangeEnd = 748783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Schedule_Injected(ref JobsUtility.JobScheduleParameters parameters, out JobHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_Schedule_Injected_Private_Static_Void_byref_JobScheduleParameters_byref_JobHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005E84 File Offset: 0x00004084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748783, XrefRangeEnd = 748785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScheduleParallelFor_Injected(ref JobsUtility.JobScheduleParameters parameters, int arrayLength, int innerloopBatchCount, out JobHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arrayLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref innerloopBatchCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_ScheduleParallelFor_Injected_Private_Static_Void_byref_JobScheduleParameters_Int32_Int32_byref_JobHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005F04 File Offset: 0x00004104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 748785, XrefRangeEnd = 748787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ScheduleParallelForTransform_Injected(ref JobsUtility.JobScheduleParameters parameters, IntPtr transfromAccesssArray, out JobHandle ret)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &parameters;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transfromAccesssArray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ret;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.NativeMethodInfoPtr_ScheduleParallelForTransform_Injected_Private_Static_Void_byref_JobScheduleParameters_IntPtr_byref_JobHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00005F74 File Offset: 0x00004174
		// Note: this type is marked as 'beforefieldinit'.
		static JobsUtility()
		{
			Il2CppClassPointerStore<JobsUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Jobs.LowLevel.Unsafe", "JobsUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr);
			JobsUtility.NativeFieldInfoPtr_PanicFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, "PanicFunction");
			JobsUtility.NativeMethodInfoPtr_GetJobRange_Public_Static_Void_byref_JobRanges_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663374);
			JobsUtility.NativeMethodInfoPtr_GetWorkStealingRange_Public_Static_Boolean_byref_JobRanges_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663375);
			JobsUtility.NativeMethodInfoPtr_Schedule_Public_Static_JobHandle_byref_JobScheduleParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663376);
			JobsUtility.NativeMethodInfoPtr_ScheduleParallelFor_Public_Static_JobHandle_byref_JobScheduleParameters_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663377);
			JobsUtility.NativeMethodInfoPtr_ScheduleParallelForTransform_Public_Static_JobHandle_byref_JobScheduleParameters_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663378);
			JobsUtility.NativeMethodInfoPtr_CreateJobReflectionData_Private_Static_IntPtr_Type_Type_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663379);
			JobsUtility.NativeMethodInfoPtr_CreateJobReflectionData_Public_Static_IntPtr_Type_Object_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663380);
			JobsUtility.NativeMethodInfoPtr_set_JobCompilerEnabled_Public_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663381);
			JobsUtility.NativeMethodInfoPtr_InvokePanicFunction_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663382);
			JobsUtility.NativeMethodInfoPtr_Schedule_Injected_Private_Static_Void_byref_JobScheduleParameters_byref_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663383);
			JobsUtility.NativeMethodInfoPtr_ScheduleParallelFor_Injected_Private_Static_Void_byref_JobScheduleParameters_Int32_Int32_byref_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663384);
			JobsUtility.NativeMethodInfoPtr_ScheduleParallelForTransform_Injected_Private_Static_Void_byref_JobScheduleParameters_IntPtr_byref_JobHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, 100663385);
			JobsUtility.PatchBufferMinMaxRangesDelegateField = IL2CPP.ResolveICall<JobsUtility.PatchBufferMinMaxRangesDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::PatchBufferMinMaxRanges");
			JobsUtility.get_IsExecutingJobDelegateField = IL2CPP.ResolveICall<JobsUtility.get_IsExecutingJobDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::get_IsExecutingJob");
			JobsUtility.get_JobDebuggerEnabledDelegateField = IL2CPP.ResolveICall<JobsUtility.get_JobDebuggerEnabledDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::get_JobDebuggerEnabled");
			JobsUtility.set_JobDebuggerEnabledDelegateField = IL2CPP.ResolveICall<JobsUtility.set_JobDebuggerEnabledDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::set_JobDebuggerEnabled");
			JobsUtility.get_JobCompilerEnabledDelegateField = IL2CPP.ResolveICall<JobsUtility.get_JobCompilerEnabledDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::get_JobCompilerEnabled");
			JobsUtility.GetJobQueueWorkerThreadCountDelegateField = IL2CPP.ResolveICall<JobsUtility.GetJobQueueWorkerThreadCountDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::GetJobQueueWorkerThreadCount");
			JobsUtility.SetJobQueueMaximumActiveThreadCountDelegateField = IL2CPP.ResolveICall<JobsUtility.SetJobQueueMaximumActiveThreadCountDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::SetJobQueueMaximumActiveThreadCount");
			JobsUtility.get_JobWorkerMaximumCountDelegateField = IL2CPP.ResolveICall<JobsUtility.get_JobWorkerMaximumCountDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::get_JobWorkerMaximumCount");
			JobsUtility.ResetJobWorkerCountDelegateField = IL2CPP.ResolveICall<JobsUtility.ResetJobWorkerCountDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::ResetJobWorkerCount");
			JobsUtility.GetSystemIdCellPtrDelegateField = IL2CPP.ResolveICall<JobsUtility.GetSystemIdCellPtrDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::GetSystemIdCellPtr");
			JobsUtility.ClearSystemIdsDelegateField = IL2CPP.ResolveICall<JobsUtility.ClearSystemIdsDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::ClearSystemIds");
			JobsUtility.GetSystemIdMappingsDelegateField = IL2CPP.ResolveICall<JobsUtility.GetSystemIdMappingsDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::GetSystemIdMappings");
			JobsUtility.ScheduleParallelForDeferArraySize_InjectedDelegateField = IL2CPP.ResolveICall<JobsUtility.ScheduleParallelForDeferArraySize_InjectedDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::ScheduleParallelForDeferArraySize_Injected");
			JobsUtility.ScheduleParallelForTransformReadOnly_InjectedDelegateField = IL2CPP.ResolveICall<JobsUtility.ScheduleParallelForTransformReadOnly_InjectedDelegate>("Unity.Jobs.LowLevel.Unsafe.JobsUtility::ScheduleParallelForTransformReadOnly_Injected");
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000039F2 File Offset: 0x00001BF2
		public JobsUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0000617C File Offset: 0x0000437C
		// (set) Token: 0x06000167 RID: 359 RVA: 0x000061A7 File Offset: 0x000043A7
		public unsafe static JobsUtility.PanicFunction_ PanicFunction
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JobsUtility.NativeFieldInfoPtr_PanicFunction, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JobsUtility.PanicFunction_>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JobsUtility.NativeFieldInfoPtr_PanicFunction, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000061BC File Offset: 0x000043BC
		public unsafe static JobHandle ScheduleParallelForDeferArraySize(ref JobsUtility.JobScheduleParameters parameters, int innerloopBatchCount, void* listData, void* listDataAtomicSafetyHandle)
		{
			JobHandle jobHandle;
			JobsUtility.ScheduleParallelForDeferArraySize_Injected(ref parameters, innerloopBatchCount, listData, listDataAtomicSafetyHandle, out jobHandle);
			return jobHandle;
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000061D8 File Offset: 0x000043D8
		public static JobHandle ScheduleParallelForTransformReadOnly(ref JobsUtility.JobScheduleParameters parameters, IntPtr transfromAccesssArray, int innerloopBatchCount)
		{
			JobHandle jobHandle;
			JobsUtility.ScheduleParallelForTransformReadOnly_Injected(ref parameters, transfromAccesssArray, innerloopBatchCount, out jobHandle);
			return jobHandle;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000061F0 File Offset: 0x000043F0
		public unsafe static void PatchBufferMinMaxRanges(IntPtr bufferRangePatchData, void* jobdata, int startIndex, int rangeSize)
		{
			JobsUtility.PatchBufferMinMaxRangesDelegateField(bufferRangePatchData, IL2CPP.Il2CppObjectBaseToPtr(jobdata), startIndex, rangeSize);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00006214 File Offset: 0x00004414
		public static IntPtr CreateJobReflectionData(Type type, JobType jobType, Object managedJobFunction0, [Optional] Object managedJobFunction1, [Optional] Object managedJobFunction2)
		{
			return JobsUtility.CreateJobReflectionData(type, type, managedJobFunction0, managedJobFunction1, managedJobFunction2);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006234 File Offset: 0x00004434
		public static IntPtr CreateJobReflectionData(Type wrapperJobType, Type userJobType, JobType jobType, Object managedJobFunction0)
		{
			return JobsUtility.CreateJobReflectionData(wrapperJobType, userJobType, managedJobFunction0, null, null);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006250 File Offset: 0x00004450
		public static IntPtr CreateJobReflectionData(Type wrapperJobType, Type userJobType, Object managedJobFunction0)
		{
			return JobsUtility.CreateJobReflectionData(wrapperJobType, userJobType, managedJobFunction0, null, null);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000626C File Offset: 0x0000446C
		public static bool IsExecutingJob
		{
			get
			{
				return JobsUtility.get_IsExecutingJobDelegateField();
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00006278 File Offset: 0x00004478
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00006284 File Offset: 0x00004484
		public static bool JobDebuggerEnabled
		{
			get
			{
				return JobsUtility.get_JobDebuggerEnabledDelegateField();
			}
			set
			{
				JobsUtility.set_JobDebuggerEnabledDelegateField(value);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x000062A0 File Offset: 0x000044A0
		public static int GetJobQueueWorkerThreadCount()
		{
			return JobsUtility.GetJobQueueWorkerThreadCountDelegateField();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000062AC File Offset: 0x000044AC
		public static void SetJobQueueMaximumActiveThreadCount(int count)
		{
			JobsUtility.SetJobQueueMaximumActiveThreadCountDelegateField(count);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000062BC File Offset: 0x000044BC
		public static int JobWorkerMaximumCount
		{
			get
			{
				return JobsUtility.get_JobWorkerMaximumCountDelegateField();
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000062C8 File Offset: 0x000044C8
		public static void ResetJobWorkerCount()
		{
			JobsUtility.ResetJobWorkerCountDelegateField();
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000062D4 File Offset: 0x000044D4
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000062EC File Offset: 0x000044EC
		public static int JobWorkerCount
		{
			get
			{
				return JobsUtility.GetJobQueueWorkerThreadCount();
			}
			set
			{
				bool flag = value < 0 || value > JobsUtility.JobWorkerMaximumCount;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("JobWorkerCount", string.Format("Invalid JobWorkerCount {0} must be in the range 0 -> {1}", value, JobsUtility.JobWorkerMaximumCount));
				}
				JobsUtility.SetJobQueueMaximumActiveThreadCount(value);
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0000633A File Offset: 0x0000453A
		public static IntPtr GetSystemIdCellPtr()
		{
			return JobsUtility.GetSystemIdCellPtrDelegateField();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006346 File Offset: 0x00004546
		public static void ClearSystemIds()
		{
			JobsUtility.ClearSystemIdsDelegateField();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00006352 File Offset: 0x00004552
		public unsafe static int GetSystemIdMappings(JobHandle* handles, int* systemIds, int maxCount)
		{
			return JobsUtility.GetSystemIdMappingsDelegateField(IL2CPP.Il2CppObjectBaseToPtr(handles), IL2CPP.Il2CppObjectBaseToPtr(systemIds), maxCount);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006374 File Offset: 0x00004574
		public unsafe static void ScheduleParallelForDeferArraySize_Injected(ref JobsUtility.JobScheduleParameters parameters, int innerloopBatchCount, void* listData, void* listDataAtomicSafetyHandle, out JobHandle ret)
		{
			JobsUtility.ScheduleParallelForDeferArraySize_InjectedDelegateField(ref parameters, innerloopBatchCount, IL2CPP.Il2CppObjectBaseToPtr(listData), IL2CPP.Il2CppObjectBaseToPtr(listDataAtomicSafetyHandle), out ret);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000639E File Offset: 0x0000459E
		public static void ScheduleParallelForTransformReadOnly_Injected(ref JobsUtility.JobScheduleParameters parameters, IntPtr transfromAccesssArray, int innerloopBatchCount, out JobHandle ret)
		{
			JobsUtility.ScheduleParallelForTransformReadOnly_InjectedDelegateField(ref parameters, transfromAccesssArray, innerloopBatchCount, out ret);
		}

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr_PanicFunction;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_GetJobRange_Public_Static_Void_byref_JobRanges_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_GetWorkStealingRange_Public_Static_Boolean_byref_JobRanges_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Public_Static_JobHandle_byref_JobScheduleParameters_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleParallelFor_Public_Static_JobHandle_byref_JobScheduleParameters_Int32_Int32_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleParallelForTransform_Public_Static_JobHandle_byref_JobScheduleParameters_IntPtr_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_CreateJobReflectionData_Private_Static_IntPtr_Type_Type_Object_Object_Object_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_CreateJobReflectionData_Public_Static_IntPtr_Type_Object_Object_Object_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_set_JobCompilerEnabled_Public_Static_set_Void_Boolean_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_InvokePanicFunction_Private_Static_Void_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Injected_Private_Static_Void_byref_JobScheduleParameters_byref_JobHandle_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleParallelFor_Injected_Private_Static_Void_byref_JobScheduleParameters_Int32_Int32_byref_JobHandle_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleParallelForTransform_Injected_Private_Static_Void_byref_JobScheduleParameters_IntPtr_byref_JobHandle_0;

		// Token: 0x040000F9 RID: 249
		private static readonly JobsUtility.PatchBufferMinMaxRangesDelegate PatchBufferMinMaxRangesDelegateField;

		// Token: 0x040000FA RID: 250
		private static readonly JobsUtility.get_IsExecutingJobDelegate get_IsExecutingJobDelegateField;

		// Token: 0x040000FB RID: 251
		private static readonly JobsUtility.get_JobDebuggerEnabledDelegate get_JobDebuggerEnabledDelegateField;

		// Token: 0x040000FC RID: 252
		private static readonly JobsUtility.set_JobDebuggerEnabledDelegate set_JobDebuggerEnabledDelegateField;

		// Token: 0x040000FD RID: 253
		private static readonly JobsUtility.get_JobCompilerEnabledDelegate get_JobCompilerEnabledDelegateField;

		// Token: 0x040000FE RID: 254
		private static readonly JobsUtility.GetJobQueueWorkerThreadCountDelegate GetJobQueueWorkerThreadCountDelegateField;

		// Token: 0x040000FF RID: 255
		private static readonly JobsUtility.SetJobQueueMaximumActiveThreadCountDelegate SetJobQueueMaximumActiveThreadCountDelegateField;

		// Token: 0x04000100 RID: 256
		private static readonly JobsUtility.get_JobWorkerMaximumCountDelegate get_JobWorkerMaximumCountDelegateField;

		// Token: 0x04000101 RID: 257
		private static readonly JobsUtility.ResetJobWorkerCountDelegate ResetJobWorkerCountDelegateField;

		// Token: 0x04000102 RID: 258
		private static readonly JobsUtility.GetSystemIdCellPtrDelegate GetSystemIdCellPtrDelegateField;

		// Token: 0x04000103 RID: 259
		private static readonly JobsUtility.ClearSystemIdsDelegate ClearSystemIdsDelegateField;

		// Token: 0x04000104 RID: 260
		private static readonly JobsUtility.GetSystemIdMappingsDelegate GetSystemIdMappingsDelegateField;

		// Token: 0x04000105 RID: 261
		private static readonly JobsUtility.ScheduleParallelForDeferArraySize_InjectedDelegate ScheduleParallelForDeferArraySize_InjectedDelegateField;

		// Token: 0x04000106 RID: 262
		private static readonly JobsUtility.ScheduleParallelForTransformReadOnly_InjectedDelegate ScheduleParallelForTransformReadOnly_InjectedDelegateField;

		// Token: 0x0200004F RID: 79
		[StructLayout(2)]
		public struct JobScheduleParameters
		{
			// Token: 0x0600017D RID: 381 RVA: 0x000063BC File Offset: 0x000045BC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 748747, RefRangeEnd = 748750, XrefRangeStart = 748746, XrefRangeEnd = 748747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JobScheduleParameters(void* i_jobData, IntPtr i_reflectionData, JobHandle i_dependency, ScheduleMode i_scheduleMode)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i_jobData);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i_reflectionData;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i_dependency;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i_scheduleMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.JobScheduleParameters.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_IntPtr_JobHandle_ScheduleMode_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600017E RID: 382 RVA: 0x00006440 File Offset: 0x00004640
			// Note: this type is marked as 'beforefieldinit'.
			static JobScheduleParameters()
			{
				Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, "JobScheduleParameters");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr);
				JobsUtility.JobScheduleParameters.NativeFieldInfoPtr_Dependency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr, "Dependency");
				JobsUtility.JobScheduleParameters.NativeFieldInfoPtr_ScheduleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr, "ScheduleMode");
				JobsUtility.JobScheduleParameters.NativeFieldInfoPtr_ReflectionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr, "ReflectionData");
				JobsUtility.JobScheduleParameters.NativeFieldInfoPtr_JobDataPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr, "JobDataPtr");
				JobsUtility.JobScheduleParameters.NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_IntPtr_JobHandle_ScheduleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr, 100663386);
			}

			// Token: 0x0600017F RID: 383 RVA: 0x000064CF File Offset: 0x000046CF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<JobsUtility.JobScheduleParameters>.NativeClassPtr, ref this));
			}

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr_Dependency;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeFieldInfoPtr_ScheduleMode;

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeFieldInfoPtr_ReflectionData;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeFieldInfoPtr_JobDataPtr;

			// Token: 0x0400010B RID: 267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Void_IntPtr_JobHandle_ScheduleMode_0;

			// Token: 0x0400010C RID: 268
			[FieldOffset(0)]
			public JobHandle Dependency;

			// Token: 0x0400010D RID: 269
			[FieldOffset(16)]
			public int ScheduleMode;

			// Token: 0x0400010E RID: 270
			[FieldOffset(24)]
			public IntPtr ReflectionData;

			// Token: 0x0400010F RID: 271
			[FieldOffset(32)]
			public IntPtr JobDataPtr;
		}

		// Token: 0x02000050 RID: 80
		public sealed class PanicFunction_ : MulticastDelegate
		{
			// Token: 0x06000180 RID: 384 RVA: 0x000064E4 File Offset: 0x000046E4
			[CallerCount(1182)]
			[CachedScanResults(RefRangeStart = 159423, RefRangeEnd = 160605, XrefRangeStart = 159423, XrefRangeEnd = 160605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PanicFunction_(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JobsUtility.PanicFunction_>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.PanicFunction_.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000181 RID: 385 RVA: 0x0000655C File Offset: 0x0000475C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JobsUtility.PanicFunction_.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000182 RID: 386 RVA: 0x0000659E File Offset: 0x0000479E
			// Note: this type is marked as 'beforefieldinit'.
			static PanicFunction_()
			{
				Il2CppClassPointerStore<JobsUtility.PanicFunction_>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JobsUtility>.NativeClassPtr, "PanicFunction_");
				JobsUtility.PanicFunction_.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility.PanicFunction_>.NativeClassPtr, 100663387);
				JobsUtility.PanicFunction_.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JobsUtility.PanicFunction_>.NativeClassPtr, 100663388);
			}

			// Token: 0x06000183 RID: 387 RVA: 0x00004D24 File Offset: 0x00002F24
			public PanicFunction_(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000184 RID: 388 RVA: 0x000065DC File Offset: 0x000047DC
			public static implicit operator JobsUtility.PanicFunction_(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<JobsUtility.PanicFunction_>(A_0);
			}

			// Token: 0x06000185 RID: 389 RVA: 0x000065E4 File Offset: 0x000047E4
			public static JobsUtility.PanicFunction_ operator +(JobsUtility.PanicFunction_ A_0, JobsUtility.PanicFunction_ A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<JobsUtility.PanicFunction_>();
			}

			// Token: 0x06000186 RID: 390 RVA: 0x000065F2 File Offset: 0x000047F2
			public static JobsUtility.PanicFunction_ operator -(JobsUtility.PanicFunction_ A_0, JobsUtility.PanicFunction_ A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<JobsUtility.PanicFunction_>();
				}
				return delegate2;
			}

			// Token: 0x04000110 RID: 272
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000111 RID: 273
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;
		}

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x06000188 RID: 392
		private delegate void PatchBufferMinMaxRangesDelegate(IntPtr bufferRangePatchData, IntPtr jobdata, int startIndex, int rangeSize);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x0600018A RID: 394
		private delegate bool get_IsExecutingJobDelegate();

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x0600018C RID: 396
		private delegate bool get_JobDebuggerEnabledDelegate();

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x0600018E RID: 398
		private delegate void set_JobDebuggerEnabledDelegate(bool value);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000190 RID: 400
		private delegate bool get_JobCompilerEnabledDelegate();

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000192 RID: 402
		private delegate int GetJobQueueWorkerThreadCountDelegate();

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000194 RID: 404
		private delegate void SetJobQueueMaximumActiveThreadCountDelegate(int count);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x06000196 RID: 406
		private delegate int get_JobWorkerMaximumCountDelegate();

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x06000198 RID: 408
		private delegate void ResetJobWorkerCountDelegate();

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600019A RID: 410
		private delegate IntPtr GetSystemIdCellPtrDelegate();

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x0600019C RID: 412
		private delegate void ClearSystemIdsDelegate();

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x0600019E RID: 414
		private delegate int GetSystemIdMappingsDelegate(IntPtr handles, IntPtr systemIds, int maxCount);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x060001A0 RID: 416
		private delegate void ScheduleParallelForDeferArraySize_InjectedDelegate(IntPtr parameters, int innerloopBatchCount, IntPtr listData, IntPtr listDataAtomicSafetyHandle, [Out] IntPtr ret);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x060001A2 RID: 418
		private delegate void ScheduleParallelForTransformReadOnly_InjectedDelegate(IntPtr parameters, IntPtr transfromAccesssArray, int innerloopBatchCount, [Out] IntPtr ret);
	}
}
