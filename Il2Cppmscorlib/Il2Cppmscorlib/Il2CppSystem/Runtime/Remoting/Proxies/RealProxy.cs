using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Contexts;
using Il2CppSystem.Runtime.Remoting.Messaging;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Runtime.Remoting.Proxies
{
	// Token: 0x02000443 RID: 1091
	public class RealProxy : Object
	{
		// Token: 0x0600354F RID: 13647 RVA: 0x0012A574 File Offset: 0x00128774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321589, XrefRangeEnd = 1321590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RealProxy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RealProxy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x0012A5C0 File Offset: 0x001287C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321590, XrefRangeEnd = 1321593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RealProxy(Type classToProxy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RealProxy>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(classToProxy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr__ctor_Protected_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x0012A624 File Offset: 0x00128824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321593, XrefRangeEnd = 1321597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RealProxy(Type classToProxy, ClientIdentity identity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RealProxy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(classToProxy);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identity);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr__ctor_Internal_Void_Type_ClientIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x0012A6A0 File Offset: 0x001288A0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1321604, RefRangeEnd = 1321609, XrefRangeStart = 1321597, XrefRangeEnd = 1321604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RealProxy(Type classToProxy, IntPtr stub, Object stubData)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RealProxy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(classToProxy);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stub;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stubData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr__ctor_Protected_Void_Type_IntPtr_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x0012A730 File Offset: 0x00128930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321609, XrefRangeEnd = 1321610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type InternalGetProxyType(Object transparentProxy)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transparentProxy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_InternalGetProxyType_Private_Static_Type_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x0012A790 File Offset: 0x00128990
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1321614, RefRangeEnd = 1321618, XrefRangeStart = 1321610, XrefRangeEnd = 1321614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Type GetProxiedType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_GetProxiedType_Public_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x0012A7E8 File Offset: 0x001289E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321618, XrefRangeEnd = 1321623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RealProxy.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06003556 RID: 13654 RVA: 0x0012A86C File Offset: 0x00128A6C
		// (set) Token: 0x06003557 RID: 13655 RVA: 0x0012A8C4 File Offset: 0x00128AC4
		public unsafe Identity ObjectIdentity
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_get_ObjectIdentity_Internal_get_Identity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Identity>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_set_ObjectIdentity_Internal_set_Void_Identity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x0012A920 File Offset: 0x00128B20
		[CallerCount(0)]
		public unsafe virtual IMessage Invoke(IMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RealProxy.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_IMessage_IMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003559 RID: 13657 RVA: 0x0012A998 File Offset: 0x00128B98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1321809, RefRangeEnd = 1321811, XrefRangeStart = 1321623, XrefRangeEnd = 1321809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object PrivateInvoke(RealProxy rp, IMessage msg, out Exception exc, out Il2CppReferenceArray<Object> out_args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(msg);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_PrivateInvoke_Internal_Static_Object_RealProxy_IMessage_byref_Exception_byref_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			exc = ((intPtr5 == 0) ? null : new Exception(intPtr5));
			IntPtr intPtr6 = intPtr2;
			out_args = ((intPtr6 == 0) ? null : new Il2CppReferenceArray(intPtr6));
			IntPtr intPtr7 = intPtr3;
			return (intPtr7 != 0) ? Il2CppObjectPool.Get<Object>(intPtr7) : null;
		}

		// Token: 0x0600355A RID: 13658 RVA: 0x0012AA6C File Offset: 0x00128C6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321811, XrefRangeEnd = 1321812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object InternalGetTransparentProxy(string className)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RealProxy.NativeMethodInfoPtr_InternalGetTransparentProxy_Internal_Virtual_New_Object_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600355B RID: 13659 RVA: 0x0012AAE4 File Offset: 0x00128CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321812, XrefRangeEnd = 1321825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Object GetTransparentProxy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RealProxy.NativeMethodInfoPtr_GetTransparentProxy_Public_Virtual_New_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600355C RID: 13660 RVA: 0x0012AB48 File Offset: 0x00128D48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachServer(MarshalByRefObject s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_AttachServer_Protected_Void_MarshalByRefObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600355D RID: 13661 RVA: 0x0012ABA4 File Offset: 0x00128DA4
		[CallerCount(0)]
		public unsafe void SetTargetDomain(int domainId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref domainId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_SetTargetDomain_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600355E RID: 13662 RVA: 0x0012ABF8 File Offset: 0x00128DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321825, XrefRangeEnd = 1321832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetAppDomainTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_GetAppDomainTarget_Internal_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600355F RID: 13663 RVA: 0x0012AC50 File Offset: 0x00128E50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1321845, RefRangeEnd = 1321846, XrefRangeStart = 1321832, XrefRangeEnd = 1321845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> ProcessResponse(IMethodReturnMessage mrm, MonoMethodMessage call)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mrm);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RealProxy.NativeMethodInfoPtr_ProcessResponse_Private_Static_Il2CppReferenceArray_1_Object_IMethodReturnMessage_MonoMethodMessage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06003560 RID: 13664 RVA: 0x0012ACC8 File Offset: 0x00128EC8
		// Note: this type is marked as 'beforefieldinit'.
		static RealProxy()
		{
			Il2CppClassPointerStore<RealProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Proxies", "RealProxy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RealProxy>.NativeClassPtr);
			RealProxy.NativeFieldInfoPtr_class_to_proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "class_to_proxy");
			RealProxy.NativeFieldInfoPtr__targetContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_targetContext");
			RealProxy.NativeFieldInfoPtr__server = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_server");
			RealProxy.NativeFieldInfoPtr__targetDomainId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_targetDomainId");
			RealProxy.NativeFieldInfoPtr__targetUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_targetUri");
			RealProxy.NativeFieldInfoPtr__objectIdentity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_objectIdentity");
			RealProxy.NativeFieldInfoPtr__objTP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_objTP");
			RealProxy.NativeFieldInfoPtr__stubData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, "_stubData");
			RealProxy.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670790);
			RealProxy.NativeMethodInfoPtr__ctor_Protected_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670791);
			RealProxy.NativeMethodInfoPtr__ctor_Internal_Void_Type_ClientIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670792);
			RealProxy.NativeMethodInfoPtr__ctor_Protected_Void_Type_IntPtr_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670793);
			RealProxy.NativeMethodInfoPtr_InternalGetProxyType_Private_Static_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670794);
			RealProxy.NativeMethodInfoPtr_GetProxiedType_Public_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670795);
			RealProxy.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670796);
			RealProxy.NativeMethodInfoPtr_get_ObjectIdentity_Internal_get_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670797);
			RealProxy.NativeMethodInfoPtr_set_ObjectIdentity_Internal_set_Void_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670798);
			RealProxy.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670799);
			RealProxy.NativeMethodInfoPtr_PrivateInvoke_Internal_Static_Object_RealProxy_IMessage_byref_Exception_byref_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670800);
			RealProxy.NativeMethodInfoPtr_InternalGetTransparentProxy_Internal_Virtual_New_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670801);
			RealProxy.NativeMethodInfoPtr_GetTransparentProxy_Public_Virtual_New_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670802);
			RealProxy.NativeMethodInfoPtr_AttachServer_Protected_Void_MarshalByRefObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670803);
			RealProxy.NativeMethodInfoPtr_SetTargetDomain_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670804);
			RealProxy.NativeMethodInfoPtr_GetAppDomainTarget_Internal_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670805);
			RealProxy.NativeMethodInfoPtr_ProcessResponse_Private_Static_Il2CppReferenceArray_1_Object_IMethodReturnMessage_MonoMethodMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RealProxy>.NativeClassPtr, 100670806);
		}

		// Token: 0x06003561 RID: 13665 RVA: 0x0000215C File Offset: 0x0000035C
		public RealProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06003562 RID: 13666 RVA: 0x0012AEEC File Offset: 0x001290EC
		// (set) Token: 0x06003563 RID: 13667 RVA: 0x0012AF20 File Offset: 0x00129120
		public unsafe Type class_to_proxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr_class_to_proxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr_class_to_proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06003564 RID: 13668 RVA: 0x0012AF48 File Offset: 0x00129148
		// (set) Token: 0x06003565 RID: 13669 RVA: 0x0012AF7C File Offset: 0x0012917C
		public unsafe Context _targetContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__targetContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Context>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__targetContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06003566 RID: 13670 RVA: 0x0012AFA4 File Offset: 0x001291A4
		// (set) Token: 0x06003567 RID: 13671 RVA: 0x0012AFD8 File Offset: 0x001291D8
		public unsafe MarshalByRefObject _server
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__server);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarshalByRefObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__server), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06003568 RID: 13672 RVA: 0x0012B000 File Offset: 0x00129200
		// (set) Token: 0x06003569 RID: 13673 RVA: 0x0012B028 File Offset: 0x00129228
		public unsafe int _targetDomainId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__targetDomainId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__targetDomainId)) = value;
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x0600356A RID: 13674 RVA: 0x0012B04C File Offset: 0x0012924C
		// (set) Token: 0x0600356B RID: 13675 RVA: 0x0012B075 File Offset: 0x00129275
		public unsafe string _targetUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__targetUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__targetUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x0600356C RID: 13676 RVA: 0x0012B09C File Offset: 0x0012929C
		// (set) Token: 0x0600356D RID: 13677 RVA: 0x0012B0D0 File Offset: 0x001292D0
		public unsafe Identity _objectIdentity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__objectIdentity);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Identity>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__objectIdentity), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x0600356E RID: 13678 RVA: 0x0012B0F8 File Offset: 0x001292F8
		// (set) Token: 0x0600356F RID: 13679 RVA: 0x0012B12C File Offset: 0x0012932C
		public unsafe Object _objTP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__objTP);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__objTP), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06003570 RID: 13680 RVA: 0x0012B154 File Offset: 0x00129354
		// (set) Token: 0x06003571 RID: 13681 RVA: 0x0012B188 File Offset: 0x00129388
		public unsafe Object _stubData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__stubData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RealProxy.NativeFieldInfoPtr__stubData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E75 RID: 11893
		private static readonly IntPtr NativeFieldInfoPtr_class_to_proxy;

		// Token: 0x04002E76 RID: 11894
		private static readonly IntPtr NativeFieldInfoPtr__targetContext;

		// Token: 0x04002E77 RID: 11895
		private static readonly IntPtr NativeFieldInfoPtr__server;

		// Token: 0x04002E78 RID: 11896
		private static readonly IntPtr NativeFieldInfoPtr__targetDomainId;

		// Token: 0x04002E79 RID: 11897
		private static readonly IntPtr NativeFieldInfoPtr__targetUri;

		// Token: 0x04002E7A RID: 11898
		private static readonly IntPtr NativeFieldInfoPtr__objectIdentity;

		// Token: 0x04002E7B RID: 11899
		private static readonly IntPtr NativeFieldInfoPtr__objTP;

		// Token: 0x04002E7C RID: 11900
		private static readonly IntPtr NativeFieldInfoPtr__stubData;

		// Token: 0x04002E7D RID: 11901
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04002E7E RID: 11902
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Type_0;

		// Token: 0x04002E7F RID: 11903
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_ClientIdentity_0;

		// Token: 0x04002E80 RID: 11904
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_Type_IntPtr_Object_0;

		// Token: 0x04002E81 RID: 11905
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetProxyType_Private_Static_Type_Object_0;

		// Token: 0x04002E82 RID: 11906
		private static readonly IntPtr NativeMethodInfoPtr_GetProxiedType_Public_Type_0;

		// Token: 0x04002E83 RID: 11907
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04002E84 RID: 11908
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectIdentity_Internal_get_Identity_0;

		// Token: 0x04002E85 RID: 11909
		private static readonly IntPtr NativeMethodInfoPtr_set_ObjectIdentity_Internal_set_Void_Identity_0;

		// Token: 0x04002E86 RID: 11910
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_IMessage_IMessage_0;

		// Token: 0x04002E87 RID: 11911
		private static readonly IntPtr NativeMethodInfoPtr_PrivateInvoke_Internal_Static_Object_RealProxy_IMessage_byref_Exception_byref_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002E88 RID: 11912
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTransparentProxy_Internal_Virtual_New_Object_String_0;

		// Token: 0x04002E89 RID: 11913
		private static readonly IntPtr NativeMethodInfoPtr_GetTransparentProxy_Public_Virtual_New_Object_0;

		// Token: 0x04002E8A RID: 11914
		private static readonly IntPtr NativeMethodInfoPtr_AttachServer_Protected_Void_MarshalByRefObject_0;

		// Token: 0x04002E8B RID: 11915
		private static readonly IntPtr NativeMethodInfoPtr_SetTargetDomain_Internal_Void_Int32_0;

		// Token: 0x04002E8C RID: 11916
		private static readonly IntPtr NativeMethodInfoPtr_GetAppDomainTarget_Internal_Object_0;

		// Token: 0x04002E8D RID: 11917
		private static readonly IntPtr NativeMethodInfoPtr_ProcessResponse_Private_Static_Il2CppReferenceArray_1_Object_IMethodReturnMessage_MonoMethodMessage_0;
	}
}
