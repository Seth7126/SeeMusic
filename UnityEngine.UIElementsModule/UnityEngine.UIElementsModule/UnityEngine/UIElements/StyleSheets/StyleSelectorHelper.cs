using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000361 RID: 865
	public static class StyleSelectorHelper : Object
	{
		// Token: 0x06002F04 RID: 12036 RVA: 0x000DC4A8 File Offset: 0x000DA6A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 675696, RefRangeEnd = 675698, XrefRangeStart = 675676, XrefRangeEnd = 675696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MatchResultInfo MatchesSelector(VisualElement element, StyleSelector selector)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorHelper.NativeMethodInfoPtr_MatchesSelector_Public_Static_MatchResultInfo_VisualElement_StyleSelector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000DC518 File Offset: 0x000DA718
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675711, RefRangeEnd = 675712, XrefRangeStart = 675698, XrefRangeEnd = 675711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MatchRightToLeft(VisualElement element, StyleComplexSelector complexSelector, Action<VisualElement, MatchResultInfo> processResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(complexSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(processResult);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorHelper.NativeMethodInfoPtr_MatchRightToLeft_Public_Static_Boolean_VisualElement_StyleComplexSelector_Action_2_VisualElement_MatchResultInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000DC5A0 File Offset: 0x000DA7A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 675734, RefRangeEnd = 675738, XrefRangeStart = 675712, XrefRangeEnd = 675734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FastLookup(IDictionary<string, StyleComplexSelector> table, List<SelectorMatchRecord> matchedSelectors, StyleMatchingContext context, string input, ref SelectorMatchRecord record)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchedSelectors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(input);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(record);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorHelper.NativeMethodInfoPtr_FastLookup_Private_Static_Void_IDictionary_2_String_StyleComplexSelector_List_1_SelectorMatchRecord_StyleMatchingContext_String_byref_SelectorMatchRecord_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x000DC64C File Offset: 0x000DA84C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 675780, RefRangeEnd = 675781, XrefRangeStart = 675738, XrefRangeEnd = 675780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindMatches(StyleMatchingContext context, List<SelectorMatchRecord> matchedSelectors, int parentSheetIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchedSelectors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentSheetIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorHelper.NativeMethodInfoPtr_FindMatches_Public_Static_Void_StyleMatchingContext_List_1_SelectorMatchRecord_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000DC6C4 File Offset: 0x000DA8C4
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSelectorHelper()
		{
			Il2CppClassPointerStore<StyleSelectorHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "StyleSelectorHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSelectorHelper>.NativeClassPtr);
			StyleSelectorHelper.NativeMethodInfoPtr_MatchesSelector_Public_Static_MatchResultInfo_VisualElement_StyleSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorHelper>.NativeClassPtr, 100668587);
			StyleSelectorHelper.NativeMethodInfoPtr_MatchRightToLeft_Public_Static_Boolean_VisualElement_StyleComplexSelector_Action_2_VisualElement_MatchResultInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorHelper>.NativeClassPtr, 100668588);
			StyleSelectorHelper.NativeMethodInfoPtr_FastLookup_Private_Static_Void_IDictionary_2_String_StyleComplexSelector_List_1_SelectorMatchRecord_StyleMatchingContext_String_byref_SelectorMatchRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorHelper>.NativeClassPtr, 100668589);
			StyleSelectorHelper.NativeMethodInfoPtr_FindMatches_Public_Static_Void_StyleMatchingContext_List_1_SelectorMatchRecord_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorHelper>.NativeClassPtr, 100668590);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSelectorHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x00003789 File Offset: 0x00001989
		public static void FindMatches(StyleMatchingContext context, List<SelectorMatchRecord> matchedSelectors)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400214D RID: 8525
		private static readonly IntPtr NativeMethodInfoPtr_MatchesSelector_Public_Static_MatchResultInfo_VisualElement_StyleSelector_0;

		// Token: 0x0400214E RID: 8526
		private static readonly IntPtr NativeMethodInfoPtr_MatchRightToLeft_Public_Static_Boolean_VisualElement_StyleComplexSelector_Action_2_VisualElement_MatchResultInfo_0;

		// Token: 0x0400214F RID: 8527
		private static readonly IntPtr NativeMethodInfoPtr_FastLookup_Private_Static_Void_IDictionary_2_String_StyleComplexSelector_List_1_SelectorMatchRecord_StyleMatchingContext_String_byref_SelectorMatchRecord_0;

		// Token: 0x04002150 RID: 8528
		private static readonly IntPtr NativeMethodInfoPtr_FindMatches_Public_Static_Void_StyleMatchingContext_List_1_SelectorMatchRecord_Int32_0;
	}
}
