using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000278 RID: 632
	public class SemaphoreSlim : Object
	{
		// Token: 0x06001EAB RID: 7851 RVA: 0x000B5444 File Offset: 0x000B3644
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1290750, RefRangeEnd = 1290757, XrefRangeStart = 1290743, XrefRangeEnd = 1290750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SemaphoreSlim(int initialCount, int maxCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initialCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000B54B4 File Offset: 0x000B36B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290785, RefRangeEnd = 1290787, XrefRangeStart = 1290757, XrefRangeEnd = 1290785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Wait()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_Wait_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x000B54F8 File Offset: 0x000B36F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290800, RefRangeEnd = 1290801, XrefRangeStart = 1290787, XrefRangeEnd = 1290800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Wait(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000B5578 File Offset: 0x000B3778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290801, XrefRangeEnd = 1290812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitUntilCountOrTimeout(int millisecondsTimeout, uint startTime, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_WaitUntilCountOrTimeout_Private_Boolean_Int32_UInt32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000B560C File Offset: 0x000B380C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1290813, RefRangeEnd = 1290823, XrefRangeStart = 1290812, XrefRangeEnd = 1290813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task WaitAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_WaitAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x000B5664 File Offset: 0x000B3864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290835, RefRangeEnd = 1290836, XrefRangeStart = 1290823, XrefRangeEnd = 1290835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<bool> WaitAsync(int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_WaitAsync_Public_Task_1_Boolean_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000B56EC File Offset: 0x000B38EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290836, XrefRangeEnd = 1290846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SemaphoreSlim.TaskNode CreateAndAddAsyncWaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_CreateAndAddAsyncWaiter_Private_TaskNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim.TaskNode>(intPtr3) : null;
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000B5744 File Offset: 0x000B3944
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290853, RefRangeEnd = 1290855, XrefRangeStart = 1290846, XrefRangeEnd = 1290853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveAsyncWaiter(SemaphoreSlim.TaskNode task)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_RemoveAsyncWaiter_Private_Boolean_TaskNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x000B57AC File Offset: 0x000B39AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290855, XrefRangeEnd = 1290871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<bool> WaitUntilCountOrTimeoutAsync(SemaphoreSlim.TaskNode asyncWaiter, int millisecondsTimeout, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asyncWaiter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_WaitUntilCountOrTimeoutAsync_Private_Task_1_Boolean_TaskNode_Int32_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr3) : null;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000B584C File Offset: 0x000B3A4C
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 1290872, RefRangeEnd = 1290912, XrefRangeStart = 1290871, XrefRangeEnd = 1290872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_Release_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000B589C File Offset: 0x000B3A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290932, RefRangeEnd = 1290933, XrefRangeStart = 1290912, XrefRangeEnd = 1290932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Release(int releaseCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref releaseCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_Release_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000B5900 File Offset: 0x000B3B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290933, XrefRangeEnd = 1290934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QueueWaiterTask(SemaphoreSlim.TaskNode waiterTask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waiterTask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_QueueWaiterTask_Private_Static_Void_TaskNode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000B594C File Offset: 0x000B3B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290934, XrefRangeEnd = 1290938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000B5990 File Offset: 0x000B3B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290938, XrefRangeEnd = 1290945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SemaphoreSlim.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000B59F0 File Offset: 0x000B3BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290945, XrefRangeEnd = 1290952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CancellationTokenCanceledEventHandler(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_CancellationTokenCanceledEventHandler_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000B5A3C File Offset: 0x000B3C3C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1290952, RefRangeEnd = 1290955, XrefRangeStart = 1290952, XrefRangeEnd = 1290952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckDispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_CheckDispose_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000B5A80 File Offset: 0x000B3C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290955, XrefRangeEnd = 1290956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetResourceString(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.NativeMethodInfoPtr_GetResourceString_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000B5AD4 File Offset: 0x000B3CD4
		// Note: this type is marked as 'beforefieldinit'.
		static SemaphoreSlim()
		{
			Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SemaphoreSlim");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr);
			SemaphoreSlim.NativeFieldInfoPtr_m_currentCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_currentCount");
			SemaphoreSlim.NativeFieldInfoPtr_m_maxCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_maxCount");
			SemaphoreSlim.NativeFieldInfoPtr_m_waitCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_waitCount");
			SemaphoreSlim.NativeFieldInfoPtr_m_lockObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_lockObj");
			SemaphoreSlim.NativeFieldInfoPtr_m_waitHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_waitHandle");
			SemaphoreSlim.NativeFieldInfoPtr_m_asyncHead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_asyncHead");
			SemaphoreSlim.NativeFieldInfoPtr_m_asyncTail = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "m_asyncTail");
			SemaphoreSlim.NativeFieldInfoPtr_s_trueTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "s_trueTask");
			SemaphoreSlim.NativeFieldInfoPtr_s_falseTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "s_falseTask");
			SemaphoreSlim.NativeFieldInfoPtr_NO_MAXIMUM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "NO_MAXIMUM");
			SemaphoreSlim.NativeFieldInfoPtr_s_cancellationTokenCanceledEventHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "s_cancellationTokenCanceledEventHandler");
			SemaphoreSlim.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667965);
			SemaphoreSlim.NativeMethodInfoPtr_Wait_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667966);
			SemaphoreSlim.NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667967);
			SemaphoreSlim.NativeMethodInfoPtr_WaitUntilCountOrTimeout_Private_Boolean_Int32_UInt32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667968);
			SemaphoreSlim.NativeMethodInfoPtr_WaitAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667969);
			SemaphoreSlim.NativeMethodInfoPtr_WaitAsync_Public_Task_1_Boolean_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667970);
			SemaphoreSlim.NativeMethodInfoPtr_CreateAndAddAsyncWaiter_Private_TaskNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667971);
			SemaphoreSlim.NativeMethodInfoPtr_RemoveAsyncWaiter_Private_Boolean_TaskNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667972);
			SemaphoreSlim.NativeMethodInfoPtr_WaitUntilCountOrTimeoutAsync_Private_Task_1_Boolean_TaskNode_Int32_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667973);
			SemaphoreSlim.NativeMethodInfoPtr_Release_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667974);
			SemaphoreSlim.NativeMethodInfoPtr_Release_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667975);
			SemaphoreSlim.NativeMethodInfoPtr_QueueWaiterTask_Private_Static_Void_TaskNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667976);
			SemaphoreSlim.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667977);
			SemaphoreSlim.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667978);
			SemaphoreSlim.NativeMethodInfoPtr_CancellationTokenCanceledEventHandler_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667979);
			SemaphoreSlim.NativeMethodInfoPtr_CheckDispose_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667980);
			SemaphoreSlim.NativeMethodInfoPtr_GetResourceString_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, 100667981);
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x0000215C File Offset: 0x0000035C
		public SemaphoreSlim(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001EBE RID: 7870 RVA: 0x000B5D34 File Offset: 0x000B3F34
		// (set) Token: 0x06001EBF RID: 7871 RVA: 0x000B5D5C File Offset: 0x000B3F5C
		public unsafe int m_currentCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_currentCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_currentCount)) = value;
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x000B5D80 File Offset: 0x000B3F80
		// (set) Token: 0x06001EC1 RID: 7873 RVA: 0x000B5DA8 File Offset: 0x000B3FA8
		public unsafe int m_maxCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_maxCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_maxCount)) = value;
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001EC2 RID: 7874 RVA: 0x000B5DCC File Offset: 0x000B3FCC
		// (set) Token: 0x06001EC3 RID: 7875 RVA: 0x000B5DF4 File Offset: 0x000B3FF4
		public unsafe int m_waitCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_waitCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_waitCount)) = value;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000B5E18 File Offset: 0x000B4018
		// (set) Token: 0x06001EC5 RID: 7877 RVA: 0x000B5E4C File Offset: 0x000B404C
		public unsafe Object m_lockObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_lockObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_lockObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001EC6 RID: 7878 RVA: 0x000B5E74 File Offset: 0x000B4074
		// (set) Token: 0x06001EC7 RID: 7879 RVA: 0x000B5EA8 File Offset: 0x000B40A8
		public unsafe ManualResetEvent m_waitHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_waitHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_waitHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001EC8 RID: 7880 RVA: 0x000B5ED0 File Offset: 0x000B40D0
		// (set) Token: 0x06001EC9 RID: 7881 RVA: 0x000B5F04 File Offset: 0x000B4104
		public unsafe SemaphoreSlim.TaskNode m_asyncHead
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_asyncHead);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim.TaskNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_asyncHead), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001ECA RID: 7882 RVA: 0x000B5F2C File Offset: 0x000B412C
		// (set) Token: 0x06001ECB RID: 7883 RVA: 0x000B5F60 File Offset: 0x000B4160
		public unsafe SemaphoreSlim.TaskNode m_asyncTail
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_asyncTail);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim.TaskNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.NativeFieldInfoPtr_m_asyncTail), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001ECC RID: 7884 RVA: 0x000B5F88 File Offset: 0x000B4188
		// (set) Token: 0x06001ECD RID: 7885 RVA: 0x000B5FB3 File Offset: 0x000B41B3
		public unsafe static Task<bool> s_trueTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SemaphoreSlim.NativeFieldInfoPtr_s_trueTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SemaphoreSlim.NativeFieldInfoPtr_s_trueTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001ECE RID: 7886 RVA: 0x000B5FC8 File Offset: 0x000B41C8
		// (set) Token: 0x06001ECF RID: 7887 RVA: 0x000B5FF3 File Offset: 0x000B41F3
		public unsafe static Task<bool> s_falseTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SemaphoreSlim.NativeFieldInfoPtr_s_falseTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SemaphoreSlim.NativeFieldInfoPtr_s_falseTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001ED0 RID: 7888 RVA: 0x000B6008 File Offset: 0x000B4208
		// (set) Token: 0x06001ED1 RID: 7889 RVA: 0x000B6026 File Offset: 0x000B4226
		public unsafe static int NO_MAXIMUM
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SemaphoreSlim.NativeFieldInfoPtr_NO_MAXIMUM, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SemaphoreSlim.NativeFieldInfoPtr_NO_MAXIMUM, (void*)(&value));
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001ED2 RID: 7890 RVA: 0x000B6038 File Offset: 0x000B4238
		// (set) Token: 0x06001ED3 RID: 7891 RVA: 0x000B6063 File Offset: 0x000B4263
		public unsafe static Action<Object> s_cancellationTokenCanceledEventHandler
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SemaphoreSlim.NativeFieldInfoPtr_s_cancellationTokenCanceledEventHandler, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SemaphoreSlim.NativeFieldInfoPtr_s_cancellationTokenCanceledEventHandler, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001DAB RID: 7595
		private static readonly IntPtr NativeFieldInfoPtr_m_currentCount;

		// Token: 0x04001DAC RID: 7596
		private static readonly IntPtr NativeFieldInfoPtr_m_maxCount;

		// Token: 0x04001DAD RID: 7597
		private static readonly IntPtr NativeFieldInfoPtr_m_waitCount;

		// Token: 0x04001DAE RID: 7598
		private static readonly IntPtr NativeFieldInfoPtr_m_lockObj;

		// Token: 0x04001DAF RID: 7599
		private static readonly IntPtr NativeFieldInfoPtr_m_waitHandle;

		// Token: 0x04001DB0 RID: 7600
		private static readonly IntPtr NativeFieldInfoPtr_m_asyncHead;

		// Token: 0x04001DB1 RID: 7601
		private static readonly IntPtr NativeFieldInfoPtr_m_asyncTail;

		// Token: 0x04001DB2 RID: 7602
		private static readonly IntPtr NativeFieldInfoPtr_s_trueTask;

		// Token: 0x04001DB3 RID: 7603
		private static readonly IntPtr NativeFieldInfoPtr_s_falseTask;

		// Token: 0x04001DB4 RID: 7604
		private static readonly IntPtr NativeFieldInfoPtr_NO_MAXIMUM;

		// Token: 0x04001DB5 RID: 7605
		private static readonly IntPtr NativeFieldInfoPtr_s_cancellationTokenCanceledEventHandler;

		// Token: 0x04001DB6 RID: 7606
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x04001DB7 RID: 7607
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Void_0;

		// Token: 0x04001DB8 RID: 7608
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Boolean_Int32_CancellationToken_0;

		// Token: 0x04001DB9 RID: 7609
		private static readonly IntPtr NativeMethodInfoPtr_WaitUntilCountOrTimeout_Private_Boolean_Int32_UInt32_CancellationToken_0;

		// Token: 0x04001DBA RID: 7610
		private static readonly IntPtr NativeMethodInfoPtr_WaitAsync_Public_Task_0;

		// Token: 0x04001DBB RID: 7611
		private static readonly IntPtr NativeMethodInfoPtr_WaitAsync_Public_Task_1_Boolean_Int32_CancellationToken_0;

		// Token: 0x04001DBC RID: 7612
		private static readonly IntPtr NativeMethodInfoPtr_CreateAndAddAsyncWaiter_Private_TaskNode_0;

		// Token: 0x04001DBD RID: 7613
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAsyncWaiter_Private_Boolean_TaskNode_0;

		// Token: 0x04001DBE RID: 7614
		private static readonly IntPtr NativeMethodInfoPtr_WaitUntilCountOrTimeoutAsync_Private_Task_1_Boolean_TaskNode_Int32_CancellationToken_0;

		// Token: 0x04001DBF RID: 7615
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Int32_0;

		// Token: 0x04001DC0 RID: 7616
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Int32_Int32_0;

		// Token: 0x04001DC1 RID: 7617
		private static readonly IntPtr NativeMethodInfoPtr_QueueWaiterTask_Private_Static_Void_TaskNode_0;

		// Token: 0x04001DC2 RID: 7618
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001DC3 RID: 7619
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001DC4 RID: 7620
		private static readonly IntPtr NativeMethodInfoPtr_CancellationTokenCanceledEventHandler_Private_Static_Void_Object_0;

		// Token: 0x04001DC5 RID: 7621
		private static readonly IntPtr NativeMethodInfoPtr_CheckDispose_Private_Void_0;

		// Token: 0x04001DC6 RID: 7622
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceString_Private_Static_String_String_0;

		// Token: 0x02000279 RID: 633
		public sealed class TaskNode : Task<bool>
		{
			// Token: 0x06001ED4 RID: 7892 RVA: 0x000B6078 File Offset: 0x000B4278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290649, XrefRangeEnd = 1290652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TaskNode()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.TaskNode.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001ED5 RID: 7893 RVA: 0x000B60C4 File Offset: 0x000B42C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290652, XrefRangeEnd = 1290655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe void System_Threading_IThreadPoolWorkItem_ExecuteWorkItem()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.TaskNode.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001ED6 RID: 7894 RVA: 0x000B6108 File Offset: 0x000B4308
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Threading_IThreadPoolWorkItem_MarkAborted(ThreadAbortException tae)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tae);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim.TaskNode.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_MarkAborted_Private_Virtual_Final_New_Void_ThreadAbortException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001ED7 RID: 7895 RVA: 0x000B6164 File Offset: 0x000B4364
			// Note: this type is marked as 'beforefieldinit'.
			static TaskNode()
			{
				Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "TaskNode");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr);
				SemaphoreSlim.TaskNode.NativeFieldInfoPtr_Prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr, "Prev");
				SemaphoreSlim.TaskNode.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr, "Next");
				SemaphoreSlim.TaskNode.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr, 100667983);
				SemaphoreSlim.TaskNode.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr, 100667984);
				SemaphoreSlim.TaskNode.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_MarkAborted_Private_Virtual_Final_New_Void_ThreadAbortException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim.TaskNode>.NativeClassPtr, 100667985);
			}

			// Token: 0x06001ED8 RID: 7896 RVA: 0x000B61F3 File Offset: 0x000B43F3
			public TaskNode(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005BF RID: 1471
			// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x000B61FC File Offset: 0x000B43FC
			// (set) Token: 0x06001EDA RID: 7898 RVA: 0x000B6230 File Offset: 0x000B4430
			public unsafe SemaphoreSlim.TaskNode Prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.TaskNode.NativeFieldInfoPtr_Prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim.TaskNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.TaskNode.NativeFieldInfoPtr_Prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005C0 RID: 1472
			// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000B6258 File Offset: 0x000B4458
			// (set) Token: 0x06001EDC RID: 7900 RVA: 0x000B628C File Offset: 0x000B448C
			public unsafe SemaphoreSlim.TaskNode Next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.TaskNode.NativeFieldInfoPtr_Next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim.TaskNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim.TaskNode.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001DC7 RID: 7623
			private static readonly IntPtr NativeFieldInfoPtr_Prev;

			// Token: 0x04001DC8 RID: 7624
			private static readonly IntPtr NativeFieldInfoPtr_Next;

			// Token: 0x04001DC9 RID: 7625
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

			// Token: 0x04001DCA RID: 7626
			private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001DCB RID: 7627
			private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_MarkAborted_Private_Virtual_Final_New_Void_ThreadAbortException_0;
		}

		// Token: 0x0200027A RID: 634
		[ObfuscatedName("System.Threading.SemaphoreSlim/<WaitUntilCountOrTimeoutAsync>d__32")]
		public sealed class _WaitUntilCountOrTimeoutAsync_d__32 : ValueType
		{
			// Token: 0x06001EDD RID: 7901 RVA: 0x000B62B4 File Offset: 0x000B44B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290655, XrefRangeEnd = 1290737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EDE RID: 7902 RVA: 0x000B62FC File Offset: 0x000B44FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290737, XrefRangeEnd = 1290743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001EDF RID: 7903 RVA: 0x000B635C File Offset: 0x000B455C
			// Note: this type is marked as 'beforefieldinit'.
			static _WaitUntilCountOrTimeoutAsync_d__32()
			{
				Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SemaphoreSlim>.NativeClassPtr, "<WaitUntilCountOrTimeoutAsync>d__32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr);
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<>1__state");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<>t__builder");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "cancellationToken");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_asyncWaiter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "asyncWaiter");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_millisecondsTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "millisecondsTimeout");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_field_Public_SemaphoreSlim_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<>4__this");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr__cts_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<cts>5__2");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<>7__wrap2");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<>u__1");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, "<>u__2");
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, 100667986);
				SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr, 100667987);
			}

			// Token: 0x06001EE0 RID: 7904 RVA: 0x00007B0B File Offset: 0x00005D0B
			public _WaitUntilCountOrTimeoutAsync_d__32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001EE1 RID: 7905 RVA: 0x000B6477 File Offset: 0x000B4677
			public _WaitUntilCountOrTimeoutAsync_d__32()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32>.NativeClassPtr))
			{
			}

			// Token: 0x170005C1 RID: 1473
			// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x000B648C File Offset: 0x000B468C
			// (set) Token: 0x06001EE3 RID: 7907 RVA: 0x000B64B4 File Offset: 0x000B46B4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170005C2 RID: 1474
			// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x000B64D8 File Offset: 0x000B46D8
			// (set) Token: 0x06001EE5 RID: 7909 RVA: 0x000B650A File Offset: 0x000B470A
			public AsyncTaskMethodBuilder<bool> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<bool>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<bool>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170005C3 RID: 1475
			// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x000B6540 File Offset: 0x000B4740
			// (set) Token: 0x06001EE7 RID: 7911 RVA: 0x000B6572 File Offset: 0x000B4772
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170005C4 RID: 1476
			// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x000B65A8 File Offset: 0x000B47A8
			// (set) Token: 0x06001EE9 RID: 7913 RVA: 0x000B65DC File Offset: 0x000B47DC
			public unsafe SemaphoreSlim.TaskNode asyncWaiter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_asyncWaiter);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim.TaskNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_asyncWaiter), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005C5 RID: 1477
			// (get) Token: 0x06001EEA RID: 7914 RVA: 0x000B6604 File Offset: 0x000B4804
			// (set) Token: 0x06001EEB RID: 7915 RVA: 0x000B662C File Offset: 0x000B482C
			public unsafe int millisecondsTimeout
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_millisecondsTimeout);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_millisecondsTimeout)) = value;
				}
			}

			// Token: 0x170005C6 RID: 1478
			// (get) Token: 0x06001EEC RID: 7916 RVA: 0x000B6650 File Offset: 0x000B4850
			// (set) Token: 0x06001EED RID: 7917 RVA: 0x000B6684 File Offset: 0x000B4884
			public unsafe SemaphoreSlim field_Public_SemaphoreSlim_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_field_Public_SemaphoreSlim_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SemaphoreSlim>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr_field_Public_SemaphoreSlim_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005C7 RID: 1479
			// (get) Token: 0x06001EEE RID: 7918 RVA: 0x000B66AC File Offset: 0x000B48AC
			// (set) Token: 0x06001EEF RID: 7919 RVA: 0x000B66E0 File Offset: 0x000B48E0
			public unsafe CancellationTokenSource _cts_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr__cts_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr__cts_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005C8 RID: 1480
			// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x000B6708 File Offset: 0x000B4908
			// (set) Token: 0x06001EF1 RID: 7921 RVA: 0x000B673C File Offset: 0x000B493C
			public unsafe Object __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005C9 RID: 1481
			// (get) Token: 0x06001EF2 RID: 7922 RVA: 0x000B6764 File Offset: 0x000B4964
			// (set) Token: 0x06001EF3 RID: 7923 RVA: 0x000B6796 File Offset: 0x000B4996
			public ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___u__1);
					return new ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable<Task>.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170005CA RID: 1482
			// (get) Token: 0x06001EF4 RID: 7924 RVA: 0x000B67CC File Offset: 0x000B49CC
			// (set) Token: 0x06001EF5 RID: 7925 RVA: 0x000B67FE File Offset: 0x000B49FE
			public ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___u__2);
					return new ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SemaphoreSlim._WaitUntilCountOrTimeoutAsync_d__32.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConfiguredTaskAwaitable<bool>.ConfiguredTaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04001DCC RID: 7628
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001DCD RID: 7629
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001DCE RID: 7630
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04001DCF RID: 7631
			private static readonly IntPtr NativeFieldInfoPtr_asyncWaiter;

			// Token: 0x04001DD0 RID: 7632
			private static readonly IntPtr NativeFieldInfoPtr_millisecondsTimeout;

			// Token: 0x04001DD1 RID: 7633
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_SemaphoreSlim_0;

			// Token: 0x04001DD2 RID: 7634
			private static readonly IntPtr NativeFieldInfoPtr__cts_5__2;

			// Token: 0x04001DD3 RID: 7635
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x04001DD4 RID: 7636
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001DD5 RID: 7637
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04001DD6 RID: 7638
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001DD7 RID: 7639
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
