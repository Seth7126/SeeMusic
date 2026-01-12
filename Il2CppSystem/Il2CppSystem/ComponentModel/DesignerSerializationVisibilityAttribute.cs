using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000288 RID: 648
	public sealed class DesignerSerializationVisibilityAttribute : Attribute
	{
		// Token: 0x060026B9 RID: 9913 RVA: 0x000C0E44 File Offset: 0x000BF044
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DesignerSerializationVisibilityAttribute(DesignerSerializationVisibility visibility)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visibility;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr__ctor_Public_Void_DesignerSerializationVisibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x000C0EA4 File Offset: 0x000BF0A4
		public unsafe DesignerSerializationVisibility Visibility
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_get_Visibility_Public_get_DesignerSerializationVisibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026BB RID: 9915 RVA: 0x000C0EF4 File Offset: 0x000BF0F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606266, XrefRangeEnd = 606273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026BC RID: 9916 RVA: 0x000C0F5C File Offset: 0x000BF15C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x000C0FAC File Offset: 0x000BF1AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 606273, XrefRangeEnd = 606300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsDefaultAttribute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		// Note: this type is marked as 'beforefieldinit'.
		static DesignerSerializationVisibilityAttribute()
		{
			Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "DesignerSerializationVisibilityAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr);
			DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, "Content");
			DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Hidden = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, "Hidden");
			DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Visible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, "Visible");
			DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, "Default");
			DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_field_Private_DesignerSerializationVisibility_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, "<Visibility>k__BackingField");
			DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr__ctor_Public_Void_DesignerSerializationVisibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, 100667887);
			DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_get_Visibility_Public_get_DesignerSerializationVisibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, 100667888);
			DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, 100667889);
			DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, 100667890);
			DesignerSerializationVisibilityAttribute.NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DesignerSerializationVisibilityAttribute>.NativeClassPtr, 100667891);
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x00003353 File Offset: 0x00001553
		public DesignerSerializationVisibilityAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x060026C0 RID: 9920 RVA: 0x000C10F4 File Offset: 0x000BF2F4
		// (set) Token: 0x060026C1 RID: 9921 RVA: 0x000C111F File Offset: 0x000BF31F
		public unsafe static DesignerSerializationVisibilityAttribute Content
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Content, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerSerializationVisibilityAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Content, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x060026C2 RID: 9922 RVA: 0x000C1134 File Offset: 0x000BF334
		// (set) Token: 0x060026C3 RID: 9923 RVA: 0x000C115F File Offset: 0x000BF35F
		public unsafe static DesignerSerializationVisibilityAttribute Hidden
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Hidden, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerSerializationVisibilityAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Hidden, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x060026C4 RID: 9924 RVA: 0x000C1174 File Offset: 0x000BF374
		// (set) Token: 0x060026C5 RID: 9925 RVA: 0x000C119F File Offset: 0x000BF39F
		public unsafe static DesignerSerializationVisibilityAttribute Visible
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Visible, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerSerializationVisibilityAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Visible, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x000C11B4 File Offset: 0x000BF3B4
		// (set) Token: 0x060026C7 RID: 9927 RVA: 0x000C11DF File Offset: 0x000BF3DF
		public unsafe static DesignerSerializationVisibilityAttribute Default
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Default, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DesignerSerializationVisibilityAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x060026C8 RID: 9928 RVA: 0x000C11F4 File Offset: 0x000BF3F4
		// (set) Token: 0x060026C9 RID: 9929 RVA: 0x000C121C File Offset: 0x000BF41C
		public unsafe DesignerSerializationVisibility field_Private_DesignerSerializationVisibility_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_field_Private_DesignerSerializationVisibility_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DesignerSerializationVisibilityAttribute.NativeFieldInfoPtr_field_Private_DesignerSerializationVisibility_0)) = value;
			}
		}

		// Token: 0x04001EDC RID: 7900
		private static readonly IntPtr NativeFieldInfoPtr_Content;

		// Token: 0x04001EDD RID: 7901
		private static readonly IntPtr NativeFieldInfoPtr_Hidden;

		// Token: 0x04001EDE RID: 7902
		private static readonly IntPtr NativeFieldInfoPtr_Visible;

		// Token: 0x04001EDF RID: 7903
		private static readonly IntPtr NativeFieldInfoPtr_Default;

		// Token: 0x04001EE0 RID: 7904
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DesignerSerializationVisibility_0;

		// Token: 0x04001EE1 RID: 7905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DesignerSerializationVisibility_0;

		// Token: 0x04001EE2 RID: 7906
		private static readonly IntPtr NativeMethodInfoPtr_get_Visibility_Public_get_DesignerSerializationVisibility_0;

		// Token: 0x04001EE3 RID: 7907
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001EE4 RID: 7908
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001EE5 RID: 7909
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultAttribute_Public_Virtual_Boolean_0;
	}
}
