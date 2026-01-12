using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x02000374 RID: 884
	public class StyleSyntaxParser : Object
	{
		// Token: 0x06002F95 RID: 12181 RVA: 0x000DF184 File Offset: 0x000DD384
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 676142, RefRangeEnd = 676146, XrefRangeStart = 676118, XrefRangeEnd = 676142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression Parse(string syntax)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(syntax);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_Parse_Public_Expression_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x000DF1F4 File Offset: 0x000DD3F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676185, RefRangeEnd = 676187, XrefRangeStart = 676146, XrefRangeEnd = 676185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ParseExpression(StyleSyntaxTokenizer tokenizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseExpression_Private_Expression_StyleSyntaxTokenizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x000DF264 File Offset: 0x000DD464
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676228, RefRangeEnd = 676230, XrefRangeStart = 676187, XrefRangeEnd = 676228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessCombinatorStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ProcessCombinatorStack_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x000DF2A8 File Offset: 0x000DD4A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676243, RefRangeEnd = 676244, XrefRangeStart = 676230, XrefRangeEnd = 676243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ParseTerm(StyleSyntaxTokenizer tokenizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseTerm_Private_Expression_StyleSyntaxTokenizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x000DF318 File Offset: 0x000DD518
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676261, RefRangeEnd = 676262, XrefRangeStart = 676244, XrefRangeEnd = 676261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionCombinator ParseCombinatorType(StyleSyntaxTokenizer tokenizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseCombinatorType_Private_ExpressionCombinator_StyleSyntaxTokenizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x000DF380 File Offset: 0x000DD580
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676285, RefRangeEnd = 676286, XrefRangeStart = 676262, XrefRangeEnd = 676285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ParseGroup(StyleSyntaxTokenizer tokenizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseGroup_Private_Expression_StyleSyntaxTokenizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x000DF3F0 File Offset: 0x000DD5F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676346, RefRangeEnd = 676347, XrefRangeStart = 676286, XrefRangeEnd = 676346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ParseDataType(StyleSyntaxTokenizer tokenizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseDataType_Private_Expression_StyleSyntaxTokenizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000DF460 File Offset: 0x000DD660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676347, XrefRangeEnd = 676366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ParseNonTerminalValue(string syntax)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(syntax);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseNonTerminalValue_Private_Expression_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x000DF4D0 File Offset: 0x000DD6D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676397, RefRangeEnd = 676398, XrefRangeStart = 676366, XrefRangeEnd = 676397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression ParseProperty(StyleSyntaxTokenizer tokenizer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseProperty_Private_Expression_StyleSyntaxTokenizer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000DF540 File Offset: 0x000DD740
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 676410, RefRangeEnd = 676412, XrefRangeStart = 676398, XrefRangeEnd = 676410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseMultiplier(StyleSyntaxTokenizer tokenizer, ref ExpressionMultiplier multiplier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &multiplier;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseMultiplier_Private_Void_StyleSyntaxTokenizer_byref_ExpressionMultiplier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000DF5B0 File Offset: 0x000DD7B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676412, XrefRangeEnd = 676417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParseRanges(StyleSyntaxTokenizer tokenizer, out int min, out int max)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_ParseRanges_Private_Void_StyleSyntaxTokenizer_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x000DF634 File Offset: 0x000DD834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676417, XrefRangeEnd = 676419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EatSpace(StyleSyntaxTokenizer tokenizer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tokenizer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_EatSpace_Private_Static_Void_StyleSyntaxTokenizer_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002FA1 RID: 12193 RVA: 0x000DF680 File Offset: 0x000DD880
		[CallerCount(0)]
		public unsafe static bool IsExpressionEnd(StyleSyntaxToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_IsExpressionEnd_Private_Static_Boolean_StyleSyntaxToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA2 RID: 12194 RVA: 0x000DF6E0 File Offset: 0x000DD8E0
		[CallerCount(0)]
		public unsafe static bool IsCombinator(StyleSyntaxToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_IsCombinator_Private_Static_Boolean_StyleSyntaxToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA3 RID: 12195 RVA: 0x000DF740 File Offset: 0x000DD940
		[CallerCount(0)]
		public unsafe static bool IsMultiplier(StyleSyntaxToken token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(token));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr_IsMultiplier_Private_Static_Boolean_StyleSyntaxToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002FA4 RID: 12196 RVA: 0x000DF7A0 File Offset: 0x000DD9A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676419, XrefRangeEnd = 676449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSyntaxParser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSyntaxParser.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x000DF7EC File Offset: 0x000DD9EC
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSyntaxParser()
		{
			Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets.Syntax", "StyleSyntaxParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr);
			StyleSyntaxParser.NativeFieldInfoPtr_m_ProcessExpressionList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, "m_ProcessExpressionList");
			StyleSyntaxParser.NativeFieldInfoPtr_m_ExpressionStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, "m_ExpressionStack");
			StyleSyntaxParser.NativeFieldInfoPtr_m_CombinatorStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, "m_CombinatorStack");
			StyleSyntaxParser.NativeFieldInfoPtr_m_ParsedExpressionCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, "m_ParsedExpressionCache");
			StyleSyntaxParser.NativeMethodInfoPtr_Parse_Public_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668665);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseExpression_Private_Expression_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668666);
			StyleSyntaxParser.NativeMethodInfoPtr_ProcessCombinatorStack_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668667);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseTerm_Private_Expression_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668668);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseCombinatorType_Private_ExpressionCombinator_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668669);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseGroup_Private_Expression_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668670);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseDataType_Private_Expression_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668671);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseNonTerminalValue_Private_Expression_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668672);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseProperty_Private_Expression_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668673);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseMultiplier_Private_Void_StyleSyntaxTokenizer_byref_ExpressionMultiplier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668674);
			StyleSyntaxParser.NativeMethodInfoPtr_ParseRanges_Private_Void_StyleSyntaxTokenizer_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668675);
			StyleSyntaxParser.NativeMethodInfoPtr_EatSpace_Private_Static_Void_StyleSyntaxTokenizer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668676);
			StyleSyntaxParser.NativeMethodInfoPtr_IsExpressionEnd_Private_Static_Boolean_StyleSyntaxToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668677);
			StyleSyntaxParser.NativeMethodInfoPtr_IsCombinator_Private_Static_Boolean_StyleSyntaxToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668678);
			StyleSyntaxParser.NativeMethodInfoPtr_IsMultiplier_Private_Static_Boolean_StyleSyntaxToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668679);
			StyleSyntaxParser.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSyntaxParser>.NativeClassPtr, 100668680);
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSyntaxParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x000DF9AC File Offset: 0x000DDBAC
		// (set) Token: 0x06002FA8 RID: 12200 RVA: 0x000DF9E0 File Offset: 0x000DDBE0
		public unsafe List<Expression> m_ProcessExpressionList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_ProcessExpressionList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_ProcessExpressionList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x000DFA08 File Offset: 0x000DDC08
		// (set) Token: 0x06002FAA RID: 12202 RVA: 0x000DFA3C File Offset: 0x000DDC3C
		public unsafe Stack<Expression> m_ExpressionStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_ExpressionStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_ExpressionStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F04 RID: 3844
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x000DFA64 File Offset: 0x000DDC64
		// (set) Token: 0x06002FAC RID: 12204 RVA: 0x000DFA98 File Offset: 0x000DDC98
		public unsafe Stack<ExpressionCombinator> m_CombinatorStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_CombinatorStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<ExpressionCombinator>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_CombinatorStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F05 RID: 3845
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x000DFAC0 File Offset: 0x000DDCC0
		// (set) Token: 0x06002FAE RID: 12206 RVA: 0x000DFAF4 File Offset: 0x000DDCF4
		public unsafe Dictionary<string, Expression> m_ParsedExpressionCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_ParsedExpressionCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSyntaxParser.NativeFieldInfoPtr_m_ParsedExpressionCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040021EA RID: 8682
		private static readonly IntPtr NativeFieldInfoPtr_m_ProcessExpressionList;

		// Token: 0x040021EB RID: 8683
		private static readonly IntPtr NativeFieldInfoPtr_m_ExpressionStack;

		// Token: 0x040021EC RID: 8684
		private static readonly IntPtr NativeFieldInfoPtr_m_CombinatorStack;

		// Token: 0x040021ED RID: 8685
		private static readonly IntPtr NativeFieldInfoPtr_m_ParsedExpressionCache;

		// Token: 0x040021EE RID: 8686
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Expression_String_0;

		// Token: 0x040021EF RID: 8687
		private static readonly IntPtr NativeMethodInfoPtr_ParseExpression_Private_Expression_StyleSyntaxTokenizer_0;

		// Token: 0x040021F0 RID: 8688
		private static readonly IntPtr NativeMethodInfoPtr_ProcessCombinatorStack_Private_Void_0;

		// Token: 0x040021F1 RID: 8689
		private static readonly IntPtr NativeMethodInfoPtr_ParseTerm_Private_Expression_StyleSyntaxTokenizer_0;

		// Token: 0x040021F2 RID: 8690
		private static readonly IntPtr NativeMethodInfoPtr_ParseCombinatorType_Private_ExpressionCombinator_StyleSyntaxTokenizer_0;

		// Token: 0x040021F3 RID: 8691
		private static readonly IntPtr NativeMethodInfoPtr_ParseGroup_Private_Expression_StyleSyntaxTokenizer_0;

		// Token: 0x040021F4 RID: 8692
		private static readonly IntPtr NativeMethodInfoPtr_ParseDataType_Private_Expression_StyleSyntaxTokenizer_0;

		// Token: 0x040021F5 RID: 8693
		private static readonly IntPtr NativeMethodInfoPtr_ParseNonTerminalValue_Private_Expression_String_0;

		// Token: 0x040021F6 RID: 8694
		private static readonly IntPtr NativeMethodInfoPtr_ParseProperty_Private_Expression_StyleSyntaxTokenizer_0;

		// Token: 0x040021F7 RID: 8695
		private static readonly IntPtr NativeMethodInfoPtr_ParseMultiplier_Private_Void_StyleSyntaxTokenizer_byref_ExpressionMultiplier_0;

		// Token: 0x040021F8 RID: 8696
		private static readonly IntPtr NativeMethodInfoPtr_ParseRanges_Private_Void_StyleSyntaxTokenizer_byref_Int32_byref_Int32_0;

		// Token: 0x040021F9 RID: 8697
		private static readonly IntPtr NativeMethodInfoPtr_EatSpace_Private_Static_Void_StyleSyntaxTokenizer_0;

		// Token: 0x040021FA RID: 8698
		private static readonly IntPtr NativeMethodInfoPtr_IsExpressionEnd_Private_Static_Boolean_StyleSyntaxToken_0;

		// Token: 0x040021FB RID: 8699
		private static readonly IntPtr NativeMethodInfoPtr_IsCombinator_Private_Static_Boolean_StyleSyntaxToken_0;

		// Token: 0x040021FC RID: 8700
		private static readonly IntPtr NativeMethodInfoPtr_IsMultiplier_Private_Static_Boolean_StyleSyntaxToken_0;

		// Token: 0x040021FD RID: 8701
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
