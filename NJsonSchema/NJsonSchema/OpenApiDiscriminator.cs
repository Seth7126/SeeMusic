using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace NJsonSchema
{
	// Token: 0x02000021 RID: 33
	public class OpenApiDiscriminator : Object
	{
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060001AE RID: 430 RVA: 0x0000A360 File Offset: 0x00008560
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000A3AC File Offset: 0x000085AC
		public unsafe string PropertyName
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x0000A408 File Offset: 0x00008608
		public unsafe IDictionary<string, JsonSchema> Mapping
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr_get_Mapping_Public_get_IDictionary_2_String_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, JsonSchema>>(intPtr3) : null;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x0000A460 File Offset: 0x00008660
		// (set) Token: 0x060001B2 RID: 434 RVA: 0x0000A4B8 File Offset: 0x000086B8
		public unsafe Object JsonInheritanceConverter
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr_get_JsonInheritanceConverter_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr_set_JsonInheritanceConverter_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A514 File Offset: 0x00008714
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1072428, RefRangeEnd = 1072429, XrefRangeStart = 1072398, XrefRangeEnd = 1072428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddMapping(Type type, JsonSchema schema)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(schema);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr_AddMapping_Public_Void_Type_JsonSchema_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000A588 File Offset: 0x00008788
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1072438, RefRangeEnd = 1072440, XrefRangeStart = 1072429, XrefRangeEnd = 1072438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OpenApiDiscriminator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000A5D4 File Offset: 0x000087D4
		// Note: this type is marked as 'beforefieldinit'.
		static OpenApiDiscriminator()
		{
			Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "OpenApiDiscriminator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr);
			OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, "<PropertyName>k__BackingField");
			OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_IDictionary_2_String_JsonSchema_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, "<Mapping>k__BackingField");
			OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, "<JsonInheritanceConverter>k__BackingField");
			OpenApiDiscriminator.NativeMethodInfoPtr_get_PropertyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663500);
			OpenApiDiscriminator.NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663501);
			OpenApiDiscriminator.NativeMethodInfoPtr_get_Mapping_Public_get_IDictionary_2_String_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663502);
			OpenApiDiscriminator.NativeMethodInfoPtr_get_JsonInheritanceConverter_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663503);
			OpenApiDiscriminator.NativeMethodInfoPtr_set_JsonInheritanceConverter_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663504);
			OpenApiDiscriminator.NativeMethodInfoPtr_AddMapping_Public_Void_Type_JsonSchema_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663505);
			OpenApiDiscriminator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, 100663506);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00002344 File Offset: 0x00000544
		public OpenApiDiscriminator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000A6CC File Offset: 0x000088CC
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x0000A6F5 File Offset: 0x000088F5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000A71C File Offset: 0x0000891C
		// (set) Token: 0x060001BA RID: 442 RVA: 0x0000A750 File Offset: 0x00008950
		public unsafe IDictionary<string, JsonSchema> field_Private_IDictionary_2_String_JsonSchema_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_IDictionary_2_String_JsonSchema_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, JsonSchema>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_IDictionary_2_String_JsonSchema_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000A778 File Offset: 0x00008978
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000A7AC File Offset: 0x000089AC
		public unsafe Object field_Private_Object_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_Object_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OpenApiDiscriminator.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_JsonSchema_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_get_PropertyName_Public_get_String_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_set_PropertyName_Public_set_Void_String_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_get_Mapping_Public_get_IDictionary_2_String_JsonSchema_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_get_JsonInheritanceConverter_Public_get_Object_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_set_JsonInheritanceConverter_Public_set_Void_Object_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_AddMapping_Public_Void_Type_JsonSchema_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000022 RID: 34
		public sealed class DiscriminatorMappingConverter : JsonConverter
		{
			// Token: 0x060001BD RID: 445 RVA: 0x0000A7D4 File Offset: 0x000089D4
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.DiscriminatorMappingConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001BE RID: 446 RVA: 0x0000A83C File Offset: 0x00008A3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072349, XrefRangeEnd = 1072385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.DiscriminatorMappingConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}

			// Token: 0x060001BF RID: 447 RVA: 0x0000A8F4 File Offset: 0x00008AF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1072385, XrefRangeEnd = 1072398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OpenApiDiscriminator.DiscriminatorMappingConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C0 RID: 448 RVA: 0x0000A980 File Offset: 0x00008B80
			// Note: this type is marked as 'beforefieldinit'.
			static DiscriminatorMappingConverter()
			{
				Il2CppClassPointerStore<OpenApiDiscriminator.DiscriminatorMappingConverter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, "DiscriminatorMappingConverter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OpenApiDiscriminator.DiscriminatorMappingConverter>.NativeClassPtr);
				OpenApiDiscriminator.DiscriminatorMappingConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator.DiscriminatorMappingConverter>.NativeClassPtr, 100663507);
				OpenApiDiscriminator.DiscriminatorMappingConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator.DiscriminatorMappingConverter>.NativeClassPtr, 100663508);
				OpenApiDiscriminator.DiscriminatorMappingConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OpenApiDiscriminator.DiscriminatorMappingConverter>.NativeClassPtr, 100663509);
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x000035BC File Offset: 0x000017BC
			public DiscriminatorMappingConverter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0;

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0;
		}

		// Token: 0x02000023 RID: 35
		[ObfuscatedName("NJsonSchema.OpenApiDiscriminator/<>o__11")]
		public static class __o__11 : Object
		{
			// Token: 0x060001C2 RID: 450 RVA: 0x0000A9E8 File Offset: 0x00008BE8
			// Note: this type is marked as 'beforefieldinit'.
			static __o__11()
			{
				Il2CppClassPointerStore<OpenApiDiscriminator.__o__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OpenApiDiscriminator>.NativeClassPtr, "<>o__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OpenApiDiscriminator.__o__11>.NativeClassPtr);
				OpenApiDiscriminator.__o__11.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenApiDiscriminator.__o__11>.NativeClassPtr, "<>p__0");
				OpenApiDiscriminator.__o__11.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OpenApiDiscriminator.__o__11>.NativeClassPtr, "<>p__1");
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x00002344 File Offset: 0x00000544
			public __o__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000AA3C File Offset: 0x00008C3C
			// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000AA67 File Offset: 0x00008C67
			public unsafe static CallSite<Func<CallSite, Object, Type, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OpenApiDiscriminator.__o__11.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Type, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OpenApiDiscriminator.__o__11.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000AA7C File Offset: 0x00008C7C
			// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000AAA7 File Offset: 0x00008CA7
			public unsafe static CallSite<Func<CallSite, IDictionary<string, JsonSchema>, Object, JsonSchema, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OpenApiDiscriminator.__o__11.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, IDictionary<string, JsonSchema>, Object, JsonSchema, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OpenApiDiscriminator.__o__11.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000142 RID: 322
			private static readonly IntPtr NativeFieldInfoPtr___p__1;
		}
	}
}
