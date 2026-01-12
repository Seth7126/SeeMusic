using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Remoting.Activation;
using Il2CppSystem.Runtime.Remoting.Proxies;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200048B RID: 1163
	[Serializable]
	public class ConstructionCall : MethodCall
	{
		// Token: 0x06003847 RID: 14407 RVA: 0x001380B8 File Offset: 0x001362B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325064, XrefRangeEnd = 1325067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstructionCall(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x0013811C File Offset: 0x0013631C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325067, XrefRangeEnd = 1325068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConstructionCall(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x0013819C File Offset: 0x0013639C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325068, XrefRangeEnd = 1325076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InitDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstructionCall.NativeMethodInfoPtr_InitDictionary_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x0600384A RID: 14410 RVA: 0x001381EC File Offset: 0x001363EC
		// (set) Token: 0x0600384B RID: 14411 RVA: 0x0013823C File Offset: 0x0013643C
		public unsafe bool IsContextOk
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_IsContextOk_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_set_IsContextOk_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x0600384C RID: 14412 RVA: 0x00138290 File Offset: 0x00136490
		public unsafe virtual Type ActivationType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325076, XrefRangeEnd = 1325088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_ActivationType_Public_Virtual_Final_New_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x0600384D RID: 14413 RVA: 0x001382E8 File Offset: 0x001364E8
		public unsafe virtual string ActivationTypeName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_ActivationTypeName_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x0600384E RID: 14414 RVA: 0x00138334 File Offset: 0x00136534
		// (set) Token: 0x0600384F RID: 14415 RVA: 0x0013838C File Offset: 0x0013658C
		public unsafe virtual IActivator Activator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_Activator_Public_Virtual_Final_New_get_IActivator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_set_Activator_Public_Virtual_Final_New_set_Void_IActivator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06003850 RID: 14416 RVA: 0x001383E8 File Offset: 0x001365E8
		public unsafe virtual Il2CppReferenceArray<Object> CallSiteActivationAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_CallSiteActivationAttributes_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x00138440 File Offset: 0x00136640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetActivationAttributes(Il2CppReferenceArray<Object> attributes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_SetActivationAttributes_Internal_Void_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06003852 RID: 14418 RVA: 0x0013849C File Offset: 0x0013669C
		public unsafe virtual IList ContextProperties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325088, XrefRangeEnd = 1325093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_ContextProperties_Public_Virtual_Final_New_get_IList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList>(intPtr3) : null;
			}
		}

		// Token: 0x06003853 RID: 14419 RVA: 0x001384F4 File Offset: 0x001366F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325093, XrefRangeEnd = 1325150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InitMethodProperty(string key, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstructionCall.NativeMethodInfoPtr_InitMethodProperty_Internal_Virtual_Void_String_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003854 RID: 14420 RVA: 0x00138570 File Offset: 0x00136770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325150, XrefRangeEnd = 1325170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void GetObjectData(SerializationInfo info, StreamingContext context)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstructionCall.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06003855 RID: 14421 RVA: 0x001385F4 File Offset: 0x001367F4
		public unsafe override IDictionary Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1325170, XrefRangeEnd = 1325171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ConstructionCall.NativeMethodInfoPtr_get_Properties_Public_Virtual_get_IDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06003856 RID: 14422 RVA: 0x00138658 File Offset: 0x00136858
		// (set) Token: 0x06003857 RID: 14423 RVA: 0x001386B0 File Offset: 0x001368B0
		public unsafe RemotingProxy SourceProxy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_get_SourceProxy_Internal_get_RemotingProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RemotingProxy>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstructionCall.NativeMethodInfoPtr_set_SourceProxy_Internal_set_Void_RemotingProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003858 RID: 14424 RVA: 0x0013870C File Offset: 0x0013690C
		// Note: this type is marked as 'beforefieldinit'.
		static ConstructionCall()
		{
			Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "ConstructionCall");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr);
			ConstructionCall.NativeFieldInfoPtr__activator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_activator");
			ConstructionCall.NativeFieldInfoPtr__activationAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_activationAttributes");
			ConstructionCall.NativeFieldInfoPtr__contextProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_contextProperties");
			ConstructionCall.NativeFieldInfoPtr__activationType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_activationType");
			ConstructionCall.NativeFieldInfoPtr__activationTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_activationTypeName");
			ConstructionCall.NativeFieldInfoPtr__isContextOk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_isContextOk");
			ConstructionCall.NativeFieldInfoPtr__sourceProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, "_sourceProxy");
			ConstructionCall.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671117);
			ConstructionCall.NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671118);
			ConstructionCall.NativeMethodInfoPtr_InitDictionary_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671119);
			ConstructionCall.NativeMethodInfoPtr_get_IsContextOk_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671120);
			ConstructionCall.NativeMethodInfoPtr_set_IsContextOk_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671121);
			ConstructionCall.NativeMethodInfoPtr_get_ActivationType_Public_Virtual_Final_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671122);
			ConstructionCall.NativeMethodInfoPtr_get_ActivationTypeName_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671123);
			ConstructionCall.NativeMethodInfoPtr_get_Activator_Public_Virtual_Final_New_get_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671124);
			ConstructionCall.NativeMethodInfoPtr_set_Activator_Public_Virtual_Final_New_set_Void_IActivator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671125);
			ConstructionCall.NativeMethodInfoPtr_get_CallSiteActivationAttributes_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671126);
			ConstructionCall.NativeMethodInfoPtr_SetActivationAttributes_Internal_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671127);
			ConstructionCall.NativeMethodInfoPtr_get_ContextProperties_Public_Virtual_Final_New_get_IList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671128);
			ConstructionCall.NativeMethodInfoPtr_InitMethodProperty_Internal_Virtual_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671129);
			ConstructionCall.NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671130);
			ConstructionCall.NativeMethodInfoPtr_get_Properties_Public_Virtual_get_IDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671131);
			ConstructionCall.NativeMethodInfoPtr_get_SourceProxy_Internal_get_RemotingProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671132);
			ConstructionCall.NativeMethodInfoPtr_set_SourceProxy_Internal_set_Void_RemotingProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstructionCall>.NativeClassPtr, 100671133);
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x0013891C File Offset: 0x00136B1C
		public ConstructionCall(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x0600385A RID: 14426 RVA: 0x00138928 File Offset: 0x00136B28
		// (set) Token: 0x0600385B RID: 14427 RVA: 0x0013895C File Offset: 0x00136B5C
		public unsafe IActivator _activator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IActivator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x0600385C RID: 14428 RVA: 0x00138984 File Offset: 0x00136B84
		// (set) Token: 0x0600385D RID: 14429 RVA: 0x001389B8 File Offset: 0x00136BB8
		public unsafe Il2CppReferenceArray<Object> _activationAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activationAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activationAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x0600385E RID: 14430 RVA: 0x001389E0 File Offset: 0x00136BE0
		// (set) Token: 0x0600385F RID: 14431 RVA: 0x00138A14 File Offset: 0x00136C14
		public unsafe IList _contextProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__contextProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__contextProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x06003860 RID: 14432 RVA: 0x00138A3C File Offset: 0x00136C3C
		// (set) Token: 0x06003861 RID: 14433 RVA: 0x00138A70 File Offset: 0x00136C70
		public unsafe Type _activationType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activationType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activationType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x06003862 RID: 14434 RVA: 0x00138A98 File Offset: 0x00136C98
		// (set) Token: 0x06003863 RID: 14435 RVA: 0x00138AC1 File Offset: 0x00136CC1
		public unsafe string _activationTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activationTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__activationTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x06003864 RID: 14436 RVA: 0x00138AE8 File Offset: 0x00136CE8
		// (set) Token: 0x06003865 RID: 14437 RVA: 0x00138B10 File Offset: 0x00136D10
		public unsafe bool _isContextOk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__isContextOk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__isContextOk)) = value;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06003866 RID: 14438 RVA: 0x00138B34 File Offset: 0x00136D34
		// (set) Token: 0x06003867 RID: 14439 RVA: 0x00138B68 File Offset: 0x00136D68
		public unsafe RemotingProxy _sourceProxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__sourceProxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RemotingProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConstructionCall.NativeFieldInfoPtr__sourceProxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003050 RID: 12368
		private static readonly IntPtr NativeFieldInfoPtr__activator;

		// Token: 0x04003051 RID: 12369
		private static readonly IntPtr NativeFieldInfoPtr__activationAttributes;

		// Token: 0x04003052 RID: 12370
		private static readonly IntPtr NativeFieldInfoPtr__contextProperties;

		// Token: 0x04003053 RID: 12371
		private static readonly IntPtr NativeFieldInfoPtr__activationType;

		// Token: 0x04003054 RID: 12372
		private static readonly IntPtr NativeFieldInfoPtr__activationTypeName;

		// Token: 0x04003055 RID: 12373
		private static readonly IntPtr NativeFieldInfoPtr__isContextOk;

		// Token: 0x04003056 RID: 12374
		private static readonly IntPtr NativeFieldInfoPtr__sourceProxy;

		// Token: 0x04003057 RID: 12375
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;

		// Token: 0x04003058 RID: 12376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003059 RID: 12377
		private static readonly IntPtr NativeMethodInfoPtr_InitDictionary_Internal_Virtual_Void_0;

		// Token: 0x0400305A RID: 12378
		private static readonly IntPtr NativeMethodInfoPtr_get_IsContextOk_Internal_get_Boolean_0;

		// Token: 0x0400305B RID: 12379
		private static readonly IntPtr NativeMethodInfoPtr_set_IsContextOk_Internal_set_Void_Boolean_0;

		// Token: 0x0400305C RID: 12380
		private static readonly IntPtr NativeMethodInfoPtr_get_ActivationType_Public_Virtual_Final_New_get_Type_0;

		// Token: 0x0400305D RID: 12381
		private static readonly IntPtr NativeMethodInfoPtr_get_ActivationTypeName_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400305E RID: 12382
		private static readonly IntPtr NativeMethodInfoPtr_get_Activator_Public_Virtual_Final_New_get_IActivator_0;

		// Token: 0x0400305F RID: 12383
		private static readonly IntPtr NativeMethodInfoPtr_set_Activator_Public_Virtual_Final_New_set_Void_IActivator_0;

		// Token: 0x04003060 RID: 12384
		private static readonly IntPtr NativeMethodInfoPtr_get_CallSiteActivationAttributes_Public_Virtual_Final_New_get_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003061 RID: 12385
		private static readonly IntPtr NativeMethodInfoPtr_SetActivationAttributes_Internal_Void_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04003062 RID: 12386
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextProperties_Public_Virtual_Final_New_get_IList_0;

		// Token: 0x04003063 RID: 12387
		private static readonly IntPtr NativeMethodInfoPtr_InitMethodProperty_Internal_Virtual_Void_String_Object_0;

		// Token: 0x04003064 RID: 12388
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04003065 RID: 12389
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_Virtual_get_IDictionary_0;

		// Token: 0x04003066 RID: 12390
		private static readonly IntPtr NativeMethodInfoPtr_get_SourceProxy_Internal_get_RemotingProxy_0;

		// Token: 0x04003067 RID: 12391
		private static readonly IntPtr NativeMethodInfoPtr_set_SourceProxy_Internal_set_Void_RemotingProxy_0;
	}
}
