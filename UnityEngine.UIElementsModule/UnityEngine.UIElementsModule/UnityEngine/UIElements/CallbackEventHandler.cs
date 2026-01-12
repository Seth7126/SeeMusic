using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E0 RID: 480
	public class CallbackEventHandler : Object
	{
		// Token: 0x06001997 RID: 6551 RVA: 0x000797A8 File Offset: 0x000779A8
		[CallerCount(94)]
		[CachedScanResults(RefRangeStart = 649771, RefRangeEnd = 649865, XrefRangeStart = 649766, XrefRangeEnd = 649771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCallback<TEventType>(EventCallback<TEventType> callback, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTrickleDown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.MethodInfoStoreGeneric_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0<TEventType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x00079814 File Offset: 0x00077A14
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 649871, RefRangeEnd = 649880, XrefRangeStart = 649865, XrefRangeEnd = 649871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCallback<TEventType>(EventCallback<TEventType> callback, InvokePolicy invokePolicy, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invokePolicy;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTrickleDown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.MethodInfoStoreGeneric_RegisterCallback_Internal_Void_EventCallback_1_TEventType_InvokePolicy_TrickleDown_0<TEventType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x00079894 File Offset: 0x00077A94
		[CallerCount(52)]
		[CachedScanResults(RefRangeStart = 649880, RefRangeEnd = 649932, XrefRangeStart = 649880, XrefRangeEnd = 649880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterCallback<TEventType>(EventCallback<TEventType> callback, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTrickleDown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.MethodInfoStoreGeneric_UnregisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0<TEventType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x00079900 File Offset: 0x00077B00
		[CallerCount(0)]
		public unsafe virtual void SendEvent(EventBase e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_SendEvent_Public_Abstract_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x00079964 File Offset: 0x00077B64
		[CallerCount(0)]
		public unsafe virtual void SendEvent(EventBase e, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_SendEvent_Internal_Abstract_Virtual_New_Void_EventBase_DispatchMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x000799DC File Offset: 0x00077BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649932, XrefRangeEnd = 649933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleEventAtTargetPhase(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.NativeMethodInfoPtr_HandleEventAtTargetPhase_Internal_Void_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00079A38 File Offset: 0x00077C38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649953, RefRangeEnd = 649955, XrefRangeStart = 649933, XrefRangeEnd = 649953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void HandleEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_HandleEvent_Public_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x00079A9C File Offset: 0x00077C9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649955, RefRangeEnd = 649956, XrefRangeStart = 649955, XrefRangeEnd = 649955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasTrickleDownHandlers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.NativeMethodInfoPtr_HasTrickleDownHandlers_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x00079AEC File Offset: 0x00077CEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649956, RefRangeEnd = 649957, XrefRangeStart = 649956, XrefRangeEnd = 649956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasBubbleUpHandlers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.NativeMethodInfoPtr_HasBubbleUpHandlers_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00079B3C File Offset: 0x00077D3C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x00079BA0 File Offset: 0x00077DA0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00079C04 File Offset: 0x00077E04
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteDefaultActionDisabledAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionDisabledAtTarget_Internal_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00079C68 File Offset: 0x00077E68
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteDefaultActionDisabled(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionDisabled_Internal_Virtual_New_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x00079CCC File Offset: 0x00077ECC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallbackEventHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallbackEventHandler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x00079D18 File Offset: 0x00077F18
		// Note: this type is marked as 'beforefieldinit'.
		static CallbackEventHandler()
		{
			Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "CallbackEventHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr);
			CallbackEventHandler.NativeFieldInfoPtr_m_CallbackRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, "m_CallbackRegistry");
			CallbackEventHandler.NativeMethodInfoPtr_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666224);
			CallbackEventHandler.NativeMethodInfoPtr_RegisterCallback_Internal_Void_EventCallback_1_TEventType_InvokePolicy_TrickleDown_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666225);
			CallbackEventHandler.NativeMethodInfoPtr_UnregisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666226);
			CallbackEventHandler.NativeMethodInfoPtr_SendEvent_Public_Abstract_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666227);
			CallbackEventHandler.NativeMethodInfoPtr_SendEvent_Internal_Abstract_Virtual_New_Void_EventBase_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666228);
			CallbackEventHandler.NativeMethodInfoPtr_HandleEventAtTargetPhase_Internal_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666229);
			CallbackEventHandler.NativeMethodInfoPtr_HandleEvent_Public_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666230);
			CallbackEventHandler.NativeMethodInfoPtr_HasTrickleDownHandlers_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666231);
			CallbackEventHandler.NativeMethodInfoPtr_HasBubbleUpHandlers_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666232);
			CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666233);
			CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666234);
			CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionDisabledAtTarget_Internal_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666235);
			CallbackEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionDisabled_Internal_Virtual_New_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666236);
			CallbackEventHandler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr, 100666237);
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x000022B4 File Offset: 0x000004B4
		public CallbackEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x060019A7 RID: 6567 RVA: 0x00079E74 File Offset: 0x00078074
		// (set) Token: 0x060019A8 RID: 6568 RVA: 0x00079EA8 File Offset: 0x000780A8
		public unsafe EventCallbackRegistry m_CallbackRegistry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallbackEventHandler.NativeFieldInfoPtr_m_CallbackRegistry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallbackRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallbackEventHandler.NativeFieldInfoPtr_m_CallbackRegistry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001195 RID: 4501
		private static readonly IntPtr NativeFieldInfoPtr_m_CallbackRegistry;

		// Token: 0x04001196 RID: 4502
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0;

		// Token: 0x04001197 RID: 4503
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallback_Internal_Void_EventCallback_1_TEventType_InvokePolicy_TrickleDown_0;

		// Token: 0x04001198 RID: 4504
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0;

		// Token: 0x04001199 RID: 4505
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Public_Abstract_Virtual_New_Void_EventBase_0;

		// Token: 0x0400119A RID: 4506
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Internal_Abstract_Virtual_New_Void_EventBase_DispatchMode_0;

		// Token: 0x0400119B RID: 4507
		private static readonly IntPtr NativeMethodInfoPtr_HandleEventAtTargetPhase_Internal_Void_EventBase_0;

		// Token: 0x0400119C RID: 4508
		private static readonly IntPtr NativeMethodInfoPtr_HandleEvent_Public_Virtual_New_Void_EventBase_0;

		// Token: 0x0400119D RID: 4509
		private static readonly IntPtr NativeMethodInfoPtr_HasTrickleDownHandlers_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400119E RID: 4510
		private static readonly IntPtr NativeMethodInfoPtr_HasBubbleUpHandlers_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400119F RID: 4511
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Protected_Virtual_New_Void_EventBase_0;

		// Token: 0x040011A0 RID: 4512
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_New_Void_EventBase_0;

		// Token: 0x040011A1 RID: 4513
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionDisabledAtTarget_Internal_Virtual_New_Void_EventBase_0;

		// Token: 0x040011A2 RID: 4514
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionDisabled_Internal_Virtual_New_Void_EventBase_0;

		// Token: 0x040011A3 RID: 4515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x020001E1 RID: 481
		private sealed class MethodInfoStoreGeneric_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0<TEventType>
		{
			// Token: 0x040011A4 RID: 4516
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallbackEventHandler.NativeMethodInfoPtr_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0, Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) }))));
		}

		// Token: 0x020001E2 RID: 482
		private sealed class MethodInfoStoreGeneric_RegisterCallback_Internal_Void_EventCallback_1_TEventType_InvokePolicy_TrickleDown_0<TEventType>
		{
			// Token: 0x040011A5 RID: 4517
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallbackEventHandler.NativeMethodInfoPtr_RegisterCallback_Internal_Void_EventCallback_1_TEventType_InvokePolicy_TrickleDown_0, Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) }))));
		}

		// Token: 0x020001E3 RID: 483
		private sealed class MethodInfoStoreGeneric_UnregisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0<TEventType>
		{
			// Token: 0x040011A6 RID: 4518
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallbackEventHandler.NativeMethodInfoPtr_UnregisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_0, Il2CppClassPointerStore<CallbackEventHandler>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) }))));
		}
	}
}
