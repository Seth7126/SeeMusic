using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem
{
	// Token: 0x020000D3 RID: 211
	public class IOSelectorJob : Object
	{
		// Token: 0x0600090D RID: 2317 RVA: 0x0002FB34 File Offset: 0x0002DD34
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 559057, RefRangeEnd = 559062, XrefRangeStart = 559057, XrefRangeEnd = 559062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IOSelectorJob(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOSelectorJob.NativeMethodInfoPtr__ctor_Public_Void_IOOperation_IOAsyncCallback_IOAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002FBC4 File Offset: 0x0002DDC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 570239, XrefRangeEnd = 570240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Threading_IThreadPoolWorkItem_ExecuteWorkItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOSelectorJob.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x0002FC08 File Offset: 0x0002DE08
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Threading_IThreadPoolWorkItem_MarkAborted(ThreadAbortException tae)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tae);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOSelectorJob.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_MarkAborted_Private_Virtual_Final_New_Void_ThreadAbortException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x0002FC64 File Offset: 0x0002DE64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 570241, RefRangeEnd = 570242, XrefRangeStart = 570240, XrefRangeEnd = 570241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkDisposed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IOSelectorJob.NativeMethodInfoPtr_MarkDisposed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002FCA8 File Offset: 0x0002DEA8
		// Note: this type is marked as 'beforefieldinit'.
		static IOSelectorJob()
		{
			Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System", "IOSelectorJob");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr);
			IOSelectorJob.NativeFieldInfoPtr_operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, "operation");
			IOSelectorJob.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, "callback");
			IOSelectorJob.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, "state");
			IOSelectorJob.NativeMethodInfoPtr__ctor_Public_Void_IOOperation_IOAsyncCallback_IOAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, 100664401);
			IOSelectorJob.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, 100664402);
			IOSelectorJob.NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_MarkAborted_Private_Virtual_Final_New_Void_ThreadAbortException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, 100664403);
			IOSelectorJob.NativeMethodInfoPtr_MarkDisposed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IOSelectorJob>.NativeClassPtr, 100664404);
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0000257C File Offset: 0x0000077C
		public IOSelectorJob(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0002FD64 File Offset: 0x0002DF64
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0002FD8C File Offset: 0x0002DF8C
		public unsafe IOOperation operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IOSelectorJob.NativeFieldInfoPtr_operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IOSelectorJob.NativeFieldInfoPtr_operation)) = value;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0002FDB0 File Offset: 0x0002DFB0
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0002FDE4 File Offset: 0x0002DFE4
		public unsafe IOAsyncCallback callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IOSelectorJob.NativeFieldInfoPtr_callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IOSelectorJob.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0002FE0C File Offset: 0x0002E00C
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0002FE40 File Offset: 0x0002E040
		public unsafe IOAsyncResult state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IOSelectorJob.NativeFieldInfoPtr_state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOAsyncResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IOSelectorJob.NativeFieldInfoPtr_state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeFieldInfoPtr_operation;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeFieldInfoPtr_callback;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeFieldInfoPtr_state;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IOOperation_IOAsyncCallback_IOAsyncResult_0;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_ExecuteWorkItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IThreadPoolWorkItem_MarkAborted_Private_Virtual_Final_New_Void_ThreadAbortException_0;

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeMethodInfoPtr_MarkDisposed_Public_Void_0;
	}
}
