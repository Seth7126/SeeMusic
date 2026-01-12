using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Converters
{
	// Token: 0x0200012C RID: 300
	public class EntityKeyMemberConverter : JsonConverter
	{
		// Token: 0x06000F5C RID: 3932 RVA: 0x00057148 File Offset: 0x00055348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898958, XrefRangeEnd = 898991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EntityKeyMemberConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x000571DC File Offset: 0x000553DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 898993, RefRangeEnd = 898996, XrefRangeStart = 898991, XrefRangeEnd = 898993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReadAndAssertProperty(JsonReader reader, string propertyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(propertyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EntityKeyMemberConverter.NativeMethodInfoPtr_ReadAndAssertProperty_Private_Static_Void_JsonReader_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00057240 File Offset: 0x00055440
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 898996, XrefRangeEnd = 899031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EntityKeyMemberConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00057300 File Offset: 0x00055500
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 899050, RefRangeEnd = 899052, XrefRangeStart = 899031, XrefRangeEnd = 899050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnsureReflectionObject(Type objectType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EntityKeyMemberConverter.NativeMethodInfoPtr_EnsureReflectionObject_Private_Static_Void_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0005734C File Offset: 0x0005554C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 899052, XrefRangeEnd = 899055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanConvert(Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EntityKeyMemberConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x000573C0 File Offset: 0x000555C0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EntityKeyMemberConverter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EntityKeyMemberConverter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0005740C File Offset: 0x0005560C
		// Note: this type is marked as 'beforefieldinit'.
		static EntityKeyMemberConverter()
		{
			Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Converters", "EntityKeyMemberConverter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr);
			EntityKeyMemberConverter.NativeFieldInfoPtr_EntityKeyMemberFullTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, "EntityKeyMemberFullTypeName");
			EntityKeyMemberConverter.NativeFieldInfoPtr_KeyPropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, "KeyPropertyName");
			EntityKeyMemberConverter.NativeFieldInfoPtr_TypePropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, "TypePropertyName");
			EntityKeyMemberConverter.NativeFieldInfoPtr_ValuePropertyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, "ValuePropertyName");
			EntityKeyMemberConverter.NativeFieldInfoPtr__reflectionObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, "_reflectionObject");
			EntityKeyMemberConverter.NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, 100665404);
			EntityKeyMemberConverter.NativeMethodInfoPtr_ReadAndAssertProperty_Private_Static_Void_JsonReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, 100665405);
			EntityKeyMemberConverter.NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, 100665406);
			EntityKeyMemberConverter.NativeMethodInfoPtr_EnsureReflectionObject_Private_Static_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, 100665407);
			EntityKeyMemberConverter.NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, 100665408);
			EntityKeyMemberConverter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EntityKeyMemberConverter>.NativeClassPtr, 100665409);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00055640 File Offset: 0x00053840
		public EntityKeyMemberConverter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000F64 RID: 3940 RVA: 0x00057518 File Offset: 0x00055718
		// (set) Token: 0x06000F65 RID: 3941 RVA: 0x00057538 File Offset: 0x00055738
		public unsafe static string EntityKeyMemberFullTypeName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EntityKeyMemberConverter.NativeFieldInfoPtr_EntityKeyMemberFullTypeName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EntityKeyMemberConverter.NativeFieldInfoPtr_EntityKeyMemberFullTypeName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x00057550 File Offset: 0x00055750
		// (set) Token: 0x06000F67 RID: 3943 RVA: 0x00057570 File Offset: 0x00055770
		public unsafe static string KeyPropertyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EntityKeyMemberConverter.NativeFieldInfoPtr_KeyPropertyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EntityKeyMemberConverter.NativeFieldInfoPtr_KeyPropertyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00057588 File Offset: 0x00055788
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x000575A8 File Offset: 0x000557A8
		public unsafe static string TypePropertyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EntityKeyMemberConverter.NativeFieldInfoPtr_TypePropertyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EntityKeyMemberConverter.NativeFieldInfoPtr_TypePropertyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x000575C0 File Offset: 0x000557C0
		// (set) Token: 0x06000F6B RID: 3947 RVA: 0x000575E0 File Offset: 0x000557E0
		public unsafe static string ValuePropertyName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EntityKeyMemberConverter.NativeFieldInfoPtr_ValuePropertyName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EntityKeyMemberConverter.NativeFieldInfoPtr_ValuePropertyName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000F6C RID: 3948 RVA: 0x000575F8 File Offset: 0x000557F8
		// (set) Token: 0x06000F6D RID: 3949 RVA: 0x00057623 File Offset: 0x00055823
		public unsafe static ReflectionObject _reflectionObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EntityKeyMemberConverter.NativeFieldInfoPtr__reflectionObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionObject>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EntityKeyMemberConverter.NativeFieldInfoPtr__reflectionObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeFieldInfoPtr_EntityKeyMemberFullTypeName;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeFieldInfoPtr_KeyPropertyName;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeFieldInfoPtr_TypePropertyName;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeFieldInfoPtr_ValuePropertyName;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeFieldInfoPtr__reflectionObject;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeMethodInfoPtr_WriteJson_Public_Virtual_Void_JsonWriter_Object_JsonSerializer_0;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeMethodInfoPtr_ReadAndAssertProperty_Private_Static_Void_JsonReader_String_0;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeMethodInfoPtr_ReadJson_Public_Virtual_Object_JsonReader_Type_Object_JsonSerializer_0;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeMethodInfoPtr_EnsureReflectionObject_Private_Static_Void_Type_0;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeMethodInfoPtr_CanConvert_Public_Virtual_Boolean_Type_0;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
