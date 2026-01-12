using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000428 RID: 1064
	public class ClientIdentity : Identity
	{
		// Token: 0x060033AD RID: 13229 RVA: 0x001221CC File Offset: 0x001203CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1318719, RefRangeEnd = 1318720, XrefRangeStart = 1318711, XrefRangeEnd = 1318719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ClientIdentity(string objectUri, ObjRef objRef)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(objectUri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objRef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClientIdentity.NativeMethodInfoPtr__ctor_Public_Void_String_ObjRef_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060033AE RID: 13230 RVA: 0x00122248 File Offset: 0x00120448
		// (set) Token: 0x060033AF RID: 13231 RVA: 0x001222A0 File Offset: 0x001204A0
		public unsafe MarshalByRefObject ClientProxy
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1318722, RefRangeEnd = 1318723, XrefRangeStart = 1318720, XrefRangeEnd = 1318722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClientIdentity.NativeMethodInfoPtr_get_ClientProxy_Public_get_MarshalByRefObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MarshalByRefObject>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1318729, RefRangeEnd = 1318731, XrefRangeStart = 1318723, XrefRangeEnd = 1318729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClientIdentity.NativeMethodInfoPtr_set_ClientProxy_Public_set_Void_MarshalByRefObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x001222FC File Offset: 0x001204FC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ObjRef CreateObjRef(Type requestedType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ClientIdentity.NativeMethodInfoPtr_CreateObjRef_Public_Virtual_ObjRef_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060033B1 RID: 13233 RVA: 0x00122374 File Offset: 0x00120574
		public unsafe string TargetUri
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1318732, RefRangeEnd = 1318736, XrefRangeStart = 1318731, XrefRangeEnd = 1318732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ClientIdentity.NativeMethodInfoPtr_get_TargetUri_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x001223C0 File Offset: 0x001205C0
		// Note: this type is marked as 'beforefieldinit'.
		static ClientIdentity()
		{
			Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "ClientIdentity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr);
			ClientIdentity.NativeFieldInfoPtr__proxyReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr, "_proxyReference");
			ClientIdentity.NativeMethodInfoPtr__ctor_Public_Void_String_ObjRef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr, 100670585);
			ClientIdentity.NativeMethodInfoPtr_get_ClientProxy_Public_get_MarshalByRefObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr, 100670586);
			ClientIdentity.NativeMethodInfoPtr_set_ClientProxy_Public_set_Void_MarshalByRefObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr, 100670587);
			ClientIdentity.NativeMethodInfoPtr_CreateObjRef_Public_Virtual_ObjRef_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr, 100670588);
			ClientIdentity.NativeMethodInfoPtr_get_TargetUri_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ClientIdentity>.NativeClassPtr, 100670589);
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x00122468 File Offset: 0x00120668
		public ClientIdentity(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060033B4 RID: 13236 RVA: 0x00122474 File Offset: 0x00120674
		// (set) Token: 0x060033B5 RID: 13237 RVA: 0x001224A8 File Offset: 0x001206A8
		public unsafe WeakReference _proxyReference
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClientIdentity.NativeFieldInfoPtr__proxyReference);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ClientIdentity.NativeFieldInfoPtr__proxyReference), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002D58 RID: 11608
		private static readonly IntPtr NativeFieldInfoPtr__proxyReference;

		// Token: 0x04002D59 RID: 11609
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_ObjRef_0;

		// Token: 0x04002D5A RID: 11610
		private static readonly IntPtr NativeMethodInfoPtr_get_ClientProxy_Public_get_MarshalByRefObject_0;

		// Token: 0x04002D5B RID: 11611
		private static readonly IntPtr NativeMethodInfoPtr_set_ClientProxy_Public_set_Void_MarshalByRefObject_0;

		// Token: 0x04002D5C RID: 11612
		private static readonly IntPtr NativeMethodInfoPtr_CreateObjRef_Public_Virtual_ObjRef_Type_0;

		// Token: 0x04002D5D RID: 11613
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetUri_Public_get_String_0;
	}
}
