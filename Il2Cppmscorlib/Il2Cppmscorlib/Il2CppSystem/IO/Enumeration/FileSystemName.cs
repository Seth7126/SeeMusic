using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO.Enumeration
{
	// Token: 0x020007BD RID: 1981
	public static class FileSystemName : Object
	{
		// Token: 0x06006363 RID: 25443 RVA: 0x0021D054 File Offset: 0x0021B254
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1376755, RefRangeEnd = 1376756, XrefRangeStart = 1376720, XrefRangeEnd = 1376755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TranslateWin32Expression(string expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemName.NativeMethodInfoPtr_TranslateWin32Expression_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06006364 RID: 25444 RVA: 0x0021D0A8 File Offset: 0x0021B2A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1376756, XrefRangeEnd = 1376760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchesWin32Expression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(expression));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(name));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemName.NativeMethodInfoPtr_MatchesWin32Expression_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006365 RID: 25445 RVA: 0x0021D138 File Offset: 0x0021B338
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1376764, RefRangeEnd = 1376765, XrefRangeStart = 1376760, XrefRangeEnd = 1376764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchesSimpleExpression(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(expression));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(name));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemName.NativeMethodInfoPtr_MatchesSimpleExpression_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006366 RID: 25446 RVA: 0x0021D1C8 File Offset: 0x0021B3C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1376826, RefRangeEnd = 1376828, XrefRangeStart = 1376765, XrefRangeEnd = 1376826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchPattern(ReadOnlySpan<char> expression, ReadOnlySpan<char> name, bool ignoreCase, bool useExtendedWildcards)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(expression));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(name));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useExtendedWildcards;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemName.NativeMethodInfoPtr_MatchPattern_Private_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06006367 RID: 25447 RVA: 0x0021D268 File Offset: 0x0021B468
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystemName()
		{
			Il2CppClassPointerStore<FileSystemName>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO.Enumeration", "FileSystemName");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr);
			FileSystemName.NativeFieldInfoPtr_s_wildcardChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr, "s_wildcardChars");
			FileSystemName.NativeFieldInfoPtr_s_simpleWildcardChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr, "s_simpleWildcardChars");
			FileSystemName.NativeMethodInfoPtr_TranslateWin32Expression_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr, 100676628);
			FileSystemName.NativeMethodInfoPtr_MatchesWin32Expression_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr, 100676629);
			FileSystemName.NativeMethodInfoPtr_MatchesSimpleExpression_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr, 100676630);
			FileSystemName.NativeMethodInfoPtr_MatchPattern_Private_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemName>.NativeClassPtr, 100676631);
		}

		// Token: 0x06006368 RID: 25448 RVA: 0x0000215C File Offset: 0x0000035C
		public FileSystemName(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001937 RID: 6455
		// (get) Token: 0x06006369 RID: 25449 RVA: 0x0021D310 File Offset: 0x0021B510
		// (set) Token: 0x0600636A RID: 25450 RVA: 0x0021D33B File Offset: 0x0021B53B
		public unsafe static Il2CppStructArray<char> s_wildcardChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileSystemName.NativeFieldInfoPtr_s_wildcardChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileSystemName.NativeFieldInfoPtr_s_wildcardChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x0600636B RID: 25451 RVA: 0x0021D350 File Offset: 0x0021B550
		// (set) Token: 0x0600636C RID: 25452 RVA: 0x0021D37B File Offset: 0x0021B57B
		public unsafe static Il2CppStructArray<char> s_simpleWildcardChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FileSystemName.NativeFieldInfoPtr_s_simpleWildcardChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FileSystemName.NativeFieldInfoPtr_s_simpleWildcardChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005273 RID: 21107
		private static readonly IntPtr NativeFieldInfoPtr_s_wildcardChars;

		// Token: 0x04005274 RID: 21108
		private static readonly IntPtr NativeFieldInfoPtr_s_simpleWildcardChars;

		// Token: 0x04005275 RID: 21109
		private static readonly IntPtr NativeMethodInfoPtr_TranslateWin32Expression_Public_Static_String_String_0;

		// Token: 0x04005276 RID: 21110
		private static readonly IntPtr NativeMethodInfoPtr_MatchesWin32Expression_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_0;

		// Token: 0x04005277 RID: 21111
		private static readonly IntPtr NativeMethodInfoPtr_MatchesSimpleExpression_Public_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_0;

		// Token: 0x04005278 RID: 21112
		private static readonly IntPtr NativeMethodInfoPtr_MatchPattern_Private_Static_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_Boolean_Boolean_0;
	}
}
