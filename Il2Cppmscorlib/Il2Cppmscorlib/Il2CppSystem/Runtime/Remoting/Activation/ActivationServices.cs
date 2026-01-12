using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;
using Il2CppSystem.Runtime.Remoting.Proxies;

namespace Il2CppSystem.Runtime.Remoting.Activation
{
	// Token: 0x0200046C RID: 1132
	public class ActivationServices : Object
	{
		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060036DF RID: 14047 RVA: 0x00131904 File Offset: 0x0012FB04
		public unsafe static IActivator ConstructionActivator
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1323781, RefRangeEnd = 1323782, XrefRangeStart = 1323771, XrefRangeEnd = 1323781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_get_ConstructionActivator_Private_Static_get_IActivator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr3) : null;
			}
		}

		// Token: 0x060036E0 RID: 14048 RVA: 0x0013194C File Offset: 0x0012FB4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1323807, RefRangeEnd = 1323809, XrefRangeStart = 1323782, XrefRangeEnd = 1323807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessage Activate(RemotingProxy proxy, ConstructionCall ctorCall)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctorCall);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_Activate_Public_Static_IMessage_RemotingProxy_ConstructionCall_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
		}

		// Token: 0x060036E1 RID: 14049 RVA: 0x001319C4 File Offset: 0x0012FBC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1323819, RefRangeEnd = 1323821, XrefRangeStart = 1323809, XrefRangeEnd = 1323819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessage RemoteActivate(IConstructionCallMessage ctorCall)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctorCall);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_RemoteActivate_Public_Static_IMessage_IConstructionCallMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x060036E2 RID: 14050 RVA: 0x00131A24 File Offset: 0x0012FC24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1323916, RefRangeEnd = 1323917, XrefRangeStart = 1323821, XrefRangeEnd = 1323916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstructionCall CreateConstructionCall(Type type, string activationUrl, Il2CppReferenceArray<Object> activationAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(activationUrl);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(activationAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_CreateConstructionCall_Public_Static_ConstructionCall_Type_String_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstructionCall>(intPtr3) : null;
		}

		// Token: 0x060036E3 RID: 14051 RVA: 0x00131AB4 File Offset: 0x0012FCB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1323938, RefRangeEnd = 1323940, XrefRangeStart = 1323917, XrefRangeEnd = 1323938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMessage CreateInstanceFromMessage(IConstructionCallMessage ctorCall)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ctorCall);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_CreateInstanceFromMessage_Public_Static_IMessage_IConstructionCallMessage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x060036E4 RID: 14052 RVA: 0x00131B14 File Offset: 0x0012FD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323940, XrefRangeEnd = 1323949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object CreateProxyForType(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_CreateProxyForType_Public_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060036E5 RID: 14053 RVA: 0x00131B74 File Offset: 0x0012FD74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1323950, RefRangeEnd = 1323953, XrefRangeStart = 1323949, XrefRangeEnd = 1323950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object AllocateUninitializedClassInstance(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_AllocateUninitializedClassInstance_Public_Static_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060036E6 RID: 14054 RVA: 0x00131BD4 File Offset: 0x0012FDD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1323954, RefRangeEnd = 1323956, XrefRangeStart = 1323953, XrefRangeEnd = 1323954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnableProxyActivation(Type type, bool enable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActivationServices.NativeMethodInfoPtr_EnableProxyActivation_Public_Static_Void_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060036E7 RID: 14055 RVA: 0x00131C34 File Offset: 0x0012FE34
		// Note: this type is marked as 'beforefieldinit'.
		static ActivationServices()
		{
			Il2CppClassPointerStore<ActivationServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Activation", "ActivationServices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr);
			ActivationServices.NativeFieldInfoPtr__constructionActivator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, "_constructionActivator");
			ActivationServices.NativeMethodInfoPtr_get_ConstructionActivator_Private_Static_get_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670971);
			ActivationServices.NativeMethodInfoPtr_Activate_Public_Static_IMessage_RemotingProxy_ConstructionCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670972);
			ActivationServices.NativeMethodInfoPtr_RemoteActivate_Public_Static_IMessage_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670973);
			ActivationServices.NativeMethodInfoPtr_CreateConstructionCall_Public_Static_ConstructionCall_Type_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670974);
			ActivationServices.NativeMethodInfoPtr_CreateInstanceFromMessage_Public_Static_IMessage_IConstructionCallMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670975);
			ActivationServices.NativeMethodInfoPtr_CreateProxyForType_Public_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670976);
			ActivationServices.NativeMethodInfoPtr_AllocateUninitializedClassInstance_Public_Static_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670977);
			ActivationServices.NativeMethodInfoPtr_EnableProxyActivation_Public_Static_Void_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActivationServices>.NativeClassPtr, 100670978);
		}

		// Token: 0x060036E8 RID: 14056 RVA: 0x0000215C File Offset: 0x0000035C
		public ActivationServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060036E9 RID: 14057 RVA: 0x00131D18 File Offset: 0x0012FF18
		// (set) Token: 0x060036EA RID: 14058 RVA: 0x00131D43 File Offset: 0x0012FF43
		public unsafe static IActivator _constructionActivator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ActivationServices.NativeFieldInfoPtr__constructionActivator, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActivationServices.NativeFieldInfoPtr__constructionActivator, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F6F RID: 12143
		private static readonly IntPtr NativeFieldInfoPtr__constructionActivator;

		// Token: 0x04002F70 RID: 12144
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstructionActivator_Private_Static_get_IActivator_0;

		// Token: 0x04002F71 RID: 12145
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Static_IMessage_RemotingProxy_ConstructionCall_0;

		// Token: 0x04002F72 RID: 12146
		private static readonly IntPtr NativeMethodInfoPtr_RemoteActivate_Public_Static_IMessage_IConstructionCallMessage_0;

		// Token: 0x04002F73 RID: 12147
		private static readonly IntPtr NativeMethodInfoPtr_CreateConstructionCall_Public_Static_ConstructionCall_Type_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002F74 RID: 12148
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstanceFromMessage_Public_Static_IMessage_IConstructionCallMessage_0;

		// Token: 0x04002F75 RID: 12149
		private static readonly IntPtr NativeMethodInfoPtr_CreateProxyForType_Public_Static_Object_Type_0;

		// Token: 0x04002F76 RID: 12150
		private static readonly IntPtr NativeMethodInfoPtr_AllocateUninitializedClassInstance_Public_Static_Object_Type_0;

		// Token: 0x04002F77 RID: 12151
		private static readonly IntPtr NativeMethodInfoPtr_EnableProxyActivation_Public_Static_Void_Type_Boolean_0;
	}
}
