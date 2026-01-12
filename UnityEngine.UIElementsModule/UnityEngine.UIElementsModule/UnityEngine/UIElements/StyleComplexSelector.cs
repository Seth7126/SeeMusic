using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000298 RID: 664
	[Serializable]
	public class StyleComplexSelector : Object
	{
		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x000AB398 File Offset: 0x000A9598
		// (set) Token: 0x06002438 RID: 9272 RVA: 0x000AB9CC File Offset: 0x000A9BCC
		public unsafe int specificity
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr_get_specificity_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Specificity = value;
			}
		}

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x000AB3E8 File Offset: 0x000A95E8
		// (set) Token: 0x06002422 RID: 9250 RVA: 0x000AB440 File Offset: 0x000A9640
		public unsafe StyleRule rule
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr_get_rule_Public_get_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleRule>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr_set_rule_Internal_set_Void_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002423 RID: 9251 RVA: 0x000AB49C File Offset: 0x000A969C
		// (set) Token: 0x06002424 RID: 9252 RVA: 0x000AB4F4 File Offset: 0x000A96F4
		public unsafe Il2CppReferenceArray<StyleSelector> selectors
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr_get_selectors_Public_get_Il2CppReferenceArray_1_StyleSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleSelector>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr_set_selectors_Internal_set_Void_Il2CppReferenceArray_1_StyleSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x000AB550 File Offset: 0x000A9750
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661734, RefRangeEnd = 661735, XrefRangeStart = 661658, XrefRangeEnd = 661734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CachePseudoStateMasks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr_CachePseudoStateMasks_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002426 RID: 9254 RVA: 0x000AB594 File Offset: 0x000A9794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661735, XrefRangeEnd = 661763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StyleComplexSelector.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x000AB5EC File Offset: 0x000A97EC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleComplexSelector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002428 RID: 9256 RVA: 0x000AB638 File Offset: 0x000A9838
		// Note: this type is marked as 'beforefieldinit'.
		static StyleComplexSelector()
		{
			Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleComplexSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr);
			StyleComplexSelector.NativeFieldInfoPtr_m_Specificity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "m_Specificity");
			StyleComplexSelector.NativeFieldInfoPtr_field_Private_StyleRule_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "<rule>k__BackingField");
			StyleComplexSelector.NativeFieldInfoPtr_m_Selectors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "m_Selectors");
			StyleComplexSelector.NativeFieldInfoPtr_ruleIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "ruleIndex");
			StyleComplexSelector.NativeFieldInfoPtr_nextInTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "nextInTable");
			StyleComplexSelector.NativeFieldInfoPtr_orderInStyleSheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "orderInStyleSheet");
			StyleComplexSelector.NativeFieldInfoPtr_s_PseudoStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "s_PseudoStates");
			StyleComplexSelector.NativeMethodInfoPtr_get_specificity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667574);
			StyleComplexSelector.NativeMethodInfoPtr_get_rule_Public_get_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667575);
			StyleComplexSelector.NativeMethodInfoPtr_set_rule_Internal_set_Void_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667576);
			StyleComplexSelector.NativeMethodInfoPtr_get_selectors_Public_get_Il2CppReferenceArray_1_StyleSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667577);
			StyleComplexSelector.NativeMethodInfoPtr_set_selectors_Internal_set_Void_Il2CppReferenceArray_1_StyleSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667578);
			StyleComplexSelector.NativeMethodInfoPtr_CachePseudoStateMasks_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667579);
			StyleComplexSelector.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667580);
			StyleComplexSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, 100667581);
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleComplexSelector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x0600242A RID: 9258 RVA: 0x000AB794 File Offset: 0x000A9994
		// (set) Token: 0x0600242B RID: 9259 RVA: 0x000AB7BC File Offset: 0x000A99BC
		public unsafe int m_Specificity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_m_Specificity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_m_Specificity)) = value;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600242C RID: 9260 RVA: 0x000AB7E0 File Offset: 0x000A99E0
		// (set) Token: 0x0600242D RID: 9261 RVA: 0x000AB814 File Offset: 0x000A9A14
		public unsafe StyleRule field_Private_StyleRule_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_field_Private_StyleRule_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleRule>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_field_Private_StyleRule_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600242E RID: 9262 RVA: 0x000AB83C File Offset: 0x000A9A3C
		// (set) Token: 0x0600242F RID: 9263 RVA: 0x000AB870 File Offset: 0x000A9A70
		public unsafe Il2CppReferenceArray<StyleSelector> m_Selectors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_m_Selectors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleSelector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_m_Selectors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x000AB898 File Offset: 0x000A9A98
		// (set) Token: 0x06002431 RID: 9265 RVA: 0x000AB8C0 File Offset: 0x000A9AC0
		public unsafe int ruleIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_ruleIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_ruleIndex)) = value;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x000AB8E4 File Offset: 0x000A9AE4
		// (set) Token: 0x06002433 RID: 9267 RVA: 0x000AB918 File Offset: 0x000A9B18
		public unsafe StyleComplexSelector nextInTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_nextInTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleComplexSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_nextInTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x000AB940 File Offset: 0x000A9B40
		// (set) Token: 0x06002435 RID: 9269 RVA: 0x000AB968 File Offset: 0x000A9B68
		public unsafe int orderInStyleSheet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_orderInStyleSheet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleComplexSelector.NativeFieldInfoPtr_orderInStyleSheet)) = value;
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x000AB98C File Offset: 0x000A9B8C
		// (set) Token: 0x06002437 RID: 9271 RVA: 0x000AB9B7 File Offset: 0x000A9BB7
		public unsafe static Dictionary<string, StyleComplexSelector.PseudoStateData> s_PseudoStates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(StyleComplexSelector.NativeFieldInfoPtr_s_PseudoStates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StyleComplexSelector.PseudoStateData>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(StyleComplexSelector.NativeFieldInfoPtr_s_PseudoStates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x000AB9D8 File Offset: 0x000A9BD8
		public bool isSimple
		{
			get
			{
				return this.selectors.Length == 1;
			}
		}

		// Token: 0x04001967 RID: 6503
		private static readonly IntPtr NativeFieldInfoPtr_m_Specificity;

		// Token: 0x04001968 RID: 6504
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StyleRule_0;

		// Token: 0x04001969 RID: 6505
		private static readonly IntPtr NativeFieldInfoPtr_m_Selectors;

		// Token: 0x0400196A RID: 6506
		private static readonly IntPtr NativeFieldInfoPtr_ruleIndex;

		// Token: 0x0400196B RID: 6507
		private static readonly IntPtr NativeFieldInfoPtr_nextInTable;

		// Token: 0x0400196C RID: 6508
		private static readonly IntPtr NativeFieldInfoPtr_orderInStyleSheet;

		// Token: 0x0400196D RID: 6509
		private static readonly IntPtr NativeFieldInfoPtr_s_PseudoStates;

		// Token: 0x0400196E RID: 6510
		private static readonly IntPtr NativeMethodInfoPtr_get_specificity_Public_get_Int32_0;

		// Token: 0x0400196F RID: 6511
		private static readonly IntPtr NativeMethodInfoPtr_get_rule_Public_get_StyleRule_0;

		// Token: 0x04001970 RID: 6512
		private static readonly IntPtr NativeMethodInfoPtr_set_rule_Internal_set_Void_StyleRule_0;

		// Token: 0x04001971 RID: 6513
		private static readonly IntPtr NativeMethodInfoPtr_get_selectors_Public_get_Il2CppReferenceArray_1_StyleSelector_0;

		// Token: 0x04001972 RID: 6514
		private static readonly IntPtr NativeMethodInfoPtr_set_selectors_Internal_set_Void_Il2CppReferenceArray_1_StyleSelector_0;

		// Token: 0x04001973 RID: 6515
		private static readonly IntPtr NativeMethodInfoPtr_CachePseudoStateMasks_Internal_Void_0;

		// Token: 0x04001974 RID: 6516
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001975 RID: 6517
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000299 RID: 665
		[StructLayout(2)]
		public struct PseudoStateData
		{
			// Token: 0x0600243A RID: 9274 RVA: 0x000AB9F8 File Offset: 0x000A9BF8
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 661647, RefRangeEnd = 661657, XrefRangeStart = 661647, XrefRangeEnd = 661647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PseudoStateData(PseudoStates state, bool negate)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref state;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref negate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.PseudoStateData.NativeMethodInfoPtr__ctor_Public_Void_PseudoStates_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600243B RID: 9275 RVA: 0x000ABA50 File Offset: 0x000A9C50
			// Note: this type is marked as 'beforefieldinit'.
			static PseudoStateData()
			{
				Il2CppClassPointerStore<StyleComplexSelector.PseudoStateData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "PseudoStateData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleComplexSelector.PseudoStateData>.NativeClassPtr);
				StyleComplexSelector.PseudoStateData.NativeFieldInfoPtr_state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector.PseudoStateData>.NativeClassPtr, "state");
				StyleComplexSelector.PseudoStateData.NativeFieldInfoPtr_negate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector.PseudoStateData>.NativeClassPtr, "negate");
				StyleComplexSelector.PseudoStateData.NativeMethodInfoPtr__ctor_Public_Void_PseudoStates_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector.PseudoStateData>.NativeClassPtr, 100667582);
			}

			// Token: 0x0600243C RID: 9276 RVA: 0x000ABAB7 File Offset: 0x000A9CB7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleComplexSelector.PseudoStateData>.NativeClassPtr, ref this));
			}

			// Token: 0x04001976 RID: 6518
			private static readonly IntPtr NativeFieldInfoPtr_state;

			// Token: 0x04001977 RID: 6519
			private static readonly IntPtr NativeFieldInfoPtr_negate;

			// Token: 0x04001978 RID: 6520
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PseudoStates_Boolean_0;

			// Token: 0x04001979 RID: 6521
			[FieldOffset(0)]
			public readonly PseudoStates state;

			// Token: 0x0400197A RID: 6522
			[FieldOffset(4)]
			[MarshalAs(4)]
			public readonly bool negate;
		}

		// Token: 0x0200029A RID: 666
		[ObfuscatedName("UnityEngine.UIElements.StyleComplexSelector/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique : Object
		{
			// Token: 0x0600243D RID: 9277 RVA: 0x000ABACC File Offset: 0x000A9CCC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600243E RID: 9278 RVA: 0x000ABB18 File Offset: 0x000A9D18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661657, XrefRangeEnd = 661658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ToString_b__20_0(StyleSelector x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ToString_b__20_0_Internal_String_StyleSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600243F RID: 9279 RVA: 0x000ABB7C File Offset: 0x000A9D7C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique()
			{
				Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleComplexSelector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr);
				StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, "<>9");
				StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, "<>9__20_0");
				StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, 100667584);
				StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ToString_b__20_0_Internal_String_StyleSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, 100667585);
			}

			// Token: 0x06002440 RID: 9280 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B3E RID: 2878
			// (get) Token: 0x06002441 RID: 9281 RVA: 0x000ABBF8 File Offset: 0x000A9DF8
			// (set) Token: 0x06002442 RID: 9282 RVA: 0x000ABC23 File Offset: 0x000A9E23
			public unsafe static StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B3F RID: 2879
			// (get) Token: 0x06002443 RID: 9283 RVA: 0x000ABC38 File Offset: 0x000A9E38
			// (set) Token: 0x06002444 RID: 9284 RVA: 0x000ABC63 File Offset: 0x000A9E63
			public unsafe static Func<StyleSelector, string> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<StyleSelector, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StyleComplexSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400197B RID: 6523
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400197C RID: 6524
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x0400197D RID: 6525
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400197E RID: 6526
			private static readonly IntPtr NativeMethodInfoPtr__ToString_b__20_0_Internal_String_StyleSelector_0;
		}

		// Token: 0x0200029B RID: 667
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
