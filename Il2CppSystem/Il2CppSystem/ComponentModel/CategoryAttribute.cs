using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002DF RID: 735
	public class CategoryAttribute : Attribute
	{
		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06002A30 RID: 10800 RVA: 0x000D31E4 File Offset: 0x000D13E4
		public unsafe static CategoryAttribute Default
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610499, XrefRangeEnd = 610514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CategoryAttribute.NativeMethodInfoPtr_get_Default_Public_Static_get_CategoryAttribute_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CategoryAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000D322C File Offset: 0x000D142C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610514, XrefRangeEnd = 610518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CategoryAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x000D3278 File Offset: 0x000D1478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610518, XrefRangeEnd = 610520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CategoryAttribute(string category)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(category);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x000D32DC File Offset: 0x000D14DC
		public unsafe string Category
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 610521, RefRangeEnd = 610523, XrefRangeStart = 610520, XrefRangeEnd = 610521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CategoryAttribute.NativeMethodInfoPtr_get_Category_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x000D3328 File Offset: 0x000D1528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610523, XrefRangeEnd = 610529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CategoryAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002A35 RID: 10805 RVA: 0x000D339C File Offset: 0x000D159C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610529, XrefRangeEnd = 610531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CategoryAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A36 RID: 10806 RVA: 0x000D33F8 File Offset: 0x000D15F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610531, XrefRangeEnd = 610552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetLocalizedString(string value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CategoryAttribute.NativeMethodInfoPtr_GetLocalizedString_Protected_Virtual_New_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x000D3468 File Offset: 0x000D1668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 610552, XrefRangeEnd = 610571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CategoryAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x000D34C4 File Offset: 0x000D16C4
		// Note: this type is marked as 'beforefieldinit'.
		static CategoryAttribute()
		{
			Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "CategoryAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr);
			CategoryAttribute.NativeFieldInfoPtr_defAttr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, "defAttr");
			CategoryAttribute.NativeFieldInfoPtr_localized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, "localized");
			CategoryAttribute.NativeFieldInfoPtr_categoryValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, "categoryValue");
			CategoryAttribute.NativeMethodInfoPtr_get_Default_Public_Static_get_CategoryAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668358);
			CategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668359);
			CategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668360);
			CategoryAttribute.NativeMethodInfoPtr_get_Category_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668361);
			CategoryAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668362);
			CategoryAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668363);
			CategoryAttribute.NativeMethodInfoPtr_GetLocalizedString_Protected_Virtual_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668364);
			CategoryAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CategoryAttribute>.NativeClassPtr, 100668365);
		}

		// Token: 0x06002A39 RID: 10809 RVA: 0x00003353 File Offset: 0x00001553
		public CategoryAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06002A3A RID: 10810 RVA: 0x000D35D0 File Offset: 0x000D17D0
		// (set) Token: 0x06002A3B RID: 10811 RVA: 0x000D35FB File Offset: 0x000D17FB
		public unsafe static CategoryAttribute defAttr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CategoryAttribute.NativeFieldInfoPtr_defAttr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CategoryAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CategoryAttribute.NativeFieldInfoPtr_defAttr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x000D3610 File Offset: 0x000D1810
		// (set) Token: 0x06002A3D RID: 10813 RVA: 0x000D3638 File Offset: 0x000D1838
		public unsafe bool localized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CategoryAttribute.NativeFieldInfoPtr_localized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CategoryAttribute.NativeFieldInfoPtr_localized)) = value;
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x000D365C File Offset: 0x000D185C
		// (set) Token: 0x06002A3F RID: 10815 RVA: 0x000D3685 File Offset: 0x000D1885
		public unsafe string categoryValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CategoryAttribute.NativeFieldInfoPtr_categoryValue);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CategoryAttribute.NativeFieldInfoPtr_categoryValue), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400212A RID: 8490
		private static readonly IntPtr NativeFieldInfoPtr_defAttr;

		// Token: 0x0400212B RID: 8491
		private static readonly IntPtr NativeFieldInfoPtr_localized;

		// Token: 0x0400212C RID: 8492
		private static readonly IntPtr NativeFieldInfoPtr_categoryValue;

		// Token: 0x0400212D RID: 8493
		private static readonly IntPtr NativeMethodInfoPtr_get_Default_Public_Static_get_CategoryAttribute_0;

		// Token: 0x0400212E RID: 8494
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400212F RID: 8495
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002130 RID: 8496
		private static readonly IntPtr NativeMethodInfoPtr_get_Category_Public_get_String_0;

		// Token: 0x04002131 RID: 8497
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002132 RID: 8498
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002133 RID: 8499
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalizedString_Protected_Virtual_New_String_String_0;

		// Token: 0x04002134 RID: 8500
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;
	}
}
