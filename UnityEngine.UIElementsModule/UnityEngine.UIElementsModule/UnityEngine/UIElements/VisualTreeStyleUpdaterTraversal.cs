using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000100 RID: 256
	public class VisualTreeStyleUpdaterTraversal : UnityEngine.UIElements.StyleSheets.HierarchyTraversal
	{
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0003C9E8 File Offset: 0x0003ABE8
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x0003CA38 File Offset: 0x0003AC38
		public unsafe float currentPixelsPerPoint
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_get_currentPixelsPerPoint_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 634537, RefRangeEnd = 634540, XrefRangeStart = 634537, XrefRangeEnd = 634537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_set_currentPixelsPerPoint_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0003CA8C File Offset: 0x0003AC8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 634537, RefRangeEnd = 634540, XrefRangeStart = 634537, XrefRangeEnd = 634540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareTraversal(float pixelsPerPoint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pixelsPerPoint;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_PrepareTraversal_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0003CAE0 File Offset: 0x0003ACE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634549, RefRangeEnd = 634551, XrefRangeStart = 634540, XrefRangeEnd = 634549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChangedElement(VisualElement ve, VersionChangeType versionChangeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref versionChangeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_AddChangedElement_Public_Void_VisualElement_VersionChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0003CB4C File Offset: 0x0003AD4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634551, XrefRangeEnd = 634558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0003CB90 File Offset: 0x0003AD90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634564, RefRangeEnd = 634566, XrefRangeStart = 634558, XrefRangeEnd = 634564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PropagateToChildren(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_PropagateToChildren_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0003CBEC File Offset: 0x0003ADEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634566, XrefRangeEnd = 634571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PropagateToParents(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_PropagateToParents_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0003CC48 File Offset: 0x0003AE48
		[CallerCount(0)]
		public unsafe static void OnProcessMatchResult(VisualElement current, UnityEngine.UIElements.StyleSheets.MatchResultInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(current);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref info;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_OnProcessMatchResult_Private_Static_Void_VisualElement_MatchResultInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0003CCA8 File Offset: 0x0003AEA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634571, XrefRangeEnd = 634659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void TraverseRecursive(VisualElement element, int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_TraverseRecursive_Public_Virtual_Void_VisualElement_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0003CD20 File Offset: 0x0003AF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634659, XrefRangeEnd = 634662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessTransitions(VisualElement element, ref ComputedStyle oldStyle, ref ComputedStyle newStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(oldStyle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(newStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ProcessTransitions_Private_Void_VisualElement_byref_ComputedStyle_byref_ComputedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0003CDAC File Offset: 0x0003AFAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634686, RefRangeEnd = 634687, XrefRangeStart = 634662, XrefRangeEnd = 634686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceUpdateTransitions(VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ForceUpdateTransitions_Private_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0003CE08 File Offset: 0x0003B008
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 634713, RefRangeEnd = 634715, XrefRangeStart = 634687, XrefRangeEnd = 634713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelAnimationsWithNoTransitionProperty(VisualElement element, ref ComputedStyle newStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(newStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_CancelAnimationsWithNoTransitionProperty_Internal_Void_VisualElement_byref_ComputedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0003CE7C File Offset: 0x0003B07C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634715, XrefRangeEnd = 634718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldSkipElement(VisualElement element)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ShouldSkipElement_Protected_Boolean_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x0003CEE4 File Offset: 0x0003B0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634835, RefRangeEnd = 634836, XrefRangeStart = 634718, XrefRangeEnd = 634835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputedStyle ProcessMatchedRules(VisualElement element, List<UnityEngine.UIElements.StyleSheets.SelectorMatchRecord> matchingSelectors)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchingSelectors);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ProcessMatchedRules_Private_ComputedStyle_VisualElement_List_1_SelectorMatchRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ComputedStyle(intPtr);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x0003CF60 File Offset: 0x0003B160
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634842, RefRangeEnd = 634843, XrefRangeStart = 634836, XrefRangeEnd = 634842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessMatchedVariables(StyleSheet sheet, StyleRule rule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ProcessMatchedVariables_Private_Void_StyleSheet_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x0003CFD4 File Offset: 0x0003B1D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 634906, RefRangeEnd = 634907, XrefRangeStart = 634843, XrefRangeEnd = 634906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualTreeStyleUpdaterTraversal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0003D020 File Offset: 0x0003B220
		// Note: this type is marked as 'beforefieldinit'.
		static VisualTreeStyleUpdaterTraversal()
		{
			Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VisualTreeStyleUpdaterTraversal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr);
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_ProcessVarContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_ProcessVarContext");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_UpdateList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_UpdateList");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_ParentList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_ParentList");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_TempMatchResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_TempMatchResults");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "<currentPixelsPerPoint>k__BackingField");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_StyleMatchingContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_StyleMatchingContext");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_StylePropertyReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_StylePropertyReader");
			VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_AnimatedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "m_AnimatedProperties");
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_get_currentPixelsPerPoint_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664778);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_set_currentPixelsPerPoint_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664779);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_PrepareTraversal_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664780);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_AddChangedElement_Public_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664781);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664782);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_PropagateToChildren_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664783);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_PropagateToParents_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664784);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_OnProcessMatchResult_Private_Static_Void_VisualElement_MatchResultInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664785);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_TraverseRecursive_Public_Virtual_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664786);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ProcessTransitions_Private_Void_VisualElement_byref_ComputedStyle_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664787);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ForceUpdateTransitions_Private_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664788);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_CancelAnimationsWithNoTransitionProperty_Internal_Void_VisualElement_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664789);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ShouldSkipElement_Protected_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664790);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ProcessMatchedRules_Private_ComputedStyle_VisualElement_List_1_SelectorMatchRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664791);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr_ProcessMatchedVariables_Private_Void_StyleSheet_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664792);
			VisualTreeStyleUpdaterTraversal.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, 100664793);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0003572B File Offset: 0x0003392B
		public VisualTreeStyleUpdaterTraversal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x0003D230 File Offset: 0x0003B430
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x0003D264 File Offset: 0x0003B464
		public unsafe StyleVariableContext m_ProcessVarContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_ProcessVarContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleVariableContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_ProcessVarContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x0003D28C File Offset: 0x0003B48C
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x0003D2C0 File Offset: 0x0003B4C0
		public unsafe HashSet<VisualElement> m_UpdateList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_UpdateList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_UpdateList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0003D2E8 File Offset: 0x0003B4E8
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x0003D31C File Offset: 0x0003B51C
		public unsafe HashSet<VisualElement> m_ParentList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_ParentList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_ParentList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x0003D344 File Offset: 0x0003B544
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x0003D378 File Offset: 0x0003B578
		public unsafe List<UnityEngine.UIElements.StyleSheets.SelectorMatchRecord> m_TempMatchResults
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_TempMatchResults);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.StyleSheets.SelectorMatchRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_TempMatchResults), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x0003D3A0 File Offset: 0x0003B5A0
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x0003D3C8 File Offset: 0x0003B5C8
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x0003D3EC File Offset: 0x0003B5EC
		// (set) Token: 0x06000C19 RID: 3097 RVA: 0x0003D420 File Offset: 0x0003B620
		public unsafe StyleMatchingContext m_StyleMatchingContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_StyleMatchingContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleMatchingContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_StyleMatchingContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x0003D448 File Offset: 0x0003B648
		// (set) Token: 0x06000C1B RID: 3099 RVA: 0x0003D47C File Offset: 0x0003B67C
		public unsafe UnityEngine.UIElements.StyleSheets.StylePropertyReader m_StylePropertyReader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_StylePropertyReader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.StyleSheets.StylePropertyReader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_StylePropertyReader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0003D4A4 File Offset: 0x0003B6A4
		// (set) Token: 0x06000C1D RID: 3101 RVA: 0x0003D4D8 File Offset: 0x0003B6D8
		public unsafe List<UnityEngine.UIElements.StyleSheets.StylePropertyId> m_AnimatedProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_AnimatedProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.StyleSheets.StylePropertyId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VisualTreeStyleUpdaterTraversal.NativeFieldInfoPtr_m_AnimatedProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x0003D4FD File Offset: 0x0003B6FD
		public StyleMatchingContext styleMatchingContext
		{
			get
			{
				return this.m_StyleMatchingContext;
			}
		}

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeFieldInfoPtr_m_ProcessVarContext;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeFieldInfoPtr_m_UpdateList;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentList;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeFieldInfoPtr_m_TempMatchResults;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleMatchingContext;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeFieldInfoPtr_m_StylePropertyReader;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeFieldInfoPtr_m_AnimatedProperties;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_get_currentPixelsPerPoint_Private_get_Single_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_set_currentPixelsPerPoint_Private_set_Void_Single_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_PrepareTraversal_Public_Void_Single_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_AddChangedElement_Public_Void_VisualElement_VersionChangeType_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_PropagateToChildren_Private_Void_VisualElement_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_PropagateToParents_Private_Void_VisualElement_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_OnProcessMatchResult_Private_Static_Void_VisualElement_MatchResultInfo_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_TraverseRecursive_Public_Virtual_Void_VisualElement_Int32_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTransitions_Private_Void_VisualElement_byref_ComputedStyle_byref_ComputedStyle_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_ForceUpdateTransitions_Private_Void_VisualElement_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_CancelAnimationsWithNoTransitionProperty_Internal_Void_VisualElement_byref_ComputedStyle_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSkipElement_Protected_Boolean_VisualElement_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMatchedRules_Private_ComputedStyle_VisualElement_List_1_SelectorMatchRecord_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMatchedVariables_Private_Void_StyleSheet_StyleRule_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000101 RID: 257
		[ObfuscatedName("UnityEngine.UIElements.VisualTreeStyleUpdaterTraversal/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique : Object
		{
			// Token: 0x06000C1F RID: 3103 RVA: 0x0003D508 File Offset: 0x0003B708
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C20 RID: 3104 RVA: 0x0003D554 File Offset: 0x0003B754
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 634536, XrefRangeEnd = 634537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _ProcessMatchedRules_b__24_0(UnityEngine.UIElements.StyleSheets.SelectorMatchRecord a, UnityEngine.UIElements.StyleSheets.SelectorMatchRecord b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeMethodInfoPtr__ProcessMatchedRules_b__24_0_Internal_Int32_SelectorMatchRecord_SelectorMatchRecord_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C21 RID: 3105 RVA: 0x0003D5E0 File Offset: 0x0003B7E0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique()
			{
				Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr);
				VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr, "<>9");
				VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr, "<>9__24_0");
				VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr, 100664795);
				VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeMethodInfoPtr__ProcessMatchedRules_b__24_0_Internal_Int32_SelectorMatchRecord_SelectorMatchRecord_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>.NativeClassPtr, 100664796);
			}

			// Token: 0x06000C22 RID: 3106 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000380 RID: 896
			// (get) Token: 0x06000C23 RID: 3107 RVA: 0x0003D65C File Offset: 0x0003B85C
			// (set) Token: 0x06000C24 RID: 3108 RVA: 0x0003D687 File Offset: 0x0003B887
			public unsafe static VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000381 RID: 897
			// (get) Token: 0x06000C25 RID: 3109 RVA: 0x0003D69C File Offset: 0x0003B89C
			// (set) Token: 0x06000C26 RID: 3110 RVA: 0x0003D6C7 File Offset: 0x0003B8C7
			public unsafe static Comparison<UnityEngine.UIElements.StyleSheets.SelectorMatchRecord> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<UnityEngine.UIElements.StyleSheets.SelectorMatchRecord>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VisualTreeStyleUpdaterTraversal.ObjectCompilerGeneratedNPrivateSealedObCo1SeUnique.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008CB RID: 2251
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008CC RID: 2252
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x040008CD RID: 2253
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008CE RID: 2254
			private static readonly IntPtr NativeMethodInfoPtr__ProcessMatchedRules_b__24_0_Internal_Int32_SelectorMatchRecord_SelectorMatchRecord_0;
		}

		// Token: 0x02000102 RID: 258
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
