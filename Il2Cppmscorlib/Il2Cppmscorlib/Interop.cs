using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32;
using Il2CppMicrosoft.Win32.SafeHandles;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Text;

// Token: 0x02000002 RID: 2
public static class Interop : Object
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1186805, RefRangeEnd = 1186807, XrefRangeStart = 1186800, XrefRangeEnd = 1186805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void GetRandomBytes(byte* buffer, int length)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NativeMethodInfoPtr_GetRandomBytes_Internal_Static_Void_ptr_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020B0 File Offset: 0x000002B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186807, XrefRangeEnd = 1186814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static IntPtr MemAlloc(UIntPtr sizeInBytes)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref sizeInBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NativeMethodInfoPtr_MemAlloc_Internal_Static_IntPtr_UIntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
	// Note: this type is marked as 'beforefieldinit'.
	static Interop()
	{
		Il2CppClassPointerStore<Interop>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "", "Interop");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop>.NativeClassPtr);
		Interop.NativeMethodInfoPtr_GetRandomBytes_Internal_Static_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop>.NativeClassPtr, 100663297);
		Interop.NativeMethodInfoPtr_MemAlloc_Internal_Static_IntPtr_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop>.NativeClassPtr, 100663298);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x0000215C File Offset: 0x0000035C
	public Interop(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeMethodInfoPtr_GetRandomBytes_Internal_Static_Void_ptr_Byte_Int32_0;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeMethodInfoPtr_MemAlloc_Internal_Static_IntPtr_UIntPtr_0;

	// Token: 0x02000003 RID: 3
	public static class Kernel32 : Object
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002168 File Offset: 0x00000368
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186357, RefRangeEnd = 1186358, XrefRangeStart = 1186348, XrefRangeEnd = 1186357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CopyFileUWP(string src, string dst, bool failIfExists)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failIfExists;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CopyFileUWP_Internal_Static_Int32_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021EC File Offset: 0x000003EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186379, RefRangeEnd = 1186381, XrefRangeStart = 1186358, XrefRangeEnd = 1186379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CopyFile(string src, string dst, bool failIfExists)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failIfExists;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CopyFile_Internal_Static_Int32_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002270 File Offset: 0x00000470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186381, XrefRangeEnd = 1186384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DeleteVolumeMountPointPrivate(string mountPoint)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(mountPoint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_DeleteVolumeMountPointPrivate_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000022C8 File Offset: 0x000004C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186391, RefRangeEnd = 1186392, XrefRangeStart = 1186384, XrefRangeEnd = 1186391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DeleteVolumeMountPoint(string mountPoint)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(mountPoint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_DeleteVolumeMountPoint_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002320 File Offset: 0x00000520
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186395, RefRangeEnd = 1186396, XrefRangeStart = 1186392, XrefRangeEnd = 1186395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FreeLibrary(IntPtr hModule)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hModule;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_FreeLibrary_Internal_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002374 File Offset: 0x00000574
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186403, RefRangeEnd = 1186404, XrefRangeStart = 1186396, XrefRangeEnd = 1186403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeLibraryHandle LoadLibraryEx(string libFilename, IntPtr reserved, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(libFilename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reserved;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_LoadLibraryEx_Internal_Static_SafeLibraryHandle_String_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeLibraryHandle>(intPtr3) : null;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023F8 File Offset: 0x000005F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186412, RefRangeEnd = 1186413, XrefRangeStart = 1186404, XrefRangeEnd = 1186412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetFileMUIPath(uint flags, string filePath, [Out] StringBuilder language, ref int languageLength, [Out] StringBuilder fileMuiPath, ref int fileMuiPathLength, ref long enumerator)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filePath);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &languageLength;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &fileMuiPathLength;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &enumerator;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetFileMUIPath_Internal_Static_Boolean_UInt32_String_StringBuilder_byref_Int32_StringBuilder_byref_Int32_byref_Int64_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			*language = ((intPtr5 == 0) ? null : new StringBuilder(intPtr5));
			IntPtr intPtr6 = intPtr2;
			*fileMuiPath = ((intPtr6 == 0) ? null : new StringBuilder(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002500 File Offset: 0x00000700
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186416, RefRangeEnd = 1186417, XrefRangeStart = 1186413, XrefRangeEnd = 1186416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetDynamicTimeZoneInformation(out Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION pTimeZoneInformation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &pTimeZoneInformation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetDynamicTimeZoneInformation_Internal_Static_UInt32_byref_TIME_DYNAMIC_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002554 File Offset: 0x00000754
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1186420, RefRangeEnd = 1186423, XrefRangeStart = 1186417, XrefRangeEnd = 1186420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetTimeZoneInformation(out Interop.Kernel32.TIME_ZONE_INFORMATION lpTimeZoneInformation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &lpTimeZoneInformation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetTimeZoneInformation_Internal_Static_UInt32_byref_TIME_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000025A8 File Offset: 0x000007A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186426, RefRangeEnd = 1186428, XrefRangeStart = 1186423, XrefRangeEnd = 1186426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CloseHandle(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000025FC File Offset: 0x000007FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186428, XrefRangeEnd = 1186430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CopyFile2(string pwszExistingFileName, string pwszNewFileName, ref Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS pExtendedParameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pwszExistingFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(pwszNewFileName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pExtendedParameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CopyFile2_Internal_Static_Int32_String_String_byref_COPYFILE2_EXTENDED_PARAMETERS_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002680 File Offset: 0x00000880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186430, XrefRangeEnd = 1186433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CopyFileExPrivate(string src, string dst, IntPtr progressRoutine, IntPtr progressData, ref int cancel, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressRoutine;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressData;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cancel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CopyFileExPrivate_Private_Static_Boolean_String_String_IntPtr_IntPtr_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002740 File Offset: 0x00000940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186433, XrefRangeEnd = 1186441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CopyFileEx(string src, string dst, IntPtr progressRoutine, IntPtr progressData, ref int cancel, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressRoutine;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressData;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cancel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CopyFileEx_Internal_Static_Boolean_String_String_IntPtr_IntPtr_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002800 File Offset: 0x00000A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186441, XrefRangeEnd = 1186444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateDirectoryPrivate(string path, ref Interop.Kernel32.SECURITY_ATTRIBUTES lpSecurityAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpSecurityAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CreateDirectoryPrivate_Private_Static_Boolean_String_byref_SECURITY_ATTRIBUTES_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000286C File Offset: 0x00000A6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186451, RefRangeEnd = 1186453, XrefRangeStart = 1186444, XrefRangeEnd = 1186451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateDirectory(string path, ref Interop.Kernel32.SECURITY_ATTRIBUTES lpSecurityAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpSecurityAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CreateDirectory_Internal_Static_Boolean_String_byref_SECURITY_ATTRIBUTES_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000028D8 File Offset: 0x00000AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186453, XrefRangeEnd = 1186456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateFilePrivate(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, Interop.Kernel32.SECURITY_ATTRIBUTES* securityAttrs, FileMode dwCreationDisposition, int dwFlagsAndAttributes, IntPtr hTemplateFile)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwDesiredAccess;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwShareMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(securityAttrs);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwCreationDisposition;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwFlagsAndAttributes;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hTemplateFile;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CreateFilePrivate_Private_Static_IntPtr_String_Int32_FileShare_ptr_SECURITY_ATTRIBUTES_FileMode_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000029A8 File Offset: 0x00000BA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186469, RefRangeEnd = 1186470, XrefRangeStart = 1186456, XrefRangeEnd = 1186469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeFileHandle CreateFile(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwDesiredAccess;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwShareMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwCreationDisposition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwFlagsAndAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CreateFile_Internal_Static_SafeFileHandle_String_Int32_FileShare_FileMode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeFileHandle>(intPtr3) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002A54 File Offset: 0x00000C54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186479, RefRangeEnd = 1186480, XrefRangeStart = 1186470, XrefRangeEnd = 1186479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr CreateFile_IntPtr(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwDesiredAccess;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwShareMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwCreationDisposition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwFlagsAndAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_CreateFile_IntPtr_Internal_Static_IntPtr_String_Int32_FileShare_FileMode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002AF8 File Offset: 0x00000CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186480, XrefRangeEnd = 1186483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DeleteFilePrivate(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_DeleteFilePrivate_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002B50 File Offset: 0x00000D50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186490, RefRangeEnd = 1186491, XrefRangeStart = 1186483, XrefRangeEnd = 1186490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DeleteFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_DeleteFile_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002BA8 File Offset: 0x00000DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186491, XrefRangeEnd = 1186498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeFindHandle FindFirstFileExPrivate(string lpFileName, Interop.Kernel32.FINDEX_INFO_LEVELS fInfoLevelId, ref Interop.Kernel32.WIN32_FIND_DATA lpFindFileData, Interop.Kernel32.FINDEX_SEARCH_OPS fSearchOp, IntPtr lpSearchFilter, int dwAdditionalFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fInfoLevelId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpFindFileData;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fSearchOp;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpSearchFilter;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwAdditionalFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_FindFirstFileExPrivate_Private_Static_SafeFindHandle_String_FINDEX_INFO_LEVELS_byref_WIN32_FIND_DATA_FINDEX_SEARCH_OPS_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeFindHandle>(intPtr3) : null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002C68 File Offset: 0x00000E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186511, RefRangeEnd = 1186512, XrefRangeStart = 1186498, XrefRangeEnd = 1186511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeFindHandle FindFirstFile(string fileName, ref Interop.Kernel32.WIN32_FIND_DATA data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_FindFirstFile_Internal_Static_SafeFindHandle_String_byref_WIN32_FIND_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeFindHandle>(intPtr3) : null;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002CDC File Offset: 0x00000EDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186516, RefRangeEnd = 1186517, XrefRangeStart = 1186512, XrefRangeEnd = 1186516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FindNextFile(SafeFindHandle hndFindFile, ref Interop.Kernel32.WIN32_FIND_DATA lpFindFileData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hndFindFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpFindFileData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_FindNextFile_Internal_Static_Boolean_SafeFindHandle_byref_WIN32_FIND_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002D48 File Offset: 0x00000F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186517, XrefRangeEnd = 1186520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FormatMessage(int dwFlags, IntPtr lpSource, uint dwMessageId, int dwLanguageId, char* lpBuffer, int nSize, Il2CppStructArray<IntPtr> arguments)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwFlags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpSource;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwMessageId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwLanguageId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpBuffer);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nSize;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_FormatMessage_Private_Static_Int32_Int32_IntPtr_UInt32_Int32_ptr_Char_Int32_Il2CppStructArray_1_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002E18 File Offset: 0x00001018
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186523, RefRangeEnd = 1186525, XrefRangeStart = 1186520, XrefRangeEnd = 1186523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(int errorCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref errorCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetMessage_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002E68 File Offset: 0x00001068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186542, RefRangeEnd = 1186543, XrefRangeStart = 1186525, XrefRangeEnd = 1186542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetMessage(IntPtr moduleHandle, int errorCode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moduleHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetMessage_Internal_Static_String_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002ECC File Offset: 0x000010CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186577, RefRangeEnd = 1186578, XrefRangeStart = 1186543, XrefRangeEnd = 1186577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetErrorMessage(IntPtr moduleHandle, int errorCode, Span<char> buffer, out string errorMsg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref moduleHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(buffer));
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_TryGetErrorMessage_Private_Static_Boolean_IntPtr_Int32_Span_1_Char_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			errorMsg = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002F78 File Offset: 0x00001178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186578, XrefRangeEnd = 1186581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetFileAttributesExPrivate(string name, Interop.Kernel32.GET_FILEEX_INFO_LEVELS fileInfoLevel, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA lpFileInformation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fileInfoLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpFileInformation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetFileAttributesExPrivate_Private_Static_Boolean_String_GET_FILEEX_INFO_LEVELS_byref_WIN32_FILE_ATTRIBUTE_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002FF8 File Offset: 0x000011F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186588, RefRangeEnd = 1186590, XrefRangeStart = 1186581, XrefRangeEnd = 1186588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetFileAttributesEx(string name, Interop.Kernel32.GET_FILEEX_INFO_LEVELS fileInfoLevel, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA lpFileInformation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fileInfoLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpFileInformation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetFileAttributesEx_Internal_Static_Boolean_String_GET_FILEEX_INFO_LEVELS_byref_WIN32_FILE_ATTRIBUTE_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00003078 File Offset: 0x00001278
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186593, RefRangeEnd = 1186594, XrefRangeStart = 1186590, XrefRangeEnd = 1186593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetFileInformationByHandleEx(IntPtr hFile, Interop.Kernel32.FILE_INFO_BY_HANDLE_CLASS FileInformationClass, IntPtr lpFileInformation, uint dwBufferSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hFile;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref FileInformationClass;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpFileInformation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwBufferSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetFileInformationByHandleEx_Public_Static_Boolean_IntPtr_FILE_INFO_BY_HANDLE_CLASS_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00003104 File Offset: 0x00001304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186597, RefRangeEnd = 1186598, XrefRangeStart = 1186594, XrefRangeEnd = 1186597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLogicalDrives()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_GetLogicalDrives_Internal_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00003148 File Offset: 0x00001348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186598, XrefRangeEnd = 1186601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MoveFileExPrivate(string src, string dst, uint flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dst);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_MoveFileExPrivate_Private_Static_Boolean_String_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000031CC File Offset: 0x000013CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186609, RefRangeEnd = 1186610, XrefRangeStart = 1186601, XrefRangeEnd = 1186609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MoveFile(string src, string dst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_MoveFile_Internal_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000323C File Offset: 0x0000143C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186610, XrefRangeEnd = 1186613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RemoveDirectoryPrivate(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_RemoveDirectoryPrivate_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00003294 File Offset: 0x00001494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186620, RefRangeEnd = 1186621, XrefRangeStart = 1186613, XrefRangeEnd = 1186620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool RemoveDirectory(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_RemoveDirectory_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000032EC File Offset: 0x000014EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1186624, RefRangeEnd = 1186630, XrefRangeStart = 1186621, XrefRangeEnd = 1186624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetThreadErrorMode(uint dwNewMode, out uint lpOldMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwNewMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpOldMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.NativeMethodInfoPtr_SetThreadErrorMode_Internal_Static_Boolean_UInt32_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00003354 File Offset: 0x00001554
		// Note: this type is marked as 'beforefieldinit'.
		static Kernel32()
		{
			Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "Kernel32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr);
			Interop.Kernel32.NativeFieldInfoPtr_useUWPFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "useUWPFallback");
			Interop.Kernel32.NativeMethodInfoPtr_CopyFileUWP_Internal_Static_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663299);
			Interop.Kernel32.NativeMethodInfoPtr_CopyFile_Internal_Static_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663300);
			Interop.Kernel32.NativeMethodInfoPtr_DeleteVolumeMountPointPrivate_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663301);
			Interop.Kernel32.NativeMethodInfoPtr_DeleteVolumeMountPoint_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663302);
			Interop.Kernel32.NativeMethodInfoPtr_FreeLibrary_Internal_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663303);
			Interop.Kernel32.NativeMethodInfoPtr_LoadLibraryEx_Internal_Static_SafeLibraryHandle_String_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663304);
			Interop.Kernel32.NativeMethodInfoPtr_GetFileMUIPath_Internal_Static_Boolean_UInt32_String_StringBuilder_byref_Int32_StringBuilder_byref_Int32_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663305);
			Interop.Kernel32.NativeMethodInfoPtr_GetDynamicTimeZoneInformation_Internal_Static_UInt32_byref_TIME_DYNAMIC_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663306);
			Interop.Kernel32.NativeMethodInfoPtr_GetTimeZoneInformation_Internal_Static_UInt32_byref_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663307);
			Interop.Kernel32.NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663308);
			Interop.Kernel32.NativeMethodInfoPtr_CopyFile2_Internal_Static_Int32_String_String_byref_COPYFILE2_EXTENDED_PARAMETERS_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663309);
			Interop.Kernel32.NativeMethodInfoPtr_CopyFileExPrivate_Private_Static_Boolean_String_String_IntPtr_IntPtr_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663310);
			Interop.Kernel32.NativeMethodInfoPtr_CopyFileEx_Internal_Static_Boolean_String_String_IntPtr_IntPtr_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663311);
			Interop.Kernel32.NativeMethodInfoPtr_CreateDirectoryPrivate_Private_Static_Boolean_String_byref_SECURITY_ATTRIBUTES_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663312);
			Interop.Kernel32.NativeMethodInfoPtr_CreateDirectory_Internal_Static_Boolean_String_byref_SECURITY_ATTRIBUTES_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663313);
			Interop.Kernel32.NativeMethodInfoPtr_CreateFilePrivate_Private_Static_IntPtr_String_Int32_FileShare_ptr_SECURITY_ATTRIBUTES_FileMode_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663314);
			Interop.Kernel32.NativeMethodInfoPtr_CreateFile_Internal_Static_SafeFileHandle_String_Int32_FileShare_FileMode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663315);
			Interop.Kernel32.NativeMethodInfoPtr_CreateFile_IntPtr_Internal_Static_IntPtr_String_Int32_FileShare_FileMode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663316);
			Interop.Kernel32.NativeMethodInfoPtr_DeleteFilePrivate_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663317);
			Interop.Kernel32.NativeMethodInfoPtr_DeleteFile_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663318);
			Interop.Kernel32.NativeMethodInfoPtr_FindFirstFileExPrivate_Private_Static_SafeFindHandle_String_FINDEX_INFO_LEVELS_byref_WIN32_FIND_DATA_FINDEX_SEARCH_OPS_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663319);
			Interop.Kernel32.NativeMethodInfoPtr_FindFirstFile_Internal_Static_SafeFindHandle_String_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663320);
			Interop.Kernel32.NativeMethodInfoPtr_FindNextFile_Internal_Static_Boolean_SafeFindHandle_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663321);
			Interop.Kernel32.NativeMethodInfoPtr_FormatMessage_Private_Static_Int32_Int32_IntPtr_UInt32_Int32_ptr_Char_Int32_Il2CppStructArray_1_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663322);
			Interop.Kernel32.NativeMethodInfoPtr_GetMessage_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663323);
			Interop.Kernel32.NativeMethodInfoPtr_GetMessage_Internal_Static_String_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663324);
			Interop.Kernel32.NativeMethodInfoPtr_TryGetErrorMessage_Private_Static_Boolean_IntPtr_Int32_Span_1_Char_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663325);
			Interop.Kernel32.NativeMethodInfoPtr_GetFileAttributesExPrivate_Private_Static_Boolean_String_GET_FILEEX_INFO_LEVELS_byref_WIN32_FILE_ATTRIBUTE_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663326);
			Interop.Kernel32.NativeMethodInfoPtr_GetFileAttributesEx_Internal_Static_Boolean_String_GET_FILEEX_INFO_LEVELS_byref_WIN32_FILE_ATTRIBUTE_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663327);
			Interop.Kernel32.NativeMethodInfoPtr_GetFileInformationByHandleEx_Public_Static_Boolean_IntPtr_FILE_INFO_BY_HANDLE_CLASS_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663328);
			Interop.Kernel32.NativeMethodInfoPtr_GetLogicalDrives_Internal_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663329);
			Interop.Kernel32.NativeMethodInfoPtr_MoveFileExPrivate_Private_Static_Boolean_String_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663330);
			Interop.Kernel32.NativeMethodInfoPtr_MoveFile_Internal_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663331);
			Interop.Kernel32.NativeMethodInfoPtr_RemoveDirectoryPrivate_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663332);
			Interop.Kernel32.NativeMethodInfoPtr_RemoveDirectory_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663333);
			Interop.Kernel32.NativeMethodInfoPtr_SetThreadErrorMode_Internal_Static_Boolean_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, 100663334);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000215C File Offset: 0x0000035C
		public Kernel32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00003664 File Offset: 0x00001864
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00003682 File Offset: 0x00001882
		public unsafe static bool useUWPFallback
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Interop.Kernel32.NativeFieldInfoPtr_useUWPFallback, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Interop.Kernel32.NativeFieldInfoPtr_useUWPFallback, (void*)(&value));
			}
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_useUWPFallback;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_CopyFileUWP_Internal_Static_Int32_String_String_Boolean_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_CopyFile_Internal_Static_Int32_String_String_Boolean_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_DeleteVolumeMountPointPrivate_Internal_Static_Boolean_String_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_DeleteVolumeMountPoint_Internal_Static_Boolean_String_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_FreeLibrary_Internal_Static_Boolean_IntPtr_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_LoadLibraryEx_Internal_Static_SafeLibraryHandle_String_IntPtr_Int32_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_GetFileMUIPath_Internal_Static_Boolean_UInt32_String_StringBuilder_byref_Int32_StringBuilder_byref_Int32_byref_Int64_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicTimeZoneInformation_Internal_Static_UInt32_byref_TIME_DYNAMIC_ZONE_INFORMATION_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeZoneInformation_Internal_Static_UInt32_byref_TIME_ZONE_INFORMATION_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_CloseHandle_Internal_Static_Boolean_IntPtr_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_CopyFile2_Internal_Static_Int32_String_String_byref_COPYFILE2_EXTENDED_PARAMETERS_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_CopyFileExPrivate_Private_Static_Boolean_String_String_IntPtr_IntPtr_byref_Int32_Int32_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_CopyFileEx_Internal_Static_Boolean_String_String_IntPtr_IntPtr_byref_Int32_Int32_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectoryPrivate_Private_Static_Boolean_String_byref_SECURITY_ATTRIBUTES_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectory_Internal_Static_Boolean_String_byref_SECURITY_ATTRIBUTES_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_CreateFilePrivate_Private_Static_IntPtr_String_Int32_FileShare_ptr_SECURITY_ATTRIBUTES_FileMode_Int32_IntPtr_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_CreateFile_Internal_Static_SafeFileHandle_String_Int32_FileShare_FileMode_Int32_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_CreateFile_IntPtr_Internal_Static_IntPtr_String_Int32_FileShare_FileMode_Int32_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_DeleteFilePrivate_Private_Static_Boolean_String_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_DeleteFile_Internal_Static_Boolean_String_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_FindFirstFileExPrivate_Private_Static_SafeFindHandle_String_FINDEX_INFO_LEVELS_byref_WIN32_FIND_DATA_FINDEX_SEARCH_OPS_IntPtr_Int32_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_FindFirstFile_Internal_Static_SafeFindHandle_String_byref_WIN32_FIND_DATA_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_FindNextFile_Internal_Static_Boolean_SafeFindHandle_byref_WIN32_FIND_DATA_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_FormatMessage_Private_Static_Int32_Int32_IntPtr_UInt32_Int32_ptr_Char_Int32_Il2CppStructArray_1_IntPtr_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Internal_Static_String_Int32_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_GetMessage_Internal_Static_String_IntPtr_Int32_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_TryGetErrorMessage_Private_Static_Boolean_IntPtr_Int32_Span_1_Char_byref_String_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_GetFileAttributesExPrivate_Private_Static_Boolean_String_GET_FILEEX_INFO_LEVELS_byref_WIN32_FILE_ATTRIBUTE_DATA_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_GetFileAttributesEx_Internal_Static_Boolean_String_GET_FILEEX_INFO_LEVELS_byref_WIN32_FILE_ATTRIBUTE_DATA_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_GetFileInformationByHandleEx_Public_Static_Boolean_IntPtr_FILE_INFO_BY_HANDLE_CLASS_IntPtr_UInt32_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_GetLogicalDrives_Internal_Static_Int32_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_MoveFileExPrivate_Private_Static_Boolean_String_String_UInt32_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_MoveFile_Internal_Static_Boolean_String_String_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDirectoryPrivate_Private_Static_Boolean_String_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDirectory_Internal_Static_Boolean_String_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_SetThreadErrorMode_Internal_Static_Boolean_UInt32_byref_UInt32_0;

		// Token: 0x02000004 RID: 4
		[StructLayout(2, CharSet = 3)]
		public struct WIN32_FIND_DATA
		{
			// Token: 0x17000002 RID: 2
			// (get) Token: 0x0600002D RID: 45 RVA: 0x00003694 File Offset: 0x00001894
			public unsafe ReadOnlySpan<char> cFileName
			{
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 1186311, RefRangeEnd = 1186315, XrefRangeStart = 1186309, XrefRangeEnd = 1186311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.WIN32_FIND_DATA.NativeMethodInfoPtr_get_cFileName_Internal_get_ReadOnlySpan_1_Char_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ReadOnlySpan<char>(intPtr);
				}
			}

			// Token: 0x0600002E RID: 46 RVA: 0x000036D0 File Offset: 0x000018D0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1186320, RefRangeEnd = 1186323, XrefRangeStart = 1186315, XrefRangeEnd = 1186320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetFileName(string fileName)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.WIN32_FIND_DATA.NativeMethodInfoPtr_SetFileName_Internal_Void_String_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600002F RID: 47 RVA: 0x0000371C File Offset: 0x0000191C
			// Note: this type is marked as 'beforefieldinit'.
			static WIN32_FIND_DATA()
			{
				Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "WIN32_FIND_DATA");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr);
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_dwFileAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "dwFileAttributes");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_ftCreationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "ftCreationTime");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_ftLastAccessTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "ftLastAccessTime");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_ftLastWriteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "ftLastWriteTime");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_nFileSizeHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "nFileSizeHigh");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_nFileSizeLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "nFileSizeLow");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_dwReserved0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "dwReserved0");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr_dwReserved1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "dwReserved1");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr__cFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "_cFileName");
				Interop.Kernel32.WIN32_FIND_DATA.NativeFieldInfoPtr__cAlternateFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "_cAlternateFileName");
				Interop.Kernel32.WIN32_FIND_DATA.NativeMethodInfoPtr_get_cFileName_Internal_get_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, 100663335);
				Interop.Kernel32.WIN32_FIND_DATA.NativeMethodInfoPtr_SetFileName_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, 100663336);
			}

			// Token: 0x06000030 RID: 48 RVA: 0x00003837 File Offset: 0x00001A37
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, ref this));
			}

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeFieldInfoPtr_dwFileAttributes;

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeFieldInfoPtr_ftCreationTime;

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeFieldInfoPtr_ftLastAccessTime;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr_ftLastWriteTime;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeFieldInfoPtr_nFileSizeHigh;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeFieldInfoPtr_nFileSizeLow;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeFieldInfoPtr_dwReserved0;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeFieldInfoPtr_dwReserved1;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeFieldInfoPtr__cFileName;

			// Token: 0x04000031 RID: 49
			private static readonly IntPtr NativeFieldInfoPtr__cAlternateFileName;

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeMethodInfoPtr_get_cFileName_Internal_get_ReadOnlySpan_1_Char_0;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeMethodInfoPtr_SetFileName_Internal_Void_String_0;

			// Token: 0x04000034 RID: 52
			[FieldOffset(0)]
			public uint dwFileAttributes;

			// Token: 0x04000035 RID: 53
			[FieldOffset(4)]
			public Interop.Kernel32.FILE_TIME ftCreationTime;

			// Token: 0x04000036 RID: 54
			[FieldOffset(12)]
			public Interop.Kernel32.FILE_TIME ftLastAccessTime;

			// Token: 0x04000037 RID: 55
			[FieldOffset(20)]
			public Interop.Kernel32.FILE_TIME ftLastWriteTime;

			// Token: 0x04000038 RID: 56
			[FieldOffset(28)]
			public uint nFileSizeHigh;

			// Token: 0x04000039 RID: 57
			[FieldOffset(32)]
			public uint nFileSizeLow;

			// Token: 0x0400003A RID: 58
			[FieldOffset(36)]
			public uint dwReserved0;

			// Token: 0x0400003B RID: 59
			[FieldOffset(40)]
			public uint dwReserved1;

			// Token: 0x0400003C RID: 60
			[FieldOffset(44)]
			public Interop.Kernel32.WIN32_FIND_DATA.__cFileName_e__FixedBuffer _cFileName;

			// Token: 0x0400003D RID: 61
			[FieldOffset(564)]
			public Interop.Kernel32.WIN32_FIND_DATA.__cAlternateFileName_e__FixedBuffer _cAlternateFileName;

			// Token: 0x02000005 RID: 5
			[ObfuscatedName("Interop/Kernel32/WIN32_FIND_DATA/<_cFileName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct __cFileName_e__FixedBuffer
			{
				// Token: 0x06000031 RID: 49 RVA: 0x00003849 File Offset: 0x00001A49
				// Note: this type is marked as 'beforefieldinit'.
				static __cFileName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cFileName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "<_cFileName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cFileName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.WIN32_FIND_DATA.__cFileName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cFileName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000032 RID: 50 RVA: 0x0000387D File Offset: 0x00001A7D
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cFileName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x0400003E RID: 62
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x0400003F RID: 63
				[FieldOffset(0)]
				public char FixedElementField;
			}

			// Token: 0x02000006 RID: 6
			[ObfuscatedName("Interop/Kernel32/WIN32_FIND_DATA/<_cAlternateFileName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct __cAlternateFileName_e__FixedBuffer
			{
				// Token: 0x06000033 RID: 51 RVA: 0x0000388F File Offset: 0x00001A8F
				// Note: this type is marked as 'beforefieldinit'.
				static __cAlternateFileName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cAlternateFileName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA>.NativeClassPtr, "<_cAlternateFileName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cAlternateFileName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.WIN32_FIND_DATA.__cAlternateFileName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cAlternateFileName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000034 RID: 52 RVA: 0x000038C3 File Offset: 0x00001AC3
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FIND_DATA.__cAlternateFileName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000040 RID: 64
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000041 RID: 65
				[FieldOffset(0)]
				public char FixedElementField;
			}
		}

		// Token: 0x02000007 RID: 7
		[StructLayout(2)]
		public struct REG_TZI_FORMAT
		{
			// Token: 0x06000035 RID: 53 RVA: 0x000038D8 File Offset: 0x00001AD8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1186323, RefRangeEnd = 1186324, XrefRangeStart = 1186323, XrefRangeEnd = 1186323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe REG_TZI_FORMAT([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION tzi)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &tzi;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.REG_TZI_FORMAT.NativeMethodInfoPtr__ctor_Internal_Void_byref_TIME_ZONE_INFORMATION_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000036 RID: 54 RVA: 0x00003920 File Offset: 0x00001B20
			// Note: this type is marked as 'beforefieldinit'.
			static REG_TZI_FORMAT()
			{
				Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "REG_TZI_FORMAT");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr);
				Interop.Kernel32.REG_TZI_FORMAT.NativeFieldInfoPtr_Bias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, "Bias");
				Interop.Kernel32.REG_TZI_FORMAT.NativeFieldInfoPtr_StandardBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, "StandardBias");
				Interop.Kernel32.REG_TZI_FORMAT.NativeFieldInfoPtr_DaylightBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, "DaylightBias");
				Interop.Kernel32.REG_TZI_FORMAT.NativeFieldInfoPtr_StandardDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, "StandardDate");
				Interop.Kernel32.REG_TZI_FORMAT.NativeFieldInfoPtr_DaylightDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, "DaylightDate");
				Interop.Kernel32.REG_TZI_FORMAT.NativeMethodInfoPtr__ctor_Internal_Void_byref_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, 100663337);
			}

			// Token: 0x06000037 RID: 55 RVA: 0x000039C3 File Offset: 0x00001BC3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.REG_TZI_FORMAT>.NativeClassPtr, ref this));
			}

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeFieldInfoPtr_Bias;

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeFieldInfoPtr_StandardBias;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeFieldInfoPtr_DaylightBias;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr_StandardDate;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr_DaylightDate;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_byref_TIME_ZONE_INFORMATION_0;

			// Token: 0x04000048 RID: 72
			[FieldOffset(0)]
			public int Bias;

			// Token: 0x04000049 RID: 73
			[FieldOffset(4)]
			public int StandardBias;

			// Token: 0x0400004A RID: 74
			[FieldOffset(8)]
			public int DaylightBias;

			// Token: 0x0400004B RID: 75
			[FieldOffset(12)]
			public Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique StandardDate;

			// Token: 0x0400004C RID: 76
			[FieldOffset(28)]
			public Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique DaylightDate;
		}

		// Token: 0x02000008 RID: 8
		[ObfuscatedName("Interop/Kernel32/SYSTEMTIME")]
		[StructLayout(2)]
		public struct ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique
		{
			// Token: 0x06000038 RID: 56 RVA: 0x000039D8 File Offset: 0x00001BD8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1186324, RefRangeEnd = 1186329, XrefRangeStart = 1186324, XrefRangeEnd = 1186324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals([In] ref Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique other)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &other;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeMethodInfoPtr_Equals_Internal_Boolean_byref_ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000039 RID: 57 RVA: 0x00003A2C File Offset: 0x00001C2C
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique()
			{
				Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "SYSTEMTIME");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr);
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Year");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Month");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_DayOfWeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "DayOfWeek");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Day");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Hour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Hour");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Minute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Minute");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Second = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Second");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeFieldInfoPtr_Milliseconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, "Milliseconds");
				Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique.NativeMethodInfoPtr_Equals_Internal_Boolean_byref_ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, 100663338);
			}

			// Token: 0x0600003A RID: 58 RVA: 0x00003B0B File Offset: 0x00001D0B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique>.NativeClassPtr, ref this));
			}

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeFieldInfoPtr_Year;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeFieldInfoPtr_Month;

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeFieldInfoPtr_DayOfWeek;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeFieldInfoPtr_Day;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeFieldInfoPtr_Hour;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeFieldInfoPtr_Minute;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeFieldInfoPtr_Second;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeFieldInfoPtr_Milliseconds;

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Internal_Boolean_byref_ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique_0;

			// Token: 0x04000056 RID: 86
			[FieldOffset(0)]
			public ushort Year;

			// Token: 0x04000057 RID: 87
			[FieldOffset(2)]
			public ushort Month;

			// Token: 0x04000058 RID: 88
			[FieldOffset(4)]
			public ushort DayOfWeek;

			// Token: 0x04000059 RID: 89
			[FieldOffset(6)]
			public ushort Day;

			// Token: 0x0400005A RID: 90
			[FieldOffset(8)]
			public ushort Hour;

			// Token: 0x0400005B RID: 91
			[FieldOffset(10)]
			public ushort Minute;

			// Token: 0x0400005C RID: 92
			[FieldOffset(12)]
			public ushort Second;

			// Token: 0x0400005D RID: 93
			[FieldOffset(14)]
			public ushort Milliseconds;
		}

		// Token: 0x02000009 RID: 9
		[StructLayout(2, CharSet = 3)]
		public struct TIME_DYNAMIC_ZONE_INFORMATION
		{
			// Token: 0x0600003B RID: 59 RVA: 0x00003B20 File Offset: 0x00001D20
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1186330, RefRangeEnd = 1186331, XrefRangeStart = 1186329, XrefRangeEnd = 1186330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string GetTimeZoneKeyName()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeMethodInfoPtr_GetTimeZoneKeyName_Internal_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600003C RID: 60 RVA: 0x00003B5C File Offset: 0x00001D5C
			// Note: this type is marked as 'beforefieldinit'.
			static TIME_DYNAMIC_ZONE_INFORMATION()
			{
				Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "TIME_DYNAMIC_ZONE_INFORMATION");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr);
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_Bias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "Bias");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_StandardName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "StandardName");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_StandardDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "StandardDate");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_StandardBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "StandardBias");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_DaylightName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "DaylightName");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_DaylightDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "DaylightDate");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_DaylightBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "DaylightBias");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_TimeZoneKeyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "TimeZoneKeyName");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeFieldInfoPtr_DynamicDaylightTimeDisabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "DynamicDaylightTimeDisabled");
				Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION.NativeMethodInfoPtr_GetTimeZoneKeyName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, 100663339);
			}

			// Token: 0x0600003D RID: 61 RVA: 0x00003C4F File Offset: 0x00001E4F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, ref this));
			}

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeFieldInfoPtr_Bias;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr_StandardName;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeFieldInfoPtr_StandardDate;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeFieldInfoPtr_StandardBias;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeFieldInfoPtr_DaylightName;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeFieldInfoPtr_DaylightDate;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeFieldInfoPtr_DaylightBias;

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeFieldInfoPtr_TimeZoneKeyName;

			// Token: 0x04000066 RID: 102
			private static readonly IntPtr NativeFieldInfoPtr_DynamicDaylightTimeDisabled;

			// Token: 0x04000067 RID: 103
			private static readonly IntPtr NativeMethodInfoPtr_GetTimeZoneKeyName_Internal_String_0;

			// Token: 0x04000068 RID: 104
			[FieldOffset(0)]
			public int Bias;

			// Token: 0x04000069 RID: 105
			[FieldOffset(4)]
			public Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._StandardName_e__FixedBuffer StandardName;

			// Token: 0x0400006A RID: 106
			[FieldOffset(68)]
			public Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique StandardDate;

			// Token: 0x0400006B RID: 107
			[FieldOffset(84)]
			public int StandardBias;

			// Token: 0x0400006C RID: 108
			[FieldOffset(88)]
			public Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._DaylightName_e__FixedBuffer DaylightName;

			// Token: 0x0400006D RID: 109
			[FieldOffset(152)]
			public Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique DaylightDate;

			// Token: 0x0400006E RID: 110
			[FieldOffset(168)]
			public int DaylightBias;

			// Token: 0x0400006F RID: 111
			[FieldOffset(172)]
			public Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._TimeZoneKeyName_e__FixedBuffer TimeZoneKeyName;

			// Token: 0x04000070 RID: 112
			[FieldOffset(428)]
			public byte DynamicDaylightTimeDisabled;

			// Token: 0x0200000A RID: 10
			[ObfuscatedName("Interop/Kernel32/TIME_DYNAMIC_ZONE_INFORMATION/<StandardName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct _StandardName_e__FixedBuffer
			{
				// Token: 0x0600003E RID: 62 RVA: 0x00003C61 File Offset: 0x00001E61
				// Note: this type is marked as 'beforefieldinit'.
				static _StandardName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "<StandardName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._StandardName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x0600003F RID: 63 RVA: 0x00003C95 File Offset: 0x00001E95
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000071 RID: 113
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000072 RID: 114
				[FieldOffset(0)]
				public char FixedElementField;
			}

			// Token: 0x0200000B RID: 11
			[ObfuscatedName("Interop/Kernel32/TIME_DYNAMIC_ZONE_INFORMATION/<DaylightName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct _DaylightName_e__FixedBuffer
			{
				// Token: 0x06000040 RID: 64 RVA: 0x00003CA7 File Offset: 0x00001EA7
				// Note: this type is marked as 'beforefieldinit'.
				static _DaylightName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "<DaylightName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._DaylightName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000041 RID: 65 RVA: 0x00003CDB File Offset: 0x00001EDB
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000073 RID: 115
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000074 RID: 116
				[FieldOffset(0)]
				public char FixedElementField;
			}

			// Token: 0x0200000C RID: 12
			[ObfuscatedName("Interop/Kernel32/TIME_DYNAMIC_ZONE_INFORMATION/<TimeZoneKeyName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct _TimeZoneKeyName_e__FixedBuffer
			{
				// Token: 0x06000042 RID: 66 RVA: 0x00003CED File Offset: 0x00001EED
				// Note: this type is marked as 'beforefieldinit'.
				static _TimeZoneKeyName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._TimeZoneKeyName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION>.NativeClassPtr, "<TimeZoneKeyName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._TimeZoneKeyName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._TimeZoneKeyName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._TimeZoneKeyName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x06000043 RID: 67 RVA: 0x00003D21 File Offset: 0x00001F21
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION._TimeZoneKeyName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000075 RID: 117
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000076 RID: 118
				[FieldOffset(0)]
				public char FixedElementField;
			}
		}

		// Token: 0x0200000D RID: 13
		[StructLayout(2, CharSet = 3)]
		public struct TIME_ZONE_INFORMATION
		{
			// Token: 0x06000044 RID: 68 RVA: 0x00003D34 File Offset: 0x00001F34
			[CallerCount(0)]
			public unsafe TIME_ZONE_INFORMATION([In] ref Interop.Kernel32.TIME_DYNAMIC_ZONE_INFORMATION dtzi)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &dtzi;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.TIME_ZONE_INFORMATION.NativeMethodInfoPtr__ctor_Internal_Void_byref_TIME_DYNAMIC_ZONE_INFORMATION_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000045 RID: 69 RVA: 0x00003D7C File Offset: 0x00001F7C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1186332, RefRangeEnd = 1186336, XrefRangeStart = 1186331, XrefRangeEnd = 1186332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string GetStandardName()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.TIME_ZONE_INFORMATION.NativeMethodInfoPtr_GetStandardName_Internal_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000046 RID: 70 RVA: 0x00003DB8 File Offset: 0x00001FB8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1186337, RefRangeEnd = 1186339, XrefRangeStart = 1186336, XrefRangeEnd = 1186337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string GetDaylightName()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.TIME_ZONE_INFORMATION.NativeMethodInfoPtr_GetDaylightName_Internal_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000047 RID: 71 RVA: 0x00003DF4 File Offset: 0x00001FF4
			// Note: this type is marked as 'beforefieldinit'.
			static TIME_ZONE_INFORMATION()
			{
				Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "TIME_ZONE_INFORMATION");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr);
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_Bias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "Bias");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_StandardName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "StandardName");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_StandardDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "StandardDate");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_StandardBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "StandardBias");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_DaylightName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "DaylightName");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_DaylightDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "DaylightDate");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeFieldInfoPtr_DaylightBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "DaylightBias");
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeMethodInfoPtr__ctor_Internal_Void_byref_TIME_DYNAMIC_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, 100663340);
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeMethodInfoPtr_GetStandardName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, 100663341);
				Interop.Kernel32.TIME_ZONE_INFORMATION.NativeMethodInfoPtr_GetDaylightName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, 100663342);
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00003EE7 File Offset: 0x000020E7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, ref this));
			}

			// Token: 0x04000077 RID: 119
			private static readonly IntPtr NativeFieldInfoPtr_Bias;

			// Token: 0x04000078 RID: 120
			private static readonly IntPtr NativeFieldInfoPtr_StandardName;

			// Token: 0x04000079 RID: 121
			private static readonly IntPtr NativeFieldInfoPtr_StandardDate;

			// Token: 0x0400007A RID: 122
			private static readonly IntPtr NativeFieldInfoPtr_StandardBias;

			// Token: 0x0400007B RID: 123
			private static readonly IntPtr NativeFieldInfoPtr_DaylightName;

			// Token: 0x0400007C RID: 124
			private static readonly IntPtr NativeFieldInfoPtr_DaylightDate;

			// Token: 0x0400007D RID: 125
			private static readonly IntPtr NativeFieldInfoPtr_DaylightBias;

			// Token: 0x0400007E RID: 126
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_byref_TIME_DYNAMIC_ZONE_INFORMATION_0;

			// Token: 0x0400007F RID: 127
			private static readonly IntPtr NativeMethodInfoPtr_GetStandardName_Internal_String_0;

			// Token: 0x04000080 RID: 128
			private static readonly IntPtr NativeMethodInfoPtr_GetDaylightName_Internal_String_0;

			// Token: 0x04000081 RID: 129
			[FieldOffset(0)]
			public int Bias;

			// Token: 0x04000082 RID: 130
			[FieldOffset(4)]
			public Interop.Kernel32.TIME_ZONE_INFORMATION._StandardName_e__FixedBuffer StandardName;

			// Token: 0x04000083 RID: 131
			[FieldOffset(68)]
			public Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique StandardDate;

			// Token: 0x04000084 RID: 132
			[FieldOffset(84)]
			public int StandardBias;

			// Token: 0x04000085 RID: 133
			[FieldOffset(88)]
			public Interop.Kernel32.TIME_ZONE_INFORMATION._DaylightName_e__FixedBuffer DaylightName;

			// Token: 0x04000086 RID: 134
			[FieldOffset(152)]
			public Interop.Kernel32.ValueTypeNInternalSealedUIYeMoUIDaHoDaMiUISeUnique DaylightDate;

			// Token: 0x04000087 RID: 135
			[FieldOffset(168)]
			public int DaylightBias;

			// Token: 0x0200000E RID: 14
			[ObfuscatedName("Interop/Kernel32/TIME_ZONE_INFORMATION/<StandardName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct _StandardName_e__FixedBuffer
			{
				// Token: 0x06000049 RID: 73 RVA: 0x00003EF9 File Offset: 0x000020F9
				// Note: this type is marked as 'beforefieldinit'.
				static _StandardName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "<StandardName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.TIME_ZONE_INFORMATION._StandardName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x0600004A RID: 74 RVA: 0x00003F2D File Offset: 0x0000212D
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._StandardName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x04000088 RID: 136
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x04000089 RID: 137
				[FieldOffset(0)]
				public char FixedElementField;
			}

			// Token: 0x0200000F RID: 15
			[ObfuscatedName("Interop/Kernel32/TIME_ZONE_INFORMATION/<DaylightName>e__FixedBuffer")]
			[StructLayout(2, CharSet = 3)]
			public struct _DaylightName_e__FixedBuffer
			{
				// Token: 0x0600004B RID: 75 RVA: 0x00003F3F File Offset: 0x0000213F
				// Note: this type is marked as 'beforefieldinit'.
				static _DaylightName_e__FixedBuffer()
				{
					Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION>.NativeClassPtr, "<DaylightName>e__FixedBuffer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr);
					Interop.Kernel32.TIME_ZONE_INFORMATION._DaylightName_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
				}

				// Token: 0x0600004C RID: 76 RVA: 0x00003F73 File Offset: 0x00002173
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.TIME_ZONE_INFORMATION._DaylightName_e__FixedBuffer>.NativeClassPtr, ref this));
				}

				// Token: 0x0400008A RID: 138
				private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

				// Token: 0x0400008B RID: 139
				[FieldOffset(0)]
				public char FixedElementField;
			}
		}

		// Token: 0x02000010 RID: 16
		[StructLayout(2)]
		public struct COPYFILE2_EXTENDED_PARAMETERS
		{
			// Token: 0x0600004D RID: 77 RVA: 0x00003F88 File Offset: 0x00002188
			// Note: this type is marked as 'beforefieldinit'.
			static COPYFILE2_EXTENDED_PARAMETERS()
			{
				Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "COPYFILE2_EXTENDED_PARAMETERS");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr);
				Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS.NativeFieldInfoPtr_dwSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr, "dwSize");
				Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS.NativeFieldInfoPtr_dwCopyFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr, "dwCopyFlags");
				Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS.NativeFieldInfoPtr_pfCancel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr, "pfCancel");
				Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS.NativeFieldInfoPtr_pProgressRoutine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr, "pProgressRoutine");
				Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS.NativeFieldInfoPtr_pvCallbackContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr, "pvCallbackContext");
			}

			// Token: 0x0600004E RID: 78 RVA: 0x00004017 File Offset: 0x00002217
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.COPYFILE2_EXTENDED_PARAMETERS>.NativeClassPtr, ref this));
			}

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeFieldInfoPtr_dwSize;

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeFieldInfoPtr_dwCopyFlags;

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeFieldInfoPtr_pfCancel;

			// Token: 0x0400008F RID: 143
			private static readonly IntPtr NativeFieldInfoPtr_pProgressRoutine;

			// Token: 0x04000090 RID: 144
			private static readonly IntPtr NativeFieldInfoPtr_pvCallbackContext;

			// Token: 0x04000091 RID: 145
			[FieldOffset(0)]
			public uint dwSize;

			// Token: 0x04000092 RID: 146
			[FieldOffset(4)]
			public uint dwCopyFlags;

			// Token: 0x04000093 RID: 147
			[FieldOffset(8)]
			public IntPtr pfCancel;

			// Token: 0x04000094 RID: 148
			[FieldOffset(16)]
			public IntPtr pProgressRoutine;

			// Token: 0x04000095 RID: 149
			[FieldOffset(24)]
			public IntPtr pvCallbackContext;
		}

		// Token: 0x02000011 RID: 17
		public enum FILE_INFO_BY_HANDLE_CLASS : uint
		{
			// Token: 0x04000097 RID: 151
			FileBasicInfo,
			// Token: 0x04000098 RID: 152
			FileStandardInfo,
			// Token: 0x04000099 RID: 153
			FileNameInfo,
			// Token: 0x0400009A RID: 154
			FileRenameInfo,
			// Token: 0x0400009B RID: 155
			FileDispositionInfo,
			// Token: 0x0400009C RID: 156
			FileAllocationInfo,
			// Token: 0x0400009D RID: 157
			FileEndOfFileInfo,
			// Token: 0x0400009E RID: 158
			FileStreamInfo,
			// Token: 0x0400009F RID: 159
			FileCompressionInfo,
			// Token: 0x040000A0 RID: 160
			FileAttributeTagInfo,
			// Token: 0x040000A1 RID: 161
			FileIdBothDirectoryInfo,
			// Token: 0x040000A2 RID: 162
			FileIdBothDirectoryRestartInfo,
			// Token: 0x040000A3 RID: 163
			FileIoPriorityHintInfo,
			// Token: 0x040000A4 RID: 164
			FileRemoteProtocolInfo,
			// Token: 0x040000A5 RID: 165
			FileFullDirectoryInfo,
			// Token: 0x040000A6 RID: 166
			FileFullDirectoryRestartInfo
		}

		// Token: 0x02000012 RID: 18
		[StructLayout(2)]
		public struct FILE_TIME
		{
			// Token: 0x0600004F RID: 79 RVA: 0x0000402C File Offset: 0x0000222C
			[CallerCount(0)]
			public unsafe long ToTicks()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.FILE_TIME.NativeMethodInfoPtr_ToTicks_Internal_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000050 RID: 80 RVA: 0x00004070 File Offset: 0x00002270
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1186343, RefRangeEnd = 1186347, XrefRangeStart = 1186339, XrefRangeEnd = 1186343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DateTimeOffset ToDateTimeOffset()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.FILE_TIME.NativeMethodInfoPtr_ToDateTimeOffset_Internal_DateTimeOffset_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000051 RID: 81 RVA: 0x000040B4 File Offset: 0x000022B4
			// Note: this type is marked as 'beforefieldinit'.
			static FILE_TIME()
			{
				Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "FILE_TIME");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr);
				Interop.Kernel32.FILE_TIME.NativeFieldInfoPtr_dwLowDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr, "dwLowDateTime");
				Interop.Kernel32.FILE_TIME.NativeFieldInfoPtr_dwHighDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr, "dwHighDateTime");
				Interop.Kernel32.FILE_TIME.NativeMethodInfoPtr_ToTicks_Internal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr, 100663343);
				Interop.Kernel32.FILE_TIME.NativeMethodInfoPtr_ToDateTimeOffset_Internal_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr, 100663344);
			}

			// Token: 0x06000052 RID: 82 RVA: 0x0000412F File Offset: 0x0000232F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.FILE_TIME>.NativeClassPtr, ref this));
			}

			// Token: 0x040000A7 RID: 167
			private static readonly IntPtr NativeFieldInfoPtr_dwLowDateTime;

			// Token: 0x040000A8 RID: 168
			private static readonly IntPtr NativeFieldInfoPtr_dwHighDateTime;

			// Token: 0x040000A9 RID: 169
			private static readonly IntPtr NativeMethodInfoPtr_ToTicks_Internal_Int64_0;

			// Token: 0x040000AA RID: 170
			private static readonly IntPtr NativeMethodInfoPtr_ToDateTimeOffset_Internal_DateTimeOffset_0;

			// Token: 0x040000AB RID: 171
			[FieldOffset(0)]
			public uint dwLowDateTime;

			// Token: 0x040000AC RID: 172
			[FieldOffset(4)]
			public uint dwHighDateTime;
		}

		// Token: 0x02000013 RID: 19
		public enum FINDEX_INFO_LEVELS : uint
		{
			// Token: 0x040000AE RID: 174
			FindExInfoStandard,
			// Token: 0x040000AF RID: 175
			FindExInfoBasic,
			// Token: 0x040000B0 RID: 176
			FindExInfoMaxInfoLevel
		}

		// Token: 0x02000014 RID: 20
		public enum FINDEX_SEARCH_OPS : uint
		{
			// Token: 0x040000B2 RID: 178
			FindExSearchNameMatch,
			// Token: 0x040000B3 RID: 179
			FindExSearchLimitToDirectories,
			// Token: 0x040000B4 RID: 180
			FindExSearchLimitToDevices,
			// Token: 0x040000B5 RID: 181
			FindExSearchMaxSearchOp
		}

		// Token: 0x02000015 RID: 21
		public enum GET_FILEEX_INFO_LEVELS : uint
		{
			// Token: 0x040000B7 RID: 183
			GetFileExInfoStandard,
			// Token: 0x040000B8 RID: 184
			GetFileExMaxInfoLevel
		}

		// Token: 0x02000016 RID: 22
		[StructLayout(2)]
		public struct SECURITY_ATTRIBUTES
		{
			// Token: 0x06000053 RID: 83 RVA: 0x00004144 File Offset: 0x00002344
			// Note: this type is marked as 'beforefieldinit'.
			static SECURITY_ATTRIBUTES()
			{
				Il2CppClassPointerStore<Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "SECURITY_ATTRIBUTES");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr);
				Interop.Kernel32.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_nLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, "nLength");
				Interop.Kernel32.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_lpSecurityDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, "lpSecurityDescriptor");
				Interop.Kernel32.SECURITY_ATTRIBUTES.NativeFieldInfoPtr_bInheritHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, "bInheritHandle");
			}

			// Token: 0x06000054 RID: 84 RVA: 0x000041AB File Offset: 0x000023AB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.SECURITY_ATTRIBUTES>.NativeClassPtr, ref this));
			}

			// Token: 0x040000B9 RID: 185
			private static readonly IntPtr NativeFieldInfoPtr_nLength;

			// Token: 0x040000BA RID: 186
			private static readonly IntPtr NativeFieldInfoPtr_lpSecurityDescriptor;

			// Token: 0x040000BB RID: 187
			private static readonly IntPtr NativeFieldInfoPtr_bInheritHandle;

			// Token: 0x040000BC RID: 188
			[FieldOffset(0)]
			public uint nLength;

			// Token: 0x040000BD RID: 189
			[FieldOffset(8)]
			public IntPtr lpSecurityDescriptor;

			// Token: 0x040000BE RID: 190
			[FieldOffset(16)]
			public Interop.EnumNInternalSealedvaFATR3v0 bInheritHandle;
		}

		// Token: 0x02000017 RID: 23
		[StructLayout(2)]
		public struct WIN32_FILE_ATTRIBUTE_DATA
		{
			// Token: 0x06000055 RID: 85 RVA: 0x000041C0 File Offset: 0x000023C0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1186347, RefRangeEnd = 1186348, XrefRangeStart = 1186347, XrefRangeEnd = 1186347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void PopulateFrom(ref Interop.Kernel32.WIN32_FIND_DATA findData)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &findData;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeMethodInfoPtr_PopulateFrom_Internal_Void_byref_WIN32_FIND_DATA_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000056 RID: 86 RVA: 0x00004208 File Offset: 0x00002408
			// Note: this type is marked as 'beforefieldinit'.
			static WIN32_FILE_ATTRIBUTE_DATA()
			{
				Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.Kernel32>.NativeClassPtr, "WIN32_FILE_ATTRIBUTE_DATA");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr);
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeFieldInfoPtr_dwFileAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, "dwFileAttributes");
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeFieldInfoPtr_ftCreationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, "ftCreationTime");
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeFieldInfoPtr_ftLastAccessTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, "ftLastAccessTime");
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeFieldInfoPtr_ftLastWriteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, "ftLastWriteTime");
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeFieldInfoPtr_nFileSizeHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, "nFileSizeHigh");
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeFieldInfoPtr_nFileSizeLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, "nFileSizeLow");
				Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA.NativeMethodInfoPtr_PopulateFrom_Internal_Void_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, 100663345);
			}

			// Token: 0x06000057 RID: 87 RVA: 0x000042BF File Offset: 0x000024BF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA>.NativeClassPtr, ref this));
			}

			// Token: 0x040000BF RID: 191
			private static readonly IntPtr NativeFieldInfoPtr_dwFileAttributes;

			// Token: 0x040000C0 RID: 192
			private static readonly IntPtr NativeFieldInfoPtr_ftCreationTime;

			// Token: 0x040000C1 RID: 193
			private static readonly IntPtr NativeFieldInfoPtr_ftLastAccessTime;

			// Token: 0x040000C2 RID: 194
			private static readonly IntPtr NativeFieldInfoPtr_ftLastWriteTime;

			// Token: 0x040000C3 RID: 195
			private static readonly IntPtr NativeFieldInfoPtr_nFileSizeHigh;

			// Token: 0x040000C4 RID: 196
			private static readonly IntPtr NativeFieldInfoPtr_nFileSizeLow;

			// Token: 0x040000C5 RID: 197
			private static readonly IntPtr NativeMethodInfoPtr_PopulateFrom_Internal_Void_byref_WIN32_FIND_DATA_0;

			// Token: 0x040000C6 RID: 198
			[FieldOffset(0)]
			public int dwFileAttributes;

			// Token: 0x040000C7 RID: 199
			[FieldOffset(4)]
			public Interop.Kernel32.FILE_TIME ftCreationTime;

			// Token: 0x040000C8 RID: 200
			[FieldOffset(12)]
			public Interop.Kernel32.FILE_TIME ftLastAccessTime;

			// Token: 0x040000C9 RID: 201
			[FieldOffset(20)]
			public Interop.Kernel32.FILE_TIME ftLastWriteTime;

			// Token: 0x040000CA RID: 202
			[FieldOffset(28)]
			public uint nFileSizeHigh;

			// Token: 0x040000CB RID: 203
			[FieldOffset(32)]
			public uint nFileSizeLow;
		}
	}

	// Token: 0x02000018 RID: 24
	public class BCrypt : Object
	{
		// Token: 0x06000058 RID: 88 RVA: 0x000042D4 File Offset: 0x000024D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186630, XrefRangeEnd = 1186632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Interop.BCrypt.EnumNInternalSealedvaST5vSTSTSTUnique BCryptGenRandom(IntPtr hAlgorithm, byte* pbBuffer, int cbBuffer, int dwFlags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hAlgorithm;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pbBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbBuffer;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwFlags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.BCrypt.NativeMethodInfoPtr_BCryptGenRandom_Internal_Static_EnumNInternalSealedvaST5vSTSTSTUnique_IntPtr_ptr_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004365 File Offset: 0x00002565
		// Note: this type is marked as 'beforefieldinit'.
		static BCrypt()
		{
			Il2CppClassPointerStore<Interop.BCrypt>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "BCrypt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.BCrypt>.NativeClassPtr);
			Interop.BCrypt.NativeMethodInfoPtr_BCryptGenRandom_Internal_Static_EnumNInternalSealedvaST5vSTSTSTUnique_IntPtr_ptr_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.BCrypt>.NativeClassPtr, 100663346);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000215C File Offset: 0x0000035C
		public BCrypt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_BCryptGenRandom_Internal_Static_EnumNInternalSealedvaST5vSTSTSTUnique_IntPtr_ptr_Byte_Int32_Int32_0;

		// Token: 0x02000019 RID: 25
		[ObfuscatedName("Interop/BCrypt/NTSTATUS")]
		public enum EnumNInternalSealedvaST5vSTSTSTUnique : uint
		{
			// Token: 0x040000CE RID: 206
			STATUS_SUCCESS,
			// Token: 0x040000CF RID: 207
			STATUS_NOT_FOUND = 3221226021U,
			// Token: 0x040000D0 RID: 208
			STATUS_INVALID_PARAMETER = 3221225485U,
			// Token: 0x040000D1 RID: 209
			STATUS_NO_MEMORY = 3221225495U
		}
	}

	// Token: 0x0200001A RID: 26
	public class User32 : Object
	{
		// Token: 0x0600005B RID: 91 RVA: 0x0000439C File Offset: 0x0000259C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186639, RefRangeEnd = 1186640, XrefRangeStart = 1186632, XrefRangeEnd = 1186639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LoadString(SafeLibraryHandle handle, int id, [Out] StringBuilder buffer, int bufferLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLength;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.User32.NativeMethodInfoPtr_LoadString_Internal_Static_Int32_SafeLibraryHandle_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*buffer = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00004449 File Offset: 0x00002649
		// Note: this type is marked as 'beforefieldinit'.
		static User32()
		{
			Il2CppClassPointerStore<Interop.User32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "User32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.User32>.NativeClassPtr);
			Interop.User32.NativeMethodInfoPtr_LoadString_Internal_Static_Int32_SafeLibraryHandle_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.User32>.NativeClassPtr, 100663347);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000215C File Offset: 0x0000035C
		public User32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_LoadString_Internal_Static_Int32_SafeLibraryHandle_Int32_StringBuilder_Int32_0;
	}

	// Token: 0x0200001B RID: 27
	[ObfuscatedName("Interop/BOOL")]
	public enum EnumNInternalSealedvaFATR3v0
	{
		// Token: 0x040000D4 RID: 212
		EnumValue0,
		// Token: 0x040000D5 RID: 213
		EnumValue1
	}

	// Token: 0x0200001C RID: 28
	[ObfuscatedName("Interop/BOOLEAN")]
	public enum EnumNInternalSealedvaFATR3v1 : byte
	{
		// Token: 0x040000D7 RID: 215
		EnumValue0,
		// Token: 0x040000D8 RID: 216
		EnumValue1
	}

	// Token: 0x0200001D RID: 29
	[StructLayout(2)]
	public struct LongFileTime
	{
		// Token: 0x0600005E RID: 94 RVA: 0x0000447D File Offset: 0x0000267D
		// Note: this type is marked as 'beforefieldinit'.
		static LongFileTime()
		{
			Il2CppClassPointerStore<Interop.LongFileTime>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "LongFileTime");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.LongFileTime>.NativeClassPtr);
			Interop.LongFileTime.NativeFieldInfoPtr_TicksSince1601 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.LongFileTime>.NativeClassPtr, "TicksSince1601");
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000044B1 File Offset: 0x000026B1
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.LongFileTime>.NativeClassPtr, ref this));
		}

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_TicksSince1601;

		// Token: 0x040000DA RID: 218
		[FieldOffset(0)]
		public long TicksSince1601;
	}

	// Token: 0x0200001E RID: 30
	[StructLayout(2)]
	public struct UNICODE_STRING
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000044C4 File Offset: 0x000026C4
		// Note: this type is marked as 'beforefieldinit'.
		static UNICODE_STRING()
		{
			Il2CppClassPointerStore<Interop.UNICODE_STRING>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "UNICODE_STRING");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.UNICODE_STRING>.NativeClassPtr);
			Interop.UNICODE_STRING.NativeFieldInfoPtr_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.UNICODE_STRING>.NativeClassPtr, "Length");
			Interop.UNICODE_STRING.NativeFieldInfoPtr_MaximumLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.UNICODE_STRING>.NativeClassPtr, "MaximumLength");
			Interop.UNICODE_STRING.NativeFieldInfoPtr_Buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.UNICODE_STRING>.NativeClassPtr, "Buffer");
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000452B File Offset: 0x0000272B
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.UNICODE_STRING>.NativeClassPtr, ref this));
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_Length;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_MaximumLength;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_Buffer;

		// Token: 0x040000DE RID: 222
		[FieldOffset(0)]
		public ushort Length;

		// Token: 0x040000DF RID: 223
		[FieldOffset(2)]
		public ushort MaximumLength;

		// Token: 0x040000E0 RID: 224
		[FieldOffset(8)]
		public IntPtr Buffer;
	}

	// Token: 0x0200001F RID: 31
	public class NtDll : Object
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00004540 File Offset: 0x00002740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186655, XrefRangeEnd = 1186657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NtCreateFile(out IntPtr FileHandle, Interop.NtDll.DesiredAccess DesiredAccess, ref Interop.NtDll.OBJECT_ATTRIBUTES ObjectAttributes, out Interop.NtDll.IO_STATUS_BLOCK IoStatusBlock, long* AllocationSize, FileAttributes FileAttributes, FileShare ShareAccess, Interop.NtDll.CreateDisposition CreateDisposition, Interop.NtDll.CreateOptions CreateOptions, void* EaBuffer, uint EaLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &FileHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref DesiredAccess;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ObjectAttributes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &IoStatusBlock;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(AllocationSize);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref FileAttributes;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ShareAccess;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref CreateDisposition;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref CreateOptions;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(EaBuffer);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref EaLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.NativeMethodInfoPtr_NtCreateFile_Private_Static_Int32_byref_IntPtr_DesiredAccess_byref_OBJECT_ATTRIBUTES_byref_IO_STATUS_BLOCK_ptr_Int64_FileAttributes_FileShare_CreateDisposition_CreateOptions_ptr_Void_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004664 File Offset: 0x00002864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186668, RefRangeEnd = 1186669, XrefRangeStart = 1186657, XrefRangeEnd = 1186668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ValueTuple<int, IntPtr> CreateFile(ReadOnlySpan<char> path, IntPtr rootDirectory, Interop.NtDll.CreateDisposition createDisposition, Interop.NtDll.DesiredAccess desiredAccess = Interop.NtDll.DesiredAccess.EnumValue1048576 | Interop.NtDll.DesiredAccess.FILE_GENERIC_READ, FileShare shareAccess = FileShare.Read | FileShare.Write | FileShare.Delete, FileAttributes fileAttributes = (FileAttributes)0, Interop.NtDll.CreateOptions createOptions = Interop.NtDll.CreateOptions.FILE_SYNCHRONOUS_IO_NONALERT, Interop.NtDll.ObjectAttributes objectAttributes = Interop.NtDll.ObjectAttributes.OBJ_CASE_INSENSITIVE)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rootDirectory;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createDisposition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredAccess;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shareAccess;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fileAttributes;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createOptions;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectAttributes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.NativeMethodInfoPtr_CreateFile_Internal_Static_ValueTuple_2_Int32_IntPtr_ReadOnlySpan_1_Char_IntPtr_CreateDisposition_DesiredAccess_FileShare_FileAttributes_CreateOptions_ObjectAttributes_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<int, IntPtr>(intPtr);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004744 File Offset: 0x00002944
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186671, RefRangeEnd = 1186672, XrefRangeStart = 1186669, XrefRangeEnd = 1186671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NtQueryDirectoryFile(IntPtr FileHandle, IntPtr Event, IntPtr ApcRoutine, IntPtr ApcContext, out Interop.NtDll.IO_STATUS_BLOCK IoStatusBlock, IntPtr FileInformation, uint Length, Interop.NtDll.FILE_INFORMATION_CLASS FileInformationClass, Interop.EnumNInternalSealedvaFATR3v1 ReturnSingleEntry, Interop.UNICODE_STRING* FileName, Interop.EnumNInternalSealedvaFATR3v1 RestartScan)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref FileHandle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Event;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ApcRoutine;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ApcContext;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &IoStatusBlock;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref FileInformation;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Length;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref FileInformationClass;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ReturnSingleEntry;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(FileName);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref RestartScan;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.NativeMethodInfoPtr_NtQueryDirectoryFile_Public_Static_Int32_IntPtr_IntPtr_IntPtr_IntPtr_byref_IO_STATUS_BLOCK_IntPtr_UInt32_FILE_INFORMATION_CLASS_EnumNInternalSealedvaFATR3v1_ptr_UNICODE_STRING_EnumNInternalSealedvaFATR3v1_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004860 File Offset: 0x00002A60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186674, RefRangeEnd = 1186675, XrefRangeStart = 1186672, XrefRangeEnd = 1186674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint RtlNtStatusToDosError(int Status)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Status;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.NativeMethodInfoPtr_RtlNtStatusToDosError_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000048B4 File Offset: 0x00002AB4
		// Note: this type is marked as 'beforefieldinit'.
		static NtDll()
		{
			Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "NtDll");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr);
			Interop.NtDll.NativeMethodInfoPtr_NtCreateFile_Private_Static_Int32_byref_IntPtr_DesiredAccess_byref_OBJECT_ATTRIBUTES_byref_IO_STATUS_BLOCK_ptr_Int64_FileAttributes_FileShare_CreateDisposition_CreateOptions_ptr_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, 100663348);
			Interop.NtDll.NativeMethodInfoPtr_CreateFile_Internal_Static_ValueTuple_2_Int32_IntPtr_ReadOnlySpan_1_Char_IntPtr_CreateDisposition_DesiredAccess_FileShare_FileAttributes_CreateOptions_ObjectAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, 100663349);
			Interop.NtDll.NativeMethodInfoPtr_NtQueryDirectoryFile_Public_Static_Int32_IntPtr_IntPtr_IntPtr_IntPtr_byref_IO_STATUS_BLOCK_IntPtr_UInt32_FILE_INFORMATION_CLASS_EnumNInternalSealedvaFATR3v1_ptr_UNICODE_STRING_EnumNInternalSealedvaFATR3v1_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, 100663350);
			Interop.NtDll.NativeMethodInfoPtr_RtlNtStatusToDosError_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, 100663351);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x0000215C File Offset: 0x0000035C
		public NtDll(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_NtCreateFile_Private_Static_Int32_byref_IntPtr_DesiredAccess_byref_OBJECT_ATTRIBUTES_byref_IO_STATUS_BLOCK_ptr_Int64_FileAttributes_FileShare_CreateDisposition_CreateOptions_ptr_Void_UInt32_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_CreateFile_Internal_Static_ValueTuple_2_Int32_IntPtr_ReadOnlySpan_1_Char_IntPtr_CreateDisposition_DesiredAccess_FileShare_FileAttributes_CreateOptions_ObjectAttributes_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_NtQueryDirectoryFile_Public_Static_Int32_IntPtr_IntPtr_IntPtr_IntPtr_byref_IO_STATUS_BLOCK_IntPtr_UInt32_FILE_INFORMATION_CLASS_EnumNInternalSealedvaFATR3v1_ptr_UNICODE_STRING_EnumNInternalSealedvaFATR3v1_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_RtlNtStatusToDosError_Public_Static_UInt32_Int32_0;

		// Token: 0x02000020 RID: 32
		[StructLayout(2, CharSet = 3)]
		public struct FILE_FULL_DIR_INFORMATION
		{
			// Token: 0x17000003 RID: 3
			// (get) Token: 0x06000068 RID: 104 RVA: 0x00004930 File Offset: 0x00002B30
			public unsafe ReadOnlySpan<char> FileName
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 1186643, RefRangeEnd = 1186654, XrefRangeStart = 1186640, XrefRangeEnd = 1186643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeMethodInfoPtr_get_FileName_Public_get_ReadOnlySpan_1_Char_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ReadOnlySpan<char>(intPtr);
				}
			}

			// Token: 0x06000069 RID: 105 RVA: 0x0000496C File Offset: 0x00002B6C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1186654, RefRangeEnd = 1186655, XrefRangeStart = 1186654, XrefRangeEnd = 1186654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Interop.NtDll.FILE_FULL_DIR_INFORMATION* GetNextInfo(Interop.NtDll.FILE_FULL_DIR_INFORMATION* info)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeMethodInfoPtr_GetNextInfo_Public_Static_ptr_FILE_FULL_DIR_INFORMATION_ptr_FILE_FULL_DIR_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Interop.NtDll.FILE_FULL_DIR_INFORMATION*>(intPtr3) : null;
				}
			}

			// Token: 0x0600006A RID: 106 RVA: 0x000049CC File Offset: 0x00002BCC
			// Note: this type is marked as 'beforefieldinit'.
			static FILE_FULL_DIR_INFORMATION()
			{
				Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, "FILE_FULL_DIR_INFORMATION");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr);
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_NextEntryOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "NextEntryOffset");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_FileIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "FileIndex");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_CreationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "CreationTime");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_LastAccessTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "LastAccessTime");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_LastWriteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "LastWriteTime");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_ChangeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "ChangeTime");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_EndOfFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "EndOfFile");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_AllocationSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "AllocationSize");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_FileAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "FileAttributes");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_FileNameLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "FileNameLength");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr_EaSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "EaSize");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeFieldInfoPtr__fileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, "_fileName");
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeMethodInfoPtr_get_FileName_Public_get_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, 100663352);
				Interop.NtDll.FILE_FULL_DIR_INFORMATION.NativeMethodInfoPtr_GetNextInfo_Public_Static_ptr_FILE_FULL_DIR_INFORMATION_ptr_FILE_FULL_DIR_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, 100663353);
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00004B0F File Offset: 0x00002D0F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.NtDll.FILE_FULL_DIR_INFORMATION>.NativeClassPtr, ref this));
			}

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeFieldInfoPtr_NextEntryOffset;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeFieldInfoPtr_FileIndex;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeFieldInfoPtr_CreationTime;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeFieldInfoPtr_LastAccessTime;

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeFieldInfoPtr_LastWriteTime;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_ChangeTime;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr_EndOfFile;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr_AllocationSize;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeFieldInfoPtr_FileAttributes;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeFieldInfoPtr_FileNameLength;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeFieldInfoPtr_EaSize;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeFieldInfoPtr__fileName;

			// Token: 0x040000F1 RID: 241
			private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_ReadOnlySpan_1_Char_0;

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeMethodInfoPtr_GetNextInfo_Public_Static_ptr_FILE_FULL_DIR_INFORMATION_ptr_FILE_FULL_DIR_INFORMATION_0;

			// Token: 0x040000F3 RID: 243
			[FieldOffset(0)]
			public uint NextEntryOffset;

			// Token: 0x040000F4 RID: 244
			[FieldOffset(4)]
			public uint FileIndex;

			// Token: 0x040000F5 RID: 245
			[FieldOffset(8)]
			public Interop.LongFileTime CreationTime;

			// Token: 0x040000F6 RID: 246
			[FieldOffset(16)]
			public Interop.LongFileTime LastAccessTime;

			// Token: 0x040000F7 RID: 247
			[FieldOffset(24)]
			public Interop.LongFileTime LastWriteTime;

			// Token: 0x040000F8 RID: 248
			[FieldOffset(32)]
			public Interop.LongFileTime ChangeTime;

			// Token: 0x040000F9 RID: 249
			[FieldOffset(40)]
			public long EndOfFile;

			// Token: 0x040000FA RID: 250
			[FieldOffset(48)]
			public long AllocationSize;

			// Token: 0x040000FB RID: 251
			[FieldOffset(56)]
			public FileAttributes FileAttributes;

			// Token: 0x040000FC RID: 252
			[FieldOffset(60)]
			public uint FileNameLength;

			// Token: 0x040000FD RID: 253
			[FieldOffset(64)]
			public uint EaSize;

			// Token: 0x040000FE RID: 254
			[FieldOffset(68)]
			public char _fileName;
		}

		// Token: 0x02000021 RID: 33
		public enum FILE_INFORMATION_CLASS : uint
		{
			// Token: 0x04000100 RID: 256
			FileDirectoryInformation = 1U,
			// Token: 0x04000101 RID: 257
			FileFullDirectoryInformation,
			// Token: 0x04000102 RID: 258
			FileBothDirectoryInformation,
			// Token: 0x04000103 RID: 259
			FileBasicInformation,
			// Token: 0x04000104 RID: 260
			FileStandardInformation,
			// Token: 0x04000105 RID: 261
			FileInternalInformation,
			// Token: 0x04000106 RID: 262
			FileEaInformation,
			// Token: 0x04000107 RID: 263
			FileAccessInformation,
			// Token: 0x04000108 RID: 264
			FileNameInformation,
			// Token: 0x04000109 RID: 265
			FileRenameInformation,
			// Token: 0x0400010A RID: 266
			FileLinkInformation,
			// Token: 0x0400010B RID: 267
			FileNamesInformation,
			// Token: 0x0400010C RID: 268
			FileDispositionInformation,
			// Token: 0x0400010D RID: 269
			FilePositionInformation,
			// Token: 0x0400010E RID: 270
			FileFullEaInformation,
			// Token: 0x0400010F RID: 271
			FileModeInformation,
			// Token: 0x04000110 RID: 272
			FileAlignmentInformation,
			// Token: 0x04000111 RID: 273
			FileAllInformation,
			// Token: 0x04000112 RID: 274
			FileAllocationInformation,
			// Token: 0x04000113 RID: 275
			FileEndOfFileInformation,
			// Token: 0x04000114 RID: 276
			FileAlternateNameInformation,
			// Token: 0x04000115 RID: 277
			FileStreamInformation,
			// Token: 0x04000116 RID: 278
			FilePipeInformation,
			// Token: 0x04000117 RID: 279
			FilePipeLocalInformation,
			// Token: 0x04000118 RID: 280
			FilePipeRemoteInformation,
			// Token: 0x04000119 RID: 281
			FileMailslotQueryInformation,
			// Token: 0x0400011A RID: 282
			FileMailslotSetInformation,
			// Token: 0x0400011B RID: 283
			FileCompressionInformation,
			// Token: 0x0400011C RID: 284
			FileObjectIdInformation,
			// Token: 0x0400011D RID: 285
			FileCompletionInformation,
			// Token: 0x0400011E RID: 286
			FileMoveClusterInformation,
			// Token: 0x0400011F RID: 287
			FileQuotaInformation,
			// Token: 0x04000120 RID: 288
			FileReparsePointInformation,
			// Token: 0x04000121 RID: 289
			FileNetworkOpenInformation,
			// Token: 0x04000122 RID: 290
			FileAttributeTagInformation,
			// Token: 0x04000123 RID: 291
			FileTrackingInformation,
			// Token: 0x04000124 RID: 292
			FileIdBothDirectoryInformation,
			// Token: 0x04000125 RID: 293
			FileIdFullDirectoryInformation,
			// Token: 0x04000126 RID: 294
			FileValidDataLengthInformation,
			// Token: 0x04000127 RID: 295
			FileShortNameInformation,
			// Token: 0x04000128 RID: 296
			FileIoCompletionNotificationInformation,
			// Token: 0x04000129 RID: 297
			FileIoStatusBlockRangeInformation,
			// Token: 0x0400012A RID: 298
			FileIoPriorityHintInformation,
			// Token: 0x0400012B RID: 299
			FileSfioReserveInformation,
			// Token: 0x0400012C RID: 300
			FileSfioVolumeInformation,
			// Token: 0x0400012D RID: 301
			FileHardLinkInformation,
			// Token: 0x0400012E RID: 302
			FileProcessIdsUsingFileInformation,
			// Token: 0x0400012F RID: 303
			FileNormalizedNameInformation,
			// Token: 0x04000130 RID: 304
			FileNetworkPhysicalNameInformation,
			// Token: 0x04000131 RID: 305
			FileIdGlobalTxDirectoryInformation,
			// Token: 0x04000132 RID: 306
			FileIsRemoteDeviceInformation,
			// Token: 0x04000133 RID: 307
			FileUnusedInformation,
			// Token: 0x04000134 RID: 308
			FileNumaNodeInformation,
			// Token: 0x04000135 RID: 309
			FileStandardLinkInformation,
			// Token: 0x04000136 RID: 310
			FileRemoteProtocolInformation,
			// Token: 0x04000137 RID: 311
			FileRenameInformationBypassAccessCheck,
			// Token: 0x04000138 RID: 312
			FileLinkInformationBypassAccessCheck,
			// Token: 0x04000139 RID: 313
			FileVolumeNameInformation,
			// Token: 0x0400013A RID: 314
			FileIdInformation,
			// Token: 0x0400013B RID: 315
			FileIdExtdDirectoryInformation,
			// Token: 0x0400013C RID: 316
			FileReplaceCompletionInformation,
			// Token: 0x0400013D RID: 317
			FileHardLinkFullIdInformation,
			// Token: 0x0400013E RID: 318
			FileIdExtdBothDirectoryInformation,
			// Token: 0x0400013F RID: 319
			FileDispositionInformationEx,
			// Token: 0x04000140 RID: 320
			FileRenameInformationEx,
			// Token: 0x04000141 RID: 321
			FileRenameInformationExBypassAccessCheck,
			// Token: 0x04000142 RID: 322
			FileDesiredStorageClassInformation,
			// Token: 0x04000143 RID: 323
			FileStatInformation
		}

		// Token: 0x02000022 RID: 34
		[StructLayout(2)]
		public struct IO_STATUS_BLOCK
		{
			// Token: 0x0600006C RID: 108 RVA: 0x00004B24 File Offset: 0x00002D24
			// Note: this type is marked as 'beforefieldinit'.
			static IO_STATUS_BLOCK()
			{
				Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, "IO_STATUS_BLOCK");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK>.NativeClassPtr);
				Interop.NtDll.IO_STATUS_BLOCK.NativeFieldInfoPtr_Status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK>.NativeClassPtr, "Status");
				Interop.NtDll.IO_STATUS_BLOCK.NativeFieldInfoPtr_Information = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK>.NativeClassPtr, "Information");
			}

			// Token: 0x0600006D RID: 109 RVA: 0x00004B77 File Offset: 0x00002D77
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK>.NativeClassPtr, ref this));
			}

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeFieldInfoPtr_Status;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeFieldInfoPtr_Information;

			// Token: 0x04000146 RID: 326
			[FieldOffset(0)]
			public Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS Status;

			// Token: 0x04000147 RID: 327
			[FieldOffset(8)]
			public IntPtr Information;

			// Token: 0x02000023 RID: 35
			[StructLayout(2)]
			public struct IO_STATUS
			{
				// Token: 0x0600006E RID: 110 RVA: 0x00004B8C File Offset: 0x00002D8C
				// Note: this type is marked as 'beforefieldinit'.
				static IO_STATUS()
				{
					Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK>.NativeClassPtr, "IO_STATUS");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS>.NativeClassPtr);
					Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS.NativeFieldInfoPtr_Status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS>.NativeClassPtr, "Status");
					Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS.NativeFieldInfoPtr_Pointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS>.NativeClassPtr, "Pointer");
				}

				// Token: 0x0600006F RID: 111 RVA: 0x00004BDF File Offset: 0x00002DDF
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.NtDll.IO_STATUS_BLOCK.IO_STATUS>.NativeClassPtr, ref this));
				}

				// Token: 0x04000148 RID: 328
				private static readonly IntPtr NativeFieldInfoPtr_Status;

				// Token: 0x04000149 RID: 329
				private static readonly IntPtr NativeFieldInfoPtr_Pointer;

				// Token: 0x0400014A RID: 330
				[FieldOffset(0)]
				public uint Status;

				// Token: 0x0400014B RID: 331
				[FieldOffset(0)]
				public IntPtr Pointer;
			}
		}

		// Token: 0x02000024 RID: 36
		[StructLayout(2)]
		public struct OBJECT_ATTRIBUTES
		{
			// Token: 0x06000070 RID: 112 RVA: 0x00004BF4 File Offset: 0x00002DF4
			[CallerCount(0)]
			public unsafe OBJECT_ATTRIBUTES(Interop.UNICODE_STRING* objectName, Interop.NtDll.ObjectAttributes attributes, IntPtr rootDirectory)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectName);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attributes;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rootDirectory;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NtDll.OBJECT_ATTRIBUTES.NativeMethodInfoPtr__ctor_Public_Void_ptr_UNICODE_STRING_ObjectAttributes_IntPtr_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000071 RID: 113 RVA: 0x00004C64 File Offset: 0x00002E64
			// Note: this type is marked as 'beforefieldinit'.
			static OBJECT_ATTRIBUTES()
			{
				Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop.NtDll>.NativeClassPtr, "OBJECT_ATTRIBUTES");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr);
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeFieldInfoPtr_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, "Length");
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeFieldInfoPtr_RootDirectory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, "RootDirectory");
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeFieldInfoPtr_ObjectName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, "ObjectName");
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeFieldInfoPtr_Attributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, "Attributes");
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeFieldInfoPtr_SecurityDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, "SecurityDescriptor");
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeFieldInfoPtr_SecurityQualityOfService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, "SecurityQualityOfService");
				Interop.NtDll.OBJECT_ATTRIBUTES.NativeMethodInfoPtr__ctor_Public_Void_ptr_UNICODE_STRING_ObjectAttributes_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, 100663354);
			}

			// Token: 0x06000072 RID: 114 RVA: 0x00004D1B File Offset: 0x00002F1B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Interop.NtDll.OBJECT_ATTRIBUTES>.NativeClassPtr, ref this));
			}

			// Token: 0x0400014C RID: 332
			private static readonly IntPtr NativeFieldInfoPtr_Length;

			// Token: 0x0400014D RID: 333
			private static readonly IntPtr NativeFieldInfoPtr_RootDirectory;

			// Token: 0x0400014E RID: 334
			private static readonly IntPtr NativeFieldInfoPtr_ObjectName;

			// Token: 0x0400014F RID: 335
			private static readonly IntPtr NativeFieldInfoPtr_Attributes;

			// Token: 0x04000150 RID: 336
			private static readonly IntPtr NativeFieldInfoPtr_SecurityDescriptor;

			// Token: 0x04000151 RID: 337
			private static readonly IntPtr NativeFieldInfoPtr_SecurityQualityOfService;

			// Token: 0x04000152 RID: 338
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_UNICODE_STRING_ObjectAttributes_IntPtr_0;

			// Token: 0x04000153 RID: 339
			[FieldOffset(0)]
			public uint Length;

			// Token: 0x04000154 RID: 340
			[FieldOffset(8)]
			public IntPtr RootDirectory;

			// Token: 0x04000155 RID: 341
			[FieldOffset(16)]
			public IntPtr ObjectName;

			// Token: 0x04000156 RID: 342
			[FieldOffset(24)]
			public Interop.NtDll.ObjectAttributes Attributes;

			// Token: 0x04000157 RID: 343
			[FieldOffset(32)]
			public IntPtr SecurityDescriptor;

			// Token: 0x04000158 RID: 344
			[FieldOffset(40)]
			public IntPtr SecurityQualityOfService;
		}

		// Token: 0x02000025 RID: 37
		[Flags]
		public enum ObjectAttributes : uint
		{
			// Token: 0x0400015A RID: 346
			OBJ_INHERIT = 2U,
			// Token: 0x0400015B RID: 347
			OBJ_PERMANENT = 16U,
			// Token: 0x0400015C RID: 348
			OBJ_EXCLUSIVE = 32U,
			// Token: 0x0400015D RID: 349
			OBJ_CASE_INSENSITIVE = 64U,
			// Token: 0x0400015E RID: 350
			OBJ_OPENIF = 128U,
			// Token: 0x0400015F RID: 351
			OBJ_OPENLINK = 256U
		}

		// Token: 0x02000026 RID: 38
		public enum CreateDisposition : uint
		{
			// Token: 0x04000161 RID: 353
			FILE_SUPERSEDE,
			// Token: 0x04000162 RID: 354
			FILE_OPEN,
			// Token: 0x04000163 RID: 355
			FILE_CREATE,
			// Token: 0x04000164 RID: 356
			FILE_OPEN_IF,
			// Token: 0x04000165 RID: 357
			FILE_OVERWRITE,
			// Token: 0x04000166 RID: 358
			FILE_OVERWRITE_IF
		}

		// Token: 0x02000027 RID: 39
		public enum CreateOptions : uint
		{
			// Token: 0x04000168 RID: 360
			FILE_DIRECTORY_FILE = 1U,
			// Token: 0x04000169 RID: 361
			FILE_WRITE_THROUGH,
			// Token: 0x0400016A RID: 362
			FILE_SEQUENTIAL_ONLY = 4U,
			// Token: 0x0400016B RID: 363
			FILE_NO_INTERMEDIATE_BUFFERING = 8U,
			// Token: 0x0400016C RID: 364
			FILE_SYNCHRONOUS_IO_ALERT = 16U,
			// Token: 0x0400016D RID: 365
			FILE_SYNCHRONOUS_IO_NONALERT = 32U,
			// Token: 0x0400016E RID: 366
			FILE_NON_DIRECTORY_FILE = 64U,
			// Token: 0x0400016F RID: 367
			FILE_CREATE_TREE_CONNECTION = 128U,
			// Token: 0x04000170 RID: 368
			FILE_COMPLETE_IF_OPLOCKED = 256U,
			// Token: 0x04000171 RID: 369
			FILE_NO_EA_KNOWLEDGE = 512U,
			// Token: 0x04000172 RID: 370
			FILE_RANDOM_ACCESS = 2048U,
			// Token: 0x04000173 RID: 371
			FILE_DELETE_ON_CLOSE = 4096U,
			// Token: 0x04000174 RID: 372
			FILE_OPEN_BY_FILE_ID = 8192U,
			// Token: 0x04000175 RID: 373
			FILE_OPEN_FOR_BACKUP_INTENT = 16384U,
			// Token: 0x04000176 RID: 374
			FILE_NO_COMPRESSION = 32768U,
			// Token: 0x04000177 RID: 375
			FILE_OPEN_REQUIRING_OPLOCK = 65536U,
			// Token: 0x04000178 RID: 376
			FILE_DISALLOW_EXCLUSIVE = 131072U,
			// Token: 0x04000179 RID: 377
			FILE_SESSION_AWARE = 262144U,
			// Token: 0x0400017A RID: 378
			FILE_RESERVE_OPFILTER = 1048576U,
			// Token: 0x0400017B RID: 379
			FILE_OPEN_REPARSE_POINT = 2097152U,
			// Token: 0x0400017C RID: 380
			FILE_OPEN_NO_RECALL = 4194304U
		}

		// Token: 0x02000028 RID: 40
		[Flags]
		public enum DesiredAccess : uint
		{
			// Token: 0x0400017E RID: 382
			FILE_READ_DATA = 1U,
			// Token: 0x0400017F RID: 383
			FILE_LIST_DIRECTORY = 1U,
			// Token: 0x04000180 RID: 384
			FILE_WRITE_DATA = 2U,
			// Token: 0x04000181 RID: 385
			FILE_ADD_FILE = 2U,
			// Token: 0x04000182 RID: 386
			FILE_APPEND_DATA = 4U,
			// Token: 0x04000183 RID: 387
			FILE_ADD_SUBDIRECTORY = 4U,
			// Token: 0x04000184 RID: 388
			FILE_CREATE_PIPE_INSTANCE = 4U,
			// Token: 0x04000185 RID: 389
			FILE_READ_EA = 8U,
			// Token: 0x04000186 RID: 390
			FILE_WRITE_EA = 16U,
			// Token: 0x04000187 RID: 391
			FILE_EXECUTE = 32U,
			// Token: 0x04000188 RID: 392
			FILE_TRAVERSE = 32U,
			// Token: 0x04000189 RID: 393
			FILE_DELETE_CHILD = 64U,
			// Token: 0x0400018A RID: 394
			FILE_READ_ATTRIBUTES = 128U,
			// Token: 0x0400018B RID: 395
			FILE_WRITE_ATTRIBUTES = 256U,
			// Token: 0x0400018C RID: 396
			FILE_ALL_ACCESS = 983551U,
			// Token: 0x0400018D RID: 397
			EnumValue65536 = 65536U,
			// Token: 0x0400018E RID: 398
			READ_CONTROL = 131072U,
			// Token: 0x0400018F RID: 399
			WRITE_DAC = 262144U,
			// Token: 0x04000190 RID: 400
			WRITE_OWNER = 524288U,
			// Token: 0x04000191 RID: 401
			EnumValue1048576 = 1048576U,
			// Token: 0x04000192 RID: 402
			STANDARD_RIGHTS_READ = 131072U,
			// Token: 0x04000193 RID: 403
			STANDARD_RIGHTS_WRITE = 131072U,
			// Token: 0x04000194 RID: 404
			STANDARD_RIGHTS_EXECUTE = 131072U,
			// Token: 0x04000195 RID: 405
			FILE_GENERIC_READ = 2147483648U,
			// Token: 0x04000196 RID: 406
			FILE_GENERIC_WRITE = 1073741824U,
			// Token: 0x04000197 RID: 407
			FILE_GENERIC_EXECUTE = 536870912U
		}
	}

	// Token: 0x02000029 RID: 41
	public class Advapi32 : Object
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00004D30 File Offset: 0x00002F30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1186677, RefRangeEnd = 1186680, XrefRangeStart = 1186675, XrefRangeEnd = 1186677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegCloseKey(IntPtr hKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hKey;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegCloseKey_Internal_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004D84 File Offset: 0x00002F84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186688, RefRangeEnd = 1186689, XrefRangeStart = 1186680, XrefRangeEnd = 1186688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegCreateKeyEx(SafeRegistryHandle hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, int samDesired, ref Interop.Kernel32.SECURITY_ATTRIBUTES secAttrs, out SafeRegistryHandle hkResult, out int lpdwDisposition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpSubKey);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Reserved;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpClass);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwOptions;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samDesired;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &secAttrs;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpdwDisposition;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegCreateKeyEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_String_Int32_Int32_byref_SECURITY_ATTRIBUTES_byref_SafeRegistryHandle_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			hkResult = ((intPtr4 == 0) ? null : new SafeRegistryHandle(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004EA0 File Offset: 0x000030A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186695, RefRangeEnd = 1186696, XrefRangeStart = 1186689, XrefRangeEnd = 1186695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegEnumKeyEx(SafeRegistryHandle hKey, int dwIndex, Il2CppStructArray<char> lpName, ref int lpcbName, Il2CppStructArray<int> lpReserved, [Out] StringBuilder lpClass, Il2CppStructArray<int> lpcbClass, Il2CppStructArray<long> lpftLastWriteTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcbName;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpReserved);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbClass);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpftLastWriteTime);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegEnumKeyEx_Internal_Static_Int32_SafeRegistryHandle_Int32_Il2CppStructArray_1_Char_byref_Int32_Il2CppStructArray_1_Int32_StringBuilder_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int64_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*lpClass = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004FB0 File Offset: 0x000031B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186699, RefRangeEnd = 1186701, XrefRangeStart = 1186696, XrefRangeEnd = 1186699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegFlushKey(SafeRegistryHandle hKey)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegFlushKey_Internal_Static_Int32_SafeRegistryHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00005008 File Offset: 0x00003208
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1186709, RefRangeEnd = 1186712, XrefRangeStart = 1186701, XrefRangeEnd = 1186709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegOpenKeyEx(SafeRegistryHandle hKey, string lpSubKey, int ulOptions, int samDesired, out SafeRegistryHandle hkResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpSubKey);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ulOptions;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samDesired;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegOpenKeyEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_Int32_byref_SafeRegistryHandle_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			hkResult = ((intPtr4 == 0) ? null : new SafeRegistryHandle(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x000050D0 File Offset: 0x000032D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1186718, RefRangeEnd = 1186722, XrefRangeStart = 1186712, XrefRangeEnd = 1186718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegQueryInfoKey(SafeRegistryHandle hKey, [Out] StringBuilder lpClass, Il2CppStructArray<int> lpcbClass, IntPtr lpReserved_MustBeZero, ref int lpcSubKeys, Il2CppStructArray<int> lpcbMaxSubKeyLen, Il2CppStructArray<int> lpcbMaxClassLen, ref int lpcValues, Il2CppStructArray<int> lpcbMaxValueNameLen, Il2CppStructArray<int> lpcbMaxValueLen, Il2CppStructArray<int> lpcbSecurityDescriptor, Il2CppStructArray<int> lpftLastWriteTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbClass);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lpReserved_MustBeZero;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcSubKeys;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbMaxSubKeyLen);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbMaxClassLen);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcValues;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbMaxValueNameLen);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbMaxValueLen);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpcbSecurityDescriptor);
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpftLastWriteTime);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegQueryInfoKey_Internal_Static_Int32_SafeRegistryHandle_StringBuilder_Il2CppStructArray_1_Int32_IntPtr_byref_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*lpClass = ((intPtr4 == 0) ? null : new StringBuilder(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00005240 File Offset: 0x00003440
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1186728, RefRangeEnd = 1186732, XrefRangeStart = 1186722, XrefRangeEnd = 1186728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegQueryValueEx(SafeRegistryHandle hKey, string lpValueName, Il2CppStructArray<int> lpReserved, ref int lpType, [Out] Il2CppStructArray<byte> lpData, ref int lpcbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpReserved);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpType;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcbData;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Byte_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*lpData = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00005320 File Offset: 0x00003520
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186735, RefRangeEnd = 1186736, XrefRangeStart = 1186732, XrefRangeEnd = 1186735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegQueryValueEx(SafeRegistryHandle hKey, string lpValueName, Il2CppStructArray<int> lpReserved, ref int lpType, ref int lpData, ref int lpcbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpReserved);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpData;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x000053E4 File Offset: 0x000035E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186739, RefRangeEnd = 1186740, XrefRangeStart = 1186736, XrefRangeEnd = 1186739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegQueryValueEx(SafeRegistryHandle hKey, string lpValueName, Il2CppStructArray<int> lpReserved, ref int lpType, ref long lpData, ref int lpcbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpReserved);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpData;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_byref_Int64_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000054A8 File Offset: 0x000036A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1186746, RefRangeEnd = 1186749, XrefRangeStart = 1186740, XrefRangeEnd = 1186746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegQueryValueEx(SafeRegistryHandle hKey, string lpValueName, Il2CppStructArray<int> lpReserved, ref int lpType, [Out] Il2CppStructArray<char> lpData, ref int lpcbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpReserved);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpType;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpcbData;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Char_byref_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*lpData = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00005588 File Offset: 0x00003788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186752, RefRangeEnd = 1186753, XrefRangeStart = 1186749, XrefRangeEnd = 1186752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegSetValueEx(SafeRegistryHandle hKey, string lpValueName, int Reserved, RegistryValueKind dwType, Il2CppStructArray<byte> lpData, int cbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Reserved;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x0000564C File Offset: 0x0000384C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186756, RefRangeEnd = 1186757, XrefRangeStart = 1186753, XrefRangeEnd = 1186756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegSetValueEx(SafeRegistryHandle hKey, string lpValueName, int Reserved, RegistryValueKind dwType, Il2CppStructArray<char> lpData, int cbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Reserved;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lpData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_Il2CppStructArray_1_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005710 File Offset: 0x00003910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186760, RefRangeEnd = 1186761, XrefRangeStart = 1186757, XrefRangeEnd = 1186760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegSetValueEx(SafeRegistryHandle hKey, string lpValueName, int Reserved, RegistryValueKind dwType, ref int lpData, int cbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Reserved;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpData;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_byref_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000057D0 File Offset: 0x000039D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186764, RefRangeEnd = 1186765, XrefRangeStart = 1186761, XrefRangeEnd = 1186764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegSetValueEx(SafeRegistryHandle hKey, string lpValueName, int Reserved, RegistryValueKind dwType, ref long lpData, int cbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Reserved;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpData;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_byref_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00005890 File Offset: 0x00003A90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186768, RefRangeEnd = 1186769, XrefRangeStart = 1186765, XrefRangeEnd = 1186768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RegSetValueEx(SafeRegistryHandle hKey, string lpValueName, int Reserved, RegistryValueKind dwType, string lpData, int cbData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpValueName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Reserved;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwType;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(lpData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00005954 File Offset: 0x00003B54
		// Note: this type is marked as 'beforefieldinit'.
		static Advapi32()
		{
			Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "Advapi32");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr);
			Interop.Advapi32.NativeMethodInfoPtr_RegCloseKey_Internal_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663355);
			Interop.Advapi32.NativeMethodInfoPtr_RegCreateKeyEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_String_Int32_Int32_byref_SECURITY_ATTRIBUTES_byref_SafeRegistryHandle_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663356);
			Interop.Advapi32.NativeMethodInfoPtr_RegEnumKeyEx_Internal_Static_Int32_SafeRegistryHandle_Int32_Il2CppStructArray_1_Char_byref_Int32_Il2CppStructArray_1_Int32_StringBuilder_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663357);
			Interop.Advapi32.NativeMethodInfoPtr_RegFlushKey_Internal_Static_Int32_SafeRegistryHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663358);
			Interop.Advapi32.NativeMethodInfoPtr_RegOpenKeyEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_Int32_byref_SafeRegistryHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663359);
			Interop.Advapi32.NativeMethodInfoPtr_RegQueryInfoKey_Internal_Static_Int32_SafeRegistryHandle_StringBuilder_Il2CppStructArray_1_Int32_IntPtr_byref_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663360);
			Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663361);
			Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663362);
			Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_byref_Int64_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663363);
			Interop.Advapi32.NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Char_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663364);
			Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663365);
			Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_Il2CppStructArray_1_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663366);
			Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_byref_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663367);
			Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_byref_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663368);
			Interop.Advapi32.NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.Advapi32>.NativeClassPtr, 100663369);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000215C File Offset: 0x0000035C
		public Advapi32(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr_RegCloseKey_Internal_Static_Int32_IntPtr_0;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeMethodInfoPtr_RegCreateKeyEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_String_Int32_Int32_byref_SECURITY_ATTRIBUTES_byref_SafeRegistryHandle_byref_Int32_0;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeMethodInfoPtr_RegEnumKeyEx_Internal_Static_Int32_SafeRegistryHandle_Int32_Il2CppStructArray_1_Char_byref_Int32_Il2CppStructArray_1_Int32_StringBuilder_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int64_0;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_RegFlushKey_Internal_Static_Int32_SafeRegistryHandle_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_RegOpenKeyEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_Int32_byref_SafeRegistryHandle_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_RegQueryInfoKey_Internal_Static_Int32_SafeRegistryHandle_StringBuilder_Il2CppStructArray_1_Int32_IntPtr_byref_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Byte_byref_Int32_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_byref_Int64_byref_Int32_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_RegQueryValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Il2CppStructArray_1_Int32_byref_Int32_Il2CppStructArray_1_Char_byref_Int32_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_Il2CppStructArray_1_Char_Int32_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_byref_Int32_Int32_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_byref_Int64_Int32_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_RegSetValueEx_Internal_Static_Int32_SafeRegistryHandle_String_Int32_RegistryValueKind_String_Int32_0;
	}

	// Token: 0x0200002A RID: 42
	public static class mincore : Object
	{
		// Token: 0x06000084 RID: 132 RVA: 0x00005AAC File Offset: 0x00003CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186769, XrefRangeEnd = 1186771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetProcessHeap()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.mincore.NativeMethodInfoPtr_GetProcessHeap_Internal_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186771, XrefRangeEnd = 1186773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr HeapAlloc(IntPtr hHeap, uint dwFlags, UIntPtr dwBytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hHeap;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwFlags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dwBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.mincore.NativeMethodInfoPtr_HeapAlloc_Internal_Static_IntPtr_IntPtr_UInt32_UIntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00005B6C File Offset: 0x00003D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186781, RefRangeEnd = 1186782, XrefRangeStart = 1186773, XrefRangeEnd = 1186781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeThreadPoolIOHandle CreateThreadpoolIo(SafeHandle fl, IntPtr pfnio, IntPtr context, IntPtr pcbe)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fl);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pfnio;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pcbe;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.mincore.NativeMethodInfoPtr_CreateThreadpoolIo_Internal_Static_SafeThreadPoolIOHandle_SafeHandle_IntPtr_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeThreadPoolIOHandle>(intPtr3) : null;
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00005C04 File Offset: 0x00003E04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186784, RefRangeEnd = 1186785, XrefRangeStart = 1186782, XrefRangeEnd = 1186784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CloseThreadpoolIo(IntPtr pio)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pio;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.mincore.NativeMethodInfoPtr_CloseThreadpoolIo_Internal_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00005C4C File Offset: 0x00003E4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186788, RefRangeEnd = 1186789, XrefRangeStart = 1186785, XrefRangeEnd = 1186788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StartThreadpoolIo(SafeThreadPoolIOHandle pio)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pio);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.mincore.NativeMethodInfoPtr_StartThreadpoolIo_Internal_Static_Void_SafeThreadPoolIOHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00005C98 File Offset: 0x00003E98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186792, RefRangeEnd = 1186793, XrefRangeStart = 1186789, XrefRangeEnd = 1186792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CancelThreadpoolIo(SafeThreadPoolIOHandle pio)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pio);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.mincore.NativeMethodInfoPtr_CancelThreadpoolIo_Internal_Static_Void_SafeThreadPoolIOHandle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00005CE4 File Offset: 0x00003EE4
		// Note: this type is marked as 'beforefieldinit'.
		static mincore()
		{
			Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "mincore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr);
			Interop.mincore.NativeMethodInfoPtr_GetProcessHeap_Internal_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr, 100663370);
			Interop.mincore.NativeMethodInfoPtr_HeapAlloc_Internal_Static_IntPtr_IntPtr_UInt32_UIntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr, 100663371);
			Interop.mincore.NativeMethodInfoPtr_CreateThreadpoolIo_Internal_Static_SafeThreadPoolIOHandle_SafeHandle_IntPtr_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr, 100663372);
			Interop.mincore.NativeMethodInfoPtr_CloseThreadpoolIo_Internal_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr, 100663373);
			Interop.mincore.NativeMethodInfoPtr_StartThreadpoolIo_Internal_Static_Void_SafeThreadPoolIOHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr, 100663374);
			Interop.mincore.NativeMethodInfoPtr_CancelThreadpoolIo_Internal_Static_Void_SafeThreadPoolIOHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.mincore>.NativeClassPtr, 100663375);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000215C File Offset: 0x0000035C
		public mincore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_GetProcessHeap_Internal_Static_IntPtr_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_HeapAlloc_Internal_Static_IntPtr_IntPtr_UInt32_UIntPtr_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_CreateThreadpoolIo_Internal_Static_SafeThreadPoolIOHandle_SafeHandle_IntPtr_IntPtr_IntPtr_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_CloseThreadpoolIo_Internal_Static_Void_IntPtr_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_StartThreadpoolIo_Internal_Static_Void_SafeThreadPoolIOHandle_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_CancelThreadpoolIo_Internal_Static_Void_SafeThreadPoolIOHandle_0;
	}

	// Token: 0x0200002B RID: 43
	public sealed class NativeIoCompletionCallback : MulticastDelegate
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00005D88 File Offset: 0x00003F88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186799, RefRangeEnd = 1186800, XrefRangeStart = 1186793, XrefRangeEnd = 1186799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeIoCompletionCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Interop.NativeIoCompletionCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NativeIoCompletionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00005E00 File Offset: 0x00004000
		[CallerCount(0)]
		public unsafe void Invoke(IntPtr instance, IntPtr context, IntPtr overlapped, uint ioResult, UIntPtr numberOfBytesTransferred, IntPtr io)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapped;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ioResult;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberOfBytesTransferred;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref io;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interop.NativeIoCompletionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_IntPtr_UInt32_UIntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005EB3 File Offset: 0x000040B3
		// Note: this type is marked as 'beforefieldinit'.
		static NativeIoCompletionCallback()
		{
			Il2CppClassPointerStore<Interop.NativeIoCompletionCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Interop>.NativeClassPtr, "NativeIoCompletionCallback");
			Interop.NativeIoCompletionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NativeIoCompletionCallback>.NativeClassPtr, 100663376);
			Interop.NativeIoCompletionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_IntPtr_UInt32_UIntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interop.NativeIoCompletionCallback>.NativeClassPtr, 100663377);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005EF1 File Offset: 0x000040F1
		public NativeIoCompletionCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005EFA File Offset: 0x000040FA
		public static implicit operator Interop.NativeIoCompletionCallback(Action<IntPtr, IntPtr, IntPtr, uint, UIntPtr, IntPtr> A_0)
		{
			return DelegateSupport.ConvertDelegate<Interop.NativeIoCompletionCallback>(A_0);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00005F02 File Offset: 0x00004102
		public static Interop.NativeIoCompletionCallback operator +(Interop.NativeIoCompletionCallback A_0, Interop.NativeIoCompletionCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<Interop.NativeIoCompletionCallback>();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00005F10 File Offset: 0x00004110
		public static Interop.NativeIoCompletionCallback operator -(Interop.NativeIoCompletionCallback A_0, Interop.NativeIoCompletionCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<Interop.NativeIoCompletionCallback>();
			}
			return delegate2;
		}

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_IntPtr_UInt32_UIntPtr_IntPtr_0;
	}
}
