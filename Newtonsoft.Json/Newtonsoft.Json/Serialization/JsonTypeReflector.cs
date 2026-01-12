using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000F0 RID: 240
	public static class JsonTypeReflector : Object
	{
		// Token: 0x06000BE0 RID: 3040 RVA: 0x00042694 File Offset: 0x00040894
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 893934, RefRangeEnd = 893940, XrefRangeStart = 893932, XrefRangeEnd = 893934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetCachedAttribute<T>(Object attributeProvider) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.MethodInfoStoreGeneric_GetCachedAttribute_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x000426EC File Offset: 0x000408EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 893968, RefRangeEnd = 893971, XrefRangeStart = 893940, XrefRangeEnd = 893968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CanTypeDescriptorConvertString(Type type, out TypeConverter typeConverter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_CanTypeDescriptorConvertString_Public_Static_Boolean_Type_byref_TypeConverter_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			typeConverter = ((intPtr4 == 0) ? null : new TypeConverter(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00042774 File Offset: 0x00040974
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 893983, RefRangeEnd = 893986, XrefRangeStart = 893971, XrefRangeEnd = 893983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DataContractAttribute GetDataContractAttribute(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetDataContractAttribute_Public_Static_DataContractAttribute_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataContractAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x000427D4 File Offset: 0x000409D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 894018, RefRangeEnd = 894019, XrefRangeStart = 893986, XrefRangeEnd = 894018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DataMemberAttribute GetDataMemberAttribute(MemberInfo memberInfo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetDataMemberAttribute_Public_Static_DataMemberAttribute_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataMemberAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x00042834 File Offset: 0x00040A34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 894039, RefRangeEnd = 894041, XrefRangeStart = 894019, XrefRangeEnd = 894039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MemberSerialization GetObjectMemberSerialization(Type objectType, bool ignoreSerializableAttribute)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreSerializableAttribute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetObjectMemberSerialization_Public_Static_MemberSerialization_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x000428A0 File Offset: 0x00040AA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 894055, RefRangeEnd = 894057, XrefRangeStart = 894041, XrefRangeEnd = 894055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonConverter GetJsonConverter(Object attributeProvider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeProvider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetJsonConverter_Public_Static_JsonConverter_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00042900 File Offset: 0x00040B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 894066, RefRangeEnd = 894068, XrefRangeStart = 894057, XrefRangeEnd = 894066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static JsonConverter CreateJsonConverterInstance(Type converterType, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(converterType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_CreateJsonConverterInstance_Public_Static_JsonConverter_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00042978 File Offset: 0x00040B78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 894077, RefRangeEnd = 894081, XrefRangeStart = 894068, XrefRangeEnd = 894077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamingStrategy CreateNamingStrategyInstance(Type namingStrategyType, Il2CppReferenceArray<Object> args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(namingStrategyType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_CreateNamingStrategyInstance_Public_Static_NamingStrategy_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr3) : null;
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x000429F0 File Offset: 0x00040BF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 894099, RefRangeEnd = 894103, XrefRangeStart = 894081, XrefRangeEnd = 894099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NamingStrategy GetContainerNamingStrategy(JsonContainerAttribute containerAttribute)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(containerAttribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetContainerNamingStrategy_Public_Static_NamingStrategy_JsonContainerAttribute_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NamingStrategy>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00042A50 File Offset: 0x00040C50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894103, XrefRangeEnd = 894127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<Il2CppReferenceArray<Object>, Object> GetCreator(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetCreator_Private_Static_Func_2_Il2CppReferenceArray_1_Object_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Il2CppReferenceArray<Object>, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00042AB0 File Offset: 0x00040CB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 894135, RefRangeEnd = 894137, XrefRangeStart = 894127, XrefRangeEnd = 894135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetAssociatedMetadataType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetAssociatedMetadataType_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x00042B10 File Offset: 0x00040D10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894137, XrefRangeEnd = 894171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetAssociateMetadataTypeFromAttribute(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_GetAssociateMetadataTypeFromAttribute_Private_Static_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00042B70 File Offset: 0x00040D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894171, XrefRangeEnd = 894187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAttribute<T>(Type type) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.MethodInfoStoreGeneric_GetAttribute_Private_Static_T_Type_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00042BC8 File Offset: 0x00040DC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 894187, XrefRangeEnd = 894214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAttribute<T>(MemberInfo memberInfo) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.MethodInfoStoreGeneric_GetAttribute_Private_Static_T_MemberInfo_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x00042C20 File Offset: 0x00040E20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 894220, RefRangeEnd = 894221, XrefRangeStart = 894214, XrefRangeEnd = 894220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNonSerializable(Object provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_IsNonSerializable_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x00042C78 File Offset: 0x00040E78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 894227, RefRangeEnd = 894228, XrefRangeStart = 894221, XrefRangeEnd = 894227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSerializable(Object provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_IsSerializable_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x00042CD0 File Offset: 0x00040ED0
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 894240, RefRangeEnd = 894252, XrefRangeStart = 894228, XrefRangeEnd = 894240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetAttribute<T>(Object provider) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.MethodInfoStoreGeneric_GetAttribute_Public_Static_T_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000BF1 RID: 3057 RVA: 0x00042D28 File Offset: 0x00040F28
		public unsafe static bool FullyTrusted
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 894271, RefRangeEnd = 894274, XrefRangeStart = 894252, XrefRangeEnd = 894271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_get_FullyTrusted_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x00042D6C File Offset: 0x00040F6C
		public unsafe static ReflectionDelegateFactory ReflectionDelegateFactory
		{
			[CallerCount(38)]
			[CachedScanResults(RefRangeStart = 894282, RefRangeEnd = 894320, XrefRangeStart = 894274, XrefRangeEnd = 894282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.NativeMethodInfoPtr_get_ReflectionDelegateFactory_Public_Static_get_ReflectionDelegateFactory_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectionDelegateFactory>(intPtr3) : null;
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00042DB4 File Offset: 0x00040FB4
		// Note: this type is marked as 'beforefieldinit'.
		static JsonTypeReflector()
		{
			Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonTypeReflector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr);
			JsonTypeReflector.NativeFieldInfoPtr__fullyTrusted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, "_fullyTrusted");
			JsonTypeReflector.NativeFieldInfoPtr_CreatorCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, "CreatorCache");
			JsonTypeReflector.NativeFieldInfoPtr_AssociatedMetadataTypesCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, "AssociatedMetadataTypesCache");
			JsonTypeReflector.NativeFieldInfoPtr__metadataTypeAttributeReflectionObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, "_metadataTypeAttributeReflectionObject");
			JsonTypeReflector.NativeMethodInfoPtr_GetCachedAttribute_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664804);
			JsonTypeReflector.NativeMethodInfoPtr_CanTypeDescriptorConvertString_Public_Static_Boolean_Type_byref_TypeConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664805);
			JsonTypeReflector.NativeMethodInfoPtr_GetDataContractAttribute_Public_Static_DataContractAttribute_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664806);
			JsonTypeReflector.NativeMethodInfoPtr_GetDataMemberAttribute_Public_Static_DataMemberAttribute_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664807);
			JsonTypeReflector.NativeMethodInfoPtr_GetObjectMemberSerialization_Public_Static_MemberSerialization_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664808);
			JsonTypeReflector.NativeMethodInfoPtr_GetJsonConverter_Public_Static_JsonConverter_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664809);
			JsonTypeReflector.NativeMethodInfoPtr_CreateJsonConverterInstance_Public_Static_JsonConverter_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664810);
			JsonTypeReflector.NativeMethodInfoPtr_CreateNamingStrategyInstance_Public_Static_NamingStrategy_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664811);
			JsonTypeReflector.NativeMethodInfoPtr_GetContainerNamingStrategy_Public_Static_NamingStrategy_JsonContainerAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664812);
			JsonTypeReflector.NativeMethodInfoPtr_GetCreator_Private_Static_Func_2_Il2CppReferenceArray_1_Object_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664813);
			JsonTypeReflector.NativeMethodInfoPtr_GetAssociatedMetadataType_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664814);
			JsonTypeReflector.NativeMethodInfoPtr_GetAssociateMetadataTypeFromAttribute_Private_Static_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664815);
			JsonTypeReflector.NativeMethodInfoPtr_GetAttribute_Private_Static_T_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664816);
			JsonTypeReflector.NativeMethodInfoPtr_GetAttribute_Private_Static_T_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664817);
			JsonTypeReflector.NativeMethodInfoPtr_IsNonSerializable_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664818);
			JsonTypeReflector.NativeMethodInfoPtr_IsSerializable_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664819);
			JsonTypeReflector.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664820);
			JsonTypeReflector.NativeMethodInfoPtr_get_FullyTrusted_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664821);
			JsonTypeReflector.NativeMethodInfoPtr_get_ReflectionDelegateFactory_Public_Static_get_ReflectionDelegateFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, 100664822);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00002B3B File Offset: 0x00000D3B
		public JsonTypeReflector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x00042FB0 File Offset: 0x000411B0
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x00042FF3 File Offset: 0x000411F3
		public unsafe static Nullable<bool> _fullyTrusted
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(JsonTypeReflector.NativeFieldInfoPtr__fullyTrusted, intPtr);
				return new Nullable<bool>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<bool>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonTypeReflector.NativeFieldInfoPtr__fullyTrusted, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00043010 File Offset: 0x00041210
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0004303B File Offset: 0x0004123B
		public unsafe static ThreadSafeStore<Type, Func<Il2CppReferenceArray<Object>, Object>> CreatorCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonTypeReflector.NativeFieldInfoPtr_CreatorCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<Type, Func<Il2CppReferenceArray<Object>, Object>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonTypeReflector.NativeFieldInfoPtr_CreatorCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00043050 File Offset: 0x00041250
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x0004307B File Offset: 0x0004127B
		public unsafe static ThreadSafeStore<Type, Type> AssociatedMetadataTypesCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonTypeReflector.NativeFieldInfoPtr_AssociatedMetadataTypesCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<Type, Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonTypeReflector.NativeFieldInfoPtr_AssociatedMetadataTypesCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00043090 File Offset: 0x00041290
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x000430BB File Offset: 0x000412BB
		public unsafe static ReflectionObject _metadataTypeAttributeReflectionObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(JsonTypeReflector.NativeFieldInfoPtr__metadataTypeAttributeReflectionObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReflectionObject>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(JsonTypeReflector.NativeFieldInfoPtr__metadataTypeAttributeReflectionObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeFieldInfoPtr__fullyTrusted;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeFieldInfoPtr_CreatorCache;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeFieldInfoPtr_AssociatedMetadataTypesCache;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeFieldInfoPtr__metadataTypeAttributeReflectionObject;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedAttribute_Public_Static_T_Object_0;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeMethodInfoPtr_CanTypeDescriptorConvertString_Public_Static_Boolean_Type_byref_TypeConverter_0;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_GetDataContractAttribute_Public_Static_DataContractAttribute_Type_0;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeMethodInfoPtr_GetDataMemberAttribute_Public_Static_DataMemberAttribute_MemberInfo_0;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectMemberSerialization_Public_Static_MemberSerialization_Type_Boolean_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr_GetJsonConverter_Public_Static_JsonConverter_Object_0;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_CreateJsonConverterInstance_Public_Static_JsonConverter_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr_CreateNamingStrategyInstance_Public_Static_NamingStrategy_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeMethodInfoPtr_GetContainerNamingStrategy_Public_Static_NamingStrategy_JsonContainerAttribute_0;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr_GetCreator_Private_Static_Func_2_Il2CppReferenceArray_1_Object_Object_Type_0;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_GetAssociatedMetadataType_Private_Static_Type_Type_0;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeMethodInfoPtr_GetAssociateMetadataTypeFromAttribute_Private_Static_Type_Type_0;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Private_Static_T_Type_0;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Private_Static_T_MemberInfo_0;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeMethodInfoPtr_IsNonSerializable_Public_Static_Boolean_Object_0;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr_IsSerializable_Public_Static_Boolean_Object_0;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_get_FullyTrusted_Public_Static_get_Boolean_0;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeMethodInfoPtr_get_ReflectionDelegateFactory_Public_Static_get_ReflectionDelegateFactory_0;

		// Token: 0x020000F1 RID: 241
		[ObfuscatedName("Newtonsoft.Json.Serialization.JsonTypeReflector/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique : Object
		{
			// Token: 0x06000BFD RID: 3069 RVA: 0x000430D0 File Offset: 0x000412D0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BFE RID: 3070 RVA: 0x0004311C File Offset: 0x0004131C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893893, XrefRangeEnd = 893901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Type _GetCreator_b__22_1(Object param)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(param);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeMethodInfoPtr__GetCreator_b__22_1_Internal_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
				}
			}

			// Token: 0x06000BFF RID: 3071 RVA: 0x0004318C File Offset: 0x0004138C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique()
			{
				Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr);
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr, "<>9");
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeFieldInfoPtr___9__22_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr, "<>9__22_1");
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr, 100664825);
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeMethodInfoPtr__GetCreator_b__22_1_Internal_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>.NativeClassPtr, 100664826);
			}

			// Token: 0x06000C00 RID: 3072 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000352 RID: 850
			// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00043208 File Offset: 0x00041408
			// (set) Token: 0x06000C02 RID: 3074 RVA: 0x00043233 File Offset: 0x00041433
			public unsafe static JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000353 RID: 851
			// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00043248 File Offset: 0x00041448
			// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00043273 File Offset: 0x00041473
			public unsafe static Func<Object, Type> __9__22_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeFieldInfoPtr___9__22_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object, Type>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedObFu2TyObUnique.NativeFieldInfoPtr___9__22_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000917 RID: 2327
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000918 RID: 2328
			private static readonly IntPtr NativeFieldInfoPtr___9__22_1;

			// Token: 0x04000919 RID: 2329
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400091A RID: 2330
			private static readonly IntPtr NativeMethodInfoPtr__GetCreator_b__22_1_Internal_Type_Object_0;
		}

		// Token: 0x020000F2 RID: 242
		[ObfuscatedName("Newtonsoft.Json.Serialization.JsonTypeReflector/<>c__DisplayClass22_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique : Object
		{
			// Token: 0x06000C05 RID: 3077 RVA: 0x00043288 File Offset: 0x00041488
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C06 RID: 3078 RVA: 0x000432D4 File Offset: 0x000414D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 893901, XrefRangeEnd = 893932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _GetCreator_b__0(Il2CppReferenceArray<Object> parameters)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(parameters);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeMethodInfoPtr__GetCreator_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000C07 RID: 3079 RVA: 0x00043344 File Offset: 0x00041544
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique()
			{
				Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr);
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr, "type");
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeFieldInfoPtr_defaultConstructor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr, "defaultConstructor");
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr, 100664827);
				JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeMethodInfoPtr__GetCreator_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique>.NativeClassPtr, 100664828);
			}

			// Token: 0x06000C08 RID: 3080 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000354 RID: 852
			// (get) Token: 0x06000C09 RID: 3081 RVA: 0x000433C0 File Offset: 0x000415C0
			// (set) Token: 0x06000C0A RID: 3082 RVA: 0x000433F4 File Offset: 0x000415F4
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000355 RID: 853
			// (get) Token: 0x06000C0B RID: 3083 RVA: 0x0004341C File Offset: 0x0004161C
			// (set) Token: 0x06000C0C RID: 3084 RVA: 0x00043450 File Offset: 0x00041650
			public unsafe Func<Object> defaultConstructor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeFieldInfoPtr_defaultConstructor);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonTypeReflector.ObjectCompilerGeneratedNPrivateSealedTytyFu1ObdeUnique.NativeFieldInfoPtr_defaultConstructor), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400091B RID: 2331
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x0400091C RID: 2332
			private static readonly IntPtr NativeFieldInfoPtr_defaultConstructor;

			// Token: 0x0400091D RID: 2333
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400091E RID: 2334
			private static readonly IntPtr NativeMethodInfoPtr__GetCreator_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0;
		}

		// Token: 0x020000F3 RID: 243
		private sealed class MethodInfoStoreGeneric_GetCachedAttribute_Public_Static_T_Object_0<T>
		{
			// Token: 0x0400091F RID: 2335
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonTypeReflector.NativeMethodInfoPtr_GetCachedAttribute_Public_Static_T_Object_0, Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F4 RID: 244
		private sealed class MethodInfoStoreGeneric_GetAttribute_Private_Static_T_Type_0<T>
		{
			// Token: 0x04000920 RID: 2336
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonTypeReflector.NativeMethodInfoPtr_GetAttribute_Private_Static_T_Type_0, Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F5 RID: 245
		private sealed class MethodInfoStoreGeneric_GetAttribute_Private_Static_T_MemberInfo_0<T>
		{
			// Token: 0x04000921 RID: 2337
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonTypeReflector.NativeMethodInfoPtr_GetAttribute_Private_Static_T_MemberInfo_0, Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020000F6 RID: 246
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_Static_T_Object_0<T>
		{
			// Token: 0x04000922 RID: 2338
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(JsonTypeReflector.NativeMethodInfoPtr_GetAttribute_Public_Static_T_Object_0, Il2CppClassPointerStore<JsonTypeReflector>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
