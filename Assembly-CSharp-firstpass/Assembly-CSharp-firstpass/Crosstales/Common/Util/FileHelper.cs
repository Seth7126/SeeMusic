using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using Il2CppSystem.Text;

namespace Crosstales.Common.Util
{
	// Token: 0x0200008C RID: 140
	public static class FileHelper : Object
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x0002D35C File Offset: 0x0002B55C
		public unsafe static string StreamingAssetsPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037693, XrefRangeEnd = 1037716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_get_StreamingAssetsPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0002D398 File Offset: 0x0002B598
		public unsafe static string ApplicationDataPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037716, XrefRangeEnd = 1037720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_get_ApplicationDataPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x0002D3D4 File Offset: 0x0002B5D4
		public unsafe static string ApplicationTempPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037720, XrefRangeEnd = 1037724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_get_ApplicationTempPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x0002D410 File Offset: 0x0002B610
		public unsafe static string ApplicationPersistentPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037724, XrefRangeEnd = 1037728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_get_ApplicationPersistentPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0002D44C File Offset: 0x0002B64C
		public unsafe static string TempFile
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037728, XrefRangeEnd = 1037732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_get_TempFile_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0002D488 File Offset: 0x0002B688
		public unsafe static string TempPath
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037732, XrefRangeEnd = 1037736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_get_TempPath_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002D4C4 File Offset: 0x0002B6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037736, XrefRangeEnd = 1037818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0002D4F8 File Offset: 0x0002B6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037818, XrefRangeEnd = 1037820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isUnixPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_isUnixPath_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002D550 File Offset: 0x0002B750
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1037822, RefRangeEnd = 1037827, XrefRangeStart = 1037820, XrefRangeEnd = 1037822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isWindowsPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_isWindowsPath_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002D5A8 File Offset: 0x0002B7A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037827, XrefRangeEnd = 1037829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isUNCPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_isUNCPath_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0002D600 File Offset: 0x0002B800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037829, XrefRangeEnd = 1037830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isURL(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_isURL_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0002D658 File Offset: 0x0002B858
		[CallerCount(25)]
		[CachedScanResults(RefRangeStart = 1037876, RefRangeEnd = 1037901, XrefRangeStart = 1037830, XrefRangeEnd = 1037876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ValidatePath(string path, bool addEndDelimiter = true, bool preserveFile = true, bool removeInvalidChars = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref addEndDelimiter;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref preserveFile;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeInvalidChars;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ValidatePath_Public_Static_String_String_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0002D6E4 File Offset: 0x0002B8E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1037948, RefRangeEnd = 1037952, XrefRangeStart = 1037901, XrefRangeEnd = 1037948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ValidateFile(string path, bool removeInvalidChars = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeInvalidChars;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ValidateFile_Public_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0002D74C File Offset: 0x0002B94C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1037958, RefRangeEnd = 1037959, XrefRangeStart = 1037952, XrefRangeEnd = 1037958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPathInvalidChars(string path, bool ignoreNullOrEmpty = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNullOrEmpty;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_HasPathInvalidChars_Public_Static_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0002D7B8 File Offset: 0x0002B9B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1037967, RefRangeEnd = 1037969, XrefRangeStart = 1037959, XrefRangeEnd = 1037967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasFileInvalidChars(string file, bool ignoreNullOrEmpty = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNullOrEmpty;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_HasFileInvalidChars_Public_Static_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0002D824 File Offset: 0x0002BA24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1038058, RefRangeEnd = 1038060, XrefRangeStart = 1037969, XrefRangeEnd = 1038058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFilesForName(string path, bool isRecursive = false, Il2CppStringArray filenames = null)
		{
			if (filenames == null)
			{
				filenames = new Il2CppStringArray(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRecursive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filenames);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetFilesForName_Public_Static_Il2CppStringArray_String_Boolean_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0002D8C4 File Offset: 0x0002BAC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1038088, RefRangeEnd = 1038090, XrefRangeStart = 1038060, XrefRangeEnd = 1038088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFiles(string path, bool isRecursive = false, Il2CppStringArray extensions = null)
		{
			if (extensions == null)
			{
				extensions = new Il2CppStringArray(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRecursive;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_Boolean_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0002D964 File Offset: 0x0002BB64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038117, RefRangeEnd = 1038118, XrefRangeStart = 1038090, XrefRangeEnd = 1038117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetDirectories(string path, bool isRecursive = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRecursive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetDirectories_Public_Static_Il2CppStringArray_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0002D9D8 File Offset: 0x0002BBD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038135, RefRangeEnd = 1038136, XrefRangeStart = 1038118, XrefRangeEnd = 1038135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetDrives()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetDrives_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0002DA20 File Offset: 0x0002BC20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1038204, RefRangeEnd = 1038207, XrefRangeStart = 1038136, XrefRangeEnd = 1038204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CopyDirectory(string sourceDir, string destDir, bool move = false, bool moveSafe = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceDir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref move;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref moveSafe;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CopyDirectory_Public_Static_Boolean_String_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002DAB8 File Offset: 0x0002BCB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1038259, RefRangeEnd = 1038261, XrefRangeStart = 1038207, XrefRangeEnd = 1038259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CopyFile(string sourceFile, string destFile, bool move = false, bool moveSafe = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFile);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref move;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref moveSafe;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CopyFile_Public_Static_Boolean_String_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002DB50 File Offset: 0x0002BD50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038261, XrefRangeEnd = 1038265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MoveDirectory(string sourceDir, string destDir)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceDir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destDir);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_MoveDirectory_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002DBC0 File Offset: 0x0002BDC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038265, XrefRangeEnd = 1038269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MoveFile(string sourceFile, string destFile)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destFile);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_MoveFile_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002DC30 File Offset: 0x0002BE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038269, XrefRangeEnd = 1038296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RenameDirectory(string path, string newName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_RenameDirectory_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002DC9C File Offset: 0x0002BE9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038296, XrefRangeEnd = 1038319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RenameFile(string path, string newName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_RenameFile_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002DD08 File Offset: 0x0002BF08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038346, RefRangeEnd = 1038347, XrefRangeStart = 1038319, XrefRangeEnd = 1038346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DeleteFile(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_DeleteFile_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002DD60 File Offset: 0x0002BF60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1038374, RefRangeEnd = 1038376, XrefRangeStart = 1038347, XrefRangeEnd = 1038374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DeleteDirectory(string dir)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dir);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_DeleteDirectory_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0002DDB8 File Offset: 0x0002BFB8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1038392, RefRangeEnd = 1038404, XrefRangeStart = 1038376, XrefRangeEnd = 1038392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ExistsFile(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ExistsFile_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0002DE10 File Offset: 0x0002C010
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1038420, RefRangeEnd = 1038427, XrefRangeStart = 1038404, XrefRangeEnd = 1038420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ExistsDirectory(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ExistsDirectory_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002DE68 File Offset: 0x0002C068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038427, XrefRangeEnd = 1038453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateDirectory(string path, string folderName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(folderName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CreateDirectory_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002DED4 File Offset: 0x0002C0D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1038470, RefRangeEnd = 1038472, XrefRangeStart = 1038453, XrefRangeEnd = 1038470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateDirectory(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CreateDirectory_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002DF2C File Offset: 0x0002C12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038472, XrefRangeEnd = 1038501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateFile(string path, string fileName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fileName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CreateFile_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002DF98 File Offset: 0x0002C198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038501, XrefRangeEnd = 1038521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CreateFile(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CreateFile_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0002DFF0 File Offset: 0x0002C1F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038547, RefRangeEnd = 1038548, XrefRangeStart = 1038521, XrefRangeEnd = 1038547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isDirectory(string path, bool checkForExtensions = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkForExtensions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_isDirectory_Public_Static_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0002E05C File Offset: 0x0002C25C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038548, XrefRangeEnd = 1038550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool isFile(string path, bool checkForExtensions = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkForExtensions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_isFile_Public_Static_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0002E0C8 File Offset: 0x0002C2C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038583, RefRangeEnd = 1038584, XrefRangeStart = 1038550, XrefRangeEnd = 1038583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFileName(string path, bool removeInvalidChars = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref removeInvalidChars;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetFileName_Public_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0002E130 File Offset: 0x0002C330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038584, XrefRangeEnd = 1038626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCurrentDirectoryName(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetCurrentDirectoryName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0002E184 File Offset: 0x0002C384
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1038690, RefRangeEnd = 1038693, XrefRangeStart = 1038626, XrefRangeEnd = 1038690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDirectoryName(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetDirectoryName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0002E1D8 File Offset: 0x0002C3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038693, XrefRangeEnd = 1038718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetFilesize(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetFilesize_Public_Static_Int64_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0002E230 File Offset: 0x0002C430
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038748, RefRangeEnd = 1038749, XrefRangeStart = 1038718, XrefRangeEnd = 1038748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetExtension(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002E284 File Offset: 0x0002C484
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038749, XrefRangeEnd = 1038775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime GetLastModifiedDate(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_GetLastModifiedDate_Public_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002E2DC File Offset: 0x0002C4DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038797, RefRangeEnd = 1038798, XrefRangeStart = 1038775, XrefRangeEnd = 1038797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadAllText(string sourceFile, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002E348 File Offset: 0x0002C548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038798, XrefRangeEnd = 1038820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray ReadAllLines(string sourceFile, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002E3C0 File Offset: 0x0002C5C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038820, XrefRangeEnd = 1038841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ReadAllBytes(string sourceFile)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceFile);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0002E420 File Offset: 0x0002C620
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038859, RefRangeEnd = 1038860, XrefRangeStart = 1038841, XrefRangeEnd = 1038859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WriteAllText(string destFile, string text, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(destFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_WriteAllText_Public_Static_Boolean_String_String_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002E4A8 File Offset: 0x0002C6A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038860, XrefRangeEnd = 1038878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WriteAllLines(string destFile, Il2CppStringArray lines, Encoding encoding = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(destFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lines);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(encoding);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_WriteAllLines_Public_Static_Boolean_String_Il2CppStringArray_Encoding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x0002E530 File Offset: 0x0002C730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1038878, XrefRangeEnd = 1038895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool WriteAllBytes(string destFile, Il2CppStructArray<byte> data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(destFile);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_WriteAllBytes_Public_Static_Boolean_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x0002E5A0 File Offset: 0x0002C7A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1038899, RefRangeEnd = 1038900, XrefRangeStart = 1038895, XrefRangeEnd = 1038899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShowPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ShowPath_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x0002E5F8 File Offset: 0x0002C7F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1038958, RefRangeEnd = 1038960, XrefRangeStart = 1038900, XrefRangeEnd = 1038958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShowFile(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_ShowFile_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x0002E650 File Offset: 0x0002C850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1039007, RefRangeEnd = 1039008, XrefRangeStart = 1038960, XrefRangeEnd = 1039007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool OpenFile(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_OpenFile_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x0002E6A8 File Offset: 0x0002C8A8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1039017, RefRangeEnd = 1039029, XrefRangeStart = 1039008, XrefRangeEnd = 1039017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PathHasInvalidChars(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_PathHasInvalidChars_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E2 RID: 2530 RVA: 0x0002E700 File Offset: 0x0002C900
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1039033, RefRangeEnd = 1039041, XrefRangeStart = 1039029, XrefRangeEnd = 1039033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FileHasInvalidChars(string file)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(file);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_FileHasInvalidChars_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x0002E758 File Offset: 0x0002C958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1039045, RefRangeEnd = 1039046, XrefRangeStart = 1039041, XrefRangeEnd = 1039045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CopyPath(string sourceDir, string destDir, bool move = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceDir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref move;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_CopyPath_Public_Static_Boolean_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009E4 RID: 2532 RVA: 0x0002E7DC File Offset: 0x0002C9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1039046, XrefRangeEnd = 1039053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MovePath(string sourceDir, string destDir)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceDir);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destDir);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_MovePath_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x0002E84C File Offset: 0x0002CA4C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1039070, RefRangeEnd = 1039073, XrefRangeStart = 1039053, XrefRangeEnd = 1039070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void copyAll(DirectoryInfo source, DirectoryInfo target)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.NativeMethodInfoPtr_copyAll_Private_Static_Void_DirectoryInfo_DirectoryInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0002E8AE File Offset: 0x0002CAAE
		public static Il2CppStringArray GetFilesForName(string path, [Optional] bool isRecursive, params string[] filenames)
		{
			return FileHelper.GetFilesForName(path, isRecursive, new Il2CppStringArray(filenames));
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002E8C6 File Offset: 0x0002CAC6
		public static Il2CppStringArray GetFiles(string path, [Optional] bool isRecursive, params string[] extensions)
		{
			return FileHelper.GetFiles(path, isRecursive, new Il2CppStringArray(extensions));
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0002E8E0 File Offset: 0x0002CAE0
		// Note: this type is marked as 'beforefieldinit'.
		static FileHelper()
		{
			Il2CppClassPointerStore<FileHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "FileHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileHelper>.NativeClassPtr);
			FileHelper.NativeFieldInfoPtr__applicationDataPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, "_applicationDataPath");
			FileHelper.NativeFieldInfoPtr__applicationTempPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, "_applicationTempPath");
			FileHelper.NativeFieldInfoPtr__applicationPersistentPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, "_applicationPersistentPath");
			FileHelper.NativeFieldInfoPtr__invalidFilenameChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, "_invalidFilenameChars");
			FileHelper.NativeFieldInfoPtr__invalidPathChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, "_invalidPathChars");
			FileHelper.NativeMethodInfoPtr_get_StreamingAssetsPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664293);
			FileHelper.NativeMethodInfoPtr_get_ApplicationDataPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664294);
			FileHelper.NativeMethodInfoPtr_get_ApplicationTempPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664295);
			FileHelper.NativeMethodInfoPtr_get_ApplicationPersistentPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664296);
			FileHelper.NativeMethodInfoPtr_get_TempFile_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664297);
			FileHelper.NativeMethodInfoPtr_get_TempPath_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664298);
			FileHelper.NativeMethodInfoPtr_initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664299);
			FileHelper.NativeMethodInfoPtr_isUnixPath_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664300);
			FileHelper.NativeMethodInfoPtr_isWindowsPath_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664301);
			FileHelper.NativeMethodInfoPtr_isUNCPath_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664302);
			FileHelper.NativeMethodInfoPtr_isURL_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664303);
			FileHelper.NativeMethodInfoPtr_ValidatePath_Public_Static_String_String_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664304);
			FileHelper.NativeMethodInfoPtr_ValidateFile_Public_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664305);
			FileHelper.NativeMethodInfoPtr_HasPathInvalidChars_Public_Static_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664306);
			FileHelper.NativeMethodInfoPtr_HasFileInvalidChars_Public_Static_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664307);
			FileHelper.NativeMethodInfoPtr_GetFilesForName_Public_Static_Il2CppStringArray_String_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664308);
			FileHelper.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_Boolean_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664309);
			FileHelper.NativeMethodInfoPtr_GetDirectories_Public_Static_Il2CppStringArray_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664310);
			FileHelper.NativeMethodInfoPtr_GetDrives_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664311);
			FileHelper.NativeMethodInfoPtr_CopyDirectory_Public_Static_Boolean_String_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664312);
			FileHelper.NativeMethodInfoPtr_CopyFile_Public_Static_Boolean_String_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664313);
			FileHelper.NativeMethodInfoPtr_MoveDirectory_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664314);
			FileHelper.NativeMethodInfoPtr_MoveFile_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664315);
			FileHelper.NativeMethodInfoPtr_RenameDirectory_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664316);
			FileHelper.NativeMethodInfoPtr_RenameFile_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664317);
			FileHelper.NativeMethodInfoPtr_DeleteFile_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664318);
			FileHelper.NativeMethodInfoPtr_DeleteDirectory_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664319);
			FileHelper.NativeMethodInfoPtr_ExistsFile_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664320);
			FileHelper.NativeMethodInfoPtr_ExistsDirectory_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664321);
			FileHelper.NativeMethodInfoPtr_CreateDirectory_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664322);
			FileHelper.NativeMethodInfoPtr_CreateDirectory_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664323);
			FileHelper.NativeMethodInfoPtr_CreateFile_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664324);
			FileHelper.NativeMethodInfoPtr_CreateFile_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664325);
			FileHelper.NativeMethodInfoPtr_isDirectory_Public_Static_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664326);
			FileHelper.NativeMethodInfoPtr_isFile_Public_Static_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664327);
			FileHelper.NativeMethodInfoPtr_GetFileName_Public_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664328);
			FileHelper.NativeMethodInfoPtr_GetCurrentDirectoryName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664329);
			FileHelper.NativeMethodInfoPtr_GetDirectoryName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664330);
			FileHelper.NativeMethodInfoPtr_GetFilesize_Public_Static_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664331);
			FileHelper.NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664332);
			FileHelper.NativeMethodInfoPtr_GetLastModifiedDate_Public_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664333);
			FileHelper.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664334);
			FileHelper.NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664335);
			FileHelper.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664336);
			FileHelper.NativeMethodInfoPtr_WriteAllText_Public_Static_Boolean_String_String_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664337);
			FileHelper.NativeMethodInfoPtr_WriteAllLines_Public_Static_Boolean_String_Il2CppStringArray_Encoding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664338);
			FileHelper.NativeMethodInfoPtr_WriteAllBytes_Public_Static_Boolean_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664339);
			FileHelper.NativeMethodInfoPtr_ShowPath_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664340);
			FileHelper.NativeMethodInfoPtr_ShowFile_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664341);
			FileHelper.NativeMethodInfoPtr_OpenFile_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664342);
			FileHelper.NativeMethodInfoPtr_PathHasInvalidChars_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664343);
			FileHelper.NativeMethodInfoPtr_FileHasInvalidChars_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664344);
			FileHelper.NativeMethodInfoPtr_CopyPath_Public_Static_Boolean_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664345);
			FileHelper.NativeMethodInfoPtr_MovePath_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664346);
			FileHelper.NativeMethodInfoPtr_copyAll_Private_Static_Void_DirectoryInfo_DirectoryInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, 100664347);
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x000027A0 File Offset: 0x000009A0
		public FileHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x0002EDC0 File Offset: 0x0002CFC0
		// (set) Token: 0x060009EB RID: 2539 RVA: 0x0002EDE0 File Offset: 0x0002CFE0
		public unsafe static string _applicationDataPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileHelper.NativeFieldInfoPtr__applicationDataPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileHelper.NativeFieldInfoPtr__applicationDataPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x0002EDF8 File Offset: 0x0002CFF8
		// (set) Token: 0x060009ED RID: 2541 RVA: 0x0002EE18 File Offset: 0x0002D018
		public unsafe static string _applicationTempPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileHelper.NativeFieldInfoPtr__applicationTempPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileHelper.NativeFieldInfoPtr__applicationTempPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x0002EE30 File Offset: 0x0002D030
		// (set) Token: 0x060009EF RID: 2543 RVA: 0x0002EE50 File Offset: 0x0002D050
		public unsafe static string _applicationPersistentPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileHelper.NativeFieldInfoPtr__applicationPersistentPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileHelper.NativeFieldInfoPtr__applicationPersistentPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0002EE68 File Offset: 0x0002D068
		// (set) Token: 0x060009F1 RID: 2545 RVA: 0x0002EE93 File Offset: 0x0002D093
		public unsafe static Il2CppStructArray<char> _invalidFilenameChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileHelper.NativeFieldInfoPtr__invalidFilenameChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileHelper.NativeFieldInfoPtr__invalidFilenameChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x0002EEA8 File Offset: 0x0002D0A8
		// (set) Token: 0x060009F3 RID: 2547 RVA: 0x0002EED3 File Offset: 0x0002D0D3
		public unsafe static Il2CppStructArray<char> _invalidPathChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileHelper.NativeFieldInfoPtr__invalidPathChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileHelper.NativeFieldInfoPtr__invalidPathChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeFieldInfoPtr__applicationDataPath;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeFieldInfoPtr__applicationTempPath;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeFieldInfoPtr__applicationPersistentPath;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeFieldInfoPtr__invalidFilenameChars;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeFieldInfoPtr__invalidPathChars;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeMethodInfoPtr_get_StreamingAssetsPath_Public_Static_get_String_0;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplicationDataPath_Public_Static_get_String_0;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplicationTempPath_Public_Static_get_String_0;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplicationPersistentPath_Public_Static_get_String_0;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeMethodInfoPtr_get_TempFile_Public_Static_get_String_0;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeMethodInfoPtr_get_TempPath_Public_Static_get_String_0;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeMethodInfoPtr_initialize_Private_Static_Void_0;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeMethodInfoPtr_isUnixPath_Public_Static_Boolean_String_0;

		// Token: 0x040006D6 RID: 1750
		private static readonly IntPtr NativeMethodInfoPtr_isWindowsPath_Public_Static_Boolean_String_0;

		// Token: 0x040006D7 RID: 1751
		private static readonly IntPtr NativeMethodInfoPtr_isUNCPath_Public_Static_Boolean_String_0;

		// Token: 0x040006D8 RID: 1752
		private static readonly IntPtr NativeMethodInfoPtr_isURL_Public_Static_Boolean_String_0;

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeMethodInfoPtr_ValidatePath_Public_Static_String_String_Boolean_Boolean_Boolean_0;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeMethodInfoPtr_ValidateFile_Public_Static_String_String_Boolean_0;

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeMethodInfoPtr_HasPathInvalidChars_Public_Static_Boolean_String_Boolean_0;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeMethodInfoPtr_HasFileInvalidChars_Public_Static_Boolean_String_Boolean_0;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeMethodInfoPtr_GetFilesForName_Public_Static_Il2CppStringArray_String_Boolean_Il2CppStringArray_0;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_Boolean_Il2CppStringArray_0;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeMethodInfoPtr_GetDirectories_Public_Static_Il2CppStringArray_String_Boolean_0;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeMethodInfoPtr_GetDrives_Public_Static_Il2CppStringArray_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr_CopyDirectory_Public_Static_Boolean_String_String_Boolean_Boolean_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_CopyFile_Public_Static_Boolean_String_String_Boolean_Boolean_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_MoveDirectory_Public_Static_Boolean_String_String_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_MoveFile_Public_Static_Boolean_String_String_0;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeMethodInfoPtr_RenameDirectory_Public_Static_String_String_String_0;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeMethodInfoPtr_RenameFile_Public_Static_String_String_String_0;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr_DeleteFile_Public_Static_Boolean_String_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_DeleteDirectory_Public_Static_Boolean_String_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_ExistsFile_Public_Static_Boolean_String_0;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeMethodInfoPtr_ExistsDirectory_Public_Static_Boolean_String_0;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectory_Public_Static_String_String_String_0;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectory_Public_Static_Boolean_String_0;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr_CreateFile_Public_Static_String_String_String_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_CreateFile_Public_Static_Boolean_String_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_isDirectory_Public_Static_Boolean_String_Boolean_0;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeMethodInfoPtr_isFile_Public_Static_Boolean_String_Boolean_0;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_GetFileName_Public_Static_String_String_Boolean_0;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentDirectoryName_Public_Static_String_String_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr_GetDirectoryName_Public_Static_String_String_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr_GetFilesize_Public_Static_Int64_String_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr_GetLastModifiedDate_Public_Static_DateTime_String_0;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_Encoding_0;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_Encoding_0;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllText_Public_Static_Boolean_String_String_Encoding_0;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllLines_Public_Static_Boolean_String_Il2CppStringArray_Encoding_0;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeMethodInfoPtr_WriteAllBytes_Public_Static_Boolean_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeMethodInfoPtr_ShowPath_Public_Static_Boolean_String_0;

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeMethodInfoPtr_ShowFile_Public_Static_Boolean_String_0;

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeMethodInfoPtr_OpenFile_Public_Static_Boolean_String_0;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeMethodInfoPtr_PathHasInvalidChars_Public_Static_Boolean_String_0;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeMethodInfoPtr_FileHasInvalidChars_Public_Static_Boolean_String_0;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeMethodInfoPtr_CopyPath_Public_Static_Boolean_String_String_Boolean_0;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeMethodInfoPtr_MovePath_Public_Static_Boolean_String_String_0;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeMethodInfoPtr_copyAll_Private_Static_Void_DirectoryInfo_DirectoryInfo_0;

		// Token: 0x0200008D RID: 141
		[ObfuscatedName("Crosstales.Common.Util.FileHelper/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique : Object
		{
			// Token: 0x060009F4 RID: 2548 RVA: 0x0002EEE8 File Offset: 0x0002D0E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009F5 RID: 2549 RVA: 0x0002EF34 File Offset: 0x0002D134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037689, XrefRangeEnd = 1037693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetFilesForName_b__26_0(string extension)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(extension);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeMethodInfoPtr__GetFilesForName_b__26_0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060009F6 RID: 2550 RVA: 0x0002EF9C File Offset: 0x0002D19C
			[CallerCount(0)]
			public unsafe string _GetFilesForName_b__26_1(string q)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(q);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeMethodInfoPtr__GetFilesForName_b__26_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060009F7 RID: 2551 RVA: 0x0002F000 File Offset: 0x0002D200
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique()
			{
				Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileHelper>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr);
				FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr, "<>9");
				FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr, "<>9__26_0");
				FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9__26_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr, "<>9__26_1");
				FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr, 100664350);
				FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeMethodInfoPtr__GetFilesForName_b__26_0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr, 100664351);
				FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeMethodInfoPtr__GetFilesForName_b__26_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>.NativeClassPtr, 100664352);
			}

			// Token: 0x060009F8 RID: 2552 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700034F RID: 847
			// (get) Token: 0x060009F9 RID: 2553 RVA: 0x0002F0A4 File Offset: 0x0002D2A4
			// (set) Token: 0x060009FA RID: 2554 RVA: 0x0002F0CF File Offset: 0x0002D2CF
			public unsafe static FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000350 RID: 848
			// (get) Token: 0x060009FB RID: 2555 RVA: 0x0002F0E4 File Offset: 0x0002D2E4
			// (set) Token: 0x060009FC RID: 2556 RVA: 0x0002F10F File Offset: 0x0002D30F
			public unsafe static Func<string, bool> __9__26_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9__26_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000351 RID: 849
			// (get) Token: 0x060009FD RID: 2557 RVA: 0x0002F124 File Offset: 0x0002D324
			// (set) Token: 0x060009FE RID: 2558 RVA: 0x0002F14F File Offset: 0x0002D34F
			public unsafe static Func<string, string> __9__26_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9__26_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileHelper.ObjectCompilerGeneratedNPrivateSealedObFu2StBoFu2StStUnique.NativeFieldInfoPtr___9__26_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000705 RID: 1797
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000706 RID: 1798
			private static readonly IntPtr NativeFieldInfoPtr___9__26_0;

			// Token: 0x04000707 RID: 1799
			private static readonly IntPtr NativeFieldInfoPtr___9__26_1;

			// Token: 0x04000708 RID: 1800
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000709 RID: 1801
			private static readonly IntPtr NativeMethodInfoPtr__GetFilesForName_b__26_0_Internal_Boolean_String_0;

			// Token: 0x0400070A RID: 1802
			private static readonly IntPtr NativeMethodInfoPtr__GetFilesForName_b__26_1_Internal_String_String_0;
		}
	}
}
