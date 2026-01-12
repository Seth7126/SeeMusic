using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32.SafeHandles;

namespace Il2CppSystem.IO
{
	// Token: 0x02000757 RID: 1879
	public static class FileSystem : Object
	{
		// Token: 0x06005BEE RID: 23534 RVA: 0x001F4CE0 File Offset: 0x001F2EE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366002, RefRangeEnd = 1366004, XrefRangeStart = 1365991, XrefRangeEnd = 1366002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CopyFile(string sourceFullPath, string destFullPath, bool overwrite)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFullPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overwrite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_CopyFile_Public_Static_Void_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BEF RID: 23535 RVA: 0x001F4D58 File Offset: 0x001F2F58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366055, RefRangeEnd = 1366057, XrefRangeStart = 1366004, XrefRangeEnd = 1366055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateDirectory(string fullPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_CreateDirectory_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005BF0 RID: 23536 RVA: 0x001F4DA4 File Offset: 0x001F2FA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366062, RefRangeEnd = 1366064, XrefRangeStart = 1366057, XrefRangeEnd = 1366062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteFile(string fullPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_DeleteFile_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005BF1 RID: 23537 RVA: 0x001F4DF0 File Offset: 0x001F2FF0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1366065, RefRangeEnd = 1366068, XrefRangeStart = 1366064, XrefRangeEnd = 1366065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DirectoryExists(string fullPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BF2 RID: 23538 RVA: 0x001F4E48 File Offset: 0x001F3048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366068, XrefRangeEnd = 1366069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DirectoryExists(string path, out int lastError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_DirectoryExists_Private_Static_Boolean_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BF3 RID: 23539 RVA: 0x001F4EB4 File Offset: 0x001F30B4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1366121, RefRangeEnd = 1366140, XrefRangeStart = 1366069, XrefRangeEnd = 1366121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FillAttributeInfo(string path, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA data, bool returnErrorOnNotFound)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref returnErrorOnNotFound;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_FillAttributeInfo_Internal_Static_Int32_String_byref_WIN32_FILE_ATTRIBUTE_DATA_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005BF4 RID: 23540 RVA: 0x001F4F34 File Offset: 0x001F3134
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1366141, RefRangeEnd = 1366145, XrefRangeStart = 1366140, XrefRangeEnd = 1366141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FileExists(string fullPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_FileExists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BF5 RID: 23541 RVA: 0x001F4F8C File Offset: 0x001F318C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366147, RefRangeEnd = 1366148, XrefRangeStart = 1366145, XrefRangeEnd = 1366147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset GetCreationTime(string fullPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_GetCreationTime_Public_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BF6 RID: 23542 RVA: 0x001F4FE4 File Offset: 0x001F31E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366153, RefRangeEnd = 1366154, XrefRangeStart = 1366148, XrefRangeEnd = 1366153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MoveDirectory(string sourceFullPath, string destFullPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_MoveDirectory_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BF7 RID: 23543 RVA: 0x001F5048 File Offset: 0x001F3248
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366155, RefRangeEnd = 1366156, XrefRangeStart = 1366154, XrefRangeEnd = 1366155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MoveFile(string sourceFullPath, string destFullPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_MoveFile_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BF8 RID: 23544 RVA: 0x001F50AC File Offset: 0x001F32AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1366163, RefRangeEnd = 1366167, XrefRangeStart = 1366156, XrefRangeEnd = 1366163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveDirectory(string fullPath, bool recursive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_RemoveDirectory_Public_Static_Void_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BF9 RID: 23545 RVA: 0x001F510C File Offset: 0x001F330C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366178, RefRangeEnd = 1366179, XrefRangeStart = 1366167, XrefRangeEnd = 1366178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetFindData(string fullPath, ref Interop.Kernel32.WIN32_FIND_DATA findData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &findData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_GetFindData_Private_Static_Void_String_byref_WIN32_FIND_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BFA RID: 23546 RVA: 0x001F516C File Offset: 0x001F336C
		[CallerCount(0)]
		public unsafe static bool IsNameSurrogateReparsePoint(ref Interop.Kernel32.WIN32_FIND_DATA data)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &data;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_IsNameSurrogateReparsePoint_Private_Static_Boolean_byref_WIN32_FIND_DATA_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BFB RID: 23547 RVA: 0x001F51C0 File Offset: 0x001F33C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366261, RefRangeEnd = 1366263, XrefRangeStart = 1366179, XrefRangeEnd = 1366261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveDirectoryRecursive(string fullPath, ref Interop.Kernel32.WIN32_FIND_DATA findData, bool topLevel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &findData;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_RemoveDirectoryRecursive_Private_Static_Void_String_byref_WIN32_FIND_DATA_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BFC RID: 23548 RVA: 0x001F5234 File Offset: 0x001F3434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366268, RefRangeEnd = 1366269, XrefRangeStart = 1366263, XrefRangeEnd = 1366268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveDirectoryInternal(string fullPath, bool topLevel, bool allowDirectoryNotEmpty = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topLevel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowDirectoryNotEmpty;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_RemoveDirectoryInternal_Private_Static_Void_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BFD RID: 23549 RVA: 0x001F52A4 File Offset: 0x001F34A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366270, RefRangeEnd = 1366271, XrefRangeStart = 1366269, XrefRangeEnd = 1366270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetLogicalDrives()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005BFE RID: 23550 RVA: 0x001F52EC File Offset: 0x001F34EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366271, XrefRangeEnd = 1366277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnityCreateDirectory(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityCreateDirectory_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005BFF RID: 23551 RVA: 0x001F5344 File Offset: 0x001F3544
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366288, RefRangeEnd = 1366290, XrefRangeStart = 1366277, XrefRangeEnd = 1366288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnityRemoveDirectory(string fullPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityRemoveDirectory_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C00 RID: 23552 RVA: 0x001F539C File Offset: 0x001F359C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366290, XrefRangeEnd = 1366312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnityGetFileAttributesEx(string path, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityGetFileAttributesEx_Private_Static_Boolean_String_byref_WIN32_FILE_ATTRIBUTE_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C01 RID: 23553 RVA: 0x001F5408 File Offset: 0x001F3608
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366324, RefRangeEnd = 1366325, XrefRangeStart = 1366312, XrefRangeEnd = 1366324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr UnityCreateFile_IntPtr(string lpFileName, int dwDesiredAccess, FileShare dwShareMode, FileMode dwCreationDisposition, int dwFlagsAndAttributes)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityCreateFile_IntPtr_Internal_Static_IntPtr_String_Int32_FileShare_FileMode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C02 RID: 23554 RVA: 0x001F54AC File Offset: 0x001F36AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366325, XrefRangeEnd = 1366327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int UnityCopyFile(string sourceFullPath, string destFullPath, bool failIfExists)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFullPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref failIfExists;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityCopyFile_Private_Static_Int32_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C03 RID: 23555 RVA: 0x001F5530 File Offset: 0x001F3730
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366338, RefRangeEnd = 1366340, XrefRangeStart = 1366327, XrefRangeEnd = 1366338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnityDeleteFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityDeleteFile_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C04 RID: 23556 RVA: 0x001F5588 File Offset: 0x001F3788
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1366346, RefRangeEnd = 1366348, XrefRangeStart = 1366340, XrefRangeEnd = 1366346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnityMoveFile(string sourceFullPath, string destFullPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityMoveFile_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C05 RID: 23557 RVA: 0x001F55F8 File Offset: 0x001F37F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1366370, RefRangeEnd = 1366373, XrefRangeStart = 1366348, XrefRangeEnd = 1366370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SafeFindHandle UnityFindFirstFile(string path, ref Interop.Kernel32.WIN32_FIND_DATA findData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &findData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityFindFirstFile_Private_Static_SafeFindHandle_String_byref_WIN32_FIND_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SafeFindHandle>(intPtr3) : null;
		}

		// Token: 0x06005C06 RID: 23558 RVA: 0x001F566C File Offset: 0x001F386C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366373, XrefRangeEnd = 1366378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UnityFindNextFile(SafeFindHandle handle, ref Interop.Kernel32.WIN32_FIND_DATA findData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handle);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &findData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_UnityFindNextFile_Private_Static_Boolean_SafeFindHandle_byref_WIN32_FIND_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C07 RID: 23559 RVA: 0x001F56D8 File Offset: 0x001F38D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366378, XrefRangeEnd = 1366379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BrokeredCreateDirectory(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredCreateDirectory_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C08 RID: 23560 RVA: 0x001F5730 File Offset: 0x001F3930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BrokeredRemoveDirectory(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredRemoveDirectory_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C09 RID: 23561 RVA: 0x001F5788 File Offset: 0x001F3988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366379, XrefRangeEnd = 1366380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BrokeredGetFileAttributes(string path, ref Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredGetFileAttributes_Private_Static_Boolean_String_byref_WIN32_FILE_ATTRIBUTE_DATA_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C0A RID: 23562 RVA: 0x001F57F4 File Offset: 0x001F39F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366380, XrefRangeEnd = 1366381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr BrokeredOpenFile(string lpFileName, int dwDesiredAccess, int dwShareMode, int dwCreationDisposition, int dwFlagsAndAttributes)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredOpenFile_Private_Static_IntPtr_String_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x001F5898 File Offset: 0x001F3A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366381, XrefRangeEnd = 1366382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BrokeredCopyFile(string sourcePath, string destPath, bool overwrite, ref int error)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourcePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overwrite;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &error;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredCopyFile_Private_Static_Void_String_String_Boolean_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C0C RID: 23564 RVA: 0x001F5924 File Offset: 0x001F3B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366382, XrefRangeEnd = 1366383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BrokeredMoveFile(string sourceFullPath, string destFullPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFullPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredMoveFile_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C0D RID: 23565 RVA: 0x001F5994 File Offset: 0x001F3B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BrokeredDeleteFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredDeleteFile_Private_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C0E RID: 23566 RVA: 0x001F59EC File Offset: 0x001F3BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366383, XrefRangeEnd = 1366384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr BrokeredFindFirstFile(string searchPath, ref string resultFilePath, ref uint attributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(searchPath);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(resultFilePath);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &attributes;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredFindFirstFile_Private_Static_IntPtr_String_byref_String_byref_UInt32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			resultFilePath = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06005C0F RID: 23567 RVA: 0x001F5A88 File Offset: 0x001F3C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366384, XrefRangeEnd = 1366385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool BrokeredFindNextFile(IntPtr handle, ref string resultFilePath, ref uint attributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.ManagedStringToIl2Cpp(resultFilePath);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &attributes;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredFindNextFile_Private_Static_Boolean_IntPtr_byref_String_byref_UInt32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			resultFilePath = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06005C10 RID: 23568 RVA: 0x001F5B20 File Offset: 0x001F3D20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1366386, RefRangeEnd = 1366387, XrefRangeStart = 1366385, XrefRangeEnd = 1366386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int BrokeredSafeFindHandleDispose(IntPtr handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_BrokeredSafeFindHandleDispose_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C11 RID: 23569 RVA: 0x001F5B74 File Offset: 0x001F3D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1366387, XrefRangeEnd = 1366392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveExtendedPathPrefix(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.NativeMethodInfoPtr_RemoveExtendedPathPrefix_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005C12 RID: 23570 RVA: 0x001F5BC8 File Offset: 0x001F3DC8
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystem()
		{
			Il2CppClassPointerStore<FileSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "FileSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystem>.NativeClassPtr);
			FileSystem.NativeMethodInfoPtr_CopyFile_Public_Static_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675632);
			FileSystem.NativeMethodInfoPtr_CreateDirectory_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675633);
			FileSystem.NativeMethodInfoPtr_DeleteFile_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675634);
			FileSystem.NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675635);
			FileSystem.NativeMethodInfoPtr_DirectoryExists_Private_Static_Boolean_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675636);
			FileSystem.NativeMethodInfoPtr_FillAttributeInfo_Internal_Static_Int32_String_byref_WIN32_FILE_ATTRIBUTE_DATA_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675637);
			FileSystem.NativeMethodInfoPtr_FileExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675638);
			FileSystem.NativeMethodInfoPtr_GetCreationTime_Public_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675639);
			FileSystem.NativeMethodInfoPtr_MoveDirectory_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675640);
			FileSystem.NativeMethodInfoPtr_MoveFile_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675641);
			FileSystem.NativeMethodInfoPtr_RemoveDirectory_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675642);
			FileSystem.NativeMethodInfoPtr_GetFindData_Private_Static_Void_String_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675643);
			FileSystem.NativeMethodInfoPtr_IsNameSurrogateReparsePoint_Private_Static_Boolean_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675644);
			FileSystem.NativeMethodInfoPtr_RemoveDirectoryRecursive_Private_Static_Void_String_byref_WIN32_FIND_DATA_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675645);
			FileSystem.NativeMethodInfoPtr_RemoveDirectoryInternal_Private_Static_Void_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675646);
			FileSystem.NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675647);
			FileSystem.NativeMethodInfoPtr_UnityCreateDirectory_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675648);
			FileSystem.NativeMethodInfoPtr_UnityRemoveDirectory_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675649);
			FileSystem.NativeMethodInfoPtr_UnityGetFileAttributesEx_Private_Static_Boolean_String_byref_WIN32_FILE_ATTRIBUTE_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675650);
			FileSystem.NativeMethodInfoPtr_UnityCreateFile_IntPtr_Internal_Static_IntPtr_String_Int32_FileShare_FileMode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675651);
			FileSystem.NativeMethodInfoPtr_UnityCopyFile_Private_Static_Int32_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675652);
			FileSystem.NativeMethodInfoPtr_UnityDeleteFile_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675653);
			FileSystem.NativeMethodInfoPtr_UnityMoveFile_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675654);
			FileSystem.NativeMethodInfoPtr_UnityFindFirstFile_Private_Static_SafeFindHandle_String_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675655);
			FileSystem.NativeMethodInfoPtr_UnityFindNextFile_Private_Static_Boolean_SafeFindHandle_byref_WIN32_FIND_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675656);
			FileSystem.NativeMethodInfoPtr_BrokeredCreateDirectory_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675657);
			FileSystem.NativeMethodInfoPtr_BrokeredRemoveDirectory_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675658);
			FileSystem.NativeMethodInfoPtr_BrokeredGetFileAttributes_Private_Static_Boolean_String_byref_WIN32_FILE_ATTRIBUTE_DATA_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675659);
			FileSystem.NativeMethodInfoPtr_BrokeredOpenFile_Private_Static_IntPtr_String_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675660);
			FileSystem.NativeMethodInfoPtr_BrokeredCopyFile_Private_Static_Void_String_String_Boolean_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675661);
			FileSystem.NativeMethodInfoPtr_BrokeredMoveFile_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675662);
			FileSystem.NativeMethodInfoPtr_BrokeredDeleteFile_Private_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675663);
			FileSystem.NativeMethodInfoPtr_BrokeredFindFirstFile_Private_Static_IntPtr_String_byref_String_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675664);
			FileSystem.NativeMethodInfoPtr_BrokeredFindNextFile_Private_Static_Boolean_IntPtr_byref_String_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675665);
			FileSystem.NativeMethodInfoPtr_BrokeredSafeFindHandleDispose_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675666);
			FileSystem.NativeMethodInfoPtr_RemoveExtendedPathPrefix_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, 100675667);
		}

		// Token: 0x06005C13 RID: 23571 RVA: 0x0000215C File Offset: 0x0000035C
		public FileSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004CCE RID: 19662
		private static readonly IntPtr NativeMethodInfoPtr_CopyFile_Public_Static_Void_String_String_Boolean_0;

		// Token: 0x04004CCF RID: 19663
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectory_Public_Static_Void_String_0;

		// Token: 0x04004CD0 RID: 19664
		private static readonly IntPtr NativeMethodInfoPtr_DeleteFile_Public_Static_Void_String_0;

		// Token: 0x04004CD1 RID: 19665
		private static readonly IntPtr NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0;

		// Token: 0x04004CD2 RID: 19666
		private static readonly IntPtr NativeMethodInfoPtr_DirectoryExists_Private_Static_Boolean_String_byref_Int32_0;

		// Token: 0x04004CD3 RID: 19667
		private static readonly IntPtr NativeMethodInfoPtr_FillAttributeInfo_Internal_Static_Int32_String_byref_WIN32_FILE_ATTRIBUTE_DATA_Boolean_0;

		// Token: 0x04004CD4 RID: 19668
		private static readonly IntPtr NativeMethodInfoPtr_FileExists_Public_Static_Boolean_String_0;

		// Token: 0x04004CD5 RID: 19669
		private static readonly IntPtr NativeMethodInfoPtr_GetCreationTime_Public_Static_DateTimeOffset_String_0;

		// Token: 0x04004CD6 RID: 19670
		private static readonly IntPtr NativeMethodInfoPtr_MoveDirectory_Public_Static_Void_String_String_0;

		// Token: 0x04004CD7 RID: 19671
		private static readonly IntPtr NativeMethodInfoPtr_MoveFile_Public_Static_Void_String_String_0;

		// Token: 0x04004CD8 RID: 19672
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDirectory_Public_Static_Void_String_Boolean_0;

		// Token: 0x04004CD9 RID: 19673
		private static readonly IntPtr NativeMethodInfoPtr_GetFindData_Private_Static_Void_String_byref_WIN32_FIND_DATA_0;

		// Token: 0x04004CDA RID: 19674
		private static readonly IntPtr NativeMethodInfoPtr_IsNameSurrogateReparsePoint_Private_Static_Boolean_byref_WIN32_FIND_DATA_0;

		// Token: 0x04004CDB RID: 19675
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDirectoryRecursive_Private_Static_Void_String_byref_WIN32_FIND_DATA_Boolean_0;

		// Token: 0x04004CDC RID: 19676
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDirectoryInternal_Private_Static_Void_String_Boolean_Boolean_0;

		// Token: 0x04004CDD RID: 19677
		private static readonly IntPtr NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0;

		// Token: 0x04004CDE RID: 19678
		private static readonly IntPtr NativeMethodInfoPtr_UnityCreateDirectory_Private_Static_Boolean_String_0;

		// Token: 0x04004CDF RID: 19679
		private static readonly IntPtr NativeMethodInfoPtr_UnityRemoveDirectory_Private_Static_Boolean_String_0;

		// Token: 0x04004CE0 RID: 19680
		private static readonly IntPtr NativeMethodInfoPtr_UnityGetFileAttributesEx_Private_Static_Boolean_String_byref_WIN32_FILE_ATTRIBUTE_DATA_0;

		// Token: 0x04004CE1 RID: 19681
		private static readonly IntPtr NativeMethodInfoPtr_UnityCreateFile_IntPtr_Internal_Static_IntPtr_String_Int32_FileShare_FileMode_Int32_0;

		// Token: 0x04004CE2 RID: 19682
		private static readonly IntPtr NativeMethodInfoPtr_UnityCopyFile_Private_Static_Int32_String_String_Boolean_0;

		// Token: 0x04004CE3 RID: 19683
		private static readonly IntPtr NativeMethodInfoPtr_UnityDeleteFile_Private_Static_Boolean_String_0;

		// Token: 0x04004CE4 RID: 19684
		private static readonly IntPtr NativeMethodInfoPtr_UnityMoveFile_Private_Static_Boolean_String_String_0;

		// Token: 0x04004CE5 RID: 19685
		private static readonly IntPtr NativeMethodInfoPtr_UnityFindFirstFile_Private_Static_SafeFindHandle_String_byref_WIN32_FIND_DATA_0;

		// Token: 0x04004CE6 RID: 19686
		private static readonly IntPtr NativeMethodInfoPtr_UnityFindNextFile_Private_Static_Boolean_SafeFindHandle_byref_WIN32_FIND_DATA_0;

		// Token: 0x04004CE7 RID: 19687
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredCreateDirectory_Private_Static_Boolean_String_0;

		// Token: 0x04004CE8 RID: 19688
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredRemoveDirectory_Private_Static_Boolean_String_0;

		// Token: 0x04004CE9 RID: 19689
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredGetFileAttributes_Private_Static_Boolean_String_byref_WIN32_FILE_ATTRIBUTE_DATA_0;

		// Token: 0x04004CEA RID: 19690
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredOpenFile_Private_Static_IntPtr_String_Int32_Int32_Int32_Int32_0;

		// Token: 0x04004CEB RID: 19691
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredCopyFile_Private_Static_Void_String_String_Boolean_byref_Int32_0;

		// Token: 0x04004CEC RID: 19692
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredMoveFile_Private_Static_Boolean_String_String_0;

		// Token: 0x04004CED RID: 19693
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredDeleteFile_Private_Static_Boolean_String_0;

		// Token: 0x04004CEE RID: 19694
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredFindFirstFile_Private_Static_IntPtr_String_byref_String_byref_UInt32_0;

		// Token: 0x04004CEF RID: 19695
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredFindNextFile_Private_Static_Boolean_IntPtr_byref_String_byref_UInt32_0;

		// Token: 0x04004CF0 RID: 19696
		private static readonly IntPtr NativeMethodInfoPtr_BrokeredSafeFindHandleDispose_Private_Static_Int32_IntPtr_0;

		// Token: 0x04004CF1 RID: 19697
		private static readonly IntPtr NativeMethodInfoPtr_RemoveExtendedPathPrefix_Private_Static_String_String_0;

		// Token: 0x02000758 RID: 1880
		public class UnitySafeFindHandle : SafeFindHandle
		{
			// Token: 0x17001753 RID: 5971
			// (get) Token: 0x06005C14 RID: 23572 RVA: 0x001F5EC8 File Offset: 0x001F40C8
			public unsafe IntPtr Handle
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystem.UnitySafeFindHandle.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17001754 RID: 5972
			// (get) Token: 0x06005C15 RID: 23573 RVA: 0x001F5F18 File Offset: 0x001F4118
			public unsafe override bool IsInvalid
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365984, XrefRangeEnd = 1365987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystem.UnitySafeFindHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06005C16 RID: 23574 RVA: 0x001F5F74 File Offset: 0x001F4174
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1365987, XrefRangeEnd = 1365991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Dispose(bool disposing)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref disposing;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystem.UnitySafeFindHandle.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06005C17 RID: 23575 RVA: 0x001F5FD4 File Offset: 0x001F41D4
			// Note: this type is marked as 'beforefieldinit'.
			static UnitySafeFindHandle()
			{
				Il2CppClassPointerStore<FileSystem.UnitySafeFindHandle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystem>.NativeClassPtr, "UnitySafeFindHandle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystem.UnitySafeFindHandle>.NativeClassPtr);
				FileSystem.UnitySafeFindHandle.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystem.UnitySafeFindHandle>.NativeClassPtr, "m_Handle");
				FileSystem.UnitySafeFindHandle.NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem.UnitySafeFindHandle>.NativeClassPtr, 100675669);
				FileSystem.UnitySafeFindHandle.NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem.UnitySafeFindHandle>.NativeClassPtr, 100675670);
				FileSystem.UnitySafeFindHandle.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystem.UnitySafeFindHandle>.NativeClassPtr, 100675671);
			}

			// Token: 0x06005C18 RID: 23576 RVA: 0x001F604F File Offset: 0x001F424F
			public UnitySafeFindHandle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001752 RID: 5970
			// (get) Token: 0x06005C19 RID: 23577 RVA: 0x001F6058 File Offset: 0x001F4258
			// (set) Token: 0x06005C1A RID: 23578 RVA: 0x001F6080 File Offset: 0x001F4280
			public unsafe IntPtr m_Handle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystem.UnitySafeFindHandle.NativeFieldInfoPtr_m_Handle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystem.UnitySafeFindHandle.NativeFieldInfoPtr_m_Handle)) = value;
				}
			}

			// Token: 0x04004CF2 RID: 19698
			private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

			// Token: 0x04004CF3 RID: 19699
			private static readonly IntPtr NativeMethodInfoPtr_get_Handle_Public_get_IntPtr_0;

			// Token: 0x04004CF4 RID: 19700
			private static readonly IntPtr NativeMethodInfoPtr_get_IsInvalid_Public_Virtual_get_Boolean_0;

			// Token: 0x04004CF5 RID: 19701
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;
		}
	}
}
