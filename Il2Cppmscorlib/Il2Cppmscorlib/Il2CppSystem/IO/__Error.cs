using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x0200079A RID: 1946
	public static class __Error : Object
	{
		// Token: 0x060060F8 RID: 24824 RVA: 0x0020FE20 File Offset: 0x0020E020
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1372989, RefRangeEnd = 1372992, XrefRangeStart = 1372981, XrefRangeEnd = 1372989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndOfFile()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Error.NativeMethodInfoPtr_EndOfFile_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060F9 RID: 24825 RVA: 0x0020FE54 File Offset: 0x0020E054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1373000, RefRangeEnd = 1373002, XrefRangeStart = 1372992, XrefRangeEnd = 1373000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FileNotOpen()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Error.NativeMethodInfoPtr_FileNotOpen_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060FA RID: 24826 RVA: 0x0020FE88 File Offset: 0x0020E088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1373002, XrefRangeEnd = 1373010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReaderClosed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Error.NativeMethodInfoPtr_ReaderClosed_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060FB RID: 24827 RVA: 0x0020FEBC File Offset: 0x0020E0BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1373026, RefRangeEnd = 1373028, XrefRangeStart = 1373010, XrefRangeEnd = 1373026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDisplayablePath(string path, bool isInvalidPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInvalidPath;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Error.NativeMethodInfoPtr_GetDisplayablePath_Internal_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060060FC RID: 24828 RVA: 0x0020FF24 File Offset: 0x0020E124
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1373188, RefRangeEnd = 1373192, XrefRangeStart = 1373028, XrefRangeEnd = 1373188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WinIOError(int errorCode, string maybeFullPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(maybeFullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Error.NativeMethodInfoPtr_WinIOError_Internal_Static_Void_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060FD RID: 24829 RVA: 0x0020FF84 File Offset: 0x0020E184
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1373200, RefRangeEnd = 1373202, XrefRangeStart = 1373192, XrefRangeEnd = 1373200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriterClosed()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Error.NativeMethodInfoPtr_WriterClosed_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060FE RID: 24830 RVA: 0x0020FFB8 File Offset: 0x0020E1B8
		// Note: this type is marked as 'beforefieldinit'.
		static __Error()
		{
			Il2CppClassPointerStore<__Error>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "__Error");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__Error>.NativeClassPtr);
			__Error.NativeMethodInfoPtr_EndOfFile_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Error>.NativeClassPtr, 100676300);
			__Error.NativeMethodInfoPtr_FileNotOpen_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Error>.NativeClassPtr, 100676301);
			__Error.NativeMethodInfoPtr_ReaderClosed_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Error>.NativeClassPtr, 100676302);
			__Error.NativeMethodInfoPtr_GetDisplayablePath_Internal_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Error>.NativeClassPtr, 100676303);
			__Error.NativeMethodInfoPtr_WinIOError_Internal_Static_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Error>.NativeClassPtr, 100676304);
			__Error.NativeMethodInfoPtr_WriterClosed_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Error>.NativeClassPtr, 100676305);
		}

		// Token: 0x060060FF RID: 24831 RVA: 0x0000215C File Offset: 0x0000035C
		public __Error(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04005095 RID: 20629
		private static readonly IntPtr NativeMethodInfoPtr_EndOfFile_Internal_Static_Void_0;

		// Token: 0x04005096 RID: 20630
		private static readonly IntPtr NativeMethodInfoPtr_FileNotOpen_Internal_Static_Void_0;

		// Token: 0x04005097 RID: 20631
		private static readonly IntPtr NativeMethodInfoPtr_ReaderClosed_Internal_Static_Void_0;

		// Token: 0x04005098 RID: 20632
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplayablePath_Internal_Static_String_String_Boolean_0;

		// Token: 0x04005099 RID: 20633
		private static readonly IntPtr NativeMethodInfoPtr_WinIOError_Internal_Static_Void_Int32_String_0;

		// Token: 0x0400509A RID: 20634
		private static readonly IntPtr NativeMethodInfoPtr_WriterClosed_Internal_Static_Void_0;
	}
}
