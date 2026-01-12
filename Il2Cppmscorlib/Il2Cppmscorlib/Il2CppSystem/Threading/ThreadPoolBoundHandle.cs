using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000272 RID: 626
	public sealed class ThreadPoolBoundHandle : Object
	{
		// Token: 0x06001E54 RID: 7764 RVA: 0x000B3C74 File Offset: 0x000B1E74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 543128, RefRangeEnd = 543131, XrefRangeStart = 543128, XrefRangeEnd = 543131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThreadPoolBoundHandle(SafeHandle handle, SafeThreadPoolIOHandle threadPoolHandle)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(threadPoolHandle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr__ctor_Private_Void_SafeHandle_SafeThreadPoolIOHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001E55 RID: 7765 RVA: 0x000B3CF0 File Offset: 0x000B1EF0
		public unsafe SafeHandle Handle
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_get_Handle_Public_get_SafeHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x000B3D48 File Offset: 0x000B1F48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290334, RefRangeEnd = 1290336, XrefRangeStart = 1290315, XrefRangeEnd = 1290334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ThreadPoolBoundHandle BindHandle(SafeHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_BindHandle_Public_Static_ThreadPoolBoundHandle_SafeHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ThreadPoolBoundHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x000B3DA8 File Offset: 0x000B1FA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290349, RefRangeEnd = 1290350, XrefRangeStart = 1290336, XrefRangeEnd = 1290349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeOverlapped* AllocateNativeOverlapped(IOCompletionCallback callback, Object state, Object pinData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pinData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_AllocateNativeOverlapped_Public_ptr_NativeOverlapped_IOCompletionCallback_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeOverlapped*>(intPtr3) : null;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x000B3E48 File Offset: 0x000B2048
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290377, RefRangeEnd = 1290378, XrefRangeStart = 1290350, XrefRangeEnd = 1290377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeNativeOverlapped(NativeOverlapped* overlapped)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_FreeNativeOverlapped_Public_Void_ptr_NativeOverlapped_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E59 RID: 7769 RVA: 0x000B3EA4 File Offset: 0x000B20A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1290385, RefRangeEnd = 1290388, XrefRangeStart = 1290378, XrefRangeEnd = 1290385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetNativeOverlappedState(NativeOverlapped* overlapped)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_GetNativeOverlappedState_Public_Static_Object_ptr_NativeOverlapped_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06001E5A RID: 7770 RVA: 0x000B3F04 File Offset: 0x000B2104
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290392, RefRangeEnd = 1290394, XrefRangeStart = 1290388, XrefRangeEnd = 1290392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Win32ThreadPoolNativeOverlapped.OverlappedData GetOverlappedData(Win32ThreadPoolNativeOverlapped* overlapped, ThreadPoolBoundHandle expectedBoundHandle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(overlapped);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expectedBoundHandle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_GetOverlappedData_Private_Static_OverlappedData_ptr_Win32ThreadPoolNativeOverlapped_ThreadPoolBoundHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Win32ThreadPoolNativeOverlapped.OverlappedData>(intPtr3) : null;
		}

		// Token: 0x06001E5B RID: 7771 RVA: 0x000B3F7C File Offset: 0x000B217C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290394, XrefRangeEnd = 1290417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnNativeIOCompleted(IntPtr instance, IntPtr context, IntPtr overlappedPtr, uint ioResult, UIntPtr numberOfBytesTransferred, IntPtr ioPtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlappedPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ioResult;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberOfBytesTransferred;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ioPtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_OnNativeIOCompleted_Private_Static_Void_IntPtr_IntPtr_IntPtr_UInt32_UIntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E5C RID: 7772 RVA: 0x000B4020 File Offset: 0x000B2220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290417, XrefRangeEnd = 1290423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddRef()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_AddRef_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E5D RID: 7773 RVA: 0x000B4070 File Offset: 0x000B2270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1290429, RefRangeEnd = 1290430, XrefRangeStart = 1290423, XrefRangeEnd = 1290429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_Release_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E5E RID: 7774 RVA: 0x000B40B4 File Offset: 0x000B22B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1290440, RefRangeEnd = 1290442, XrefRangeStart = 1290430, XrefRangeEnd = 1290440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000B40F8 File Offset: 0x000B22F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290442, XrefRangeEnd = 1290457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000B413C File Offset: 0x000B233C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290457, XrefRangeEnd = 1290458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Threading_IDeferredDisposable_OnFinalRelease(bool disposed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThreadPoolBoundHandle.NativeMethodInfoPtr_System_Threading_IDeferredDisposable_OnFinalRelease_Private_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x000B4190 File Offset: 0x000B2390
		// Note: this type is marked as 'beforefieldinit'.
		static ThreadPoolBoundHandle()
		{
			Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "ThreadPoolBoundHandle");
			ThreadPoolBoundHandle.NativeFieldInfoPtr__handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, "_handle");
			ThreadPoolBoundHandle.NativeFieldInfoPtr__threadPoolHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, "_threadPoolHandle");
			ThreadPoolBoundHandle.NativeFieldInfoPtr__lifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, "_lifetime");
			ThreadPoolBoundHandle.NativeMethodInfoPtr__ctor_Private_Void_SafeHandle_SafeThreadPoolIOHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667932);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_get_Handle_Public_get_SafeHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667933);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_BindHandle_Public_Static_ThreadPoolBoundHandle_SafeHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667934);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_AllocateNativeOverlapped_Public_ptr_NativeOverlapped_IOCompletionCallback_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667935);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_FreeNativeOverlapped_Public_Void_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667936);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_GetNativeOverlappedState_Public_Static_Object_ptr_NativeOverlapped_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667937);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_GetOverlappedData_Private_Static_OverlappedData_ptr_Win32ThreadPoolNativeOverlapped_ThreadPoolBoundHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667938);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_OnNativeIOCompleted_Private_Static_Void_IntPtr_IntPtr_IntPtr_UInt32_UIntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667939);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_AddRef_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667940);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_Release_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667941);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667942);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667943);
			ThreadPoolBoundHandle.NativeMethodInfoPtr_System_Threading_IDeferredDisposable_OnFinalRelease_Private_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThreadPoolBoundHandle>.NativeClassPtr, 100667944);
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x0000215C File Offset: 0x0000035C
		public ThreadPoolBoundHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001E63 RID: 7779 RVA: 0x000B42F8 File Offset: 0x000B24F8
		// (set) Token: 0x06001E64 RID: 7780 RVA: 0x000B432C File Offset: 0x000B252C
		public unsafe SafeHandle _handle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolBoundHandle.NativeFieldInfoPtr__handle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolBoundHandle.NativeFieldInfoPtr__handle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001E65 RID: 7781 RVA: 0x000B4354 File Offset: 0x000B2554
		// (set) Token: 0x06001E66 RID: 7782 RVA: 0x000B4388 File Offset: 0x000B2588
		public unsafe SafeThreadPoolIOHandle _threadPoolHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolBoundHandle.NativeFieldInfoPtr__threadPoolHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeThreadPoolIOHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolBoundHandle.NativeFieldInfoPtr__threadPoolHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001E67 RID: 7783 RVA: 0x000B43B0 File Offset: 0x000B25B0
		// (set) Token: 0x06001E68 RID: 7784 RVA: 0x000B43E2 File Offset: 0x000B25E2
		public DeferredDisposableLifetime<ThreadPoolBoundHandle> _lifetime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolBoundHandle.NativeFieldInfoPtr__lifetime);
				return new DeferredDisposableLifetime<ThreadPoolBoundHandle>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DeferredDisposableLifetime<ThreadPoolBoundHandle>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThreadPoolBoundHandle.NativeFieldInfoPtr__lifetime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DeferredDisposableLifetime<ThreadPoolBoundHandle>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04001D70 RID: 7536
		private static readonly IntPtr NativeFieldInfoPtr__handle;

		// Token: 0x04001D71 RID: 7537
		private static readonly IntPtr NativeFieldInfoPtr__threadPoolHandle;

		// Token: 0x04001D72 RID: 7538
		private static readonly IntPtr NativeFieldInfoPtr__lifetime;

		// Token: 0x04001D73 RID: 7539
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SafeHandle_SafeThreadPoolIOHandle_0;

		// Token: 0x04001D74 RID: 7540
		private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_SafeHandle_0;

		// Token: 0x04001D75 RID: 7541
		private static readonly IntPtr NativeMethodInfoPtr_BindHandle_Public_Static_ThreadPoolBoundHandle_SafeHandle_0;

		// Token: 0x04001D76 RID: 7542
		private static readonly IntPtr NativeMethodInfoPtr_AllocateNativeOverlapped_Public_ptr_NativeOverlapped_IOCompletionCallback_Object_Object_0;

		// Token: 0x04001D77 RID: 7543
		private static readonly IntPtr NativeMethodInfoPtr_FreeNativeOverlapped_Public_Void_ptr_NativeOverlapped_0;

		// Token: 0x04001D78 RID: 7544
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeOverlappedState_Public_Static_Object_ptr_NativeOverlapped_0;

		// Token: 0x04001D79 RID: 7545
		private static readonly IntPtr NativeMethodInfoPtr_GetOverlappedData_Private_Static_OverlappedData_ptr_Win32ThreadPoolNativeOverlapped_ThreadPoolBoundHandle_0;

		// Token: 0x04001D7A RID: 7546
		private static readonly IntPtr NativeMethodInfoPtr_OnNativeIOCompleted_Private_Static_Void_IntPtr_IntPtr_IntPtr_UInt32_UIntPtr_IntPtr_0;

		// Token: 0x04001D7B RID: 7547
		private static readonly IntPtr NativeMethodInfoPtr_AddRef_Private_Boolean_0;

		// Token: 0x04001D7C RID: 7548
		private static readonly IntPtr NativeMethodInfoPtr_Release_Private_Void_0;

		// Token: 0x04001D7D RID: 7549
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001D7E RID: 7550
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x04001D7F RID: 7551
		private static readonly IntPtr NativeMethodInfoPtr_System_Threading_IDeferredDisposable_OnFinalRelease_Private_Virtual_Final_New_Void_Boolean_0;
	}
}
