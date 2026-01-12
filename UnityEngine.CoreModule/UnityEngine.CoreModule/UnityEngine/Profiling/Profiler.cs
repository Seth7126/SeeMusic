using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Profiling;

namespace UnityEngine.Profiling
{
	// Token: 0x0200069A RID: 1690
	public sealed class Profiler : Object
	{
		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x00070F7C File Offset: 0x0006F17C
		// (set) Token: 0x06002349 RID: 9033 RVA: 0x0007142D File Offset: 0x0006F62D
		public unsafe static bool enabled
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 836582, XrefRangeEnd = 836584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Profiler.set_enabledDelegateField(value);
			}
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x00070FC0 File Offset: 0x0006F1C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836586, RefRangeEnd = 836587, XrefRangeStart = 836584, XrefRangeEnd = 836586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetRuntimeMemorySizeLong(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_GetRuntimeMemorySizeLong_Public_Static_Int64_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x00071018 File Offset: 0x0006F218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 836589, RefRangeEnd = 836590, XrefRangeStart = 836587, XrefRangeEnd = 836589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetMonoHeapSizeLong()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_GetMonoHeapSizeLong_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x0007105C File Offset: 0x0006F25C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 836592, RefRangeEnd = 836610, XrefRangeStart = 836590, XrefRangeEnd = 836592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetMonoUsedSizeLong()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_GetMonoUsedSizeLong_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x000710A0 File Offset: 0x0006F2A0
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 836612, RefRangeEnd = 836632, XrefRangeStart = 836610, XrefRangeEnd = 836612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetTotalAllocatedMemoryLong()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_GetTotalAllocatedMemoryLong_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x000710E4 File Offset: 0x0006F2E4
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 836634, RefRangeEnd = 836652, XrefRangeStart = 836632, XrefRangeEnd = 836634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetTotalUnusedReservedMemoryLong()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_GetTotalUnusedReservedMemoryLong_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x00071128 File Offset: 0x0006F328
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 836654, RefRangeEnd = 836672, XrefRangeStart = 836652, XrefRangeEnd = 836654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetTotalReservedMemoryLong()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profiler.NativeMethodInfoPtr_GetTotalReservedMemoryLong_Public_Static_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x0007116C File Offset: 0x0006F36C
		// Note: this type is marked as 'beforefieldinit'.
		static Profiler()
		{
			Il2CppClassPointerStore<Profiler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Profiling", "Profiler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Profiler>.NativeClassPtr);
			Profiler.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665951);
			Profiler.NativeMethodInfoPtr_GetRuntimeMemorySizeLong_Public_Static_Int64_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665952);
			Profiler.NativeMethodInfoPtr_GetMonoHeapSizeLong_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665953);
			Profiler.NativeMethodInfoPtr_GetMonoUsedSizeLong_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665954);
			Profiler.NativeMethodInfoPtr_GetTotalAllocatedMemoryLong_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665955);
			Profiler.NativeMethodInfoPtr_GetTotalUnusedReservedMemoryLong_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665956);
			Profiler.NativeMethodInfoPtr_GetTotalReservedMemoryLong_Public_Static_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profiler>.NativeClassPtr, 100665957);
			Profiler.get_supportedDelegateField = IL2CPP.ResolveICall<Profiler.get_supportedDelegate>("UnityEngine.Profiling.Profiler::get_supported");
			Profiler.get_logFileDelegateField = IL2CPP.ResolveICall<Profiler.get_logFileDelegate>("UnityEngine.Profiling.Profiler::get_logFile");
			Profiler.set_logFileDelegateField = IL2CPP.ResolveICall<Profiler.set_logFileDelegate>("UnityEngine.Profiling.Profiler::set_logFile");
			Profiler.get_enableBinaryLogDelegateField = IL2CPP.ResolveICall<Profiler.get_enableBinaryLogDelegate>("UnityEngine.Profiling.Profiler::get_enableBinaryLog");
			Profiler.set_enableBinaryLogDelegateField = IL2CPP.ResolveICall<Profiler.set_enableBinaryLogDelegate>("UnityEngine.Profiling.Profiler::set_enableBinaryLog");
			Profiler.get_maxUsedMemoryDelegateField = IL2CPP.ResolveICall<Profiler.get_maxUsedMemoryDelegate>("UnityEngine.Profiling.Profiler::get_maxUsedMemory");
			Profiler.set_maxUsedMemoryDelegateField = IL2CPP.ResolveICall<Profiler.set_maxUsedMemoryDelegate>("UnityEngine.Profiling.Profiler::set_maxUsedMemory");
			Profiler.set_enabledDelegateField = IL2CPP.ResolveICall<Profiler.set_enabledDelegate>("UnityEngine.Profiling.Profiler::set_enabled");
			Profiler.get_enableAllocationCallstacksDelegateField = IL2CPP.ResolveICall<Profiler.get_enableAllocationCallstacksDelegate>("UnityEngine.Profiling.Profiler::get_enableAllocationCallstacks");
			Profiler.set_enableAllocationCallstacksDelegateField = IL2CPP.ResolveICall<Profiler.set_enableAllocationCallstacksDelegate>("UnityEngine.Profiling.Profiler::set_enableAllocationCallstacks");
			Profiler.SetAreaEnabledDelegateField = IL2CPP.ResolveICall<Profiler.SetAreaEnabledDelegate>("UnityEngine.Profiling.Profiler::SetAreaEnabled");
			Profiler.GetAreaEnabledDelegateField = IL2CPP.ResolveICall<Profiler.GetAreaEnabledDelegate>("UnityEngine.Profiling.Profiler::GetAreaEnabled");
			Profiler.AddFramesFromFile_InternalDelegateField = IL2CPP.ResolveICall<Profiler.AddFramesFromFile_InternalDelegate>("UnityEngine.Profiling.Profiler::AddFramesFromFile_Internal");
			Profiler.BeginThreadProfilingInternalDelegateField = IL2CPP.ResolveICall<Profiler.BeginThreadProfilingInternalDelegate>("UnityEngine.Profiling.Profiler::BeginThreadProfilingInternal");
			Profiler.BeginSampleImplDelegateField = IL2CPP.ResolveICall<Profiler.BeginSampleImplDelegate>("UnityEngine.Profiling.Profiler::BeginSampleImpl");
			Profiler.EndSampleDelegateField = IL2CPP.ResolveICall<Profiler.EndSampleDelegate>("UnityEngine.Profiling.Profiler::EndSample");
			Profiler.get_usedHeapSizeLongDelegateField = IL2CPP.ResolveICall<Profiler.get_usedHeapSizeLongDelegate>("UnityEngine.Profiling.Profiler::get_usedHeapSizeLong");
			Profiler.SetTempAllocatorRequestedSizeDelegateField = IL2CPP.ResolveICall<Profiler.SetTempAllocatorRequestedSizeDelegate>("UnityEngine.Profiling.Profiler::SetTempAllocatorRequestedSize");
			Profiler.GetTempAllocatorSizeDelegateField = IL2CPP.ResolveICall<Profiler.GetTempAllocatorSizeDelegate>("UnityEngine.Profiling.Profiler::GetTempAllocatorSize");
			Profiler.InternalGetTotalFragmentationInfoDelegateField = IL2CPP.ResolveICall<Profiler.InternalGetTotalFragmentationInfoDelegate>("UnityEngine.Profiling.Profiler::InternalGetTotalFragmentationInfo");
			Profiler.GetAllocatedMemoryForGraphicsDriverDelegateField = IL2CPP.ResolveICall<Profiler.GetAllocatedMemoryForGraphicsDriverDelegate>("UnityEngine.Profiling.Profiler::GetAllocatedMemoryForGraphicsDriver");
			Profiler.Internal_EmitGlobalMetaData_ArrayDelegateField = IL2CPP.ResolveICall<Profiler.Internal_EmitGlobalMetaData_ArrayDelegate>("UnityEngine.Profiling.Profiler::Internal_EmitGlobalMetaData_Array");
			Profiler.Internal_EmitGlobalMetaData_NativeDelegateField = IL2CPP.ResolveICall<Profiler.Internal_EmitGlobalMetaData_NativeDelegate>("UnityEngine.Profiling.Profiler::Internal_EmitGlobalMetaData_Native");
			Profiler.GetCategoriesCountDelegateField = IL2CPP.ResolveICall<Profiler.GetCategoriesCountDelegate>("UnityEngine.Profiling.Profiler::GetCategoriesCount");
			Profiler.Internal_SetCategoryEnabledDelegateField = IL2CPP.ResolveICall<Profiler.Internal_SetCategoryEnabledDelegate>("UnityEngine.Profiling.Profiler::Internal_SetCategoryEnabled");
			Profiler.Internal_IsCategoryEnabledDelegateField = IL2CPP.ResolveICall<Profiler.Internal_IsCategoryEnabledDelegate>("UnityEngine.Profiling.Profiler::Internal_IsCategoryEnabled");
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Profiler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06002342 RID: 9026 RVA: 0x000713AE File Offset: 0x0006F5AE
		public static bool supported
		{
			get
			{
				return Profiler.get_supportedDelegateField();
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x000713BC File Offset: 0x0006F5BC
		// (set) Token: 0x06002344 RID: 9028 RVA: 0x000713E0 File Offset: 0x0006F5E0
		public static string logFile
		{
			get
			{
				IntPtr intPtr = Profiler.get_logFileDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				Profiler.set_logFileDelegateField(IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x000713F5 File Offset: 0x0006F5F5
		// (set) Token: 0x06002346 RID: 9030 RVA: 0x00071401 File Offset: 0x0006F601
		public static bool enableBinaryLog
		{
			get
			{
				return Profiler.get_enableBinaryLogDelegateField();
			}
			set
			{
				Profiler.set_enableBinaryLogDelegateField(value);
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x00071411 File Offset: 0x0006F611
		// (set) Token: 0x06002348 RID: 9032 RVA: 0x0007141D File Offset: 0x0006F61D
		public static int maxUsedMemory
		{
			get
			{
				return Profiler.get_maxUsedMemoryDelegateField();
			}
			set
			{
				Profiler.set_maxUsedMemoryDelegateField(value);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x0007143D File Offset: 0x0006F63D
		// (set) Token: 0x0600234B RID: 9035 RVA: 0x00071449 File Offset: 0x0006F649
		public static bool enableAllocationCallstacks
		{
			get
			{
				return Profiler.get_enableAllocationCallstacksDelegateField();
			}
			set
			{
				Profiler.set_enableAllocationCallstacksDelegateField(value);
			}
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x00071459 File Offset: 0x0006F659
		public static void SetAreaEnabled(ProfilerArea area, bool enabled)
		{
			Profiler.SetAreaEnabledDelegateField(area, enabled);
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x0600234D RID: 9037 RVA: 0x00071470 File Offset: 0x0006F670
		public static int areaCount
		{
			get
			{
				return Enum.GetNames(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<ProfilerArea>())).Length;
			}
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x00071493 File Offset: 0x0006F693
		public static bool GetAreaEnabled(ProfilerArea area)
		{
			return Profiler.GetAreaEnabledDelegateField(area);
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x000714A4 File Offset: 0x0006F6A4
		public static void AddFramesFromFile(string file)
		{
			bool flag = string.IsNullOrEmpty(file);
			if (flag)
			{
				Debug.LogError("AddFramesFromFile: Invalid or empty path");
			}
			else
			{
				Profiler.AddFramesFromFile_Internal(file, true);
			}
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x000714D2 File Offset: 0x0006F6D2
		public static void AddFramesFromFile_Internal(string file, bool keepExistingFrames)
		{
			Profiler.AddFramesFromFile_InternalDelegateField(IL2CPP.ManagedStringToIl2Cpp(file), keepExistingFrames);
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x000714EC File Offset: 0x0006F6EC
		public static void BeginThreadProfiling(string threadGroupName, string threadName)
		{
			bool flag = string.IsNullOrEmpty(threadGroupName);
			if (flag)
			{
				throw new ArgumentException("Argument should be a valid string", "threadGroupName");
			}
			bool flag2 = string.IsNullOrEmpty(threadName);
			if (flag2)
			{
				throw new ArgumentException("Argument should be a valid string", "threadName");
			}
			Profiler.BeginThreadProfilingInternal(threadGroupName, threadName);
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x00071536 File Offset: 0x0006F736
		public static void BeginThreadProfilingInternal(string threadGroupName, string threadName)
		{
			Profiler.BeginThreadProfilingInternalDelegateField(IL2CPP.ManagedStringToIl2Cpp(threadGroupName), IL2CPP.ManagedStringToIl2Cpp(threadName));
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x0000854F File Offset: 0x0000674F
		public static void EndThreadProfiling()
		{
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x00071554 File Offset: 0x0006F754
		public static void BeginSample(string name)
		{
			Profiler.ValidateArguments(name);
			Profiler.BeginSampleImpl(name, null);
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x00071566 File Offset: 0x0006F766
		public static void BeginSample(string name, Object targetObject)
		{
			Profiler.ValidateArguments(name);
			Profiler.BeginSampleImpl(name, targetObject);
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x00071578 File Offset: 0x0006F778
		public static void ValidateArguments(string name)
		{
			bool flag = string.IsNullOrEmpty(name);
			if (flag)
			{
				throw new ArgumentException("Argument should be a valid string.", "name");
			}
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000715A1 File Offset: 0x0006F7A1
		public static void BeginSampleImpl(string name, Object targetObject)
		{
			Profiler.BeginSampleImplDelegateField(IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(targetObject));
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000715BF File Offset: 0x0006F7BF
		public static void EndSample()
		{
			Profiler.EndSampleDelegateField();
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x000715CC File Offset: 0x0006F7CC
		// (set) Token: 0x0600235A RID: 9050 RVA: 0x0000854F File Offset: 0x0000674F
		public static int maxNumberOfSamplesPerFrame
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x000715E0 File Offset: 0x0006F7E0
		public static uint usedHeapSize
		{
			get
			{
				return (uint)Profiler.usedHeapSizeLong;
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x000715F8 File Offset: 0x0006F7F8
		public static long usedHeapSizeLong
		{
			get
			{
				return Profiler.get_usedHeapSizeLongDelegateField();
			}
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x00071604 File Offset: 0x0006F804
		public static int GetRuntimeMemorySize(Object o)
		{
			return (int)Profiler.GetRuntimeMemorySizeLong(o);
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00071620 File Offset: 0x0006F820
		public static uint GetMonoHeapSize()
		{
			return (uint)Profiler.GetMonoHeapSizeLong();
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x00071638 File Offset: 0x0006F838
		public static uint GetMonoUsedSize()
		{
			return (uint)Profiler.GetMonoUsedSizeLong();
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x00071650 File Offset: 0x0006F850
		public static bool SetTempAllocatorRequestedSize(uint size)
		{
			return Profiler.SetTempAllocatorRequestedSizeDelegateField(size);
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00071660 File Offset: 0x0006F860
		public static uint GetTempAllocatorSize()
		{
			return Profiler.GetTempAllocatorSizeDelegateField();
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x0007166C File Offset: 0x0006F86C
		public static uint GetTotalAllocatedMemory()
		{
			return (uint)Profiler.GetTotalAllocatedMemoryLong();
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00071684 File Offset: 0x0006F884
		public static uint GetTotalUnusedReservedMemory()
		{
			return (uint)Profiler.GetTotalUnusedReservedMemoryLong();
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x0007169C File Offset: 0x0006F89C
		public static uint GetTotalReservedMemory()
		{
			return (uint)Profiler.GetTotalReservedMemoryLong();
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x0000386C File Offset: 0x00001A6C
		public static long GetTotalFragmentationInfo(Unity.Collections.NativeArray<int> stats)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x000716B4 File Offset: 0x0006F8B4
		public static long InternalGetTotalFragmentationInfo(IntPtr pStats, int count)
		{
			return Profiler.InternalGetTotalFragmentationInfoDelegateField(pStats, count);
		}

		// Token: 0x06002367 RID: 9063 RVA: 0x000716C8 File Offset: 0x0006F8C8
		public static long GetAllocatedMemoryForGraphicsDriver()
		{
			return Profiler.GetAllocatedMemoryForGraphicsDriverDelegateField();
		}

		// Token: 0x06002368 RID: 9064 RVA: 0x000716D4 File Offset: 0x0006F8D4
		public unsafe static void EmitFrameMetaData(Guid id, int tag, Array data)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			Type elementType = data.GetType().GetElementType();
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsBlittable(elementType);
			if (flag2)
			{
				throw new ArgumentException(string.Format("{0} type must be blittable", elementType));
			}
			Profiler.Internal_EmitGlobalMetaData_Array((void*)(&id), 16, tag, data, data.Length, Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf(elementType), true);
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x0007173C File Offset: 0x0006F93C
		public unsafe static void EmitSessionMetaData(Guid id, int tag, Array data)
		{
			bool flag = data == null;
			if (flag)
			{
				throw new ArgumentNullException("data");
			}
			Type elementType = data.GetType().GetElementType();
			bool flag2 = !Unity.Collections.LowLevel.Unsafe.UnsafeUtility.IsBlittable(elementType);
			if (flag2)
			{
				throw new ArgumentException(string.Format("{0} type must be blittable", elementType));
			}
			Profiler.Internal_EmitGlobalMetaData_Array((void*)(&id), 16, tag, data, data.Length, Unity.Collections.LowLevel.Unsafe.UnsafeUtility.SizeOf(elementType), false);
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000717A1 File Offset: 0x0006F9A1
		public unsafe static void Internal_EmitGlobalMetaData_Array(void* id, int idLen, int tag, Array data, int count, int elementSize, bool frameData)
		{
			Profiler.Internal_EmitGlobalMetaData_ArrayDelegateField(IL2CPP.Il2CppObjectBaseToPtr(id), idLen, tag, IL2CPP.Il2CppObjectBaseToPtr(data), count, elementSize, frameData);
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x000717D3 File Offset: 0x0006F9D3
		public unsafe static void Internal_EmitGlobalMetaData_Native(void* id, int idLen, int tag, IntPtr data, int count, int elementSize, bool frameData)
		{
			Profiler.Internal_EmitGlobalMetaData_NativeDelegateField(IL2CPP.Il2CppObjectBaseToPtr(id), idLen, tag, data, count, elementSize, frameData);
		}

		// Token: 0x0600236C RID: 9068 RVA: 0x00071800 File Offset: 0x0006FA00
		public static void SetCategoryEnabled(Unity.Profiling.ProfilerCategory category, bool enabled)
		{
			bool flag = category == Unity.Profiling.ProfilerCategory.Any;
			if (flag)
			{
				throw new ArgumentException("Argument should be a valid category", "category");
			}
			Profiler.Internal_SetCategoryEnabled(category, enabled);
		}

		// Token: 0x0600236D RID: 9069 RVA: 0x00071844 File Offset: 0x0006FA44
		public static bool IsCategoryEnabled(Unity.Profiling.ProfilerCategory category)
		{
			bool flag = category == Unity.Profiling.ProfilerCategory.Any;
			if (flag)
			{
				throw new ArgumentException("Argument should be a valid category", "category");
			}
			return Profiler.Internal_IsCategoryEnabled(category);
		}

		// Token: 0x0600236E RID: 9070 RVA: 0x00071887 File Offset: 0x0006FA87
		public static uint GetCategoriesCount()
		{
			return Profiler.GetCategoriesCountDelegateField();
		}

		// Token: 0x0600236F RID: 9071 RVA: 0x00071894 File Offset: 0x0006FA94
		public static void GetAllCategories(Il2CppStructArray<Unity.Profiling.ProfilerCategory> categories)
		{
			int num = 0;
			while ((long)num < Math.Min((long)((ulong)Profiler.GetCategoriesCount()), (long)categories.Length))
			{
				categories[num] = new Unity.Profiling.ProfilerCategory((ushort)num);
				num++;
			}
		}

		// Token: 0x06002370 RID: 9072 RVA: 0x0000386C File Offset: 0x00001A6C
		public static void GetAllCategories(Unity.Collections.NativeArray<Unity.Profiling.ProfilerCategory> categories)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002371 RID: 9073 RVA: 0x000718CF File Offset: 0x0006FACF
		public static void Internal_SetCategoryEnabled(ushort categoryId, bool enabled)
		{
			Profiler.Internal_SetCategoryEnabledDelegateField(categoryId, enabled);
		}

		// Token: 0x06002372 RID: 9074 RVA: 0x000718E3 File Offset: 0x0006FAE3
		public static bool Internal_IsCategoryEnabled(ushort categoryId)
		{
			return Profiler.Internal_IsCategoryEnabledDelegateField(categoryId);
		}

		// Token: 0x040015CC RID: 5580
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0;

		// Token: 0x040015CD RID: 5581
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeMemorySizeLong_Public_Static_Int64_Object_0;

		// Token: 0x040015CE RID: 5582
		private static readonly IntPtr NativeMethodInfoPtr_GetMonoHeapSizeLong_Public_Static_Int64_0;

		// Token: 0x040015CF RID: 5583
		private static readonly IntPtr NativeMethodInfoPtr_GetMonoUsedSizeLong_Public_Static_Int64_0;

		// Token: 0x040015D0 RID: 5584
		private static readonly IntPtr NativeMethodInfoPtr_GetTotalAllocatedMemoryLong_Public_Static_Int64_0;

		// Token: 0x040015D1 RID: 5585
		private static readonly IntPtr NativeMethodInfoPtr_GetTotalUnusedReservedMemoryLong_Public_Static_Int64_0;

		// Token: 0x040015D2 RID: 5586
		private static readonly IntPtr NativeMethodInfoPtr_GetTotalReservedMemoryLong_Public_Static_Int64_0;

		// Token: 0x040015D3 RID: 5587
		private static readonly Profiler.get_supportedDelegate get_supportedDelegateField;

		// Token: 0x040015D4 RID: 5588
		private static readonly Profiler.get_logFileDelegate get_logFileDelegateField;

		// Token: 0x040015D5 RID: 5589
		private static readonly Profiler.set_logFileDelegate set_logFileDelegateField;

		// Token: 0x040015D6 RID: 5590
		private static readonly Profiler.get_enableBinaryLogDelegate get_enableBinaryLogDelegateField;

		// Token: 0x040015D7 RID: 5591
		private static readonly Profiler.set_enableBinaryLogDelegate set_enableBinaryLogDelegateField;

		// Token: 0x040015D8 RID: 5592
		private static readonly Profiler.get_maxUsedMemoryDelegate get_maxUsedMemoryDelegateField;

		// Token: 0x040015D9 RID: 5593
		private static readonly Profiler.set_maxUsedMemoryDelegate set_maxUsedMemoryDelegateField;

		// Token: 0x040015DA RID: 5594
		private static readonly Profiler.set_enabledDelegate set_enabledDelegateField;

		// Token: 0x040015DB RID: 5595
		private static readonly Profiler.get_enableAllocationCallstacksDelegate get_enableAllocationCallstacksDelegateField;

		// Token: 0x040015DC RID: 5596
		private static readonly Profiler.set_enableAllocationCallstacksDelegate set_enableAllocationCallstacksDelegateField;

		// Token: 0x040015DD RID: 5597
		private static readonly Profiler.SetAreaEnabledDelegate SetAreaEnabledDelegateField;

		// Token: 0x040015DE RID: 5598
		private static readonly Profiler.GetAreaEnabledDelegate GetAreaEnabledDelegateField;

		// Token: 0x040015DF RID: 5599
		private static readonly Profiler.AddFramesFromFile_InternalDelegate AddFramesFromFile_InternalDelegateField;

		// Token: 0x040015E0 RID: 5600
		private static readonly Profiler.BeginThreadProfilingInternalDelegate BeginThreadProfilingInternalDelegateField;

		// Token: 0x040015E1 RID: 5601
		private static readonly Profiler.BeginSampleImplDelegate BeginSampleImplDelegateField;

		// Token: 0x040015E2 RID: 5602
		private static readonly Profiler.EndSampleDelegate EndSampleDelegateField;

		// Token: 0x040015E3 RID: 5603
		private static readonly Profiler.get_usedHeapSizeLongDelegate get_usedHeapSizeLongDelegateField;

		// Token: 0x040015E4 RID: 5604
		private static readonly Profiler.SetTempAllocatorRequestedSizeDelegate SetTempAllocatorRequestedSizeDelegateField;

		// Token: 0x040015E5 RID: 5605
		private static readonly Profiler.GetTempAllocatorSizeDelegate GetTempAllocatorSizeDelegateField;

		// Token: 0x040015E6 RID: 5606
		private static readonly Profiler.InternalGetTotalFragmentationInfoDelegate InternalGetTotalFragmentationInfoDelegateField;

		// Token: 0x040015E7 RID: 5607
		private static readonly Profiler.GetAllocatedMemoryForGraphicsDriverDelegate GetAllocatedMemoryForGraphicsDriverDelegateField;

		// Token: 0x040015E8 RID: 5608
		private static readonly Profiler.Internal_EmitGlobalMetaData_ArrayDelegate Internal_EmitGlobalMetaData_ArrayDelegateField;

		// Token: 0x040015E9 RID: 5609
		private static readonly Profiler.Internal_EmitGlobalMetaData_NativeDelegate Internal_EmitGlobalMetaData_NativeDelegateField;

		// Token: 0x040015EA RID: 5610
		private static readonly Profiler.GetCategoriesCountDelegate GetCategoriesCountDelegateField;

		// Token: 0x040015EB RID: 5611
		private static readonly Profiler.Internal_SetCategoryEnabledDelegate Internal_SetCategoryEnabledDelegateField;

		// Token: 0x040015EC RID: 5612
		private static readonly Profiler.Internal_IsCategoryEnabledDelegate Internal_IsCategoryEnabledDelegateField;

		// Token: 0x0200069B RID: 1691
		// (Invoke) Token: 0x06002374 RID: 9076
		private delegate bool get_supportedDelegate();

		// Token: 0x0200069C RID: 1692
		// (Invoke) Token: 0x06002376 RID: 9078
		private delegate IntPtr get_logFileDelegate();

		// Token: 0x0200069D RID: 1693
		// (Invoke) Token: 0x06002378 RID: 9080
		private delegate void set_logFileDelegate(IntPtr value);

		// Token: 0x0200069E RID: 1694
		// (Invoke) Token: 0x0600237A RID: 9082
		private delegate bool get_enableBinaryLogDelegate();

		// Token: 0x0200069F RID: 1695
		// (Invoke) Token: 0x0600237C RID: 9084
		private delegate void set_enableBinaryLogDelegate(bool value);

		// Token: 0x020006A0 RID: 1696
		// (Invoke) Token: 0x0600237E RID: 9086
		private delegate int get_maxUsedMemoryDelegate();

		// Token: 0x020006A1 RID: 1697
		// (Invoke) Token: 0x06002380 RID: 9088
		private delegate void set_maxUsedMemoryDelegate(int value);

		// Token: 0x020006A2 RID: 1698
		// (Invoke) Token: 0x06002382 RID: 9090
		private delegate void set_enabledDelegate(bool value);

		// Token: 0x020006A3 RID: 1699
		// (Invoke) Token: 0x06002384 RID: 9092
		private delegate bool get_enableAllocationCallstacksDelegate();

		// Token: 0x020006A4 RID: 1700
		// (Invoke) Token: 0x06002386 RID: 9094
		private delegate void set_enableAllocationCallstacksDelegate(bool value);

		// Token: 0x020006A5 RID: 1701
		// (Invoke) Token: 0x06002388 RID: 9096
		private delegate void SetAreaEnabledDelegate(ProfilerArea area, bool enabled);

		// Token: 0x020006A6 RID: 1702
		// (Invoke) Token: 0x0600238A RID: 9098
		private delegate bool GetAreaEnabledDelegate(ProfilerArea area);

		// Token: 0x020006A7 RID: 1703
		// (Invoke) Token: 0x0600238C RID: 9100
		private delegate void AddFramesFromFile_InternalDelegate(IntPtr file, bool keepExistingFrames);

		// Token: 0x020006A8 RID: 1704
		// (Invoke) Token: 0x0600238E RID: 9102
		private delegate void BeginThreadProfilingInternalDelegate(IntPtr threadGroupName, IntPtr threadName);

		// Token: 0x020006A9 RID: 1705
		// (Invoke) Token: 0x06002390 RID: 9104
		private delegate void BeginSampleImplDelegate(IntPtr name, IntPtr targetObject);

		// Token: 0x020006AA RID: 1706
		// (Invoke) Token: 0x06002392 RID: 9106
		private delegate void EndSampleDelegate();

		// Token: 0x020006AB RID: 1707
		// (Invoke) Token: 0x06002394 RID: 9108
		private delegate long get_usedHeapSizeLongDelegate();

		// Token: 0x020006AC RID: 1708
		// (Invoke) Token: 0x06002396 RID: 9110
		private delegate bool SetTempAllocatorRequestedSizeDelegate(uint size);

		// Token: 0x020006AD RID: 1709
		// (Invoke) Token: 0x06002398 RID: 9112
		private delegate uint GetTempAllocatorSizeDelegate();

		// Token: 0x020006AE RID: 1710
		// (Invoke) Token: 0x0600239A RID: 9114
		private delegate long InternalGetTotalFragmentationInfoDelegate(IntPtr pStats, int count);

		// Token: 0x020006AF RID: 1711
		// (Invoke) Token: 0x0600239C RID: 9116
		private delegate long GetAllocatedMemoryForGraphicsDriverDelegate();

		// Token: 0x020006B0 RID: 1712
		// (Invoke) Token: 0x0600239E RID: 9118
		private delegate void Internal_EmitGlobalMetaData_ArrayDelegate(IntPtr id, int idLen, int tag, IntPtr data, int count, int elementSize, bool frameData);

		// Token: 0x020006B1 RID: 1713
		// (Invoke) Token: 0x060023A0 RID: 9120
		private delegate void Internal_EmitGlobalMetaData_NativeDelegate(IntPtr id, int idLen, int tag, IntPtr data, int count, int elementSize, bool frameData);

		// Token: 0x020006B2 RID: 1714
		// (Invoke) Token: 0x060023A2 RID: 9122
		private delegate uint GetCategoriesCountDelegate();

		// Token: 0x020006B3 RID: 1715
		// (Invoke) Token: 0x060023A4 RID: 9124
		private delegate void Internal_SetCategoryEnabledDelegate(ushort categoryId, bool enabled);

		// Token: 0x020006B4 RID: 1716
		// (Invoke) Token: 0x060023A6 RID: 9126
		private delegate bool Internal_IsCategoryEnabledDelegate(ushort categoryId);
	}
}
