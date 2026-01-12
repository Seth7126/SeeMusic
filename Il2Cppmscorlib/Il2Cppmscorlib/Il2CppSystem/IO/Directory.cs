using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.IO
{
	// Token: 0x0200077E RID: 1918
	public static class Directory : Object
	{
		// Token: 0x06005EAE RID: 24238 RVA: 0x002036E0 File Offset: 0x002018E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369229, XrefRangeEnd = 1369238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DirectoryInfo GetParent(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetParent_Public_Static_DirectoryInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DirectoryInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06005EAF RID: 24239 RVA: 0x00203740 File Offset: 0x00201940
		[CallerCount(44)]
		[CachedScanResults(RefRangeStart = 1369247, RefRangeEnd = 1369291, XrefRangeStart = 1369238, XrefRangeEnd = 1369247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DirectoryInfo CreateDirectory(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_CreateDirectory_Public_Static_DirectoryInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DirectoryInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06005EB0 RID: 24240 RVA: 0x002037A0 File Offset: 0x002019A0
		[CallerCount(72)]
		[CachedScanResults(RefRangeStart = 1369298, RefRangeEnd = 1369370, XrefRangeStart = 1369291, XrefRangeEnd = 1369298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Exists(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_Exists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005EB1 RID: 24241 RVA: 0x002037F8 File Offset: 0x002019F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369383, RefRangeEnd = 1369384, XrefRangeStart = 1369370, XrefRangeEnd = 1369383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFiles(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06005EB2 RID: 24242 RVA: 0x00203858 File Offset: 0x00201A58
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1369395, RefRangeEnd = 1369399, XrefRangeStart = 1369384, XrefRangeEnd = 1369395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFiles(string path, string searchPattern)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005EB3 RID: 24243 RVA: 0x002038D0 File Offset: 0x00201AD0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1369407, RefRangeEnd = 1369414, XrefRangeStart = 1369399, XrefRangeEnd = 1369407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005EB4 RID: 24244 RVA: 0x0020395C File Offset: 0x00201B5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369414, XrefRangeEnd = 1369418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFiles(string path, string searchPattern, EnumerationOptions enumerationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumerationOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005EB5 RID: 24245 RVA: 0x002039EC File Offset: 0x00201BEC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1369425, RefRangeEnd = 1369433, XrefRangeStart = 1369418, XrefRangeEnd = 1369425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> InternalEnumeratePaths(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchTarget;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_InternalEnumeratePaths_Internal_Static_IEnumerable_1_String_String_String_SearchTarget_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06005EB6 RID: 24246 RVA: 0x00203A90 File Offset: 0x00201C90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369438, RefRangeEnd = 1369439, XrefRangeStart = 1369433, XrefRangeEnd = 1369438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, SearchOption searchOption)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_EnumerateDirectories_Public_Static_IEnumerable_1_String_String_String_SearchOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06005EB7 RID: 24247 RVA: 0x00203B1C File Offset: 0x00201D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369439, XrefRangeEnd = 1369440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> EnumerateDirectories(string path, string searchPattern, EnumerationOptions enumerationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumerationOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_EnumerateDirectories_Public_Static_IEnumerable_1_String_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06005EB8 RID: 24248 RVA: 0x00203BAC File Offset: 0x00201DAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1369445, RefRangeEnd = 1369447, XrefRangeStart = 1369440, XrefRangeEnd = 1369445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> EnumerateFiles(string path, string searchPattern, SearchOption searchOption)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_EnumerateFiles_Public_Static_IEnumerable_1_String_String_String_SearchOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06005EB9 RID: 24249 RVA: 0x00203C38 File Offset: 0x00201E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369447, XrefRangeEnd = 1369448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> EnumerateFiles(string path, string searchPattern, EnumerationOptions enumerationOptions)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumerationOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_EnumerateFiles_Public_Static_IEnumerable_1_String_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06005EBA RID: 24250 RVA: 0x00203CC8 File Offset: 0x00201EC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369455, RefRangeEnd = 1369456, XrefRangeStart = 1369448, XrefRangeEnd = 1369455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InternalGetDirectoryRoot(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_InternalGetDirectoryRoot_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005EBB RID: 24251 RVA: 0x00203D1C File Offset: 0x00201F1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1369457, RefRangeEnd = 1369462, XrefRangeStart = 1369456, XrefRangeEnd = 1369457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetCurrentDirectory()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetCurrentDirectory_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005EBC RID: 24252 RVA: 0x00203D58 File Offset: 0x00201F58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1369543, RefRangeEnd = 1369545, XrefRangeStart = 1369462, XrefRangeEnd = 1369543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Move(string sourceDirName, string destDirName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sourceDirName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destDirName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_Move_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EBD RID: 24253 RVA: 0x00203DBC File Offset: 0x00201FBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369550, RefRangeEnd = 1369551, XrefRangeStart = 1369545, XrefRangeEnd = 1369550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Delete(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_Delete_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005EBE RID: 24254 RVA: 0x00203E08 File Offset: 0x00202008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1369556, RefRangeEnd = 1369559, XrefRangeStart = 1369551, XrefRangeEnd = 1369556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Delete(string path, bool recursive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref recursive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_Delete_Public_Static_Void_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EBF RID: 24255 RVA: 0x00203E68 File Offset: 0x00202068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369560, RefRangeEnd = 1369561, XrefRangeStart = 1369559, XrefRangeEnd = 1369560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetLogicalDrives()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06005EC0 RID: 24256 RVA: 0x00203EB0 File Offset: 0x002020B0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1369565, RefRangeEnd = 1369569, XrefRangeStart = 1369561, XrefRangeEnd = 1369565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InsecureGetCurrentDirectory()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Directory.NativeMethodInfoPtr_InsecureGetCurrentDirectory_Internal_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005EC1 RID: 24257 RVA: 0x00203EEC File Offset: 0x002020EC
		// Note: this type is marked as 'beforefieldinit'.
		static Directory()
		{
			Il2CppClassPointerStore<Directory>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "Directory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Directory>.NativeClassPtr);
			Directory.NativeMethodInfoPtr_GetParent_Public_Static_DirectoryInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100675999);
			Directory.NativeMethodInfoPtr_CreateDirectory_Public_Static_DirectoryInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676000);
			Directory.NativeMethodInfoPtr_Exists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676001);
			Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676002);
			Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676003);
			Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676004);
			Directory.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676005);
			Directory.NativeMethodInfoPtr_InternalEnumeratePaths_Internal_Static_IEnumerable_1_String_String_String_SearchTarget_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676006);
			Directory.NativeMethodInfoPtr_EnumerateDirectories_Public_Static_IEnumerable_1_String_String_String_SearchOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676007);
			Directory.NativeMethodInfoPtr_EnumerateDirectories_Public_Static_IEnumerable_1_String_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676008);
			Directory.NativeMethodInfoPtr_EnumerateFiles_Public_Static_IEnumerable_1_String_String_String_SearchOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676009);
			Directory.NativeMethodInfoPtr_EnumerateFiles_Public_Static_IEnumerable_1_String_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676010);
			Directory.NativeMethodInfoPtr_InternalGetDirectoryRoot_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676011);
			Directory.NativeMethodInfoPtr_GetCurrentDirectory_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676012);
			Directory.NativeMethodInfoPtr_Move_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676013);
			Directory.NativeMethodInfoPtr_Delete_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676014);
			Directory.NativeMethodInfoPtr_Delete_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676015);
			Directory.NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676016);
			Directory.NativeMethodInfoPtr_InsecureGetCurrentDirectory_Internal_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Directory>.NativeClassPtr, 100676017);
		}

		// Token: 0x06005EC2 RID: 24258 RVA: 0x0000215C File Offset: 0x0000035C
		public Directory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004ED9 RID: 20185
		private static readonly IntPtr NativeMethodInfoPtr_GetParent_Public_Static_DirectoryInfo_String_0;

		// Token: 0x04004EDA RID: 20186
		private static readonly IntPtr NativeMethodInfoPtr_CreateDirectory_Public_Static_DirectoryInfo_String_0;

		// Token: 0x04004EDB RID: 20187
		private static readonly IntPtr NativeMethodInfoPtr_Exists_Public_Static_Boolean_String_0;

		// Token: 0x04004EDC RID: 20188
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_0;

		// Token: 0x04004EDD RID: 20189
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_0;

		// Token: 0x04004EDE RID: 20190
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0;

		// Token: 0x04004EDF RID: 20191
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_EnumerationOptions_0;

		// Token: 0x04004EE0 RID: 20192
		private static readonly IntPtr NativeMethodInfoPtr_InternalEnumeratePaths_Internal_Static_IEnumerable_1_String_String_String_SearchTarget_EnumerationOptions_0;

		// Token: 0x04004EE1 RID: 20193
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateDirectories_Public_Static_IEnumerable_1_String_String_String_SearchOption_0;

		// Token: 0x04004EE2 RID: 20194
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateDirectories_Public_Static_IEnumerable_1_String_String_String_EnumerationOptions_0;

		// Token: 0x04004EE3 RID: 20195
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateFiles_Public_Static_IEnumerable_1_String_String_String_SearchOption_0;

		// Token: 0x04004EE4 RID: 20196
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateFiles_Public_Static_IEnumerable_1_String_String_String_EnumerationOptions_0;

		// Token: 0x04004EE5 RID: 20197
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetDirectoryRoot_Internal_Static_String_String_0;

		// Token: 0x04004EE6 RID: 20198
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentDirectory_Public_Static_String_0;

		// Token: 0x04004EE7 RID: 20199
		private static readonly IntPtr NativeMethodInfoPtr_Move_Public_Static_Void_String_String_0;

		// Token: 0x04004EE8 RID: 20200
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Static_Void_String_0;

		// Token: 0x04004EE9 RID: 20201
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Static_Void_String_Boolean_0;

		// Token: 0x04004EEA RID: 20202
		private static readonly IntPtr NativeMethodInfoPtr_GetLogicalDrives_Public_Static_Il2CppStringArray_0;

		// Token: 0x04004EEB RID: 20203
		private static readonly IntPtr NativeMethodInfoPtr_InsecureGetCurrentDirectory_Internal_Static_String_0;
	}
}
