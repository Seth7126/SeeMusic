using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Contexts;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000427 RID: 1063
	public class Identity : Object
	{
		// Token: 0x0600338F RID: 13199 RVA: 0x0012183C File Offset: 0x0011FA3C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Identity(string objectUri)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Identity>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectUri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003390 RID: 13200 RVA: 0x001218A0 File Offset: 0x0011FAA0
		[CallerCount(0)]
		public unsafe virtual ObjRef CreateObjRef(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identity.NativeMethodInfoPtr_CreateObjRef_Public_Abstract_Virtual_New_ObjRef_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06003391 RID: 13201 RVA: 0x00121918 File Offset: 0x0011FB18
		// (set) Token: 0x06003392 RID: 13202 RVA: 0x00121970 File Offset: 0x0011FB70
		public unsafe IMessageSink ChannelSink
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_ChannelSink_Public_get_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_set_ChannelSink_Public_set_Void_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06003393 RID: 13203 RVA: 0x001219CC File Offset: 0x0011FBCC
		public unsafe IMessageSink EnvoySink
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_EnvoySink_Public_get_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr3) : null;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06003394 RID: 13204 RVA: 0x00121A24 File Offset: 0x0011FC24
		// (set) Token: 0x06003395 RID: 13205 RVA: 0x00121A70 File Offset: 0x0011FC70
		public unsafe string ObjectUri
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_ObjectUri_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_set_ObjectUri_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06003396 RID: 13206 RVA: 0x00121ACC File Offset: 0x0011FCCC
		public unsafe bool IsConnected
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_IsConnected_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06003397 RID: 13207 RVA: 0x00121B1C File Offset: 0x0011FD1C
		// (set) Token: 0x06003398 RID: 13208 RVA: 0x00121B6C File Offset: 0x0011FD6C
		public unsafe bool Disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_Disposed_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_set_Disposed_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06003399 RID: 13209 RVA: 0x00121BC0 File Offset: 0x0011FDC0
		public unsafe DynamicPropertyCollection ClientDynamicProperties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318696, XrefRangeEnd = 1318701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_ClientDynamicProperties_Public_get_DynamicPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x0600339A RID: 13210 RVA: 0x00121C18 File Offset: 0x0011FE18
		public unsafe bool HasServerDynamicSinks
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1318701, RefRangeEnd = 1318702, XrefRangeStart = 1318701, XrefRangeEnd = 1318701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_get_HasServerDynamicSinks_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600339B RID: 13211 RVA: 0x00121C68 File Offset: 0x0011FE68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1318702, XrefRangeEnd = 1318704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyClientDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(req_msg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref client_site;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref async;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_NotifyClientDynamicSinks_Public_Void_Boolean_IMessage_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600339C RID: 13212 RVA: 0x00121CFC File Offset: 0x0011FEFC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1318706, RefRangeEnd = 1318711, XrefRangeStart = 1318704, XrefRangeEnd = 1318706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyServerDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(req_msg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref client_site;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref async;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identity.NativeMethodInfoPtr_NotifyServerDynamicSinks_Public_Void_Boolean_IMessage_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600339D RID: 13213 RVA: 0x00121D90 File Offset: 0x0011FF90
		// Note: this type is marked as 'beforefieldinit'.
		static Identity()
		{
			Il2CppClassPointerStore<Identity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "Identity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Identity>.NativeClassPtr);
			Identity.NativeFieldInfoPtr__objectUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_objectUri");
			Identity.NativeFieldInfoPtr__channelSink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_channelSink");
			Identity.NativeFieldInfoPtr__envoySink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_envoySink");
			Identity.NativeFieldInfoPtr__clientDynamicProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_clientDynamicProperties");
			Identity.NativeFieldInfoPtr__serverDynamicProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_serverDynamicProperties");
			Identity.NativeFieldInfoPtr__objRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_objRef");
			Identity.NativeFieldInfoPtr__disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identity>.NativeClassPtr, "_disposed");
			Identity.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670571);
			Identity.NativeMethodInfoPtr_CreateObjRef_Public_Abstract_Virtual_New_ObjRef_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670572);
			Identity.NativeMethodInfoPtr_get_ChannelSink_Public_get_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670573);
			Identity.NativeMethodInfoPtr_set_ChannelSink_Public_set_Void_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670574);
			Identity.NativeMethodInfoPtr_get_EnvoySink_Public_get_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670575);
			Identity.NativeMethodInfoPtr_get_ObjectUri_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670576);
			Identity.NativeMethodInfoPtr_set_ObjectUri_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670577);
			Identity.NativeMethodInfoPtr_get_IsConnected_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670578);
			Identity.NativeMethodInfoPtr_get_Disposed_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670579);
			Identity.NativeMethodInfoPtr_set_Disposed_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670580);
			Identity.NativeMethodInfoPtr_get_ClientDynamicProperties_Public_get_DynamicPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670581);
			Identity.NativeMethodInfoPtr_get_HasServerDynamicSinks_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670582);
			Identity.NativeMethodInfoPtr_NotifyClientDynamicSinks_Public_Void_Boolean_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670583);
			Identity.NativeMethodInfoPtr_NotifyServerDynamicSinks_Public_Void_Boolean_IMessage_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identity>.NativeClassPtr, 100670584);
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x0000215C File Offset: 0x0000035C
		public Identity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600339F RID: 13215 RVA: 0x00121F64 File Offset: 0x00120164
		// (set) Token: 0x060033A0 RID: 13216 RVA: 0x00121F8D File Offset: 0x0012018D
		public unsafe string _objectUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__objectUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__objectUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x060033A1 RID: 13217 RVA: 0x00121FB4 File Offset: 0x001201B4
		// (set) Token: 0x060033A2 RID: 13218 RVA: 0x00121FE8 File Offset: 0x001201E8
		public unsafe IMessageSink _channelSink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__channelSink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__channelSink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x060033A3 RID: 13219 RVA: 0x00122010 File Offset: 0x00120210
		// (set) Token: 0x060033A4 RID: 13220 RVA: 0x00122044 File Offset: 0x00120244
		public unsafe IMessageSink _envoySink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__envoySink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__envoySink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x060033A5 RID: 13221 RVA: 0x0012206C File Offset: 0x0012026C
		// (set) Token: 0x060033A6 RID: 13222 RVA: 0x001220A0 File Offset: 0x001202A0
		public unsafe DynamicPropertyCollection _clientDynamicProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__clientDynamicProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__clientDynamicProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x060033A7 RID: 13223 RVA: 0x001220C8 File Offset: 0x001202C8
		// (set) Token: 0x060033A8 RID: 13224 RVA: 0x001220FC File Offset: 0x001202FC
		public unsafe DynamicPropertyCollection _serverDynamicProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__serverDynamicProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicPropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__serverDynamicProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x060033A9 RID: 13225 RVA: 0x00122124 File Offset: 0x00120324
		// (set) Token: 0x060033AA RID: 13226 RVA: 0x00122158 File Offset: 0x00120358
		public unsafe ObjRef _objRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__objRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__objRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060033AB RID: 13227 RVA: 0x00122180 File Offset: 0x00120380
		// (set) Token: 0x060033AC RID: 13228 RVA: 0x001221A8 File Offset: 0x001203A8
		public unsafe bool _disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identity.NativeFieldInfoPtr__disposed)) = value;
			}
		}

		// Token: 0x04002D43 RID: 11587
		private static readonly IntPtr NativeFieldInfoPtr__objectUri;

		// Token: 0x04002D44 RID: 11588
		private static readonly IntPtr NativeFieldInfoPtr__channelSink;

		// Token: 0x04002D45 RID: 11589
		private static readonly IntPtr NativeFieldInfoPtr__envoySink;

		// Token: 0x04002D46 RID: 11590
		private static readonly IntPtr NativeFieldInfoPtr__clientDynamicProperties;

		// Token: 0x04002D47 RID: 11591
		private static readonly IntPtr NativeFieldInfoPtr__serverDynamicProperties;

		// Token: 0x04002D48 RID: 11592
		private static readonly IntPtr NativeFieldInfoPtr__objRef;

		// Token: 0x04002D49 RID: 11593
		private static readonly IntPtr NativeFieldInfoPtr__disposed;

		// Token: 0x04002D4A RID: 11594
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04002D4B RID: 11595
		private static readonly IntPtr NativeMethodInfoPtr_CreateObjRef_Public_Abstract_Virtual_New_ObjRef_Type_0;

		// Token: 0x04002D4C RID: 11596
		private static readonly IntPtr NativeMethodInfoPtr_get_ChannelSink_Public_get_IMessageSink_0;

		// Token: 0x04002D4D RID: 11597
		private static readonly IntPtr NativeMethodInfoPtr_set_ChannelSink_Public_set_Void_IMessageSink_0;

		// Token: 0x04002D4E RID: 11598
		private static readonly IntPtr NativeMethodInfoPtr_get_EnvoySink_Public_get_IMessageSink_0;

		// Token: 0x04002D4F RID: 11599
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectUri_Public_get_String_0;

		// Token: 0x04002D50 RID: 11600
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectUri_Public_set_Void_String_0;

		// Token: 0x04002D51 RID: 11601
		private static readonly IntPtr NativeMethodInfoPtr_get_IsConnected_Public_get_Boolean_0;

		// Token: 0x04002D52 RID: 11602
		private static readonly IntPtr NativeMethodInfoPtr_get_Disposed_Public_get_Boolean_0;

		// Token: 0x04002D53 RID: 11603
		private static readonly IntPtr NativeMethodInfoPtr_set_Disposed_Public_set_Void_Boolean_0;

		// Token: 0x04002D54 RID: 11604
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientDynamicProperties_Public_get_DynamicPropertyCollection_0;

		// Token: 0x04002D55 RID: 11605
		private static readonly IntPtr NativeMethodInfoPtr_get_HasServerDynamicSinks_Public_get_Boolean_0;

		// Token: 0x04002D56 RID: 11606
		private static readonly IntPtr NativeMethodInfoPtr_NotifyClientDynamicSinks_Public_Void_Boolean_IMessage_Boolean_Boolean_0;

		// Token: 0x04002D57 RID: 11607
		private static readonly IntPtr NativeMethodInfoPtr_NotifyServerDynamicSinks_Public_Void_Boolean_IMessage_Boolean_Boolean_0;
	}
}
