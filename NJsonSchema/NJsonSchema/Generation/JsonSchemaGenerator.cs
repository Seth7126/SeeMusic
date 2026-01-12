using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Namotion.Reflection;
using Newtonsoft.Json.Serialization;
using NJsonSchema.Annotations;
using NJsonSchema.Generation.TypeMappers;

namespace NJsonSchema.Generation
{
	// Token: 0x0200004F RID: 79
	public class JsonSchemaGenerator : Object
	{
		// Token: 0x0600037D RID: 893 RVA: 0x00011364 File Offset: 0x0000F564
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchemaGenerator(JsonSchemaGeneratorSettings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr__ctor_Public_Void_JsonSchemaGeneratorSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000113C8 File Offset: 0x0000F5C8
		public unsafe JsonSchemaGeneratorSettings Settings
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_get_Settings_Public_get_JsonSchemaGeneratorSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchemaGeneratorSettings>(intPtr3) : null;
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00011420 File Offset: 0x0000F620
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1075296, RefRangeEnd = 1075297, XrefRangeStart = 1075281, XrefRangeEnd = 1075296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema Generate(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_JsonSchema_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00011490 File Offset: 0x0000F690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075297, XrefRangeEnd = 1075300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema Generate(Type type, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_JsonSchema_Type_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00011518 File Offset: 0x0000F718
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1075304, RefRangeEnd = 1075306, XrefRangeStart = 1075300, XrefRangeEnd = 1075304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TSchemaType Generate<TSchemaType>(Type type, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_Generate_Public_TSchemaType_Type_JsonSchemaResolver_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSchemaType>(intPtr, false, true);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00011594 File Offset: 0x0000F794
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1075309, RefRangeEnd = 1075311, XrefRangeStart = 1075306, XrefRangeEnd = 1075309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema Generate(ContextualType contextualType, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_JsonSchema_ContextualType_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0001161C File Offset: 0x0000F81C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1075312, RefRangeEnd = 1075314, XrefRangeStart = 1075311, XrefRangeEnd = 1075312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TSchemaType Generate<TSchemaType>(ContextualType contextualType, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_Generate_Public_TSchemaType_ContextualType_JsonSchemaResolver_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSchemaType>(intPtr, false, true);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00011698 File Offset: 0x0000F898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075314, XrefRangeEnd = 1075344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Generate<TSchemaType>(TSchemaType schema, ContextualType contextualType, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.MethodInfoStoreGeneric_Generate_Public_Virtual_New_Void_TSchemaType_ContextualType_JsonSchemaResolver_0<TSchemaType>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001176C File Offset: 0x0000F96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075344, XrefRangeEnd = 1075345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TSchemaType GenerateWithReference<TSchemaType>(ContextualType contextualType, JsonSchemaResolver schemaResolver, Action<TSchemaType, JsonSchema> transformation = null) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transformation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateWithReference_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSchemaType>(intPtr, false, true);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00011800 File Offset: 0x0000FA00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075345, XrefRangeEnd = 1075349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TSchemaType GenerateWithReferenceAndNullability<TSchemaType>(ContextualType contextualType, JsonSchemaResolver schemaResolver, Action<TSchemaType, JsonSchema> transformation = null) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transformation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateWithReferenceAndNullability_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSchemaType>(intPtr, false, true);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00011894 File Offset: 0x0000FA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075349, XrefRangeEnd = 1075395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TSchemaType GenerateWithReferenceAndNullability<TSchemaType>(ContextualType contextualType, bool isNullable, JsonSchemaResolver schemaResolver, Action<TSchemaType, JsonSchema> transformation = null) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNullable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(transformation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateWithReferenceAndNullability_Public_Virtual_New_TSchemaType_ContextualType_Boolean_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0<TSchemaType>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSchemaType>(intPtr, false, true);
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00011948 File Offset: 0x0000FB48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075395, XrefRangeEnd = 1075402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetPropertyName(JsonProperty jsonProperty, ContextualAccessorInfo accessorInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonProperty);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_GetPropertyName_Public_Virtual_New_String_JsonProperty_ContextualAccessorInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000119D0 File Offset: 0x0000FBD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075402, XrefRangeEnd = 1076443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ApplyDataAnnotations(JsonSchema schema, JsonTypeDescription typeDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDescription);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_ApplyDataAnnotations_Public_Virtual_New_Void_JsonSchema_JsonTypeDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00011A4C File Offset: 0x0000FC4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076443, XrefRangeEnd = 1076456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object ConvertDefaultValue(ContextualType type, Object defaultValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_ConvertDefaultValue_Public_Virtual_New_Object_ContextualType_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00011ADC File Offset: 0x0000FCDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076456, XrefRangeEnd = 1076465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GenerateExample(ContextualType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_GenerateExample_Public_Virtual_New_Object_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00011B54 File Offset: 0x0000FD54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076465, XrefRangeEnd = 1076474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GenerateExample(ContextualAccessorInfo accessorInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_GenerateExample_Public_Virtual_New_Object_ContextualAccessorInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00011BCC File Offset: 0x0000FDCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1076483, RefRangeEnd = 1076485, XrefRangeStart = 1076474, XrefRangeEnd = 1076483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GenerateExample(string xmlDocs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(xmlDocs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateExample_Private_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00011C3C File Offset: 0x0000FE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076485, XrefRangeEnd = 1076617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GenerateObject(JsonSchema schema, JsonTypeDescription typeDescription, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDescription);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_GenerateObject_Protected_Virtual_New_Void_JsonSchema_JsonTypeDescription_JsonSchemaResolver_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00011CD0 File Offset: 0x0000FED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076617, XrefRangeEnd = 1076629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStringArray GetTypeProperties(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_GetTypeProperties_Protected_Virtual_New_Il2CppStringArray_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00011D48 File Offset: 0x0000FF48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076629, XrefRangeEnd = 1076996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GenerateArray<TSchemaType>(TSchemaType schema, JsonTypeDescription typeDescription, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDescription);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateArray_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0<TSchemaType>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00011E1C File Offset: 0x0001001C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1076996, XrefRangeEnd = 1077391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GenerateDictionary<TSchemaType>(TSchemaType schema, JsonTypeDescription typeDescription, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDescription);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateDictionary_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0<TSchemaType>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00011EF0 File Offset: 0x000100F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1077391, XrefRangeEnd = 1077681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GenerateEnum(JsonSchema schema, JsonTypeDescription typeDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDescription);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_GenerateEnum_Protected_Virtual_New_Void_JsonSchema_JsonTypeDescription_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00011F6C File Offset: 0x0001016C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1077697, RefRangeEnd = 1077699, XrefRangeStart = 1077681, XrefRangeEnd = 1077697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TSchema GenerateDictionaryValueSchema<TSchema>(JsonSchemaResolver schemaResolver, ContextualType valueType) where TSchema : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(valueType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateDictionaryValueSchema_Private_TSchema_JsonSchemaResolver_ContextualType_0<TSchema>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TSchema>(intPtr, false, true);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00011FE8 File Offset: 0x000101E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1077723, RefRangeEnd = 1077725, XrefRangeStart = 1077699, XrefRangeEnd = 1077723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyAdditionalProperties<TSchemaType>(TSchemaType schema, Type type, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_ApplyAdditionalProperties_Private_Void_TSchemaType_Type_JsonSchemaResolver_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000120B0 File Offset: 0x000102B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1077880, RefRangeEnd = 1077882, XrefRangeStart = 1077725, XrefRangeEnd = 1077880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySchemaProcessors(JsonSchema schema, ContextualType contextualType, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_ApplySchemaProcessors_Private_Void_JsonSchema_ContextualType_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001213C File Offset: 0x0001033C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1077882, XrefRangeEnd = 1077917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryHandleSpecialTypes<TSchemaType>(TSchemaType schema, ContextualType contextualType, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_TryHandleSpecialTypes_Private_Boolean_TSchemaType_ContextualType_JsonSchemaResolver_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00012214 File Offset: 0x00010414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1077917, XrefRangeEnd = 1077929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateEnum<TSchemaType>(TSchemaType schema, JsonTypeDescription typeDescription, JsonSchemaResolver schemaResolver) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeDescription);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_GenerateEnum_Private_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x000122DC File Offset: 0x000104DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1078108, RefRangeEnd = 1078110, XrefRangeStart = 1077929, XrefRangeEnd = 1078108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateProperties(Type type, JsonSchema schema, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateProperties_Private_Void_Type_JsonSchema_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00012368 File Offset: 0x00010568
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1078115, RefRangeEnd = 1078116, XrefRangeStart = 1078110, XrefRangeEnd = 1078115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAbstractProperty(ContextualMemberInfo memberInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_IsAbstractProperty_Private_Boolean_ContextualMemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x000123D0 File Offset: 0x000105D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1078401, RefRangeEnd = 1078402, XrefRangeStart = 1078116, XrefRangeEnd = 1078401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateKnownTypes(Type type, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateKnownTypes_Private_Void_Type_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00012444 File Offset: 0x00010644
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1078413, RefRangeEnd = 1078415, XrefRangeStart = 1078402, XrefRangeEnd = 1078413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddKnownType(Type type, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_AddKnownType_Private_Void_Type_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x000124B8 File Offset: 0x000106B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1078475, RefRangeEnd = 1078476, XrefRangeStart = 1078415, XrefRangeEnd = 1078475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSchema GenerateInheritance(ContextualType type, JsonSchema schema, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateInheritance_Private_JsonSchema_ContextualType_JsonSchema_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr3) : null;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00012558 File Offset: 0x00010758
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1078484, RefRangeEnd = 1078485, XrefRangeStart = 1078476, XrefRangeEnd = 1078484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateInheritanceDiscriminator(Type type, JsonSchema schema, JsonSchema typeSchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateInheritanceDiscriminator_Private_Void_Type_JsonSchema_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x000125E4 File Offset: 0x000107E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1078898, RefRangeEnd = 1078899, XrefRangeStart = 1078485, XrefRangeEnd = 1078898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object TryGetInheritanceDiscriminatorConverter(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_TryGetInheritanceDiscriminatorConverter_Private_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00012654 File Offset: 0x00010854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1078899, XrefRangeEnd = 1078959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string TryGetInheritanceDiscriminatorName(Object jsonInheritanceConverter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonInheritanceConverter);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_TryGetInheritanceDiscriminatorName_Private_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x000126B8 File Offset: 0x000108B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1079149, RefRangeEnd = 1079151, XrefRangeStart = 1078959, XrefRangeEnd = 1079149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadPropertyOrField(JsonProperty jsonProperty, ContextualAccessorInfo accessorInfo, Type parentType, JsonSchema parentSchema, JsonSchemaResolver schemaResolver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonProperty);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentSchema);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schemaResolver);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_LoadPropertyOrField_Private_Void_JsonProperty_ContextualAccessorInfo_Type_JsonSchema_JsonSchemaResolver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00012774 File Offset: 0x00010974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079151, XrefRangeEnd = 1079239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPropertyIgnored(ContextualAccessorInfo accessorInfo, Type parentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonSchemaGenerator.NativeMethodInfoPtr_IsPropertyIgnored_Protected_Virtual_New_Boolean_ContextualAccessorInfo_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00012800 File Offset: 0x00010A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079239, XrefRangeEnd = 1079245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPropertyIgnoredBySettings(ContextualAccessorInfo accessorInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_IsPropertyIgnoredBySettings_Private_Boolean_ContextualAccessorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00012868 File Offset: 0x00010A68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1079252, RefRangeEnd = 1079254, XrefRangeStart = 1079245, XrefRangeEnd = 1079252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetDataMemberAttribute(ContextualAccessorInfo accessorInfo, Type parentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_GetDataMemberAttribute_Private_Object_ContextualAccessorInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x000128F0 File Offset: 0x00010AF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1079264, RefRangeEnd = 1079266, XrefRangeStart = 1079254, XrefRangeEnd = 1079264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasDataContractAttribute(Type parentType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_HasDataContractAttribute_Private_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00012958 File Offset: 0x00010B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1079795, RefRangeEnd = 1079796, XrefRangeStart = 1079266, XrefRangeEnd = 1079795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyRangeAttribute(JsonSchema schema, IEnumerable<Attribute> parentAttributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(schema);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_ApplyRangeAttribute_Private_Void_JsonSchema_IEnumerable_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000129CC File Offset: 0x00010BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1079796, XrefRangeEnd = 1079841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyTypeExtensionDataAttributes<TSchemaType>(TSchemaType schema, ContextualType contextualType) where TSchemaType : JsonSchema, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TSchemaType).IsValueType)
				{
					TSchemaType tschemaType = schema;
					intPtr = ((tschemaType is string) ? IL2CPP.ManagedStringToIl2Cpp(tschemaType as string) : IL2CPP.Il2CppObjectBaseToPtr(tschemaType as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref schema;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contextualType);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.MethodInfoStoreGeneric_ApplyTypeExtensionDataAttributes_Private_Void_TSchemaType_ContextualType_0<TSchemaType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00012A7C File Offset: 0x00010C7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1079883, RefRangeEnd = 1079884, XrefRangeStart = 1079841, XrefRangeEnd = 1079883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyExtensionDataAttributes(ContextualAccessorInfo accessorInfo, JsonSchemaProperty propertySchema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(accessorInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertySchema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.NativeMethodInfoPtr_ApplyPropertyExtensionDataAttributes_Private_Void_ContextualAccessorInfo_JsonSchemaProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00012AF0 File Offset: 0x00010CF0
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaGenerator()
		{
			Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Generation", "JsonSchemaGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr);
			JsonSchemaGenerator.NativeFieldInfoPtr_DataTypeFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "DataTypeFormats");
			JsonSchemaGenerator.NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<Settings>k__BackingField");
			JsonSchemaGenerator.NativeMethodInfoPtr__ctor_Public_Void_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663626);
			JsonSchemaGenerator.NativeMethodInfoPtr_get_Settings_Public_get_JsonSchemaGeneratorSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663627);
			JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_JsonSchema_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663628);
			JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_JsonSchema_Type_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663629);
			JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_TSchemaType_Type_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663630);
			JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_JsonSchema_ContextualType_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663631);
			JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_TSchemaType_ContextualType_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663632);
			JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_Virtual_New_Void_TSchemaType_ContextualType_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663633);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateWithReference_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663634);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateWithReferenceAndNullability_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663635);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateWithReferenceAndNullability_Public_Virtual_New_TSchemaType_ContextualType_Boolean_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663636);
			JsonSchemaGenerator.NativeMethodInfoPtr_GetPropertyName_Public_Virtual_New_String_JsonProperty_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663637);
			JsonSchemaGenerator.NativeMethodInfoPtr_ApplyDataAnnotations_Public_Virtual_New_Void_JsonSchema_JsonTypeDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663638);
			JsonSchemaGenerator.NativeMethodInfoPtr_ConvertDefaultValue_Public_Virtual_New_Object_ContextualType_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663639);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateExample_Public_Virtual_New_Object_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663640);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateExample_Public_Virtual_New_Object_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663641);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateExample_Private_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663642);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateObject_Protected_Virtual_New_Void_JsonSchema_JsonTypeDescription_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663643);
			JsonSchemaGenerator.NativeMethodInfoPtr_GetTypeProperties_Protected_Virtual_New_Il2CppStringArray_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663644);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateArray_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663645);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateDictionary_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663646);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateEnum_Protected_Virtual_New_Void_JsonSchema_JsonTypeDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663647);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateDictionaryValueSchema_Private_TSchema_JsonSchemaResolver_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663648);
			JsonSchemaGenerator.NativeMethodInfoPtr_ApplyAdditionalProperties_Private_Void_TSchemaType_Type_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663649);
			JsonSchemaGenerator.NativeMethodInfoPtr_ApplySchemaProcessors_Private_Void_JsonSchema_ContextualType_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663650);
			JsonSchemaGenerator.NativeMethodInfoPtr_TryHandleSpecialTypes_Private_Boolean_TSchemaType_ContextualType_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663651);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateEnum_Private_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663652);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateProperties_Private_Void_Type_JsonSchema_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663653);
			JsonSchemaGenerator.NativeMethodInfoPtr_IsAbstractProperty_Private_Boolean_ContextualMemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663654);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateKnownTypes_Private_Void_Type_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663655);
			JsonSchemaGenerator.NativeMethodInfoPtr_AddKnownType_Private_Void_Type_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663656);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateInheritance_Private_JsonSchema_ContextualType_JsonSchema_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663657);
			JsonSchemaGenerator.NativeMethodInfoPtr_GenerateInheritanceDiscriminator_Private_Void_Type_JsonSchema_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663658);
			JsonSchemaGenerator.NativeMethodInfoPtr_TryGetInheritanceDiscriminatorConverter_Private_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663659);
			JsonSchemaGenerator.NativeMethodInfoPtr_TryGetInheritanceDiscriminatorName_Private_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663660);
			JsonSchemaGenerator.NativeMethodInfoPtr_LoadPropertyOrField_Private_Void_JsonProperty_ContextualAccessorInfo_Type_JsonSchema_JsonSchemaResolver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663661);
			JsonSchemaGenerator.NativeMethodInfoPtr_IsPropertyIgnored_Protected_Virtual_New_Boolean_ContextualAccessorInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663662);
			JsonSchemaGenerator.NativeMethodInfoPtr_IsPropertyIgnoredBySettings_Private_Boolean_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663663);
			JsonSchemaGenerator.NativeMethodInfoPtr_GetDataMemberAttribute_Private_Object_ContextualAccessorInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663664);
			JsonSchemaGenerator.NativeMethodInfoPtr_HasDataContractAttribute_Private_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663665);
			JsonSchemaGenerator.NativeMethodInfoPtr_ApplyRangeAttribute_Private_Void_JsonSchema_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663666);
			JsonSchemaGenerator.NativeMethodInfoPtr_ApplyTypeExtensionDataAttributes_Private_Void_TSchemaType_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663667);
			JsonSchemaGenerator.NativeMethodInfoPtr_ApplyPropertyExtensionDataAttributes_Private_Void_ContextualAccessorInfo_JsonSchemaProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, 100663668);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00002344 File Offset: 0x00000544
		public JsonSchemaGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00012EA4 File Offset: 0x000110A4
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00012ECF File Offset: 0x000110CF
		public unsafe static Dictionary<string, string> DataTypeFormats
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.NativeFieldInfoPtr_DataTypeFormats, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.NativeFieldInfoPtr_DataTypeFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00012EE4 File Offset: 0x000110E4
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00012F18 File Offset: 0x00011118
		public unsafe JsonSchemaGeneratorSettings field_Private_JsonSchemaGeneratorSettings_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGeneratorSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000236 RID: 566
		private static readonly IntPtr NativeFieldInfoPtr_DataTypeFormats;

		// Token: 0x04000237 RID: 567
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_JsonSchemaGeneratorSettings_0;

		// Token: 0x04000238 RID: 568
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_JsonSchemaGeneratorSettings_0;

		// Token: 0x04000239 RID: 569
		private static readonly IntPtr NativeMethodInfoPtr_get_Settings_Public_get_JsonSchemaGeneratorSettings_0;

		// Token: 0x0400023A RID: 570
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_JsonSchema_Type_0;

		// Token: 0x0400023B RID: 571
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_JsonSchema_Type_JsonSchemaResolver_0;

		// Token: 0x0400023C RID: 572
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_TSchemaType_Type_JsonSchemaResolver_0;

		// Token: 0x0400023D RID: 573
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_JsonSchema_ContextualType_JsonSchemaResolver_0;

		// Token: 0x0400023E RID: 574
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_TSchemaType_ContextualType_JsonSchemaResolver_0;

		// Token: 0x0400023F RID: 575
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Virtual_New_Void_TSchemaType_ContextualType_JsonSchemaResolver_0;

		// Token: 0x04000240 RID: 576
		private static readonly IntPtr NativeMethodInfoPtr_GenerateWithReference_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0;

		// Token: 0x04000241 RID: 577
		private static readonly IntPtr NativeMethodInfoPtr_GenerateWithReferenceAndNullability_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0;

		// Token: 0x04000242 RID: 578
		private static readonly IntPtr NativeMethodInfoPtr_GenerateWithReferenceAndNullability_Public_Virtual_New_TSchemaType_ContextualType_Boolean_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0;

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyName_Public_Virtual_New_String_JsonProperty_ContextualAccessorInfo_0;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDataAnnotations_Public_Virtual_New_Void_JsonSchema_JsonTypeDescription_0;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeMethodInfoPtr_ConvertDefaultValue_Public_Virtual_New_Object_ContextualType_Object_0;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeMethodInfoPtr_GenerateExample_Public_Virtual_New_Object_ContextualType_0;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeMethodInfoPtr_GenerateExample_Public_Virtual_New_Object_ContextualAccessorInfo_0;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_GenerateExample_Private_Object_String_0;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeMethodInfoPtr_GenerateObject_Protected_Virtual_New_Void_JsonSchema_JsonTypeDescription_JsonSchemaResolver_0;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeProperties_Protected_Virtual_New_Il2CppStringArray_Type_0;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeMethodInfoPtr_GenerateArray_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeMethodInfoPtr_GenerateDictionary_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeMethodInfoPtr_GenerateEnum_Protected_Virtual_New_Void_JsonSchema_JsonTypeDescription_0;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeMethodInfoPtr_GenerateDictionaryValueSchema_Private_TSchema_JsonSchemaResolver_ContextualType_0;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeMethodInfoPtr_ApplyAdditionalProperties_Private_Void_TSchemaType_Type_JsonSchemaResolver_0;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeMethodInfoPtr_ApplySchemaProcessors_Private_Void_JsonSchema_ContextualType_JsonSchemaResolver_0;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeMethodInfoPtr_TryHandleSpecialTypes_Private_Boolean_TSchemaType_ContextualType_JsonSchemaResolver_0;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeMethodInfoPtr_GenerateEnum_Private_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_GenerateProperties_Private_Void_Type_JsonSchema_JsonSchemaResolver_0;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeMethodInfoPtr_IsAbstractProperty_Private_Boolean_ContextualMemberInfo_0;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr_GenerateKnownTypes_Private_Void_Type_JsonSchemaResolver_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_AddKnownType_Private_Void_Type_JsonSchemaResolver_0;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr_GenerateInheritance_Private_JsonSchema_ContextualType_JsonSchema_JsonSchemaResolver_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_GenerateInheritanceDiscriminator_Private_Void_Type_JsonSchema_JsonSchema_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInheritanceDiscriminatorConverter_Private_Object_Type_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInheritanceDiscriminatorName_Private_String_Object_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_LoadPropertyOrField_Private_Void_JsonProperty_ContextualAccessorInfo_Type_JsonSchema_JsonSchemaResolver_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_IsPropertyIgnored_Protected_Virtual_New_Boolean_ContextualAccessorInfo_Type_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_IsPropertyIgnoredBySettings_Private_Boolean_ContextualAccessorInfo_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_GetDataMemberAttribute_Private_Object_ContextualAccessorInfo_Type_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_HasDataContractAttribute_Private_Boolean_Type_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_ApplyRangeAttribute_Private_Void_JsonSchema_IEnumerable_1_Attribute_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTypeExtensionDataAttributes_Private_Void_TSchemaType_ContextualType_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyExtensionDataAttributes_Private_Void_ContextualAccessorInfo_JsonSchemaProperty_0;

		// Token: 0x02000050 RID: 80
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique : Object
		{
			// Token: 0x060003AE RID: 942 RVA: 0x00012F40 File Offset: 0x00011140
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003AF RID: 943 RVA: 0x00012F8C File Offset: 0x0001118C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074936, XrefRangeEnd = 1074940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GenerateProperties_b__31_0(FieldInfo f)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(f);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__GenerateProperties_b__31_0_Internal_Boolean_FieldInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B0 RID: 944 RVA: 0x00012FF4 File Offset: 0x000111F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074940, XrefRangeEnd = 1074946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GenerateProperties_b__31_1(PropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__GenerateProperties_b__31_1_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003B1 RID: 945 RVA: 0x0001305C File Offset: 0x0001125C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074946, XrefRangeEnd = 1074950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContextualAccessorInfo _GenerateProperties_b__31_2(MemberInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__GenerateProperties_b__31_2_Internal_ContextualAccessorInfo_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualAccessorInfo>(intPtr3) : null;
				}
			}

			// Token: 0x060003B2 RID: 946 RVA: 0x000130CC File Offset: 0x000112CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074950, XrefRangeEnd = 1074954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ApplyPropertyExtensionDataAttributes_b__46_0(IJsonSchemaExtensionDataAttribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__ApplyPropertyExtensionDataAttributes_b__46_0_Internal_String_IJsonSchemaExtensionDataAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x00013130 File Offset: 0x00011330
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074954, XrefRangeEnd = 1074958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _ApplyPropertyExtensionDataAttributes_b__46_1(IJsonSchemaExtensionDataAttribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__ApplyPropertyExtensionDataAttributes_b__46_1_Internal_Object_IJsonSchemaExtensionDataAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060003B4 RID: 948 RVA: 0x000131A0 File Offset: 0x000113A0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, "<>9");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, "<>9__31_0");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, "<>9__31_1");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, "<>9__31_2");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__46_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, "<>9__46_0");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__46_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, "<>9__46_1");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, 100663671);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__GenerateProperties_b__31_0_Internal_Boolean_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, 100663672);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__GenerateProperties_b__31_1_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, 100663673);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__GenerateProperties_b__31_2_Internal_ContextualAccessorInfo_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, 100663674);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__ApplyPropertyExtensionDataAttributes_b__46_0_Internal_String_IJsonSchemaExtensionDataAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, 100663675);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeMethodInfoPtr__ApplyPropertyExtensionDataAttributes_b__46_1_Internal_Object_IJsonSchemaExtensionDataAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>.NativeClassPtr, 100663676);
			}

			// Token: 0x060003B5 RID: 949 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700013D RID: 317
			// (get) Token: 0x060003B6 RID: 950 RVA: 0x000132BC File Offset: 0x000114BC
			// (set) Token: 0x060003B7 RID: 951 RVA: 0x000132E7 File Offset: 0x000114E7
			public unsafe static JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013E RID: 318
			// (get) Token: 0x060003B8 RID: 952 RVA: 0x000132FC File Offset: 0x000114FC
			// (set) Token: 0x060003B9 RID: 953 RVA: 0x00013327 File Offset: 0x00011527
			public unsafe static Func<FieldInfo, bool> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<FieldInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013F RID: 319
			// (get) Token: 0x060003BA RID: 954 RVA: 0x0001333C File Offset: 0x0001153C
			// (set) Token: 0x060003BB RID: 955 RVA: 0x00013367 File Offset: 0x00011567
			public unsafe static Func<PropertyInfo, bool> __9__31_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PropertyInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000140 RID: 320
			// (get) Token: 0x060003BC RID: 956 RVA: 0x0001337C File Offset: 0x0001157C
			// (set) Token: 0x060003BD RID: 957 RVA: 0x000133A7 File Offset: 0x000115A7
			public unsafe static Func<MemberInfo, ContextualAccessorInfo> __9__31_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MemberInfo, ContextualAccessorInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__31_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000141 RID: 321
			// (get) Token: 0x060003BE RID: 958 RVA: 0x000133BC File Offset: 0x000115BC
			// (set) Token: 0x060003BF RID: 959 RVA: 0x000133E7 File Offset: 0x000115E7
			public unsafe static Func<IJsonSchemaExtensionDataAttribute, string> __9__46_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__46_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IJsonSchemaExtensionDataAttribute, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__46_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000142 RID: 322
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x000133FC File Offset: 0x000115FC
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x00013427 File Offset: 0x00011627
			public unsafe static Func<IJsonSchemaExtensionDataAttribute, Object> __9__46_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__46_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IJsonSchemaExtensionDataAttribute, Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedObFu2FiBoPrFu2MeBoUnique.NativeFieldInfoPtr___9__46_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000263 RID: 611
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000264 RID: 612
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x04000265 RID: 613
			private static readonly IntPtr NativeFieldInfoPtr___9__31_1;

			// Token: 0x04000266 RID: 614
			private static readonly IntPtr NativeFieldInfoPtr___9__31_2;

			// Token: 0x04000267 RID: 615
			private static readonly IntPtr NativeFieldInfoPtr___9__46_0;

			// Token: 0x04000268 RID: 616
			private static readonly IntPtr NativeFieldInfoPtr___9__46_1;

			// Token: 0x04000269 RID: 617
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400026A RID: 618
			private static readonly IntPtr NativeMethodInfoPtr__GenerateProperties_b__31_0_Internal_Boolean_FieldInfo_0;

			// Token: 0x0400026B RID: 619
			private static readonly IntPtr NativeMethodInfoPtr__GenerateProperties_b__31_1_Internal_Boolean_PropertyInfo_0;

			// Token: 0x0400026C RID: 620
			private static readonly IntPtr NativeMethodInfoPtr__GenerateProperties_b__31_2_Internal_ContextualAccessorInfo_MemberInfo_0;

			// Token: 0x0400026D RID: 621
			private static readonly IntPtr NativeMethodInfoPtr__ApplyPropertyExtensionDataAttributes_b__46_0_Internal_String_IJsonSchemaExtensionDataAttribute_0;

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeMethodInfoPtr__ApplyPropertyExtensionDataAttributes_b__46_1_Internal_Object_IJsonSchemaExtensionDataAttribute_0;
		}

		// Token: 0x02000051 RID: 81
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__27`1")]
		[Serializable]
		public sealed class __c__27<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x060003C2 RID: 962 RVA: 0x0001343C File Offset: 0x0001163C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__27()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__27<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003C3 RID: 963 RVA: 0x00013488 File Offset: 0x00011688
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074958, XrefRangeEnd = 1074976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ApplyAdditionalProperties_b__27_0(ContextualPropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__27<TSchemaType>.NativeMethodInfoPtr__ApplyAdditionalProperties_b__27_0_Internal_Boolean_ContextualPropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003C4 RID: 964 RVA: 0x000134F0 File Offset: 0x000116F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1074976, XrefRangeEnd = 1075006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ApplyAdditionalProperties_b__27_1(Attribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__27<TSchemaType>.NativeMethodInfoPtr__ApplyAdditionalProperties_b__27_1_Internal_Boolean_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003C5 RID: 965 RVA: 0x00013558 File Offset: 0x00011758
			// Note: this type is marked as 'beforefieldinit'.
			static __c__27()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__27`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr, "<>9");
				JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr, "<>9__27_1");
				JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr, "<>9__27_0");
				JsonSchemaGenerator.__c__27<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr, 100663678);
				JsonSchemaGenerator.__c__27<TSchemaType>.NativeMethodInfoPtr__ApplyAdditionalProperties_b__27_0_Internal_Boolean_ContextualPropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr, 100663679);
				JsonSchemaGenerator.__c__27<TSchemaType>.NativeMethodInfoPtr__ApplyAdditionalProperties_b__27_1_Internal_Boolean_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__27<TSchemaType>>.NativeClassPtr, 100663680);
			}

			// Token: 0x060003C6 RID: 966 RVA: 0x00002344 File Offset: 0x00000544
			public __c__27(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000143 RID: 323
			// (get) Token: 0x060003C7 RID: 967 RVA: 0x00013638 File Offset: 0x00011838
			// (set) Token: 0x060003C8 RID: 968 RVA: 0x00013663 File Offset: 0x00011863
			public unsafe static JsonSchemaGenerator.__c__27<TSchemaType> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator.__c__27<TSchemaType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000144 RID: 324
			// (get) Token: 0x060003C9 RID: 969 RVA: 0x00013678 File Offset: 0x00011878
			// (set) Token: 0x060003CA RID: 970 RVA: 0x000136A3 File Offset: 0x000118A3
			public unsafe static Func<Attribute, bool> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Attribute, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000145 RID: 325
			// (get) Token: 0x060003CB RID: 971 RVA: 0x000136B8 File Offset: 0x000118B8
			// (set) Token: 0x060003CC RID: 972 RVA: 0x000136E3 File Offset: 0x000118E3
			public unsafe static Func<ContextualPropertyInfo, bool> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContextualPropertyInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__c__27<TSchemaType>.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x04000271 RID: 625
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x04000272 RID: 626
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000273 RID: 627
			private static readonly IntPtr NativeMethodInfoPtr__ApplyAdditionalProperties_b__27_0_Internal_Boolean_ContextualPropertyInfo_0;

			// Token: 0x04000274 RID: 628
			private static readonly IntPtr NativeMethodInfoPtr__ApplyAdditionalProperties_b__27_1_Internal_Boolean_Attribute_0;
		}

		// Token: 0x02000052 RID: 82
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__45`1")]
		[Serializable]
		public sealed class __c__45<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x060003CD RID: 973 RVA: 0x000136F8 File Offset: 0x000118F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__45()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__45<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003CE RID: 974 RVA: 0x00013744 File Offset: 0x00011944
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075006, XrefRangeEnd = 1075009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _ApplyTypeExtensionDataAttributes_b__45_0(Attribute attribute)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(attribute);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__45<TSchemaType>.NativeMethodInfoPtr__ApplyTypeExtensionDataAttributes_b__45_0_Internal_Boolean_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003CF RID: 975 RVA: 0x000137AC File Offset: 0x000119AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__45()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__45`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__c__45<TSchemaType>.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr, "<>9");
				JsonSchemaGenerator.__c__45<TSchemaType>.NativeFieldInfoPtr___9__45_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr, "<>9__45_0");
				JsonSchemaGenerator.__c__45<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr, 100663682);
				JsonSchemaGenerator.__c__45<TSchemaType>.NativeMethodInfoPtr__ApplyTypeExtensionDataAttributes_b__45_0_Internal_Boolean_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__45<TSchemaType>>.NativeClassPtr, 100663683);
			}

			// Token: 0x060003D0 RID: 976 RVA: 0x00002344 File Offset: 0x00000544
			public __c__45(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000146 RID: 326
			// (get) Token: 0x060003D1 RID: 977 RVA: 0x00013864 File Offset: 0x00011A64
			// (set) Token: 0x060003D2 RID: 978 RVA: 0x0001388F File Offset: 0x00011A8F
			public unsafe static JsonSchemaGenerator.__c__45<TSchemaType> __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__c__45<TSchemaType>.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator.__c__45<TSchemaType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__c__45<TSchemaType>.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000147 RID: 327
			// (get) Token: 0x060003D3 RID: 979 RVA: 0x000138A4 File Offset: 0x00011AA4
			// (set) Token: 0x060003D4 RID: 980 RVA: 0x000138CF File Offset: 0x00011ACF
			public unsafe static Func<Attribute, bool> __9__45_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__c__45<TSchemaType>.NativeFieldInfoPtr___9__45_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Attribute, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__c__45<TSchemaType>.NativeFieldInfoPtr___9__45_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000275 RID: 629
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000276 RID: 630
			private static readonly IntPtr NativeFieldInfoPtr___9__45_0;

			// Token: 0x04000277 RID: 631
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000278 RID: 632
			private static readonly IntPtr NativeMethodInfoPtr__ApplyTypeExtensionDataAttributes_b__45_0_Internal_Boolean_Attribute_0;
		}

		// Token: 0x02000053 RID: 83
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass23_0`1")]
		public sealed class __c__DisplayClass23_0<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x060003D5 RID: 981 RVA: 0x000138E4 File Offset: 0x00011AE4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass23_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003D6 RID: 982 RVA: 0x00013930 File Offset: 0x00011B30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075009, XrefRangeEnd = 1075010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GenerateArray_b__0(JsonSchema itemSchema, JsonSchema typeSchema)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(itemSchema);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSchema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeMethodInfoPtr__GenerateArray_b__0_Internal_Void_JsonSchema_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003D7 RID: 983 RVA: 0x000139A4 File Offset: 0x00011BA4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass23_0()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass23_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr, "<>4__this");
				JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeFieldInfoPtr_itemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr, "itemType");
				JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr, 100663684);
				JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeMethodInfoPtr__GenerateArray_b__0_Internal_Void_JsonSchema_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>>.NativeClassPtr, 100663685);
			}

			// Token: 0x060003D8 RID: 984 RVA: 0x00002344 File Offset: 0x00000544
			public __c__DisplayClass23_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000148 RID: 328
			// (get) Token: 0x060003D9 RID: 985 RVA: 0x00013A5C File Offset: 0x00011C5C
			// (set) Token: 0x060003DA RID: 986 RVA: 0x00013A90 File Offset: 0x00011C90
			public unsafe JsonSchemaGenerator field_Public_JsonSchemaGenerator_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000149 RID: 329
			// (get) Token: 0x060003DB RID: 987 RVA: 0x00013AB8 File Offset: 0x00011CB8
			// (set) Token: 0x060003DC RID: 988 RVA: 0x00013AEC File Offset: 0x00011CEC
			public unsafe ContextualType itemType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeFieldInfoPtr_itemType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass23_0<TSchemaType>.NativeFieldInfoPtr_itemType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000279 RID: 633
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0;

			// Token: 0x0400027A RID: 634
			private static readonly IntPtr NativeFieldInfoPtr_itemType;

			// Token: 0x0400027B RID: 635
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400027C RID: 636
			private static readonly IntPtr NativeMethodInfoPtr__GenerateArray_b__0_Internal_Void_JsonSchema_JsonSchema_0;
		}

		// Token: 0x02000054 RID: 84
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass25_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsscUnique : Object
		{
			// Token: 0x060003DD RID: 989 RVA: 0x00013B14 File Offset: 0x00011D14
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsscUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003DE RID: 990 RVA: 0x00013B60 File Offset: 0x00011D60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075010, XrefRangeEnd = 1075017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GenerateEnum_b__0(Object e, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeMethodInfoPtr__GenerateEnum_b__0_Internal_String_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060003DF RID: 991 RVA: 0x00013BD8 File Offset: 0x00011DD8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsscUnique()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass25_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique>.NativeClassPtr);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeFieldInfoPtr_schema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique>.NativeClassPtr, "schema");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique>.NativeClassPtr, 100663686);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeMethodInfoPtr__GenerateEnum_b__0_Internal_String_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique>.NativeClassPtr, 100663687);
			}

			// Token: 0x060003E0 RID: 992 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedJsscUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014A RID: 330
			// (get) Token: 0x060003E1 RID: 993 RVA: 0x00013C40 File Offset: 0x00011E40
			// (set) Token: 0x060003E2 RID: 994 RVA: 0x00013C74 File Offset: 0x00011E74
			public unsafe JsonSchema schema
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeFieldInfoPtr_schema);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsscUnique.NativeFieldInfoPtr_schema), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400027D RID: 637
			private static readonly IntPtr NativeFieldInfoPtr_schema;

			// Token: 0x0400027E RID: 638
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400027F RID: 639
			private static readonly IntPtr NativeMethodInfoPtr__GenerateEnum_b__0_Internal_String_Object_Int32_0;
		}

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass29_0`1")]
		public sealed class __c__DisplayClass29_0<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x060003E3 RID: 995 RVA: 0x00013C9C File Offset: 0x00011E9C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass29_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003E4 RID: 996 RVA: 0x00013CE8 File Offset: 0x00011EE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075017, XrefRangeEnd = 1075025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryHandleSpecialTypes_b__0(ITypeMapper m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeMethodInfoPtr__TryHandleSpecialTypes_b__0_Internal_Boolean_ITypeMapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003E5 RID: 997 RVA: 0x00013D50 File Offset: 0x00011F50
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass29_0()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass29_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeFieldInfoPtr_contextualType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>>.NativeClassPtr, "contextualType");
				JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>>.NativeClassPtr, 100663688);
				JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeMethodInfoPtr__TryHandleSpecialTypes_b__0_Internal_Boolean_ITypeMapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>>.NativeClassPtr, 100663689);
			}

			// Token: 0x060003E6 RID: 998 RVA: 0x00002344 File Offset: 0x00000544
			public __c__DisplayClass29_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014B RID: 331
			// (get) Token: 0x060003E7 RID: 999 RVA: 0x00013DF4 File Offset: 0x00011FF4
			// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00013E28 File Offset: 0x00012028
			public unsafe ContextualType contextualType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeFieldInfoPtr_contextualType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass29_0<TSchemaType>.NativeFieldInfoPtr_contextualType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000280 RID: 640
			private static readonly IntPtr NativeFieldInfoPtr_contextualType;

			// Token: 0x04000281 RID: 641
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000282 RID: 642
			private static readonly IntPtr NativeMethodInfoPtr__TryHandleSpecialTypes_b__0_Internal_Boolean_ITypeMapper_0;
		}

		// Token: 0x02000056 RID: 86
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass29_1`1")]
		public sealed class __c__DisplayClass29_1<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x060003E9 RID: 1001 RVA: 0x00013E50 File Offset: 0x00012050
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass29_1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003EA RID: 1002 RVA: 0x00013E9C File Offset: 0x0001209C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075025, XrefRangeEnd = 1075033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryHandleSpecialTypes_b__1(ITypeMapper m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeMethodInfoPtr__TryHandleSpecialTypes_b__1_Internal_Boolean_ITypeMapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003EB RID: 1003 RVA: 0x00013F04 File Offset: 0x00012104
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass29_1()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass29_1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeFieldInfoPtr_genericType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>>.NativeClassPtr, "genericType");
				JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>>.NativeClassPtr, 100663690);
				JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeMethodInfoPtr__TryHandleSpecialTypes_b__1_Internal_Boolean_ITypeMapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>>.NativeClassPtr, 100663691);
			}

			// Token: 0x060003EC RID: 1004 RVA: 0x00002344 File Offset: 0x00000544
			public __c__DisplayClass29_1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014C RID: 332
			// (get) Token: 0x060003ED RID: 1005 RVA: 0x00013FA8 File Offset: 0x000121A8
			// (set) Token: 0x060003EE RID: 1006 RVA: 0x00013FDC File Offset: 0x000121DC
			public unsafe Type genericType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeFieldInfoPtr_genericType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.__c__DisplayClass29_1<TSchemaType>.NativeFieldInfoPtr_genericType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000283 RID: 643
			private static readonly IntPtr NativeFieldInfoPtr_genericType;

			// Token: 0x04000284 RID: 644
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000285 RID: 645
			private static readonly IntPtr NativeMethodInfoPtr__TryHandleSpecialTypes_b__1_Internal_Boolean_ITypeMapper_0;
		}

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique : Object
		{
			// Token: 0x060003EF RID: 1007 RVA: 0x00014004 File Offset: 0x00012204
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003F0 RID: 1008 RVA: 0x00014050 File Offset: 0x00012250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075033, XrefRangeEnd = 1075038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GenerateProperties_b__3(JsonProperty p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeMethodInfoPtr__GenerateProperties_b__3_Internal_Boolean_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003F1 RID: 1009 RVA: 0x000140B8 File Offset: 0x000122B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075038, XrefRangeEnd = 1075039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GenerateProperties_b__5(ContextualAccessorInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeMethodInfoPtr__GenerateProperties_b__5_Internal_Boolean_ContextualAccessorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003F2 RID: 1010 RVA: 0x00014120 File Offset: 0x00012320
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, "type");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr_allowedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, "allowedProperties");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr___9__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, "<>9__3");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr___9__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, "<>9__5");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, 100663692);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeMethodInfoPtr__GenerateProperties_b__3_Internal_Boolean_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, 100663693);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeMethodInfoPtr__GenerateProperties_b__5_Internal_Boolean_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique>.NativeClassPtr, 100663694);
			}

			// Token: 0x060003F3 RID: 1011 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014D RID: 333
			// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000141D8 File Offset: 0x000123D8
			// (set) Token: 0x060003F5 RID: 1013 RVA: 0x0001420C File Offset: 0x0001240C
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700014E RID: 334
			// (get) Token: 0x060003F6 RID: 1014 RVA: 0x00014234 File Offset: 0x00012434
			// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00014268 File Offset: 0x00012468
			public unsafe Il2CppStringArray allowedProperties
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr_allowedProperties);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr_allowedProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700014F RID: 335
			// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00014290 File Offset: 0x00012490
			// (set) Token: 0x060003F9 RID: 1017 RVA: 0x000142C4 File Offset: 0x000124C4
			public unsafe Func<JsonProperty, bool> __9__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr___9__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr___9__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000150 RID: 336
			// (get) Token: 0x060003FA RID: 1018 RVA: 0x000142EC File Offset: 0x000124EC
			// (set) Token: 0x060003FB RID: 1019 RVA: 0x00014320 File Offset: 0x00012520
			public unsafe Func<ContextualAccessorInfo, bool> __9__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr___9__5);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContextualAccessorInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedTytyStalFu2JsBoCoFuUnique.NativeFieldInfoPtr___9__5), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000286 RID: 646
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000287 RID: 647
			private static readonly IntPtr NativeFieldInfoPtr_allowedProperties;

			// Token: 0x04000288 RID: 648
			private static readonly IntPtr NativeFieldInfoPtr___9__3;

			// Token: 0x04000289 RID: 649
			private static readonly IntPtr NativeFieldInfoPtr___9__5;

			// Token: 0x0400028A RID: 650
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400028B RID: 651
			private static readonly IntPtr NativeMethodInfoPtr__GenerateProperties_b__3_Internal_Boolean_JsonProperty_0;

			// Token: 0x0400028C RID: 652
			private static readonly IntPtr NativeMethodInfoPtr__GenerateProperties_b__5_Internal_Boolean_ContextualAccessorInfo_0;
		}

		// Token: 0x02000058 RID: 88
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass31_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsjsUnique : Object
		{
			// Token: 0x060003FC RID: 1020 RVA: 0x00014348 File Offset: 0x00012548
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsjsUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060003FD RID: 1021 RVA: 0x00014394 File Offset: 0x00012594
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075039, XrefRangeEnd = 1075041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GenerateProperties_b__4(ContextualAccessorInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeMethodInfoPtr__GenerateProperties_b__4_Internal_Boolean_ContextualAccessorInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060003FE RID: 1022 RVA: 0x000143FC File Offset: 0x000125FC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsjsUnique()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass31_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique>.NativeClassPtr);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeFieldInfoPtr_jsonProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique>.NativeClassPtr, "jsonProperty");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique>.NativeClassPtr, 100663695);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeMethodInfoPtr__GenerateProperties_b__4_Internal_Boolean_ContextualAccessorInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique>.NativeClassPtr, 100663696);
			}

			// Token: 0x060003FF RID: 1023 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedJsjsUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000151 RID: 337
			// (get) Token: 0x06000400 RID: 1024 RVA: 0x00014464 File Offset: 0x00012664
			// (set) Token: 0x06000401 RID: 1025 RVA: 0x00014498 File Offset: 0x00012698
			public unsafe JsonProperty jsonProperty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeFieldInfoPtr_jsonProperty);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsjsUnique.NativeFieldInfoPtr_jsonProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400028D RID: 653
			private static readonly IntPtr NativeFieldInfoPtr_jsonProperty;

			// Token: 0x0400028E RID: 654
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400028F RID: 655
			private static readonly IntPtr NativeMethodInfoPtr__GenerateProperties_b__4_Internal_Boolean_ContextualAccessorInfo_0;
		}

		// Token: 0x02000059 RID: 89
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>c__DisplayClass39_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique : Object
		{
			// Token: 0x06000402 RID: 1026 RVA: 0x000144C0 File Offset: 0x000126C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000403 RID: 1027 RVA: 0x0001450C File Offset: 0x0001270C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1075041, XrefRangeEnd = 1075281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LoadPropertyOrField_b__0(JsonSchemaProperty propertySchema, JsonSchema typeSchema)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertySchema);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSchema);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeMethodInfoPtr__LoadPropertyOrField_b__0_Internal_Void_JsonSchemaProperty_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000404 RID: 1028 RVA: 0x00014580 File Offset: 0x00012780
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>c__DisplayClass39_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "<>4__this");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_accessorInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "accessorInfo");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_propertyTypeDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "propertyTypeDescription");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_parentSchema = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "parentSchema");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_jsonProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "jsonProperty");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_propertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "propertyName");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_hasRequiredAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "hasRequiredAttribute");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_requiredAttribute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "requiredAttribute");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_isNullable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, "isNullable");
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, 100663697);
				JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeMethodInfoPtr__LoadPropertyOrField_b__0_Internal_Void_JsonSchemaProperty_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique>.NativeClassPtr, 100663698);
			}

			// Token: 0x06000405 RID: 1029 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000152 RID: 338
			// (get) Token: 0x06000406 RID: 1030 RVA: 0x00014688 File Offset: 0x00012888
			// (set) Token: 0x06000407 RID: 1031 RVA: 0x000146BC File Offset: 0x000128BC
			public unsafe JsonSchemaGenerator field_Public_JsonSchemaGenerator_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchemaGenerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000153 RID: 339
			// (get) Token: 0x06000408 RID: 1032 RVA: 0x000146E4 File Offset: 0x000128E4
			// (set) Token: 0x06000409 RID: 1033 RVA: 0x00014718 File Offset: 0x00012918
			public unsafe ContextualAccessorInfo accessorInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_accessorInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualAccessorInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_accessorInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000154 RID: 340
			// (get) Token: 0x0600040A RID: 1034 RVA: 0x00014740 File Offset: 0x00012940
			// (set) Token: 0x0600040B RID: 1035 RVA: 0x00014774 File Offset: 0x00012974
			public unsafe JsonTypeDescription propertyTypeDescription
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_propertyTypeDescription);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonTypeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_propertyTypeDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000155 RID: 341
			// (get) Token: 0x0600040C RID: 1036 RVA: 0x0001479C File Offset: 0x0001299C
			// (set) Token: 0x0600040D RID: 1037 RVA: 0x000147D0 File Offset: 0x000129D0
			public unsafe JsonSchema parentSchema
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_parentSchema);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSchema>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_parentSchema), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000156 RID: 342
			// (get) Token: 0x0600040E RID: 1038 RVA: 0x000147F8 File Offset: 0x000129F8
			// (set) Token: 0x0600040F RID: 1039 RVA: 0x0001482C File Offset: 0x00012A2C
			public unsafe JsonProperty jsonProperty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_jsonProperty);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_jsonProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000157 RID: 343
			// (get) Token: 0x06000410 RID: 1040 RVA: 0x00014854 File Offset: 0x00012A54
			// (set) Token: 0x06000411 RID: 1041 RVA: 0x0001487D File Offset: 0x00012A7D
			public unsafe string propertyName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_propertyName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_propertyName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x06000412 RID: 1042 RVA: 0x000148A4 File Offset: 0x00012AA4
			// (set) Token: 0x06000413 RID: 1043 RVA: 0x000148CC File Offset: 0x00012ACC
			public unsafe bool hasRequiredAttribute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_hasRequiredAttribute);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_hasRequiredAttribute)) = value;
				}
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x06000414 RID: 1044 RVA: 0x000148F0 File Offset: 0x00012AF0
			// (set) Token: 0x06000415 RID: 1045 RVA: 0x00014924 File Offset: 0x00012B24
			public unsafe Attribute requiredAttribute
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_requiredAttribute);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_requiredAttribute), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x06000416 RID: 1046 RVA: 0x0001494C File Offset: 0x00012B4C
			// (set) Token: 0x06000417 RID: 1047 RVA: 0x00014974 File Offset: 0x00012B74
			public unsafe bool isNullable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_isNullable);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSchemaGenerator.ObjectCompilerGeneratedNPrivateSealedJsCoacprJspajsStJsBoUnique.NativeFieldInfoPtr_isNullable)) = value;
				}
			}

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_JsonSchemaGenerator_0;

			// Token: 0x04000291 RID: 657
			private static readonly IntPtr NativeFieldInfoPtr_accessorInfo;

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeFieldInfoPtr_propertyTypeDescription;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeFieldInfoPtr_parentSchema;

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeFieldInfoPtr_jsonProperty;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeFieldInfoPtr_propertyName;

			// Token: 0x04000296 RID: 662
			private static readonly IntPtr NativeFieldInfoPtr_hasRequiredAttribute;

			// Token: 0x04000297 RID: 663
			private static readonly IntPtr NativeFieldInfoPtr_requiredAttribute;

			// Token: 0x04000298 RID: 664
			private static readonly IntPtr NativeFieldInfoPtr_isNullable;

			// Token: 0x04000299 RID: 665
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400029A RID: 666
			private static readonly IntPtr NativeMethodInfoPtr__LoadPropertyOrField_b__0_Internal_Void_JsonSchemaProperty_JsonSchema_0;
		}

		// Token: 0x0200005A RID: 90
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__16")]
		public static class __o__16 : Object
		{
			// Token: 0x06000418 RID: 1048 RVA: 0x00014998 File Offset: 0x00012B98
			// Note: this type is marked as 'beforefieldinit'.
			static __o__16()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr);
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__9");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__10");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__11");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__12");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__13");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__14");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__15");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__16");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__17");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__18");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__19");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__20");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__21");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__22");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__23");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__24");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__25");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__26");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__27");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__28");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__29");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__30");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__31");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__32");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__33");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__34");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__35");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__36");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__37");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__38");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__39");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__40");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__41");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__42 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__42");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__43 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__43");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__44 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__44");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__45 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__45");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__46 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__46");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__47 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__47");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__48 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__48");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__49 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__49");
				JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__50 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__16>.NativeClassPtr, "<>p__50");
			}

			// Token: 0x06000419 RID: 1049 RVA: 0x00002344 File Offset: 0x00000544
			public __o__16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x0600041A RID: 1050 RVA: 0x00014DC0 File Offset: 0x00012FC0
			// (set) Token: 0x0600041B RID: 1051 RVA: 0x00014DEB File Offset: 0x00012FEB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x0600041C RID: 1052 RVA: 0x00014E00 File Offset: 0x00013000
			// (set) Token: 0x0600041D RID: 1053 RVA: 0x00014E2B File Offset: 0x0001302B
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x0600041E RID: 1054 RVA: 0x00014E40 File Offset: 0x00013040
			// (set) Token: 0x0600041F RID: 1055 RVA: 0x00014E6B File Offset: 0x0001306B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x06000420 RID: 1056 RVA: 0x00014E80 File Offset: 0x00013080
			// (set) Token: 0x06000421 RID: 1057 RVA: 0x00014EAB File Offset: 0x000130AB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x06000422 RID: 1058 RVA: 0x00014EC0 File Offset: 0x000130C0
			// (set) Token: 0x06000423 RID: 1059 RVA: 0x00014EEB File Offset: 0x000130EB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000424 RID: 1060 RVA: 0x00014F00 File Offset: 0x00013100
			// (set) Token: 0x06000425 RID: 1061 RVA: 0x00014F2B File Offset: 0x0001312B
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x06000426 RID: 1062 RVA: 0x00014F40 File Offset: 0x00013140
			// (set) Token: 0x06000427 RID: 1063 RVA: 0x00014F6B File Offset: 0x0001316B
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x06000428 RID: 1064 RVA: 0x00014F80 File Offset: 0x00013180
			// (set) Token: 0x06000429 RID: 1065 RVA: 0x00014FAB File Offset: 0x000131AB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x0600042A RID: 1066 RVA: 0x00014FC0 File Offset: 0x000131C0
			// (set) Token: 0x0600042B RID: 1067 RVA: 0x00014FEB File Offset: 0x000131EB
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x0600042C RID: 1068 RVA: 0x00015000 File Offset: 0x00013200
			// (set) Token: 0x0600042D RID: 1069 RVA: 0x0001502B File Offset: 0x0001322B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x0600042E RID: 1070 RVA: 0x00015040 File Offset: 0x00013240
			// (set) Token: 0x0600042F RID: 1071 RVA: 0x0001506B File Offset: 0x0001326B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x06000430 RID: 1072 RVA: 0x00015080 File Offset: 0x00013280
			// (set) Token: 0x06000431 RID: 1073 RVA: 0x000150AB File Offset: 0x000132AB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x06000432 RID: 1074 RVA: 0x000150C0 File Offset: 0x000132C0
			// (set) Token: 0x06000433 RID: 1075 RVA: 0x000150EB File Offset: 0x000132EB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x06000434 RID: 1076 RVA: 0x00015100 File Offset: 0x00013300
			// (set) Token: 0x06000435 RID: 1077 RVA: 0x0001512B File Offset: 0x0001332B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x06000436 RID: 1078 RVA: 0x00015140 File Offset: 0x00013340
			// (set) Token: 0x06000437 RID: 1079 RVA: 0x0001516B File Offset: 0x0001336B
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x06000438 RID: 1080 RVA: 0x00015180 File Offset: 0x00013380
			// (set) Token: 0x06000439 RID: 1081 RVA: 0x000151AB File Offset: 0x000133AB
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016B RID: 363
			// (get) Token: 0x0600043A RID: 1082 RVA: 0x000151C0 File Offset: 0x000133C0
			// (set) Token: 0x0600043B RID: 1083 RVA: 0x000151EB File Offset: 0x000133EB
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x0600043C RID: 1084 RVA: 0x00015200 File Offset: 0x00013400
			// (set) Token: 0x0600043D RID: 1085 RVA: 0x0001522B File Offset: 0x0001342B
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x0600043E RID: 1086 RVA: 0x00015240 File Offset: 0x00013440
			// (set) Token: 0x0600043F RID: 1087 RVA: 0x0001526B File Offset: 0x0001346B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000440 RID: 1088 RVA: 0x00015280 File Offset: 0x00013480
			// (set) Token: 0x06000441 RID: 1089 RVA: 0x000152AB File Offset: 0x000134AB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000442 RID: 1090 RVA: 0x000152C0 File Offset: 0x000134C0
			// (set) Token: 0x06000443 RID: 1091 RVA: 0x000152EB File Offset: 0x000134EB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000444 RID: 1092 RVA: 0x00015300 File Offset: 0x00013500
			// (set) Token: 0x06000445 RID: 1093 RVA: 0x0001532B File Offset: 0x0001352B
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000446 RID: 1094 RVA: 0x00015340 File Offset: 0x00013540
			// (set) Token: 0x06000447 RID: 1095 RVA: 0x0001536B File Offset: 0x0001356B
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000448 RID: 1096 RVA: 0x00015380 File Offset: 0x00013580
			// (set) Token: 0x06000449 RID: 1097 RVA: 0x000153AB File Offset: 0x000135AB
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000173 RID: 371
			// (get) Token: 0x0600044A RID: 1098 RVA: 0x000153C0 File Offset: 0x000135C0
			// (set) Token: 0x0600044B RID: 1099 RVA: 0x000153EB File Offset: 0x000135EB
			public unsafe static CallSite<Func<CallSite, Object, Nullable<int>>> __p__24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Nullable<int>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x0600044C RID: 1100 RVA: 0x00015400 File Offset: 0x00013600
			// (set) Token: 0x0600044D RID: 1101 RVA: 0x0001542B File Offset: 0x0001362B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x0600044E RID: 1102 RVA: 0x00015440 File Offset: 0x00013640
			// (set) Token: 0x0600044F RID: 1103 RVA: 0x0001546B File Offset: 0x0001366B
			public unsafe static CallSite<Func<CallSite, Object, int>> __p__26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x06000450 RID: 1104 RVA: 0x00015480 File Offset: 0x00013680
			// (set) Token: 0x06000451 RID: 1105 RVA: 0x000154AB File Offset: 0x000136AB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x06000452 RID: 1106 RVA: 0x000154C0 File Offset: 0x000136C0
			// (set) Token: 0x06000453 RID: 1107 RVA: 0x000154EB File Offset: 0x000136EB
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000454 RID: 1108 RVA: 0x00015500 File Offset: 0x00013700
			// (set) Token: 0x06000455 RID: 1109 RVA: 0x0001552B File Offset: 0x0001372B
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x06000456 RID: 1110 RVA: 0x00015540 File Offset: 0x00013740
			// (set) Token: 0x06000457 RID: 1111 RVA: 0x0001556B File Offset: 0x0001376B
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x06000458 RID: 1112 RVA: 0x00015580 File Offset: 0x00013780
			// (set) Token: 0x06000459 RID: 1113 RVA: 0x000155AB File Offset: 0x000137AB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x0600045A RID: 1114 RVA: 0x000155C0 File Offset: 0x000137C0
			// (set) Token: 0x0600045B RID: 1115 RVA: 0x000155EB File Offset: 0x000137EB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017C RID: 380
			// (get) Token: 0x0600045C RID: 1116 RVA: 0x00015600 File Offset: 0x00013800
			// (set) Token: 0x0600045D RID: 1117 RVA: 0x0001562B File Offset: 0x0001382B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x0600045E RID: 1118 RVA: 0x00015640 File Offset: 0x00013840
			// (set) Token: 0x0600045F RID: 1119 RVA: 0x0001566B File Offset: 0x0001386B
			public unsafe static CallSite<Func<CallSite, Object, Nullable<int>>> __p__34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Nullable<int>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x06000460 RID: 1120 RVA: 0x00015680 File Offset: 0x00013880
			// (set) Token: 0x06000461 RID: 1121 RVA: 0x000156AB File Offset: 0x000138AB
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x06000462 RID: 1122 RVA: 0x000156C0 File Offset: 0x000138C0
			// (set) Token: 0x06000463 RID: 1123 RVA: 0x000156EB File Offset: 0x000138EB
			public unsafe static CallSite<Func<CallSite, Object, int>> __p__36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x06000464 RID: 1124 RVA: 0x00015700 File Offset: 0x00013900
			// (set) Token: 0x06000465 RID: 1125 RVA: 0x0001572B File Offset: 0x0001392B
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000466 RID: 1126 RVA: 0x00015740 File Offset: 0x00013940
			// (set) Token: 0x06000467 RID: 1127 RVA: 0x0001576B File Offset: 0x0001396B
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x06000468 RID: 1128 RVA: 0x00015780 File Offset: 0x00013980
			// (set) Token: 0x06000469 RID: 1129 RVA: 0x000157AB File Offset: 0x000139AB
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000183 RID: 387
			// (get) Token: 0x0600046A RID: 1130 RVA: 0x000157C0 File Offset: 0x000139C0
			// (set) Token: 0x0600046B RID: 1131 RVA: 0x000157EB File Offset: 0x000139EB
			public unsafe static CallSite<Func<CallSite, Object, Nullable<int>>> __p__40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Nullable<int>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x0600046C RID: 1132 RVA: 0x00015800 File Offset: 0x00013A00
			// (set) Token: 0x0600046D RID: 1133 RVA: 0x0001582B File Offset: 0x00013A2B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__41
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__41, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__41, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x0600046E RID: 1134 RVA: 0x00015840 File Offset: 0x00013A40
			// (set) Token: 0x0600046F RID: 1135 RVA: 0x0001586B File Offset: 0x00013A6B
			public unsafe static CallSite<Func<CallSite, Object, Nullable<int>>> __p__42
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__42, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Nullable<int>>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__42, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x06000470 RID: 1136 RVA: 0x00015880 File Offset: 0x00013A80
			// (set) Token: 0x06000471 RID: 1137 RVA: 0x000158AB File Offset: 0x00013AAB
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__43
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__43, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__43, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000472 RID: 1138 RVA: 0x000158C0 File Offset: 0x00013AC0
			// (set) Token: 0x06000473 RID: 1139 RVA: 0x000158EB File Offset: 0x00013AEB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__44
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__44, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__44, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000474 RID: 1140 RVA: 0x00015900 File Offset: 0x00013B00
			// (set) Token: 0x06000475 RID: 1141 RVA: 0x0001592B File Offset: 0x00013B2B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__45
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__45, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__45, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000476 RID: 1142 RVA: 0x00015940 File Offset: 0x00013B40
			// (set) Token: 0x06000477 RID: 1143 RVA: 0x0001596B File Offset: 0x00013B6B
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__46
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__46, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__46, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x06000478 RID: 1144 RVA: 0x00015980 File Offset: 0x00013B80
			// (set) Token: 0x06000479 RID: 1145 RVA: 0x000159AB File Offset: 0x00013BAB
			public unsafe static CallSite<Func<CallSite, Dictionary<string, string>, Object, Object>> __p__47
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__47, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Dictionary<string, string>, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__47, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x0600047A RID: 1146 RVA: 0x000159C0 File Offset: 0x00013BC0
			// (set) Token: 0x0600047B RID: 1147 RVA: 0x000159EB File Offset: 0x00013BEB
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__48
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__48, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__48, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x0600047C RID: 1148 RVA: 0x00015A00 File Offset: 0x00013C00
			// (set) Token: 0x0600047D RID: 1149 RVA: 0x00015A2B File Offset: 0x00013C2B
			public unsafe static CallSite<Func<CallSite, Dictionary<string, string>, Object, Object>> __p__49
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__49, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Dictionary<string, string>, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__49, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x0600047E RID: 1150 RVA: 0x00015A40 File Offset: 0x00013C40
			// (set) Token: 0x0600047F RID: 1151 RVA: 0x00015A6B File Offset: 0x00013C6B
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__50
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__50, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__16.NativeFieldInfoPtr___p__50, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400029B RID: 667
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x0400029C RID: 668
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x0400029D RID: 669
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x0400029E RID: 670
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x0400029F RID: 671
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x040002A0 RID: 672
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x040002A1 RID: 673
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x040002A2 RID: 674
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x040002A3 RID: 675
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x040002A4 RID: 676
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x040002A5 RID: 677
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x040002A6 RID: 678
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x040002A7 RID: 679
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x040002A8 RID: 680
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x040002A9 RID: 681
			private static readonly IntPtr NativeFieldInfoPtr___p__14;

			// Token: 0x040002AA RID: 682
			private static readonly IntPtr NativeFieldInfoPtr___p__15;

			// Token: 0x040002AB RID: 683
			private static readonly IntPtr NativeFieldInfoPtr___p__16;

			// Token: 0x040002AC RID: 684
			private static readonly IntPtr NativeFieldInfoPtr___p__17;

			// Token: 0x040002AD RID: 685
			private static readonly IntPtr NativeFieldInfoPtr___p__18;

			// Token: 0x040002AE RID: 686
			private static readonly IntPtr NativeFieldInfoPtr___p__19;

			// Token: 0x040002AF RID: 687
			private static readonly IntPtr NativeFieldInfoPtr___p__20;

			// Token: 0x040002B0 RID: 688
			private static readonly IntPtr NativeFieldInfoPtr___p__21;

			// Token: 0x040002B1 RID: 689
			private static readonly IntPtr NativeFieldInfoPtr___p__22;

			// Token: 0x040002B2 RID: 690
			private static readonly IntPtr NativeFieldInfoPtr___p__23;

			// Token: 0x040002B3 RID: 691
			private static readonly IntPtr NativeFieldInfoPtr___p__24;

			// Token: 0x040002B4 RID: 692
			private static readonly IntPtr NativeFieldInfoPtr___p__25;

			// Token: 0x040002B5 RID: 693
			private static readonly IntPtr NativeFieldInfoPtr___p__26;

			// Token: 0x040002B6 RID: 694
			private static readonly IntPtr NativeFieldInfoPtr___p__27;

			// Token: 0x040002B7 RID: 695
			private static readonly IntPtr NativeFieldInfoPtr___p__28;

			// Token: 0x040002B8 RID: 696
			private static readonly IntPtr NativeFieldInfoPtr___p__29;

			// Token: 0x040002B9 RID: 697
			private static readonly IntPtr NativeFieldInfoPtr___p__30;

			// Token: 0x040002BA RID: 698
			private static readonly IntPtr NativeFieldInfoPtr___p__31;

			// Token: 0x040002BB RID: 699
			private static readonly IntPtr NativeFieldInfoPtr___p__32;

			// Token: 0x040002BC RID: 700
			private static readonly IntPtr NativeFieldInfoPtr___p__33;

			// Token: 0x040002BD RID: 701
			private static readonly IntPtr NativeFieldInfoPtr___p__34;

			// Token: 0x040002BE RID: 702
			private static readonly IntPtr NativeFieldInfoPtr___p__35;

			// Token: 0x040002BF RID: 703
			private static readonly IntPtr NativeFieldInfoPtr___p__36;

			// Token: 0x040002C0 RID: 704
			private static readonly IntPtr NativeFieldInfoPtr___p__37;

			// Token: 0x040002C1 RID: 705
			private static readonly IntPtr NativeFieldInfoPtr___p__38;

			// Token: 0x040002C2 RID: 706
			private static readonly IntPtr NativeFieldInfoPtr___p__39;

			// Token: 0x040002C3 RID: 707
			private static readonly IntPtr NativeFieldInfoPtr___p__40;

			// Token: 0x040002C4 RID: 708
			private static readonly IntPtr NativeFieldInfoPtr___p__41;

			// Token: 0x040002C5 RID: 709
			private static readonly IntPtr NativeFieldInfoPtr___p__42;

			// Token: 0x040002C6 RID: 710
			private static readonly IntPtr NativeFieldInfoPtr___p__43;

			// Token: 0x040002C7 RID: 711
			private static readonly IntPtr NativeFieldInfoPtr___p__44;

			// Token: 0x040002C8 RID: 712
			private static readonly IntPtr NativeFieldInfoPtr___p__45;

			// Token: 0x040002C9 RID: 713
			private static readonly IntPtr NativeFieldInfoPtr___p__46;

			// Token: 0x040002CA RID: 714
			private static readonly IntPtr NativeFieldInfoPtr___p__47;

			// Token: 0x040002CB RID: 715
			private static readonly IntPtr NativeFieldInfoPtr___p__48;

			// Token: 0x040002CC RID: 716
			private static readonly IntPtr NativeFieldInfoPtr___p__49;

			// Token: 0x040002CD RID: 717
			private static readonly IntPtr NativeFieldInfoPtr___p__50;
		}

		// Token: 0x0200005B RID: 91
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__21")]
		public static class __o__21 : Object
		{
			// Token: 0x06000480 RID: 1152 RVA: 0x00015A80 File Offset: 0x00013C80
			// Note: this type is marked as 'beforefieldinit'.
			static __o__21()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__21>.NativeClassPtr);
				JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__21>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__21>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__21>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__21>.NativeClassPtr, "<>p__3");
			}

			// Token: 0x06000481 RID: 1153 RVA: 0x00002344 File Offset: 0x00000544
			public __o__21(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x06000482 RID: 1154 RVA: 0x00015AFC File Offset: 0x00013CFC
			// (set) Token: 0x06000483 RID: 1155 RVA: 0x00015B27 File Offset: 0x00013D27
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x06000484 RID: 1156 RVA: 0x00015B3C File Offset: 0x00013D3C
			// (set) Token: 0x06000485 RID: 1157 RVA: 0x00015B67 File Offset: 0x00013D67
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000190 RID: 400
			// (get) Token: 0x06000486 RID: 1158 RVA: 0x00015B7C File Offset: 0x00013D7C
			// (set) Token: 0x06000487 RID: 1159 RVA: 0x00015BA7 File Offset: 0x00013DA7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000191 RID: 401
			// (get) Token: 0x06000488 RID: 1160 RVA: 0x00015BBC File Offset: 0x00013DBC
			// (set) Token: 0x06000489 RID: 1161 RVA: 0x00015BE7 File Offset: 0x00013DE7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__21.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002CE RID: 718
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040002CF RID: 719
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040002D0 RID: 720
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040002D1 RID: 721
			private static readonly IntPtr NativeFieldInfoPtr___p__3;
		}

		// Token: 0x0200005C RID: 92
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__23`1")]
		public static class __o__23<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x0600048A RID: 1162 RVA: 0x00015BFC File Offset: 0x00013DFC
			// Note: this type is marked as 'beforefieldinit'.
			static __o__23()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__23`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__9");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__10");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__11");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__12");
				JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__23<TSchemaType>>.NativeClassPtr, "<>p__13");
			}

			// Token: 0x0600048B RID: 1163 RVA: 0x00002344 File Offset: 0x00000544
			public __o__23(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000192 RID: 402
			// (get) Token: 0x0600048C RID: 1164 RVA: 0x00015D7C File Offset: 0x00013F7C
			// (set) Token: 0x0600048D RID: 1165 RVA: 0x00015DA7 File Offset: 0x00013FA7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000193 RID: 403
			// (get) Token: 0x0600048E RID: 1166 RVA: 0x00015DBC File Offset: 0x00013FBC
			// (set) Token: 0x0600048F RID: 1167 RVA: 0x00015DE7 File Offset: 0x00013FE7
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000194 RID: 404
			// (get) Token: 0x06000490 RID: 1168 RVA: 0x00015DFC File Offset: 0x00013FFC
			// (set) Token: 0x06000491 RID: 1169 RVA: 0x00015E27 File Offset: 0x00014027
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000195 RID: 405
			// (get) Token: 0x06000492 RID: 1170 RVA: 0x00015E3C File Offset: 0x0001403C
			// (set) Token: 0x06000493 RID: 1171 RVA: 0x00015E67 File Offset: 0x00014067
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000196 RID: 406
			// (get) Token: 0x06000494 RID: 1172 RVA: 0x00015E7C File Offset: 0x0001407C
			// (set) Token: 0x06000495 RID: 1173 RVA: 0x00015EA7 File Offset: 0x000140A7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x06000496 RID: 1174 RVA: 0x00015EBC File Offset: 0x000140BC
			// (set) Token: 0x06000497 RID: 1175 RVA: 0x00015EE7 File Offset: 0x000140E7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x06000498 RID: 1176 RVA: 0x00015EFC File Offset: 0x000140FC
			// (set) Token: 0x06000499 RID: 1177 RVA: 0x00015F27 File Offset: 0x00014127
			public unsafe static CallSite<Func<CallSite, Object, int>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x0600049A RID: 1178 RVA: 0x00015F3C File Offset: 0x0001413C
			// (set) Token: 0x0600049B RID: 1179 RVA: 0x00015F67 File Offset: 0x00014167
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x0600049C RID: 1180 RVA: 0x00015F7C File Offset: 0x0001417C
			// (set) Token: 0x0600049D RID: 1181 RVA: 0x00015FA7 File Offset: 0x000141A7
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x0600049E RID: 1182 RVA: 0x00015FBC File Offset: 0x000141BC
			// (set) Token: 0x0600049F RID: 1183 RVA: 0x00015FE7 File Offset: 0x000141E7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019C RID: 412
			// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00015FFC File Offset: 0x000141FC
			// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00016027 File Offset: 0x00014227
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019D RID: 413
			// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001603C File Offset: 0x0001423C
			// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00016067 File Offset: 0x00014267
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0001607C File Offset: 0x0001427C
			// (set) Token: 0x060004A5 RID: 1189 RVA: 0x000160A7 File Offset: 0x000142A7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019F RID: 415
			// (get) Token: 0x060004A6 RID: 1190 RVA: 0x000160BC File Offset: 0x000142BC
			// (set) Token: 0x060004A7 RID: 1191 RVA: 0x000160E7 File Offset: 0x000142E7
			public unsafe static CallSite<Func<CallSite, Object, int>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__23<TSchemaType>.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002D2 RID: 722
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040002D3 RID: 723
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040002D4 RID: 724
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040002D5 RID: 725
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040002D6 RID: 726
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x040002D7 RID: 727
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x040002D8 RID: 728
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x040002D9 RID: 729
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x040002DA RID: 730
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x040002DB RID: 731
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x040002DC RID: 732
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x040002DD RID: 733
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x040002DE RID: 734
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x040002DF RID: 735
			private static readonly IntPtr NativeFieldInfoPtr___p__13;
		}

		// Token: 0x0200005D RID: 93
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__24`1")]
		public static class __o__24<TSchemaType> : Object where TSchemaType : JsonSchema, new()
		{
			// Token: 0x060004A8 RID: 1192 RVA: 0x000160FC File Offset: 0x000142FC
			// Note: this type is marked as 'beforefieldinit'.
			static __o__24()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__24`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr);
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__9");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__10");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__11");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__12");
				JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__24<TSchemaType>>.NativeClassPtr, "<>p__13");
			}

			// Token: 0x060004A9 RID: 1193 RVA: 0x00002344 File Offset: 0x00000544
			public __o__24(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001627C File Offset: 0x0001447C
			// (set) Token: 0x060004AB RID: 1195 RVA: 0x000162A7 File Offset: 0x000144A7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x060004AC RID: 1196 RVA: 0x000162BC File Offset: 0x000144BC
			// (set) Token: 0x060004AD RID: 1197 RVA: 0x000162E7 File Offset: 0x000144E7
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x060004AE RID: 1198 RVA: 0x000162FC File Offset: 0x000144FC
			// (set) Token: 0x060004AF RID: 1199 RVA: 0x00016327 File Offset: 0x00014527
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A3 RID: 419
			// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0001633C File Offset: 0x0001453C
			// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00016367 File Offset: 0x00014567
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A4 RID: 420
			// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0001637C File Offset: 0x0001457C
			// (set) Token: 0x060004B3 RID: 1203 RVA: 0x000163A7 File Offset: 0x000145A7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A5 RID: 421
			// (get) Token: 0x060004B4 RID: 1204 RVA: 0x000163BC File Offset: 0x000145BC
			// (set) Token: 0x060004B5 RID: 1205 RVA: 0x000163E7 File Offset: 0x000145E7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A6 RID: 422
			// (get) Token: 0x060004B6 RID: 1206 RVA: 0x000163FC File Offset: 0x000145FC
			// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00016427 File Offset: 0x00014627
			public unsafe static CallSite<Func<CallSite, Object, int>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A7 RID: 423
			// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0001643C File Offset: 0x0001463C
			// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00016467 File Offset: 0x00014667
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A8 RID: 424
			// (get) Token: 0x060004BA RID: 1210 RVA: 0x0001647C File Offset: 0x0001467C
			// (set) Token: 0x060004BB RID: 1211 RVA: 0x000164A7 File Offset: 0x000146A7
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A9 RID: 425
			// (get) Token: 0x060004BC RID: 1212 RVA: 0x000164BC File Offset: 0x000146BC
			// (set) Token: 0x060004BD RID: 1213 RVA: 0x000164E7 File Offset: 0x000146E7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AA RID: 426
			// (get) Token: 0x060004BE RID: 1214 RVA: 0x000164FC File Offset: 0x000146FC
			// (set) Token: 0x060004BF RID: 1215 RVA: 0x00016527 File Offset: 0x00014727
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AB RID: 427
			// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0001653C File Offset: 0x0001473C
			// (set) Token: 0x060004C1 RID: 1217 RVA: 0x00016567 File Offset: 0x00014767
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AC RID: 428
			// (get) Token: 0x060004C2 RID: 1218 RVA: 0x0001657C File Offset: 0x0001477C
			// (set) Token: 0x060004C3 RID: 1219 RVA: 0x000165A7 File Offset: 0x000147A7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AD RID: 429
			// (get) Token: 0x060004C4 RID: 1220 RVA: 0x000165BC File Offset: 0x000147BC
			// (set) Token: 0x060004C5 RID: 1221 RVA: 0x000165E7 File Offset: 0x000147E7
			public unsafe static CallSite<Func<CallSite, Object, int>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__24<TSchemaType>.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002E0 RID: 736
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040002E1 RID: 737
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040002E2 RID: 738
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040002E3 RID: 739
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040002E4 RID: 740
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x040002E5 RID: 741
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x040002E6 RID: 742
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x040002E7 RID: 743
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x040002E8 RID: 744
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x040002E9 RID: 745
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x040002EA RID: 746
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x040002EB RID: 747
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x040002EC RID: 748
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x040002ED RID: 749
			private static readonly IntPtr NativeFieldInfoPtr___p__13;
		}

		// Token: 0x0200005E RID: 94
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__25")]
		public static class __o__25 : Object
		{
			// Token: 0x060004C6 RID: 1222 RVA: 0x000165FC File Offset: 0x000147FC
			// Note: this type is marked as 'beforefieldinit'.
			static __o__25()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr);
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__25>.NativeClassPtr, "<>p__8");
			}

			// Token: 0x060004C7 RID: 1223 RVA: 0x00002344 File Offset: 0x00000544
			public __o__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001AE RID: 430
			// (get) Token: 0x060004C8 RID: 1224 RVA: 0x000166DC File Offset: 0x000148DC
			// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00016707 File Offset: 0x00014907
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001AF RID: 431
			// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001671C File Offset: 0x0001491C
			// (set) Token: 0x060004CB RID: 1227 RVA: 0x00016747 File Offset: 0x00014947
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B0 RID: 432
			// (get) Token: 0x060004CC RID: 1228 RVA: 0x0001675C File Offset: 0x0001495C
			// (set) Token: 0x060004CD RID: 1229 RVA: 0x00016787 File Offset: 0x00014987
			public unsafe static CallSite<Func<CallSite, Type, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B1 RID: 433
			// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001679C File Offset: 0x0001499C
			// (set) Token: 0x060004CF RID: 1231 RVA: 0x000167C7 File Offset: 0x000149C7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000167DC File Offset: 0x000149DC
			// (set) Token: 0x060004D1 RID: 1233 RVA: 0x00016807 File Offset: 0x00014A07
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001681C File Offset: 0x00014A1C
			// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00016847 File Offset: 0x00014A47
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001685C File Offset: 0x00014A5C
			// (set) Token: 0x060004D5 RID: 1237 RVA: 0x00016887 File Offset: 0x00014A87
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001689C File Offset: 0x00014A9C
			// (set) Token: 0x060004D7 RID: 1239 RVA: 0x000168C7 File Offset: 0x00014AC7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000168DC File Offset: 0x00014ADC
			// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00016907 File Offset: 0x00014B07
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__25.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002EE RID: 750
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040002EF RID: 751
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040002F0 RID: 752
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040002F1 RID: 753
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040002F2 RID: 754
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x040002F3 RID: 755
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x040002F4 RID: 756
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x040002F5 RID: 757
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x040002F6 RID: 758
			private static readonly IntPtr NativeFieldInfoPtr___p__8;
		}

		// Token: 0x0200005F RID: 95
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__28")]
		public static class __o__28 : Object
		{
			// Token: 0x060004DA RID: 1242 RVA: 0x0001691C File Offset: 0x00014B1C
			// Note: this type is marked as 'beforefieldinit'.
			static __o__28()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__28>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__28");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__28>.NativeClassPtr);
				JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__28>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__28>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__28>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__28>.NativeClassPtr, "<>p__3");
			}

			// Token: 0x060004DB RID: 1243 RVA: 0x00002344 File Offset: 0x00000544
			public __o__28(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x060004DC RID: 1244 RVA: 0x00016998 File Offset: 0x00014B98
			// (set) Token: 0x060004DD RID: 1245 RVA: 0x000169C3 File Offset: 0x00014BC3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x060004DE RID: 1246 RVA: 0x000169D8 File Offset: 0x00014BD8
			// (set) Token: 0x060004DF RID: 1247 RVA: 0x00016A03 File Offset: 0x00014C03
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x060004E0 RID: 1248 RVA: 0x00016A18 File Offset: 0x00014C18
			// (set) Token: 0x060004E1 RID: 1249 RVA: 0x00016A43 File Offset: 0x00014C43
			public unsafe static CallSite<Func<CallSite, Type, Object, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001BA RID: 442
			// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00016A58 File Offset: 0x00014C58
			// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00016A83 File Offset: 0x00014C83
			public unsafe static CallSite<Action<CallSite, Object, SchemaProcessorContext>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Action<CallSite, Object, SchemaProcessorContext>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__28.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002F7 RID: 759
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040002F8 RID: 760
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040002F9 RID: 761
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040002FA RID: 762
			private static readonly IntPtr NativeFieldInfoPtr___p__3;
		}

		// Token: 0x02000060 RID: 96
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__33")]
		public static class __o__33 : Object
		{
			// Token: 0x060004E4 RID: 1252 RVA: 0x00016A98 File Offset: 0x00014C98
			// Note: this type is marked as 'beforefieldinit'.
			static __o__33()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__33");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr);
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__33>.NativeClassPtr, "<>p__9");
			}

			// Token: 0x060004E5 RID: 1253 RVA: 0x00002344 File Offset: 0x00000544
			public __o__33(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001BB RID: 443
			// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00016B8C File Offset: 0x00014D8C
			// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00016BB7 File Offset: 0x00014DB7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001BC RID: 444
			// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00016BCC File Offset: 0x00014DCC
			// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00016BF7 File Offset: 0x00014DF7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001BD RID: 445
			// (get) Token: 0x060004EA RID: 1258 RVA: 0x00016C0C File Offset: 0x00014E0C
			// (set) Token: 0x060004EB RID: 1259 RVA: 0x00016C37 File Offset: 0x00014E37
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001BE RID: 446
			// (get) Token: 0x060004EC RID: 1260 RVA: 0x00016C4C File Offset: 0x00014E4C
			// (set) Token: 0x060004ED RID: 1261 RVA: 0x00016C77 File Offset: 0x00014E77
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001BF RID: 447
			// (get) Token: 0x060004EE RID: 1262 RVA: 0x00016C8C File Offset: 0x00014E8C
			// (set) Token: 0x060004EF RID: 1263 RVA: 0x00016CB7 File Offset: 0x00014EB7
			public unsafe static CallSite<Action<CallSite, JsonSchemaGenerator, Object, JsonSchemaResolver>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Action<CallSite, JsonSchemaGenerator, Object, JsonSchemaResolver>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00016CCC File Offset: 0x00014ECC
			// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00016CF7 File Offset: 0x00014EF7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00016D0C File Offset: 0x00014F0C
			// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00016D37 File Offset: 0x00014F37
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00016D4C File Offset: 0x00014F4C
			// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00016D77 File Offset: 0x00014F77
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00016D8C File Offset: 0x00014F8C
			// (set) Token: 0x060004F7 RID: 1271 RVA: 0x00016DB7 File Offset: 0x00014FB7
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x060004F8 RID: 1272 RVA: 0x00016DCC File Offset: 0x00014FCC
			// (set) Token: 0x060004F9 RID: 1273 RVA: 0x00016DF7 File Offset: 0x00014FF7
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__33.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002FB RID: 763
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x040002FC RID: 764
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x040002FD RID: 765
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x040002FE RID: 766
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x040002FF RID: 767
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x04000300 RID: 768
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x04000301 RID: 769
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x04000302 RID: 770
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x04000303 RID: 771
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x04000304 RID: 772
			private static readonly IntPtr NativeFieldInfoPtr___p__9;
		}

		// Token: 0x02000061 RID: 97
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__37")]
		public static class __o__37 : Object
		{
			// Token: 0x060004FA RID: 1274 RVA: 0x00016E0C File Offset: 0x0001500C
			// Note: this type is marked as 'beforefieldinit'.
			static __o__37()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__37");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr);
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__9");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__10");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__11");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__12");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__13");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__14");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__15");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__16");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__17");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__18");
				JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__37>.NativeClassPtr, "<>p__19");
			}

			// Token: 0x060004FB RID: 1275 RVA: 0x00002344 File Offset: 0x00000544
			public __o__37(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x060004FC RID: 1276 RVA: 0x00016FC8 File Offset: 0x000151C8
			// (set) Token: 0x060004FD RID: 1277 RVA: 0x00016FF3 File Offset: 0x000151F3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x060004FE RID: 1278 RVA: 0x00017008 File Offset: 0x00015208
			// (set) Token: 0x060004FF RID: 1279 RVA: 0x00017033 File Offset: 0x00015233
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x06000500 RID: 1280 RVA: 0x00017048 File Offset: 0x00015248
			// (set) Token: 0x06000501 RID: 1281 RVA: 0x00017073 File Offset: 0x00015273
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x06000502 RID: 1282 RVA: 0x00017088 File Offset: 0x00015288
			// (set) Token: 0x06000503 RID: 1283 RVA: 0x000170B3 File Offset: 0x000152B3
			public unsafe static CallSite<Func<CallSite, Object, Type>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Type>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x06000504 RID: 1284 RVA: 0x000170C8 File Offset: 0x000152C8
			// (set) Token: 0x06000505 RID: 1285 RVA: 0x000170F3 File Offset: 0x000152F3
			public unsafe static CallSite<Func<CallSite, Type, Object, string, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CA RID: 458
			// (get) Token: 0x06000506 RID: 1286 RVA: 0x00017108 File Offset: 0x00015308
			// (set) Token: 0x06000507 RID: 1287 RVA: 0x00017133 File Offset: 0x00015333
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CB RID: 459
			// (get) Token: 0x06000508 RID: 1288 RVA: 0x00017148 File Offset: 0x00015348
			// (set) Token: 0x06000509 RID: 1289 RVA: 0x00017173 File Offset: 0x00015373
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CC RID: 460
			// (get) Token: 0x0600050A RID: 1290 RVA: 0x00017188 File Offset: 0x00015388
			// (set) Token: 0x0600050B RID: 1291 RVA: 0x000171B3 File Offset: 0x000153B3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CD RID: 461
			// (get) Token: 0x0600050C RID: 1292 RVA: 0x000171C8 File Offset: 0x000153C8
			// (set) Token: 0x0600050D RID: 1293 RVA: 0x000171F3 File Offset: 0x000153F3
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CE RID: 462
			// (get) Token: 0x0600050E RID: 1294 RVA: 0x00017208 File Offset: 0x00015408
			// (set) Token: 0x0600050F RID: 1295 RVA: 0x00017233 File Offset: 0x00015433
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001CF RID: 463
			// (get) Token: 0x06000510 RID: 1296 RVA: 0x00017248 File Offset: 0x00015448
			// (set) Token: 0x06000511 RID: 1297 RVA: 0x00017273 File Offset: 0x00015473
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D0 RID: 464
			// (get) Token: 0x06000512 RID: 1298 RVA: 0x00017288 File Offset: 0x00015488
			// (set) Token: 0x06000513 RID: 1299 RVA: 0x000172B3 File Offset: 0x000154B3
			public unsafe static CallSite<Func<CallSite, Object, int, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, int, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D1 RID: 465
			// (get) Token: 0x06000514 RID: 1300 RVA: 0x000172C8 File Offset: 0x000154C8
			// (set) Token: 0x06000515 RID: 1301 RVA: 0x000172F3 File Offset: 0x000154F3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D2 RID: 466
			// (get) Token: 0x06000516 RID: 1302 RVA: 0x00017308 File Offset: 0x00015508
			// (set) Token: 0x06000517 RID: 1303 RVA: 0x00017333 File Offset: 0x00015533
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D3 RID: 467
			// (get) Token: 0x06000518 RID: 1304 RVA: 0x00017348 File Offset: 0x00015548
			// (set) Token: 0x06000519 RID: 1305 RVA: 0x00017373 File Offset: 0x00015573
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D4 RID: 468
			// (get) Token: 0x0600051A RID: 1306 RVA: 0x00017388 File Offset: 0x00015588
			// (set) Token: 0x0600051B RID: 1307 RVA: 0x000173B3 File Offset: 0x000155B3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D5 RID: 469
			// (get) Token: 0x0600051C RID: 1308 RVA: 0x000173C8 File Offset: 0x000155C8
			// (set) Token: 0x0600051D RID: 1309 RVA: 0x000173F3 File Offset: 0x000155F3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x0600051E RID: 1310 RVA: 0x00017408 File Offset: 0x00015608
			// (set) Token: 0x0600051F RID: 1311 RVA: 0x00017433 File Offset: 0x00015633
			public unsafe static CallSite<Func<CallSite, Type, Object, Object, Object>> __p__17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x06000520 RID: 1312 RVA: 0x00017448 File Offset: 0x00015648
			// (set) Token: 0x06000521 RID: 1313 RVA: 0x00017473 File Offset: 0x00015673
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x06000522 RID: 1314 RVA: 0x00017488 File Offset: 0x00015688
			// (set) Token: 0x06000523 RID: 1315 RVA: 0x000174B3 File Offset: 0x000156B3
			public unsafe static CallSite<Func<CallSite, Type, Object, Object>> __p__19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__37.NativeFieldInfoPtr___p__19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000305 RID: 773
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000306 RID: 774
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x04000307 RID: 775
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x04000308 RID: 776
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x04000309 RID: 777
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x0400030A RID: 778
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x0400030B RID: 779
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x0400030C RID: 780
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x0400030D RID: 781
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x0400030E RID: 782
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x0400030F RID: 783
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x04000310 RID: 784
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x04000311 RID: 785
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x04000312 RID: 786
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x04000313 RID: 787
			private static readonly IntPtr NativeFieldInfoPtr___p__14;

			// Token: 0x04000314 RID: 788
			private static readonly IntPtr NativeFieldInfoPtr___p__15;

			// Token: 0x04000315 RID: 789
			private static readonly IntPtr NativeFieldInfoPtr___p__16;

			// Token: 0x04000316 RID: 790
			private static readonly IntPtr NativeFieldInfoPtr___p__17;

			// Token: 0x04000317 RID: 791
			private static readonly IntPtr NativeFieldInfoPtr___p__18;

			// Token: 0x04000318 RID: 792
			private static readonly IntPtr NativeFieldInfoPtr___p__19;
		}

		// Token: 0x02000062 RID: 98
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__39")]
		public static class __o__39 : Object
		{
			// Token: 0x06000524 RID: 1316 RVA: 0x000174C8 File Offset: 0x000156C8
			// Note: this type is marked as 'beforefieldinit'.
			static __o__39()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__39");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr);
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__9");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__10");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__11");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__12");
				JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__39>.NativeClassPtr, "<>p__13");
			}

			// Token: 0x06000525 RID: 1317 RVA: 0x00002344 File Offset: 0x00000544
			public __o__39(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x06000526 RID: 1318 RVA: 0x0001760C File Offset: 0x0001580C
			// (set) Token: 0x06000527 RID: 1319 RVA: 0x00017637 File Offset: 0x00015837
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x06000528 RID: 1320 RVA: 0x0001764C File Offset: 0x0001584C
			// (set) Token: 0x06000529 RID: 1321 RVA: 0x00017677 File Offset: 0x00015877
			public unsafe static CallSite<Func<CallSite, Object, bool, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DB RID: 475
			// (get) Token: 0x0600052A RID: 1322 RVA: 0x0001768C File Offset: 0x0001588C
			// (set) Token: 0x0600052B RID: 1323 RVA: 0x000176B7 File Offset: 0x000158B7
			public unsafe static CallSite<Func<CallSite, bool, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, bool, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DC RID: 476
			// (get) Token: 0x0600052C RID: 1324 RVA: 0x000176CC File Offset: 0x000158CC
			// (set) Token: 0x0600052D RID: 1325 RVA: 0x000176F7 File Offset: 0x000158F7
			public unsafe static CallSite<Func<CallSite, Object, bool, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DD RID: 477
			// (get) Token: 0x0600052E RID: 1326 RVA: 0x0001770C File Offset: 0x0001590C
			// (set) Token: 0x0600052F RID: 1327 RVA: 0x00017737 File Offset: 0x00015937
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DE RID: 478
			// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001774C File Offset: 0x0001594C
			// (set) Token: 0x06000531 RID: 1329 RVA: 0x00017777 File Offset: 0x00015977
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001DF RID: 479
			// (get) Token: 0x06000532 RID: 1330 RVA: 0x0001778C File Offset: 0x0001598C
			// (set) Token: 0x06000533 RID: 1331 RVA: 0x000177B7 File Offset: 0x000159B7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E0 RID: 480
			// (get) Token: 0x06000534 RID: 1332 RVA: 0x000177CC File Offset: 0x000159CC
			// (set) Token: 0x06000535 RID: 1333 RVA: 0x000177F7 File Offset: 0x000159F7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001780C File Offset: 0x00015A0C
			// (set) Token: 0x06000537 RID: 1335 RVA: 0x00017837 File Offset: 0x00015A37
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x06000538 RID: 1336 RVA: 0x0001784C File Offset: 0x00015A4C
			// (set) Token: 0x06000539 RID: 1337 RVA: 0x00017877 File Offset: 0x00015A77
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001788C File Offset: 0x00015A8C
			// (set) Token: 0x0600053B RID: 1339 RVA: 0x000178B7 File Offset: 0x00015AB7
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x0600053C RID: 1340 RVA: 0x000178CC File Offset: 0x00015ACC
			// (set) Token: 0x0600053D RID: 1341 RVA: 0x000178F7 File Offset: 0x00015AF7
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001790C File Offset: 0x00015B0C
			// (set) Token: 0x0600053F RID: 1343 RVA: 0x00017937 File Offset: 0x00015B37
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001794C File Offset: 0x00015B4C
			// (set) Token: 0x06000541 RID: 1345 RVA: 0x00017977 File Offset: 0x00015B77
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__39.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000319 RID: 793
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x0400031A RID: 794
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x0400031B RID: 795
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x0400031C RID: 796
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x0400031D RID: 797
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x0400031E RID: 798
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x0400031F RID: 799
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x04000320 RID: 800
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x04000321 RID: 801
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x04000322 RID: 802
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x04000323 RID: 803
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x04000324 RID: 804
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x04000325 RID: 805
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x04000326 RID: 806
			private static readonly IntPtr NativeFieldInfoPtr___p__13;
		}

		// Token: 0x02000063 RID: 99
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__40")]
		public static class __o__40 : Object
		{
			// Token: 0x06000542 RID: 1346 RVA: 0x0001798C File Offset: 0x00015B8C
			// Note: this type is marked as 'beforefieldinit'.
			static __o__40()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__40>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__40");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__40>.NativeClassPtr);
				JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__40>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__40>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__40>.NativeClassPtr, "<>p__2");
			}

			// Token: 0x06000543 RID: 1347 RVA: 0x00002344 File Offset: 0x00000544
			public __o__40(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E7 RID: 487
			// (get) Token: 0x06000544 RID: 1348 RVA: 0x000179F4 File Offset: 0x00015BF4
			// (set) Token: 0x06000545 RID: 1349 RVA: 0x00017A1F File Offset: 0x00015C1F
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E8 RID: 488
			// (get) Token: 0x06000546 RID: 1350 RVA: 0x00017A34 File Offset: 0x00015C34
			// (set) Token: 0x06000547 RID: 1351 RVA: 0x00017A5F File Offset: 0x00015C5F
			public unsafe static CallSite<Func<CallSite, bool, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, bool, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x06000548 RID: 1352 RVA: 0x00017A74 File Offset: 0x00015C74
			// (set) Token: 0x06000549 RID: 1353 RVA: 0x00017A9F File Offset: 0x00015C9F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__40.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000327 RID: 807
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000328 RID: 808
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x04000329 RID: 809
			private static readonly IntPtr NativeFieldInfoPtr___p__2;
		}

		// Token: 0x02000064 RID: 100
		[ObfuscatedName("NJsonSchema.Generation.JsonSchemaGenerator/<>o__44")]
		public static class __o__44 : Object
		{
			// Token: 0x0600054A RID: 1354 RVA: 0x00017AB4 File Offset: 0x00015CB4
			// Note: this type is marked as 'beforefieldinit'.
			static __o__44()
			{
				Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr, "<>o__44");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr);
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__0");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__1");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__2");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__3");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__4");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__5");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__6");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__7");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__8");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__9");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__10");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__11");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__12");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__13");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__14");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__15");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__16");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__17");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__18");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__19");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__20");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__21");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__22");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__23");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__24");
				JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaGenerator.__o__44>.NativeClassPtr, "<>p__25");
			}

			// Token: 0x0600054B RID: 1355 RVA: 0x00002344 File Offset: 0x00000544
			public __o__44(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001EA RID: 490
			// (get) Token: 0x0600054C RID: 1356 RVA: 0x00017CE8 File Offset: 0x00015EE8
			// (set) Token: 0x0600054D RID: 1357 RVA: 0x00017D13 File Offset: 0x00015F13
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EB RID: 491
			// (get) Token: 0x0600054E RID: 1358 RVA: 0x00017D28 File Offset: 0x00015F28
			// (set) Token: 0x0600054F RID: 1359 RVA: 0x00017D53 File Offset: 0x00015F53
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EC RID: 492
			// (get) Token: 0x06000550 RID: 1360 RVA: 0x00017D68 File Offset: 0x00015F68
			// (set) Token: 0x06000551 RID: 1361 RVA: 0x00017D93 File Offset: 0x00015F93
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001ED RID: 493
			// (get) Token: 0x06000552 RID: 1362 RVA: 0x00017DA8 File Offset: 0x00015FA8
			// (set) Token: 0x06000553 RID: 1363 RVA: 0x00017DD3 File Offset: 0x00015FD3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EE RID: 494
			// (get) Token: 0x06000554 RID: 1364 RVA: 0x00017DE8 File Offset: 0x00015FE8
			// (set) Token: 0x06000555 RID: 1365 RVA: 0x00017E13 File Offset: 0x00016013
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EF RID: 495
			// (get) Token: 0x06000556 RID: 1366 RVA: 0x00017E28 File Offset: 0x00016028
			// (set) Token: 0x06000557 RID: 1367 RVA: 0x00017E53 File Offset: 0x00016053
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x00017E68 File Offset: 0x00016068
			// (set) Token: 0x06000559 RID: 1369 RVA: 0x00017E93 File Offset: 0x00016093
			public unsafe static CallSite<Func<CallSite, Object, Type, Object>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F1 RID: 497
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x00017EA8 File Offset: 0x000160A8
			// (set) Token: 0x0600055B RID: 1371 RVA: 0x00017ED3 File Offset: 0x000160D3
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x00017EE8 File Offset: 0x000160E8
			// (set) Token: 0x0600055D RID: 1373 RVA: 0x00017F13 File Offset: 0x00016113
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F3 RID: 499
			// (get) Token: 0x0600055E RID: 1374 RVA: 0x00017F28 File Offset: 0x00016128
			// (set) Token: 0x0600055F RID: 1375 RVA: 0x00017F53 File Offset: 0x00016153
			public unsafe static CallSite<Func<CallSite, Type, Object, Type, Object>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F4 RID: 500
			// (get) Token: 0x06000560 RID: 1376 RVA: 0x00017F68 File Offset: 0x00016168
			// (set) Token: 0x06000561 RID: 1377 RVA: 0x00017F93 File Offset: 0x00016193
			public unsafe static CallSite<Func<CallSite, Object, double>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, double>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F5 RID: 501
			// (get) Token: 0x06000562 RID: 1378 RVA: 0x00017FA8 File Offset: 0x000161A8
			// (set) Token: 0x06000563 RID: 1379 RVA: 0x00017FD3 File Offset: 0x000161D3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F6 RID: 502
			// (get) Token: 0x06000564 RID: 1380 RVA: 0x00017FE8 File Offset: 0x000161E8
			// (set) Token: 0x06000565 RID: 1381 RVA: 0x00018013 File Offset: 0x00016213
			public unsafe static CallSite<Func<CallSite, Type, Object, Type, Object>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F7 RID: 503
			// (get) Token: 0x06000566 RID: 1382 RVA: 0x00018028 File Offset: 0x00016228
			// (set) Token: 0x06000567 RID: 1383 RVA: 0x00018053 File Offset: 0x00016253
			public unsafe static CallSite<Func<CallSite, Object, Decimal>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Decimal>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F8 RID: 504
			// (get) Token: 0x06000568 RID: 1384 RVA: 0x00018068 File Offset: 0x00016268
			// (set) Token: 0x06000569 RID: 1385 RVA: 0x00018093 File Offset: 0x00016293
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F9 RID: 505
			// (get) Token: 0x0600056A RID: 1386 RVA: 0x000180A8 File Offset: 0x000162A8
			// (set) Token: 0x0600056B RID: 1387 RVA: 0x000180D3 File Offset: 0x000162D3
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FA RID: 506
			// (get) Token: 0x0600056C RID: 1388 RVA: 0x000180E8 File Offset: 0x000162E8
			// (set) Token: 0x0600056D RID: 1389 RVA: 0x00018113 File Offset: 0x00016313
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FB RID: 507
			// (get) Token: 0x0600056E RID: 1390 RVA: 0x00018128 File Offset: 0x00016328
			// (set) Token: 0x0600056F RID: 1391 RVA: 0x00018153 File Offset: 0x00016353
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FC RID: 508
			// (get) Token: 0x06000570 RID: 1392 RVA: 0x00018168 File Offset: 0x00016368
			// (set) Token: 0x06000571 RID: 1393 RVA: 0x00018193 File Offset: 0x00016393
			public unsafe static CallSite<Func<CallSite, Object, Type, Object>> __p__18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FD RID: 509
			// (get) Token: 0x06000572 RID: 1394 RVA: 0x000181A8 File Offset: 0x000163A8
			// (set) Token: 0x06000573 RID: 1395 RVA: 0x000181D3 File Offset: 0x000163D3
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FE RID: 510
			// (get) Token: 0x06000574 RID: 1396 RVA: 0x000181E8 File Offset: 0x000163E8
			// (set) Token: 0x06000575 RID: 1397 RVA: 0x00018213 File Offset: 0x00016413
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001FF RID: 511
			// (get) Token: 0x06000576 RID: 1398 RVA: 0x00018228 File Offset: 0x00016428
			// (set) Token: 0x06000577 RID: 1399 RVA: 0x00018253 File Offset: 0x00016453
			public unsafe static CallSite<Func<CallSite, Type, Object, Type, Object>> __p__21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000200 RID: 512
			// (get) Token: 0x06000578 RID: 1400 RVA: 0x00018268 File Offset: 0x00016468
			// (set) Token: 0x06000579 RID: 1401 RVA: 0x00018293 File Offset: 0x00016493
			public unsafe static CallSite<Func<CallSite, Object, double>> __p__22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, double>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000201 RID: 513
			// (get) Token: 0x0600057A RID: 1402 RVA: 0x000182A8 File Offset: 0x000164A8
			// (set) Token: 0x0600057B RID: 1403 RVA: 0x000182D3 File Offset: 0x000164D3
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000202 RID: 514
			// (get) Token: 0x0600057C RID: 1404 RVA: 0x000182E8 File Offset: 0x000164E8
			// (set) Token: 0x0600057D RID: 1405 RVA: 0x00018313 File Offset: 0x00016513
			public unsafe static CallSite<Func<CallSite, Type, Object, Type, Object>> __p__24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Type, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000203 RID: 515
			// (get) Token: 0x0600057E RID: 1406 RVA: 0x00018328 File Offset: 0x00016528
			// (set) Token: 0x0600057F RID: 1407 RVA: 0x00018353 File Offset: 0x00016553
			public unsafe static CallSite<Func<CallSite, Object, Decimal>> __p__25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Decimal>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSchemaGenerator.__o__44.NativeFieldInfoPtr___p__25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400032A RID: 810
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x0400032B RID: 811
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x0400032C RID: 812
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x0400032D RID: 813
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x0400032E RID: 814
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x0400032F RID: 815
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x04000330 RID: 816
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x04000331 RID: 817
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x04000332 RID: 818
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x04000333 RID: 819
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x04000334 RID: 820
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x04000335 RID: 821
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x04000336 RID: 822
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x04000337 RID: 823
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x04000338 RID: 824
			private static readonly IntPtr NativeFieldInfoPtr___p__14;

			// Token: 0x04000339 RID: 825
			private static readonly IntPtr NativeFieldInfoPtr___p__15;

			// Token: 0x0400033A RID: 826
			private static readonly IntPtr NativeFieldInfoPtr___p__16;

			// Token: 0x0400033B RID: 827
			private static readonly IntPtr NativeFieldInfoPtr___p__17;

			// Token: 0x0400033C RID: 828
			private static readonly IntPtr NativeFieldInfoPtr___p__18;

			// Token: 0x0400033D RID: 829
			private static readonly IntPtr NativeFieldInfoPtr___p__19;

			// Token: 0x0400033E RID: 830
			private static readonly IntPtr NativeFieldInfoPtr___p__20;

			// Token: 0x0400033F RID: 831
			private static readonly IntPtr NativeFieldInfoPtr___p__21;

			// Token: 0x04000340 RID: 832
			private static readonly IntPtr NativeFieldInfoPtr___p__22;

			// Token: 0x04000341 RID: 833
			private static readonly IntPtr NativeFieldInfoPtr___p__23;

			// Token: 0x04000342 RID: 834
			private static readonly IntPtr NativeFieldInfoPtr___p__24;

			// Token: 0x04000343 RID: 835
			private static readonly IntPtr NativeFieldInfoPtr___p__25;
		}

		// Token: 0x02000065 RID: 101
		private sealed class MethodInfoStoreGeneric_Generate_Public_TSchemaType_Type_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x04000344 RID: 836
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_TSchemaType_Type_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000066 RID: 102
		private sealed class MethodInfoStoreGeneric_Generate_Public_TSchemaType_ContextualType_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x04000345 RID: 837
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_TSchemaType_ContextualType_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000067 RID: 103
		private sealed class MethodInfoStoreGeneric_Generate_Public_Virtual_New_Void_TSchemaType_ContextualType_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x04000346 RID: 838
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_Generate_Public_Virtual_New_Void_TSchemaType_ContextualType_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000068 RID: 104
		private sealed class MethodInfoStoreGeneric_GenerateWithReference_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0<TSchemaType>
		{
			// Token: 0x04000347 RID: 839
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateWithReference_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000069 RID: 105
		private sealed class MethodInfoStoreGeneric_GenerateWithReferenceAndNullability_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0<TSchemaType>
		{
			// Token: 0x04000348 RID: 840
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateWithReferenceAndNullability_Public_TSchemaType_ContextualType_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006A RID: 106
		private sealed class MethodInfoStoreGeneric_GenerateWithReferenceAndNullability_Public_Virtual_New_TSchemaType_ContextualType_Boolean_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0<TSchemaType>
		{
			// Token: 0x04000349 RID: 841
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateWithReferenceAndNullability_Public_Virtual_New_TSchemaType_ContextualType_Boolean_JsonSchemaResolver_Action_2_TSchemaType_JsonSchema_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006B RID: 107
		private sealed class MethodInfoStoreGeneric_GenerateArray_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x0400034A RID: 842
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateArray_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006C RID: 108
		private sealed class MethodInfoStoreGeneric_GenerateDictionary_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x0400034B RID: 843
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateDictionary_Protected_Virtual_New_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006D RID: 109
		private sealed class MethodInfoStoreGeneric_GenerateDictionaryValueSchema_Private_TSchema_JsonSchemaResolver_ContextualType_0<TSchema>
		{
			// Token: 0x0400034C RID: 844
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateDictionaryValueSchema_Private_TSchema_JsonSchemaResolver_ContextualType_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchema>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006E RID: 110
		private sealed class MethodInfoStoreGeneric_ApplyAdditionalProperties_Private_Void_TSchemaType_Type_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x0400034D RID: 845
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_ApplyAdditionalProperties_Private_Void_TSchemaType_Type_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x0200006F RID: 111
		private sealed class MethodInfoStoreGeneric_TryHandleSpecialTypes_Private_Boolean_TSchemaType_ContextualType_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x0400034E RID: 846
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_TryHandleSpecialTypes_Private_Boolean_TSchemaType_ContextualType_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000070 RID: 112
		private sealed class MethodInfoStoreGeneric_GenerateEnum_Private_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0<TSchemaType>
		{
			// Token: 0x0400034F RID: 847
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_GenerateEnum_Private_Void_TSchemaType_JsonTypeDescription_JsonSchemaResolver_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}

		// Token: 0x02000071 RID: 113
		private sealed class MethodInfoStoreGeneric_ApplyTypeExtensionDataAttributes_Private_Void_TSchemaType_ContextualType_0<TSchemaType>
		{
			// Token: 0x04000350 RID: 848
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonSchemaGenerator.NativeMethodInfoPtr_ApplyTypeExtensionDataAttributes_Private_Void_TSchemaType_ContextualType_0, Il2CppClassPointerStore<JsonSchemaGenerator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSchemaType>.NativeClassPtr)) }))));
		}
	}
}
