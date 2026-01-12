using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A1 RID: 673
	[Serializable]
	public sealed class StyleSelectorPart : ValueType
	{
		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x000AC814 File Offset: 0x000AAA14
		// (set) Token: 0x0600248B RID: 9355 RVA: 0x000ACC65 File Offset: 0x000AAE65
		public unsafe string value
		{
			[CallerCount(73)]
			[CachedScanResults(RefRangeStart = 654881, RefRangeEnd = 654954, XrefRangeStart = 654881, XrefRangeEnd = 654954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_get_value_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x000AC864 File Offset: 0x000AAA64
		// (set) Token: 0x0600247D RID: 9341 RVA: 0x000AC8BC File Offset: 0x000AAABC
		public unsafe StyleSelectorType type
		{
			[CallerCount(67)]
			[CachedScanResults(RefRangeStart = 660975, RefRangeEnd = 661042, XrefRangeStart = 660975, XrefRangeEnd = 661042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_get_type_Public_get_StyleSelectorType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_set_type_Internal_set_Void_StyleSelectorType_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000AC918 File Offset: 0x000AAB18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 661804, RefRangeEnd = 661805, XrefRangeStart = 661791, XrefRangeEnd = 661804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x000AC968 File Offset: 0x000AAB68
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 661806, RefRangeEnd = 661812, XrefRangeStart = 661805, XrefRangeEnd = 661806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StyleSelectorPart CreateClass(string className)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_CreateClass_Public_Static_StyleSelectorPart_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleSelectorPart(intPtr);
			}
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x000AC9BC File Offset: 0x000AABBC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 661813, RefRangeEnd = 661819, XrefRangeStart = 661812, XrefRangeEnd = 661813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StyleSelectorPart CreateId(string Id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(Id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_CreateId_Public_Static_StyleSelectorPart_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleSelectorPart(intPtr);
			}
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x000ACA10 File Offset: 0x000AAC10
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 661820, RefRangeEnd = 661826, XrefRangeStart = 661819, XrefRangeEnd = 661820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StyleSelectorPart CreatePredicate(Object predicate)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleSelectorPart.NativeMethodInfoPtr_CreatePredicate_Public_Static_StyleSelectorPart_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleSelectorPart(intPtr);
			}
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x000ACA64 File Offset: 0x000AAC64
		// Note: this type is marked as 'beforefieldinit'.
		static StyleSelectorPart()
		{
			Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleSelectorPart");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr);
			StyleSelectorPart.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, "m_Value");
			StyleSelectorPart.NativeFieldInfoPtr_m_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, "m_Type");
			StyleSelectorPart.NativeFieldInfoPtr_tempData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, "tempData");
			StyleSelectorPart.NativeMethodInfoPtr_get_value_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667600);
			StyleSelectorPart.NativeMethodInfoPtr_get_type_Public_get_StyleSelectorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667601);
			StyleSelectorPart.NativeMethodInfoPtr_set_type_Internal_set_Void_StyleSelectorType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667602);
			StyleSelectorPart.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667603);
			StyleSelectorPart.NativeMethodInfoPtr_CreateClass_Public_Static_StyleSelectorPart_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667604);
			StyleSelectorPart.NativeMethodInfoPtr_CreateId_Public_Static_StyleSelectorPart_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667605);
			StyleSelectorPart.NativeMethodInfoPtr_CreatePredicate_Public_Static_StyleSelectorPart_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr, 100667606);
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleSelectorPart(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x000ACB5C File Offset: 0x000AAD5C
		public StyleSelectorPart()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleSelectorPart>.NativeClassPtr))
		{
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x000ACB70 File Offset: 0x000AAD70
		// (set) Token: 0x06002486 RID: 9350 RVA: 0x000ACB99 File Offset: 0x000AAD99
		public unsafe string m_Value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelectorPart.NativeFieldInfoPtr_m_Value);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelectorPart.NativeFieldInfoPtr_m_Value), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x000ACBC0 File Offset: 0x000AADC0
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x000ACBE8 File Offset: 0x000AADE8
		public unsafe StyleSelectorType m_Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelectorPart.NativeFieldInfoPtr_m_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelectorPart.NativeFieldInfoPtr_m_Type)) = value;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x000ACC0C File Offset: 0x000AAE0C
		// (set) Token: 0x0600248A RID: 9354 RVA: 0x000ACC40 File Offset: 0x000AAE40
		public unsafe Object tempData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelectorPart.NativeFieldInfoPtr_tempData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleSelectorPart.NativeFieldInfoPtr_tempData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x000ACC70 File Offset: 0x000AAE70
		public static StyleSelectorPart CreatePseudoClass(string className)
		{
			StyleSelectorPart styleSelectorPart = null;
			styleSelectorPart.m_Type = StyleSelectorType.PseudoClass;
			styleSelectorPart.m_Value = className;
			return styleSelectorPart;
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x000ACC9C File Offset: 0x000AAE9C
		public static StyleSelectorPart CreateType(Type t)
		{
			StyleSelectorPart styleSelectorPart = null;
			styleSelectorPart.m_Type = StyleSelectorType.Type;
			styleSelectorPart.m_Value = t.Name;
			return styleSelectorPart;
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000ACCCC File Offset: 0x000AAECC
		public static StyleSelectorPart CreateType(string typeName)
		{
			StyleSelectorPart styleSelectorPart = null;
			styleSelectorPart.m_Type = StyleSelectorType.Type;
			styleSelectorPart.m_Value = typeName;
			return styleSelectorPart;
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x000ACCF8 File Offset: 0x000AAEF8
		public static StyleSelectorPart CreateWildCard()
		{
			StyleSelectorPart styleSelectorPart = null;
			styleSelectorPart.m_Type = StyleSelectorType.Wildcard;
			return styleSelectorPart;
		}

		// Token: 0x0400199A RID: 6554
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x0400199B RID: 6555
		private static readonly IntPtr NativeFieldInfoPtr_m_Type;

		// Token: 0x0400199C RID: 6556
		private static readonly IntPtr NativeFieldInfoPtr_tempData;

		// Token: 0x0400199D RID: 6557
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_String_0;

		// Token: 0x0400199E RID: 6558
		private static readonly IntPtr NativeMethodInfoPtr_get_type_Public_get_StyleSelectorType_0;

		// Token: 0x0400199F RID: 6559
		private static readonly IntPtr NativeMethodInfoPtr_set_type_Internal_set_Void_StyleSelectorType_0;

		// Token: 0x040019A0 RID: 6560
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040019A1 RID: 6561
		private static readonly IntPtr NativeMethodInfoPtr_CreateClass_Public_Static_StyleSelectorPart_String_0;

		// Token: 0x040019A2 RID: 6562
		private static readonly IntPtr NativeMethodInfoPtr_CreateId_Public_Static_StyleSelectorPart_String_0;

		// Token: 0x040019A3 RID: 6563
		private static readonly IntPtr NativeMethodInfoPtr_CreatePredicate_Public_Static_StyleSelectorPart_Object_0;
	}
}
