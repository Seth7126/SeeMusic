using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;

namespace NJsonSchema.Converters
{
	// Token: 0x02000080 RID: 128
	public class JsonInheritanceConverter : JsonConverter
	{
		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0001C7A0 File Offset: 0x0001A9A0
		public unsafe static string DefaultDiscriminatorName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080347, XrefRangeEnd = 1080351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.NativeMethodInfoPtr_get_DefaultDiscriminatorName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001C7DC File Offset: 0x0001A9DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080351, XrefRangeEnd = 1080374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonInheritanceConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001C870 File Offset: 0x0001AA70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080374, XrefRangeEnd = 1080386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanConvert(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonInheritanceConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001C8E4 File Offset: 0x0001AAE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080386, XrefRangeEnd = 1080425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonInheritanceConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001C9A4 File Offset: 0x0001ABA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080425, XrefRangeEnd = 1080446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDiscriminatorValue(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonInheritanceConverter.NativeMethodInfoPtr_GetDiscriminatorValue_Public_Virtual_New_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001CA14 File Offset: 0x0001AC14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080446, XrefRangeEnd = 1080497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Type GetDiscriminatorType(JObject jObject, Type objectType, string discriminatorValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(discriminatorValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), JsonInheritanceConverter.NativeMethodInfoPtr_GetDiscriminatorType_Protected_Virtual_New_Type_JObject_Type_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001CABC File Offset: 0x0001ACBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1080865, RefRangeEnd = 1080866, XrefRangeStart = 1080497, XrefRangeEnd = 1080865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetSubtypeFromKnownTypeAttributes(Type objectType, string discriminator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(discriminator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.NativeMethodInfoPtr_GetSubtypeFromKnownTypeAttributes_Private_Type_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001CB44 File Offset: 0x0001AD44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080866, XrefRangeEnd = 1080884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetObjectSubtype(Type baseType, string discriminatorName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(discriminatorName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.NativeMethodInfoPtr_GetObjectSubtype_Private_Static_Type_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001CBBC File Offset: 0x0001ADBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080884, XrefRangeEnd = 1080902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetSubtypeDiscriminator(Type objectType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.NativeMethodInfoPtr_GetSubtypeDiscriminator_Private_Static_String_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001CC10 File Offset: 0x0001AE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080902, XrefRangeEnd = 1080904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _ReadJson_b__22_0(JsonProperty p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.NativeMethodInfoPtr__ReadJson_b__22_0_Private_Boolean_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001CC78 File Offset: 0x0001AE78
		// Note: this type is marked as 'beforefieldinit'.
		static JsonInheritanceConverter()
		{
			Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema.Converters", "JsonInheritanceConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr);
			JsonInheritanceConverter.NativeFieldInfoPtr_field_Private_Static_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "<DefaultDiscriminatorName>k__BackingField");
			JsonInheritanceConverter.NativeFieldInfoPtr__baseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "_baseType");
			JsonInheritanceConverter.NativeFieldInfoPtr__discriminatorName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "_discriminatorName");
			JsonInheritanceConverter.NativeFieldInfoPtr__readTypeProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "_readTypeProperty");
			JsonInheritanceConverter.NativeFieldInfoPtr__isReading = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "_isReading");
			JsonInheritanceConverter.NativeFieldInfoPtr__isWriting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "_isWriting");
			JsonInheritanceConverter.NativeMethodInfoPtr_get_DefaultDiscriminatorName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663790);
			JsonInheritanceConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663791);
			JsonInheritanceConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663792);
			JsonInheritanceConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663793);
			JsonInheritanceConverter.NativeMethodInfoPtr_GetDiscriminatorValue_Public_Virtual_New_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663794);
			JsonInheritanceConverter.NativeMethodInfoPtr_GetDiscriminatorType_Protected_Virtual_New_Type_JObject_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663795);
			JsonInheritanceConverter.NativeMethodInfoPtr_GetSubtypeFromKnownTypeAttributes_Private_Type_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663796);
			JsonInheritanceConverter.NativeMethodInfoPtr_GetObjectSubtype_Private_Static_Type_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663797);
			JsonInheritanceConverter.NativeMethodInfoPtr_GetSubtypeDiscriminator_Private_Static_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663798);
			JsonInheritanceConverter.NativeMethodInfoPtr__ReadJson_b__22_0_Private_Boolean_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, 100663800);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x000035BC File Offset: 0x000017BC
		public JsonInheritanceConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001CDE8 File Offset: 0x0001AFE8
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x0001CE08 File Offset: 0x0001B008
		public unsafe static string field_Private_Static_String_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.NativeFieldInfoPtr_field_Private_Static_String_0, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.NativeFieldInfoPtr_field_Private_Static_String_0, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0001CE20 File Offset: 0x0001B020
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0001CE54 File Offset: 0x0001B054
		public unsafe Type _baseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.NativeFieldInfoPtr__baseType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.NativeFieldInfoPtr__baseType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001CE7C File Offset: 0x0001B07C
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0001CEA5 File Offset: 0x0001B0A5
		public unsafe string _discriminatorName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.NativeFieldInfoPtr__discriminatorName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.NativeFieldInfoPtr__discriminatorName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0001CECC File Offset: 0x0001B0CC
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x0001CEF4 File Offset: 0x0001B0F4
		public unsafe bool _readTypeProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.NativeFieldInfoPtr__readTypeProperty);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.NativeFieldInfoPtr__readTypeProperty)) = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001CF18 File Offset: 0x0001B118
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0001CF36 File Offset: 0x0001B136
		public unsafe static bool _isReading
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.NativeFieldInfoPtr__isReading, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.NativeFieldInfoPtr__isReading, (void*)(&value));
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001CF48 File Offset: 0x0001B148
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001CF66 File Offset: 0x0001B166
		public unsafe static bool _isWriting
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.NativeFieldInfoPtr__isWriting, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.NativeFieldInfoPtr__isWriting, (void*)(&value));
			}
		}

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_String_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeFieldInfoPtr__baseType;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeFieldInfoPtr__discriminatorName;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeFieldInfoPtr__readTypeProperty;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeFieldInfoPtr__isReading;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeFieldInfoPtr__isWriting;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultDiscriminatorName_Public_Static_get_String_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_GetDiscriminatorValue_Public_Virtual_New_String_Type_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_GetDiscriminatorType_Protected_Virtual_New_Type_JObject_Type_String_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_GetSubtypeFromKnownTypeAttributes_Private_Type_Type_String_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectSubtype_Private_Static_Type_Type_String_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_GetSubtypeDiscriminator_Private_Static_String_Type_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr__ReadJson_b__22_0_Private_Boolean_JsonProperty_0;

		// Token: 0x02000081 RID: 129
		[ObfuscatedName("NJsonSchema.Converters.JsonInheritanceConverter/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique : Object
		{
			// Token: 0x06000685 RID: 1669 RVA: 0x0001CF78 File Offset: 0x0001B178
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000686 RID: 1670 RVA: 0x0001CFC4 File Offset: 0x0001B1C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080337, XrefRangeEnd = 1080342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSubtypeFromKnownTypeAttributes_b__25_0(Object a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__GetSubtypeFromKnownTypeAttributes_b__25_0_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000687 RID: 1671 RVA: 0x0001D02C File Offset: 0x0001B22C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique()
			{
				Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr);
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, "<>9");
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, "<>9__25_0");
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, 100663802);
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeMethodInfoPtr__GetSubtypeFromKnownTypeAttributes_b__25_0_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>.NativeClassPtr, 100663803);
			}

			// Token: 0x06000688 RID: 1672 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026A RID: 618
			// (get) Token: 0x06000689 RID: 1673 RVA: 0x0001D0A8 File Offset: 0x0001B2A8
			// (set) Token: 0x0600068A RID: 1674 RVA: 0x0001D0D3 File Offset: 0x0001B2D3
			public unsafe static JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026B RID: 619
			// (get) Token: 0x0600068B RID: 1675 RVA: 0x0001D0E8 File Offset: 0x0001B2E8
			// (set) Token: 0x0600068C RID: 1676 RVA: 0x0001D113 File Offset: 0x0001B313
			public unsafe static Func<Object, bool> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedObFu2BoObUnique.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003F9 RID: 1017
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003FA RID: 1018
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x040003FB RID: 1019
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003FC RID: 1020
			private static readonly IntPtr NativeMethodInfoPtr__GetSubtypeFromKnownTypeAttributes_b__25_0_Internal_Boolean_Object_0;
		}

		// Token: 0x02000082 RID: 130
		[ObfuscatedName("NJsonSchema.Converters.JsonInheritanceConverter/<>c__DisplayClass26_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStdiUnique : Object
		{
			// Token: 0x0600068D RID: 1677 RVA: 0x0001D128 File Offset: 0x0001B328
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStdiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600068E RID: 1678 RVA: 0x0001D174 File Offset: 0x0001B374
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetObjectSubtype_b__0(JsonInheritanceAttribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeMethodInfoPtr__GetObjectSubtype_b__0_Internal_Boolean_JsonInheritanceAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600068F RID: 1679 RVA: 0x0001D1DC File Offset: 0x0001B3DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStdiUnique()
			{
				Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "<>c__DisplayClass26_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique>.NativeClassPtr);
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeFieldInfoPtr_discriminatorName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique>.NativeClassPtr, "discriminatorName");
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique>.NativeClassPtr, 100663804);
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeMethodInfoPtr__GetObjectSubtype_b__0_Internal_Boolean_JsonInheritanceAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique>.NativeClassPtr, 100663805);
			}

			// Token: 0x06000690 RID: 1680 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedStdiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026C RID: 620
			// (get) Token: 0x06000691 RID: 1681 RVA: 0x0001D244 File Offset: 0x0001B444
			// (set) Token: 0x06000692 RID: 1682 RVA: 0x0001D26D File Offset: 0x0001B46D
			public unsafe string discriminatorName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeFieldInfoPtr_discriminatorName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedStdiUnique.NativeFieldInfoPtr_discriminatorName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040003FD RID: 1021
			private static readonly IntPtr NativeFieldInfoPtr_discriminatorName;

			// Token: 0x040003FE RID: 1022
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003FF RID: 1023
			private static readonly IntPtr NativeMethodInfoPtr__GetObjectSubtype_b__0_Internal_Boolean_JsonInheritanceAttribute_0;
		}

		// Token: 0x02000083 RID: 131
		[ObfuscatedName("NJsonSchema.Converters.JsonInheritanceConverter/<>c__DisplayClass27_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTyobUnique : Object
		{
			// Token: 0x06000693 RID: 1683 RVA: 0x0001D294 File Offset: 0x0001B494
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTyobUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000694 RID: 1684 RVA: 0x0001D2E0 File Offset: 0x0001B4E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1080342, XrefRangeEnd = 1080347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSubtypeDiscriminator_b__0(JsonInheritanceAttribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeMethodInfoPtr__GetSubtypeDiscriminator_b__0_Internal_Boolean_JsonInheritanceAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000695 RID: 1685 RVA: 0x0001D348 File Offset: 0x0001B548
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTyobUnique()
			{
				Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique>.NativeClassPtr);
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeFieldInfoPtr_objectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique>.NativeClassPtr, "objectType");
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique>.NativeClassPtr, 100663806);
				JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeMethodInfoPtr__GetSubtypeDiscriminator_b__0_Internal_Boolean_JsonInheritanceAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique>.NativeClassPtr, 100663807);
			}

			// Token: 0x06000696 RID: 1686 RVA: 0x00002344 File Offset: 0x00000544
			public ObjectCompilerGeneratedNPrivateSealedTyobUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026D RID: 621
			// (get) Token: 0x06000697 RID: 1687 RVA: 0x0001D3B0 File Offset: 0x0001B5B0
			// (set) Token: 0x06000698 RID: 1688 RVA: 0x0001D3E4 File Offset: 0x0001B5E4
			public unsafe Type objectType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeFieldInfoPtr_objectType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonInheritanceConverter.ObjectCompilerGeneratedNPrivateSealedTyobUnique.NativeFieldInfoPtr_objectType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000400 RID: 1024
			private static readonly IntPtr NativeFieldInfoPtr_objectType;

			// Token: 0x04000401 RID: 1025
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000402 RID: 1026
			private static readonly IntPtr NativeMethodInfoPtr__GetSubtypeDiscriminator_b__0_Internal_Boolean_JsonInheritanceAttribute_0;
		}

		// Token: 0x02000084 RID: 132
		[ObfuscatedName("NJsonSchema.Converters.JsonInheritanceConverter/<>o__25")]
		public static class __o__25 : Object
		{
			// Token: 0x06000699 RID: 1689 RVA: 0x0001D40C File Offset: 0x0001B60C
			// Note: this type is marked as 'beforefieldinit'.
			static __o__25()
			{
				Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonInheritanceConverter>.NativeClassPtr, "<>o__25");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr);
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__0");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__1");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__2");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__3");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__4");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__5");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__6");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__7");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__8");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__9");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__10");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__11");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__12");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__13");
				JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonInheritanceConverter.__o__25>.NativeClassPtr, "<>p__14");
			}

			// Token: 0x0600069A RID: 1690 RVA: 0x00002344 File Offset: 0x00000544
			public __o__25(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700026E RID: 622
			// (get) Token: 0x0600069B RID: 1691 RVA: 0x0001D564 File Offset: 0x0001B764
			// (set) Token: 0x0600069C RID: 1692 RVA: 0x0001D58F File Offset: 0x0001B78F
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700026F RID: 623
			// (get) Token: 0x0600069D RID: 1693 RVA: 0x0001D5A4 File Offset: 0x0001B7A4
			// (set) Token: 0x0600069E RID: 1694 RVA: 0x0001D5CF File Offset: 0x0001B7CF
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000270 RID: 624
			// (get) Token: 0x0600069F RID: 1695 RVA: 0x0001D5E4 File Offset: 0x0001B7E4
			// (set) Token: 0x060006A0 RID: 1696 RVA: 0x0001D60F File Offset: 0x0001B80F
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000271 RID: 625
			// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0001D624 File Offset: 0x0001B824
			// (set) Token: 0x060006A2 RID: 1698 RVA: 0x0001D64F File Offset: 0x0001B84F
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000272 RID: 626
			// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0001D664 File Offset: 0x0001B864
			// (set) Token: 0x060006A4 RID: 1700 RVA: 0x0001D68F File Offset: 0x0001B88F
			public unsafe static CallSite<Func<CallSite, Object, string, Object>> __p__4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000273 RID: 627
			// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
			// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0001D6CF File Offset: 0x0001B8CF
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000274 RID: 628
			// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0001D6E4 File Offset: 0x0001B8E4
			// (set) Token: 0x060006A8 RID: 1704 RVA: 0x0001D70F File Offset: 0x0001B90F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000275 RID: 629
			// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0001D724 File Offset: 0x0001B924
			// (set) Token: 0x060006AA RID: 1706 RVA: 0x0001D74F File Offset: 0x0001B94F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000276 RID: 630
			// (get) Token: 0x060006AB RID: 1707 RVA: 0x0001D764 File Offset: 0x0001B964
			// (set) Token: 0x060006AC RID: 1708 RVA: 0x0001D78F File Offset: 0x0001B98F
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000277 RID: 631
			// (get) Token: 0x060006AD RID: 1709 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
			// (set) Token: 0x060006AE RID: 1710 RVA: 0x0001D7CF File Offset: 0x0001B9CF
			public unsafe static CallSite<Func<CallSite, Object, Type>> __p__9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Type>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000278 RID: 632
			// (get) Token: 0x060006AF RID: 1711 RVA: 0x0001D7E4 File Offset: 0x0001B9E4
			// (set) Token: 0x060006B0 RID: 1712 RVA: 0x0001D80F File Offset: 0x0001BA0F
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000279 RID: 633
			// (get) Token: 0x060006B1 RID: 1713 RVA: 0x0001D824 File Offset: 0x0001BA24
			// (set) Token: 0x060006B2 RID: 1714 RVA: 0x0001D84F File Offset: 0x0001BA4F
			public unsafe static CallSite<Func<CallSite, Object, Object, Object>> __p__11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027A RID: 634
			// (get) Token: 0x060006B3 RID: 1715 RVA: 0x0001D864 File Offset: 0x0001BA64
			// (set) Token: 0x060006B4 RID: 1716 RVA: 0x0001D88F File Offset: 0x0001BA8F
			public unsafe static CallSite<Func<CallSite, Object, bool>> __p__12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, bool>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027B RID: 635
			// (get) Token: 0x060006B5 RID: 1717 RVA: 0x0001D8A4 File Offset: 0x0001BAA4
			// (set) Token: 0x060006B6 RID: 1718 RVA: 0x0001D8CF File Offset: 0x0001BACF
			public unsafe static CallSite<Func<CallSite, Object, Object>> __p__13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, Object>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700027C RID: 636
			// (get) Token: 0x060006B7 RID: 1719 RVA: 0x0001D8E4 File Offset: 0x0001BAE4
			// (set) Token: 0x060006B8 RID: 1720 RVA: 0x0001D90F File Offset: 0x0001BB0F
			public unsafe static CallSite<Func<CallSite, Object, string>> __p__14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSite<Func<CallSite, Object, string>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonInheritanceConverter.__o__25.NativeFieldInfoPtr___p__14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000403 RID: 1027
			private static readonly IntPtr NativeFieldInfoPtr___p__0;

			// Token: 0x04000404 RID: 1028
			private static readonly IntPtr NativeFieldInfoPtr___p__1;

			// Token: 0x04000405 RID: 1029
			private static readonly IntPtr NativeFieldInfoPtr___p__2;

			// Token: 0x04000406 RID: 1030
			private static readonly IntPtr NativeFieldInfoPtr___p__3;

			// Token: 0x04000407 RID: 1031
			private static readonly IntPtr NativeFieldInfoPtr___p__4;

			// Token: 0x04000408 RID: 1032
			private static readonly IntPtr NativeFieldInfoPtr___p__5;

			// Token: 0x04000409 RID: 1033
			private static readonly IntPtr NativeFieldInfoPtr___p__6;

			// Token: 0x0400040A RID: 1034
			private static readonly IntPtr NativeFieldInfoPtr___p__7;

			// Token: 0x0400040B RID: 1035
			private static readonly IntPtr NativeFieldInfoPtr___p__8;

			// Token: 0x0400040C RID: 1036
			private static readonly IntPtr NativeFieldInfoPtr___p__9;

			// Token: 0x0400040D RID: 1037
			private static readonly IntPtr NativeFieldInfoPtr___p__10;

			// Token: 0x0400040E RID: 1038
			private static readonly IntPtr NativeFieldInfoPtr___p__11;

			// Token: 0x0400040F RID: 1039
			private static readonly IntPtr NativeFieldInfoPtr___p__12;

			// Token: 0x04000410 RID: 1040
			private static readonly IntPtr NativeFieldInfoPtr___p__13;

			// Token: 0x04000411 RID: 1041
			private static readonly IntPtr NativeFieldInfoPtr___p__14;
		}
	}
}
