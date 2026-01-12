using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200042A RID: 1066
	[Serializable]
	public class ObjRef : Object
	{
		// Token: 0x060033BB RID: 13243 RVA: 0x001225C8 File Offset: 0x001207C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318814, RefRangeEnd = 1318815, XrefRangeStart = 1318802, XrefRangeEnd = 1318814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjRef()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjRef>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x00122614 File Offset: 0x00120814
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 859384, RefRangeEnd = 859387, XrefRangeStart = 859384, XrefRangeEnd = 859387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjRef(string uri, IChannelInfo cinfo)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjRef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cinfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr__ctor_Internal_Void_String_IChannelInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x00122690 File Offset: 0x00120890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318815, XrefRangeEnd = 1318835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjRef DeserializeInTheCurrentDomain(int domainId, Il2CppStructArray<byte> tInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domainId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr_DeserializeInTheCurrentDomain_Internal_ObjRef_Int32_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x00122710 File Offset: 0x00120910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318844, RefRangeEnd = 1318845, XrefRangeStart = 1318835, XrefRangeEnd = 1318844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> SerializeType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr_SerializeType_Internal_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060033BF RID: 13247 RVA: 0x00122768 File Offset: 0x00120968
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1318861, RefRangeEnd = 1318865, XrefRangeStart = 1318845, XrefRangeEnd = 1318861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjRef(Type type, string url, Object remoteChannelData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjRef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remoteChannelData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033C0 RID: 13248 RVA: 0x001227FC File Offset: 0x001209FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318865, XrefRangeEnd = 1318948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjRef(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObjRef>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060033C1 RID: 13249 RVA: 0x0012287C File Offset: 0x00120A7C
		public unsafe bool IsReferenceToWellKnow
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1318952, RefRangeEnd = 1318954, XrefRangeStart = 1318948, XrefRangeEnd = 1318952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr_get_IsReferenceToWellKnow_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060033C2 RID: 13250 RVA: 0x001228CC File Offset: 0x00120ACC
		public unsafe virtual IChannelInfo ChannelInfo
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_get_ChannelInfo_Public_Virtual_New_get_IChannelInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IChannelInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060033C3 RID: 13251 RVA: 0x00122930 File Offset: 0x00120B30
		// (set) Token: 0x060033C4 RID: 13252 RVA: 0x00122994 File Offset: 0x00120B94
		public unsafe virtual IEnvoyInfo EnvoyInfo
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_get_EnvoyInfo_Public_Virtual_New_get_IEnvoyInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnvoyInfo>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_set_EnvoyInfo_Public_Virtual_New_set_Void_IEnvoyInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060033C5 RID: 13253 RVA: 0x001229F8 File Offset: 0x00120BF8
		// (set) Token: 0x060033C6 RID: 13254 RVA: 0x00122A5C File Offset: 0x00120C5C
		public unsafe virtual IRemotingTypeInfo TypeInfo
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_get_TypeInfo_Public_Virtual_New_get_IRemotingTypeInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRemotingTypeInfo>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_set_TypeInfo_Public_Virtual_New_set_Void_IRemotingTypeInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060033C7 RID: 13255 RVA: 0x00122AC0 File Offset: 0x00120CC0
		// (set) Token: 0x060033C8 RID: 13256 RVA: 0x00122B18 File Offset: 0x00120D18
		public unsafe virtual string prop_String_0
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_get_URI_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_set_URI_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060033C9 RID: 13257 RVA: 0x00122B7C File Offset: 0x00120D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318954, XrefRangeEnd = 1318984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033CA RID: 13258 RVA: 0x00122C00 File Offset: 0x00120E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318984, XrefRangeEnd = 1318989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetRealObject(StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObjRef.NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060033CB RID: 13259 RVA: 0x00122C80 File Offset: 0x00120E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318989, XrefRangeEnd = 1319003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateChannelInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr_UpdateChannelInfo_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060033CC RID: 13260 RVA: 0x00122CC4 File Offset: 0x00120EC4
		public unsafe Type ServerType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1319018, RefRangeEnd = 1319019, XrefRangeStart = 1319003, XrefRangeEnd = 1319018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObjRef.NativeMethodInfoPtr_get_ServerType_Internal_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060033CD RID: 13261 RVA: 0x00122D1C File Offset: 0x00120F1C
		// Note: this type is marked as 'beforefieldinit'.
		static ObjRef()
		{
			Il2CppClassPointerStore<ObjRef>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ObjRef");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObjRef>.NativeClassPtr);
			ObjRef.NativeFieldInfoPtr_channel_info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "channel_info");
			ObjRef.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "uri");
			ObjRef.NativeFieldInfoPtr_typeInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "typeInfo");
			ObjRef.NativeFieldInfoPtr_envoyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "envoyInfo");
			ObjRef.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "flags");
			ObjRef.NativeFieldInfoPtr__serverType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "_serverType");
			ObjRef.NativeFieldInfoPtr_MarshalledObjectRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "MarshalledObjectRef");
			ObjRef.NativeFieldInfoPtr_WellKnowObjectRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, "WellKnowObjectRef");
			ObjRef.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670592);
			ObjRef.NativeMethodInfoPtr__ctor_Internal_Void_String_IChannelInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670593);
			ObjRef.NativeMethodInfoPtr_DeserializeInTheCurrentDomain_Internal_ObjRef_Int32_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670594);
			ObjRef.NativeMethodInfoPtr_SerializeType_Internal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670595);
			ObjRef.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670596);
			ObjRef.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670597);
			ObjRef.NativeMethodInfoPtr_get_IsReferenceToWellKnow_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670598);
			ObjRef.NativeMethodInfoPtr_get_ChannelInfo_Public_Virtual_New_get_IChannelInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670599);
			ObjRef.NativeMethodInfoPtr_get_EnvoyInfo_Public_Virtual_New_get_IEnvoyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670600);
			ObjRef.NativeMethodInfoPtr_set_EnvoyInfo_Public_Virtual_New_set_Void_IEnvoyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670601);
			ObjRef.NativeMethodInfoPtr_get_TypeInfo_Public_Virtual_New_get_IRemotingTypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670602);
			ObjRef.NativeMethodInfoPtr_set_TypeInfo_Public_Virtual_New_set_Void_IRemotingTypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670603);
			ObjRef.NativeMethodInfoPtr_get_URI_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670604);
			ObjRef.NativeMethodInfoPtr_set_URI_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670605);
			ObjRef.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670606);
			ObjRef.NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670607);
			ObjRef.NativeMethodInfoPtr_UpdateChannelInfo_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670608);
			ObjRef.NativeMethodInfoPtr_get_ServerType_Internal_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObjRef>.NativeClassPtr, 100670609);
		}

		// Token: 0x060033CE RID: 13262 RVA: 0x0000215C File Offset: 0x0000035C
		public ObjRef(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060033CF RID: 13263 RVA: 0x00122F54 File Offset: 0x00121154
		// (set) Token: 0x060033D0 RID: 13264 RVA: 0x00122F88 File Offset: 0x00121188
		public unsafe IChannelInfo channel_info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_channel_info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IChannelInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_channel_info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060033D1 RID: 13265 RVA: 0x00122FB0 File Offset: 0x001211B0
		// (set) Token: 0x060033D2 RID: 13266 RVA: 0x00122FD9 File Offset: 0x001211D9
		public unsafe string uri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_uri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_uri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060033D3 RID: 13267 RVA: 0x00123000 File Offset: 0x00121200
		// (set) Token: 0x060033D4 RID: 13268 RVA: 0x00123034 File Offset: 0x00121234
		public unsafe IRemotingTypeInfo typeInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_typeInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRemotingTypeInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_typeInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060033D5 RID: 13269 RVA: 0x0012305C File Offset: 0x0012125C
		// (set) Token: 0x060033D6 RID: 13270 RVA: 0x00123090 File Offset: 0x00121290
		public unsafe IEnvoyInfo envoyInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_envoyInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnvoyInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_envoyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060033D7 RID: 13271 RVA: 0x001230B8 File Offset: 0x001212B8
		// (set) Token: 0x060033D8 RID: 13272 RVA: 0x001230E0 File Offset: 0x001212E0
		public unsafe int flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060033D9 RID: 13273 RVA: 0x00123104 File Offset: 0x00121304
		// (set) Token: 0x060033DA RID: 13274 RVA: 0x00123138 File Offset: 0x00121338
		public unsafe Type _serverType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr__serverType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObjRef.NativeFieldInfoPtr__serverType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060033DB RID: 13275 RVA: 0x00123160 File Offset: 0x00121360
		// (set) Token: 0x060033DC RID: 13276 RVA: 0x0012317E File Offset: 0x0012137E
		public unsafe static int MarshalledObjectRef
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ObjRef.NativeFieldInfoPtr_MarshalledObjectRef, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjRef.NativeFieldInfoPtr_MarshalledObjectRef, (void*)(&value));
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060033DD RID: 13277 RVA: 0x00123190 File Offset: 0x00121390
		// (set) Token: 0x060033DE RID: 13278 RVA: 0x001231AE File Offset: 0x001213AE
		public unsafe static int WellKnowObjectRef
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ObjRef.NativeFieldInfoPtr_WellKnowObjectRef, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObjRef.NativeFieldInfoPtr_WellKnowObjectRef, (void*)(&value));
			}
		}

		// Token: 0x04002D60 RID: 11616
		private static readonly IntPtr NativeFieldInfoPtr_channel_info;

		// Token: 0x04002D61 RID: 11617
		private static readonly IntPtr NativeFieldInfoPtr_uri;

		// Token: 0x04002D62 RID: 11618
		private static readonly IntPtr NativeFieldInfoPtr_typeInfo;

		// Token: 0x04002D63 RID: 11619
		private static readonly IntPtr NativeFieldInfoPtr_envoyInfo;

		// Token: 0x04002D64 RID: 11620
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04002D65 RID: 11621
		private static readonly IntPtr NativeFieldInfoPtr__serverType;

		// Token: 0x04002D66 RID: 11622
		private static readonly IntPtr NativeFieldInfoPtr_MarshalledObjectRef;

		// Token: 0x04002D67 RID: 11623
		private static readonly IntPtr NativeFieldInfoPtr_WellKnowObjectRef;

		// Token: 0x04002D68 RID: 11624
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002D69 RID: 11625
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_IChannelInfo_0;

		// Token: 0x04002D6A RID: 11626
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeInTheCurrentDomain_Internal_ObjRef_Int32_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002D6B RID: 11627
		private static readonly IntPtr NativeMethodInfoPtr_SerializeType_Internal_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002D6C RID: 11628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Object_0;

		// Token: 0x04002D6D RID: 11629
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002D6E RID: 11630
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceToWellKnow_Internal_get_Boolean_0;

		// Token: 0x04002D6F RID: 11631
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelInfo_Public_Virtual_New_get_IChannelInfo_0;

		// Token: 0x04002D70 RID: 11632
		private static readonly IntPtr NativeMethodInfoPtr_get_EnvoyInfo_Public_Virtual_New_get_IEnvoyInfo_0;

		// Token: 0x04002D71 RID: 11633
		private static readonly IntPtr NativeMethodInfoPtr_set_EnvoyInfo_Public_Virtual_New_set_Void_IEnvoyInfo_0;

		// Token: 0x04002D72 RID: 11634
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeInfo_Public_Virtual_New_get_IRemotingTypeInfo_0;

		// Token: 0x04002D73 RID: 11635
		private static readonly IntPtr NativeMethodInfoPtr_set_TypeInfo_Public_Virtual_New_set_Void_IRemotingTypeInfo_0;

		// Token: 0x04002D74 RID: 11636
		private static readonly IntPtr NativeMethodInfoPtr_get_URI_Public_Virtual_New_get_String_0;

		// Token: 0x04002D75 RID: 11637
		private static readonly IntPtr NativeMethodInfoPtr_set_URI_Public_Virtual_New_set_Void_String_0;

		// Token: 0x04002D76 RID: 11638
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002D77 RID: 11639
		private static readonly IntPtr NativeMethodInfoPtr_GetRealObject_Public_Virtual_New_Object_StreamingContext_0;

		// Token: 0x04002D78 RID: 11640
		private static readonly IntPtr NativeMethodInfoPtr_UpdateChannelInfo_Internal_Void_0;

		// Token: 0x04002D79 RID: 11641
		private static readonly IntPtr NativeMethodInfoPtr_get_ServerType_Internal_get_Type_0;
	}
}
