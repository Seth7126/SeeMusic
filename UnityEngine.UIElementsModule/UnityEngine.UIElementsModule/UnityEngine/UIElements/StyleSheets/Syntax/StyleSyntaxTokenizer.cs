using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x02000377 RID: 887
	public class StyleSyntaxTokenizer : Object
	{
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x000DFE18 File Offset: 0x000DE018
		public unsafe StyleSyntaxToken current
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 676458, RefRangeEnd = 676474, XrefRangeStart = 676452, XrefRangeEnd = 676458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_get_current_Public_get_StyleSyntaxToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleSyntaxToken(intPtr);
			}
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x000DFE64 File Offset: 0x000DE064
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 676478, RefRangeEnd = 676500, XrefRangeStart = 676474, XrefRangeEnd = 676478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxToken MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_MoveNext_Public_StyleSyntaxToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StyleSyntaxToken(intPtr);
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x000DFEB0 File Offset: 0x000DE0B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676500, XrefRangeEnd = 676506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxToken PeekNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_PeekNext_Public_StyleSyntaxToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StyleSyntaxToken(intPtr);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x000DFEFC File Offset: 0x000DE0FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676627, RefRangeEnd = 676628, XrefRangeStart = 676506, XrefRangeEnd = 676627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Tokenize(string syntax)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(syntax);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_Tokenize_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x000DFF58 File Offset: 0x000DE158
		[CallerCount(0)]
		public unsafe static bool IsNextCharacter(string s, int index, char c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_IsNextCharacter_Private_Static_Boolean_String_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000DFFD8 File Offset: 0x000DE1D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676629, RefRangeEnd = 676631, XrefRangeStart = 676628, XrefRangeEnd = 676629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNextLetterOrDash(string s, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_IsNextLetterOrDash_Private_Static_Boolean_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000E0044 File Offset: 0x000DE244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676631, XrefRangeEnd = 676632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNextNumber(string s, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_IsNextNumber_Private_Static_Boolean_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000E00B0 File Offset: 0x000DE2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676632, XrefRangeEnd = 676634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GlobCharacter(string s, int index, char c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr_GlobCharacter_Private_Static_Int32_String_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x000E0130 File Offset: 0x000DE330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676634, XrefRangeEnd = 676643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxTokenizer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxTokenizer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x000E017C File Offset: 0x000DE37C
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSyntaxTokenizer()
		{
			Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets.Syntax", "StyleSyntaxTokenizer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr);
			StyleSyntaxTokenizer.NativeFieldInfoPtr_m_Tokens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, "m_Tokens");
			StyleSyntaxTokenizer.NativeFieldInfoPtr_m_CurrentTokenIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, "m_CurrentTokenIndex");
			StyleSyntaxTokenizer.NativeMethodInfoPtr_get_current_Public_get_StyleSyntaxToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668684);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_MoveNext_Public_StyleSyntaxToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668685);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_PeekNext_Public_StyleSyntaxToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668686);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_Tokenize_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668687);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_IsNextCharacter_Private_Static_Boolean_String_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668688);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_IsNextLetterOrDash_Private_Static_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668689);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_IsNextNumber_Private_Static_Boolean_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668690);
			StyleSyntaxTokenizer.NativeMethodInfoPtr_GlobCharacter_Private_Static_Int32_String_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668691);
			StyleSyntaxTokenizer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxTokenizer>.NativeClassPtr, 100668692);
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSyntaxTokenizer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06002FC6 RID: 12230 RVA: 0x000E0288 File Offset: 0x000DE488
		// (set) Token: 0x06002FC7 RID: 12231 RVA: 0x000E02BC File Offset: 0x000DE4BC
		public unsafe List<StyleSyntaxToken> m_Tokens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxTokenizer.NativeFieldInfoPtr_m_Tokens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StyleSyntaxToken>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxTokenizer.NativeFieldInfoPtr_m_Tokens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06002FC8 RID: 12232 RVA: 0x000E02E4 File Offset: 0x000DE4E4
		// (set) Token: 0x06002FC9 RID: 12233 RVA: 0x000E030C File Offset: 0x000DE50C
		public unsafe int m_CurrentTokenIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxTokenizer.NativeFieldInfoPtr_m_CurrentTokenIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxTokenizer.NativeFieldInfoPtr_m_CurrentTokenIndex)) = value;
			}
		}

		// Token: 0x0400221A RID: 8730
		private static readonly IntPtr NativeFieldInfoPtr_m_Tokens;

		// Token: 0x0400221B RID: 8731
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentTokenIndex;

		// Token: 0x0400221C RID: 8732
		private static readonly IntPtr NativeMethodInfoPtr_get_current_Public_get_StyleSyntaxToken_0;

		// Token: 0x0400221D RID: 8733
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_StyleSyntaxToken_0;

		// Token: 0x0400221E RID: 8734
		private static readonly IntPtr NativeMethodInfoPtr_PeekNext_Public_StyleSyntaxToken_0;

		// Token: 0x0400221F RID: 8735
		private static readonly IntPtr NativeMethodInfoPtr_Tokenize_Public_Void_String_0;

		// Token: 0x04002220 RID: 8736
		private static readonly IntPtr NativeMethodInfoPtr_IsNextCharacter_Private_Static_Boolean_String_Int32_Char_0;

		// Token: 0x04002221 RID: 8737
		private static readonly IntPtr NativeMethodInfoPtr_IsNextLetterOrDash_Private_Static_Boolean_String_Int32_0;

		// Token: 0x04002222 RID: 8738
		private static readonly IntPtr NativeMethodInfoPtr_IsNextNumber_Private_Static_Boolean_String_Int32_0;

		// Token: 0x04002223 RID: 8739
		private static readonly IntPtr NativeMethodInfoPtr_GlobCharacter_Private_Static_Int32_String_Int32_Char_0;

		// Token: 0x04002224 RID: 8740
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
