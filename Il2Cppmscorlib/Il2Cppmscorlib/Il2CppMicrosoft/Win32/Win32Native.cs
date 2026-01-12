using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.Win32
{
	// Token: 0x02000084 RID: 132
	public static class Win32Native : Object
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x0001DB14 File Offset: 0x0001BD14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1192686, RefRangeEnd = 1192689, XrefRangeStart = 1192682, XrefRangeEnd = 1192686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(int hr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Native.NativeMethodInfoPtr_GetMessage_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001DB64 File Offset: 0x0001BD64
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1192689, RefRangeEnd = 1192695, XrefRangeStart = 1192689, XrefRangeEnd = 1192689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MakeHRFromErrorCode(int errorCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Win32Native.NativeMethodInfoPtr_MakeHRFromErrorCode_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001DBB8 File Offset: 0x0001BDB8
		// Note: this type is marked as 'beforefieldinit'.
		static Win32Native()
		{
			Il2CppClassPointerStore<Win32Native>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Microsoft.Win32", "Win32Native");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Win32Native>.NativeClassPtr);
			Win32Native.NativeMethodInfoPtr_GetMessage_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Native>.NativeClassPtr, 100663905);
			Win32Native.NativeMethodInfoPtr_MakeHRFromErrorCode_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Win32Native>.NativeClassPtr, 100663906);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0000215C File Offset: 0x0000035C
		public Win32Native(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Public_Static_String_Int32_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_MakeHRFromErrorCode_Public_Static_Int32_Int32_0;
	}
}
