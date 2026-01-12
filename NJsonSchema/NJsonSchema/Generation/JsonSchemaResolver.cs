using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace NJsonSchema.Generation
{
	// Token: 0x02000073 RID: 115
	public class JsonSchemaResolver : JsonSchemaAppender
	{
		// Token: 0x06000601 RID: 1537 RVA: 0x0001A9F0 File Offset: 0x00018BF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080085, RefRangeEnd = 1080086, XrefRangeStart = 1080075, XrefRangeEnd = 1080085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchemaResolver(Object rootObject, JsonSchemaGeneratorSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaResolver.NativeMethodInfoPtr__ctor_Public_Void_Object_JsonSchemaGeneratorSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001AA6C File Offset: 0x00018C6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1080090, RefRangeEnd = 1080093, XrefRangeStart = 1080086, XrefRangeEnd = 1080090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSchema(Type type, bool isIntegerEnumeration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isIntegerEnumeration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaResolver.NativeMethodInfoPtr_HasSchema_Public_Boolean_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001AAE8 File Offset: 0x00018CE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080097, RefRangeEnd = 1080098, XrefRangeStart = 1080093, XrefRangeEnd = 1080097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema GetSchema(Type type, bool isIntegerEnumeration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isIntegerEnumeration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaResolver.NativeMethodInfoPtr_GetSchema_Public_JsonSchema_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001AB68 File Offset: 0x00018D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080098, XrefRangeEnd = 1080121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddSchema(Type type, bool isIntegerEnumeration, JsonSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isIntegerEnumeration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaResolver.NativeMethodInfoPtr_AddSchema_Public_Virtual_New_Void_Type_Boolean_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001ABF8 File Offset: 0x00018DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080121, XrefRangeEnd = 1080128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetTypeKey(Type type, bool isIntegerEnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isIntegerEnum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaResolver.NativeMethodInfoPtr_GetTypeKey_Protected_Virtual_New_String_Type_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001AC78 File Offset: 0x00018E78
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaResolver()
		{
			Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "JsonSchemaResolver");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr);
			JsonSchemaResolver.NativeFieldInfoPtr__mappings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, "_mappings");
			JsonSchemaResolver.NativeFieldInfoPtr__settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, "_settings");
			JsonSchemaResolver.NativeMethodInfoPtr__ctor_Public_Void_Object_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, 100663753);
			JsonSchemaResolver.NativeMethodInfoPtr_HasSchema_Public_Boolean_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, 100663754);
			JsonSchemaResolver.NativeMethodInfoPtr_GetSchema_Public_JsonSchema_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, 100663755);
			JsonSchemaResolver.NativeMethodInfoPtr_AddSchema_Public_Virtual_New_Void_Type_Boolean_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, 100663756);
			JsonSchemaResolver.NativeMethodInfoPtr_GetTypeKey_Protected_Virtual_New_String_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaResolver>.NativeClassPtr, 100663757);
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001AD34 File Offset: 0x00018F34
		public JsonSchemaResolver(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0001AD40 File Offset: 0x00018F40
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0001AD74 File Offset: 0x00018F74
		public unsafe Dictionary<string, JsonSchema> _mappings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaResolver.NativeFieldInfoPtr__mappings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaResolver.NativeFieldInfoPtr__mappings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001AD9C File Offset: 0x00018F9C
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0001ADD0 File Offset: 0x00018FD0
		public unsafe JsonSchemaGeneratorSettings _settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaResolver.NativeFieldInfoPtr__settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGeneratorSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaResolver.NativeFieldInfoPtr__settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeFieldInfoPtr__mappings;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeFieldInfoPtr__settings;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_JsonSchemaGeneratorSettings_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_HasSchema_Public_Boolean_Type_Boolean_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_GetSchema_Public_JsonSchema_Type_Boolean_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_AddSchema_Public_Virtual_New_Void_Type_Boolean_JsonSchema_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeKey_Protected_Virtual_New_String_Type_Boolean_0;
	}
}
