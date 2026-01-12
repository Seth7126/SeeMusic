using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x02000298 RID: 664
	public class AttributeProviderAttribute : Attribute
	{
		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x000C3788 File Offset: 0x000C1988
		public unsafe string TypeName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeProviderAttribute.NativeMethodInfoPtr_get_TypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06002751 RID: 10065 RVA: 0x000C37D4 File Offset: 0x000C19D4
		public unsafe string PropertyName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AttributeProviderAttribute.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x000C3820 File Offset: 0x000C1A20
		// Note: this type is marked as 'beforefieldinit'.
		static AttributeProviderAttribute()
		{
			Il2CppClassPointerStore<AttributeProviderAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "AttributeProviderAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AttributeProviderAttribute>.NativeClassPtr);
			AttributeProviderAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeProviderAttribute>.NativeClassPtr, "<TypeName>k__BackingField");
			AttributeProviderAttribute.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AttributeProviderAttribute>.NativeClassPtr, "<PropertyName>k__BackingField");
			AttributeProviderAttribute.NativeMethodInfoPtr_get_TypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeProviderAttribute>.NativeClassPtr, 100667949);
			AttributeProviderAttribute.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AttributeProviderAttribute>.NativeClassPtr, 100667950);
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x00003353 File Offset: 0x00001553
		public AttributeProviderAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x000C38A0 File Offset: 0x000C1AA0
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x000C38C9 File Offset: 0x000C1AC9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeProviderAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeProviderAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06002756 RID: 10070 RVA: 0x000C38F0 File Offset: 0x000C1AF0
		// (set) Token: 0x06002757 RID: 10071 RVA: 0x000C3919 File Offset: 0x000C1B19
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeProviderAttribute.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AttributeProviderAttribute.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001F33 RID: 7987
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04001F34 RID: 7988
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04001F35 RID: 7989
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Public_get_String_0;

		// Token: 0x04001F36 RID: 7990
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyName_Public_get_String_0;
	}
}
