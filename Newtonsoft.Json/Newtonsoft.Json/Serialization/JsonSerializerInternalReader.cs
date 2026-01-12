using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Newtonsoft.Json.Linq;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000E8 RID: 232
	public class JsonSerializerInternalReader : JsonSerializerInternalBase
	{
		// Token: 0x06000B2A RID: 2858 RVA: 0x0003C6A4 File Offset: 0x0003A8A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 890958, RefRangeEnd = 890960, XrefRangeStart = 890958, XrefRangeEnd = 890960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerInternalReader(JsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0003C708 File Offset: 0x0003A908
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 891098, RefRangeEnd = 891101, XrefRangeStart = 891077, XrefRangeEnd = 891098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Populate(JsonReader reader, Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_Populate_Public_Void_JsonReader_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0003C77C File Offset: 0x0003A97C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 891108, RefRangeEnd = 891122, XrefRangeStart = 891101, XrefRangeEnd = 891108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonContract GetContractSafe(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_GetContractSafe_Private_JsonContract_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0003C7EC File Offset: 0x0003A9EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 891126, RefRangeEnd = 891129, XrefRangeStart = 891122, XrefRangeEnd = 891126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonContract GetContract(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_GetContract_Private_JsonContract_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonContract>(intPtr3) : null;
			}
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0003C85C File Offset: 0x0003AA5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 891142, RefRangeEnd = 891144, XrefRangeStart = 891129, XrefRangeEnd = 891142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object Deserialize(JsonReader reader, Type objectType, bool checkAdditionalContent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkAdditionalContent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_Deserialize_Public_Object_JsonReader_Type_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0003C8F4 File Offset: 0x0003AAF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891144, XrefRangeEnd = 891149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonSerializerProxy GetInternalSerializer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_GetInternalSerializer_Private_JsonSerializerProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonSerializerProxy>(intPtr3) : null;
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0003C94C File Offset: 0x0003AB4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891173, RefRangeEnd = 891174, XrefRangeStart = 891149, XrefRangeEnd = 891173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JToken CreateJToken(JsonReader reader, JsonContract contract)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateJToken_Private_JToken_JsonReader_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0003C9D4 File Offset: 0x0003ABD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891174, XrefRangeEnd = 891193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JToken CreateJObject(JsonReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateJObject_Private_JToken_JsonReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<JToken>(intPtr3) : null;
			}
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0003CA44 File Offset: 0x0003AC44
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 891224, RefRangeEnd = 891232, XrefRangeStart = 891193, XrefRangeEnd = 891224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateValueInternal(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, Object existingValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerMember);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateValueInternal_Private_Object_JsonReader_Type_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0003CB44 File Offset: 0x0003AD44
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 891249, RefRangeEnd = 891252, XrefRangeStart = 891232, XrefRangeEnd = 891249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CoerceEmptyStringToNull(Type objectType, JsonContract contract, string s)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CoerceEmptyStringToNull_Private_Static_Boolean_Type_JsonContract_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0003CBCC File Offset: 0x0003ADCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891252, XrefRangeEnd = 891257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetExpectedDescription(JsonContract contract)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_GetExpectedDescription_Internal_String_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0003CC30 File Offset: 0x0003AE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891257, XrefRangeEnd = 891258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonConverter GetConverter(JsonContract contract, JsonConverter memberConverter, JsonContainerContract containerContract, JsonProperty containerProperty)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberConverter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_GetConverter_Private_JsonConverter_JsonContract_JsonConverter_JsonContainerContract_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonConverter>(intPtr3) : null;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0003CCE8 File Offset: 0x0003AEE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891274, RefRangeEnd = 891275, XrefRangeStart = 891258, XrefRangeEnd = 891274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateObject(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, Object existingValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerMember);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateObject_Private_Object_JsonReader_Type_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0003CDE8 File Offset: 0x0003AFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891275, XrefRangeEnd = 891315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadMetadataPropertiesToken(JTokenReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, Object existingValue, out Object newValue, out string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerMember);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			IntPtr intPtr6;
			IntPtr intPtr5 = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ReadMetadataPropertiesToken_Private_Boolean_JTokenReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_byref_Object_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr6);
			Il2CppException.RaiseExceptionIfNecessary(intPtr6);
			IntPtr intPtr7 = intPtr;
			objectType = ((intPtr7 == 0) ? null : new Type(intPtr7));
			IntPtr intPtr8 = intPtr2;
			contract = ((intPtr8 == 0) ? null : new JsonContract(intPtr8));
			IntPtr intPtr9 = intPtr3;
			newValue = ((intPtr9 == 0) ? null : new Object(intPtr9));
			id = IL2CPP.Il2CppStringToManaged(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr5);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0003CF78 File Offset: 0x0003B178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891362, RefRangeEnd = 891363, XrefRangeStart = 891315, XrefRangeEnd = 891362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ReadMetadataProperties(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, Object existingValue, out Object newValue, out string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerMember);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			IntPtr intPtr6;
			IntPtr intPtr5 = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ReadMetadataProperties_Private_Boolean_JsonReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_byref_Object_byref_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr6);
			Il2CppException.RaiseExceptionIfNecessary(intPtr6);
			IntPtr intPtr7 = intPtr;
			objectType = ((intPtr7 == 0) ? null : new Type(intPtr7));
			IntPtr intPtr8 = intPtr2;
			contract = ((intPtr8 == 0) ? null : new JsonContract(intPtr8));
			IntPtr intPtr9 = intPtr3;
			newValue = ((intPtr9 == 0) ? null : new Object(intPtr9));
			id = IL2CPP.Il2CppStringToManaged(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr5);
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0003D108 File Offset: 0x0003B308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891412, RefRangeEnd = 891413, XrefRangeStart = 891363, XrefRangeEnd = 891412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResolveTypeName(JsonReader reader, ref Type objectType, ref JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerMember, string qualifiedTypeName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerMember);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(qualifiedTypeName);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ResolveTypeName_Private_Void_JsonReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			objectType = ((intPtr5 == 0) ? null : new Type(intPtr5));
			IntPtr intPtr6 = intPtr2;
			contract = ((intPtr6 == 0) ? null : new JsonContract(intPtr6));
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0003D234 File Offset: 0x0003B434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891413, XrefRangeEnd = 891415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe JsonArrayContract EnsureArrayContract(JsonReader reader, Type objectType, JsonContract contract)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_EnsureArrayContract_Private_JsonArrayContract_JsonReader_Type_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonArrayContract>(intPtr3) : null;
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0003D2D4 File Offset: 0x0003B4D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891444, RefRangeEnd = 891445, XrefRangeStart = 891415, XrefRangeEnd = 891444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateList(JsonReader reader, Type objectType, JsonContract contract, JsonProperty member, Object existingValue, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateList_Private_Object_JsonReader_Type_JsonContract_JsonProperty_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0003D3BC File Offset: 0x0003B5BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891458, RefRangeEnd = 891459, XrefRangeStart = 891445, XrefRangeEnd = 891458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasNoDefinedType(JsonContract contract)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_HasNoDefinedType_Private_Boolean_JsonContract_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0003D424 File Offset: 0x0003B624
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 891527, RefRangeEnd = 891532, XrefRangeStart = 891459, XrefRangeEnd = 891527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object EnsureType(JsonReader reader, Object value, CultureInfo culture, JsonContract contract, Type targetType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_EnsureType_Private_Object_JsonReader_Object_CultureInfo_JsonContract_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0003D4F4 File Offset: 0x0003B6F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 891570, RefRangeEnd = 891572, XrefRangeStart = 891532, XrefRangeEnd = 891570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetPropertyValue(JsonProperty property, JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyConverter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_SetPropertyValue_Private_Boolean_JsonProperty_JsonConverter_JsonContainerContract_JsonProperty_JsonReader_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0003D5D4 File Offset: 0x0003B7D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891624, RefRangeEnd = 891625, XrefRangeStart = 891572, XrefRangeEnd = 891624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CalculatePropertyDetails(JsonProperty property, ref JsonConverter propertyConverter, JsonContainerContract containerContract, JsonProperty containerProperty, JsonReader reader, Object target, out bool useExistingValue, out Object currentValue, out JsonContract propertyContract, out bool gottenCurrentValue, out bool ignoredValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(propertyConverter);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerContract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &useExistingValue;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &gottenCurrentValue;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ignoredValue;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CalculatePropertyDetails_Private_Boolean_JsonProperty_byref_JsonConverter_JsonContainerContract_JsonProperty_JsonReader_Object_byref_Boolean_byref_Object_byref_JsonContract_byref_Boolean_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			propertyConverter = ((intPtr6 == 0) ? null : new JsonConverter(intPtr6));
			IntPtr intPtr7 = intPtr2;
			currentValue = ((intPtr7 == 0) ? null : new Object(intPtr7));
			IntPtr intPtr8 = intPtr3;
			propertyContract = ((intPtr8 == 0) ? null : new JsonContract(intPtr8));
			return *IL2CPP.il2cpp_object_unbox(intPtr4);
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0003D770 File Offset: 0x0003B970
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 891651, RefRangeEnd = 891658, XrefRangeStart = 891625, XrefRangeEnd = 891651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddReference(JsonReader reader, string id, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_AddReference_Private_Void_JsonReader_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0003D7FC File Offset: 0x0003B9FC
		[CallerCount(0)]
		public unsafe bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_HasFlag_Private_Boolean_DefaultValueHandling_DefaultValueHandling_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0003D874 File Offset: 0x0003BA74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 891669, RefRangeEnd = 891671, XrefRangeStart = 891658, XrefRangeEnd = 891669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldSetPropertyValue(JsonProperty property, JsonObjectContract contract, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ShouldSetPropertyValue_Private_Boolean_JsonProperty_JsonObjectContract_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0003D90C File Offset: 0x0003BB0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891675, RefRangeEnd = 891676, XrefRangeStart = 891671, XrefRangeEnd = 891675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IList CreateNewList(JsonReader reader, JsonArrayContract contract, out bool createdFromNonDefaultCreator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &createdFromNonDefaultCreator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateNewList_Private_IList_JsonReader_JsonArrayContract_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList>(intPtr3) : null;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0003D9A8 File Offset: 0x0003BBA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891676, XrefRangeEnd = 891680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDictionary CreateNewDictionary(JsonReader reader, JsonDictionaryContract contract, out bool createdFromNonDefaultCreator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &createdFromNonDefaultCreator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateNewDictionary_Private_IDictionary_JsonReader_JsonDictionaryContract_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0003DA44 File Offset: 0x0003BC44
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 891700, RefRangeEnd = 891707, XrefRangeStart = 891680, XrefRangeEnd = 891700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializing(JsonReader reader, JsonContract contract, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_OnDeserializing_Private_Void_JsonReader_JsonContract_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0003DAD0 File Offset: 0x0003BCD0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 891727, RefRangeEnd = 891734, XrefRangeStart = 891707, XrefRangeEnd = 891727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(JsonReader reader, JsonContract contract, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_OnDeserialized_Private_Void_JsonReader_JsonContract_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0003DB5C File Offset: 0x0003BD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891734, XrefRangeEnd = 891814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object PopulateDictionary(IDictionary dictionary, JsonReader reader, JsonDictionaryContract contract, JsonProperty containerProperty, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dictionary);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateDictionary_Private_Object_IDictionary_JsonReader_JsonDictionaryContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0003DC2C File Offset: 0x0003BE2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 891855, RefRangeEnd = 891856, XrefRangeStart = 891814, XrefRangeEnd = 891855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object PopulateMultidimensionalArray(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateMultidimensionalArray_Private_Object_IList_JsonReader_JsonArrayContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0003DCFC File Offset: 0x0003BEFC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 891864, RefRangeEnd = 891871, XrefRangeStart = 891856, XrefRangeEnd = 891864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowUnexpectedEndException(JsonReader reader, JsonContract contract, Object currentObject, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentObject);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ThrowUnexpectedEndException_Private_Void_JsonReader_JsonContract_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0003DDA0 File Offset: 0x0003BFA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 891914, RefRangeEnd = 891916, XrefRangeStart = 891871, XrefRangeEnd = 891914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object PopulateList(IList list, JsonReader reader, JsonArrayContract contract, JsonProperty containerProperty, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateList_Private_Object_IList_JsonReader_JsonArrayContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0003DE70 File Offset: 0x0003C070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891916, XrefRangeEnd = 891979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateISerializable(JsonReader reader, JsonISerializableContract contract, JsonProperty member, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateISerializable_Private_Object_JsonReader_JsonISerializableContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0003DF28 File Offset: 0x0003C128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891979, XrefRangeEnd = 891985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateISerializableItem(JToken token, Type type, JsonISerializableContract contract, JsonProperty member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(token);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateISerializableItem_Internal_Object_JToken_Type_JsonISerializableContract_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0003DFE0 File Offset: 0x0003C1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 891985, XrefRangeEnd = 892032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateDynamic(JsonReader reader, JsonDynamicContract contract, JsonProperty member, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateDynamic_Private_Object_JsonReader_JsonDynamicContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0003E098 File Offset: 0x0003C298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 892032, XrefRangeEnd = 892295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateObjectUsingCreatorWithParameters(JsonReader reader, JsonObjectContract contract, JsonProperty containerProperty, ObjectConstructor<Object> creator, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(creator);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateObjectUsingCreatorWithParameters_Private_Object_JsonReader_JsonObjectContract_JsonProperty_ObjectConstructor_1_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0003E168 File Offset: 0x0003C368
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 892336, RefRangeEnd = 892344, XrefRangeStart = 892295, XrefRangeEnd = 892336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object DeserializeConvertable(JsonConverter converter, JsonReader reader, Type objectType, Object existingValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(converter);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(existingValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_DeserializeConvertable_Private_Object_JsonConverter_JsonReader_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0003E220 File Offset: 0x0003C420
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 892417, RefRangeEnd = 892418, XrefRangeStart = 892344, XrefRangeEnd = 892417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<JsonSerializerInternalReader.CreatorPropertyContext> ResolvePropertyAndCreatorValues(JsonObjectContract contract, JsonProperty containerProperty, JsonReader reader, Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ResolvePropertyAndCreatorValues_Private_List_1_CreatorPropertyContext_JsonObjectContract_JsonProperty_JsonReader_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<JsonSerializerInternalReader.CreatorPropertyContext>>(intPtr3) : null;
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0003E2D8 File Offset: 0x0003C4D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 892418, XrefRangeEnd = 892429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object CreateNewObject(JsonReader reader, JsonObjectContract objectContract, JsonProperty containerMember, JsonProperty containerProperty, string id, out bool createdFromNonDefaultCreator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectContract);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerMember);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(containerProperty);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &createdFromNonDefaultCreator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CreateNewObject_Public_Object_JsonReader_JsonObjectContract_JsonProperty_JsonProperty_String_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0003E3BC File Offset: 0x0003C5BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 892553, RefRangeEnd = 892554, XrefRangeStart = 892429, XrefRangeEnd = 892553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object PopulateObject(Object newObject, JsonReader reader, JsonObjectContract contract, JsonProperty member, string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateObject_Private_Object_Object_JsonReader_JsonObjectContract_JsonProperty_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0003E48C File Offset: 0x0003C68C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 892554, XrefRangeEnd = 892573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldDeserialize(JsonReader reader, JsonProperty property, Object target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ShouldDeserialize_Private_Boolean_JsonReader_JsonProperty_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0003E524 File Offset: 0x0003C724
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 892586, RefRangeEnd = 892589, XrefRangeStart = 892573, XrefRangeEnd = 892586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckPropertyName(JsonReader reader, string memberName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_CheckPropertyName_Private_Boolean_JsonReader_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0003E5A4 File Offset: 0x0003C7A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 892590, RefRangeEnd = 892593, XrefRangeStart = 892589, XrefRangeEnd = 892590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetExtensionData(JsonObjectContract contract, JsonProperty member, JsonReader reader, string memberName, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_SetExtensionData_Private_Void_JsonObjectContract_JsonProperty_JsonReader_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0003E660 File Offset: 0x0003C860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 892593, XrefRangeEnd = 892595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ReadExtensionDataValue(JsonObjectContract contract, JsonProperty member, JsonReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(contract);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_ReadExtensionDataValue_Private_Object_JsonObjectContract_JsonProperty_JsonReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0003E700 File Offset: 0x0003C900
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 892619, RefRangeEnd = 892621, XrefRangeStart = 892595, XrefRangeEnd = 892619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndProcessProperty(Object newObject, JsonReader reader, JsonObjectContract contract, int initialDepth, JsonProperty property, JsonSerializerInternalReader.PropertyPresence presence, bool setDefaultValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contract);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialDepth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref presence;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref setDefaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_EndProcessProperty_Private_Void_Object_JsonReader_JsonObjectContract_Int32_JsonProperty_PropertyPresence_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0003E7DC File Offset: 0x0003C9DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 892628, RefRangeEnd = 892630, XrefRangeStart = 892621, XrefRangeEnd = 892628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPropertyPresence(JsonReader reader, JsonProperty property, Dictionary<JsonProperty, JsonSerializerInternalReader.PropertyPresence> requiredProperties)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(requiredProperties);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_SetPropertyPresence_Private_Void_JsonReader_JsonProperty_Dictionary_2_JsonProperty_PropertyPresence_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x0003E868 File Offset: 0x0003CA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 892630, XrefRangeEnd = 892632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleError(JsonReader reader, bool readPastError, int initialDepth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readPastError;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initialDepth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.NativeMethodInfoPtr_HandleError_Private_Void_JsonReader_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0003E8E8 File Offset: 0x0003CAE8
		// Note: this type is marked as 'beforefieldinit'.
		static JsonSerializerInternalReader()
		{
			Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "JsonSerializerInternalReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr);
			JsonSerializerInternalReader.NativeMethodInfoPtr__ctor_Public_Void_JsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664671);
			JsonSerializerInternalReader.NativeMethodInfoPtr_Populate_Public_Void_JsonReader_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664672);
			JsonSerializerInternalReader.NativeMethodInfoPtr_GetContractSafe_Private_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664673);
			JsonSerializerInternalReader.NativeMethodInfoPtr_GetContract_Private_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664674);
			JsonSerializerInternalReader.NativeMethodInfoPtr_Deserialize_Public_Object_JsonReader_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664675);
			JsonSerializerInternalReader.NativeMethodInfoPtr_GetInternalSerializer_Private_JsonSerializerProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664676);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateJToken_Private_JToken_JsonReader_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664677);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateJObject_Private_JToken_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664678);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateValueInternal_Private_Object_JsonReader_Type_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664679);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CoerceEmptyStringToNull_Private_Static_Boolean_Type_JsonContract_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664680);
			JsonSerializerInternalReader.NativeMethodInfoPtr_GetExpectedDescription_Internal_String_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664681);
			JsonSerializerInternalReader.NativeMethodInfoPtr_GetConverter_Private_JsonConverter_JsonContract_JsonConverter_JsonContainerContract_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664682);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateObject_Private_Object_JsonReader_Type_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664683);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ReadMetadataPropertiesToken_Private_Boolean_JTokenReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_byref_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664684);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ReadMetadataProperties_Private_Boolean_JsonReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_byref_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664685);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ResolveTypeName_Private_Void_JsonReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664686);
			JsonSerializerInternalReader.NativeMethodInfoPtr_EnsureArrayContract_Private_JsonArrayContract_JsonReader_Type_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664687);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateList_Private_Object_JsonReader_Type_JsonContract_JsonProperty_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664688);
			JsonSerializerInternalReader.NativeMethodInfoPtr_HasNoDefinedType_Private_Boolean_JsonContract_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664689);
			JsonSerializerInternalReader.NativeMethodInfoPtr_EnsureType_Private_Object_JsonReader_Object_CultureInfo_JsonContract_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664690);
			JsonSerializerInternalReader.NativeMethodInfoPtr_SetPropertyValue_Private_Boolean_JsonProperty_JsonConverter_JsonContainerContract_JsonProperty_JsonReader_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664691);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CalculatePropertyDetails_Private_Boolean_JsonProperty_byref_JsonConverter_JsonContainerContract_JsonProperty_JsonReader_Object_byref_Boolean_byref_Object_byref_JsonContract_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664692);
			JsonSerializerInternalReader.NativeMethodInfoPtr_AddReference_Private_Void_JsonReader_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664693);
			JsonSerializerInternalReader.NativeMethodInfoPtr_HasFlag_Private_Boolean_DefaultValueHandling_DefaultValueHandling_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664694);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ShouldSetPropertyValue_Private_Boolean_JsonProperty_JsonObjectContract_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664695);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateNewList_Private_IList_JsonReader_JsonArrayContract_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664696);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateNewDictionary_Private_IDictionary_JsonReader_JsonDictionaryContract_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664697);
			JsonSerializerInternalReader.NativeMethodInfoPtr_OnDeserializing_Private_Void_JsonReader_JsonContract_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664698);
			JsonSerializerInternalReader.NativeMethodInfoPtr_OnDeserialized_Private_Void_JsonReader_JsonContract_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664699);
			JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateDictionary_Private_Object_IDictionary_JsonReader_JsonDictionaryContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664700);
			JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateMultidimensionalArray_Private_Object_IList_JsonReader_JsonArrayContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664701);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ThrowUnexpectedEndException_Private_Void_JsonReader_JsonContract_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664702);
			JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateList_Private_Object_IList_JsonReader_JsonArrayContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664703);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateISerializable_Private_Object_JsonReader_JsonISerializableContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664704);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateISerializableItem_Internal_Object_JToken_Type_JsonISerializableContract_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664705);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateDynamic_Private_Object_JsonReader_JsonDynamicContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664706);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateObjectUsingCreatorWithParameters_Private_Object_JsonReader_JsonObjectContract_JsonProperty_ObjectConstructor_1_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664707);
			JsonSerializerInternalReader.NativeMethodInfoPtr_DeserializeConvertable_Private_Object_JsonConverter_JsonReader_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664708);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ResolvePropertyAndCreatorValues_Private_List_1_CreatorPropertyContext_JsonObjectContract_JsonProperty_JsonReader_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664709);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CreateNewObject_Public_Object_JsonReader_JsonObjectContract_JsonProperty_JsonProperty_String_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664710);
			JsonSerializerInternalReader.NativeMethodInfoPtr_PopulateObject_Private_Object_Object_JsonReader_JsonObjectContract_JsonProperty_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664711);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ShouldDeserialize_Private_Boolean_JsonReader_JsonProperty_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664712);
			JsonSerializerInternalReader.NativeMethodInfoPtr_CheckPropertyName_Private_Boolean_JsonReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664713);
			JsonSerializerInternalReader.NativeMethodInfoPtr_SetExtensionData_Private_Void_JsonObjectContract_JsonProperty_JsonReader_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664714);
			JsonSerializerInternalReader.NativeMethodInfoPtr_ReadExtensionDataValue_Private_Object_JsonObjectContract_JsonProperty_JsonReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664715);
			JsonSerializerInternalReader.NativeMethodInfoPtr_EndProcessProperty_Private_Void_Object_JsonReader_JsonObjectContract_Int32_JsonProperty_PropertyPresence_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664716);
			JsonSerializerInternalReader.NativeMethodInfoPtr_SetPropertyPresence_Private_Void_JsonReader_JsonProperty_Dictionary_2_JsonProperty_PropertyPresence_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664717);
			JsonSerializerInternalReader.NativeMethodInfoPtr_HandleError_Private_Void_JsonReader_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, 100664718);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0003ECD8 File Offset: 0x0003CED8
		public JsonSerializerInternalReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_JsonSerializer_0;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr_Populate_Public_Void_JsonReader_Object_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_GetContractSafe_Private_JsonContract_Type_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_GetContract_Private_JsonContract_Type_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Object_JsonReader_Type_Boolean_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_GetInternalSerializer_Private_JsonSerializerProxy_0;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeMethodInfoPtr_CreateJToken_Private_JToken_JsonReader_JsonContract_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_CreateJObject_Private_JToken_JsonReader_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr_CreateValueInternal_Private_Object_JsonReader_Type_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr_CoerceEmptyStringToNull_Private_Static_Boolean_Type_JsonContract_String_0;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedDescription_Internal_String_JsonContract_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_GetConverter_Private_JsonConverter_JsonContract_JsonConverter_JsonContainerContract_JsonProperty_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_CreateObject_Private_Object_JsonReader_Type_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_ReadMetadataPropertiesToken_Private_Boolean_JTokenReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_byref_Object_byref_String_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_ReadMetadataProperties_Private_Boolean_JsonReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_Object_byref_Object_byref_String_0;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeMethodInfoPtr_ResolveTypeName_Private_Void_JsonReader_byref_Type_byref_JsonContract_JsonProperty_JsonContainerContract_JsonProperty_String_0;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeMethodInfoPtr_EnsureArrayContract_Private_JsonArrayContract_JsonReader_Type_JsonContract_0;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeMethodInfoPtr_CreateList_Private_Object_JsonReader_Type_JsonContract_JsonProperty_Object_String_0;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeMethodInfoPtr_HasNoDefinedType_Private_Boolean_JsonContract_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr_EnsureType_Private_Object_JsonReader_Object_CultureInfo_JsonContract_Type_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_SetPropertyValue_Private_Boolean_JsonProperty_JsonConverter_JsonContainerContract_JsonProperty_JsonReader_Object_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_CalculatePropertyDetails_Private_Boolean_JsonProperty_byref_JsonConverter_JsonContainerContract_JsonProperty_JsonReader_Object_byref_Boolean_byref_Object_byref_JsonContract_byref_Boolean_byref_Boolean_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_AddReference_Private_Void_JsonReader_String_Object_0;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_HasFlag_Private_Boolean_DefaultValueHandling_DefaultValueHandling_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSetPropertyValue_Private_Boolean_JsonProperty_JsonObjectContract_Object_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewList_Private_IList_JsonReader_JsonArrayContract_byref_Boolean_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewDictionary_Private_IDictionary_JsonReader_JsonDictionaryContract_byref_Boolean_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializing_Private_Void_JsonReader_JsonContract_Object_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_JsonReader_JsonContract_Object_0;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr_PopulateDictionary_Private_Object_IDictionary_JsonReader_JsonDictionaryContract_JsonProperty_String_0;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeMethodInfoPtr_PopulateMultidimensionalArray_Private_Object_IList_JsonReader_JsonArrayContract_JsonProperty_String_0;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeMethodInfoPtr_ThrowUnexpectedEndException_Private_Void_JsonReader_JsonContract_Object_String_0;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr_PopulateList_Private_Object_IList_JsonReader_JsonArrayContract_JsonProperty_String_0;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeMethodInfoPtr_CreateISerializable_Private_Object_JsonReader_JsonISerializableContract_JsonProperty_String_0;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeMethodInfoPtr_CreateISerializableItem_Internal_Object_JToken_Type_JsonISerializableContract_JsonProperty_0;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_CreateDynamic_Private_Object_JsonReader_JsonDynamicContract_JsonProperty_String_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_CreateObjectUsingCreatorWithParameters_Private_Object_JsonReader_JsonObjectContract_JsonProperty_ObjectConstructor_1_Object_String_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeConvertable_Private_Object_JsonConverter_JsonReader_Type_Object_0;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeMethodInfoPtr_ResolvePropertyAndCreatorValues_Private_List_1_CreatorPropertyContext_JsonObjectContract_JsonProperty_JsonReader_Type_0;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewObject_Public_Object_JsonReader_JsonObjectContract_JsonProperty_JsonProperty_String_byref_Boolean_0;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeMethodInfoPtr_PopulateObject_Private_Object_Object_JsonReader_JsonObjectContract_JsonProperty_String_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDeserialize_Private_Boolean_JsonReader_JsonProperty_Object_0;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeMethodInfoPtr_CheckPropertyName_Private_Boolean_JsonReader_String_0;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeMethodInfoPtr_SetExtensionData_Private_Void_JsonObjectContract_JsonProperty_JsonReader_String_Object_0;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeMethodInfoPtr_ReadExtensionDataValue_Private_Object_JsonObjectContract_JsonProperty_JsonReader_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeMethodInfoPtr_EndProcessProperty_Private_Void_Object_JsonReader_JsonObjectContract_Int32_JsonProperty_PropertyPresence_Boolean_0;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr_SetPropertyPresence_Private_Void_JsonReader_JsonProperty_Dictionary_2_JsonProperty_PropertyPresence_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeMethodInfoPtr_HandleError_Private_Void_JsonReader_Boolean_Int32_0;

		// Token: 0x020000E9 RID: 233
		public enum PropertyPresence
		{
			// Token: 0x04000897 RID: 2199
			None,
			// Token: 0x04000898 RID: 2200
			Null,
			// Token: 0x04000899 RID: 2201
			Value
		}

		// Token: 0x020000EA RID: 234
		public class CreatorPropertyContext : Object
		{
			// Token: 0x06000B5C RID: 2908 RVA: 0x0003ECE4 File Offset: 0x0003CEE4
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreatorPropertyContext(string name)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.CreatorPropertyContext.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B5D RID: 2909 RVA: 0x0003ED48 File Offset: 0x0003CF48
			// Note: this type is marked as 'beforefieldinit'.
			static CreatorPropertyContext()
			{
				Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, "CreatorPropertyContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr);
				JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, "Name");
				JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, "Property");
				JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_ConstructorProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, "ConstructorProperty");
				JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Presence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, "Presence");
				JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, "Value");
				JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Used = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, "Used");
				JsonSerializerInternalReader.CreatorPropertyContext.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.CreatorPropertyContext>.NativeClassPtr, 100664719);
			}

			// Token: 0x06000B5E RID: 2910 RVA: 0x00002B3B File Offset: 0x00000D3B
			public CreatorPropertyContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000326 RID: 806
			// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0003EE00 File Offset: 0x0003D000
			// (set) Token: 0x06000B60 RID: 2912 RVA: 0x0003EE29 File Offset: 0x0003D029
			public unsafe string Name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000327 RID: 807
			// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0003EE50 File Offset: 0x0003D050
			// (set) Token: 0x06000B62 RID: 2914 RVA: 0x0003EE84 File Offset: 0x0003D084
			public unsafe JsonProperty Property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000328 RID: 808
			// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0003EEAC File Offset: 0x0003D0AC
			// (set) Token: 0x06000B64 RID: 2916 RVA: 0x0003EEE0 File Offset: 0x0003D0E0
			public unsafe JsonProperty ConstructorProperty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_ConstructorProperty);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_ConstructorProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000329 RID: 809
			// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0003EF08 File Offset: 0x0003D108
			// (set) Token: 0x06000B66 RID: 2918 RVA: 0x0003EF3A File Offset: 0x0003D13A
			public Nullable<JsonSerializerInternalReader.PropertyPresence> Presence
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Presence);
					return new Nullable<JsonSerializerInternalReader.PropertyPresence>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<JsonSerializerInternalReader.PropertyPresence>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Presence), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<JsonSerializerInternalReader.PropertyPresence>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700032A RID: 810
			// (get) Token: 0x06000B67 RID: 2919 RVA: 0x0003EF70 File Offset: 0x0003D170
			// (set) Token: 0x06000B68 RID: 2920 RVA: 0x0003EFA4 File Offset: 0x0003D1A4
			public unsafe Object Value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032B RID: 811
			// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0003EFCC File Offset: 0x0003D1CC
			// (set) Token: 0x06000B6A RID: 2922 RVA: 0x0003EFF4 File Offset: 0x0003D1F4
			public unsafe bool Used
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Used);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.CreatorPropertyContext.NativeFieldInfoPtr_Used)) = value;
				}
			}

			// Token: 0x0400089A RID: 2202
			private static readonly IntPtr NativeFieldInfoPtr_Name;

			// Token: 0x0400089B RID: 2203
			private static readonly IntPtr NativeFieldInfoPtr_Property;

			// Token: 0x0400089C RID: 2204
			private static readonly IntPtr NativeFieldInfoPtr_ConstructorProperty;

			// Token: 0x0400089D RID: 2205
			private static readonly IntPtr NativeFieldInfoPtr_Presence;

			// Token: 0x0400089E RID: 2206
			private static readonly IntPtr NativeFieldInfoPtr_Value;

			// Token: 0x0400089F RID: 2207
			private static readonly IntPtr NativeFieldInfoPtr_Used;

			// Token: 0x040008A0 RID: 2208
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
		}

		// Token: 0x020000EB RID: 235
		[ObfuscatedName("Newtonsoft.Json.Serialization.JsonSerializerInternalReader/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique : Object
		{
			// Token: 0x06000B6B RID: 2923 RVA: 0x0003F018 File Offset: 0x0003D218
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B6C RID: 2924 RVA: 0x0003F064 File Offset: 0x0003D264
			[CallerCount(0)]
			public unsafe string _CreateObjectUsingCreatorWithParameters_b__38_0(JsonProperty p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__38_0_Internal_String_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B6D RID: 2925 RVA: 0x0003F0C8 File Offset: 0x0003D2C8
			[CallerCount(0)]
			public unsafe string _CreateObjectUsingCreatorWithParameters_b__38_2(JsonProperty p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__38_2_Internal_String_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000B6E RID: 2926 RVA: 0x0003F12C File Offset: 0x0003D32C
			[CallerCount(0)]
			public unsafe JsonProperty _PopulateObject_b__42_0(JsonProperty m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__PopulateObject_b__42_0_Internal_JsonProperty_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr3) : null;
				}
			}

			// Token: 0x06000B6F RID: 2927 RVA: 0x0003F19C File Offset: 0x0003D39C
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JsonSerializerInternalReader.PropertyPresence _PopulateObject_b__42_1(JsonProperty m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__PopulateObject_b__42_1_Internal_PropertyPresence_JsonProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B70 RID: 2928 RVA: 0x0003F204 File Offset: 0x0003D404
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique()
			{
				Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, "<>9");
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, "<>9__38_0");
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__38_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, "<>9__38_2");
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__42_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, "<>9__42_0");
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__42_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, "<>9__42_1");
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, 100664721);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__38_0_Internal_String_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, 100664722);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__38_2_Internal_String_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, 100664723);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__PopulateObject_b__42_0_Internal_JsonProperty_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, 100664724);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeMethodInfoPtr__PopulateObject_b__42_1_Internal_PropertyPresence_JsonProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>.NativeClassPtr, 100664725);
			}

			// Token: 0x06000B71 RID: 2929 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700032C RID: 812
			// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0003F2F8 File Offset: 0x0003D4F8
			// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0003F323 File Offset: 0x0003D523
			public unsafe static JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032D RID: 813
			// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0003F338 File Offset: 0x0003D538
			// (set) Token: 0x06000B75 RID: 2933 RVA: 0x0003F363 File Offset: 0x0003D563
			public unsafe static Func<JsonProperty, string> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032E RID: 814
			// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0003F378 File Offset: 0x0003D578
			// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0003F3A3 File Offset: 0x0003D5A3
			public unsafe static Func<JsonProperty, string> __9__38_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__38_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__38_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0003F3B8 File Offset: 0x0003D5B8
			// (set) Token: 0x06000B79 RID: 2937 RVA: 0x0003F3E3 File Offset: 0x0003D5E3
			public unsafe static Func<JsonProperty, JsonProperty> __9__42_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__42_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, JsonProperty>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__42_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0003F3F8 File Offset: 0x0003D5F8
			// (set) Token: 0x06000B7B RID: 2939 RVA: 0x0003F423 File Offset: 0x0003D623
			public unsafe static Func<JsonProperty, JsonSerializerInternalReader.PropertyPresence> __9__42_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__42_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<JsonProperty, JsonSerializerInternalReader.PropertyPresence>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedObFu2JsStPrFu2JsStUnique.NativeFieldInfoPtr___9__42_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A1 RID: 2209
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008A2 RID: 2210
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x040008A3 RID: 2211
			private static readonly IntPtr NativeFieldInfoPtr___9__38_2;

			// Token: 0x040008A4 RID: 2212
			private static readonly IntPtr NativeFieldInfoPtr___9__42_0;

			// Token: 0x040008A5 RID: 2213
			private static readonly IntPtr NativeFieldInfoPtr___9__42_1;

			// Token: 0x040008A6 RID: 2214
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008A7 RID: 2215
			private static readonly IntPtr NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__38_0_Internal_String_JsonProperty_0;

			// Token: 0x040008A8 RID: 2216
			private static readonly IntPtr NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__38_2_Internal_String_JsonProperty_0;

			// Token: 0x040008A9 RID: 2217
			private static readonly IntPtr NativeMethodInfoPtr__PopulateObject_b__42_0_Internal_JsonProperty_JsonProperty_0;

			// Token: 0x040008AA RID: 2218
			private static readonly IntPtr NativeMethodInfoPtr__PopulateObject_b__42_1_Internal_PropertyPresence_JsonProperty_0;
		}

		// Token: 0x020000EC RID: 236
		[ObfuscatedName("Newtonsoft.Json.Serialization.JsonSerializerInternalReader/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedJsprUnique : Object
		{
			// Token: 0x06000B7C RID: 2940 RVA: 0x0003F438 File Offset: 0x0003D638
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedJsprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B7D RID: 2941 RVA: 0x0003F484 File Offset: 0x0003D684
			[CallerCount(0)]
			public unsafe bool _CreateObjectUsingCreatorWithParameters_b__1(JsonSerializerInternalReader.CreatorPropertyContext p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__1_Internal_Boolean_CreatorPropertyContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x0003F4EC File Offset: 0x0003D6EC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedJsprUnique()
			{
				Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<JsonSerializerInternalReader>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr, "property");
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr, 100664726);
				JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__1_Internal_Boolean_CreatorPropertyContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique>.NativeClassPtr, 100664727);
			}

			// Token: 0x06000B7F RID: 2943 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedJsprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000331 RID: 817
			// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0003F554 File Offset: 0x0003D754
			// (set) Token: 0x06000B81 RID: 2945 RVA: 0x0003F588 File Offset: 0x0003D788
			public unsafe JsonProperty property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeFieldInfoPtr_property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<JsonProperty>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(JsonSerializerInternalReader.ObjectCompilerGeneratedNPrivateSealedJsprUnique.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008AB RID: 2219
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x040008AC RID: 2220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008AD RID: 2221
			private static readonly IntPtr NativeMethodInfoPtr__CreateObjectUsingCreatorWithParameters_b__1_Internal_Boolean_CreatorPropertyContext_0;
		}
	}
}
