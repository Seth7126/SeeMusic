using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Buffers;
using Il2CppSystem.Text;

namespace Il2CppSystem.IO
{
	// Token: 0x020007A7 RID: 1959
	public static class Path : Object
	{
		// Token: 0x0600622F RID: 25135 RVA: 0x00216FF4 File Offset: 0x002151F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1374607, RefRangeEnd = 1374609, XrefRangeStart = 1374587, XrefRangeEnd = 1374607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ChangeExtension(string path, string extension)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(extension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_ChangeExtension_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006230 RID: 25136 RVA: 0x00217060 File Offset: 0x00215260
		[CallerCount(159)]
		[CachedScanResults(RefRangeStart = 1374633, RefRangeEnd = 1374792, XrefRangeStart = 1374609, XrefRangeEnd = 1374633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Combine(string path1, string path2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_Combine_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006231 RID: 25137 RVA: 0x002170CC File Offset: 0x002152CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374792, XrefRangeEnd = 1374835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CleanPath(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_CleanPath_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006232 RID: 25138 RVA: 0x00217120 File Offset: 0x00215320
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1374868, RefRangeEnd = 1374889, XrefRangeStart = 1374835, XrefRangeEnd = 1374868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDirectoryName(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetDirectoryName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006233 RID: 25139 RVA: 0x00217174 File Offset: 0x00215374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374889, XrefRangeEnd = 1374898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> GetDirectoryName(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetDirectoryName_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06006234 RID: 25140 RVA: 0x002171CC File Offset: 0x002153CC
		[CallerCount(70)]
		[CachedScanResults(RefRangeStart = 1374914, RefRangeEnd = 1374984, XrefRangeStart = 1374898, XrefRangeEnd = 1374914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetExtension(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006235 RID: 25141 RVA: 0x00217220 File Offset: 0x00215420
		[CallerCount(63)]
		[CachedScanResults(RefRangeStart = 1374994, RefRangeEnd = 1375057, XrefRangeStart = 1374984, XrefRangeEnd = 1374994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFileName(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFileName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006236 RID: 25142 RVA: 0x00217274 File Offset: 0x00215474
		[CallerCount(48)]
		[CachedScanResults(RefRangeStart = 1375062, RefRangeEnd = 1375110, XrefRangeStart = 1375057, XrefRangeEnd = 1375062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFileNameWithoutExtension(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFileNameWithoutExtension_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006237 RID: 25143 RVA: 0x002172C8 File Offset: 0x002154C8
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 1375115, RefRangeEnd = 1375155, XrefRangeStart = 1375110, XrefRangeEnd = 1375115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFullPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFullPath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006238 RID: 25144 RVA: 0x0021731C File Offset: 0x0021551C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1375159, RefRangeEnd = 1375160, XrefRangeStart = 1375155, XrefRangeEnd = 1375159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFullPathInternal(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFullPathInternal_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006239 RID: 25145 RVA: 0x00217370 File Offset: 0x00215570
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1375160, XrefRangeEnd = 1375165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetFullPathName(string path, int numBufferChars, StringBuilder buffer, ref IntPtr lpFilePartOrNull)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numBufferChars;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpFilePartOrNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFullPathName_Private_Static_Int32_String_Int32_StringBuilder_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600623A RID: 25146 RVA: 0x00217408 File Offset: 0x00215608
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1375189, RefRangeEnd = 1375190, XrefRangeStart = 1375165, XrefRangeEnd = 1375189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFullPathName(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFullPathName_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600623B RID: 25147 RVA: 0x0021745C File Offset: 0x0021565C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1375211, RefRangeEnd = 1375212, XrefRangeStart = 1375190, XrefRangeEnd = 1375211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string WindowsDriveAdjustment(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_WindowsDriveAdjustment_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600623C RID: 25148 RVA: 0x002174B0 File Offset: 0x002156B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1375311, RefRangeEnd = 1375316, XrefRangeStart = 1375212, XrefRangeEnd = 1375311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string InsecureGetFullPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_InsecureGetFullPath_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600623D RID: 25149 RVA: 0x00217504 File Offset: 0x00215704
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1375320, RefRangeEnd = 1375344, XrefRangeStart = 1375316, XrefRangeEnd = 1375320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDirectorySeparator(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_IsDirectorySeparator_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600623E RID: 25150 RVA: 0x00217558 File Offset: 0x00215758
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1375408, RefRangeEnd = 1375414, XrefRangeStart = 1375344, XrefRangeEnd = 1375408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPathRoot(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetPathRoot_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600623F RID: 25151 RVA: 0x002175AC File Offset: 0x002157AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1375461, RefRangeEnd = 1375464, XrefRangeStart = 1375414, XrefRangeEnd = 1375461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTempFileName()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetTempFileName_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006240 RID: 25152 RVA: 0x002175E8 File Offset: 0x002157E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1375481, RefRangeEnd = 1375485, XrefRangeStart = 1375464, XrefRangeEnd = 1375481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTempPath()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetTempPath_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006241 RID: 25153 RVA: 0x00217624 File Offset: 0x00215824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1375485, XrefRangeEnd = 1375486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string get_temp_path()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_get_temp_path_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006242 RID: 25154 RVA: 0x00217660 File Offset: 0x00215860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1375486, XrefRangeEnd = 1375497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPathRooted(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_IsPathRooted_Public_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006243 RID: 25155 RVA: 0x002176C0 File Offset: 0x002158C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1375518, RefRangeEnd = 1375524, XrefRangeStart = 1375497, XrefRangeEnd = 1375518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPathRooted(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_IsPathRooted_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006244 RID: 25156 RVA: 0x00217718 File Offset: 0x00215918
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1375529, RefRangeEnd = 1375548, XrefRangeStart = 1375524, XrefRangeEnd = 1375529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetInvalidFileNameChars()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetInvalidFileNameChars_Public_Static_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06006245 RID: 25157 RVA: 0x00217760 File Offset: 0x00215960
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1375556, RefRangeEnd = 1375566, XrefRangeStart = 1375548, XrefRangeEnd = 1375556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetInvalidPathChars()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetInvalidPathChars_Public_Static_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
		}

		// Token: 0x06006246 RID: 25158 RVA: 0x002177A8 File Offset: 0x002159A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1375566, XrefRangeEnd = 1375572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int findExtension(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_findExtension_Private_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006247 RID: 25159 RVA: 0x00217800 File Offset: 0x00215A00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1375600, RefRangeEnd = 1375602, XrefRangeStart = 1375572, XrefRangeEnd = 1375600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetServerAndShare(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetServerAndShare_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006248 RID: 25160 RVA: 0x00217854 File Offset: 0x00215A54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1375629, RefRangeEnd = 1375631, XrefRangeStart = 1375602, XrefRangeEnd = 1375629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameRoot(string root, string path)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_SameRoot_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006249 RID: 25161 RVA: 0x002178C4 File Offset: 0x00215AC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1375732, RefRangeEnd = 1375733, XrefRangeStart = 1375631, XrefRangeEnd = 1375732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CanonicalizePath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_CanonicalizePath_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600624A RID: 25162 RVA: 0x00217918 File Offset: 0x00215B18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1375786, RefRangeEnd = 1375788, XrefRangeStart = 1375733, XrefRangeEnd = 1375786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Combine(Il2CppStringArray paths = null)
		{
			if (paths == null)
			{
				paths = new Il2CppStringArray(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_Combine_Public_Static_String_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600624B RID: 25163 RVA: 0x00217980 File Offset: 0x00215B80
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1375830, RefRangeEnd = 1375835, XrefRangeStart = 1375788, XrefRangeEnd = 1375830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Combine(string path1, string path2, string path3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_Combine_Public_Static_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600624C RID: 25164 RVA: 0x00217A04 File Offset: 0x00215C04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1375847, RefRangeEnd = 1375850, XrefRangeStart = 1375835, XrefRangeEnd = 1375847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> GetFileName(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_GetFileName_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x0600624D RID: 25165 RVA: 0x00217A5C File Offset: 0x00215C5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1375855, RefRangeEnd = 1375857, XrefRangeStart = 1375850, XrefRangeEnd = 1375855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path2));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_Join_Public_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600624E RID: 25166 RVA: 0x00217AD4 File Offset: 0x00215CD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1375886, RefRangeEnd = 1375888, XrefRangeStart = 1375857, XrefRangeEnd = 1375886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path2));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path3));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_Join_Public_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600624F RID: 25167 RVA: 0x00217B68 File Offset: 0x00215D68
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1375923, RefRangeEnd = 1375928, XrefRangeStart = 1375888, XrefRangeEnd = 1375923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string JoinInternal(ReadOnlySpan<char> first, ReadOnlySpan<char> second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(first));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(second));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_JoinInternal_Private_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006250 RID: 25168 RVA: 0x00217BE0 File Offset: 0x00215DE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1375971, RefRangeEnd = 1375972, XrefRangeStart = 1375928, XrefRangeEnd = 1375971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string JoinInternal(ReadOnlySpan<char> first, ReadOnlySpan<char> second, ReadOnlySpan<char> third)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(first));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(second));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(third));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.NativeMethodInfoPtr_JoinInternal_Private_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06006251 RID: 25169 RVA: 0x00217C72 File Offset: 0x00215E72
		public static string Combine(params string[] paths)
		{
			return Path.Combine(new Il2CppStringArray(paths));
		}

		// Token: 0x06006252 RID: 25170 RVA: 0x00217C84 File Offset: 0x00215E84
		// Note: this type is marked as 'beforefieldinit'.
		static Path()
		{
			Il2CppClassPointerStore<Path>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "Path");
			Path.NativeFieldInfoPtr_InvalidPathChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "InvalidPathChars");
			Path.NativeFieldInfoPtr_AltDirectorySeparatorChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "AltDirectorySeparatorChar");
			Path.NativeFieldInfoPtr_DirectorySeparatorChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "DirectorySeparatorChar");
			Path.NativeFieldInfoPtr_PathSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "PathSeparator");
			Path.NativeFieldInfoPtr_DirectorySeparatorStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "DirectorySeparatorStr");
			Path.NativeFieldInfoPtr_VolumeSeparatorChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "VolumeSeparatorChar");
			Path.NativeFieldInfoPtr_PathSeparatorChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "PathSeparatorChars");
			Path.NativeFieldInfoPtr_dirEqualsVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "dirEqualsVolume");
			Path.NativeFieldInfoPtr_trimEndCharsWindows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "trimEndCharsWindows");
			Path.NativeFieldInfoPtr_trimEndCharsUnix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path>.NativeClassPtr, "trimEndCharsUnix");
			Path.NativeMethodInfoPtr_ChangeExtension_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676480);
			Path.NativeMethodInfoPtr_Combine_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676481);
			Path.NativeMethodInfoPtr_CleanPath_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676482);
			Path.NativeMethodInfoPtr_GetDirectoryName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676483);
			Path.NativeMethodInfoPtr_GetDirectoryName_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676484);
			Path.NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676485);
			Path.NativeMethodInfoPtr_GetFileName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676486);
			Path.NativeMethodInfoPtr_GetFileNameWithoutExtension_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676487);
			Path.NativeMethodInfoPtr_GetFullPath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676488);
			Path.NativeMethodInfoPtr_GetFullPathInternal_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676489);
			Path.NativeMethodInfoPtr_GetFullPathName_Private_Static_Int32_String_Int32_StringBuilder_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676490);
			Path.NativeMethodInfoPtr_GetFullPathName_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676491);
			Path.NativeMethodInfoPtr_WindowsDriveAdjustment_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676492);
			Path.NativeMethodInfoPtr_InsecureGetFullPath_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676493);
			Path.NativeMethodInfoPtr_IsDirectorySeparator_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676494);
			Path.NativeMethodInfoPtr_GetPathRoot_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676495);
			Path.NativeMethodInfoPtr_GetTempFileName_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676496);
			Path.NativeMethodInfoPtr_GetTempPath_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676497);
			Path.NativeMethodInfoPtr_get_temp_path_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676498);
			Path.NativeMethodInfoPtr_IsPathRooted_Public_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676499);
			Path.NativeMethodInfoPtr_IsPathRooted_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676500);
			Path.NativeMethodInfoPtr_GetInvalidFileNameChars_Public_Static_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676501);
			Path.NativeMethodInfoPtr_GetInvalidPathChars_Public_Static_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676502);
			Path.NativeMethodInfoPtr_findExtension_Private_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676503);
			Path.NativeMethodInfoPtr_GetServerAndShare_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676505);
			Path.NativeMethodInfoPtr_SameRoot_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676506);
			Path.NativeMethodInfoPtr_CanonicalizePath_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676507);
			Path.NativeMethodInfoPtr_Combine_Public_Static_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676508);
			Path.NativeMethodInfoPtr_Combine_Public_Static_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676509);
			Path.NativeMethodInfoPtr_GetFileName_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676510);
			Path.NativeMethodInfoPtr_Join_Public_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676511);
			Path.NativeMethodInfoPtr_Join_Public_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676512);
			Path.NativeMethodInfoPtr_JoinInternal_Private_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676513);
			Path.NativeMethodInfoPtr_JoinInternal_Private_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path>.NativeClassPtr, 100676514);
		}

		// Token: 0x06006253 RID: 25171 RVA: 0x0000215C File Offset: 0x0000035C
		public Path(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170018F1 RID: 6385
		// (get) Token: 0x06006254 RID: 25172 RVA: 0x0021801C File Offset: 0x0021621C
		// (set) Token: 0x06006255 RID: 25173 RVA: 0x00218047 File Offset: 0x00216247
		public unsafe static Il2CppStructArray<char> InvalidPathChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_InvalidPathChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_InvalidPathChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x06006256 RID: 25174 RVA: 0x0021805C File Offset: 0x0021625C
		// (set) Token: 0x06006257 RID: 25175 RVA: 0x0021807A File Offset: 0x0021627A
		public unsafe static char AltDirectorySeparatorChar
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_AltDirectorySeparatorChar, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_AltDirectorySeparatorChar, (void*)(&value));
			}
		}

		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x06006258 RID: 25176 RVA: 0x0021808C File Offset: 0x0021628C
		// (set) Token: 0x06006259 RID: 25177 RVA: 0x002180AA File Offset: 0x002162AA
		public unsafe static char DirectorySeparatorChar
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_DirectorySeparatorChar, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_DirectorySeparatorChar, (void*)(&value));
			}
		}

		// Token: 0x170018F4 RID: 6388
		// (get) Token: 0x0600625A RID: 25178 RVA: 0x002180BC File Offset: 0x002162BC
		// (set) Token: 0x0600625B RID: 25179 RVA: 0x002180DA File Offset: 0x002162DA
		public unsafe static char PathSeparator
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_PathSeparator, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_PathSeparator, (void*)(&value));
			}
		}

		// Token: 0x170018F5 RID: 6389
		// (get) Token: 0x0600625C RID: 25180 RVA: 0x002180EC File Offset: 0x002162EC
		// (set) Token: 0x0600625D RID: 25181 RVA: 0x0021810C File Offset: 0x0021630C
		public unsafe static string DirectorySeparatorStr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_DirectorySeparatorStr, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_DirectorySeparatorStr, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170018F6 RID: 6390
		// (get) Token: 0x0600625E RID: 25182 RVA: 0x00218124 File Offset: 0x00216324
		// (set) Token: 0x0600625F RID: 25183 RVA: 0x00218142 File Offset: 0x00216342
		public unsafe static char VolumeSeparatorChar
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_VolumeSeparatorChar, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_VolumeSeparatorChar, (void*)(&value));
			}
		}

		// Token: 0x170018F7 RID: 6391
		// (get) Token: 0x06006260 RID: 25184 RVA: 0x00218154 File Offset: 0x00216354
		// (set) Token: 0x06006261 RID: 25185 RVA: 0x0021817F File Offset: 0x0021637F
		public unsafe static Il2CppStructArray<char> PathSeparatorChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_PathSeparatorChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_PathSeparatorChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018F8 RID: 6392
		// (get) Token: 0x06006262 RID: 25186 RVA: 0x00218194 File Offset: 0x00216394
		// (set) Token: 0x06006263 RID: 25187 RVA: 0x002181B2 File Offset: 0x002163B2
		public unsafe static bool dirEqualsVolume
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_dirEqualsVolume, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_dirEqualsVolume, (void*)(&value));
			}
		}

		// Token: 0x170018F9 RID: 6393
		// (get) Token: 0x06006264 RID: 25188 RVA: 0x002181C4 File Offset: 0x002163C4
		// (set) Token: 0x06006265 RID: 25189 RVA: 0x002181EF File Offset: 0x002163EF
		public unsafe static Il2CppStructArray<char> trimEndCharsWindows
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_trimEndCharsWindows, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_trimEndCharsWindows, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170018FA RID: 6394
		// (get) Token: 0x06006266 RID: 25190 RVA: 0x00218204 File Offset: 0x00216404
		// (set) Token: 0x06006267 RID: 25191 RVA: 0x0021822F File Offset: 0x0021642F
		public unsafe static Il2CppStructArray<char> trimEndCharsUnix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Path.NativeFieldInfoPtr_trimEndCharsUnix, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Path.NativeFieldInfoPtr_trimEndCharsUnix, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040051A7 RID: 20903
		private static readonly IntPtr NativeFieldInfoPtr_InvalidPathChars;

		// Token: 0x040051A8 RID: 20904
		private static readonly IntPtr NativeFieldInfoPtr_AltDirectorySeparatorChar;

		// Token: 0x040051A9 RID: 20905
		private static readonly IntPtr NativeFieldInfoPtr_DirectorySeparatorChar;

		// Token: 0x040051AA RID: 20906
		private static readonly IntPtr NativeFieldInfoPtr_PathSeparator;

		// Token: 0x040051AB RID: 20907
		private static readonly IntPtr NativeFieldInfoPtr_DirectorySeparatorStr;

		// Token: 0x040051AC RID: 20908
		private static readonly IntPtr NativeFieldInfoPtr_VolumeSeparatorChar;

		// Token: 0x040051AD RID: 20909
		private static readonly IntPtr NativeFieldInfoPtr_PathSeparatorChars;

		// Token: 0x040051AE RID: 20910
		private static readonly IntPtr NativeFieldInfoPtr_dirEqualsVolume;

		// Token: 0x040051AF RID: 20911
		private static readonly IntPtr NativeFieldInfoPtr_trimEndCharsWindows;

		// Token: 0x040051B0 RID: 20912
		private static readonly IntPtr NativeFieldInfoPtr_trimEndCharsUnix;

		// Token: 0x040051B1 RID: 20913
		private static readonly IntPtr NativeMethodInfoPtr_ChangeExtension_Public_Static_String_String_String_0;

		// Token: 0x040051B2 RID: 20914
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Public_Static_String_String_String_0;

		// Token: 0x040051B3 RID: 20915
		private static readonly IntPtr NativeMethodInfoPtr_CleanPath_Internal_Static_String_String_0;

		// Token: 0x040051B4 RID: 20916
		private static readonly IntPtr NativeMethodInfoPtr_GetDirectoryName_Public_Static_String_String_0;

		// Token: 0x040051B5 RID: 20917
		private static readonly IntPtr NativeMethodInfoPtr_GetDirectoryName_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040051B6 RID: 20918
		private static readonly IntPtr NativeMethodInfoPtr_GetExtension_Public_Static_String_String_0;

		// Token: 0x040051B7 RID: 20919
		private static readonly IntPtr NativeMethodInfoPtr_GetFileName_Public_Static_String_String_0;

		// Token: 0x040051B8 RID: 20920
		private static readonly IntPtr NativeMethodInfoPtr_GetFileNameWithoutExtension_Public_Static_String_String_0;

		// Token: 0x040051B9 RID: 20921
		private static readonly IntPtr NativeMethodInfoPtr_GetFullPath_Public_Static_String_String_0;

		// Token: 0x040051BA RID: 20922
		private static readonly IntPtr NativeMethodInfoPtr_GetFullPathInternal_Internal_Static_String_String_0;

		// Token: 0x040051BB RID: 20923
		private static readonly IntPtr NativeMethodInfoPtr_GetFullPathName_Private_Static_Int32_String_Int32_StringBuilder_byref_IntPtr_0;

		// Token: 0x040051BC RID: 20924
		private static readonly IntPtr NativeMethodInfoPtr_GetFullPathName_Internal_Static_String_String_0;

		// Token: 0x040051BD RID: 20925
		private static readonly IntPtr NativeMethodInfoPtr_WindowsDriveAdjustment_Internal_Static_String_String_0;

		// Token: 0x040051BE RID: 20926
		private static readonly IntPtr NativeMethodInfoPtr_InsecureGetFullPath_Internal_Static_String_String_0;

		// Token: 0x040051BF RID: 20927
		private static readonly IntPtr NativeMethodInfoPtr_IsDirectorySeparator_Internal_Static_Boolean_Char_0;

		// Token: 0x040051C0 RID: 20928
		private static readonly IntPtr NativeMethodInfoPtr_GetPathRoot_Public_Static_String_String_0;

		// Token: 0x040051C1 RID: 20929
		private static readonly IntPtr NativeMethodInfoPtr_GetTempFileName_Public_Static_String_0;

		// Token: 0x040051C2 RID: 20930
		private static readonly IntPtr NativeMethodInfoPtr_GetTempPath_Public_Static_String_0;

		// Token: 0x040051C3 RID: 20931
		private static readonly IntPtr NativeMethodInfoPtr_get_temp_path_Private_Static_String_0;

		// Token: 0x040051C4 RID: 20932
		private static readonly IntPtr NativeMethodInfoPtr_IsPathRooted_Public_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x040051C5 RID: 20933
		private static readonly IntPtr NativeMethodInfoPtr_IsPathRooted_Public_Static_Boolean_String_0;

		// Token: 0x040051C6 RID: 20934
		private static readonly IntPtr NativeMethodInfoPtr_GetInvalidFileNameChars_Public_Static_Il2CppStructArray_1_Char_0;

		// Token: 0x040051C7 RID: 20935
		private static readonly IntPtr NativeMethodInfoPtr_GetInvalidPathChars_Public_Static_Il2CppStructArray_1_Char_0;

		// Token: 0x040051C8 RID: 20936
		private static readonly IntPtr NativeMethodInfoPtr_findExtension_Private_Static_Int32_String_0;

		// Token: 0x040051C9 RID: 20937
		private static readonly IntPtr NativeMethodInfoPtr_GetServerAndShare_Private_Static_String_String_0;

		// Token: 0x040051CA RID: 20938
		private static readonly IntPtr NativeMethodInfoPtr_SameRoot_Private_Static_Boolean_String_String_0;

		// Token: 0x040051CB RID: 20939
		private static readonly IntPtr NativeMethodInfoPtr_CanonicalizePath_Private_Static_String_String_0;

		// Token: 0x040051CC RID: 20940
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Public_Static_String_Il2CppStringArray_0;

		// Token: 0x040051CD RID: 20941
		private static readonly IntPtr NativeMethodInfoPtr_Combine_Public_Static_String_String_String_String_0;

		// Token: 0x040051CE RID: 20942
		private static readonly IntPtr NativeMethodInfoPtr_GetFileName_Public_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040051CF RID: 20943
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040051D0 RID: 20944
		private static readonly IntPtr NativeMethodInfoPtr_Join_Public_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040051D1 RID: 20945
		private static readonly IntPtr NativeMethodInfoPtr_JoinInternal_Private_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040051D2 RID: 20946
		private static readonly IntPtr NativeMethodInfoPtr_JoinInternal_Private_Static_String_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x020007A8 RID: 1960
		[ObfuscatedName("System.IO.Path/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique : Object
		{
			// Token: 0x06006268 RID: 25192 RVA: 0x00218244 File Offset: 0x00216444
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006269 RID: 25193 RVA: 0x00218290 File Offset: 0x00216490
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374546, XrefRangeEnd = 1374562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _JoinInternal_b__59_0(Span<char> destination, ValueTuple<IntPtr, int, IntPtr, int, bool> state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(state));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeMethodInfoPtr__JoinInternal_b__59_0_Internal_Void_Span_1_Char_ValueTuple_5_IntPtr_Int32_IntPtr_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600626A RID: 25194 RVA: 0x0021830C File Offset: 0x0021650C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1374562, XrefRangeEnd = 1374587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _JoinInternal_b__60_0(Span<char> destination, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>> state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(state));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeMethodInfoPtr__JoinInternal_b__60_0_Internal_Void_Span_1_Char_ValueTuple_8_IntPtr_Int32_IntPtr_Int32_IntPtr_Int32_Boolean_ValueTuple_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600626B RID: 25195 RVA: 0x00218388 File Offset: 0x00216588
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique()
			{
				Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Path>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr);
				Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr, "<>9");
				Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9__59_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr, "<>9__59_0");
				Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9__60_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr, "<>9__60_0");
				Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr, 100676516);
				Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeMethodInfoPtr__JoinInternal_b__59_0_Internal_Void_Span_1_Char_ValueTuple_5_IntPtr_Int32_IntPtr_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr, 100676517);
				Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeMethodInfoPtr__JoinInternal_b__60_0_Internal_Void_Span_1_Char_ValueTuple_8_IntPtr_Int32_IntPtr_Int32_IntPtr_Int32_Boolean_ValueTuple_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>.NativeClassPtr, 100676518);
			}

			// Token: 0x0600626C RID: 25196 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170018FB RID: 6395
			// (get) Token: 0x0600626D RID: 25197 RVA: 0x0021842C File Offset: 0x0021662C
			// (set) Token: 0x0600626E RID: 25198 RVA: 0x00218457 File Offset: 0x00216657
			public unsafe static Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018FC RID: 6396
			// (get) Token: 0x0600626F RID: 25199 RVA: 0x0021846C File Offset: 0x0021666C
			// (set) Token: 0x06006270 RID: 25200 RVA: 0x00218497 File Offset: 0x00216697
			public unsafe static SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, bool>> __9__59_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9__59_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9__59_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170018FD RID: 6397
			// (get) Token: 0x06006271 RID: 25201 RVA: 0x002184AC File Offset: 0x002166AC
			// (set) Token: 0x06006272 RID: 25202 RVA: 0x002184D7 File Offset: 0x002166D7
			public unsafe static SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>>> __9__60_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9__60_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpanAction<char, ValueTuple<IntPtr, int, IntPtr, int, IntPtr, int, bool, ValueTuple<bool>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Path.ObjectCompilerGeneratedNPrivateSealedObSp2ChVa5InBoIn8Unique.NativeFieldInfoPtr___9__60_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040051D3 RID: 20947
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040051D4 RID: 20948
			private static readonly IntPtr NativeFieldInfoPtr___9__59_0;

			// Token: 0x040051D5 RID: 20949
			private static readonly IntPtr NativeFieldInfoPtr___9__60_0;

			// Token: 0x040051D6 RID: 20950
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040051D7 RID: 20951
			private static readonly IntPtr NativeMethodInfoPtr__JoinInternal_b__59_0_Internal_Void_Span_1_Char_ValueTuple_5_IntPtr_Int32_IntPtr_Int32_Boolean_0;

			// Token: 0x040051D8 RID: 20952
			private static readonly IntPtr NativeMethodInfoPtr__JoinInternal_b__60_0_Internal_Void_Span_1_Char_ValueTuple_8_IntPtr_Int32_IntPtr_Int32_IntPtr_Int32_Boolean_ValueTuple_1_Boolean_0;
		}
	}
}
