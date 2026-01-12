using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x0200077C RID: 1916
	public static class Win32Marshal : Object
	{
		// Token: 0x06005EA2 RID: 24226 RVA: 0x002032E4 File Offset: 0x002014E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369185, XrefRangeEnd = 1369190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetExceptionForLastWin32Error(string path = "")
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Marshal.NativeMethodInfoPtr_GetExceptionForLastWin32Error_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06005EA3 RID: 24227 RVA: 0x00203344 File Offset: 0x00201544
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1369218, RefRangeEnd = 1369223, XrefRangeStart = 1369190, XrefRangeEnd = 1369218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception GetExceptionForWin32Error(int errorCode, string path = "")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Marshal.NativeMethodInfoPtr_GetExceptionForWin32Error_Internal_Static_Exception_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x06005EA4 RID: 24228 RVA: 0x002033B8 File Offset: 0x002015B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369223, RefRangeEnd = 1369224, XrefRangeStart = 1369223, XrefRangeEnd = 1369223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MakeHRFromErrorCode(int errorCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Marshal.NativeMethodInfoPtr_MakeHRFromErrorCode_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005EA5 RID: 24229 RVA: 0x0020340C File Offset: 0x0020160C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369224, RefRangeEnd = 1369225, XrefRangeStart = 1369224, XrefRangeEnd = 1369224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int TryMakeWin32ErrorCodeFromHR(int hr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Marshal.NativeMethodInfoPtr_TryMakeWin32ErrorCodeFromHR_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005EA6 RID: 24230 RVA: 0x00203460 File Offset: 0x00201660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369225, XrefRangeEnd = 1369226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(int errorCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Marshal.NativeMethodInfoPtr_GetMessage_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005EA7 RID: 24231 RVA: 0x002034B0 File Offset: 0x002016B0
		// Note: this type is marked as 'beforefieldinit'.
		static Win32Marshal()
		{
			Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "Win32Marshal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr);
			Win32Marshal.NativeMethodInfoPtr_GetExceptionForLastWin32Error_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr, 100675991);
			Win32Marshal.NativeMethodInfoPtr_GetExceptionForWin32Error_Internal_Static_Exception_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr, 100675992);
			Win32Marshal.NativeMethodInfoPtr_MakeHRFromErrorCode_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr, 100675993);
			Win32Marshal.NativeMethodInfoPtr_TryMakeWin32ErrorCodeFromHR_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr, 100675994);
			Win32Marshal.NativeMethodInfoPtr_GetMessage_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Marshal>.NativeClassPtr, 100675995);
		}

		// Token: 0x06005EA8 RID: 24232 RVA: 0x0000215C File Offset: 0x0000035C
		public Win32Marshal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004ED1 RID: 20177
		private static readonly IntPtr NativeMethodInfoPtr_GetExceptionForLastWin32Error_Internal_Static_Exception_String_0;

		// Token: 0x04004ED2 RID: 20178
		private static readonly IntPtr NativeMethodInfoPtr_GetExceptionForWin32Error_Internal_Static_Exception_Int32_String_0;

		// Token: 0x04004ED3 RID: 20179
		private static readonly IntPtr NativeMethodInfoPtr_MakeHRFromErrorCode_Internal_Static_Int32_Int32_0;

		// Token: 0x04004ED4 RID: 20180
		private static readonly IntPtr NativeMethodInfoPtr_TryMakeWin32ErrorCodeFromHR_Internal_Static_Int32_Int32_0;

		// Token: 0x04004ED5 RID: 20181
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Internal_Static_String_Int32_0;
	}
}
