using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000286 RID: 646
	public sealed class DesignerCategoryAttribute : Attribute
	{
		// Token: 0x060026A6 RID: 9894 RVA: 0x000C0978 File Offset: 0x000BEB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606212, XrefRangeEnd = 606216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DesignerCategoryAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000C09C4 File Offset: 0x000BEBC4
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DesignerCategoryAttribute(string category)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(category);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x060026A8 RID: 9896 RVA: 0x000C0A28 File Offset: 0x000BEC28
		public unsafe string Category
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr_get_Category_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000C0A74 File Offset: 0x000BEC74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606216, XrefRangeEnd = 606219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000C0ADC File Offset: 0x000BECDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000C0B2C File Offset: 0x000BED2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606219, XrefRangeEnd = 606263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x060026AC RID: 9900 RVA: 0x000C0B7C File Offset: 0x000BED7C
		public unsafe override Object TypeId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606263, XrefRangeEnd = 606266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerCategoryAttribute.NativeMethodInfoPtr_get_TypeId_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x000C0BD4 File Offset: 0x000BEDD4
		// Note: this type is marked as 'beforefieldinit'.
		static DesignerCategoryAttribute()
		{
			Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "DesignerCategoryAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr);
			DesignerCategoryAttribute.NativeFieldInfoPtr_Component = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, "Component");
			DesignerCategoryAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, "Default");
			DesignerCategoryAttribute.NativeFieldInfoPtr_Form = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, "Form");
			DesignerCategoryAttribute.NativeFieldInfoPtr_Generic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, "Generic");
			DesignerCategoryAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, "<Category>k__BackingField");
			DesignerCategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667879);
			DesignerCategoryAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667880);
			DesignerCategoryAttribute.NativeMethodInfoPtr_get_Category_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667881);
			DesignerCategoryAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667882);
			DesignerCategoryAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667883);
			DesignerCategoryAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667884);
			DesignerCategoryAttribute.NativeMethodInfoPtr_get_TypeId_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerCategoryAttribute>.NativeClassPtr, 100667885);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x00003353 File Offset: 0x00001553
		public DesignerCategoryAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x060026AF RID: 9903 RVA: 0x000C0CF4 File Offset: 0x000BEEF4
		// (set) Token: 0x060026B0 RID: 9904 RVA: 0x000C0D1F File Offset: 0x000BEF1F
		public unsafe static DesignerCategoryAttribute Component
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Component, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerCategoryAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Component, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x000C0D34 File Offset: 0x000BEF34
		// (set) Token: 0x060026B2 RID: 9906 RVA: 0x000C0D5F File Offset: 0x000BEF5F
		public unsafe static DesignerCategoryAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerCategoryAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x000C0D74 File Offset: 0x000BEF74
		// (set) Token: 0x060026B4 RID: 9908 RVA: 0x000C0D9F File Offset: 0x000BEF9F
		public unsafe static DesignerCategoryAttribute Form
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Form, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerCategoryAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Form, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x000C0DB4 File Offset: 0x000BEFB4
		// (set) Token: 0x060026B6 RID: 9910 RVA: 0x000C0DDF File Offset: 0x000BEFDF
		public unsafe static DesignerCategoryAttribute Generic
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Generic, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerCategoryAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerCategoryAttribute.NativeFieldInfoPtr_Generic, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x000C0DF4 File Offset: 0x000BEFF4
		// (set) Token: 0x060026B8 RID: 9912 RVA: 0x000C0E1D File Offset: 0x000BF01D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerCategoryAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerCategoryAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001ECC RID: 7884
		private static readonly IntPtr NativeFieldInfoPtr_Component;

		// Token: 0x04001ECD RID: 7885
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04001ECE RID: 7886
		private static readonly IntPtr NativeFieldInfoPtr_Form;

		// Token: 0x04001ECF RID: 7887
		private static readonly IntPtr NativeFieldInfoPtr_Generic;

		// Token: 0x04001ED0 RID: 7888
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001ED1 RID: 7889
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001ED2 RID: 7890
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04001ED3 RID: 7891
		private static readonly IntPtr NativeMethodInfoPtr_get_Category_Public_get_String_0;

		// Token: 0x04001ED4 RID: 7892
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001ED5 RID: 7893
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001ED6 RID: 7894
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;

		// Token: 0x04001ED7 RID: 7895
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeId_Public_Virtual_get_Object_0;
	}
}
