using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002B RID: 43
	public sealed class EventDispatcher : Object
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00009C88 File Offset: 0x00007E88
		public unsafe PointerDispatchState pointerState
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_get_pointerState_Internal_get_PointerDispatchState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerDispatchState>(intPtr3) : null;
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00009CE0 File Offset: 0x00007EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622070, RefRangeEnd = 622071, XrefRangeStart = 622066, XrefRangeEnd = 622070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventDispatcher CreateForRuntime(IList<IEventDispatchingStrategy> strategies)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(strategies);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_CreateForRuntime_Internal_Static_EventDispatcher_IList_1_IEventDispatchingStrategy_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr3) : null;
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00009D40 File Offset: 0x00007F40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622129, RefRangeEnd = 622130, XrefRangeStart = 622071, XrefRangeEnd = 622129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventDispatcher(IList<IEventDispatchingStrategy> strategies)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(strategies);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr__ctor_Private_Void_IList_1_IEventDispatchingStrategy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00009DA4 File Offset: 0x00007FA4
		public unsafe bool dispatchImmediately
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_get_dispatchImmediately_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x00009DF4 File Offset: 0x00007FF4
		public unsafe bool processingEvents
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_set_processingEvents_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x00009E48 File Offset: 0x00008048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622130, XrefRangeEnd = 622144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispatch(EventBase evt, IPanel panel, DispatchMode dispatchMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_Dispatch_Internal_Void_EventBase_IPanel_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00009ECC File Offset: 0x000080CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622144, RefRangeEnd = 622145, XrefRangeStart = 622144, XrefRangeEnd = 622144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseGate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_CloseGate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00009F10 File Offset: 0x00008110
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622150, RefRangeEnd = 622152, XrefRangeStart = 622145, XrefRangeEnd = 622150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OpenGate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_OpenGate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00009F54 File Offset: 0x00008154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 622175, RefRangeEnd = 622177, XrefRangeStart = 622152, XrefRangeEnd = 622175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEventQueue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_ProcessEventQueue_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009F98 File Offset: 0x00008198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622219, RefRangeEnd = 622220, XrefRangeStart = 622177, XrefRangeEnd = 622219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessEvent(EventBase evt, IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_ProcessEvent_Private_Void_EventBase_IPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000A00C File Offset: 0x0000820C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622252, RefRangeEnd = 622253, XrefRangeStart = 622220, XrefRangeEnd = 622252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDispatchingStrategies(EventBase evt, IPanel panel, bool imguiEventIsInitiallyUsed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref imguiEventIsInitiallyUsed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatcher.NativeMethodInfoPtr_ApplyDispatchingStrategies_Private_Void_EventBase_IPanel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000A090 File Offset: 0x00008290
		// Note: this type is marked as 'beforefieldinit'.
		static EventDispatcher()
		{
			Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventDispatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr);
			EventDispatcher.NativeFieldInfoPtr_m_ClickDetector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "m_ClickDetector");
			EventDispatcher.NativeFieldInfoPtr_m_DispatchingStrategies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "m_DispatchingStrategies");
			EventDispatcher.NativeFieldInfoPtr_k_EventQueuePool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "k_EventQueuePool");
			EventDispatcher.NativeFieldInfoPtr_m_Queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "m_Queue");
			EventDispatcher.NativeFieldInfoPtr_field_Private_PointerDispatchState_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "<pointerState>k__BackingField");
			EventDispatcher.NativeFieldInfoPtr_m_GateCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "m_GateCount");
			EventDispatcher.NativeFieldInfoPtr_m_DispatchContexts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "m_DispatchContexts");
			EventDispatcher.NativeFieldInfoPtr_s_EditorStrategies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "s_EditorStrategies");
			EventDispatcher.NativeFieldInfoPtr_m_Immediate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "m_Immediate");
			EventDispatcher.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "<processingEvents>k__BackingField");
			EventDispatcher.NativeMethodInfoPtr_get_pointerState_Internal_get_PointerDispatchState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663483);
			EventDispatcher.NativeMethodInfoPtr_CreateForRuntime_Internal_Static_EventDispatcher_IList_1_IEventDispatchingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663484);
			EventDispatcher.NativeMethodInfoPtr__ctor_Private_Void_IList_1_IEventDispatchingStrategy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663485);
			EventDispatcher.NativeMethodInfoPtr_get_dispatchImmediately_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663486);
			EventDispatcher.NativeMethodInfoPtr_set_processingEvents_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663487);
			EventDispatcher.NativeMethodInfoPtr_Dispatch_Internal_Void_EventBase_IPanel_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663488);
			EventDispatcher.NativeMethodInfoPtr_CloseGate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663489);
			EventDispatcher.NativeMethodInfoPtr_OpenGate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663490);
			EventDispatcher.NativeMethodInfoPtr_ProcessEventQueue_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663491);
			EventDispatcher.NativeMethodInfoPtr_ProcessEvent_Private_Void_EventBase_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663492);
			EventDispatcher.NativeMethodInfoPtr_ApplyDispatchingStrategies_Private_Void_EventBase_IPanel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, 100663493);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventDispatcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CE RID: 462 RVA: 0x0000A264 File Offset: 0x00008464
		// (set) Token: 0x060001CF RID: 463 RVA: 0x0000A298 File Offset: 0x00008498
		public unsafe ClickDetector m_ClickDetector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_ClickDetector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClickDetector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_ClickDetector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000A2C0 File Offset: 0x000084C0
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000A2F4 File Offset: 0x000084F4
		public unsafe List<IEventDispatchingStrategy> m_DispatchingStrategies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_DispatchingStrategies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IEventDispatchingStrategy>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_DispatchingStrategies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000A31C File Offset: 0x0000851C
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000A347 File Offset: 0x00008547
		public unsafe static ObjectPool<Queue<EventDispatcher.EventRecord>> k_EventQueuePool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventDispatcher.NativeFieldInfoPtr_k_EventQueuePool, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<Queue<EventDispatcher.EventRecord>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventDispatcher.NativeFieldInfoPtr_k_EventQueuePool, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000A35C File Offset: 0x0000855C
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000A390 File Offset: 0x00008590
		public unsafe Queue<EventDispatcher.EventRecord> m_Queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_Queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<EventDispatcher.EventRecord>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_Queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000A3B8 File Offset: 0x000085B8
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000A3EC File Offset: 0x000085EC
		public unsafe PointerDispatchState field_Private_PointerDispatchState_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_field_Private_PointerDispatchState_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PointerDispatchState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_field_Private_PointerDispatchState_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000A414 File Offset: 0x00008614
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000A43C File Offset: 0x0000863C
		public unsafe uint m_GateCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_GateCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_GateCount)) = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000A460 File Offset: 0x00008660
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000A494 File Offset: 0x00008694
		public unsafe Stack<EventDispatcher.DispatchContext> m_DispatchContexts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_DispatchContexts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<EventDispatcher.DispatchContext>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_DispatchContexts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000A4BC File Offset: 0x000086BC
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000A4E7 File Offset: 0x000086E7
		public unsafe static Il2CppReferenceArray<IEventDispatchingStrategy> s_EditorStrategies
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(EventDispatcher.NativeFieldInfoPtr_s_EditorStrategies, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IEventDispatchingStrategy>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(EventDispatcher.NativeFieldInfoPtr_s_EditorStrategies, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000A4FC File Offset: 0x000086FC
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000A524 File Offset: 0x00008724
		public unsafe bool m_Immediate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_Immediate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_m_Immediate)) = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000A548 File Offset: 0x00008748
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000A570 File Offset: 0x00008770
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000A594 File Offset: 0x00008794
		public static EventDispatcher CreateDefault()
		{
			return new EventDispatcher(EventDispatcher.s_EditorStrategies);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00003789 File Offset: 0x00001989
		public void PushDispatcherContext()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00003789 File Offset: 0x00001989
		public void PopDispatcherContext()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeFieldInfoPtr_m_ClickDetector;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeFieldInfoPtr_m_DispatchingStrategies;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeFieldInfoPtr_k_EventQueuePool;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeFieldInfoPtr_m_Queue;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PointerDispatchState_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeFieldInfoPtr_m_GateCount;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeFieldInfoPtr_m_DispatchContexts;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeFieldInfoPtr_s_EditorStrategies;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeFieldInfoPtr_m_Immediate;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerState_Internal_get_PointerDispatchState_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_CreateForRuntime_Internal_Static_EventDispatcher_IList_1_IEventDispatchingStrategy_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IList_1_IEventDispatchingStrategy_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_get_dispatchImmediately_Private_get_Boolean_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_set_processingEvents_Private_set_Void_Boolean_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_Dispatch_Internal_Void_EventBase_IPanel_DispatchMode_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_CloseGate_Internal_Void_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_OpenGate_Internal_Void_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEventQueue_Private_Void_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_ProcessEvent_Private_Void_EventBase_IPanel_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDispatchingStrategies_Private_Void_EventBase_IPanel_Boolean_0;

		// Token: 0x0200002C RID: 44
		public sealed class EventRecord : ValueType
		{
			// Token: 0x060001E6 RID: 486 RVA: 0x0000A5B0 File Offset: 0x000087B0
			// Note: this type is marked as 'beforefieldinit'.
			static EventRecord()
			{
				Il2CppClassPointerStore<EventDispatcher.EventRecord>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "EventRecord");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDispatcher.EventRecord>.NativeClassPtr);
				EventDispatcher.EventRecord.NativeFieldInfoPtr_m_Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher.EventRecord>.NativeClassPtr, "m_Event");
				EventDispatcher.EventRecord.NativeFieldInfoPtr_m_Panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher.EventRecord>.NativeClassPtr, "m_Panel");
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x0000679C File Offset: 0x0000499C
			public EventRecord(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001E8 RID: 488 RVA: 0x0000A603 File Offset: 0x00008803
			public EventRecord()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventDispatcher.EventRecord>.NativeClassPtr))
			{
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000A618 File Offset: 0x00008818
			// (set) Token: 0x060001EA RID: 490 RVA: 0x0000A64C File Offset: 0x0000884C
			public unsafe EventBase m_Event
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.EventRecord.NativeFieldInfoPtr_m_Event);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.EventRecord.NativeFieldInfoPtr_m_Event), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x060001EB RID: 491 RVA: 0x0000A674 File Offset: 0x00008874
			// (set) Token: 0x060001EC RID: 492 RVA: 0x0000A6A8 File Offset: 0x000088A8
			public unsafe IPanel m_Panel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.EventRecord.NativeFieldInfoPtr_m_Panel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.EventRecord.NativeFieldInfoPtr_m_Panel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeFieldInfoPtr_m_Event;

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr_m_Panel;
		}

		// Token: 0x0200002D RID: 45
		public sealed class DispatchContext : ValueType
		{
			// Token: 0x060001ED RID: 493 RVA: 0x0000A6D0 File Offset: 0x000088D0
			// Note: this type is marked as 'beforefieldinit'.
			static DispatchContext()
			{
				Il2CppClassPointerStore<EventDispatcher.DispatchContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventDispatcher>.NativeClassPtr, "DispatchContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDispatcher.DispatchContext>.NativeClassPtr);
				EventDispatcher.DispatchContext.NativeFieldInfoPtr_m_GateCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher.DispatchContext>.NativeClassPtr, "m_GateCount");
				EventDispatcher.DispatchContext.NativeFieldInfoPtr_m_Queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventDispatcher.DispatchContext>.NativeClassPtr, "m_Queue");
			}

			// Token: 0x060001EE RID: 494 RVA: 0x0000679C File Offset: 0x0000499C
			public DispatchContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001EF RID: 495 RVA: 0x0000A723 File Offset: 0x00008923
			public DispatchContext()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventDispatcher.DispatchContext>.NativeClassPtr))
			{
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000A738 File Offset: 0x00008938
			// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000A760 File Offset: 0x00008960
			public unsafe uint m_GateCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.DispatchContext.NativeFieldInfoPtr_m_GateCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.DispatchContext.NativeFieldInfoPtr_m_GateCount)) = value;
				}
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000A784 File Offset: 0x00008984
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000A7B8 File Offset: 0x000089B8
			public unsafe Queue<EventDispatcher.EventRecord> m_Queue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.DispatchContext.NativeFieldInfoPtr_m_Queue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<EventDispatcher.EventRecord>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventDispatcher.DispatchContext.NativeFieldInfoPtr_m_Queue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr_m_GateCount;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeFieldInfoPtr_m_Queue;
		}
	}
}
