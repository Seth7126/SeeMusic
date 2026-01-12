using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Remoting.Messaging;
using Il2CppSystem.Runtime.Remoting.Proxies;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Runtime.Serialization.Formatters.Binary;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x02000431 RID: 1073
	public static class RemotingServices : Object
	{
		// Token: 0x06003464 RID: 13412 RVA: 0x00125704 File Offset: 0x00123904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320106, XrefRangeEnd = 1320107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object InternalExecute(MethodBase method, Object obj, Il2CppReferenceArray<Object> parameters, out Il2CppReferenceArray<Object> out_args)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_InternalExecute_Internal_Static_Object_MethodBase_Object_Il2CppReferenceArray_1_Object_byref_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			out_args = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x001257C4 File Offset: 0x001239C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320108, RefRangeEnd = 1320109, XrefRangeStart = 1320107, XrefRangeEnd = 1320108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodBase GetVirtualMethod(Type type, MethodBase method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetVirtualMethod_Internal_Static_MethodBase_Type_MethodBase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x0012583C File Offset: 0x00123A3C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1320115, RefRangeEnd = 1320122, XrefRangeStart = 1320109, XrefRangeEnd = 1320115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTransparentProxy(Object proxy)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(proxy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_IsTransparentProxy_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x00125894 File Offset: 0x00123A94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320200, RefRangeEnd = 1320202, XrefRangeStart = 1320122, XrefRangeEnd = 1320200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMethodReturnMessage InternalExecuteMessage(MarshalByRefObject target, IMethodCallMessage reqMsg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reqMsg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_InternalExecuteMessage_Internal_Static_IMethodReturnMessage_MarshalByRefObject_IMethodCallMessage_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMethodReturnMessage>(intPtr3) : null;
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x0012590C File Offset: 0x00123B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320202, XrefRangeEnd = 1320213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Connect(Type classToProxy, string url)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(classToProxy);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_Connect_Public_Static_Object_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x00125984 File Offset: 0x00123B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320213, XrefRangeEnd = 1320224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Connect(Type classToProxy, string url, Object data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(classToProxy);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_Connect_Public_Static_Object_Type_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x00125A14 File Offset: 0x00123C14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320230, RefRangeEnd = 1320231, XrefRangeStart = 1320224, XrefRangeEnd = 1320230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetServerTypeForUri(string param_0)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(param_0);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetServerTypeForUri_Public_Static_Type_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x00125A74 File Offset: 0x00123C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320231, XrefRangeEnd = 1320235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Unmarshal(ObjRef objectRef)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectRef);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_Unmarshal_Public_Static_Object_ObjRef_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x00125AD4 File Offset: 0x00123CD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320273, RefRangeEnd = 1320274, XrefRangeStart = 1320235, XrefRangeEnd = 1320273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Unmarshal(ObjRef objectRef, bool fRefine)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectRef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fRefine;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_Unmarshal_Public_Static_Object_ObjRef_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x00125B48 File Offset: 0x00123D48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320278, RefRangeEnd = 1320280, XrefRangeStart = 1320274, XrefRangeEnd = 1320278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjRef Marshal(MarshalByRefObject Obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(Obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_Marshal_Public_Static_ObjRef_MarshalByRefObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
			}
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x00125BA8 File Offset: 0x00123DA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320289, RefRangeEnd = 1320291, XrefRangeStart = 1320280, XrefRangeEnd = 1320289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObjRef Marshal(MarshalByRefObject Obj, string ObjURI, Type RequestedType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(Obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ObjURI);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(RequestedType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_Marshal_Public_Static_ObjRef_MarshalByRefObject_String_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjRef>(intPtr3) : null;
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x00125C38 File Offset: 0x00123E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320291, XrefRangeEnd = 1320345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string NewUri()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_NewUri_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x00125C74 File Offset: 0x00123E74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320350, RefRangeEnd = 1320352, XrefRangeStart = 1320345, XrefRangeEnd = 1320350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RealProxy GetRealProxy(Object proxy)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(proxy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetRealProxy_Public_Static_RealProxy_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RealProxy>(intPtr3) : null;
			}
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x00125CD4 File Offset: 0x00123ED4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1320390, RefRangeEnd = 1320393, XrefRangeStart = 1320352, XrefRangeEnd = 1320390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodBase GetMethodBaseFromMethodMessage(IMethodMessage msg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetMethodBaseFromMethodMessage_Public_Static_MethodBase_IMethodMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
			}
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x00125D34 File Offset: 0x00123F34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320411, RefRangeEnd = 1320413, XrefRangeStart = 1320393, XrefRangeEnd = 1320411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodBase GetMethodBaseFromName(Type type, string methodName, Il2CppReferenceArray<Type> signature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetMethodBaseFromName_Internal_Static_MethodBase_Type_String_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x00125DC4 File Offset: 0x00123FC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320423, RefRangeEnd = 1320424, XrefRangeStart = 1320413, XrefRangeEnd = 1320423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodBase FindInterfaceMethod(Type type, string methodName, Il2CppReferenceArray<Type> signature)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_FindInterfaceMethod_Private_Static_MethodBase_Type_String_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr3) : null;
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x00125E54 File Offset: 0x00124054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320438, RefRangeEnd = 1320440, XrefRangeStart = 1320424, XrefRangeEnd = 1320438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetObjectData(Object obj, SerializationInfo info, StreamingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetObjectData_Public_Static_Void_Object_SerializationInfo_StreamingContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003475 RID: 13429 RVA: 0x00125ED4 File Offset: 0x001240D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320447, RefRangeEnd = 1320449, XrefRangeStart = 1320440, XrefRangeEnd = 1320447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOneWay(MethodBase method)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_IsOneWay_Public_Static_Boolean_MethodBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x00125F2C File Offset: 0x0012412C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320449, XrefRangeEnd = 1320464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateClientProxy(ActivatedClientTypeEntry entry, Il2CppReferenceArray<Object> activationAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(activationAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_ActivatedClientTypeEntry_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x00125FA4 File Offset: 0x001241A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320483, RefRangeEnd = 1320484, XrefRangeStart = 1320464, XrefRangeEnd = 1320483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateClientProxy(Type objectType, string url, Il2CppReferenceArray<Object> activationAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(url);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(activationAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_Type_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x00126034 File Offset: 0x00124234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320484, XrefRangeEnd = 1320498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateClientProxy(WellKnownClientTypeEntry entry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_WellKnownClientTypeEntry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x00126094 File Offset: 0x00124294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320498, XrefRangeEnd = 1320510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateClientProxyForContextBound(Type type, Il2CppReferenceArray<Object> activationAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(activationAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateClientProxyForContextBound_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x0012610C File Offset: 0x0012430C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1320547, RefRangeEnd = 1320552, XrefRangeStart = 1320510, XrefRangeEnd = 1320547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Identity GetIdentityForUri(string uri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetIdentityForUri_Internal_Static_Identity_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Identity>(intPtr3) : null;
			}
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x0012616C File Offset: 0x0012436C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320552, XrefRangeEnd = 1320563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string RemoveAppNameFromUri(string uri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_RemoveAppNameFromUri_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x001261C0 File Offset: 0x001243C0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1320626, RefRangeEnd = 1320632, XrefRangeStart = 1320563, XrefRangeEnd = 1320626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ClientIdentity GetOrCreateClientIdentity(ObjRef objRef, Type proxyType, out Object clientProxy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objRef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxyType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetOrCreateClientIdentity_Internal_Static_ClientIdentity_ObjRef_Type_byref_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			clientProxy = ((intPtr4 == 0) ? null : new Object(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<ClientIdentity>(intPtr5) : null;
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x00126268 File Offset: 0x00124468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320632, XrefRangeEnd = 1320637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessageSink GetClientChannelSinkChain(string url, Object channelData, out string objectUri)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(channelData);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetClientChannelSinkChain_Private_Static_IMessageSink_String_Object_byref_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			objectUri = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr4 = intPtr2;
			return (intPtr4 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr4) : null;
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x00126308 File Offset: 0x00124508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320637, XrefRangeEnd = 1320651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ClientActivatedIdentity CreateContextBoundObjectIdentity(Type objectType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateContextBoundObjectIdentity_Internal_Static_ClientActivatedIdentity_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClientActivatedIdentity>(intPtr3) : null;
			}
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x00126368 File Offset: 0x00124568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320651, XrefRangeEnd = 1320664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ClientActivatedIdentity CreateClientActivatedServerIdentity(MarshalByRefObject realObject, Type objectType, string objectUri)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(realObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(objectUri);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateClientActivatedServerIdentity_Internal_Static_ClientActivatedIdentity_MarshalByRefObject_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ClientActivatedIdentity>(intPtr3) : null;
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x001263F8 File Offset: 0x001245F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320683, RefRangeEnd = 1320684, XrefRangeStart = 1320664, XrefRangeEnd = 1320683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ServerIdentity CreateWellKnownServerIdentity(Type objectType, string objectUri, WellKnownObjectMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objectType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(objectUri);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_CreateWellKnownServerIdentity_Internal_Static_ServerIdentity_Type_String_WellKnownObjectMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ServerIdentity>(intPtr3) : null;
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x00126484 File Offset: 0x00124684
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320698, RefRangeEnd = 1320699, XrefRangeStart = 1320684, XrefRangeEnd = 1320698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterServerIdentity(ServerIdentity identity)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_RegisterServerIdentity_Private_Static_Void_ServerIdentity_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x001264D0 File Offset: 0x001246D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1320705, RefRangeEnd = 1320707, XrefRangeStart = 1320699, XrefRangeEnd = 1320705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetProxyForRemoteObject(ObjRef objref, Type classToProxy)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objref);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(classToProxy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetProxyForRemoteObject_Internal_Static_Object_ObjRef_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x00126548 File Offset: 0x00124748
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320711, RefRangeEnd = 1320712, XrefRangeStart = 1320707, XrefRangeEnd = 1320711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object GetRemoteObject(ObjRef objRef, Type proxyType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objRef);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxyType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetRemoteObject_Internal_Static_Object_ObjRef_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x001265C0 File Offset: 0x001247C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320712, XrefRangeEnd = 1320741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> SerializeCallData(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_SerializeCallData_Internal_Static_Il2CppStructArray_1_Byte_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x00126620 File Offset: 0x00124820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320741, XrefRangeEnd = 1320784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object DeserializeCallData(Il2CppStructArray<byte> array)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_DeserializeCallData_Internal_Static_Object_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x00126680 File Offset: 0x00124880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320784, XrefRangeEnd = 1320789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> SerializeExceptionData(Exception ex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_SerializeExceptionData_Internal_Static_Il2CppStructArray_1_Byte_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x001266E0 File Offset: 0x001248E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320789, XrefRangeEnd = 1320793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterInternalChannels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_RegisterInternalChannels_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x00126714 File Offset: 0x00124914
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1320815, RefRangeEnd = 1320818, XrefRangeStart = 1320793, XrefRangeEnd = 1320815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisposeIdentity(Identity ident)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ident);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_DisposeIdentity_Internal_Static_Void_Identity_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x00126760 File Offset: 0x00124960
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1320846, RefRangeEnd = 1320857, XrefRangeStart = 1320818, XrefRangeEnd = 1320846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Identity GetMessageTargetIdentity(IMessage msg)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetMessageTargetIdentity_Internal_Static_Identity_IMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Identity>(intPtr3) : null;
			}
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x001267C0 File Offset: 0x001249C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1320866, RefRangeEnd = 1320869, XrefRangeStart = 1320857, XrefRangeEnd = 1320866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMessageTargetIdentity(IMessage msg, Identity ident)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_SetMessageTargetIdentity_Internal_Static_Void_IMessage_Identity_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x00126824 File Offset: 0x00124A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1320878, RefRangeEnd = 1320879, XrefRangeStart = 1320869, XrefRangeEnd = 1320878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UpdateOutArgObject(ParameterInfo pi, Object local, Object remote)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(local);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(remote);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_UpdateOutArgObject_Internal_Static_Boolean_ParameterInfo_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x001268AC File Offset: 0x00124AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1320879, XrefRangeEnd = 1320882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNormalizedUri(string uri)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(uri);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.NativeMethodInfoPtr_GetNormalizedUri_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x00126900 File Offset: 0x00124B00
		// Note: this type is marked as 'beforefieldinit'.
		static RemotingServices()
		{
			Il2CppClassPointerStore<RemotingServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "RemotingServices");
			RemotingServices.NativeFieldInfoPtr_uri_hash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "uri_hash");
			RemotingServices.NativeFieldInfoPtr__serializationFormatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "_serializationFormatter");
			RemotingServices.NativeFieldInfoPtr__deserializationFormatter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "_deserializationFormatter");
			RemotingServices.NativeFieldInfoPtr_app_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "app_id");
			RemotingServices.NativeFieldInfoPtr_app_id_lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "app_id_lock");
			RemotingServices.NativeFieldInfoPtr_next_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "next_id");
			RemotingServices.NativeFieldInfoPtr_FieldSetterMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "FieldSetterMethod");
			RemotingServices.NativeFieldInfoPtr_FieldGetterMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "FieldGetterMethod");
			RemotingServices.NativeMethodInfoPtr_InternalExecute_Internal_Static_Object_MethodBase_Object_Il2CppReferenceArray_1_Object_byref_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670667);
			RemotingServices.NativeMethodInfoPtr_GetVirtualMethod_Internal_Static_MethodBase_Type_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670668);
			RemotingServices.NativeMethodInfoPtr_IsTransparentProxy_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670669);
			RemotingServices.NativeMethodInfoPtr_InternalExecuteMessage_Internal_Static_IMethodReturnMessage_MarshalByRefObject_IMethodCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670670);
			RemotingServices.NativeMethodInfoPtr_Connect_Public_Static_Object_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670671);
			RemotingServices.NativeMethodInfoPtr_Connect_Public_Static_Object_Type_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670672);
			RemotingServices.NativeMethodInfoPtr_GetServerTypeForUri_Public_Static_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670673);
			RemotingServices.NativeMethodInfoPtr_Unmarshal_Public_Static_Object_ObjRef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670674);
			RemotingServices.NativeMethodInfoPtr_Unmarshal_Public_Static_Object_ObjRef_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670675);
			RemotingServices.NativeMethodInfoPtr_Marshal_Public_Static_ObjRef_MarshalByRefObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670676);
			RemotingServices.NativeMethodInfoPtr_Marshal_Public_Static_ObjRef_MarshalByRefObject_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670677);
			RemotingServices.NativeMethodInfoPtr_NewUri_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670678);
			RemotingServices.NativeMethodInfoPtr_GetRealProxy_Public_Static_RealProxy_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670679);
			RemotingServices.NativeMethodInfoPtr_GetMethodBaseFromMethodMessage_Public_Static_MethodBase_IMethodMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670680);
			RemotingServices.NativeMethodInfoPtr_GetMethodBaseFromName_Internal_Static_MethodBase_Type_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670681);
			RemotingServices.NativeMethodInfoPtr_FindInterfaceMethod_Private_Static_MethodBase_Type_String_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670682);
			RemotingServices.NativeMethodInfoPtr_GetObjectData_Public_Static_Void_Object_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670683);
			RemotingServices.NativeMethodInfoPtr_IsOneWay_Public_Static_Boolean_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670684);
			RemotingServices.NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_ActivatedClientTypeEntry_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670685);
			RemotingServices.NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_Type_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670686);
			RemotingServices.NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_WellKnownClientTypeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670687);
			RemotingServices.NativeMethodInfoPtr_CreateClientProxyForContextBound_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670688);
			RemotingServices.NativeMethodInfoPtr_GetIdentityForUri_Internal_Static_Identity_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670689);
			RemotingServices.NativeMethodInfoPtr_RemoveAppNameFromUri_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670690);
			RemotingServices.NativeMethodInfoPtr_GetOrCreateClientIdentity_Internal_Static_ClientIdentity_ObjRef_Type_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670691);
			RemotingServices.NativeMethodInfoPtr_GetClientChannelSinkChain_Private_Static_IMessageSink_String_Object_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670692);
			RemotingServices.NativeMethodInfoPtr_CreateContextBoundObjectIdentity_Internal_Static_ClientActivatedIdentity_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670693);
			RemotingServices.NativeMethodInfoPtr_CreateClientActivatedServerIdentity_Internal_Static_ClientActivatedIdentity_MarshalByRefObject_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670694);
			RemotingServices.NativeMethodInfoPtr_CreateWellKnownServerIdentity_Internal_Static_ServerIdentity_Type_String_WellKnownObjectMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670695);
			RemotingServices.NativeMethodInfoPtr_RegisterServerIdentity_Private_Static_Void_ServerIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670696);
			RemotingServices.NativeMethodInfoPtr_GetProxyForRemoteObject_Internal_Static_Object_ObjRef_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670697);
			RemotingServices.NativeMethodInfoPtr_GetRemoteObject_Internal_Static_Object_ObjRef_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670698);
			RemotingServices.NativeMethodInfoPtr_SerializeCallData_Internal_Static_Il2CppStructArray_1_Byte_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670699);
			RemotingServices.NativeMethodInfoPtr_DeserializeCallData_Internal_Static_Object_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670700);
			RemotingServices.NativeMethodInfoPtr_SerializeExceptionData_Internal_Static_Il2CppStructArray_1_Byte_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670701);
			RemotingServices.NativeMethodInfoPtr_RegisterInternalChannels_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670702);
			RemotingServices.NativeMethodInfoPtr_DisposeIdentity_Internal_Static_Void_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670703);
			RemotingServices.NativeMethodInfoPtr_GetMessageTargetIdentity_Internal_Static_Identity_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670704);
			RemotingServices.NativeMethodInfoPtr_SetMessageTargetIdentity_Internal_Static_Void_IMessage_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670705);
			RemotingServices.NativeMethodInfoPtr_UpdateOutArgObject_Internal_Static_Boolean_ParameterInfo_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670706);
			RemotingServices.NativeMethodInfoPtr_GetNormalizedUri_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, 100670707);
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x0000215C File Offset: 0x0000035C
		public RemotingServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x0600348F RID: 13455 RVA: 0x00126CFC File Offset: 0x00124EFC
		// (set) Token: 0x06003490 RID: 13456 RVA: 0x00126D27 File Offset: 0x00124F27
		public unsafe static Hashtable uri_hash
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr_uri_hash, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr_uri_hash, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x00126D3C File Offset: 0x00124F3C
		// (set) Token: 0x06003492 RID: 13458 RVA: 0x00126D67 File Offset: 0x00124F67
		public unsafe static BinaryFormatter _serializationFormatter
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr__serializationFormatter, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryFormatter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr__serializationFormatter, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x00126D7C File Offset: 0x00124F7C
		// (set) Token: 0x06003494 RID: 13460 RVA: 0x00126DA7 File Offset: 0x00124FA7
		public unsafe static BinaryFormatter _deserializationFormatter
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr__deserializationFormatter, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryFormatter>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr__deserializationFormatter, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x00126DBC File Offset: 0x00124FBC
		// (set) Token: 0x06003496 RID: 13462 RVA: 0x00126DDC File Offset: 0x00124FDC
		public unsafe static string app_id
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr_app_id, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr_app_id, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06003497 RID: 13463 RVA: 0x00126DF4 File Offset: 0x00124FF4
		// (set) Token: 0x06003498 RID: 13464 RVA: 0x00126E1F File Offset: 0x0012501F
		public unsafe static Object app_id_lock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr_app_id_lock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr_app_id_lock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06003499 RID: 13465 RVA: 0x00126E34 File Offset: 0x00125034
		// (set) Token: 0x0600349A RID: 13466 RVA: 0x00126E52 File Offset: 0x00125052
		public unsafe static int next_id
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr_next_id, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr_next_id, (void*)(&value));
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x0600349B RID: 13467 RVA: 0x00126E64 File Offset: 0x00125064
		// (set) Token: 0x0600349C RID: 13468 RVA: 0x00126E8F File Offset: 0x0012508F
		public unsafe static MethodInfo FieldSetterMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr_FieldSetterMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr_FieldSetterMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600349D RID: 13469 RVA: 0x00126EA4 File Offset: 0x001250A4
		// (set) Token: 0x0600349E RID: 13470 RVA: 0x00126ECF File Offset: 0x001250CF
		public unsafe static MethodInfo FieldGetterMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingServices.NativeFieldInfoPtr_FieldGetterMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingServices.NativeFieldInfoPtr_FieldGetterMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002DD1 RID: 11729
		private static readonly IntPtr NativeFieldInfoPtr_uri_hash;

		// Token: 0x04002DD2 RID: 11730
		private static readonly IntPtr NativeFieldInfoPtr__serializationFormatter;

		// Token: 0x04002DD3 RID: 11731
		private static readonly IntPtr NativeFieldInfoPtr__deserializationFormatter;

		// Token: 0x04002DD4 RID: 11732
		private static readonly IntPtr NativeFieldInfoPtr_app_id;

		// Token: 0x04002DD5 RID: 11733
		private static readonly IntPtr NativeFieldInfoPtr_app_id_lock;

		// Token: 0x04002DD6 RID: 11734
		private static readonly IntPtr NativeFieldInfoPtr_next_id;

		// Token: 0x04002DD7 RID: 11735
		private static readonly IntPtr NativeFieldInfoPtr_FieldSetterMethod;

		// Token: 0x04002DD8 RID: 11736
		private static readonly IntPtr NativeFieldInfoPtr_FieldGetterMethod;

		// Token: 0x04002DD9 RID: 11737
		private static readonly IntPtr NativeMethodInfoPtr_InternalExecute_Internal_Static_Object_MethodBase_Object_Il2CppReferenceArray_1_Object_byref_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002DDA RID: 11738
		private static readonly IntPtr NativeMethodInfoPtr_GetVirtualMethod_Internal_Static_MethodBase_Type_MethodBase_0;

		// Token: 0x04002DDB RID: 11739
		private static readonly IntPtr NativeMethodInfoPtr_IsTransparentProxy_Public_Static_Boolean_Object_0;

		// Token: 0x04002DDC RID: 11740
		private static readonly IntPtr NativeMethodInfoPtr_InternalExecuteMessage_Internal_Static_IMethodReturnMessage_MarshalByRefObject_IMethodCallMessage_0;

		// Token: 0x04002DDD RID: 11741
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Static_Object_Type_String_0;

		// Token: 0x04002DDE RID: 11742
		private static readonly IntPtr NativeMethodInfoPtr_Connect_Public_Static_Object_Type_String_Object_0;

		// Token: 0x04002DDF RID: 11743
		private static readonly IntPtr NativeMethodInfoPtr_GetServerTypeForUri_Public_Static_Type_String_0;

		// Token: 0x04002DE0 RID: 11744
		private static readonly IntPtr NativeMethodInfoPtr_Unmarshal_Public_Static_Object_ObjRef_0;

		// Token: 0x04002DE1 RID: 11745
		private static readonly IntPtr NativeMethodInfoPtr_Unmarshal_Public_Static_Object_ObjRef_Boolean_0;

		// Token: 0x04002DE2 RID: 11746
		private static readonly IntPtr NativeMethodInfoPtr_Marshal_Public_Static_ObjRef_MarshalByRefObject_0;

		// Token: 0x04002DE3 RID: 11747
		private static readonly IntPtr NativeMethodInfoPtr_Marshal_Public_Static_ObjRef_MarshalByRefObject_String_Type_0;

		// Token: 0x04002DE4 RID: 11748
		private static readonly IntPtr NativeMethodInfoPtr_NewUri_Private_Static_String_0;

		// Token: 0x04002DE5 RID: 11749
		private static readonly IntPtr NativeMethodInfoPtr_GetRealProxy_Public_Static_RealProxy_Object_0;

		// Token: 0x04002DE6 RID: 11750
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodBaseFromMethodMessage_Public_Static_MethodBase_IMethodMessage_0;

		// Token: 0x04002DE7 RID: 11751
		private static readonly IntPtr NativeMethodInfoPtr_GetMethodBaseFromName_Internal_Static_MethodBase_Type_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04002DE8 RID: 11752
		private static readonly IntPtr NativeMethodInfoPtr_FindInterfaceMethod_Private_Static_MethodBase_Type_String_Il2CppReferenceArray_1_Type_0;

		// Token: 0x04002DE9 RID: 11753
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Static_Void_Object_SerializationInfo_StreamingContext_0;

		// Token: 0x04002DEA RID: 11754
		private static readonly IntPtr NativeMethodInfoPtr_IsOneWay_Public_Static_Boolean_MethodBase_0;

		// Token: 0x04002DEB RID: 11755
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_ActivatedClientTypeEntry_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002DEC RID: 11756
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_Type_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002DED RID: 11757
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientProxy_Internal_Static_Object_WellKnownClientTypeEntry_0;

		// Token: 0x04002DEE RID: 11758
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientProxyForContextBound_Internal_Static_Object_Type_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002DEF RID: 11759
		private static readonly IntPtr NativeMethodInfoPtr_GetIdentityForUri_Internal_Static_Identity_String_0;

		// Token: 0x04002DF0 RID: 11760
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAppNameFromUri_Private_Static_String_String_0;

		// Token: 0x04002DF1 RID: 11761
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateClientIdentity_Internal_Static_ClientIdentity_ObjRef_Type_byref_Object_0;

		// Token: 0x04002DF2 RID: 11762
		private static readonly IntPtr NativeMethodInfoPtr_GetClientChannelSinkChain_Private_Static_IMessageSink_String_Object_byref_String_0;

		// Token: 0x04002DF3 RID: 11763
		private static readonly IntPtr NativeMethodInfoPtr_CreateContextBoundObjectIdentity_Internal_Static_ClientActivatedIdentity_Type_0;

		// Token: 0x04002DF4 RID: 11764
		private static readonly IntPtr NativeMethodInfoPtr_CreateClientActivatedServerIdentity_Internal_Static_ClientActivatedIdentity_MarshalByRefObject_Type_String_0;

		// Token: 0x04002DF5 RID: 11765
		private static readonly IntPtr NativeMethodInfoPtr_CreateWellKnownServerIdentity_Internal_Static_ServerIdentity_Type_String_WellKnownObjectMode_0;

		// Token: 0x04002DF6 RID: 11766
		private static readonly IntPtr NativeMethodInfoPtr_RegisterServerIdentity_Private_Static_Void_ServerIdentity_0;

		// Token: 0x04002DF7 RID: 11767
		private static readonly IntPtr NativeMethodInfoPtr_GetProxyForRemoteObject_Internal_Static_Object_ObjRef_Type_0;

		// Token: 0x04002DF8 RID: 11768
		private static readonly IntPtr NativeMethodInfoPtr_GetRemoteObject_Internal_Static_Object_ObjRef_Type_0;

		// Token: 0x04002DF9 RID: 11769
		private static readonly IntPtr NativeMethodInfoPtr_SerializeCallData_Internal_Static_Il2CppStructArray_1_Byte_Object_0;

		// Token: 0x04002DFA RID: 11770
		private static readonly IntPtr NativeMethodInfoPtr_DeserializeCallData_Internal_Static_Object_Il2CppStructArray_1_Byte_0;

		// Token: 0x04002DFB RID: 11771
		private static readonly IntPtr NativeMethodInfoPtr_SerializeExceptionData_Internal_Static_Il2CppStructArray_1_Byte_Exception_0;

		// Token: 0x04002DFC RID: 11772
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInternalChannels_Private_Static_Void_0;

		// Token: 0x04002DFD RID: 11773
		private static readonly IntPtr NativeMethodInfoPtr_DisposeIdentity_Internal_Static_Void_Identity_0;

		// Token: 0x04002DFE RID: 11774
		private static readonly IntPtr NativeMethodInfoPtr_GetMessageTargetIdentity_Internal_Static_Identity_IMessage_0;

		// Token: 0x04002DFF RID: 11775
		private static readonly IntPtr NativeMethodInfoPtr_SetMessageTargetIdentity_Internal_Static_Void_IMessage_Identity_0;

		// Token: 0x04002E00 RID: 11776
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOutArgObject_Internal_Static_Boolean_ParameterInfo_Object_Object_0;

		// Token: 0x04002E01 RID: 11777
		private static readonly IntPtr NativeMethodInfoPtr_GetNormalizedUri_Private_Static_String_String_0;

		// Token: 0x02000432 RID: 1074
		[ObfuscatedName("System.Runtime.Remoting.RemotingServices/CACD")]
		[Serializable]
		public class ObjectNPrivateObdcObUnique : Object
		{
			// Token: 0x0600349F RID: 13471 RVA: 0x00126EE4 File Offset: 0x001250E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectNPrivateObdcObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RemotingServices.ObjectNPrivateObdcObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingServices.ObjectNPrivateObdcObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060034A0 RID: 13472 RVA: 0x00126F30 File Offset: 0x00125130
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectNPrivateObdcObUnique()
			{
				Il2CppClassPointerStore<RemotingServices.ObjectNPrivateObdcObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RemotingServices>.NativeClassPtr, "CACD");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemotingServices.ObjectNPrivateObdcObUnique>.NativeClassPtr);
				RemotingServices.ObjectNPrivateObdcObUnique.NativeFieldInfoPtr_d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices.ObjectNPrivateObdcObUnique>.NativeClassPtr, "d");
				RemotingServices.ObjectNPrivateObdcObUnique.NativeFieldInfoPtr_c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingServices.ObjectNPrivateObdcObUnique>.NativeClassPtr, "c");
				RemotingServices.ObjectNPrivateObdcObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingServices.ObjectNPrivateObdcObUnique>.NativeClassPtr, 100670708);
			}

			// Token: 0x060034A1 RID: 13473 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectNPrivateObdcObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000B8D RID: 2957
			// (get) Token: 0x060034A2 RID: 13474 RVA: 0x00126F98 File Offset: 0x00125198
			// (set) Token: 0x060034A3 RID: 13475 RVA: 0x00126FCC File Offset: 0x001251CC
			public unsafe Object d
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingServices.ObjectNPrivateObdcObUnique.NativeFieldInfoPtr_d);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingServices.ObjectNPrivateObdcObUnique.NativeFieldInfoPtr_d), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000B8E RID: 2958
			// (get) Token: 0x060034A4 RID: 13476 RVA: 0x00126FF4 File Offset: 0x001251F4
			// (set) Token: 0x060034A5 RID: 13477 RVA: 0x00127028 File Offset: 0x00125228
			public unsafe Object c
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingServices.ObjectNPrivateObdcObUnique.NativeFieldInfoPtr_c);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingServices.ObjectNPrivateObdcObUnique.NativeFieldInfoPtr_c), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04002E02 RID: 11778
			private static readonly IntPtr NativeFieldInfoPtr_d;

			// Token: 0x04002E03 RID: 11779
			private static readonly IntPtr NativeFieldInfoPtr_c;

			// Token: 0x04002E04 RID: 11780
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
