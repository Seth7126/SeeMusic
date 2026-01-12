using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002A2 RID: 674
	public static class ThreadPool : Object
	{
		// Token: 0x060020E9 RID: 8425 RVA: 0x000BFD10 File Offset: 0x000BDF10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1295830, RefRangeEnd = 1295832, XrefRangeStart = 1295805, XrefRangeEnd = 1295830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, Object state, uint millisecondsTimeOutInterval, bool executeOnlyOnce, ref StackCrawlMark stackMark, bool compressStack)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeOutInterval;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref executeOnlyOnce;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compressStack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_RegisterWaitForSingleObject_Private_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_UInt32_Boolean_byref_StackCrawlMark_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegisteredWaitHandle>(intPtr3) : null;
		}

		// Token: 0x060020EA RID: 8426 RVA: 0x000BFDEC File Offset: 0x000BDFEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1295833, RefRangeEnd = 1295834, XrefRangeStart = 1295832, XrefRangeEnd = 1295833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, Object state, int millisecondsTimeOutInterval, bool executeOnlyOnce)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeOutInterval;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref executeOnlyOnce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_RegisterWaitForSingleObject_Public_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegisteredWaitHandle>(intPtr3) : null;
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x000BFEA0 File Offset: 0x000BE0A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1295839, RefRangeEnd = 1295841, XrefRangeStart = 1295834, XrefRangeEnd = 1295839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegisteredWaitHandle RegisterWaitForSingleObject(WaitHandle waitObject, WaitOrTimerCallback callBack, Object state, TimeSpan timeout, bool executeOnlyOnce)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref executeOnlyOnce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_RegisterWaitForSingleObject_Public_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_TimeSpan_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegisteredWaitHandle>(intPtr3) : null;
		}

		// Token: 0x060020EC RID: 8428 RVA: 0x000BFF54 File Offset: 0x000BE154
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1295842, RefRangeEnd = 1295854, XrefRangeStart = 1295841, XrefRangeEnd = 1295842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool QueueUserWorkItem(WaitCallback callBack, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_WaitCallback_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000BFFC4 File Offset: 0x000BE1C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1295855, RefRangeEnd = 1295858, XrefRangeStart = 1295854, XrefRangeEnd = 1295855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool QueueUserWorkItem(WaitCallback callBack)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callBack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_WaitCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000C001C File Offset: 0x000BE21C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1295859, RefRangeEnd = 1295867, XrefRangeStart = 1295858, XrefRangeEnd = 1295859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnsafeQueueUserWorkItem(WaitCallback callBack, Object state)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_UnsafeQueueUserWorkItem_Public_Static_Boolean_WaitCallback_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x000C008C File Offset: 0x000BE28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295867, XrefRangeEnd = 1295875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool QueueUserWorkItem<TState>(Action<TState> callBack, TState state, bool preferLocal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TState).IsValueType)
			{
				TState tstate = state;
				intPtr = ((tstate is string) ? IL2CPP.ManagedStringToIl2Cpp(tstate as string) : IL2CPP.Il2CppObjectBaseToPtr(tstate as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref state;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preferLocal;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ThreadPool.MethodInfoStoreGeneric_QueueUserWorkItem_Public_Static_Boolean_Action_1_TState_TState_Boolean_0<TState>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000C0150 File Offset: 0x000BE350
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1295879, RefRangeEnd = 1295883, XrefRangeStart = 1295875, XrefRangeEnd = 1295879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool QueueUserWorkItemHelper(WaitCallback callBack, Object state, ref StackCrawlMark stackMark, bool compressStack, bool forceGlobal = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callBack);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stackMark;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compressStack;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceGlobal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_QueueUserWorkItemHelper_Private_Static_Boolean_WaitCallback_Object_byref_StackCrawlMark_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000C01FC File Offset: 0x000BE3FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1295888, RefRangeEnd = 1295893, XrefRangeStart = 1295883, XrefRangeEnd = 1295888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnsafeQueueCustomWorkItem(IThreadPoolWorkItem workItem, bool forceGlobal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(workItem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceGlobal;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_UnsafeQueueCustomWorkItem_Internal_Static_Void_IThreadPoolWorkItem_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000C025C File Offset: 0x000BE45C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1295905, RefRangeEnd = 1295907, XrefRangeStart = 1295893, XrefRangeEnd = 1295905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryPopCustomWorkItem(IThreadPoolWorkItem workItem)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(workItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_TryPopCustomWorkItem_Internal_Static_Boolean_IThreadPoolWorkItem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x000C02B4 File Offset: 0x000BE4B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295907, XrefRangeEnd = 1295908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RequestWorkerThread()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_RequestWorkerThread_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000C02F8 File Offset: 0x000BE4F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1295919, RefRangeEnd = 1295922, XrefRangeStart = 1295908, XrefRangeEnd = 1295919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureVMInitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_EnsureVMInitialized_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000C032C File Offset: 0x000BE52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295922, XrefRangeEnd = 1295923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NotifyWorkItemComplete()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_NotifyWorkItemComplete_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060020F6 RID: 8438 RVA: 0x000C0370 File Offset: 0x000BE570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReportThreadStatus(bool isWorking)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isWorking;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_ReportThreadStatus_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060020F7 RID: 8439 RVA: 0x000C03B8 File Offset: 0x000BE5B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1295925, RefRangeEnd = 1295926, XrefRangeStart = 1295923, XrefRangeEnd = 1295925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyWorkItemProgress()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000C03EC File Offset: 0x000BE5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295926, XrefRangeEnd = 1295927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyWorkItemProgressNative()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_NotifyWorkItemProgressNative_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000C0420 File Offset: 0x000BE620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyWorkItemQueued()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_NotifyWorkItemQueued_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000C0454 File Offset: 0x000BE654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295927, XrefRangeEnd = 1295928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeVMTp(ref bool enableWorkerTracking)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &enableWorkerTracking;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_InitializeVMTp_Private_Static_Void_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x060020FB RID: 8443 RVA: 0x000C049C File Offset: 0x000BE69C
		public unsafe static bool IsThreadPoolThread
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295928, XrefRangeEnd = 1295933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.NativeMethodInfoPtr_get_IsThreadPoolThread_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000C04E0 File Offset: 0x000BE6E0
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPool()
		{
			Il2CppClassPointerStore<ThreadPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr);
			ThreadPool.NativeMethodInfoPtr_RegisterWaitForSingleObject_Private_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_UInt32_Boolean_byref_StackCrawlMark_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668235);
			ThreadPool.NativeMethodInfoPtr_RegisterWaitForSingleObject_Public_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668236);
			ThreadPool.NativeMethodInfoPtr_RegisterWaitForSingleObject_Public_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668237);
			ThreadPool.NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_WaitCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668238);
			ThreadPool.NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_WaitCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668239);
			ThreadPool.NativeMethodInfoPtr_UnsafeQueueUserWorkItem_Public_Static_Boolean_WaitCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668240);
			ThreadPool.NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_Action_1_TState_TState_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668241);
			ThreadPool.NativeMethodInfoPtr_QueueUserWorkItemHelper_Private_Static_Boolean_WaitCallback_Object_byref_StackCrawlMark_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668242);
			ThreadPool.NativeMethodInfoPtr_UnsafeQueueCustomWorkItem_Internal_Static_Void_IThreadPoolWorkItem_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668243);
			ThreadPool.NativeMethodInfoPtr_TryPopCustomWorkItem_Internal_Static_Boolean_IThreadPoolWorkItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668244);
			ThreadPool.NativeMethodInfoPtr_RequestWorkerThread_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668245);
			ThreadPool.NativeMethodInfoPtr_EnsureVMInitialized_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668246);
			ThreadPool.NativeMethodInfoPtr_NotifyWorkItemComplete_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668247);
			ThreadPool.NativeMethodInfoPtr_ReportThreadStatus_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668248);
			ThreadPool.NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668249);
			ThreadPool.NativeMethodInfoPtr_NotifyWorkItemProgressNative_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668250);
			ThreadPool.NativeMethodInfoPtr_NotifyWorkItemQueued_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668251);
			ThreadPool.NativeMethodInfoPtr_InitializeVMTp_Private_Static_Void_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668252);
			ThreadPool.NativeMethodInfoPtr_get_IsThreadPoolThread_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, 100668253);
		}

		// Token: 0x060020FD RID: 8445 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001F31 RID: 7985
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWaitForSingleObject_Private_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_UInt32_Boolean_byref_StackCrawlMark_Boolean_0;

		// Token: 0x04001F32 RID: 7986
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWaitForSingleObject_Public_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_Int32_Boolean_0;

		// Token: 0x04001F33 RID: 7987
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWaitForSingleObject_Public_Static_RegisteredWaitHandle_WaitHandle_WaitOrTimerCallback_Object_TimeSpan_Boolean_0;

		// Token: 0x04001F34 RID: 7988
		private static readonly IntPtr NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_WaitCallback_Object_0;

		// Token: 0x04001F35 RID: 7989
		private static readonly IntPtr NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_WaitCallback_0;

		// Token: 0x04001F36 RID: 7990
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeQueueUserWorkItem_Public_Static_Boolean_WaitCallback_Object_0;

		// Token: 0x04001F37 RID: 7991
		private static readonly IntPtr NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_Action_1_TState_TState_Boolean_0;

		// Token: 0x04001F38 RID: 7992
		private static readonly IntPtr NativeMethodInfoPtr_QueueUserWorkItemHelper_Private_Static_Boolean_WaitCallback_Object_byref_StackCrawlMark_Boolean_Boolean_0;

		// Token: 0x04001F39 RID: 7993
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeQueueCustomWorkItem_Internal_Static_Void_IThreadPoolWorkItem_Boolean_0;

		// Token: 0x04001F3A RID: 7994
		private static readonly IntPtr NativeMethodInfoPtr_TryPopCustomWorkItem_Internal_Static_Boolean_IThreadPoolWorkItem_0;

		// Token: 0x04001F3B RID: 7995
		private static readonly IntPtr NativeMethodInfoPtr_RequestWorkerThread_Internal_Static_Boolean_0;

		// Token: 0x04001F3C RID: 7996
		private static readonly IntPtr NativeMethodInfoPtr_EnsureVMInitialized_Private_Static_Void_0;

		// Token: 0x04001F3D RID: 7997
		private static readonly IntPtr NativeMethodInfoPtr_NotifyWorkItemComplete_Internal_Static_Boolean_0;

		// Token: 0x04001F3E RID: 7998
		private static readonly IntPtr NativeMethodInfoPtr_ReportThreadStatus_Internal_Static_Void_Boolean_0;

		// Token: 0x04001F3F RID: 7999
		private static readonly IntPtr NativeMethodInfoPtr_NotifyWorkItemProgress_Internal_Static_Void_0;

		// Token: 0x04001F40 RID: 8000
		private static readonly IntPtr NativeMethodInfoPtr_NotifyWorkItemProgressNative_Internal_Static_Void_0;

		// Token: 0x04001F41 RID: 8001
		private static readonly IntPtr NativeMethodInfoPtr_NotifyWorkItemQueued_Internal_Static_Void_0;

		// Token: 0x04001F42 RID: 8002
		private static readonly IntPtr NativeMethodInfoPtr_InitializeVMTp_Private_Static_Void_byref_Boolean_0;

		// Token: 0x04001F43 RID: 8003
		private static readonly IntPtr NativeMethodInfoPtr_get_IsThreadPoolThread_Internal_Static_get_Boolean_0;

		// Token: 0x020002A3 RID: 675
		[ObfuscatedName("System.Threading.ThreadPool/<>c__DisplayClass17_0`1")]
		public sealed class __c__DisplayClass17_0<TState> : Object
		{
			// Token: 0x060020FE RID: 8446 RVA: 0x000C068C File Offset: 0x000BE88C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass17_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPool.__c__DisplayClass17_0<TState>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.__c__DisplayClass17_0<TState>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060020FF RID: 8447 RVA: 0x000C06D8 File Offset: 0x000BE8D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _QueueUserWorkItem_b__0(Object x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPool.__c__DisplayClass17_0<TState>.NativeMethodInfoPtr__QueueUserWorkItem_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002100 RID: 8448 RVA: 0x000C0734 File Offset: 0x000BE934
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass17_0()
			{
				Il2CppClassPointerStore<ThreadPool.__c__DisplayClass17_0<TState>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ThreadPool>.NativeClassPtr, "<>c__DisplayClass17_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TState>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThreadPool.__c__DisplayClass17_0<TState>>.NativeClassPtr);
				ThreadPool.__c__DisplayClass17_0<TState>.NativeFieldInfoPtr_callBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPool.__c__DisplayClass17_0<TState>>.NativeClassPtr, "callBack");
				ThreadPool.__c__DisplayClass17_0<TState>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool.__c__DisplayClass17_0<TState>>.NativeClassPtr, 100668254);
				ThreadPool.__c__DisplayClass17_0<TState>.NativeMethodInfoPtr__QueueUserWorkItem_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPool.__c__DisplayClass17_0<TState>>.NativeClassPtr, 100668255);
			}

			// Token: 0x06002101 RID: 8449 RVA: 0x0000215C File Offset: 0x0000035C
			public __c__DisplayClass17_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000645 RID: 1605
			// (get) Token: 0x06002102 RID: 8450 RVA: 0x000C07D8 File Offset: 0x000BE9D8
			// (set) Token: 0x06002103 RID: 8451 RVA: 0x000C080C File Offset: 0x000BEA0C
			public unsafe Action<TState> callBack
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPool.__c__DisplayClass17_0<TState>.NativeFieldInfoPtr_callBack);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TState>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPool.__c__DisplayClass17_0<TState>.NativeFieldInfoPtr_callBack), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001F44 RID: 8004
			private static readonly IntPtr NativeFieldInfoPtr_callBack;

			// Token: 0x04001F45 RID: 8005
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001F46 RID: 8006
			private static readonly IntPtr NativeMethodInfoPtr__QueueUserWorkItem_b__0_Internal_Void_Object_0;
		}

		// Token: 0x020002A4 RID: 676
		private sealed class MethodInfoStoreGeneric_QueueUserWorkItem_Public_Static_Boolean_Action_1_TState_TState_Boolean_0<TState>
		{
			// Token: 0x04001F47 RID: 8007
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ThreadPool.NativeMethodInfoPtr_QueueUserWorkItem_Public_Static_Boolean_Action_1_TState_TState_Boolean_0, Il2CppClassPointerStore<ThreadPool>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TState>.NativeClassPtr)) }))));
		}
	}
}
