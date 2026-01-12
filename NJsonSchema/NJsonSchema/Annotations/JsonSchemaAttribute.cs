using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema.Annotations
{
	// Token: 0x02000088 RID: 136
	public class JsonSchemaAttribute : Attribute
	{
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0001F274 File Offset: 0x0001D474
		public unsafe string Name
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAttribute.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		public unsafe JsonObjectType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAttribute.NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0001F310 File Offset: 0x0001D510
		public unsafe string Format
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAttribute.NativeMethodInfoPtr_get_Format_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0001F35C File Offset: 0x0001D55C
		public unsafe Type ArrayItem
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaAttribute.NativeMethodInfoPtr_get_ArrayItem_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001F3B4 File Offset: 0x0001D5B4
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaAttribute()
		{
			Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Annotations", "JsonSchemaAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr);
			JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, "<Name>k__BackingField");
			JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_JsonObjectType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, "<Type>k__BackingField");
			JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, "<Format>k__BackingField");
			JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, "<ArrayItem>k__BackingField");
			JsonSchemaAttribute.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, 100663851);
			JsonSchemaAttribute.NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, 100663852);
			JsonSchemaAttribute.NativeMethodInfoPtr_get_Format_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, 100663853);
			JsonSchemaAttribute.NativeMethodInfoPtr_get_ArrayItem_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaAttribute>.NativeClassPtr, 100663854);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001C6E8 File Offset: 0x0001A8E8
		public JsonSchemaAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0001F484 File Offset: 0x0001D684
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x0001F4AD File Offset: 0x0001D6AD
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x0001F4D4 File Offset: 0x0001D6D4
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x0001F4FC File Offset: 0x0001D6FC
		public unsafe JsonObjectType field_Private_JsonObjectType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_JsonObjectType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_JsonObjectType_0)) = value;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x0001F520 File Offset: 0x0001D720
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x0001F549 File Offset: 0x0001D749
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0001F570 File Offset: 0x0001D770
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x0001F5A4 File Offset: 0x0001D7A4
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaAttribute.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonObjectType_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_JsonObjectType_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_get_Format_Public_get_String_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_get_ArrayItem_Public_get_Type_0;
	}
}
