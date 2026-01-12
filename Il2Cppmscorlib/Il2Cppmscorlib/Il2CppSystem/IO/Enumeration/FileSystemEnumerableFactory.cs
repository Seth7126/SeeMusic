using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.IO.Enumeration
{
	// Token: 0x020007B5 RID: 1973
	public static class FileSystemEnumerableFactory : Object
	{
		// Token: 0x06006310 RID: 25360 RVA: 0x0021B9A0 File Offset: 0x00219BA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1376489, RefRangeEnd = 1376491, XrefRangeStart = 1376409, XrefRangeEnd = 1376489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NormalizeInputs(ref string directory, ref string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(directory);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_NormalizeInputs_Internal_Static_Void_byref_String_byref_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			directory = IL2CPP.Il2CppStringToManaged(intPtr);
			expression = IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x06006311 RID: 25361 RVA: 0x0021BA4C File Offset: 0x00219C4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1376506, RefRangeEnd = 1376508, XrefRangeStart = 1376491, XrefRangeEnd = 1376506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchesPattern(string expression, ReadOnlySpan<char> name, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(name));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_MatchesPattern_Private_Static_Boolean_String_ReadOnlySpan_1_Char_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006312 RID: 25362 RVA: 0x0021BADC File Offset: 0x00219CDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376508, XrefRangeEnd = 1376543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> UserFiles(string directory, string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_UserFiles_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06006313 RID: 25363 RVA: 0x0021BB6C File Offset: 0x00219D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376543, XrefRangeEnd = 1376578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> UserDirectories(string directory, string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_UserDirectories_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06006314 RID: 25364 RVA: 0x0021BBFC File Offset: 0x00219DFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1376613, RefRangeEnd = 1376614, XrefRangeStart = 1376578, XrefRangeEnd = 1376613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<string> UserEntries(string directory, string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_UserEntries_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06006315 RID: 25365 RVA: 0x0021BC8C File Offset: 0x00219E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376614, XrefRangeEnd = 1376649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<FileInfo> FileInfos(string directory, string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_FileInfos_Internal_Static_IEnumerable_1_FileInfo_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FileInfo>>(intPtr3) : null;
		}

		// Token: 0x06006316 RID: 25366 RVA: 0x0021BD1C File Offset: 0x00219F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376649, XrefRangeEnd = 1376684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<DirectoryInfo> DirectoryInfos(string directory, string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_DirectoryInfos_Internal_Static_IEnumerable_1_DirectoryInfo_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DirectoryInfo>>(intPtr3) : null;
		}

		// Token: 0x06006317 RID: 25367 RVA: 0x0021BDAC File Offset: 0x00219FAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1376719, RefRangeEnd = 1376720, XrefRangeStart = 1376684, XrefRangeEnd = 1376719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<FileSystemInfo> FileSystemInfos(string directory, string expression, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(directory);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expression);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.NativeMethodInfoPtr_FileSystemInfos_Internal_Static_IEnumerable_1_FileSystemInfo_String_String_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FileSystemInfo>>(intPtr3) : null;
		}

		// Token: 0x06006318 RID: 25368 RVA: 0x0021BE3C File Offset: 0x0021A03C
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystemEnumerableFactory()
		{
			Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO.Enumeration", "FileSystemEnumerableFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr);
			FileSystemEnumerableFactory.NativeFieldInfoPtr_s_unixEscapeChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "s_unixEscapeChars");
			FileSystemEnumerableFactory.NativeMethodInfoPtr_NormalizeInputs_Internal_Static_Void_byref_String_byref_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676599);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_MatchesPattern_Private_Static_Boolean_String_ReadOnlySpan_1_Char_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676600);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_UserFiles_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676601);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_UserDirectories_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676602);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_UserEntries_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676603);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_FileInfos_Internal_Static_IEnumerable_1_FileInfo_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676604);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_DirectoryInfos_Internal_Static_IEnumerable_1_DirectoryInfo_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676605);
			FileSystemEnumerableFactory.NativeMethodInfoPtr_FileSystemInfos_Internal_Static_IEnumerable_1_FileSystemInfo_String_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, 100676606);
		}

		// Token: 0x06006319 RID: 25369 RVA: 0x0000215C File Offset: 0x0000035C
		public FileSystemEnumerableFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001923 RID: 6435
		// (get) Token: 0x0600631A RID: 25370 RVA: 0x0021BF20 File Offset: 0x0021A120
		// (set) Token: 0x0600631B RID: 25371 RVA: 0x0021BF4B File Offset: 0x0021A14B
		public unsafe static Il2CppStructArray<char> s_unixEscapeChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.NativeFieldInfoPtr_s_unixEscapeChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.NativeFieldInfoPtr_s_unixEscapeChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005244 RID: 21060
		private static readonly IntPtr NativeFieldInfoPtr_s_unixEscapeChars;

		// Token: 0x04005245 RID: 21061
		private static readonly IntPtr NativeMethodInfoPtr_NormalizeInputs_Internal_Static_Void_byref_String_byref_String_EnumerationOptions_0;

		// Token: 0x04005246 RID: 21062
		private static readonly IntPtr NativeMethodInfoPtr_MatchesPattern_Private_Static_Boolean_String_ReadOnlySpan_1_Char_EnumerationOptions_0;

		// Token: 0x04005247 RID: 21063
		private static readonly IntPtr NativeMethodInfoPtr_UserFiles_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0;

		// Token: 0x04005248 RID: 21064
		private static readonly IntPtr NativeMethodInfoPtr_UserDirectories_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0;

		// Token: 0x04005249 RID: 21065
		private static readonly IntPtr NativeMethodInfoPtr_UserEntries_Internal_Static_IEnumerable_1_String_String_String_EnumerationOptions_0;

		// Token: 0x0400524A RID: 21066
		private static readonly IntPtr NativeMethodInfoPtr_FileInfos_Internal_Static_IEnumerable_1_FileInfo_String_String_EnumerationOptions_0;

		// Token: 0x0400524B RID: 21067
		private static readonly IntPtr NativeMethodInfoPtr_DirectoryInfos_Internal_Static_IEnumerable_1_DirectoryInfo_String_String_EnumerationOptions_0;

		// Token: 0x0400524C RID: 21068
		private static readonly IntPtr NativeMethodInfoPtr_FileSystemInfos_Internal_Static_IEnumerable_1_FileSystemInfo_String_String_EnumerationOptions_0;

		// Token: 0x020007B6 RID: 1974
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0 : Object
		{
			// Token: 0x0600631C RID: 25372 RVA: 0x0021BF60 File Offset: 0x0021A160
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600631D RID: 25373 RVA: 0x0021BFAC File Offset: 0x0021A1AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376387, XrefRangeEnd = 1376388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _UserFiles_b__1(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeMethodInfoPtr__UserFiles_b__1_Internal_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600631E RID: 25374 RVA: 0x0021C014 File Offset: 0x0021A214
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr, "expression");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr, "options");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr, 100676608);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeMethodInfoPtr__UserFiles_b__1_Internal_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0>.NativeClassPtr, 100676609);
			}

			// Token: 0x0600631F RID: 25375 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001924 RID: 6436
			// (get) Token: 0x06006320 RID: 25376 RVA: 0x0021C090 File Offset: 0x0021A290
			// (set) Token: 0x06006321 RID: 25377 RVA: 0x0021C0B9 File Offset: 0x0021A2B9
			public unsafe string expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeFieldInfoPtr_expression);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeFieldInfoPtr_expression), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001925 RID: 6437
			// (get) Token: 0x06006322 RID: 25378 RVA: 0x0021C0E0 File Offset: 0x0021A2E0
			// (set) Token: 0x06006323 RID: 25379 RVA: 0x0021C114 File Offset: 0x0021A314
			public unsafe EnumerationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen0.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400524D RID: 21069
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x0400524E RID: 21070
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x0400524F RID: 21071
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04005250 RID: 21072
			private static readonly IntPtr NativeMethodInfoPtr__UserFiles_b__1_Internal_Boolean_byref_FileSystemEntry_0;
		}

		// Token: 0x020007B7 RID: 1975
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique : Object
		{
			// Token: 0x06006324 RID: 25380 RVA: 0x0021C13C File Offset: 0x0021A33C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006325 RID: 25381 RVA: 0x0021C188 File Offset: 0x0021A388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376388, XrefRangeEnd = 1376389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _UserFiles_b__3_0(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__UserFiles_b__3_0_Internal_String_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06006326 RID: 25382 RVA: 0x0021C1EC File Offset: 0x0021A3EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _UserDirectories_b__4_0(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__UserDirectories_b__4_0_Internal_String_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06006327 RID: 25383 RVA: 0x0021C250 File Offset: 0x0021A450
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _UserEntries_b__5_0(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__UserEntries_b__5_0_Internal_String_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06006328 RID: 25384 RVA: 0x0021C2B4 File Offset: 0x0021A4B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376389, XrefRangeEnd = 1376392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FileInfo _FileInfos_b__6_0(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__FileInfos_b__6_0_Internal_FileInfo_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
				}
			}

			// Token: 0x06006329 RID: 25385 RVA: 0x0021C324 File Offset: 0x0021A524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376392, XrefRangeEnd = 1376395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DirectoryInfo _DirectoryInfos_b__7_0(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__DirectoryInfos_b__7_0_Internal_DirectoryInfo_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DirectoryInfo>(intPtr3) : null;
				}
			}

			// Token: 0x0600632A RID: 25386 RVA: 0x0021C394 File Offset: 0x0021A594
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376395, XrefRangeEnd = 1376396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FileSystemInfo _FileSystemInfos_b__8_0(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__FileSystemInfos_b__8_0_Internal_FileSystemInfo_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileSystemInfo>(intPtr3) : null;
				}
			}

			// Token: 0x0600632B RID: 25387 RVA: 0x0021C404 File Offset: 0x0021A604
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9__3_0");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9__4_0");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9__5_0");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9__6_0");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9__7_0");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, "<>9__8_0");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676611);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__UserFiles_b__3_0_Internal_String_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676612);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__UserDirectories_b__4_0_Internal_String_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676613);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__UserEntries_b__5_0_Internal_String_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676614);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__FileInfos_b__6_0_Internal_FileInfo_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676615);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__DirectoryInfos_b__7_0_Internal_DirectoryInfo_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676616);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeMethodInfoPtr__FileSystemInfos_b__8_0_Internal_FileSystemInfo_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>.NativeClassPtr, 100676617);
			}

			// Token: 0x0600632C RID: 25388 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001926 RID: 6438
			// (get) Token: 0x0600632D RID: 25389 RVA: 0x0021C548 File Offset: 0x0021A748
			// (set) Token: 0x0600632E RID: 25390 RVA: 0x0021C573 File Offset: 0x0021A773
			public unsafe static FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001927 RID: 6439
			// (get) Token: 0x0600632F RID: 25391 RVA: 0x0021C588 File Offset: 0x0021A788
			// (set) Token: 0x06006330 RID: 25392 RVA: 0x0021C5B3 File Offset: 0x0021A7B3
			public unsafe static FileSystemEnumerable<string>.FindTransform __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<string>.FindTransform>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001928 RID: 6440
			// (get) Token: 0x06006331 RID: 25393 RVA: 0x0021C5C8 File Offset: 0x0021A7C8
			// (set) Token: 0x06006332 RID: 25394 RVA: 0x0021C5F3 File Offset: 0x0021A7F3
			public unsafe static FileSystemEnumerable<string>.FindTransform __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<string>.FindTransform>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001929 RID: 6441
			// (get) Token: 0x06006333 RID: 25395 RVA: 0x0021C608 File Offset: 0x0021A808
			// (set) Token: 0x06006334 RID: 25396 RVA: 0x0021C633 File Offset: 0x0021A833
			public unsafe static FileSystemEnumerable<string>.FindTransform __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<string>.FindTransform>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700192A RID: 6442
			// (get) Token: 0x06006335 RID: 25397 RVA: 0x0021C648 File Offset: 0x0021A848
			// (set) Token: 0x06006336 RID: 25398 RVA: 0x0021C673 File Offset: 0x0021A873
			public unsafe static FileSystemEnumerable<FileInfo>.FindTransform __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<FileInfo>.FindTransform>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700192B RID: 6443
			// (get) Token: 0x06006337 RID: 25399 RVA: 0x0021C688 File Offset: 0x0021A888
			// (set) Token: 0x06006338 RID: 25400 RVA: 0x0021C6B3 File Offset: 0x0021A8B3
			public unsafe static FileSystemEnumerable<DirectoryInfo>.FindTransform __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<DirectoryInfo>.FindTransform>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700192C RID: 6444
			// (get) Token: 0x06006339 RID: 25401 RVA: 0x0021C6C8 File Offset: 0x0021A8C8
			// (set) Token: 0x0600633A RID: 25402 RVA: 0x0021C6F3 File Offset: 0x0021A8F3
			public unsafe static FileSystemEnumerable<FileSystemInfo>.FindTransform __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FileSystemEnumerable<FileSystemInfo>.FindTransform>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedObFi1StDiFi1StFi1Unique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005251 RID: 21073
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04005252 RID: 21074
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x04005253 RID: 21075
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x04005254 RID: 21076
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x04005255 RID: 21077
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x04005256 RID: 21078
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04005257 RID: 21079
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04005258 RID: 21080
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04005259 RID: 21081
			private static readonly IntPtr NativeMethodInfoPtr__UserFiles_b__3_0_Internal_String_byref_FileSystemEntry_0;

			// Token: 0x0400525A RID: 21082
			private static readonly IntPtr NativeMethodInfoPtr__UserDirectories_b__4_0_Internal_String_byref_FileSystemEntry_0;

			// Token: 0x0400525B RID: 21083
			private static readonly IntPtr NativeMethodInfoPtr__UserEntries_b__5_0_Internal_String_byref_FileSystemEntry_0;

			// Token: 0x0400525C RID: 21084
			private static readonly IntPtr NativeMethodInfoPtr__FileInfos_b__6_0_Internal_FileInfo_byref_FileSystemEntry_0;

			// Token: 0x0400525D RID: 21085
			private static readonly IntPtr NativeMethodInfoPtr__DirectoryInfos_b__7_0_Internal_DirectoryInfo_byref_FileSystemEntry_0;

			// Token: 0x0400525E RID: 21086
			private static readonly IntPtr NativeMethodInfoPtr__FileSystemInfos_b__8_0_Internal_FileSystemInfo_byref_FileSystemEntry_0;
		}

		// Token: 0x020007B8 RID: 1976
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1 : Object
		{
			// Token: 0x0600633B RID: 25403 RVA: 0x0021C708 File Offset: 0x0021A908
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600633C RID: 25404 RVA: 0x0021C754 File Offset: 0x0021A954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376396, XrefRangeEnd = 1376397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _UserDirectories_b__1(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeMethodInfoPtr__UserDirectories_b__1_Internal_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600633D RID: 25405 RVA: 0x0021C7BC File Offset: 0x0021A9BC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr, "expression");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr, "options");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr, 100676618);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeMethodInfoPtr__UserDirectories_b__1_Internal_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1>.NativeClassPtr, 100676619);
			}

			// Token: 0x0600633E RID: 25406 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700192D RID: 6445
			// (get) Token: 0x0600633F RID: 25407 RVA: 0x0021C838 File Offset: 0x0021AA38
			// (set) Token: 0x06006340 RID: 25408 RVA: 0x0021C861 File Offset: 0x0021AA61
			public unsafe string expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeFieldInfoPtr_expression);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeFieldInfoPtr_expression), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700192E RID: 6446
			// (get) Token: 0x06006341 RID: 25409 RVA: 0x0021C888 File Offset: 0x0021AA88
			// (set) Token: 0x06006342 RID: 25410 RVA: 0x0021C8BC File Offset: 0x0021AABC
			public unsafe EnumerationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen1.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400525F RID: 21087
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x04005260 RID: 21088
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04005261 RID: 21089
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04005262 RID: 21090
			private static readonly IntPtr NativeMethodInfoPtr__UserDirectories_b__1_Internal_Boolean_byref_FileSystemEntry_0;
		}

		// Token: 0x020007B9 RID: 1977
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2 : Object
		{
			// Token: 0x06006343 RID: 25411 RVA: 0x0021C8E4 File Offset: 0x0021AAE4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006344 RID: 25412 RVA: 0x0021C930 File Offset: 0x0021AB30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376397, XrefRangeEnd = 1376402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _UserEntries_b__1(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeMethodInfoPtr__UserEntries_b__1_Internal_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06006345 RID: 25413 RVA: 0x0021C998 File Offset: 0x0021AB98
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr, "expression");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr, "options");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr, 100676620);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeMethodInfoPtr__UserEntries_b__1_Internal_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2>.NativeClassPtr, 100676621);
			}

			// Token: 0x06006346 RID: 25414 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700192F RID: 6447
			// (get) Token: 0x06006347 RID: 25415 RVA: 0x0021CA14 File Offset: 0x0021AC14
			// (set) Token: 0x06006348 RID: 25416 RVA: 0x0021CA3D File Offset: 0x0021AC3D
			public unsafe string expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeFieldInfoPtr_expression);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeFieldInfoPtr_expression), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001930 RID: 6448
			// (get) Token: 0x06006349 RID: 25417 RVA: 0x0021CA64 File Offset: 0x0021AC64
			// (set) Token: 0x0600634A RID: 25418 RVA: 0x0021CA98 File Offset: 0x0021AC98
			public unsafe EnumerationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen2.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005263 RID: 21091
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x04005264 RID: 21092
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04005265 RID: 21093
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04005266 RID: 21094
			private static readonly IntPtr NativeMethodInfoPtr__UserEntries_b__1_Internal_Boolean_byref_FileSystemEntry_0;
		}

		// Token: 0x020007BA RID: 1978
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3 : Object
		{
			// Token: 0x0600634B RID: 25419 RVA: 0x0021CAC0 File Offset: 0x0021ACC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600634C RID: 25420 RVA: 0x0021CB0C File Offset: 0x0021AD0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376402, XrefRangeEnd = 1376403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FileInfos_b__1(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeMethodInfoPtr__FileInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600634D RID: 25421 RVA: 0x0021CB74 File Offset: 0x0021AD74
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr, "expression");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr, "options");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr, 100676622);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeMethodInfoPtr__FileInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3>.NativeClassPtr, 100676623);
			}

			// Token: 0x0600634E RID: 25422 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001931 RID: 6449
			// (get) Token: 0x0600634F RID: 25423 RVA: 0x0021CBF0 File Offset: 0x0021ADF0
			// (set) Token: 0x06006350 RID: 25424 RVA: 0x0021CC19 File Offset: 0x0021AE19
			public unsafe string expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeFieldInfoPtr_expression);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeFieldInfoPtr_expression), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001932 RID: 6450
			// (get) Token: 0x06006351 RID: 25425 RVA: 0x0021CC40 File Offset: 0x0021AE40
			// (set) Token: 0x06006352 RID: 25426 RVA: 0x0021CC74 File Offset: 0x0021AE74
			public unsafe EnumerationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen3.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04005267 RID: 21095
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x04005268 RID: 21096
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04005269 RID: 21097
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400526A RID: 21098
			private static readonly IntPtr NativeMethodInfoPtr__FileInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0;
		}

		// Token: 0x020007BB RID: 1979
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4 : Object
		{
			// Token: 0x06006353 RID: 25427 RVA: 0x0021CC9C File Offset: 0x0021AE9C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06006354 RID: 25428 RVA: 0x0021CCE8 File Offset: 0x0021AEE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376403, XrefRangeEnd = 1376404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DirectoryInfos_b__1(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeMethodInfoPtr__DirectoryInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06006355 RID: 25429 RVA: 0x0021CD50 File Offset: 0x0021AF50
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr, "expression");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr, "options");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr, 100676624);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeMethodInfoPtr__DirectoryInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4>.NativeClassPtr, 100676625);
			}

			// Token: 0x06006356 RID: 25430 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001933 RID: 6451
			// (get) Token: 0x06006357 RID: 25431 RVA: 0x0021CDCC File Offset: 0x0021AFCC
			// (set) Token: 0x06006358 RID: 25432 RVA: 0x0021CDF5 File Offset: 0x0021AFF5
			public unsafe string expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeFieldInfoPtr_expression);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeFieldInfoPtr_expression), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001934 RID: 6452
			// (get) Token: 0x06006359 RID: 25433 RVA: 0x0021CE1C File Offset: 0x0021B01C
			// (set) Token: 0x0600635A RID: 25434 RVA: 0x0021CE50 File Offset: 0x0021B050
			public unsafe EnumerationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen4.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400526B RID: 21099
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x0400526C RID: 21100
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x0400526D RID: 21101
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400526E RID: 21102
			private static readonly IntPtr NativeMethodInfoPtr__DirectoryInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0;
		}

		// Token: 0x020007BC RID: 1980
		[ObfuscatedName("System.IO.Enumeration.FileSystemEnumerableFactory/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5 : Object
		{
			// Token: 0x0600635B RID: 25435 RVA: 0x0021CE78 File Offset: 0x0021B078
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600635C RID: 25436 RVA: 0x0021CEC4 File Offset: 0x0021B0C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376404, XrefRangeEnd = 1376409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FileSystemInfos_b__1(ref FileSystemEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeMethodInfoPtr__FileSystemInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600635D RID: 25437 RVA: 0x0021CF2C File Offset: 0x0021B12C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5()
			{
				Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<FileSystemEnumerableFactory>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr, "expression");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr, "options");
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr, 100676626);
				FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeMethodInfoPtr__FileSystemInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5>.NativeClassPtr, 100676627);
			}

			// Token: 0x0600635E RID: 25438 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001935 RID: 6453
			// (get) Token: 0x0600635F RID: 25439 RVA: 0x0021CFA8 File Offset: 0x0021B1A8
			// (set) Token: 0x06006360 RID: 25440 RVA: 0x0021CFD1 File Offset: 0x0021B1D1
			public unsafe string expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeFieldInfoPtr_expression);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeFieldInfoPtr_expression), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17001936 RID: 6454
			// (get) Token: 0x06006361 RID: 25441 RVA: 0x0021CFF8 File Offset: 0x0021B1F8
			// (set) Token: 0x06006362 RID: 25442 RVA: 0x0021D02C File Offset: 0x0021B22C
			public unsafe EnumerationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EnumerationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEnumerableFactory.ObjectCompilerGeneratedNPrivateSealedStexEnopVoBoen5.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400526F RID: 21103
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x04005270 RID: 21104
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04005271 RID: 21105
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04005272 RID: 21106
			private static readonly IntPtr NativeMethodInfoPtr__FileSystemInfos_b__1_Internal_Boolean_byref_FileSystemEntry_0;
		}
	}
}
