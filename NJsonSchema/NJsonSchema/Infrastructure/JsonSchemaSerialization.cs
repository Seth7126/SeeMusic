using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace NJsonSchema.Infrastructure
{
	// Token: 0x0200003D RID: 61
	public class JsonSchemaSerialization : Object
	{
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000DD28 File Offset: 0x0000BF28
		// (set) Token: 0x0600028B RID: 651 RVA: 0x0000DD6C File Offset: 0x0000BF6C
		public unsafe static SchemaType CurrentSchemaType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072775, XrefRangeEnd = 1072778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaSerialization.NativeMethodInfoPtr_get_CurrentSchemaType_Public_Static_get_SchemaType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072778, XrefRangeEnd = 1072781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaSerialization.NativeMethodInfoPtr_set_CurrentSchemaType_Private_Static_set_Void_SchemaType_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000DDB4 File Offset: 0x0000BFB4
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		public unsafe static JsonSerializerSettings CurrentSerializerSettings
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072781, XrefRangeEnd = 1072784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaSerialization.NativeMethodInfoPtr_get_CurrentSerializerSettings_Public_Static_get_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072784, XrefRangeEnd = 1072790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaSerialization.NativeMethodInfoPtr_set_CurrentSerializerSettings_Private_Static_set_Void_JsonSerializerSettings_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EA RID: 234
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000DE48 File Offset: 0x0000C048
		public unsafe static bool IsWriting
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072790, XrefRangeEnd = 1072793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaSerialization.NativeMethodInfoPtr_set_IsWriting_Private_Static_set_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000DE90 File Offset: 0x0000C090
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1072830, RefRangeEnd = 1072832, XrefRangeStart = 1072793, XrefRangeEnd = 1072830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToJson(Object obj, SchemaType schemaType, IContractResolver contractResolver, Formatting formatting)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref schemaType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contractResolver);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref formatting;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSchemaSerialization.NativeMethodInfoPtr_ToJson_Public_Static_String_Object_SchemaType_IContractResolver_Formatting_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000DF24 File Offset: 0x0000C124
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSchemaSerialization()
		{
			Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Infrastructure", "JsonSchemaSerialization");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr);
			JsonSchemaSerialization.NativeFieldInfoPtr__currentSchemaType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, "_currentSchemaType");
			JsonSchemaSerialization.NativeFieldInfoPtr__isWriting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, "_isWriting");
			JsonSchemaSerialization.NativeFieldInfoPtr__currentSerializerSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, "_currentSerializerSettings");
			JsonSchemaSerialization.NativeMethodInfoPtr_get_CurrentSchemaType_Public_Static_get_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, 100663572);
			JsonSchemaSerialization.NativeMethodInfoPtr_set_CurrentSchemaType_Private_Static_set_Void_SchemaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, 100663573);
			JsonSchemaSerialization.NativeMethodInfoPtr_get_CurrentSerializerSettings_Public_Static_get_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, 100663574);
			JsonSchemaSerialization.NativeMethodInfoPtr_set_CurrentSerializerSettings_Private_Static_set_Void_JsonSerializerSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, 100663575);
			JsonSchemaSerialization.NativeMethodInfoPtr_set_IsWriting_Private_Static_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, 100663576);
			JsonSchemaSerialization.NativeMethodInfoPtr_ToJson_Public_Static_String_Object_SchemaType_IContractResolver_Formatting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSchemaSerialization>.NativeClassPtr, 100663577);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00002344 File Offset: 0x00000544
		public JsonSchemaSerialization(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000E008 File Offset: 0x0000C208
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000E026 File Offset: 0x0000C226
		public unsafe static SchemaType _currentSchemaType
		{
			get
			{
				SchemaType schemaType;
				IL2CPP.il2cpp_field_static_get_value(JsonSchemaSerialization.NativeFieldInfoPtr__currentSchemaType, (void*)(&schemaType));
				return schemaType;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchemaSerialization.NativeFieldInfoPtr__currentSchemaType, (void*)(&value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000E038 File Offset: 0x0000C238
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000E056 File Offset: 0x0000C256
		public unsafe static bool _isWriting
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(JsonSchemaSerialization.NativeFieldInfoPtr__isWriting, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchemaSerialization.NativeFieldInfoPtr__isWriting, (void*)(&value));
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000E068 File Offset: 0x0000C268
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000E093 File Offset: 0x0000C293
		public unsafe static JsonSerializerSettings _currentSerializerSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonSchemaSerialization.NativeFieldInfoPtr__currentSerializerSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonSchemaSerialization.NativeFieldInfoPtr__currentSerializerSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeFieldInfoPtr__currentSchemaType;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeFieldInfoPtr__isWriting;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr__currentSerializerSettings;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSchemaType_Public_Static_get_SchemaType_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSchemaType_Private_Static_set_Void_SchemaType_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSerializerSettings_Public_Static_get_JsonSerializerSettings_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentSerializerSettings_Private_Static_set_Void_JsonSerializerSettings_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_set_IsWriting_Private_Static_set_Void_Boolean_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_ToJson_Public_Static_String_Object_SchemaType_IContractResolver_Formatting_0;
	}
}
