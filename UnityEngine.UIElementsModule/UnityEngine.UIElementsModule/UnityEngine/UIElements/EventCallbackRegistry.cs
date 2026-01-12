using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x020001DC RID: 476
	public class EventCallbackRegistry : Object
	{
		// Token: 0x0600197B RID: 6523 RVA: 0x00078EC8 File Offset: 0x000770C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 649689, RefRangeEnd = 649693, XrefRangeStart = 649679, XrefRangeEnd = 649689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventCallbackList GetCallbackList(EventCallbackList initializer = null)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_GetCallbackList_Private_Static_EventCallbackList_EventCallbackList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventCallbackList>(intPtr3) : null;
			}
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x00078F28 File Offset: 0x00077128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649703, RefRangeEnd = 649705, XrefRangeStart = 649693, XrefRangeEnd = 649703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseCallbackList(EventCallbackList toRelease)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toRelease);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_ReleaseCallbackList_Private_Static_Void_EventCallbackList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x00078F74 File Offset: 0x00077174
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649706, RefRangeEnd = 649708, XrefRangeStart = 649705, XrefRangeEnd = 649706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackRegistry()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x00078FC0 File Offset: 0x000771C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649713, RefRangeEnd = 649714, XrefRangeStart = 649708, XrefRangeEnd = 649713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackList GetCallbackListForWriting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_GetCallbackListForWriting_Private_EventCallbackList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventCallbackList>(intPtr3) : null;
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x00079018 File Offset: 0x00077218
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649714, RefRangeEnd = 649715, XrefRangeStart = 649714, XrefRangeEnd = 649714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventCallbackList GetCallbackListForReading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_GetCallbackListForReading_Private_EventCallbackList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventCallbackList>(intPtr3) : null;
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00079070 File Offset: 0x00077270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 649737, RefRangeEnd = 649738, XrefRangeStart = 649715, XrefRangeEnd = 649737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UnregisterCallback(long eventTypeId, Delegate callback, TrickleDown useTrickleDown)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventTypeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTrickleDown;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_UnregisterCallback_Private_Boolean_Int64_Delegate_TrickleDown_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00079100 File Offset: 0x00077300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649738, XrefRangeEnd = 649746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCallback<TEventType>(EventCallback<TEventType> callback, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown, InvokePolicy invokePolicy = InvokePolicy.Default) where TEventType : EventBase<TEventType>, new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTrickleDown;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invokePolicy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.MethodInfoStoreGeneric_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_InvokePolicy_0<TEventType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x00079180 File Offset: 0x00077380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 649746, XrefRangeEnd = 649749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UnregisterCallback<TEventType>(EventCallback<TEventType> callback, TrickleDown useTrickleDown = TrickleDown.NoTrickleDown) where TEventType : EventBase<TEventType>, new()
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.MethodInfoStoreGeneric_UnregisterCallback_Public_Boolean_EventCallback_1_TEventType_TrickleDown_0<TEventType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001983 RID: 6531 RVA: 0x000791FC File Offset: 0x000773FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649764, RefRangeEnd = 649766, XrefRangeStart = 649749, XrefRangeEnd = 649764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeCallbacks(EventBase evt, PropagationPhase propagationPhase)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_InvokeCallbacks_Public_Void_EventBase_PropagationPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001984 RID: 6532 RVA: 0x00079268 File Offset: 0x00077468
		[CallerCount(0)]
		public unsafe bool HasTrickleDownHandlers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_HasTrickleDownHandlers_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x000792B8 File Offset: 0x000774B8
		[CallerCount(0)]
		public unsafe bool HasBubbleHandlers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventCallbackRegistry.NativeMethodInfoPtr_HasBubbleHandlers_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001986 RID: 6534 RVA: 0x00079308 File Offset: 0x00077508
		// Note: this type is marked as 'beforefieldinit'.
		static EventCallbackRegistry()
		{
			Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventCallbackRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr);
			EventCallbackRegistry.NativeFieldInfoPtr_s_ListPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, "s_ListPool");
			EventCallbackRegistry.NativeFieldInfoPtr_m_Callbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, "m_Callbacks");
			EventCallbackRegistry.NativeFieldInfoPtr_m_TemporaryCallbacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, "m_TemporaryCallbacks");
			EventCallbackRegistry.NativeFieldInfoPtr_m_IsInvoking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, "m_IsInvoking");
			EventCallbackRegistry.NativeMethodInfoPtr_GetCallbackList_Private_Static_EventCallbackList_EventCallbackList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666210);
			EventCallbackRegistry.NativeMethodInfoPtr_ReleaseCallbackList_Private_Static_Void_EventCallbackList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666211);
			EventCallbackRegistry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666212);
			EventCallbackRegistry.NativeMethodInfoPtr_GetCallbackListForWriting_Private_EventCallbackList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666213);
			EventCallbackRegistry.NativeMethodInfoPtr_GetCallbackListForReading_Private_EventCallbackList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666214);
			EventCallbackRegistry.NativeMethodInfoPtr_UnregisterCallback_Private_Boolean_Int64_Delegate_TrickleDown_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666215);
			EventCallbackRegistry.NativeMethodInfoPtr_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_InvokePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666216);
			EventCallbackRegistry.NativeMethodInfoPtr_UnregisterCallback_Public_Boolean_EventCallback_1_TEventType_TrickleDown_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666217);
			EventCallbackRegistry.NativeMethodInfoPtr_InvokeCallbacks_Public_Void_EventBase_PropagationPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666218);
			EventCallbackRegistry.NativeMethodInfoPtr_HasTrickleDownHandlers_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666219);
			EventCallbackRegistry.NativeMethodInfoPtr_HasBubbleHandlers_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr, 100666220);
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventCallbackRegistry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06001988 RID: 6536 RVA: 0x00079464 File Offset: 0x00077664
		// (set) Token: 0x06001989 RID: 6537 RVA: 0x0007948F File Offset: 0x0007768F
		public unsafe static EventCallbackListPool s_ListPool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventCallbackRegistry.NativeFieldInfoPtr_s_ListPool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallbackListPool>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventCallbackRegistry.NativeFieldInfoPtr_s_ListPool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x0600198A RID: 6538 RVA: 0x000794A4 File Offset: 0x000776A4
		// (set) Token: 0x0600198B RID: 6539 RVA: 0x000794D8 File Offset: 0x000776D8
		public unsafe EventCallbackList m_Callbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackRegistry.NativeFieldInfoPtr_m_Callbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallbackList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackRegistry.NativeFieldInfoPtr_m_Callbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x0600198C RID: 6540 RVA: 0x00079500 File Offset: 0x00077700
		// (set) Token: 0x0600198D RID: 6541 RVA: 0x00079534 File Offset: 0x00077734
		public unsafe EventCallbackList m_TemporaryCallbacks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackRegistry.NativeFieldInfoPtr_m_TemporaryCallbacks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallbackList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackRegistry.NativeFieldInfoPtr_m_TemporaryCallbacks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x0600198E RID: 6542 RVA: 0x0007955C File Offset: 0x0007775C
		// (set) Token: 0x0600198F RID: 6543 RVA: 0x00079584 File Offset: 0x00077784
		public unsafe int m_IsInvoking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackRegistry.NativeFieldInfoPtr_m_IsInvoking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventCallbackRegistry.NativeFieldInfoPtr_m_IsInvoking)) = value;
			}
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x000795A8 File Offset: 0x000777A8
		public bool ShouldRegisterCallback(long eventTypeId, Delegate callback, CallbackPhase phase)
		{
			bool flag = callback == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				EventCallbackList callbackListForReading = this.GetCallbackListForReading();
				bool flag3 = callbackListForReading != null;
				flag2 = !flag3 || !callbackListForReading.Contains(eventTypeId, callback, phase);
			}
			return flag2;
		}

		// Token: 0x04001182 RID: 4482
		private static readonly IntPtr NativeFieldInfoPtr_s_ListPool;

		// Token: 0x04001183 RID: 4483
		private static readonly IntPtr NativeFieldInfoPtr_m_Callbacks;

		// Token: 0x04001184 RID: 4484
		private static readonly IntPtr NativeFieldInfoPtr_m_TemporaryCallbacks;

		// Token: 0x04001185 RID: 4485
		private static readonly IntPtr NativeFieldInfoPtr_m_IsInvoking;

		// Token: 0x04001186 RID: 4486
		private static readonly IntPtr NativeMethodInfoPtr_GetCallbackList_Private_Static_EventCallbackList_EventCallbackList_0;

		// Token: 0x04001187 RID: 4487
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseCallbackList_Private_Static_Void_EventCallbackList_0;

		// Token: 0x04001188 RID: 4488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001189 RID: 4489
		private static readonly IntPtr NativeMethodInfoPtr_GetCallbackListForWriting_Private_EventCallbackList_0;

		// Token: 0x0400118A RID: 4490
		private static readonly IntPtr NativeMethodInfoPtr_GetCallbackListForReading_Private_EventCallbackList_0;

		// Token: 0x0400118B RID: 4491
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallback_Private_Boolean_Int64_Delegate_TrickleDown_0;

		// Token: 0x0400118C RID: 4492
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_InvokePolicy_0;

		// Token: 0x0400118D RID: 4493
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallback_Public_Boolean_EventCallback_1_TEventType_TrickleDown_0;

		// Token: 0x0400118E RID: 4494
		private static readonly IntPtr NativeMethodInfoPtr_InvokeCallbacks_Public_Void_EventBase_PropagationPhase_0;

		// Token: 0x0400118F RID: 4495
		private static readonly IntPtr NativeMethodInfoPtr_HasTrickleDownHandlers_Public_Boolean_0;

		// Token: 0x04001190 RID: 4496
		private static readonly IntPtr NativeMethodInfoPtr_HasBubbleHandlers_Public_Boolean_0;

		// Token: 0x020001DD RID: 477
		private sealed class MethodInfoStoreGeneric_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_InvokePolicy_0<TEventType>
		{
			// Token: 0x04001191 RID: 4497
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventCallbackRegistry.NativeMethodInfoPtr_RegisterCallback_Public_Void_EventCallback_1_TEventType_TrickleDown_InvokePolicy_0, Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) }))));
		}

		// Token: 0x020001DE RID: 478
		private sealed class MethodInfoStoreGeneric_UnregisterCallback_Public_Boolean_EventCallback_1_TEventType_TrickleDown_0<TEventType>
		{
			// Token: 0x04001192 RID: 4498
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(EventCallbackRegistry.NativeMethodInfoPtr_UnregisterCallback_Public_Boolean_EventCallback_1_TEventType_TrickleDown_0, Il2CppClassPointerStore<EventCallbackRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEventType>.NativeClassPtr)) }))));
		}
	}
}
