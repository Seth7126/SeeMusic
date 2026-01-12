using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029E RID: 670
	[Serializable]
	public class StyleSelector : Object
	{
		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x000AC230 File Offset: 0x000AA430
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x000AC288 File Offset: 0x000AA488
		public unsafe Il2CppReferenceArray<StyleSelectorPart> parts
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.NativeMethodInfoPtr_get_parts_Public_get_Il2CppReferenceArray_1_StyleSelectorPart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleSelectorPart>>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.NativeMethodInfoPtr_set_parts_Internal_set_Void_Il2CppReferenceArray_1_StyleSelectorPart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x000AC2E4 File Offset: 0x000AA4E4
		// (set) Token: 0x06002466 RID: 9318 RVA: 0x000AC334 File Offset: 0x000AA534
		public unsafe StyleSelectorRelationship previousRelationship
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.NativeMethodInfoPtr_get_previousRelationship_Public_get_StyleSelectorRelationship_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.NativeMethodInfoPtr_set_previousRelationship_Internal_set_Void_StyleSelectorRelationship_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000AC388 File Offset: 0x000AA588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661764, XrefRangeEnd = 661789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StyleSelector.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000AC3E0 File Offset: 0x000AA5E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661790, RefRangeEnd = 661791, XrefRangeStart = 661789, XrefRangeEnd = 661790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleSelector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000AC42C File Offset: 0x000AA62C
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSelector()
		{
			Il2CppClassPointerStore<StyleSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr);
			StyleSelector.NativeFieldInfoPtr_m_Parts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, "m_Parts");
			StyleSelector.NativeFieldInfoPtr_m_PreviousRelationship = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, "m_PreviousRelationship");
			StyleSelector.NativeFieldInfoPtr_pseudoStateMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, "pseudoStateMask");
			StyleSelector.NativeFieldInfoPtr_negatedPseudoStateMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, "negatedPseudoStateMask");
			StyleSelector.NativeMethodInfoPtr_get_parts_Public_get_Il2CppReferenceArray_1_StyleSelectorPart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, 100667591);
			StyleSelector.NativeMethodInfoPtr_set_parts_Internal_set_Void_Il2CppReferenceArray_1_StyleSelectorPart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, 100667592);
			StyleSelector.NativeMethodInfoPtr_get_previousRelationship_Public_get_StyleSelectorRelationship_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, 100667593);
			StyleSelector.NativeMethodInfoPtr_set_previousRelationship_Internal_set_Void_StyleSelectorRelationship_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, 100667594);
			StyleSelector.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, 100667595);
			StyleSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, 100667596);
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x000022B4 File Offset: 0x000004B4
		public StyleSelector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x000AC524 File Offset: 0x000AA724
		// (set) Token: 0x0600246C RID: 9324 RVA: 0x000AC558 File Offset: 0x000AA758
		public unsafe Il2CppReferenceArray<StyleSelectorPart> m_Parts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_m_Parts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<StyleSelectorPart>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_m_Parts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x000AC580 File Offset: 0x000AA780
		// (set) Token: 0x0600246E RID: 9326 RVA: 0x000AC5A8 File Offset: 0x000AA7A8
		public unsafe StyleSelectorRelationship m_PreviousRelationship
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_m_PreviousRelationship);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_m_PreviousRelationship)) = value;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x000AC5CC File Offset: 0x000AA7CC
		// (set) Token: 0x06002470 RID: 9328 RVA: 0x000AC5F4 File Offset: 0x000AA7F4
		public unsafe int pseudoStateMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_pseudoStateMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_pseudoStateMask)) = value;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x000AC618 File Offset: 0x000AA818
		// (set) Token: 0x06002472 RID: 9330 RVA: 0x000AC640 File Offset: 0x000AA840
		public unsafe int negatedPseudoStateMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_negatedPseudoStateMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelector.NativeFieldInfoPtr_negatedPseudoStateMask)) = value;
			}
		}

		// Token: 0x0400198C RID: 6540
		private static readonly IntPtr NativeFieldInfoPtr_m_Parts;

		// Token: 0x0400198D RID: 6541
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousRelationship;

		// Token: 0x0400198E RID: 6542
		private static readonly IntPtr NativeFieldInfoPtr_pseudoStateMask;

		// Token: 0x0400198F RID: 6543
		private static readonly IntPtr NativeFieldInfoPtr_negatedPseudoStateMask;

		// Token: 0x04001990 RID: 6544
		private static readonly IntPtr NativeMethodInfoPtr_get_parts_Public_get_Il2CppReferenceArray_1_StyleSelectorPart_0;

		// Token: 0x04001991 RID: 6545
		private static readonly IntPtr NativeMethodInfoPtr_set_parts_Internal_set_Void_Il2CppReferenceArray_1_StyleSelectorPart_0;

		// Token: 0x04001992 RID: 6546
		private static readonly IntPtr NativeMethodInfoPtr_get_previousRelationship_Public_get_StyleSelectorRelationship_0;

		// Token: 0x04001993 RID: 6547
		private static readonly IntPtr NativeMethodInfoPtr_set_previousRelationship_Internal_set_Void_StyleSelectorRelationship_0;

		// Token: 0x04001994 RID: 6548
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001995 RID: 6549
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200029F RID: 671
		[ObfuscatedName("UnityEngine.UIElements.StyleSelector/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique : Object
		{
			// Token: 0x06002473 RID: 9331 RVA: 0x000AC664 File Offset: 0x000AA864
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002474 RID: 9332 RVA: 0x000AC6B0 File Offset: 0x000AA8B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 661763, XrefRangeEnd = 661764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ToString_b__10_0(StyleSelectorPart p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(p));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ToString_b__10_0_Internal_String_StyleSelectorPart_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06002475 RID: 9333 RVA: 0x000AC718 File Offset: 0x000AA918
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique()
			{
				Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<StyleSelector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr);
				StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, "<>9");
				StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, "<>9__10_0");
				StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, 100667598);
				StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeMethodInfoPtr__ToString_b__10_0_Internal_String_StyleSelectorPart_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>.NativeClassPtr, 100667599);
			}

			// Token: 0x06002476 RID: 9334 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B52 RID: 2898
			// (get) Token: 0x06002477 RID: 9335 RVA: 0x000AC794 File Offset: 0x000AA994
			// (set) Token: 0x06002478 RID: 9336 RVA: 0x000AC7BF File Offset: 0x000AA9BF
			public unsafe static StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B53 RID: 2899
			// (get) Token: 0x06002479 RID: 9337 RVA: 0x000AC7D4 File Offset: 0x000AA9D4
			// (set) Token: 0x0600247A RID: 9338 RVA: 0x000AC7FF File Offset: 0x000AA9FF
			public unsafe static Func<StyleSelectorPart, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<StyleSelectorPart, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(StyleSelector.ObjectCompilerGeneratedNPrivateSealedObFu2StStUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001996 RID: 6550
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001997 RID: 6551
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04001998 RID: 6552
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001999 RID: 6553
			private static readonly IntPtr NativeMethodInfoPtr__ToString_b__10_0_Internal_String_StyleSelectorPart_0;
		}

		// Token: 0x020002A0 RID: 672
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
