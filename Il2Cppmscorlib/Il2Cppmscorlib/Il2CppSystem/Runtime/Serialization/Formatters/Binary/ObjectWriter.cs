using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050A RID: 1290
	public sealed class ObjectWriter : Object
	{
		// Token: 0x06003F85 RID: 16261 RVA: 0x0015AD4C File Offset: 0x00158F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332067, XrefRangeEnd = 1332085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectWriter(ISurrogateSelector selector, StreamingContext context, InternalFE formatterEnums, SerializationBinder binder)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selector);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formatterEnums);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr__ctor_Internal_Void_ISurrogateSelector_StreamingContext_InternalFE_SerializationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x0015ADFC File Offset: 0x00158FFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332131, RefRangeEnd = 1332132, XrefRangeStart = 1332085, XrefRangeEnd = 1332131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Serialize(Object graph, Il2CppReferenceArray<Header> inHeaders, __BinaryWriter serWriter, bool fCheck)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inHeaders);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serWriter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fCheck;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_Serialize_Internal_Void_Object_Il2CppReferenceArray_1_Header___BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x0015AE98 File Offset: 0x00159098
		public unsafe SerializationObjectManager ObjectManager
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_get_ObjectManager_Internal_get_SerializationObjectManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationObjectManager>(intPtr3) : null;
			}
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x0015AEF0 File Offset: 0x001590F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332182, RefRangeEnd = 1332183, XrefRangeStart = 1332132, XrefRangeEnd = 1332182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_Write_Private_Void_WriteObjectInfo_NameInfo_NameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x0015AF7C File Offset: 0x0015917C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332183, XrefRangeEnd = 1332210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Write(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, Il2CppStringArray memberNames, Il2CppReferenceArray<Type> memberTypes, Il2CppReferenceArray<Object> memberData, Il2CppReferenceArray<WriteObjectInfo> memberObjectInfos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypes);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberData);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberObjectInfos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_Write_Private_Void_WriteObjectInfo_NameInfo_NameInfo_Il2CppStringArray_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x0015B068 File Offset: 0x00159268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332210, XrefRangeEnd = 1332223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteMemberSetup(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, string memberName, Type memberType, Object memberData, WriteObjectInfo memberObjectInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(memberName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberData);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberObjectInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteMemberSetup_Private_Void_WriteObjectInfo_NameInfo_NameInfo_String_Type_Object_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F8B RID: 16267 RVA: 0x0015B154 File Offset: 0x00159354
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1332269, RefRangeEnd = 1332272, XrefRangeStart = 1332223, XrefRangeEnd = 1332269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteMembers(NameInfo memberNameInfo, NameInfo memberTypeNameInfo, Object memberData, WriteObjectInfo objectInfo, NameInfo typeNameInfo, WriteObjectInfo memberObjectInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypeNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberObjectInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteMembers_Private_Void_NameInfo_NameInfo_Object_WriteObjectInfo_NameInfo_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x0015B228 File Offset: 0x00159428
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332308, RefRangeEnd = 1332309, XrefRangeStart = 1332272, XrefRangeEnd = 1332308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteArray(WriteObjectInfo objectInfo, NameInfo memberNameInfo, WriteObjectInfo memberObjectInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberObjectInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteArray_Private_Void_WriteObjectInfo_NameInfo_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x0015B2B4 File Offset: 0x001594B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332311, RefRangeEnd = 1332312, XrefRangeStart = 1332309, XrefRangeEnd = 1332311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteArrayMember(WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayElemTypeNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteArrayMember_Private_Void_WriteObjectInfo_NameInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x0015B340 File Offset: 0x00159540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332312, XrefRangeEnd = 1332320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteRectangle(WriteObjectInfo objectInfo, int rank, Il2CppStructArray<int> maxA, Array array, NameInfo arrayElemNameTypeInfo, Il2CppStructArray<int> lowerBoundA)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(maxA);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arrayElemNameTypeInfo);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lowerBoundA);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteRectangle_Private_Void_WriteObjectInfo_Int32_Il2CppStructArray_1_Int32_Array_NameInfo_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x0015B40C File Offset: 0x0015960C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1332323, RefRangeEnd = 1332325, XrefRangeStart = 1332320, XrefRangeEnd = 1332323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetNext(out long objID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &objID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_GetNext_Private_Object_byref_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x0015B478 File Offset: 0x00159678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332325, XrefRangeEnd = 1332329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long InternalGetId(Object obj, bool assignUniqueIdToValueType, Type type, out bool isNew)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assignUniqueIdToValueType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isNew;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_InternalGetId_Private_Int64_Object_Boolean_Type_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x0015B520 File Offset: 0x00159720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332329, XrefRangeEnd = 1332330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long Schedule(Object obj, bool assignUniqueIdToValueType, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assignUniqueIdToValueType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_Schedule_Private_Int64_Object_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003F92 RID: 16274 RVA: 0x0015B5B4 File Offset: 0x001597B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1332335, RefRangeEnd = 1332337, XrefRangeStart = 1332330, XrefRangeEnd = 1332335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long Schedule(Object obj, bool assignUniqueIdToValueType, Type type, WriteObjectInfo objectInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref assignUniqueIdToValueType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_Schedule_Private_Int64_Object_Boolean_Type_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003F93 RID: 16275 RVA: 0x0015B660 File Offset: 0x00159860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332346, RefRangeEnd = 1332347, XrefRangeStart = 1332337, XrefRangeEnd = 1332346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WriteKnownValueClass(NameInfo memberNameInfo, NameInfo typeNameInfo, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteKnownValueClass_Private_Boolean_NameInfo_NameInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003F94 RID: 16276 RVA: 0x0015B6F8 File Offset: 0x001598F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332347, XrefRangeEnd = 1332349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteObjectRef(NameInfo nameInfo, long objectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref objectId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteObjectRef_Private_Void_NameInfo_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F95 RID: 16277 RVA: 0x0015B764 File Offset: 0x00159964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332349, XrefRangeEnd = 1332353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteString(NameInfo memberNameInfo, NameInfo typeNameInfo, Object stringObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stringObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteString_Private_Void_NameInfo_NameInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F96 RID: 16278 RVA: 0x0015B7F0 File Offset: 0x001599F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332353, XrefRangeEnd = 1332361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckForNull(WriteObjectInfo objectInfo, NameInfo memberNameInfo, NameInfo typeNameInfo, Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNameInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeNameInfo);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_CheckForNull_Private_Boolean_WriteObjectInfo_NameInfo_NameInfo_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003F97 RID: 16279 RVA: 0x0015B8A0 File Offset: 0x00159AA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1332368, RefRangeEnd = 1332369, XrefRangeStart = 1332361, XrefRangeEnd = 1332368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteSerializedStreamHeader(long topId, long headerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref topId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref headerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_WriteSerializedStreamHeader_Private_Void_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F98 RID: 16280 RVA: 0x0015B908 File Offset: 0x00159B08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1332376, RefRangeEnd = 1332378, XrefRangeStart = 1332369, XrefRangeEnd = 1332376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo TypeToNameInfo(Type type, WriteObjectInfo objectInfo, InternalPrimitiveTypeE code, NameInfo nameInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref code;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_Type_WriteObjectInfo_InternalPrimitiveTypeE_NameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameInfo>(intPtr3) : null;
		}

		// Token: 0x06003F99 RID: 16281 RVA: 0x0015B9B8 File Offset: 0x00159BB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332378, XrefRangeEnd = 1332381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo TypeToNameInfo(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003F9A RID: 16282 RVA: 0x0015BA28 File Offset: 0x00159C28
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1332386, RefRangeEnd = 1332390, XrefRangeStart = 1332381, XrefRangeEnd = 1332386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo TypeToNameInfo(WriteObjectInfo objectInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003F9B RID: 16283 RVA: 0x0015BA98 File Offset: 0x00159C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332390, XrefRangeEnd = 1332392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo TypeToNameInfo(WriteObjectInfo objectInfo, NameInfo nameInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_WriteObjectInfo_NameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameInfo>(intPtr3) : null;
		}

		// Token: 0x06003F9C RID: 16284 RVA: 0x0015BB20 File Offset: 0x00159D20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332392, XrefRangeEnd = 1332399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TypeToNameInfo(Type type, NameInfo nameInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nameInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_Void_Type_NameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003F9D RID: 16285 RVA: 0x0015BB94 File Offset: 0x00159D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332399, XrefRangeEnd = 1332401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo MemberToNameInfo(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_MemberToNameInfo_Private_NameInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003F9E RID: 16286 RVA: 0x0015BC04 File Offset: 0x00159E04
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1332406, RefRangeEnd = 1332420, XrefRangeStart = 1332401, XrefRangeEnd = 1332406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InternalPrimitiveTypeE ToCode(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_ToCode_Internal_InternalPrimitiveTypeE_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003F9F RID: 16287 RVA: 0x0015BC6C File Offset: 0x00159E6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1332452, RefRangeEnd = 1332455, XrefRangeStart = 1332420, XrefRangeEnd = 1332452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetAssemblyId(WriteObjectInfo objectInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_GetAssemblyId_Private_Int64_WriteObjectInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003FA0 RID: 16288 RVA: 0x0015BCD4 File Offset: 0x00159ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332455, XrefRangeEnd = 1332457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetType(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_GetType_Private_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003FA1 RID: 16289 RVA: 0x0015BD44 File Offset: 0x00159F44
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1332462, RefRangeEnd = 1332477, XrefRangeStart = 1332457, XrefRangeEnd = 1332462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameInfo GetNameInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_GetNameInfo_Private_NameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NameInfo>(intPtr3) : null;
		}

		// Token: 0x06003FA2 RID: 16290 RVA: 0x0015BD9C File Offset: 0x00159F9C
		[CallerCount(0)]
		public unsafe bool CheckTypeFormat(FormatterTypeStyle test, FormatterTypeStyle want)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref test;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref want;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_CheckTypeFormat_Private_Boolean_FormatterTypeStyle_FormatterTypeStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003FA3 RID: 16291 RVA: 0x0015BE14 File Offset: 0x0015A014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1332477, XrefRangeEnd = 1332479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PutNameInfo(NameInfo nameInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nameInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjectWriter.NativeMethodInfoPtr_PutNameInfo_Private_Void_NameInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003FA4 RID: 16292 RVA: 0x0015BE70 File Offset: 0x0015A070
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectWriter()
		{
			Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ObjectWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr);
			ObjectWriter.NativeFieldInfoPtr_m_objectQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_objectQueue");
			ObjectWriter.NativeFieldInfoPtr_m_idGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_idGenerator");
			ObjectWriter.NativeFieldInfoPtr_m_currentId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_currentId");
			ObjectWriter.NativeFieldInfoPtr_m_surrogates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_surrogates");
			ObjectWriter.NativeFieldInfoPtr_m_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_context");
			ObjectWriter.NativeFieldInfoPtr_serWriter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "serWriter");
			ObjectWriter.NativeFieldInfoPtr_m_objectManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_objectManager");
			ObjectWriter.NativeFieldInfoPtr_topId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "topId");
			ObjectWriter.NativeFieldInfoPtr_topName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "topName");
			ObjectWriter.NativeFieldInfoPtr_headers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "headers");
			ObjectWriter.NativeFieldInfoPtr_formatterEnums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "formatterEnums");
			ObjectWriter.NativeFieldInfoPtr_m_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_binder");
			ObjectWriter.NativeFieldInfoPtr_serObjectInfoInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "serObjectInfoInit");
			ObjectWriter.NativeFieldInfoPtr_m_formatterConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "m_formatterConverter");
			ObjectWriter.NativeFieldInfoPtr_crossAppDomainArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "crossAppDomainArray");
			ObjectWriter.NativeFieldInfoPtr_previousObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "previousObj");
			ObjectWriter.NativeFieldInfoPtr_previousId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "previousId");
			ObjectWriter.NativeFieldInfoPtr_previousType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "previousType");
			ObjectWriter.NativeFieldInfoPtr_previousCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "previousCode");
			ObjectWriter.NativeFieldInfoPtr_assemblyToIdTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "assemblyToIdTable");
			ObjectWriter.NativeFieldInfoPtr_niPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, "niPool");
			ObjectWriter.NativeMethodInfoPtr__ctor_Internal_Void_ISurrogateSelector_StreamingContext_InternalFE_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671871);
			ObjectWriter.NativeMethodInfoPtr_Serialize_Internal_Void_Object_Il2CppReferenceArray_1_Header___BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671872);
			ObjectWriter.NativeMethodInfoPtr_get_ObjectManager_Internal_get_SerializationObjectManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671873);
			ObjectWriter.NativeMethodInfoPtr_Write_Private_Void_WriteObjectInfo_NameInfo_NameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671874);
			ObjectWriter.NativeMethodInfoPtr_Write_Private_Void_WriteObjectInfo_NameInfo_NameInfo_Il2CppStringArray_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671875);
			ObjectWriter.NativeMethodInfoPtr_WriteMemberSetup_Private_Void_WriteObjectInfo_NameInfo_NameInfo_String_Type_Object_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671876);
			ObjectWriter.NativeMethodInfoPtr_WriteMembers_Private_Void_NameInfo_NameInfo_Object_WriteObjectInfo_NameInfo_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671877);
			ObjectWriter.NativeMethodInfoPtr_WriteArray_Private_Void_WriteObjectInfo_NameInfo_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671878);
			ObjectWriter.NativeMethodInfoPtr_WriteArrayMember_Private_Void_WriteObjectInfo_NameInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671879);
			ObjectWriter.NativeMethodInfoPtr_WriteRectangle_Private_Void_WriteObjectInfo_Int32_Il2CppStructArray_1_Int32_Array_NameInfo_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671880);
			ObjectWriter.NativeMethodInfoPtr_GetNext_Private_Object_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671881);
			ObjectWriter.NativeMethodInfoPtr_InternalGetId_Private_Int64_Object_Boolean_Type_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671882);
			ObjectWriter.NativeMethodInfoPtr_Schedule_Private_Int64_Object_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671883);
			ObjectWriter.NativeMethodInfoPtr_Schedule_Private_Int64_Object_Boolean_Type_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671884);
			ObjectWriter.NativeMethodInfoPtr_WriteKnownValueClass_Private_Boolean_NameInfo_NameInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671885);
			ObjectWriter.NativeMethodInfoPtr_WriteObjectRef_Private_Void_NameInfo_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671886);
			ObjectWriter.NativeMethodInfoPtr_WriteString_Private_Void_NameInfo_NameInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671887);
			ObjectWriter.NativeMethodInfoPtr_CheckForNull_Private_Boolean_WriteObjectInfo_NameInfo_NameInfo_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671888);
			ObjectWriter.NativeMethodInfoPtr_WriteSerializedStreamHeader_Private_Void_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671889);
			ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_Type_WriteObjectInfo_InternalPrimitiveTypeE_NameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671890);
			ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671891);
			ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671892);
			ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_WriteObjectInfo_NameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671893);
			ObjectWriter.NativeMethodInfoPtr_TypeToNameInfo_Private_Void_Type_NameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671894);
			ObjectWriter.NativeMethodInfoPtr_MemberToNameInfo_Private_NameInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671895);
			ObjectWriter.NativeMethodInfoPtr_ToCode_Internal_InternalPrimitiveTypeE_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671896);
			ObjectWriter.NativeMethodInfoPtr_GetAssemblyId_Private_Int64_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671897);
			ObjectWriter.NativeMethodInfoPtr_GetType_Private_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671898);
			ObjectWriter.NativeMethodInfoPtr_GetNameInfo_Private_NameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671899);
			ObjectWriter.NativeMethodInfoPtr_CheckTypeFormat_Private_Boolean_FormatterTypeStyle_FormatterTypeStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671900);
			ObjectWriter.NativeMethodInfoPtr_PutNameInfo_Private_Void_NameInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjectWriter>.NativeClassPtr, 100671901);
		}

		// Token: 0x06003FA5 RID: 16293 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjectWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F07 RID: 3847
		// (get) Token: 0x06003FA6 RID: 16294 RVA: 0x0015C2B0 File Offset: 0x0015A4B0
		// (set) Token: 0x06003FA7 RID: 16295 RVA: 0x0015C2E4 File Offset: 0x0015A4E4
		public unsafe Queue m_objectQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_objectQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_objectQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F08 RID: 3848
		// (get) Token: 0x06003FA8 RID: 16296 RVA: 0x0015C30C File Offset: 0x0015A50C
		// (set) Token: 0x06003FA9 RID: 16297 RVA: 0x0015C340 File Offset: 0x0015A540
		public unsafe ObjectIDGenerator m_idGenerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_idGenerator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectIDGenerator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_idGenerator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F09 RID: 3849
		// (get) Token: 0x06003FAA RID: 16298 RVA: 0x0015C368 File Offset: 0x0015A568
		// (set) Token: 0x06003FAB RID: 16299 RVA: 0x0015C390 File Offset: 0x0015A590
		public unsafe int m_currentId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_currentId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_currentId)) = value;
			}
		}

		// Token: 0x17000F0A RID: 3850
		// (get) Token: 0x06003FAC RID: 16300 RVA: 0x0015C3B4 File Offset: 0x0015A5B4
		// (set) Token: 0x06003FAD RID: 16301 RVA: 0x0015C3E8 File Offset: 0x0015A5E8
		public unsafe ISurrogateSelector m_surrogates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_surrogates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISurrogateSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_surrogates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06003FAE RID: 16302 RVA: 0x0015C410 File Offset: 0x0015A610
		// (set) Token: 0x06003FAF RID: 16303 RVA: 0x0015C442 File Offset: 0x0015A642
		public StreamingContext m_context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x06003FB0 RID: 16304 RVA: 0x0015C478 File Offset: 0x0015A678
		// (set) Token: 0x06003FB1 RID: 16305 RVA: 0x0015C4AC File Offset: 0x0015A6AC
		public unsafe __BinaryWriter serWriter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_serWriter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<__BinaryWriter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_serWriter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x06003FB2 RID: 16306 RVA: 0x0015C4D4 File Offset: 0x0015A6D4
		// (set) Token: 0x06003FB3 RID: 16307 RVA: 0x0015C508 File Offset: 0x0015A708
		public unsafe SerializationObjectManager m_objectManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_objectManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationObjectManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_objectManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003FB4 RID: 16308 RVA: 0x0015C530 File Offset: 0x0015A730
		// (set) Token: 0x06003FB5 RID: 16309 RVA: 0x0015C558 File Offset: 0x0015A758
		public unsafe long topId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_topId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_topId)) = value;
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x0015C57C File Offset: 0x0015A77C
		// (set) Token: 0x06003FB7 RID: 16311 RVA: 0x0015C5A5 File Offset: 0x0015A7A5
		public unsafe string topName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_topName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_topName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x0015C5CC File Offset: 0x0015A7CC
		// (set) Token: 0x06003FB9 RID: 16313 RVA: 0x0015C600 File Offset: 0x0015A800
		public unsafe Il2CppReferenceArray<Header> headers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_headers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Header>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_headers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003FBA RID: 16314 RVA: 0x0015C628 File Offset: 0x0015A828
		// (set) Token: 0x06003FBB RID: 16315 RVA: 0x0015C65C File Offset: 0x0015A85C
		public unsafe InternalFE formatterEnums
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_formatterEnums);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InternalFE>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_formatterEnums), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06003FBC RID: 16316 RVA: 0x0015C684 File Offset: 0x0015A884
		// (set) Token: 0x06003FBD RID: 16317 RVA: 0x0015C6B8 File Offset: 0x0015A8B8
		public unsafe SerializationBinder m_binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_binder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06003FBE RID: 16318 RVA: 0x0015C6E0 File Offset: 0x0015A8E0
		// (set) Token: 0x06003FBF RID: 16319 RVA: 0x0015C714 File Offset: 0x0015A914
		public unsafe SerObjectInfoInit serObjectInfoInit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_serObjectInfoInit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerObjectInfoInit>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_serObjectInfoInit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06003FC0 RID: 16320 RVA: 0x0015C73C File Offset: 0x0015A93C
		// (set) Token: 0x06003FC1 RID: 16321 RVA: 0x0015C770 File Offset: 0x0015A970
		public unsafe IFormatterConverter m_formatterConverter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_formatterConverter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFormatterConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_m_formatterConverter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06003FC2 RID: 16322 RVA: 0x0015C798 File Offset: 0x0015A998
		// (set) Token: 0x06003FC3 RID: 16323 RVA: 0x0015C7CC File Offset: 0x0015A9CC
		public unsafe Il2CppReferenceArray<Object> crossAppDomainArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_crossAppDomainArray);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_crossAppDomainArray), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003FC4 RID: 16324 RVA: 0x0015C7F4 File Offset: 0x0015A9F4
		// (set) Token: 0x06003FC5 RID: 16325 RVA: 0x0015C828 File Offset: 0x0015AA28
		public unsafe Object previousObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06003FC6 RID: 16326 RVA: 0x0015C850 File Offset: 0x0015AA50
		// (set) Token: 0x06003FC7 RID: 16327 RVA: 0x0015C878 File Offset: 0x0015AA78
		public unsafe long previousId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousId)) = value;
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x06003FC8 RID: 16328 RVA: 0x0015C89C File Offset: 0x0015AA9C
		// (set) Token: 0x06003FC9 RID: 16329 RVA: 0x0015C8D0 File Offset: 0x0015AAD0
		public unsafe Type previousType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06003FCA RID: 16330 RVA: 0x0015C8F8 File Offset: 0x0015AAF8
		// (set) Token: 0x06003FCB RID: 16331 RVA: 0x0015C920 File Offset: 0x0015AB20
		public unsafe InternalPrimitiveTypeE previousCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_previousCode)) = value;
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06003FCC RID: 16332 RVA: 0x0015C944 File Offset: 0x0015AB44
		// (set) Token: 0x06003FCD RID: 16333 RVA: 0x0015C978 File Offset: 0x0015AB78
		public unsafe Hashtable assemblyToIdTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_assemblyToIdTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_assemblyToIdTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06003FCE RID: 16334 RVA: 0x0015C9A0 File Offset: 0x0015ABA0
		// (set) Token: 0x06003FCF RID: 16335 RVA: 0x0015C9D4 File Offset: 0x0015ABD4
		public unsafe SerStack niPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_niPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjectWriter.NativeFieldInfoPtr_niPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003572 RID: 13682
		private static readonly IntPtr NativeFieldInfoPtr_m_objectQueue;

		// Token: 0x04003573 RID: 13683
		private static readonly IntPtr NativeFieldInfoPtr_m_idGenerator;

		// Token: 0x04003574 RID: 13684
		private static readonly IntPtr NativeFieldInfoPtr_m_currentId;

		// Token: 0x04003575 RID: 13685
		private static readonly IntPtr NativeFieldInfoPtr_m_surrogates;

		// Token: 0x04003576 RID: 13686
		private static readonly IntPtr NativeFieldInfoPtr_m_context;

		// Token: 0x04003577 RID: 13687
		private static readonly IntPtr NativeFieldInfoPtr_serWriter;

		// Token: 0x04003578 RID: 13688
		private static readonly IntPtr NativeFieldInfoPtr_m_objectManager;

		// Token: 0x04003579 RID: 13689
		private static readonly IntPtr NativeFieldInfoPtr_topId;

		// Token: 0x0400357A RID: 13690
		private static readonly IntPtr NativeFieldInfoPtr_topName;

		// Token: 0x0400357B RID: 13691
		private static readonly IntPtr NativeFieldInfoPtr_headers;

		// Token: 0x0400357C RID: 13692
		private static readonly IntPtr NativeFieldInfoPtr_formatterEnums;

		// Token: 0x0400357D RID: 13693
		private static readonly IntPtr NativeFieldInfoPtr_m_binder;

		// Token: 0x0400357E RID: 13694
		private static readonly IntPtr NativeFieldInfoPtr_serObjectInfoInit;

		// Token: 0x0400357F RID: 13695
		private static readonly IntPtr NativeFieldInfoPtr_m_formatterConverter;

		// Token: 0x04003580 RID: 13696
		private static readonly IntPtr NativeFieldInfoPtr_crossAppDomainArray;

		// Token: 0x04003581 RID: 13697
		private static readonly IntPtr NativeFieldInfoPtr_previousObj;

		// Token: 0x04003582 RID: 13698
		private static readonly IntPtr NativeFieldInfoPtr_previousId;

		// Token: 0x04003583 RID: 13699
		private static readonly IntPtr NativeFieldInfoPtr_previousType;

		// Token: 0x04003584 RID: 13700
		private static readonly IntPtr NativeFieldInfoPtr_previousCode;

		// Token: 0x04003585 RID: 13701
		private static readonly IntPtr NativeFieldInfoPtr_assemblyToIdTable;

		// Token: 0x04003586 RID: 13702
		private static readonly IntPtr NativeFieldInfoPtr_niPool;

		// Token: 0x04003587 RID: 13703
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ISurrogateSelector_StreamingContext_InternalFE_SerializationBinder_0;

		// Token: 0x04003588 RID: 13704
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Internal_Void_Object_Il2CppReferenceArray_1_Header___BinaryWriter_Boolean_0;

		// Token: 0x04003589 RID: 13705
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectManager_Internal_get_SerializationObjectManager_0;

		// Token: 0x0400358A RID: 13706
		private static readonly IntPtr NativeMethodInfoPtr_Write_Private_Void_WriteObjectInfo_NameInfo_NameInfo_0;

		// Token: 0x0400358B RID: 13707
		private static readonly IntPtr NativeMethodInfoPtr_Write_Private_Void_WriteObjectInfo_NameInfo_NameInfo_Il2CppStringArray_Il2CppReferenceArray_1_Type_Il2CppReferenceArray_1_Object_Il2CppReferenceArray_1_WriteObjectInfo_0;

		// Token: 0x0400358C RID: 13708
		private static readonly IntPtr NativeMethodInfoPtr_WriteMemberSetup_Private_Void_WriteObjectInfo_NameInfo_NameInfo_String_Type_Object_WriteObjectInfo_0;

		// Token: 0x0400358D RID: 13709
		private static readonly IntPtr NativeMethodInfoPtr_WriteMembers_Private_Void_NameInfo_NameInfo_Object_WriteObjectInfo_NameInfo_WriteObjectInfo_0;

		// Token: 0x0400358E RID: 13710
		private static readonly IntPtr NativeMethodInfoPtr_WriteArray_Private_Void_WriteObjectInfo_NameInfo_WriteObjectInfo_0;

		// Token: 0x0400358F RID: 13711
		private static readonly IntPtr NativeMethodInfoPtr_WriteArrayMember_Private_Void_WriteObjectInfo_NameInfo_Object_0;

		// Token: 0x04003590 RID: 13712
		private static readonly IntPtr NativeMethodInfoPtr_WriteRectangle_Private_Void_WriteObjectInfo_Int32_Il2CppStructArray_1_Int32_Array_NameInfo_Il2CppStructArray_1_Int32_0;

		// Token: 0x04003591 RID: 13713
		private static readonly IntPtr NativeMethodInfoPtr_GetNext_Private_Object_byref_Int64_0;

		// Token: 0x04003592 RID: 13714
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetId_Private_Int64_Object_Boolean_Type_byref_Boolean_0;

		// Token: 0x04003593 RID: 13715
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Private_Int64_Object_Boolean_Type_0;

		// Token: 0x04003594 RID: 13716
		private static readonly IntPtr NativeMethodInfoPtr_Schedule_Private_Int64_Object_Boolean_Type_WriteObjectInfo_0;

		// Token: 0x04003595 RID: 13717
		private static readonly IntPtr NativeMethodInfoPtr_WriteKnownValueClass_Private_Boolean_NameInfo_NameInfo_Object_0;

		// Token: 0x04003596 RID: 13718
		private static readonly IntPtr NativeMethodInfoPtr_WriteObjectRef_Private_Void_NameInfo_Int64_0;

		// Token: 0x04003597 RID: 13719
		private static readonly IntPtr NativeMethodInfoPtr_WriteString_Private_Void_NameInfo_NameInfo_Object_0;

		// Token: 0x04003598 RID: 13720
		private static readonly IntPtr NativeMethodInfoPtr_CheckForNull_Private_Boolean_WriteObjectInfo_NameInfo_NameInfo_Object_0;

		// Token: 0x04003599 RID: 13721
		private static readonly IntPtr NativeMethodInfoPtr_WriteSerializedStreamHeader_Private_Void_Int64_Int64_0;

		// Token: 0x0400359A RID: 13722
		private static readonly IntPtr NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_Type_WriteObjectInfo_InternalPrimitiveTypeE_NameInfo_0;

		// Token: 0x0400359B RID: 13723
		private static readonly IntPtr NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_Type_0;

		// Token: 0x0400359C RID: 13724
		private static readonly IntPtr NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_WriteObjectInfo_0;

		// Token: 0x0400359D RID: 13725
		private static readonly IntPtr NativeMethodInfoPtr_TypeToNameInfo_Private_NameInfo_WriteObjectInfo_NameInfo_0;

		// Token: 0x0400359E RID: 13726
		private static readonly IntPtr NativeMethodInfoPtr_TypeToNameInfo_Private_Void_Type_NameInfo_0;

		// Token: 0x0400359F RID: 13727
		private static readonly IntPtr NativeMethodInfoPtr_MemberToNameInfo_Private_NameInfo_String_0;

		// Token: 0x040035A0 RID: 13728
		private static readonly IntPtr NativeMethodInfoPtr_ToCode_Internal_InternalPrimitiveTypeE_Type_0;

		// Token: 0x040035A1 RID: 13729
		private static readonly IntPtr NativeMethodInfoPtr_GetAssemblyId_Private_Int64_WriteObjectInfo_0;

		// Token: 0x040035A2 RID: 13730
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Private_Type_Object_0;

		// Token: 0x040035A3 RID: 13731
		private static readonly IntPtr NativeMethodInfoPtr_GetNameInfo_Private_NameInfo_0;

		// Token: 0x040035A4 RID: 13732
		private static readonly IntPtr NativeMethodInfoPtr_CheckTypeFormat_Private_Boolean_FormatterTypeStyle_FormatterTypeStyle_0;

		// Token: 0x040035A5 RID: 13733
		private static readonly IntPtr NativeMethodInfoPtr_PutNameInfo_Private_Void_NameInfo_0;
	}
}
