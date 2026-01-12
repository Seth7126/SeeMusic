using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NJsonSchema
{
	// Token: 0x0200000F RID: 15
	public sealed class ExtensionDataDeserializationConverter : JsonConverter
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00003280 File Offset: 0x00001480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070969, XrefRangeEnd = 1070971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Object ReadJson(JsonReader reader, Type objectType, Object existingValue, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003338 File Offset: 0x00001538
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanConvert(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000033A0 File Offset: 0x000015A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070971, XrefRangeEnd = 1070977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteJson(JsonWriter writer, Object value, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x0000342C File Offset: 0x0000162C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070977, XrefRangeEnd = 1070996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeserializeExtensionDataSchemas(IJsonExtensionObject extensionObject, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(extensionObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.NativeMethodInfoPtr_DeserializeExtensionDataSchemas_Internal_Void_IJsonExtensionObject_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000034A0 File Offset: 0x000016A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1071027, RefRangeEnd = 1071029, XrefRangeStart = 1070996, XrefRangeEnd = 1071027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object TryDeserializeValueSchemas(Object value, JsonSerializer serializer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serializer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.NativeMethodInfoPtr_TryDeserializeValueSchemas_Private_Object_Object_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003528 File Offset: 0x00001728
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionDataDeserializationConverter()
		{
			Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "ExtensionDataDeserializationConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr);
			ExtensionDataDeserializationConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr, 100663326);
			ExtensionDataDeserializationConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr, 100663327);
			ExtensionDataDeserializationConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr, 100663328);
			ExtensionDataDeserializationConverter.NativeMethodInfoPtr_DeserializeExtensionDataSchemas_Internal_Void_IJsonExtensionObject_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr, 100663329);
			ExtensionDataDeserializationConverter.NativeMethodInfoPtr_TryDeserializeValueSchemas_Private_Object_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr, 100663330);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000035BC File Offset: 0x000017BC
		public ExtensionDataDeserializationConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeExtensionDataSchemas_Internal_Void_IJsonExtensionObject_JsonSerializer_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_TryDeserializeValueSchemas_Private_Object_Object_JsonSerializer_0;

		// Token: 0x02000010 RID: 16
		[ObfuscatedName("NJsonSchema.ExtensionDataDeserializationConverter/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedExJsseUnique : Object
		{
			// Token: 0x06000045 RID: 69 RVA: 0x000035C8 File Offset: 0x000017C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedExJsseUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000046 RID: 70 RVA: 0x00003614 File Offset: 0x00001814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070919, XrefRangeEnd = 1070969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _TryDeserializeValueSchemas_b__0(JToken i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeMethodInfoPtr__TryDeserializeValueSchemas_b__0_Internal_Object_JToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000047 RID: 71 RVA: 0x00003684 File Offset: 0x00001884
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedExJsseUnique()
			{
				Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExtensionDataDeserializationConverter>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr);
				ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeFieldInfoPtr_field_Public_ExtensionDataDeserializationConverter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr, "<>4__this");
				ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeFieldInfoPtr_serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr, "serializer");
				ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr, 100663331);
				ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeMethodInfoPtr__TryDeserializeValueSchemas_b__0_Internal_Object_JToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique>.NativeClassPtr, 100663332);
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedExJsseUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000049 RID: 73 RVA: 0x00003700 File Offset: 0x00001900
			// (set) Token: 0x0600004A RID: 74 RVA: 0x00003734 File Offset: 0x00001934
			public unsafe ExtensionDataDeserializationConverter field_Public_ExtensionDataDeserializationConverter_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeFieldInfoPtr_field_Public_ExtensionDataDeserializationConverter_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExtensionDataDeserializationConverter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeFieldInfoPtr_field_Public_ExtensionDataDeserializationConverter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600004B RID: 75 RVA: 0x0000375C File Offset: 0x0000195C
			// (set) Token: 0x0600004C RID: 76 RVA: 0x00003790 File Offset: 0x00001990
			public unsafe JsonSerializer serializer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeFieldInfoPtr_serializer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExtensionDataDeserializationConverter.ObjectCompilerGeneratedNPrivateSealedExJsseUnique.NativeFieldInfoPtr_serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ExtensionDataDeserializationConverter_0;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeFieldInfoPtr_serializer;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeMethodInfoPtr__TryDeserializeValueSchemas_b__0_Internal_Object_JToken_0;
		}
	}
}
