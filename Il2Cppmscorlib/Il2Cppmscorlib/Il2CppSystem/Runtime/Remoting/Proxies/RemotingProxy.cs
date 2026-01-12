using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Proxies
{
	// Token: 0x02000444 RID: 1092
	public class RemotingProxy : RealProxy
	{
		// Token: 0x06003572 RID: 13682 RVA: 0x0012B1B0 File Offset: 0x001293B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321846, XrefRangeEnd = 1321854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RemotingProxy(Type type, ClientIdentity identity)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identity);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingProxy.NativeMethodInfoPtr__ctor_Internal_Void_Type_ClientIdentity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003573 RID: 13683 RVA: 0x0012B22C File Offset: 0x0012942C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1321859, RefRangeEnd = 1321861, XrefRangeStart = 1321854, XrefRangeEnd = 1321859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RemotingProxy(Type type, string activationUrl, Il2CppReferenceArray<Object> activationAttributes)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingProxy.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003574 RID: 13684 RVA: 0x0012B2C0 File Offset: 0x001294C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321861, XrefRangeEnd = 1321889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IMessage Invoke(IMessage request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RemotingProxy.NativeMethodInfoPtr_Invoke_Public_Virtual_IMessage_IMessage_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x06003575 RID: 13685 RVA: 0x0012B338 File Offset: 0x00129538
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1321918, RefRangeEnd = 1321919, XrefRangeStart = 1321889, XrefRangeEnd = 1321918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachIdentity(Identity identity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(identity);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingProxy.NativeMethodInfoPtr_AttachIdentity_Internal_Void_Identity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003576 RID: 13686 RVA: 0x0012B394 File Offset: 0x00129594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321919, XrefRangeEnd = 1321929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMessage ActivateRemoteObject(IMethodMessage request)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingProxy.NativeMethodInfoPtr_ActivateRemoteObject_Internal_IMessage_IMethodMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06003577 RID: 13687 RVA: 0x0012B404 File Offset: 0x00129604
		public unsafe virtual string TypeName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321929, XrefRangeEnd = 1321936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingProxy.NativeMethodInfoPtr_get_TypeName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003578 RID: 13688 RVA: 0x0012B450 File Offset: 0x00129650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321936, XrefRangeEnd = 1321949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanCastTo(Type fromType, Object o)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fromType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(o);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingProxy.NativeMethodInfoPtr_CanCastTo_Public_Virtual_Final_New_Boolean_Type_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003579 RID: 13689 RVA: 0x0012B4D0 File Offset: 0x001296D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1321949, XrefRangeEnd = 1321958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RemotingProxy.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600357A RID: 13690 RVA: 0x0012B520 File Offset: 0x00129720
		// Note: this type is marked as 'beforefieldinit'.
		static RemotingProxy()
		{
			Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Proxies", "RemotingProxy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr);
			RemotingProxy.NativeFieldInfoPtr__cache_GetTypeMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, "_cache_GetTypeMethod");
			RemotingProxy.NativeFieldInfoPtr__cache_GetHashCodeMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, "_cache_GetHashCodeMethod");
			RemotingProxy.NativeFieldInfoPtr__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, "_sink");
			RemotingProxy.NativeFieldInfoPtr__hasEnvoySink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, "_hasEnvoySink");
			RemotingProxy.NativeFieldInfoPtr__ctorCall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, "_ctorCall");
			RemotingProxy.NativeMethodInfoPtr__ctor_Internal_Void_Type_ClientIdentity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670807);
			RemotingProxy.NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670808);
			RemotingProxy.NativeMethodInfoPtr_Invoke_Public_Virtual_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670809);
			RemotingProxy.NativeMethodInfoPtr_AttachIdentity_Internal_Void_Identity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670810);
			RemotingProxy.NativeMethodInfoPtr_ActivateRemoteObject_Internal_IMessage_IMethodMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670811);
			RemotingProxy.NativeMethodInfoPtr_get_TypeName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670812);
			RemotingProxy.NativeMethodInfoPtr_CanCastTo_Public_Virtual_Final_New_Boolean_Type_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670813);
			RemotingProxy.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingProxy>.NativeClassPtr, 100670814);
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x0012B654 File Offset: 0x00129854
		public RemotingProxy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600357C RID: 13692 RVA: 0x0012B660 File Offset: 0x00129860
		// (set) Token: 0x0600357D RID: 13693 RVA: 0x0012B68B File Offset: 0x0012988B
		public unsafe static MethodInfo _cache_GetTypeMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingProxy.NativeFieldInfoPtr__cache_GetTypeMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingProxy.NativeFieldInfoPtr__cache_GetTypeMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600357E RID: 13694 RVA: 0x0012B6A0 File Offset: 0x001298A0
		// (set) Token: 0x0600357F RID: 13695 RVA: 0x0012B6CB File Offset: 0x001298CB
		public unsafe static MethodInfo _cache_GetHashCodeMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingProxy.NativeFieldInfoPtr__cache_GetHashCodeMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingProxy.NativeFieldInfoPtr__cache_GetHashCodeMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06003580 RID: 13696 RVA: 0x0012B6E0 File Offset: 0x001298E0
		// (set) Token: 0x06003581 RID: 13697 RVA: 0x0012B714 File Offset: 0x00129914
		public unsafe IMessageSink _sink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingProxy.NativeFieldInfoPtr__sink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingProxy.NativeFieldInfoPtr__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06003582 RID: 13698 RVA: 0x0012B73C File Offset: 0x0012993C
		// (set) Token: 0x06003583 RID: 13699 RVA: 0x0012B764 File Offset: 0x00129964
		public unsafe bool _hasEnvoySink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingProxy.NativeFieldInfoPtr__hasEnvoySink);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingProxy.NativeFieldInfoPtr__hasEnvoySink)) = value;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06003584 RID: 13700 RVA: 0x0012B788 File Offset: 0x00129988
		// (set) Token: 0x06003585 RID: 13701 RVA: 0x0012B7BC File Offset: 0x001299BC
		public unsafe ConstructionCall _ctorCall
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingProxy.NativeFieldInfoPtr__ctorCall);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructionCall>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemotingProxy.NativeFieldInfoPtr__ctorCall), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002E8E RID: 11918
		private static readonly IntPtr NativeFieldInfoPtr__cache_GetTypeMethod;

		// Token: 0x04002E8F RID: 11919
		private static readonly IntPtr NativeFieldInfoPtr__cache_GetHashCodeMethod;

		// Token: 0x04002E90 RID: 11920
		private static readonly IntPtr NativeFieldInfoPtr__sink;

		// Token: 0x04002E91 RID: 11921
		private static readonly IntPtr NativeFieldInfoPtr__hasEnvoySink;

		// Token: 0x04002E92 RID: 11922
		private static readonly IntPtr NativeFieldInfoPtr__ctorCall;

		// Token: 0x04002E93 RID: 11923
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_ClientIdentity_0;

		// Token: 0x04002E94 RID: 11924
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_String_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04002E95 RID: 11925
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_IMessage_IMessage_0;

		// Token: 0x04002E96 RID: 11926
		private static readonly IntPtr NativeMethodInfoPtr_AttachIdentity_Internal_Void_Identity_0;

		// Token: 0x04002E97 RID: 11927
		private static readonly IntPtr NativeMethodInfoPtr_ActivateRemoteObject_Internal_IMessage_IMethodMessage_0;

		// Token: 0x04002E98 RID: 11928
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04002E99 RID: 11929
		private static readonly IntPtr NativeMethodInfoPtr_CanCastTo_Public_Virtual_Final_New_Boolean_Type_Object_0;

		// Token: 0x04002E9A RID: 11930
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
