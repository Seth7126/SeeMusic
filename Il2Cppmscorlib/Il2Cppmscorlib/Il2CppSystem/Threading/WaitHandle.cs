using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem.Runtime.InteropServices;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002A5 RID: 677
	public class WaitHandle : MarshalByRefObject
	{
		// Token: 0x06002105 RID: 8453 RVA: 0x000C0888 File Offset: 0x000BEA88
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1295940, RefRangeEnd = 1295945, XrefRangeStart = 1295933, XrefRangeEnd = 1295940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WaitHandle()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x000C08D4 File Offset: 0x000BEAD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295945, XrefRangeEnd = 1295951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000652 RID: 1618
		// (set) Token: 0x06002107 RID: 8455 RVA: 0x000C0918 File Offset: 0x000BEB18
		public unsafe virtual IntPtr Handle
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295951, XrefRangeEnd = 1295962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaitHandle.NativeMethodInfoPtr_set_Handle_Public_Virtual_New_set_Void_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06002108 RID: 8456 RVA: 0x000C0978 File Offset: 0x000BEB78
		// (set) Token: 0x06002109 RID: 8457 RVA: 0x000C09D0 File Offset: 0x000BEBD0
		public unsafe SafeWaitHandle SafeWaitHandle
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1295974, RefRangeEnd = 1295982, XrefRangeStart = 1295962, XrefRangeEnd = 1295974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_get_SafeWaitHandle_Public_get_SafeWaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeWaitHandle>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1295987, RefRangeEnd = 1295988, XrefRangeStart = 1295982, XrefRangeEnd = 1295987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_set_SafeWaitHandle_Public_set_Void_SafeWaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x000C0A2C File Offset: 0x000BEC2C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1295990, RefRangeEnd = 1295994, XrefRangeStart = 1295988, XrefRangeEnd = 1295990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHandleInternal(SafeWaitHandle handle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_SetHandleInternal_Internal_Void_SafeWaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x000C0A88 File Offset: 0x000BEC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1295994, XrefRangeEnd = 1296002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool WaitOne(int millisecondsTimeout, bool exitContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaitHandle.NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x000C0B08 File Offset: 0x000BED08
		[CallerCount(0)]
		public unsafe virtual bool WaitOne()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaitHandle.NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x000C0B64 File Offset: 0x000BED64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 610326, RefRangeEnd = 610327, XrefRangeStart = 610326, XrefRangeEnd = 610327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool WaitOne(int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref millisecondsTimeout;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaitHandle.NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x000C0BD4 File Offset: 0x000BEDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296002, XrefRangeEnd = 1296010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WaitOne(long timeout, bool exitContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeout;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_WaitOne_Private_Boolean_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000C0C4C File Offset: 0x000BEE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296010, XrefRangeEnd = 1296014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InternalWaitOne(SafeHandle waitableSafeHandle, long millisecondsTimeout, bool hasThreadAffinity, bool exitContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitableSafeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasThreadAffinity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_InternalWaitOne_Internal_Static_Boolean_SafeHandle_Int64_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000C0CE0 File Offset: 0x000BEEE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1296029, RefRangeEnd = 1296032, XrefRangeStart = 1296014, XrefRangeEnd = 1296029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitAny(Il2CppReferenceArray<WaitHandle> waitHandles, int millisecondsTimeout, bool exitContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitHandles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_WaitAny_Public_Static_Int32_Il2CppReferenceArray_1_WaitHandle_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x000C0D60 File Offset: 0x000BEF60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296032, XrefRangeEnd = 1296040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitAny(Il2CppReferenceArray<WaitHandle> waitHandles, TimeSpan timeout, bool exitContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitHandles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_WaitAny_Public_Static_Int32_Il2CppReferenceArray_1_WaitHandle_TimeSpan_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x000C0DE0 File Offset: 0x000BEFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296040, XrefRangeEnd = 1296046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAbandonedMutexException()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_ThrowAbandonedMutexException_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002113 RID: 8467 RVA: 0x000C0E14 File Offset: 0x000BF014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296046, XrefRangeEnd = 1296052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ThrowAbandonedMutexException(int location, WaitHandle handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref location;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_ThrowAbandonedMutexException_Private_Static_Void_Int32_WaitHandle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002114 RID: 8468 RVA: 0x000C0E74 File Offset: 0x000BF074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296052, XrefRangeEnd = 1296056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Close()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaitHandle.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002115 RID: 8469 RVA: 0x000C0EC4 File Offset: 0x000BF0C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296056, XrefRangeEnd = 1296059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool explicitDisposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref explicitDisposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WaitHandle.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002116 RID: 8470 RVA: 0x000C0F24 File Offset: 0x000BF124
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1296063, RefRangeEnd = 1296066, XrefRangeStart = 1296059, XrefRangeEnd = 1296063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002117 RID: 8471 RVA: 0x000C0F68 File Offset: 0x000BF168
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1296080, RefRangeEnd = 1296083, XrefRangeStart = 1296066, XrefRangeEnd = 1296080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitOneNative(SafeHandle waitableSafeHandle, uint millisecondsTimeout, bool hasThreadAffinity, bool exitContext)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitableSafeHandle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasThreadAffinity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_WaitOneNative_Private_Static_Int32_SafeHandle_UInt32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296108, RefRangeEnd = 1296109, XrefRangeStart = 1296083, XrefRangeEnd = 1296108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitMultiple(Il2CppReferenceArray<WaitHandle> waitHandles, int millisecondsTimeout, bool exitContext, bool WaitAll)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitHandles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exitContext;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref WaitAll;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_WaitMultiple_Private_Static_Int32_Il2CppReferenceArray_1_WaitHandle_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002119 RID: 8473 RVA: 0x000C1090 File Offset: 0x000BF290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296109, XrefRangeEnd = 1296113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Wait_internal(IntPtr* handles, int numHandles, bool waitAll, int ms)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numHandles;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref waitAll;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ms;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WaitHandle.NativeMethodInfoPtr_Wait_internal_Internal_Static_Int32_ptr_IntPtr_Int32_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600211A RID: 8474 RVA: 0x000C1124 File Offset: 0x000BF324
		// Note: this type is marked as 'beforefieldinit'.
		static WaitHandle()
		{
			Il2CppClassPointerStore<WaitHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "WaitHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr);
			WaitHandle.NativeFieldInfoPtr_WaitTimeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "WaitTimeout");
			WaitHandle.NativeFieldInfoPtr_MAX_WAITHANDLES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "MAX_WAITHANDLES");
			WaitHandle.NativeFieldInfoPtr_waitHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "waitHandle");
			WaitHandle.NativeFieldInfoPtr_safeWaitHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "safeWaitHandle");
			WaitHandle.NativeFieldInfoPtr_hasThreadAffinity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "hasThreadAffinity");
			WaitHandle.NativeFieldInfoPtr_WAIT_OBJECT_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "WAIT_OBJECT_0");
			WaitHandle.NativeFieldInfoPtr_WAIT_ABANDONED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "WAIT_ABANDONED");
			WaitHandle.NativeFieldInfoPtr_WAIT_FAILED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "WAIT_FAILED");
			WaitHandle.NativeFieldInfoPtr_ERROR_TOO_MANY_POSTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "ERROR_TOO_MANY_POSTS");
			WaitHandle.NativeFieldInfoPtr_ERROR_NOT_OWNED_BY_CALLER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "ERROR_NOT_OWNED_BY_CALLER");
			WaitHandle.NativeFieldInfoPtr_InvalidHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "InvalidHandle");
			WaitHandle.NativeFieldInfoPtr_MaxWaitHandles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, "MaxWaitHandles");
			WaitHandle.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668256);
			WaitHandle.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668257);
			WaitHandle.NativeMethodInfoPtr_set_Handle_Public_Virtual_New_set_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668258);
			WaitHandle.NativeMethodInfoPtr_get_SafeWaitHandle_Public_get_SafeWaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668259);
			WaitHandle.NativeMethodInfoPtr_set_SafeWaitHandle_Public_set_Void_SafeWaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668260);
			WaitHandle.NativeMethodInfoPtr_SetHandleInternal_Internal_Void_SafeWaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668261);
			WaitHandle.NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668262);
			WaitHandle.NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668263);
			WaitHandle.NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668264);
			WaitHandle.NativeMethodInfoPtr_WaitOne_Private_Boolean_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668265);
			WaitHandle.NativeMethodInfoPtr_InternalWaitOne_Internal_Static_Boolean_SafeHandle_Int64_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668266);
			WaitHandle.NativeMethodInfoPtr_WaitAny_Public_Static_Int32_Il2CppReferenceArray_1_WaitHandle_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668267);
			WaitHandle.NativeMethodInfoPtr_WaitAny_Public_Static_Int32_Il2CppReferenceArray_1_WaitHandle_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668268);
			WaitHandle.NativeMethodInfoPtr_ThrowAbandonedMutexException_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668269);
			WaitHandle.NativeMethodInfoPtr_ThrowAbandonedMutexException_Private_Static_Void_Int32_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668270);
			WaitHandle.NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668271);
			WaitHandle.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668272);
			WaitHandle.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668273);
			WaitHandle.NativeMethodInfoPtr_WaitOneNative_Private_Static_Int32_SafeHandle_UInt32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668274);
			WaitHandle.NativeMethodInfoPtr_WaitMultiple_Private_Static_Int32_Il2CppReferenceArray_1_WaitHandle_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668275);
			WaitHandle.NativeMethodInfoPtr_Wait_internal_Internal_Static_Int32_ptr_IntPtr_Int32_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WaitHandle>.NativeClassPtr, 100668276);
		}

		// Token: 0x0600211B RID: 8475 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public WaitHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x0600211C RID: 8476 RVA: 0x000C13E8 File Offset: 0x000BF5E8
		// (set) Token: 0x0600211D RID: 8477 RVA: 0x000C1406 File Offset: 0x000BF606
		public unsafe static int WaitTimeout
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_WaitTimeout, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_WaitTimeout, (void*)(&value));
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x0600211E RID: 8478 RVA: 0x000C1418 File Offset: 0x000BF618
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x000C1436 File Offset: 0x000BF636
		public unsafe static int MAX_WAITHANDLES
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_MAX_WAITHANDLES, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_MAX_WAITHANDLES, (void*)(&value));
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06002120 RID: 8480 RVA: 0x000C1448 File Offset: 0x000BF648
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x000C1470 File Offset: 0x000BF670
		public unsafe IntPtr waitHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitHandle.NativeFieldInfoPtr_waitHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitHandle.NativeFieldInfoPtr_waitHandle)) = value;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x000C1494 File Offset: 0x000BF694
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x000C14C8 File Offset: 0x000BF6C8
		public unsafe SafeWaitHandle safeWaitHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitHandle.NativeFieldInfoPtr_safeWaitHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeWaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitHandle.NativeFieldInfoPtr_safeWaitHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06002124 RID: 8484 RVA: 0x000C14F0 File Offset: 0x000BF6F0
		// (set) Token: 0x06002125 RID: 8485 RVA: 0x000C1518 File Offset: 0x000BF718
		public unsafe bool hasThreadAffinity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitHandle.NativeFieldInfoPtr_hasThreadAffinity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WaitHandle.NativeFieldInfoPtr_hasThreadAffinity)) = value;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06002126 RID: 8486 RVA: 0x000C153C File Offset: 0x000BF73C
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x000C155A File Offset: 0x000BF75A
		public unsafe static int WAIT_OBJECT_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_WAIT_OBJECT_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_WAIT_OBJECT_0, (void*)(&value));
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06002128 RID: 8488 RVA: 0x000C156C File Offset: 0x000BF76C
		// (set) Token: 0x06002129 RID: 8489 RVA: 0x000C158A File Offset: 0x000BF78A
		public unsafe static int WAIT_ABANDONED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_WAIT_ABANDONED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_WAIT_ABANDONED, (void*)(&value));
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x000C159C File Offset: 0x000BF79C
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x000C15BA File Offset: 0x000BF7BA
		public unsafe static int WAIT_FAILED
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_WAIT_FAILED, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_WAIT_FAILED, (void*)(&value));
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x000C15CC File Offset: 0x000BF7CC
		// (set) Token: 0x0600212D RID: 8493 RVA: 0x000C15EA File Offset: 0x000BF7EA
		public unsafe static int ERROR_TOO_MANY_POSTS
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_ERROR_TOO_MANY_POSTS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_ERROR_TOO_MANY_POSTS, (void*)(&value));
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600212E RID: 8494 RVA: 0x000C15FC File Offset: 0x000BF7FC
		// (set) Token: 0x0600212F RID: 8495 RVA: 0x000C161A File Offset: 0x000BF81A
		public unsafe static int ERROR_NOT_OWNED_BY_CALLER
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_ERROR_NOT_OWNED_BY_CALLER, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_ERROR_NOT_OWNED_BY_CALLER, (void*)(&value));
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002130 RID: 8496 RVA: 0x000C162C File Offset: 0x000BF82C
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x000C164A File Offset: 0x000BF84A
		public unsafe static IntPtr InvalidHandle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_InvalidHandle, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_InvalidHandle, (void*)(&value));
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002132 RID: 8498 RVA: 0x000C165C File Offset: 0x000BF85C
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x000C167A File Offset: 0x000BF87A
		public unsafe static int MaxWaitHandles
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WaitHandle.NativeFieldInfoPtr_MaxWaitHandles, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WaitHandle.NativeFieldInfoPtr_MaxWaitHandles, (void*)(&value));
			}
		}

		// Token: 0x04001F48 RID: 8008
		private static readonly IntPtr NativeFieldInfoPtr_WaitTimeout;

		// Token: 0x04001F49 RID: 8009
		private static readonly IntPtr NativeFieldInfoPtr_MAX_WAITHANDLES;

		// Token: 0x04001F4A RID: 8010
		private static readonly IntPtr NativeFieldInfoPtr_waitHandle;

		// Token: 0x04001F4B RID: 8011
		private static readonly IntPtr NativeFieldInfoPtr_safeWaitHandle;

		// Token: 0x04001F4C RID: 8012
		private static readonly IntPtr NativeFieldInfoPtr_hasThreadAffinity;

		// Token: 0x04001F4D RID: 8013
		private static readonly IntPtr NativeFieldInfoPtr_WAIT_OBJECT_0;

		// Token: 0x04001F4E RID: 8014
		private static readonly IntPtr NativeFieldInfoPtr_WAIT_ABANDONED;

		// Token: 0x04001F4F RID: 8015
		private static readonly IntPtr NativeFieldInfoPtr_WAIT_FAILED;

		// Token: 0x04001F50 RID: 8016
		private static readonly IntPtr NativeFieldInfoPtr_ERROR_TOO_MANY_POSTS;

		// Token: 0x04001F51 RID: 8017
		private static readonly IntPtr NativeFieldInfoPtr_ERROR_NOT_OWNED_BY_CALLER;

		// Token: 0x04001F52 RID: 8018
		private static readonly IntPtr NativeFieldInfoPtr_InvalidHandle;

		// Token: 0x04001F53 RID: 8019
		private static readonly IntPtr NativeFieldInfoPtr_MaxWaitHandles;

		// Token: 0x04001F54 RID: 8020
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04001F55 RID: 8021
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

		// Token: 0x04001F56 RID: 8022
		private static readonly IntPtr NativeMethodInfoPtr_set_Handle_Public_Virtual_New_set_Void_IntPtr_0;

		// Token: 0x04001F57 RID: 8023
		private static readonly IntPtr NativeMethodInfoPtr_get_SafeWaitHandle_Public_get_SafeWaitHandle_0;

		// Token: 0x04001F58 RID: 8024
		private static readonly IntPtr NativeMethodInfoPtr_set_SafeWaitHandle_Public_set_Void_SafeWaitHandle_0;

		// Token: 0x04001F59 RID: 8025
		private static readonly IntPtr NativeMethodInfoPtr_SetHandleInternal_Internal_Void_SafeWaitHandle_0;

		// Token: 0x04001F5A RID: 8026
		private static readonly IntPtr NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_Int32_Boolean_0;

		// Token: 0x04001F5B RID: 8027
		private static readonly IntPtr NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_0;

		// Token: 0x04001F5C RID: 8028
		private static readonly IntPtr NativeMethodInfoPtr_WaitOne_Public_Virtual_New_Boolean_Int32_0;

		// Token: 0x04001F5D RID: 8029
		private static readonly IntPtr NativeMethodInfoPtr_WaitOne_Private_Boolean_Int64_Boolean_0;

		// Token: 0x04001F5E RID: 8030
		private static readonly IntPtr NativeMethodInfoPtr_InternalWaitOne_Internal_Static_Boolean_SafeHandle_Int64_Boolean_Boolean_0;

		// Token: 0x04001F5F RID: 8031
		private static readonly IntPtr NativeMethodInfoPtr_WaitAny_Public_Static_Int32_Il2CppReferenceArray_1_WaitHandle_Int32_Boolean_0;

		// Token: 0x04001F60 RID: 8032
		private static readonly IntPtr NativeMethodInfoPtr_WaitAny_Public_Static_Int32_Il2CppReferenceArray_1_WaitHandle_TimeSpan_Boolean_0;

		// Token: 0x04001F61 RID: 8033
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAbandonedMutexException_Private_Static_Void_0;

		// Token: 0x04001F62 RID: 8034
		private static readonly IntPtr NativeMethodInfoPtr_ThrowAbandonedMutexException_Private_Static_Void_Int32_WaitHandle_0;

		// Token: 0x04001F63 RID: 8035
		private static readonly IntPtr NativeMethodInfoPtr_Close_Public_Virtual_New_Void_0;

		// Token: 0x04001F64 RID: 8036
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x04001F65 RID: 8037
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001F66 RID: 8038
		private static readonly IntPtr NativeMethodInfoPtr_WaitOneNative_Private_Static_Int32_SafeHandle_UInt32_Boolean_Boolean_0;

		// Token: 0x04001F67 RID: 8039
		private static readonly IntPtr NativeMethodInfoPtr_WaitMultiple_Private_Static_Int32_Il2CppReferenceArray_1_WaitHandle_Int32_Boolean_Boolean_0;

		// Token: 0x04001F68 RID: 8040
		private static readonly IntPtr NativeMethodInfoPtr_Wait_internal_Internal_Static_Int32_ptr_IntPtr_Int32_Boolean_Int32_0;
	}
}
