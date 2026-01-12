using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.Annotations
{
	// Token: 0x0200008B RID: 139
	public class JsonSchemaTypeAttribute : Attribute
	{
		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0001F7C0 File Offset: 0x0001D9C0
		public unsafe Type Type
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaTypeAttribute.NativeMethodInfoPtr_get_Type_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0001F818 File Offset: 0x0001DA18
		public unsafe Nullable<bool> IsNullableRaw
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaTypeAttribute.NativeMethodInfoPtr_get_IsNullableRaw_Public_get_Nullable_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<bool>(intPtr);
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0001F864 File Offset: 0x0001DA64
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaTypeAttribute()
		{
			Il2CppClassPointerStore<JsonSchemaTypeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Annotations", "JsonSchemaTypeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaTypeAttribute>.NativeClassPtr);
			JsonSchemaTypeAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaTypeAttribute>.NativeClassPtr, "<Type>k__BackingField");
			JsonSchemaTypeAttribute.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaTypeAttribute>.NativeClassPtr, "<IsNullableRaw>k__BackingField");
			JsonSchemaTypeAttribute.NativeMethodInfoPtr_get_Type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaTypeAttribute>.NativeClassPtr, 100663857);
			JsonSchemaTypeAttribute.NativeMethodInfoPtr_get_IsNullableRaw_Public_get_Nullable_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaTypeAttribute>.NativeClassPtr, 100663858);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001C6E8 File Offset: 0x0001A8E8
		public JsonSchemaTypeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x0001F8E4 File Offset: 0x0001DAE4
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x0001F918 File Offset: 0x0001DB18
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaTypeAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaTypeAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x0001F940 File Offset: 0x0001DB40
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x0001F972 File Offset: 0x0001DB72
		public Nullable<bool> field_Private_Nullable_1_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaTypeAttribute.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaTypeAttribute.NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullable_1_Boolean_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Type_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullableRaw_Public_get_Nullable_1_Boolean_0;
	}
}
