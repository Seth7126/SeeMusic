using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002AB RID: 683
	public static class NativeEventCalls : Object
	{
		// Token: 0x0600215D RID: 8541 RVA: 0x000C2900 File Offset: 0x000C0B00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1296377, RefRangeEnd = 1296381, XrefRangeStart = 1296374, XrefRangeEnd = 1296377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateEvent_internal(bool manual, bool initial, string name, out int errorCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref manual;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initial;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_CreateEvent_internal_Public_Static_IntPtr_Boolean_Boolean_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600215E RID: 8542 RVA: 0x000C2994 File Offset: 0x000C0B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296381, XrefRangeEnd = 1296382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateEvent_icall(bool manual, bool initial, char* name, int name_length, out int errorCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref manual;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initial;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref name_length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_CreateEvent_icall_Private_Static_IntPtr_Boolean_Boolean_ptr_Char_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600215F RID: 8543 RVA: 0x000C2A3C File Offset: 0x000C0C3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1296387, RefRangeEnd = 1296389, XrefRangeStart = 1296382, XrefRangeEnd = 1296387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetEvent(SafeWaitHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_SetEvent_Public_Static_Boolean_SafeWaitHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002160 RID: 8544 RVA: 0x000C2A94 File Offset: 0x000C0C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296389, XrefRangeEnd = 1296390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetEvent_internal(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_SetEvent_internal_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002161 RID: 8545 RVA: 0x000C2AE8 File Offset: 0x000C0CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296395, RefRangeEnd = 1296396, XrefRangeStart = 1296390, XrefRangeEnd = 1296395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ResetEvent(SafeWaitHandle handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_ResetEvent_Public_Static_Boolean_SafeWaitHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002162 RID: 8546 RVA: 0x000C2B40 File Offset: 0x000C0D40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296396, XrefRangeEnd = 1296397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ResetEvent_internal(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_ResetEvent_internal_Private_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x000C2B94 File Offset: 0x000C0D94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296398, RefRangeEnd = 1296399, XrefRangeStart = 1296397, XrefRangeEnd = 1296398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CloseEvent_internal(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeEventCalls.NativeMethodInfoPtr_CloseEvent_internal_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x000C2BDC File Offset: 0x000C0DDC
		// Note: this type is marked as 'beforefieldinit'.
		static NativeEventCalls()
		{
			Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "NativeEventCalls");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr);
			NativeEventCalls.NativeMethodInfoPtr_CreateEvent_internal_Public_Static_IntPtr_Boolean_Boolean_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668307);
			NativeEventCalls.NativeMethodInfoPtr_CreateEvent_icall_Private_Static_IntPtr_Boolean_Boolean_ptr_Char_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668308);
			NativeEventCalls.NativeMethodInfoPtr_SetEvent_Public_Static_Boolean_SafeWaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668309);
			NativeEventCalls.NativeMethodInfoPtr_SetEvent_internal_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668310);
			NativeEventCalls.NativeMethodInfoPtr_ResetEvent_Public_Static_Boolean_SafeWaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668311);
			NativeEventCalls.NativeMethodInfoPtr_ResetEvent_internal_Private_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668312);
			NativeEventCalls.NativeMethodInfoPtr_CloseEvent_internal_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeEventCalls>.NativeClassPtr, 100668313);
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x0000215C File Offset: 0x0000035C
		public NativeEventCalls(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001F8A RID: 8074
		private static readonly IntPtr NativeMethodInfoPtr_CreateEvent_internal_Public_Static_IntPtr_Boolean_Boolean_String_byref_Int32_0;

		// Token: 0x04001F8B RID: 8075
		private static readonly IntPtr NativeMethodInfoPtr_CreateEvent_icall_Private_Static_IntPtr_Boolean_Boolean_ptr_Char_Int32_byref_Int32_0;

		// Token: 0x04001F8C RID: 8076
		private static readonly IntPtr NativeMethodInfoPtr_SetEvent_Public_Static_Boolean_SafeWaitHandle_0;

		// Token: 0x04001F8D RID: 8077
		private static readonly IntPtr NativeMethodInfoPtr_SetEvent_internal_Private_Static_Boolean_IntPtr_0;

		// Token: 0x04001F8E RID: 8078
		private static readonly IntPtr NativeMethodInfoPtr_ResetEvent_Public_Static_Boolean_SafeWaitHandle_0;

		// Token: 0x04001F8F RID: 8079
		private static readonly IntPtr NativeMethodInfoPtr_ResetEvent_internal_Private_Static_Boolean_IntPtr_0;

		// Token: 0x04001F90 RID: 8080
		private static readonly IntPtr NativeMethodInfoPtr_CloseEvent_internal_Public_Static_Void_IntPtr_0;
	}
}
