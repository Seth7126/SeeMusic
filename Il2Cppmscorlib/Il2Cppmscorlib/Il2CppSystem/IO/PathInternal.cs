using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.IO
{
	// Token: 0x02000764 RID: 1892
	public static class PathInternal : Object
	{
		// Token: 0x06005C93 RID: 23699 RVA: 0x001F8CAC File Offset: 0x001F6EAC
		[CallerCount(0)]
		public unsafe static bool IsValidDriveChar(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsValidDriveChar_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C94 RID: 23700 RVA: 0x001F8D00 File Offset: 0x001F6F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367001, XrefRangeEnd = 1367003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsWithPeriodOrSpace(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_EndsWithPeriodOrSpace_Internal_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C95 RID: 23701 RVA: 0x001F8D58 File Offset: 0x001F6F58
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1367011, RefRangeEnd = 1367024, XrefRangeStart = 1367003, XrefRangeEnd = 1367011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EnsureExtendedPrefixIfNeeded(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_EnsureExtendedPrefixIfNeeded_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005C96 RID: 23702 RVA: 0x001F8DAC File Offset: 0x001F6FAC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1367042, RefRangeEnd = 1367046, XrefRangeStart = 1367024, XrefRangeEnd = 1367042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EnsureExtendedPrefix(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_EnsureExtendedPrefix_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005C97 RID: 23703 RVA: 0x001F8E00 File Offset: 0x001F7000
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1367051, RefRangeEnd = 1367055, XrefRangeStart = 1367046, XrefRangeEnd = 1367051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDevice(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsDevice_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C98 RID: 23704 RVA: 0x001F8E60 File Offset: 0x001F7060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367055, XrefRangeEnd = 1367062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDeviceUNC(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsDeviceUNC_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C99 RID: 23705 RVA: 0x001F8EC0 File Offset: 0x001F70C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367062, XrefRangeEnd = 1367063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsExtended(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsExtended_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C9A RID: 23706 RVA: 0x001F8F20 File Offset: 0x001F7120
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1367083, RefRangeEnd = 1367092, XrefRangeStart = 1367063, XrefRangeEnd = 1367083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetRootLength(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_GetRootLength_Internal_Static_Int32_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C9B RID: 23707 RVA: 0x001F8F80 File Offset: 0x001F7180
		[CallerCount(0)]
		public unsafe static bool IsDirectorySeparator(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsDirectorySeparator_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C9C RID: 23708 RVA: 0x001F8FD4 File Offset: 0x001F71D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367092, XrefRangeEnd = 1367096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEffectivelyEmpty(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsEffectivelyEmpty_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C9D RID: 23709 RVA: 0x001F9034 File Offset: 0x001F7234
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367098, RefRangeEnd = 1367100, XrefRangeStart = 1367096, XrefRangeEnd = 1367098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EndsInDirectorySeparator(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_EndsInDirectorySeparator_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C9E RID: 23710 RVA: 0x001F9094 File Offset: 0x001F7294
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1367102, RefRangeEnd = 1367103, XrefRangeStart = 1367100, XrefRangeEnd = 1367102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartsWithDirectorySeparator(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_StartsWithDirectorySeparator_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C9F RID: 23711 RVA: 0x001F90F4 File Offset: 0x001F72F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1367114, RefRangeEnd = 1367116, XrefRangeStart = 1367103, XrefRangeEnd = 1367114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EnsureTrailingSeparator(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_EnsureTrailingSeparator_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005CA0 RID: 23712 RVA: 0x001F9148 File Offset: 0x001F7348
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1367137, RefRangeEnd = 1367141, XrefRangeStart = 1367116, XrefRangeEnd = 1367137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TrimEndingDirectorySeparator(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_TrimEndingDirectorySeparator_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005CA1 RID: 23713 RVA: 0x001F919C File Offset: 0x001F739C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1367161, RefRangeEnd = 1367166, XrefRangeStart = 1367141, XrefRangeEnd = 1367161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlySpan<char> TrimEndingDirectorySeparator(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_TrimEndingDirectorySeparator_Internal_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x001F91F4 File Offset: 0x001F73F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367166, XrefRangeEnd = 1367171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsRoot(ReadOnlySpan<char> path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsRoot_Internal_Static_Boolean_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001771 RID: 6001
		// (get) Token: 0x06005CA3 RID: 23715 RVA: 0x001F9254 File Offset: 0x001F7454
		public unsafe static StringComparison StringComparison
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1367175, RefRangeEnd = 1367177, XrefRangeStart = 1367171, XrefRangeEnd = 1367175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_get_StringComparison_Internal_Static_get_StringComparison_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001772 RID: 6002
		// (get) Token: 0x06005CA4 RID: 23716 RVA: 0x001F9298 File Offset: 0x001F7498
		public unsafe static bool IsCaseSensitive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367177, XrefRangeEnd = 1367181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_get_IsCaseSensitive_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005CA5 RID: 23717 RVA: 0x001F92DC File Offset: 0x001F74DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1367181, XrefRangeEnd = 1367205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetIsCaseSensitive()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_GetIsCaseSensitive_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005CA6 RID: 23718 RVA: 0x001F9320 File Offset: 0x001F7520
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPartiallyQualified(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PathInternal.NativeMethodInfoPtr_IsPartiallyQualified_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005CA7 RID: 23719 RVA: 0x001F9378 File Offset: 0x001F7578
		// Note: this type is marked as 'beforefieldinit'.
		static PathInternal()
		{
			Il2CppClassPointerStore<PathInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "PathInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PathInternal>.NativeClassPtr);
			PathInternal.NativeFieldInfoPtr_s_isCaseSensitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, "s_isCaseSensitive");
			PathInternal.NativeMethodInfoPtr_IsValidDriveChar_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675748);
			PathInternal.NativeMethodInfoPtr_EndsWithPeriodOrSpace_Internal_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675749);
			PathInternal.NativeMethodInfoPtr_EnsureExtendedPrefixIfNeeded_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675750);
			PathInternal.NativeMethodInfoPtr_EnsureExtendedPrefix_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675751);
			PathInternal.NativeMethodInfoPtr_IsDevice_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675752);
			PathInternal.NativeMethodInfoPtr_IsDeviceUNC_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675753);
			PathInternal.NativeMethodInfoPtr_IsExtended_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675754);
			PathInternal.NativeMethodInfoPtr_GetRootLength_Internal_Static_Int32_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675755);
			PathInternal.NativeMethodInfoPtr_IsDirectorySeparator_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675756);
			PathInternal.NativeMethodInfoPtr_IsEffectivelyEmpty_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675757);
			PathInternal.NativeMethodInfoPtr_EndsInDirectorySeparator_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675758);
			PathInternal.NativeMethodInfoPtr_StartsWithDirectorySeparator_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675759);
			PathInternal.NativeMethodInfoPtr_EnsureTrailingSeparator_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675760);
			PathInternal.NativeMethodInfoPtr_TrimEndingDirectorySeparator_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675761);
			PathInternal.NativeMethodInfoPtr_TrimEndingDirectorySeparator_Internal_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675762);
			PathInternal.NativeMethodInfoPtr_IsRoot_Internal_Static_Boolean_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675763);
			PathInternal.NativeMethodInfoPtr_get_StringComparison_Internal_Static_get_StringComparison_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675764);
			PathInternal.NativeMethodInfoPtr_get_IsCaseSensitive_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675765);
			PathInternal.NativeMethodInfoPtr_GetIsCaseSensitive_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675766);
			PathInternal.NativeMethodInfoPtr_IsPartiallyQualified_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PathInternal>.NativeClassPtr, 100675767);
		}

		// Token: 0x06005CA8 RID: 23720 RVA: 0x0000215C File Offset: 0x0000035C
		public PathInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x06005CA9 RID: 23721 RVA: 0x001F954C File Offset: 0x001F774C
		// (set) Token: 0x06005CAA RID: 23722 RVA: 0x001F956A File Offset: 0x001F776A
		public unsafe static bool s_isCaseSensitive
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(PathInternal.NativeFieldInfoPtr_s_isCaseSensitive, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PathInternal.NativeFieldInfoPtr_s_isCaseSensitive, (void*)(&value));
			}
		}

		// Token: 0x04004D6B RID: 19819
		private static readonly IntPtr NativeFieldInfoPtr_s_isCaseSensitive;

		// Token: 0x04004D6C RID: 19820
		private static readonly IntPtr NativeMethodInfoPtr_IsValidDriveChar_Internal_Static_Boolean_Char_0;

		// Token: 0x04004D6D RID: 19821
		private static readonly IntPtr NativeMethodInfoPtr_EndsWithPeriodOrSpace_Internal_Static_Boolean_String_0;

		// Token: 0x04004D6E RID: 19822
		private static readonly IntPtr NativeMethodInfoPtr_EnsureExtendedPrefixIfNeeded_Internal_Static_String_String_0;

		// Token: 0x04004D6F RID: 19823
		private static readonly IntPtr NativeMethodInfoPtr_EnsureExtendedPrefix_Internal_Static_String_String_0;

		// Token: 0x04004D70 RID: 19824
		private static readonly IntPtr NativeMethodInfoPtr_IsDevice_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D71 RID: 19825
		private static readonly IntPtr NativeMethodInfoPtr_IsDeviceUNC_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D72 RID: 19826
		private static readonly IntPtr NativeMethodInfoPtr_IsExtended_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D73 RID: 19827
		private static readonly IntPtr NativeMethodInfoPtr_GetRootLength_Internal_Static_Int32_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D74 RID: 19828
		private static readonly IntPtr NativeMethodInfoPtr_IsDirectorySeparator_Internal_Static_Boolean_Char_0;

		// Token: 0x04004D75 RID: 19829
		private static readonly IntPtr NativeMethodInfoPtr_IsEffectivelyEmpty_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D76 RID: 19830
		private static readonly IntPtr NativeMethodInfoPtr_EndsInDirectorySeparator_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D77 RID: 19831
		private static readonly IntPtr NativeMethodInfoPtr_StartsWithDirectorySeparator_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D78 RID: 19832
		private static readonly IntPtr NativeMethodInfoPtr_EnsureTrailingSeparator_Internal_Static_String_String_0;

		// Token: 0x04004D79 RID: 19833
		private static readonly IntPtr NativeMethodInfoPtr_TrimEndingDirectorySeparator_Internal_Static_String_String_0;

		// Token: 0x04004D7A RID: 19834
		private static readonly IntPtr NativeMethodInfoPtr_TrimEndingDirectorySeparator_Internal_Static_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D7B RID: 19835
		private static readonly IntPtr NativeMethodInfoPtr_IsRoot_Internal_Static_Boolean_ReadOnlySpan_1_Char_0;

		// Token: 0x04004D7C RID: 19836
		private static readonly IntPtr NativeMethodInfoPtr_get_StringComparison_Internal_Static_get_StringComparison_0;

		// Token: 0x04004D7D RID: 19837
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCaseSensitive_Internal_Static_get_Boolean_0;

		// Token: 0x04004D7E RID: 19838
		private static readonly IntPtr NativeMethodInfoPtr_GetIsCaseSensitive_Private_Static_Boolean_0;

		// Token: 0x04004D7F RID: 19839
		private static readonly IntPtr NativeMethodInfoPtr_IsPartiallyQualified_Public_Static_Boolean_String_0;
	}
}
