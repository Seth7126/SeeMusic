using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Contexts;
using Il2CppSystem.Runtime.Remoting.Lifetime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000433 RID: 1075
	public class ServerIdentity : Identity
	{
		// Token: 0x060034A6 RID: 13478 RVA: 0x00127050 File Offset: 0x00125250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320882, XrefRangeEnd = 1320885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ServerIdentity(string objectUri, Context context, Type objectType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr__ctor_Public_Void_String_Context_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x060034A7 RID: 13479 RVA: 0x001270E4 File Offset: 0x001252E4
		public unsafe Type ObjectType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x0012713C File Offset: 0x0012533C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320885, XrefRangeEnd = 1320923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartTrackingLifetime(ILease lease)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_StartTrackingLifetime_Public_Void_ILease_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x00127198 File Offset: 0x00125398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320923, XrefRangeEnd = 1320924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnLifetimeExpired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServerIdentity.NativeMethodInfoPtr_OnLifetimeExpired_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x001271E8 File Offset: 0x001253E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320924, XrefRangeEnd = 1320943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ObjRef CreateObjRef(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServerIdentity.NativeMethodInfoPtr_CreateObjRef_Public_Virtual_ObjRef_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
			}
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x00127260 File Offset: 0x00125460
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320950, RefRangeEnd = 1320952, XrefRangeStart = 1320943, XrefRangeEnd = 1320950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachServerObject(MarshalByRefObject serverObject, Context context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serverObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_AttachServerObject_Public_Void_MarshalByRefObject_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x060034AC RID: 13484 RVA: 0x001272D4 File Offset: 0x001254D4
		public unsafe Lease Lease
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_get_Lease_Public_get_Lease_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Lease>(intPtr3) : null;
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x060034AD RID: 13485 RVA: 0x0012732C File Offset: 0x0012552C
		// (set) Token: 0x060034AE RID: 13486 RVA: 0x00127384 File Offset: 0x00125584
		public unsafe Context Context
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_get_Context_Public_get_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Context>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_set_Context_Public_set_Void_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x001273E0 File Offset: 0x001255E0
		[CallerCount(0)]
		public unsafe virtual IMessage SyncObjectProcessMessage(IMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServerIdentity.NativeMethodInfoPtr_SyncObjectProcessMessage_Public_Abstract_Virtual_New_IMessage_IMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x00127458 File Offset: 0x00125658
		[CallerCount(0)]
		public unsafe virtual IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replySink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ServerIdentity.NativeMethodInfoPtr_AsyncObjectProcessMessage_Public_Abstract_Virtual_New_IMessageCtrl_IMessage_IMessageSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageCtrl>(intPtr3) : null;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x001274E8 File Offset: 0x001256E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1320959, RefRangeEnd = 1320962, XrefRangeStart = 1320952, XrefRangeEnd = 1320959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeServerObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ServerIdentity.NativeMethodInfoPtr_DisposeServerObject_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x0012752C File Offset: 0x0012572C
		// Note: this type is marked as 'beforefieldinit'.
		static ServerIdentity()
		{
			Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ServerIdentity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr);
			ServerIdentity.NativeFieldInfoPtr__objectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, "_objectType");
			ServerIdentity.NativeFieldInfoPtr__serverObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, "_serverObject");
			ServerIdentity.NativeFieldInfoPtr__serverSink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, "_serverSink");
			ServerIdentity.NativeFieldInfoPtr__context = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, "_context");
			ServerIdentity.NativeFieldInfoPtr__lease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, "_lease");
			ServerIdentity.NativeMethodInfoPtr__ctor_Public_Void_String_Context_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670709);
			ServerIdentity.NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670710);
			ServerIdentity.NativeMethodInfoPtr_StartTrackingLifetime_Public_Void_ILease_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670711);
			ServerIdentity.NativeMethodInfoPtr_OnLifetimeExpired_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670712);
			ServerIdentity.NativeMethodInfoPtr_CreateObjRef_Public_Virtual_ObjRef_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670713);
			ServerIdentity.NativeMethodInfoPtr_AttachServerObject_Public_Void_MarshalByRefObject_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670714);
			ServerIdentity.NativeMethodInfoPtr_get_Lease_Public_get_Lease_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670715);
			ServerIdentity.NativeMethodInfoPtr_get_Context_Public_get_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670716);
			ServerIdentity.NativeMethodInfoPtr_set_Context_Public_set_Void_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670717);
			ServerIdentity.NativeMethodInfoPtr_SyncObjectProcessMessage_Public_Abstract_Virtual_New_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670718);
			ServerIdentity.NativeMethodInfoPtr_AsyncObjectProcessMessage_Public_Abstract_Virtual_New_IMessageCtrl_IMessage_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670719);
			ServerIdentity.NativeMethodInfoPtr_DisposeServerObject_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ServerIdentity>.NativeClassPtr, 100670720);
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x00122468 File Offset: 0x00120668
		public ServerIdentity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x060034B4 RID: 13492 RVA: 0x001276B0 File Offset: 0x001258B0
		// (set) Token: 0x060034B5 RID: 13493 RVA: 0x001276E4 File Offset: 0x001258E4
		public unsafe Type _objectType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__objectType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__objectType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x060034B6 RID: 13494 RVA: 0x0012770C File Offset: 0x0012590C
		// (set) Token: 0x060034B7 RID: 13495 RVA: 0x00127740 File Offset: 0x00125940
		public unsafe MarshalByRefObject _serverObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__serverObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarshalByRefObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__serverObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x060034B8 RID: 13496 RVA: 0x00127768 File Offset: 0x00125968
		// (set) Token: 0x060034B9 RID: 13497 RVA: 0x0012779C File Offset: 0x0012599C
		public unsafe IMessageSink _serverSink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__serverSink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__serverSink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060034BA RID: 13498 RVA: 0x001277C4 File Offset: 0x001259C4
		// (set) Token: 0x060034BB RID: 13499 RVA: 0x001277F8 File Offset: 0x001259F8
		public unsafe Context _context
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__context);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Context>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__context), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x060034BC RID: 13500 RVA: 0x00127820 File Offset: 0x00125A20
		// (set) Token: 0x060034BD RID: 13501 RVA: 0x00127854 File Offset: 0x00125A54
		public unsafe Lease _lease
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__lease);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lease>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ServerIdentity.NativeFieldInfoPtr__lease), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E05 RID: 11781
		private static readonly IntPtr NativeFieldInfoPtr__objectType;

		// Token: 0x04002E06 RID: 11782
		private static readonly IntPtr NativeFieldInfoPtr__serverObject;

		// Token: 0x04002E07 RID: 11783
		private static readonly IntPtr NativeFieldInfoPtr__serverSink;

		// Token: 0x04002E08 RID: 11784
		private static readonly IntPtr NativeFieldInfoPtr__context;

		// Token: 0x04002E09 RID: 11785
		private static readonly IntPtr NativeFieldInfoPtr__lease;

		// Token: 0x04002E0A RID: 11786
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Context_Type_0;

		// Token: 0x04002E0B RID: 11787
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0;

		// Token: 0x04002E0C RID: 11788
		private static readonly IntPtr NativeMethodInfoPtr_StartTrackingLifetime_Public_Void_ILease_0;

		// Token: 0x04002E0D RID: 11789
		private static readonly IntPtr NativeMethodInfoPtr_OnLifetimeExpired_Public_Virtual_New_Void_0;

		// Token: 0x04002E0E RID: 11790
		private static readonly IntPtr NativeMethodInfoPtr_CreateObjRef_Public_Virtual_ObjRef_Type_0;

		// Token: 0x04002E0F RID: 11791
		private static readonly IntPtr NativeMethodInfoPtr_AttachServerObject_Public_Void_MarshalByRefObject_Context_0;

		// Token: 0x04002E10 RID: 11792
		private static readonly IntPtr NativeMethodInfoPtr_get_Lease_Public_get_Lease_0;

		// Token: 0x04002E11 RID: 11793
		private static readonly IntPtr NativeMethodInfoPtr_get_Context_Public_get_Context_0;

		// Token: 0x04002E12 RID: 11794
		private static readonly IntPtr NativeMethodInfoPtr_set_Context_Public_set_Void_Context_0;

		// Token: 0x04002E13 RID: 11795
		private static readonly IntPtr NativeMethodInfoPtr_SyncObjectProcessMessage_Public_Abstract_Virtual_New_IMessage_IMessage_0;

		// Token: 0x04002E14 RID: 11796
		private static readonly IntPtr NativeMethodInfoPtr_AsyncObjectProcessMessage_Public_Abstract_Virtual_New_IMessageCtrl_IMessage_IMessageSink_0;

		// Token: 0x04002E15 RID: 11797
		private static readonly IntPtr NativeMethodInfoPtr_DisposeServerObject_Protected_Void_0;
	}
}
