using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x020000B6 RID: 182
	public sealed class StylePropertyName : ValueType
	{
		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x000302CC File Offset: 0x0002E4CC
		public unsafe UnityEngine.UIElements.StyleSheets.StylePropertyId id
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_get_id_Internal_get_StylePropertyId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00030324 File Offset: 0x0002E524
		public unsafe string name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_get_name_Private_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00030374 File Offset: 0x0002E574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631259, XrefRangeEnd = 631266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityEngine.UIElements.StyleSheets.StylePropertyId StylePropertyIdFromString(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_StylePropertyIdFromString_Internal_Static_StylePropertyId_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x000303CC File Offset: 0x0002E5CC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 631275, RefRangeEnd = 631280, XrefRangeStart = 631266, XrefRangeEnd = 631275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyName(UnityEngine.UIElements.StyleSheets.StylePropertyId stylePropertyId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref stylePropertyId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr__ctor_Internal_Void_StylePropertyId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00030430 File Offset: 0x0002E630
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 631289, RefRangeEnd = 631293, XrefRangeStart = 631280, XrefRangeEnd = 631289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StylePropertyName(string name)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00030498 File Offset: 0x0002E698
		[CallerCount(0)]
		public unsafe static bool operator ==(StylePropertyName lhs, StylePropertyName rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StylePropertyName_StylePropertyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00030514 File Offset: 0x0002E714
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 631293, RefRangeEnd = 631295, XrefRangeStart = 631293, XrefRangeEnd = 631293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(StylePropertyName lhs, StylePropertyName rhs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_StylePropertyName_StylePropertyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00030590 File Offset: 0x0002E790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631295, XrefRangeEnd = 631296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator StylePropertyName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_op_Implicit_Public_Static_StylePropertyName_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StylePropertyName(intPtr);
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x000305E4 File Offset: 0x0002E7E4
		[CallerCount(217)]
		[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0003063C File Offset: 0x0002E83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631513, XrefRangeEnd = 631516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x000306A8 File Offset: 0x0002E8A8
		[CallerCount(0)]
		public unsafe bool Equals(StylePropertyName other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StylePropertyName_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0003071C File Offset: 0x0002E91C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 631516, RefRangeEnd = 631531, XrefRangeStart = 631516, XrefRangeEnd = 631516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StylePropertyName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0003076C File Offset: 0x0002E96C
		// Note: this type is marked as 'beforefieldinit'.
		static StylePropertyName()
		{
			Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StylePropertyName");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr);
			StylePropertyName.NativeFieldInfoPtr_field_Private_StylePropertyId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, "<id>k__BackingField");
			StylePropertyName.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, "<name>k__BackingField");
			StylePropertyName.NativeMethodInfoPtr_get_id_Internal_get_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664457);
			StylePropertyName.NativeMethodInfoPtr_get_name_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664458);
			StylePropertyName.NativeMethodInfoPtr_StylePropertyIdFromString_Internal_Static_StylePropertyId_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664459);
			StylePropertyName.NativeMethodInfoPtr__ctor_Internal_Void_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664460);
			StylePropertyName.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664461);
			StylePropertyName.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StylePropertyName_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664462);
			StylePropertyName.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_StylePropertyName_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664463);
			StylePropertyName.NativeMethodInfoPtr_op_Implicit_Public_Static_StylePropertyName_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664464);
			StylePropertyName.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664465);
			StylePropertyName.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664466);
			StylePropertyName.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664467);
			StylePropertyName.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr, 100664468);
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0000679C File Offset: 0x0000499C
		public StylePropertyName(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x000308B4 File Offset: 0x0002EAB4
		public StylePropertyName()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StylePropertyName>.NativeClassPtr))
		{
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600093D RID: 2365 RVA: 0x000308C8 File Offset: 0x0002EAC8
		// (set) Token: 0x0600093E RID: 2366 RVA: 0x000308F0 File Offset: 0x0002EAF0
		public unsafe UnityEngine.UIElements.StyleSheets.StylePropertyId field_Private_StylePropertyId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyName.NativeFieldInfoPtr_field_Private_StylePropertyId_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyName.NativeFieldInfoPtr_field_Private_StylePropertyId_0)) = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600093F RID: 2367 RVA: 0x00030914 File Offset: 0x0002EB14
		// (set) Token: 0x06000940 RID: 2368 RVA: 0x0003093D File Offset: 0x0002EB3D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyName.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StylePropertyName.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00030964 File Offset: 0x0002EB64
		public static bool IsNullOrEmpty(StylePropertyName propertyName)
		{
			return propertyName.id == UnityEngine.UIElements.StyleSheets.StylePropertyId.Unknown;
		}

		// Token: 0x040006BC RID: 1724
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_StylePropertyId_0;

		// Token: 0x040006BD RID: 1725
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040006BE RID: 1726
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Internal_get_StylePropertyId_0;

		// Token: 0x040006BF RID: 1727
		private static readonly IntPtr NativeMethodInfoPtr_get_name_Private_get_String_0;

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeMethodInfoPtr_StylePropertyIdFromString_Internal_Static_StylePropertyId_String_0;

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_StylePropertyId_0;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_StylePropertyName_StylePropertyName_0;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_StylePropertyName_StylePropertyName_0;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_StylePropertyName_String_0;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_StylePropertyName_0;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
