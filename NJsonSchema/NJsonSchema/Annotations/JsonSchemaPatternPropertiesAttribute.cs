using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.Annotations
{
	// Token: 0x0200008A RID: 138
	public class JsonSchemaPatternPropertiesAttribute : Attribute
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0001F5F0 File Offset: 0x0001D7F0
		public unsafe string RegularExpression
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaPatternPropertiesAttribute.NativeMethodInfoPtr_get_RegularExpression_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0001F63C File Offset: 0x0001D83C
		public unsafe Type Type
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaPatternPropertiesAttribute.NativeMethodInfoPtr_get_Type_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001F694 File Offset: 0x0001D894
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaPatternPropertiesAttribute()
		{
			Il2CppClassPointerStore<JsonSchemaPatternPropertiesAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Annotations", "JsonSchemaPatternPropertiesAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaPatternPropertiesAttribute>.NativeClassPtr);
			JsonSchemaPatternPropertiesAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaPatternPropertiesAttribute>.NativeClassPtr, "<RegularExpression>k__BackingField");
			JsonSchemaPatternPropertiesAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaPatternPropertiesAttribute>.NativeClassPtr, "<Type>k__BackingField");
			JsonSchemaPatternPropertiesAttribute.NativeMethodInfoPtr_get_RegularExpression_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaPatternPropertiesAttribute>.NativeClassPtr, 100663855);
			JsonSchemaPatternPropertiesAttribute.NativeMethodInfoPtr_get_Type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaPatternPropertiesAttribute>.NativeClassPtr, 100663856);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001C6E8 File Offset: 0x0001A8E8
		public JsonSchemaPatternPropertiesAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0001F714 File Offset: 0x0001D914
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x0001F73D File Offset: 0x0001D93D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaPatternPropertiesAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaPatternPropertiesAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0001F764 File Offset: 0x0001D964
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x0001F798 File Offset: 0x0001D998
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaPatternPropertiesAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaPatternPropertiesAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_get_RegularExpression_Public_get_String_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Type_0;
	}
}
