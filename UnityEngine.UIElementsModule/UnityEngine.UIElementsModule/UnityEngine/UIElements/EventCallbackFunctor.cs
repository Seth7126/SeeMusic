using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001D6 RID: 470
	public class EventCallbackFunctor<TEventType> : EventCallbackFunctorBase where TEventType : EventBase<TEventType>, new()
	{
		// Token: 0x06001954 RID: 6484 RVA: 0x000781E4 File Offset: 0x000763E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649571, XrefRangeEnd = 649575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackFunctor(EventCallback<TEventType> callback, CallbackPhase phase, InvokePolicy invokePolicy = InvokePolicy.Default)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref phase;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invokePolicy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackFunctor<TEventType>.NativeMethodInfoPtr__ctor_Public_Void_EventCallback_1_TEventType_CallbackPhase_InvokePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x0007826C File Offset: 0x0007646C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649575, XrefRangeEnd = 649584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Invoke(EventBase evt, PropagationPhase propagationPhase)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventCallbackFunctor<TEventType>.NativeMethodInfoPtr_Invoke_Public_Virtual_Void_EventBase_PropagationPhase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x000782E4 File Offset: 0x000764E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649584, XrefRangeEnd = 649585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsEquivalentTo(long eventTypeId, Delegate callback, CallbackPhase phase)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EventCallbackFunctor<TEventType>.NativeMethodInfoPtr_IsEquivalentTo_Public_Virtual_Boolean_Int64_Delegate_CallbackPhase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x0007837C File Offset: 0x0007657C
		// Note: this type is marked as 'beforefieldinit'.
		static EventCallbackFunctor()
		{
			Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventCallbackFunctor`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr);
			EventCallbackFunctor<TEventType>.NativeFieldInfoPtr_m_Callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr, "m_Callback");
			EventCallbackFunctor<TEventType>.NativeFieldInfoPtr_m_EventTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr, "m_EventTypeId");
			EventCallbackFunctor<TEventType>.NativeMethodInfoPtr__ctor_Public_Void_EventCallback_1_TEventType_CallbackPhase_InvokePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr, 100666190);
			EventCallbackFunctor<TEventType>.NativeMethodInfoPtr_Invoke_Public_Virtual_Void_EventBase_PropagationPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr, 100666191);
			EventCallbackFunctor<TEventType>.NativeMethodInfoPtr_IsEquivalentTo_Public_Virtual_Boolean_Int64_Delegate_CallbackPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackFunctor<TEventType>>.NativeClassPtr, 100666192);
		}

		// Token: 0x06001958 RID: 6488 RVA: 0x0007844B File Offset: 0x0007664B
		public EventCallbackFunctor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x00078454 File Offset: 0x00076654
		// (set) Token: 0x0600195A RID: 6490 RVA: 0x00078488 File Offset: 0x00076688
		public unsafe EventCallback<TEventType> m_Callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctor<TEventType>.NativeFieldInfoPtr_m_Callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallback<TEventType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctor<TEventType>.NativeFieldInfoPtr_m_Callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600195B RID: 6491 RVA: 0x000784B0 File Offset: 0x000766B0
		// (set) Token: 0x0600195C RID: 6492 RVA: 0x000784D8 File Offset: 0x000766D8
		public unsafe long m_EventTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctor<TEventType>.NativeFieldInfoPtr_m_EventTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackFunctor<TEventType>.NativeFieldInfoPtr_m_EventTypeId)) = value;
			}
		}

		// Token: 0x0400115F RID: 4447
		private static readonly IntPtr NativeFieldInfoPtr_m_Callback;

		// Token: 0x04001160 RID: 4448
		private static readonly IntPtr NativeFieldInfoPtr_m_EventTypeId;

		// Token: 0x04001161 RID: 4449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventCallback_1_TEventType_CallbackPhase_InvokePolicy_0;

		// Token: 0x04001162 RID: 4450
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_Void_EventBase_PropagationPhase_0;

		// Token: 0x04001163 RID: 4451
		private static readonly IntPtr NativeMethodInfoPtr_IsEquivalentTo_Public_Virtual_Boolean_Int64_Delegate_CallbackPhase_0;
	}
}
