using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001CF RID: 463
	public class ElementUnderPointer : Object
	{
		// Token: 0x060018B1 RID: 6321 RVA: 0x00074D3C File Offset: 0x00072F3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648932, RefRangeEnd = 648933, XrefRangeStart = 648932, XrefRangeEnd = 648932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetTopElementUnderPointer(int pointerId, out Vector2 pickPosition, out bool isTemporary)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pickPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isTemporary;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_byref_Vector2_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x060018B2 RID: 6322 RVA: 0x00074DCC File Offset: 0x00072FCC
		[CallerCount(124)]
		[CachedScanResults(RefRangeStart = 523451, RefRangeEnd = 523575, XrefRangeStart = 523451, XrefRangeEnd = 523575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetTopElementUnderPointer(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x060018B3 RID: 6323 RVA: 0x00074E34 File Offset: 0x00073034
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648941, RefRangeEnd = 648942, XrefRangeStart = 648933, XrefRangeEnd = 648941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, Vector2 pointerPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newElementUnderPointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_SetElementUnderPointer_Internal_Void_VisualElement_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018B4 RID: 6324 RVA: 0x00074EB4 File Offset: 0x000730B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648948, RefRangeEnd = 648949, XrefRangeStart = 648942, XrefRangeEnd = 648948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetEventPointerPosition(EventBase triggerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_GetEventPointerPosition_Private_Vector2_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060018B5 RID: 6325 RVA: 0x00074F1C File Offset: 0x0007311C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648950, RefRangeEnd = 648952, XrefRangeStart = 648949, XrefRangeEnd = 648950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTemporaryElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, EventBase triggerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newElementUnderPointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_SetTemporaryElementUnderPointer_Internal_Void_VisualElement_Int32_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x00074FA0 File Offset: 0x000731A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648953, RefRangeEnd = 648954, XrefRangeStart = 648952, XrefRangeEnd = 648953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, EventBase triggerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newElementUnderPointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_SetElementUnderPointer_Internal_Void_VisualElement_Int32_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018B7 RID: 6327 RVA: 0x00075024 File Offset: 0x00073224
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648979, RefRangeEnd = 648981, XrefRangeStart = 648954, XrefRangeEnd = 648979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetElementUnderPointer(VisualElement newElementUnderPointer, int pointerId, EventBase triggerEvent, bool temporary)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newElementUnderPointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref temporary;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_SetElementUnderPointer_Private_Void_VisualElement_Int32_EventBase_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018B8 RID: 6328 RVA: 0x000750BC File Offset: 0x000732BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 649114, RefRangeEnd = 649117, XrefRangeStart = 648981, XrefRangeEnd = 649114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitElementUnderPointers(EventDispatcher dispatcher, ContextType contextType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dispatcher);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr_CommitElementUnderPointers_Internal_Void_EventDispatcher_ContextType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018B9 RID: 6329 RVA: 0x00075128 File Offset: 0x00073328
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 649150, RefRangeEnd = 649152, XrefRangeStart = 649117, XrefRangeEnd = 649150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ElementUnderPointer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ElementUnderPointer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018BA RID: 6330 RVA: 0x00075174 File Offset: 0x00073374
		// Note: this type is marked as 'beforefieldinit'.
		static ElementUnderPointer()
		{
			Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ElementUnderPointer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr);
			ElementUnderPointer.NativeFieldInfoPtr_m_PendingTopElementUnderPointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, "m_PendingTopElementUnderPointer");
			ElementUnderPointer.NativeFieldInfoPtr_m_TopElementUnderPointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, "m_TopElementUnderPointer");
			ElementUnderPointer.NativeFieldInfoPtr_m_TriggerPointerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, "m_TriggerPointerEvent");
			ElementUnderPointer.NativeFieldInfoPtr_m_TriggerMouseEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, "m_TriggerMouseEvent");
			ElementUnderPointer.NativeFieldInfoPtr_m_PickingPointerPositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, "m_PickingPointerPositions");
			ElementUnderPointer.NativeFieldInfoPtr_m_IsPickingPointerTemporaries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, "m_IsPickingPointerTemporaries");
			ElementUnderPointer.NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_byref_Vector2_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666094);
			ElementUnderPointer.NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666095);
			ElementUnderPointer.NativeMethodInfoPtr_SetElementUnderPointer_Internal_Void_VisualElement_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666096);
			ElementUnderPointer.NativeMethodInfoPtr_GetEventPointerPosition_Private_Vector2_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666097);
			ElementUnderPointer.NativeMethodInfoPtr_SetTemporaryElementUnderPointer_Internal_Void_VisualElement_Int32_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666098);
			ElementUnderPointer.NativeMethodInfoPtr_SetElementUnderPointer_Internal_Void_VisualElement_Int32_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666099);
			ElementUnderPointer.NativeMethodInfoPtr_SetElementUnderPointer_Private_Void_VisualElement_Int32_EventBase_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666100);
			ElementUnderPointer.NativeMethodInfoPtr_CommitElementUnderPointers_Internal_Void_EventDispatcher_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666101);
			ElementUnderPointer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ElementUnderPointer>.NativeClassPtr, 100666102);
		}

		// Token: 0x060018BB RID: 6331 RVA: 0x000022B4 File Offset: 0x000004B4
		public ElementUnderPointer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x060018BC RID: 6332 RVA: 0x000752D0 File Offset: 0x000734D0
		// (set) Token: 0x060018BD RID: 6333 RVA: 0x00075304 File Offset: 0x00073504
		public unsafe Il2CppReferenceArray<VisualElement> m_PendingTopElementUnderPointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_PendingTopElementUnderPointer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_PendingTopElementUnderPointer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x060018BE RID: 6334 RVA: 0x0007532C File Offset: 0x0007352C
		// (set) Token: 0x060018BF RID: 6335 RVA: 0x00075360 File Offset: 0x00073560
		public unsafe Il2CppReferenceArray<VisualElement> m_TopElementUnderPointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_TopElementUnderPointer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_TopElementUnderPointer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x060018C0 RID: 6336 RVA: 0x00075388 File Offset: 0x00073588
		// (set) Token: 0x060018C1 RID: 6337 RVA: 0x000753BC File Offset: 0x000735BC
		public unsafe Il2CppReferenceArray<IPointerEvent> m_TriggerPointerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_TriggerPointerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IPointerEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_TriggerPointerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x000753E4 File Offset: 0x000735E4
		// (set) Token: 0x060018C3 RID: 6339 RVA: 0x00075418 File Offset: 0x00073618
		public unsafe Il2CppReferenceArray<IMouseEvent> m_TriggerMouseEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_TriggerMouseEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IMouseEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_TriggerMouseEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x00075440 File Offset: 0x00073640
		// (set) Token: 0x060018C5 RID: 6341 RVA: 0x00075474 File Offset: 0x00073674
		public unsafe Il2CppStructArray<Vector2> m_PickingPointerPositions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_PickingPointerPositions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_PickingPointerPositions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x0007549C File Offset: 0x0007369C
		// (set) Token: 0x060018C7 RID: 6343 RVA: 0x000754D0 File Offset: 0x000736D0
		public unsafe Il2CppStructArray<bool> m_IsPickingPointerTemporaries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_IsPickingPointerTemporaries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ElementUnderPointer.NativeFieldInfoPtr_m_IsPickingPointerTemporaries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010D2 RID: 4306
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingTopElementUnderPointer;

		// Token: 0x040010D3 RID: 4307
		private static readonly IntPtr NativeFieldInfoPtr_m_TopElementUnderPointer;

		// Token: 0x040010D4 RID: 4308
		private static readonly IntPtr NativeFieldInfoPtr_m_TriggerPointerEvent;

		// Token: 0x040010D5 RID: 4309
		private static readonly IntPtr NativeFieldInfoPtr_m_TriggerMouseEvent;

		// Token: 0x040010D6 RID: 4310
		private static readonly IntPtr NativeFieldInfoPtr_m_PickingPointerPositions;

		// Token: 0x040010D7 RID: 4311
		private static readonly IntPtr NativeFieldInfoPtr_m_IsPickingPointerTemporaries;

		// Token: 0x040010D8 RID: 4312
		private static readonly IntPtr NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_byref_Vector2_byref_Boolean_0;

		// Token: 0x040010D9 RID: 4313
		private static readonly IntPtr NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_0;

		// Token: 0x040010DA RID: 4314
		private static readonly IntPtr NativeMethodInfoPtr_SetElementUnderPointer_Internal_Void_VisualElement_Int32_Vector2_0;

		// Token: 0x040010DB RID: 4315
		private static readonly IntPtr NativeMethodInfoPtr_GetEventPointerPosition_Private_Vector2_EventBase_0;

		// Token: 0x040010DC RID: 4316
		private static readonly IntPtr NativeMethodInfoPtr_SetTemporaryElementUnderPointer_Internal_Void_VisualElement_Int32_EventBase_0;

		// Token: 0x040010DD RID: 4317
		private static readonly IntPtr NativeMethodInfoPtr_SetElementUnderPointer_Internal_Void_VisualElement_Int32_EventBase_0;

		// Token: 0x040010DE RID: 4318
		private static readonly IntPtr NativeMethodInfoPtr_SetElementUnderPointer_Private_Void_VisualElement_Int32_EventBase_Boolean_0;

		// Token: 0x040010DF RID: 4319
		private static readonly IntPtr NativeMethodInfoPtr_CommitElementUnderPointers_Internal_Void_EventDispatcher_ContextType_0;

		// Token: 0x040010E0 RID: 4320
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
