using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D5 RID: 469
	public class EventCallbackFunctorBase : Object
	{
		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x00077DF8 File Offset: 0x00075FF8
		public unsafe CallbackPhase phase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackFunctorBase.NativeMethodInfoPtr_get_phase_Public_get_CallbackPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x00077E48 File Offset: 0x00076048
		public unsafe InvokePolicy invokePolicy
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackFunctorBase.NativeMethodInfoPtr_get_invokePolicy_Public_get_InvokePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x00077E98 File Offset: 0x00076098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649569, RefRangeEnd = 649570, XrefRangeStart = 649568, XrefRangeEnd = 649569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackFunctorBase(CallbackPhase phase, InvokePolicy invokePolicy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invokePolicy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackFunctorBase.NativeMethodInfoPtr__ctor_Protected_Void_CallbackPhase_InvokePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x00077F08 File Offset: 0x00076108
		[CallerCount(0)]
		public unsafe virtual void Invoke(EventBase evt, PropagationPhase propagationPhase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref propagationPhase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventCallbackFunctorBase.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_EventBase_PropagationPhase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x00077F80 File Offset: 0x00076180
		[CallerCount(0)]
		public unsafe virtual bool IsEquivalentTo(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventTypeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref phase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventCallbackFunctorBase.NativeMethodInfoPtr_IsEquivalentTo_Public_Abstract_Virtual_New_Boolean_Int64_Delegate_CallbackPhase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x00078018 File Offset: 0x00076218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649570, RefRangeEnd = 649571, XrefRangeStart = 649570, XrefRangeEnd = 649570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PhaseMatches(PropagationPhase propagationPhase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref propagationPhase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackFunctorBase.NativeMethodInfoPtr_PhaseMatches_Protected_Boolean_PropagationPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x0007807C File Offset: 0x0007627C
		// Note: this type is marked as 'beforefieldinit'.
		static EventCallbackFunctorBase()
		{
			Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventCallbackFunctorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr);
			EventCallbackFunctorBase.NativeFieldInfoPtr_field_Private_CallbackPhase_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, "<phase>k__BackingField");
			EventCallbackFunctorBase.NativeFieldInfoPtr_field_Private_InvokePolicy_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, "<invokePolicy>k__BackingField");
			EventCallbackFunctorBase.NativeMethodInfoPtr_get_phase_Public_get_CallbackPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, 100666184);
			EventCallbackFunctorBase.NativeMethodInfoPtr_get_invokePolicy_Public_get_InvokePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, 100666185);
			EventCallbackFunctorBase.NativeMethodInfoPtr__ctor_Protected_Void_CallbackPhase_InvokePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, 100666186);
			EventCallbackFunctorBase.NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_EventBase_PropagationPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, 100666187);
			EventCallbackFunctorBase.NativeMethodInfoPtr_IsEquivalentTo_Public_Abstract_Virtual_New_Boolean_Int64_Delegate_CallbackPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, 100666188);
			EventCallbackFunctorBase.NativeMethodInfoPtr_PhaseMatches_Protected_Boolean_PropagationPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctorBase>.NativeClassPtr, 100666189);
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventCallbackFunctorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x0007814C File Offset: 0x0007634C
		// (set) Token: 0x06001951 RID: 6481 RVA: 0x00078174 File Offset: 0x00076374
		public unsafe CallbackPhase field_Private_CallbackPhase_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctorBase.NativeFieldInfoPtr_field_Private_CallbackPhase_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctorBase.NativeFieldInfoPtr_field_Private_CallbackPhase_0)) = value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x00078198 File Offset: 0x00076398
		// (set) Token: 0x06001953 RID: 6483 RVA: 0x000781C0 File Offset: 0x000763C0
		public unsafe InvokePolicy field_Private_InvokePolicy_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctorBase.NativeFieldInfoPtr_field_Private_InvokePolicy_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctorBase.NativeFieldInfoPtr_field_Private_InvokePolicy_0)) = value;
			}
		}

		// Token: 0x04001157 RID: 4439
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CallbackPhase_0;

		// Token: 0x04001158 RID: 4440
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_InvokePolicy_0;

		// Token: 0x04001159 RID: 4441
		private static readonly IntPtr NativeMethodInfoPtr_get_phase_Public_get_CallbackPhase_0;

		// Token: 0x0400115A RID: 4442
		private static readonly IntPtr NativeMethodInfoPtr_get_invokePolicy_Public_get_InvokePolicy_0;

		// Token: 0x0400115B RID: 4443
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_CallbackPhase_InvokePolicy_0;

		// Token: 0x0400115C RID: 4444
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Abstract_Virtual_New_Void_EventBase_PropagationPhase_0;

		// Token: 0x0400115D RID: 4445
		private static readonly IntPtr NativeMethodInfoPtr_IsEquivalentTo_Public_Abstract_Virtual_New_Boolean_Int64_Delegate_CallbackPhase_0;

		// Token: 0x0400115E RID: 4446
		private static readonly IntPtr NativeMethodInfoPtr_PhaseMatches_Protected_Boolean_PropagationPhase_0;
	}
}
