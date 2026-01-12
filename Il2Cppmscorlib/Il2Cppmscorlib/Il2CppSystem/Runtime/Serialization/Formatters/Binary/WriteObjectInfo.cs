using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000502 RID: 1282
	public sealed class WriteObjectInfo : Object
	{
		// Token: 0x06003E8F RID: 16015 RVA: 0x0015604C File Offset: 0x0015424C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WriteObjectInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x00156098 File Offset: 0x00154298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331171, XrefRangeEnd = 1331173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ObjectEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_ObjectEnd_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x001560DC File Offset: 0x001542DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331173, XrefRangeEnd = 1331180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InternalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InternalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x00156120 File Offset: 0x00154320
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331182, RefRangeEnd = 1331184, XrefRangeStart = 1331180, XrefRangeEnd = 1331182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WriteObjectInfo Serialize(Object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectWriter);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_Serialize_Internal_Static_WriteObjectInfo_Object_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_ObjectWriter_SerializationBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WriteObjectInfo>(intPtr3) : null;
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x00156214 File Offset: 0x00154414
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331207, RefRangeEnd = 1331208, XrefRangeStart = 1331184, XrefRangeEnd = 1331207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSerialize(Object obj, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, ObjectWriter objectWriter, SerializationBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectWriter);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InitSerialize_Internal_Void_Object_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_ObjectWriter_SerializationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x00156304 File Offset: 0x00154504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331210, RefRangeEnd = 1331211, XrefRangeStart = 1331208, XrefRangeEnd = 1331210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WriteObjectInfo Serialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_Serialize_Internal_Static_WriteObjectInfo_Type_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_SerializationBinder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WriteObjectInfo>(intPtr3) : null;
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x001563E0 File Offset: 0x001545E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331264, RefRangeEnd = 1331266, XrefRangeStart = 1331211, XrefRangeEnd = 1331264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSerialize(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, SerializationBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InitSerialize_Internal_Void_Type_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_SerializationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x001564B8 File Offset: 0x001546B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331305, RefRangeEnd = 1331306, XrefRangeStart = 1331266, XrefRangeEnd = 1331305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSiWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InitSiWrite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x001564FC File Offset: 0x001546FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331306, XrefRangeEnd = 1331312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckTypeForwardedFrom(SerObjectInfoCache cache, Type objectType, string binderAssemblyString)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(binderAssemblyString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_CheckTypeForwardedFrom_Private_Static_Void_SerObjectInfoCache_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x00156578 File Offset: 0x00154778
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331321, RefRangeEnd = 1331322, XrefRangeStart = 1331312, XrefRangeEnd = 1331321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitNoMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InitNoMembers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E99 RID: 16025 RVA: 0x001565BC File Offset: 0x001547BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331353, RefRangeEnd = 1331354, XrefRangeStart = 1331322, XrefRangeEnd = 1331353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitMemberInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InitMemberInfo_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003E9A RID: 16026 RVA: 0x00156600 File Offset: 0x00154800
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331354, RefRangeEnd = 1331355, XrefRangeStart = 1331354, XrefRangeEnd = 1331354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetTypeFullName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_GetTypeFullName_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003E9B RID: 16027 RVA: 0x0015664C File Offset: 0x0015484C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331355, RefRangeEnd = 1331356, XrefRangeStart = 1331355, XrefRangeEnd = 1331355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAssemblyString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_GetAssemblyString_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x00156698 File Offset: 0x00154898
		[CallerCount(0)]
		public unsafe void InvokeSerializationBinder(SerializationBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_InvokeSerializationBinder_Private_Void_SerializationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x001566F4 File Offset: 0x001548F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331359, RefRangeEnd = 1331360, XrefRangeStart = 1331356, XrefRangeEnd = 1331359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetMemberType(MemberInfo objMember)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objMember);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_GetMemberType_Internal_Type_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x00156764 File Offset: 0x00154964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331360, XrefRangeEnd = 1331363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetMemberInfo(out Il2CppStringArray outMemberNames, out Il2CppReferenceArray<Type> outMemberTypes, out Il2CppReferenceArray<Object> outMemberData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_GetMemberInfo_Internal_Void_byref_Il2CppStringArray_byref_Il2CppReferenceArray_1_Type_byref_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			IntPtr intPtr6 = intPtr;
			outMemberNames = ((intPtr6 == 0) ? null : new Il2CppStringArray(intPtr6));
			IntPtr intPtr7 = intPtr2;
			outMemberTypes = ((intPtr7 == 0) ? null : new Il2CppReferenceArray(intPtr7));
			IntPtr intPtr8 = intPtr3;
			outMemberData = ((intPtr8 == 0) ? null : new Il2CppReferenceArray(intPtr8));
		}

		// Token: 0x06003E9F RID: 16031 RVA: 0x00156834 File Offset: 0x00154A34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1331373, RefRangeEnd = 1331376, XrefRangeStart = 1331363, XrefRangeEnd = 1331373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WriteObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_GetObjectInfo_Private_Static_WriteObjectInfo_SerObjectInfoInit_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WriteObjectInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003EA0 RID: 16032 RVA: 0x00156894 File Offset: 0x00154A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331376, XrefRangeEnd = 1331378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PutObjectInfo(SerObjectInfoInit serObjectInfoInit, WriteObjectInfo objectInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteObjectInfo.NativeMethodInfoPtr_PutObjectInfo_Private_Static_Void_SerObjectInfoInit_WriteObjectInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003EA1 RID: 16033 RVA: 0x001568F8 File Offset: 0x00154AF8
		// Note: this type is marked as 'beforefieldinit'.
		static WriteObjectInfo()
		{
			Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "WriteObjectInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr);
			WriteObjectInfo.NativeFieldInfoPtr_objectInfoId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "objectInfoId");
			WriteObjectInfo.NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "obj");
			WriteObjectInfo.NativeFieldInfoPtr_objectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "objectType");
			WriteObjectInfo.NativeFieldInfoPtr_isSi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "isSi");
			WriteObjectInfo.NativeFieldInfoPtr_isNamed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "isNamed");
			WriteObjectInfo.NativeFieldInfoPtr_isTyped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "isTyped");
			WriteObjectInfo.NativeFieldInfoPtr_isArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "isArray");
			WriteObjectInfo.NativeFieldInfoPtr_si = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "si");
			WriteObjectInfo.NativeFieldInfoPtr_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "cache");
			WriteObjectInfo.NativeFieldInfoPtr_memberData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "memberData");
			WriteObjectInfo.NativeFieldInfoPtr_serializationSurrogate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "serializationSurrogate");
			WriteObjectInfo.NativeFieldInfoPtr_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "context");
			WriteObjectInfo.NativeFieldInfoPtr_serObjectInfoInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "serObjectInfoInit");
			WriteObjectInfo.NativeFieldInfoPtr_objectId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "objectId");
			WriteObjectInfo.NativeFieldInfoPtr_assemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "assemId");
			WriteObjectInfo.NativeFieldInfoPtr_binderTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "binderTypeName");
			WriteObjectInfo.NativeFieldInfoPtr_binderAssemblyString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, "binderAssemblyString");
			WriteObjectInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671789);
			WriteObjectInfo.NativeMethodInfoPtr_ObjectEnd_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671790);
			WriteObjectInfo.NativeMethodInfoPtr_InternalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671791);
			WriteObjectInfo.NativeMethodInfoPtr_Serialize_Internal_Static_WriteObjectInfo_Object_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_ObjectWriter_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671792);
			WriteObjectInfo.NativeMethodInfoPtr_InitSerialize_Internal_Void_Object_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_ObjectWriter_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671793);
			WriteObjectInfo.NativeMethodInfoPtr_Serialize_Internal_Static_WriteObjectInfo_Type_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671794);
			WriteObjectInfo.NativeMethodInfoPtr_InitSerialize_Internal_Void_Type_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671795);
			WriteObjectInfo.NativeMethodInfoPtr_InitSiWrite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671796);
			WriteObjectInfo.NativeMethodInfoPtr_CheckTypeForwardedFrom_Private_Static_Void_SerObjectInfoCache_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671797);
			WriteObjectInfo.NativeMethodInfoPtr_InitNoMembers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671798);
			WriteObjectInfo.NativeMethodInfoPtr_InitMemberInfo_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671799);
			WriteObjectInfo.NativeMethodInfoPtr_GetTypeFullName_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671800);
			WriteObjectInfo.NativeMethodInfoPtr_GetAssemblyString_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671801);
			WriteObjectInfo.NativeMethodInfoPtr_InvokeSerializationBinder_Private_Void_SerializationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671802);
			WriteObjectInfo.NativeMethodInfoPtr_GetMemberType_Internal_Type_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671803);
			WriteObjectInfo.NativeMethodInfoPtr_GetMemberInfo_Internal_Void_byref_Il2CppStringArray_byref_Il2CppReferenceArray_1_Type_byref_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671804);
			WriteObjectInfo.NativeMethodInfoPtr_GetObjectInfo_Private_Static_WriteObjectInfo_SerObjectInfoInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671805);
			WriteObjectInfo.NativeMethodInfoPtr_PutObjectInfo_Private_Static_Void_SerObjectInfoInit_WriteObjectInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteObjectInfo>.NativeClassPtr, 100671806);
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x0000215C File Offset: 0x0000035C
		public WriteObjectInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x00156BE4 File Offset: 0x00154DE4
		// (set) Token: 0x06003EA4 RID: 16036 RVA: 0x00156C0C File Offset: 0x00154E0C
		public unsafe int objectInfoId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_objectInfoId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_objectInfoId)) = value;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x00156C30 File Offset: 0x00154E30
		// (set) Token: 0x06003EA6 RID: 16038 RVA: 0x00156C64 File Offset: 0x00154E64
		public unsafe Object obj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_obj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_obj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x00156C8C File Offset: 0x00154E8C
		// (set) Token: 0x06003EA8 RID: 16040 RVA: 0x00156CC0 File Offset: 0x00154EC0
		public unsafe Type objectType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_objectType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_objectType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x00156CE8 File Offset: 0x00154EE8
		// (set) Token: 0x06003EAA RID: 16042 RVA: 0x00156D10 File Offset: 0x00154F10
		public unsafe bool isSi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isSi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isSi)) = value;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00156D34 File Offset: 0x00154F34
		// (set) Token: 0x06003EAC RID: 16044 RVA: 0x00156D5C File Offset: 0x00154F5C
		public unsafe bool isNamed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isNamed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isNamed)) = value;
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x00156D80 File Offset: 0x00154F80
		// (set) Token: 0x06003EAE RID: 16046 RVA: 0x00156DA8 File Offset: 0x00154FA8
		public unsafe bool isTyped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isTyped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isTyped)) = value;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x00156DCC File Offset: 0x00154FCC
		// (set) Token: 0x06003EB0 RID: 16048 RVA: 0x00156DF4 File Offset: 0x00154FF4
		public unsafe bool isArray
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isArray);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_isArray)) = value;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x00156E18 File Offset: 0x00155018
		// (set) Token: 0x06003EB2 RID: 16050 RVA: 0x00156E4C File Offset: 0x0015504C
		public unsafe SerializationInfo si
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_si);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerializationInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_si), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x00156E74 File Offset: 0x00155074
		// (set) Token: 0x06003EB4 RID: 16052 RVA: 0x00156EA8 File Offset: 0x001550A8
		public unsafe SerObjectInfoCache cache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_cache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerObjectInfoCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_cache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x00156ED0 File Offset: 0x001550D0
		// (set) Token: 0x06003EB6 RID: 16054 RVA: 0x00156F04 File Offset: 0x00155104
		public unsafe Il2CppReferenceArray<Object> memberData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_memberData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_memberData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x00156F2C File Offset: 0x0015512C
		// (set) Token: 0x06003EB8 RID: 16056 RVA: 0x00156F60 File Offset: 0x00155160
		public unsafe ISerializationSurrogate serializationSurrogate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_serializationSurrogate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISerializationSurrogate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_serializationSurrogate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x00156F88 File Offset: 0x00155188
		// (set) Token: 0x06003EBA RID: 16058 RVA: 0x00156FBA File Offset: 0x001551BA
		public StreamingContext context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06003EBB RID: 16059 RVA: 0x00156FF0 File Offset: 0x001551F0
		// (set) Token: 0x06003EBC RID: 16060 RVA: 0x00157024 File Offset: 0x00155224
		public unsafe SerObjectInfoInit serObjectInfoInit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_serObjectInfoInit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerObjectInfoInit>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_serObjectInfoInit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06003EBD RID: 16061 RVA: 0x0015704C File Offset: 0x0015524C
		// (set) Token: 0x06003EBE RID: 16062 RVA: 0x00157074 File Offset: 0x00155274
		public unsafe long objectId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_objectId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_objectId)) = value;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06003EBF RID: 16063 RVA: 0x00157098 File Offset: 0x00155298
		// (set) Token: 0x06003EC0 RID: 16064 RVA: 0x001570C0 File Offset: 0x001552C0
		public unsafe long assemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_assemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_assemId)) = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x001570E4 File Offset: 0x001552E4
		// (set) Token: 0x06003EC2 RID: 16066 RVA: 0x0015710D File Offset: 0x0015530D
		public unsafe string binderTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_binderTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_binderTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06003EC3 RID: 16067 RVA: 0x00157134 File Offset: 0x00155334
		// (set) Token: 0x06003EC4 RID: 16068 RVA: 0x0015715D File Offset: 0x0015535D
		public unsafe string binderAssemblyString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_binderAssemblyString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WriteObjectInfo.NativeFieldInfoPtr_binderAssemblyString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040034D6 RID: 13526
		private static readonly IntPtr NativeFieldInfoPtr_objectInfoId;

		// Token: 0x040034D7 RID: 13527
		private static readonly IntPtr NativeFieldInfoPtr_obj;

		// Token: 0x040034D8 RID: 13528
		private static readonly IntPtr NativeFieldInfoPtr_objectType;

		// Token: 0x040034D9 RID: 13529
		private static readonly IntPtr NativeFieldInfoPtr_isSi;

		// Token: 0x040034DA RID: 13530
		private static readonly IntPtr NativeFieldInfoPtr_isNamed;

		// Token: 0x040034DB RID: 13531
		private static readonly IntPtr NativeFieldInfoPtr_isTyped;

		// Token: 0x040034DC RID: 13532
		private static readonly IntPtr NativeFieldInfoPtr_isArray;

		// Token: 0x040034DD RID: 13533
		private static readonly IntPtr NativeFieldInfoPtr_si;

		// Token: 0x040034DE RID: 13534
		private static readonly IntPtr NativeFieldInfoPtr_cache;

		// Token: 0x040034DF RID: 13535
		private static readonly IntPtr NativeFieldInfoPtr_memberData;

		// Token: 0x040034E0 RID: 13536
		private static readonly IntPtr NativeFieldInfoPtr_serializationSurrogate;

		// Token: 0x040034E1 RID: 13537
		private static readonly IntPtr NativeFieldInfoPtr_context;

		// Token: 0x040034E2 RID: 13538
		private static readonly IntPtr NativeFieldInfoPtr_serObjectInfoInit;

		// Token: 0x040034E3 RID: 13539
		private static readonly IntPtr NativeFieldInfoPtr_objectId;

		// Token: 0x040034E4 RID: 13540
		private static readonly IntPtr NativeFieldInfoPtr_assemId;

		// Token: 0x040034E5 RID: 13541
		private static readonly IntPtr NativeFieldInfoPtr_binderTypeName;

		// Token: 0x040034E6 RID: 13542
		private static readonly IntPtr NativeFieldInfoPtr_binderAssemblyString;

		// Token: 0x040034E7 RID: 13543
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040034E8 RID: 13544
		private static readonly IntPtr NativeMethodInfoPtr_ObjectEnd_Internal_Void_0;

		// Token: 0x040034E9 RID: 13545
		private static readonly IntPtr NativeMethodInfoPtr_InternalInit_Private_Void_0;

		// Token: 0x040034EA RID: 13546
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Internal_Static_WriteObjectInfo_Object_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_ObjectWriter_SerializationBinder_0;

		// Token: 0x040034EB RID: 13547
		private static readonly IntPtr NativeMethodInfoPtr_InitSerialize_Internal_Void_Object_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_ObjectWriter_SerializationBinder_0;

		// Token: 0x040034EC RID: 13548
		private static readonly IntPtr NativeMethodInfoPtr_Serialize_Internal_Static_WriteObjectInfo_Type_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_SerializationBinder_0;

		// Token: 0x040034ED RID: 13549
		private static readonly IntPtr NativeMethodInfoPtr_InitSerialize_Internal_Void_Type_ISurrogateSelector_StreamingContext_SerObjectInfoInit_IFormatterConverter_SerializationBinder_0;

		// Token: 0x040034EE RID: 13550
		private static readonly IntPtr NativeMethodInfoPtr_InitSiWrite_Private_Void_0;

		// Token: 0x040034EF RID: 13551
		private static readonly IntPtr NativeMethodInfoPtr_CheckTypeForwardedFrom_Private_Static_Void_SerObjectInfoCache_Type_String_0;

		// Token: 0x040034F0 RID: 13552
		private static readonly IntPtr NativeMethodInfoPtr_InitNoMembers_Private_Void_0;

		// Token: 0x040034F1 RID: 13553
		private static readonly IntPtr NativeMethodInfoPtr_InitMemberInfo_Private_Void_0;

		// Token: 0x040034F2 RID: 13554
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeFullName_Internal_String_0;

		// Token: 0x040034F3 RID: 13555
		private static readonly IntPtr NativeMethodInfoPtr_GetAssemblyString_Internal_String_0;

		// Token: 0x040034F4 RID: 13556
		private static readonly IntPtr NativeMethodInfoPtr_InvokeSerializationBinder_Private_Void_SerializationBinder_0;

		// Token: 0x040034F5 RID: 13557
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberType_Internal_Type_MemberInfo_0;

		// Token: 0x040034F6 RID: 13558
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberInfo_Internal_Void_byref_Il2CppStringArray_byref_Il2CppReferenceArray_1_Type_byref_Il2CppReferenceArray_1_Object_0;

		// Token: 0x040034F7 RID: 13559
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectInfo_Private_Static_WriteObjectInfo_SerObjectInfoInit_0;

		// Token: 0x040034F8 RID: 13560
		private static readonly IntPtr NativeMethodInfoPtr_PutObjectInfo_Private_Static_Void_SerObjectInfoInit_WriteObjectInfo_0;
	}
}
