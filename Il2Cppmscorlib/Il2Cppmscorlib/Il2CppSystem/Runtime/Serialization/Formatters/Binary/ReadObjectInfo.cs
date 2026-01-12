using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000503 RID: 1283
	public sealed class ReadObjectInfo : Object
	{
		// Token: 0x06003EC5 RID: 16069 RVA: 0x00157184 File Offset: 0x00155384
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReadObjectInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x001571D0 File Offset: 0x001553D0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ObjectEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_ObjectEnd_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x00157214 File Offset: 0x00155414
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331378, RefRangeEnd = 1331379, XrefRangeStart = 1331378, XrefRangeEnd = 1331378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrepareForReuse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_PrepareForReuse_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x00157258 File Offset: 0x00155458
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331391, RefRangeEnd = 1331393, XrefRangeStart = 1331379, XrefRangeEnd = 1331391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadObjectInfo Create(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectManager);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bSimpleAssembly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_Create_Internal_Static_ReadObjectInfo_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr3) : null;
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x00157348 File Offset: 0x00155548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331393, XrefRangeEnd = 1331399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectManager);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bSimpleAssembly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_Init_Internal_Void_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ECA RID: 16074 RVA: 0x00157434 File Offset: 0x00155634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331399, XrefRangeEnd = 1331413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadObjectInfo Create(Type objectType, Il2CppStringArray memberNames, Il2CppReferenceArray<Type> memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectManager);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bSimpleAssembly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_Create_Internal_Static_ReadObjectInfo_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr3) : null;
		}

		// Token: 0x06003ECB RID: 16075 RVA: 0x00157554 File Offset: 0x00155754
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331413, XrefRangeEnd = 1331421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Type objectType, Il2CppStringArray memberNames, Il2CppReferenceArray<Type> memberTypes, ISurrogateSelector surrogateSelector, StreamingContext context, ObjectManager objectManager, SerObjectInfoInit serObjectInfoInit, IFormatterConverter converter, bool bSimpleAssembly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberNames);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberTypes);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectManager);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bSimpleAssembly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_Init_Internal_Void_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x00157670 File Offset: 0x00155870
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1331442, RefRangeEnd = 1331447, XrefRangeStart = 1331421, XrefRangeEnd = 1331442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitReadConstructor(Type objectType, ISurrogateSelector surrogateSelector, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(surrogateSelector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_InitReadConstructor_Private_Void_Type_ISurrogateSelector_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x00157700 File Offset: 0x00155900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331447, XrefRangeEnd = 1331454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSiRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_InitSiRead_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ECE RID: 16078 RVA: 0x00157744 File Offset: 0x00155944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331454, XrefRangeEnd = 1331460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitNoMembers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_InitNoMembers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ECF RID: 16079 RVA: 0x00157788 File Offset: 0x00155988
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331483, RefRangeEnd = 1331484, XrefRangeStart = 1331460, XrefRangeEnd = 1331483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitMemberInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_InitMemberInfo_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ED0 RID: 16080 RVA: 0x001577CC File Offset: 0x001559CC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1331485, RefRangeEnd = 1331492, XrefRangeStart = 1331484, XrefRangeEnd = 1331485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MemberInfo GetMemberInfo(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_GetMemberInfo_Internal_MemberInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MemberInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003ED1 RID: 16081 RVA: 0x0015783C File Offset: 0x00155A3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331498, RefRangeEnd = 1331499, XrefRangeStart = 1331492, XrefRangeEnd = 1331498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetType(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_GetType_Internal_Type_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003ED2 RID: 16082 RVA: 0x001578AC File Offset: 0x00155AAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331502, RefRangeEnd = 1331503, XrefRangeStart = 1331499, XrefRangeEnd = 1331502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, Object value, ref SerializationInfo si, ref Il2CppReferenceArray<Object> memberData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(si);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(memberData);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_AddValue_Internal_Void_String_Object_byref_SerializationInfo_byref_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			si = ((intPtr5 == 0) ? null : new SerializationInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			memberData = ((intPtr6 == 0) ? null : new Il2CppReferenceArray(intPtr6));
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x00157990 File Offset: 0x00155B90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1331508, RefRangeEnd = 1331509, XrefRangeStart = 1331503, XrefRangeEnd = 1331508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitDataStore(ref SerializationInfo si, ref Il2CppReferenceArray<Object> memberData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(si);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(memberData);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_InitDataStore_Internal_Void_byref_SerializationInfo_byref_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			si = ((intPtr5 == 0) ? null : new SerializationInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			memberData = ((intPtr6 == 0) ? null : new Il2CppReferenceArray(intPtr6));
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x00157A44 File Offset: 0x00155C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331509, XrefRangeEnd = 1331510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecordFixup(long objectId, string name, long idRef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref objectId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idRef;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_RecordFixup_Internal_Void_Int64_String_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x00157AC4 File Offset: 0x00155CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331510, XrefRangeEnd = 1331514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateObjectMembers(Object obj, Il2CppReferenceArray<Object> memberData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_PopulateObjectMembers_Internal_Void_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x00157B38 File Offset: 0x00155D38
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1331516, RefRangeEnd = 1331520, XrefRangeStart = 1331514, XrefRangeEnd = 1331516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Position(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_Position_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003ED7 RID: 16087 RVA: 0x00157BA0 File Offset: 0x00155DA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331544, RefRangeEnd = 1331546, XrefRangeStart = 1331520, XrefRangeEnd = 1331544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Type> GetMemberTypes(Il2CppStringArray inMemberNames, Type objectType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inMemberNames);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_GetMemberTypes_Internal_Il2CppReferenceArray_1_Type_Il2CppStringArray_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr3) : null;
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x00157C28 File Offset: 0x00155E28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1331549, RefRangeEnd = 1331551, XrefRangeStart = 1331546, XrefRangeEnd = 1331549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetMemberType(MemberInfo objMember)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objMember);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_GetMemberType_Internal_Type_MemberInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x00157C98 File Offset: 0x00155E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1331551, XrefRangeEnd = 1331557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadObjectInfo GetObjectInfo(SerObjectInfoInit serObjectInfoInit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serObjectInfoInit);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadObjectInfo.NativeMethodInfoPtr_GetObjectInfo_Private_Static_ReadObjectInfo_SerObjectInfoInit_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadObjectInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x00157CF8 File Offset: 0x00155EF8
		// Note: this type is marked as 'beforefieldinit'.
		static ReadObjectInfo()
		{
			Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "ReadObjectInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr);
			ReadObjectInfo.NativeFieldInfoPtr_objectInfoId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "objectInfoId");
			ReadObjectInfo.NativeFieldInfoPtr_readObjectInfoCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "readObjectInfoCounter");
			ReadObjectInfo.NativeFieldInfoPtr_objectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "objectType");
			ReadObjectInfo.NativeFieldInfoPtr_objectManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "objectManager");
			ReadObjectInfo.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "count");
			ReadObjectInfo.NativeFieldInfoPtr_isSi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "isSi");
			ReadObjectInfo.NativeFieldInfoPtr_isNamed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "isNamed");
			ReadObjectInfo.NativeFieldInfoPtr_isTyped = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "isTyped");
			ReadObjectInfo.NativeFieldInfoPtr_bSimpleAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "bSimpleAssembly");
			ReadObjectInfo.NativeFieldInfoPtr_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "cache");
			ReadObjectInfo.NativeFieldInfoPtr_wireMemberNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "wireMemberNames");
			ReadObjectInfo.NativeFieldInfoPtr_wireMemberTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "wireMemberTypes");
			ReadObjectInfo.NativeFieldInfoPtr_lastPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "lastPosition");
			ReadObjectInfo.NativeFieldInfoPtr_serializationSurrogate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "serializationSurrogate");
			ReadObjectInfo.NativeFieldInfoPtr_context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "context");
			ReadObjectInfo.NativeFieldInfoPtr_memberTypesList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "memberTypesList");
			ReadObjectInfo.NativeFieldInfoPtr_serObjectInfoInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "serObjectInfoInit");
			ReadObjectInfo.NativeFieldInfoPtr_formatterConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, "formatterConverter");
			ReadObjectInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671807);
			ReadObjectInfo.NativeMethodInfoPtr_ObjectEnd_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671808);
			ReadObjectInfo.NativeMethodInfoPtr_PrepareForReuse_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671809);
			ReadObjectInfo.NativeMethodInfoPtr_Create_Internal_Static_ReadObjectInfo_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671810);
			ReadObjectInfo.NativeMethodInfoPtr_Init_Internal_Void_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671811);
			ReadObjectInfo.NativeMethodInfoPtr_Create_Internal_Static_ReadObjectInfo_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671812);
			ReadObjectInfo.NativeMethodInfoPtr_Init_Internal_Void_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671813);
			ReadObjectInfo.NativeMethodInfoPtr_InitReadConstructor_Private_Void_Type_ISurrogateSelector_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671814);
			ReadObjectInfo.NativeMethodInfoPtr_InitSiRead_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671815);
			ReadObjectInfo.NativeMethodInfoPtr_InitNoMembers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671816);
			ReadObjectInfo.NativeMethodInfoPtr_InitMemberInfo_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671817);
			ReadObjectInfo.NativeMethodInfoPtr_GetMemberInfo_Internal_MemberInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671818);
			ReadObjectInfo.NativeMethodInfoPtr_GetType_Internal_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671819);
			ReadObjectInfo.NativeMethodInfoPtr_AddValue_Internal_Void_String_Object_byref_SerializationInfo_byref_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671820);
			ReadObjectInfo.NativeMethodInfoPtr_InitDataStore_Internal_Void_byref_SerializationInfo_byref_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671821);
			ReadObjectInfo.NativeMethodInfoPtr_RecordFixup_Internal_Void_Int64_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671822);
			ReadObjectInfo.NativeMethodInfoPtr_PopulateObjectMembers_Internal_Void_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671823);
			ReadObjectInfo.NativeMethodInfoPtr_Position_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671824);
			ReadObjectInfo.NativeMethodInfoPtr_GetMemberTypes_Internal_Il2CppReferenceArray_1_Type_Il2CppStringArray_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671825);
			ReadObjectInfo.NativeMethodInfoPtr_GetMemberType_Internal_Type_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671826);
			ReadObjectInfo.NativeMethodInfoPtr_GetObjectInfo_Private_Static_ReadObjectInfo_SerObjectInfoInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadObjectInfo>.NativeClassPtr, 100671827);
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x0000215C File Offset: 0x0000035C
		public ReadObjectInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06003EDC RID: 16092 RVA: 0x00158034 File Offset: 0x00156234
		// (set) Token: 0x06003EDD RID: 16093 RVA: 0x0015805C File Offset: 0x0015625C
		public unsafe int objectInfoId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_objectInfoId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_objectInfoId)) = value;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06003EDE RID: 16094 RVA: 0x00158080 File Offset: 0x00156280
		// (set) Token: 0x06003EDF RID: 16095 RVA: 0x0015809E File Offset: 0x0015629E
		public unsafe static int readObjectInfoCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ReadObjectInfo.NativeFieldInfoPtr_readObjectInfoCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ReadObjectInfo.NativeFieldInfoPtr_readObjectInfoCounter, (void*)(&value));
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x001580B0 File Offset: 0x001562B0
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x001580E4 File Offset: 0x001562E4
		public unsafe Type objectType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_objectType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_objectType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x0015810C File Offset: 0x0015630C
		// (set) Token: 0x06003EE3 RID: 16099 RVA: 0x00158140 File Offset: 0x00156340
		public unsafe ObjectManager objectManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_objectManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_objectManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x00158168 File Offset: 0x00156368
		// (set) Token: 0x06003EE5 RID: 16101 RVA: 0x00158190 File Offset: 0x00156390
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003EE6 RID: 16102 RVA: 0x001581B4 File Offset: 0x001563B4
		// (set) Token: 0x06003EE7 RID: 16103 RVA: 0x001581DC File Offset: 0x001563DC
		public unsafe bool isSi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_isSi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_isSi)) = value;
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003EE8 RID: 16104 RVA: 0x00158200 File Offset: 0x00156400
		// (set) Token: 0x06003EE9 RID: 16105 RVA: 0x00158228 File Offset: 0x00156428
		public unsafe bool isNamed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_isNamed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_isNamed)) = value;
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06003EEA RID: 16106 RVA: 0x0015824C File Offset: 0x0015644C
		// (set) Token: 0x06003EEB RID: 16107 RVA: 0x00158274 File Offset: 0x00156474
		public unsafe bool isTyped
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_isTyped);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_isTyped)) = value;
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06003EEC RID: 16108 RVA: 0x00158298 File Offset: 0x00156498
		// (set) Token: 0x06003EED RID: 16109 RVA: 0x001582C0 File Offset: 0x001564C0
		public unsafe bool bSimpleAssembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_bSimpleAssembly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_bSimpleAssembly)) = value;
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06003EEE RID: 16110 RVA: 0x001582E4 File Offset: 0x001564E4
		// (set) Token: 0x06003EEF RID: 16111 RVA: 0x00158318 File Offset: 0x00156518
		public unsafe SerObjectInfoCache cache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_cache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerObjectInfoCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_cache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x00158340 File Offset: 0x00156540
		// (set) Token: 0x06003EF1 RID: 16113 RVA: 0x00158374 File Offset: 0x00156574
		public unsafe Il2CppStringArray wireMemberNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_wireMemberNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_wireMemberNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06003EF2 RID: 16114 RVA: 0x0015839C File Offset: 0x0015659C
		// (set) Token: 0x06003EF3 RID: 16115 RVA: 0x001583D0 File Offset: 0x001565D0
		public unsafe Il2CppReferenceArray<Type> wireMemberTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_wireMemberTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_wireMemberTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06003EF4 RID: 16116 RVA: 0x001583F8 File Offset: 0x001565F8
		// (set) Token: 0x06003EF5 RID: 16117 RVA: 0x00158420 File Offset: 0x00156620
		public unsafe int lastPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_lastPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_lastPosition)) = value;
			}
		}

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06003EF6 RID: 16118 RVA: 0x00158444 File Offset: 0x00156644
		// (set) Token: 0x06003EF7 RID: 16119 RVA: 0x00158478 File Offset: 0x00156678
		public unsafe ISerializationSurrogate serializationSurrogate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_serializationSurrogate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISerializationSurrogate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_serializationSurrogate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06003EF8 RID: 16120 RVA: 0x001584A0 File Offset: 0x001566A0
		// (set) Token: 0x06003EF9 RID: 16121 RVA: 0x001584D2 File Offset: 0x001566D2
		public StreamingContext context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_context);
				return new StreamingContext(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_context), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StreamingContext>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06003EFA RID: 16122 RVA: 0x00158508 File Offset: 0x00156708
		// (set) Token: 0x06003EFB RID: 16123 RVA: 0x0015853C File Offset: 0x0015673C
		public unsafe List<Type> memberTypesList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_memberTypesList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_memberTypesList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06003EFC RID: 16124 RVA: 0x00158564 File Offset: 0x00156764
		// (set) Token: 0x06003EFD RID: 16125 RVA: 0x00158598 File Offset: 0x00156798
		public unsafe SerObjectInfoInit serObjectInfoInit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_serObjectInfoInit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SerObjectInfoInit>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_serObjectInfoInit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06003EFE RID: 16126 RVA: 0x001585C0 File Offset: 0x001567C0
		// (set) Token: 0x06003EFF RID: 16127 RVA: 0x001585F4 File Offset: 0x001567F4
		public unsafe IFormatterConverter formatterConverter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_formatterConverter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFormatterConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReadObjectInfo.NativeFieldInfoPtr_formatterConverter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040034F9 RID: 13561
		private static readonly IntPtr NativeFieldInfoPtr_objectInfoId;

		// Token: 0x040034FA RID: 13562
		private static readonly IntPtr NativeFieldInfoPtr_readObjectInfoCounter;

		// Token: 0x040034FB RID: 13563
		private static readonly IntPtr NativeFieldInfoPtr_objectType;

		// Token: 0x040034FC RID: 13564
		private static readonly IntPtr NativeFieldInfoPtr_objectManager;

		// Token: 0x040034FD RID: 13565
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x040034FE RID: 13566
		private static readonly IntPtr NativeFieldInfoPtr_isSi;

		// Token: 0x040034FF RID: 13567
		private static readonly IntPtr NativeFieldInfoPtr_isNamed;

		// Token: 0x04003500 RID: 13568
		private static readonly IntPtr NativeFieldInfoPtr_isTyped;

		// Token: 0x04003501 RID: 13569
		private static readonly IntPtr NativeFieldInfoPtr_bSimpleAssembly;

		// Token: 0x04003502 RID: 13570
		private static readonly IntPtr NativeFieldInfoPtr_cache;

		// Token: 0x04003503 RID: 13571
		private static readonly IntPtr NativeFieldInfoPtr_wireMemberNames;

		// Token: 0x04003504 RID: 13572
		private static readonly IntPtr NativeFieldInfoPtr_wireMemberTypes;

		// Token: 0x04003505 RID: 13573
		private static readonly IntPtr NativeFieldInfoPtr_lastPosition;

		// Token: 0x04003506 RID: 13574
		private static readonly IntPtr NativeFieldInfoPtr_serializationSurrogate;

		// Token: 0x04003507 RID: 13575
		private static readonly IntPtr NativeFieldInfoPtr_context;

		// Token: 0x04003508 RID: 13576
		private static readonly IntPtr NativeFieldInfoPtr_memberTypesList;

		// Token: 0x04003509 RID: 13577
		private static readonly IntPtr NativeFieldInfoPtr_serObjectInfoInit;

		// Token: 0x0400350A RID: 13578
		private static readonly IntPtr NativeFieldInfoPtr_formatterConverter;

		// Token: 0x0400350B RID: 13579
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0400350C RID: 13580
		private static readonly IntPtr NativeMethodInfoPtr_ObjectEnd_Internal_Void_0;

		// Token: 0x0400350D RID: 13581
		private static readonly IntPtr NativeMethodInfoPtr_PrepareForReuse_Internal_Void_0;

		// Token: 0x0400350E RID: 13582
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_ReadObjectInfo_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0;

		// Token: 0x0400350F RID: 13583
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0;

		// Token: 0x04003510 RID: 13584
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_ReadObjectInfo_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0;

		// Token: 0x04003511 RID: 13585
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_Type_Il2CppStringArray_Il2CppReferenceArray_1_Type_ISurrogateSelector_StreamingContext_ObjectManager_SerObjectInfoInit_IFormatterConverter_Boolean_0;

		// Token: 0x04003512 RID: 13586
		private static readonly IntPtr NativeMethodInfoPtr_InitReadConstructor_Private_Void_Type_ISurrogateSelector_StreamingContext_0;

		// Token: 0x04003513 RID: 13587
		private static readonly IntPtr NativeMethodInfoPtr_InitSiRead_Private_Void_0;

		// Token: 0x04003514 RID: 13588
		private static readonly IntPtr NativeMethodInfoPtr_InitNoMembers_Private_Void_0;

		// Token: 0x04003515 RID: 13589
		private static readonly IntPtr NativeMethodInfoPtr_InitMemberInfo_Private_Void_0;

		// Token: 0x04003516 RID: 13590
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberInfo_Internal_MemberInfo_String_0;

		// Token: 0x04003517 RID: 13591
		private static readonly IntPtr NativeMethodInfoPtr_GetType_Internal_Type_String_0;

		// Token: 0x04003518 RID: 13592
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Internal_Void_String_Object_byref_SerializationInfo_byref_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003519 RID: 13593
		private static readonly IntPtr NativeMethodInfoPtr_InitDataStore_Internal_Void_byref_SerializationInfo_byref_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400351A RID: 13594
		private static readonly IntPtr NativeMethodInfoPtr_RecordFixup_Internal_Void_Int64_String_Int64_0;

		// Token: 0x0400351B RID: 13595
		private static readonly IntPtr NativeMethodInfoPtr_PopulateObjectMembers_Internal_Void_Object_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400351C RID: 13596
		private static readonly IntPtr NativeMethodInfoPtr_Position_Private_Int32_String_0;

		// Token: 0x0400351D RID: 13597
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberTypes_Internal_Il2CppReferenceArray_1_Type_Il2CppStringArray_Type_0;

		// Token: 0x0400351E RID: 13598
		private static readonly IntPtr NativeMethodInfoPtr_GetMemberType_Internal_Type_MemberInfo_0;

		// Token: 0x0400351F RID: 13599
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectInfo_Private_Static_ReadObjectInfo_SerObjectInfoInit_0;
	}
}
