using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001AC RID: 428
	public class DragEventsProcessor : Object
	{
		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x0600177B RID: 6011 RVA: 0x0006EDD4 File Offset: 0x0006CFD4
		public unsafe virtual bool supportsDragEvents
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_get_supportsDragEvents_Protected_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x0600177C RID: 6012 RVA: 0x0006EE30 File Offset: 0x0006D030
		public unsafe bool useDragEvents
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 647616, RefRangeEnd = 647617, XrefRangeStart = 647616, XrefRangeEnd = 647616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_get_useDragEvents_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x0600177D RID: 6013 RVA: 0x0006EE80 File Offset: 0x0006D080
		public unsafe IDragAndDrop dragAndDrop
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 647631, RefRangeEnd = 647639, XrefRangeStart = 647617, XrefRangeEnd = 647631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_get_dragAndDrop_Protected_get_IDragAndDrop_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDragAndDrop>(intPtr3) : null;
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x0600177E RID: 6014 RVA: 0x0006EED8 File Offset: 0x0006D0D8
		public unsafe virtual bool isEditorContext
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647639, XrefRangeEnd = 647652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_get_isEditorContext_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600177F RID: 6015 RVA: 0x0006EF34 File Offset: 0x0006D134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647652, XrefRangeEnd = 647674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DragEventsProcessor(VisualElement target)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001780 RID: 6016 RVA: 0x0006EF98 File Offset: 0x0006D198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647674, XrefRangeEnd = 647675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCallbacksFromTarget(AttachToPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_RegisterCallbacksFromTarget_Private_Void_AttachToPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x0006EFF4 File Offset: 0x0006D1F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 647729, RefRangeEnd = 647733, XrefRangeStart = 647675, XrefRangeEnd = 647729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCallbacksFromTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_RegisterCallbacksFromTarget_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x0006F038 File Offset: 0x0006D238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647733, XrefRangeEnd = 647734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterCallbacksFromTarget(DetachFromPanelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Private_Void_DetachFromPanelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0006F094 File Offset: 0x0006D294
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647806, RefRangeEnd = 647808, XrefRangeStart = 647734, XrefRangeEnd = 647806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterCallbacksFromTarget(bool unregisterPanelEvents = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref unregisterPanelEvents;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x0006F0E8 File Offset: 0x0006D2E8
		[CallerCount(0)]
		public unsafe virtual bool CanStartDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_CanStartDrag_Protected_Abstract_Virtual_New_Boolean_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x0006F158 File Offset: 0x0006D358
		[CallerCount(0)]
		public unsafe virtual StartDragArgs StartDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_StartDrag_FamOrAssem_Abstract_Virtual_New_StartDragArgs_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StartDragArgs(intPtr);
			}
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0006F1C0 File Offset: 0x0006D3C0
		[CallerCount(0)]
		public unsafe virtual void UpdateDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Abstract_Virtual_New_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x0006F220 File Offset: 0x0006D420
		[CallerCount(0)]
		public unsafe virtual void OnDrop(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_OnDrop_FamOrAssem_Abstract_Virtual_New_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0006F280 File Offset: 0x0006D480
		[CallerCount(0)]
		public unsafe virtual void ClearDragAndDropUI(bool dragCancelled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragCancelled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DragEventsProcessor.NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0006F2E0 File Offset: 0x0006D4E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647808, XrefRangeEnd = 647812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerDownEvent(PointerDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_OnPointerDownEvent_Private_Void_PointerDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0006F33C File Offset: 0x0006D53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647812, XrefRangeEnd = 647821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerUpEvent(PointerUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_OnPointerUpEvent_Internal_Void_PointerUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0006F398 File Offset: 0x0006D598
		[CallerCount(0)]
		public unsafe void OnPointerLeaveEvent(PointerLeaveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_OnPointerLeaveEvent_Private_Void_PointerLeaveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0006F3F4 File Offset: 0x0006D5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647821, XrefRangeEnd = 647827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerCancelEvent(PointerCancelEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_OnPointerCancelEvent_Private_Void_PointerCancelEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178D RID: 6029 RVA: 0x0006F450 File Offset: 0x0006D650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647827, XrefRangeEnd = 647831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerCapturedOut(PointerCaptureOutEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_OnPointerCapturedOut_Private_Void_PointerCaptureOutEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178E RID: 6030 RVA: 0x0006F4AC File Offset: 0x0006D6AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647831, XrefRangeEnd = 647844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPointerMoveEvent(PointerMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_OnPointerMoveEvent_Private_Void_PointerMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600178F RID: 6031 RVA: 0x0006F508 File Offset: 0x0006D708
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 647849, RefRangeEnd = 647850, XrefRangeStart = 647844, XrefRangeEnd = 647849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DragEventsProcessor GetDropTarget(Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DragEventsProcessor.NativeMethodInfoPtr_GetDropTarget_Private_DragEventsProcessor_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DragEventsProcessor>(intPtr3) : null;
			}
		}

		// Token: 0x06001790 RID: 6032 RVA: 0x0006F570 File Offset: 0x0006D770
		// Note: this type is marked as 'beforefieldinit'.
		static DragEventsProcessor()
		{
			Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DragEventsProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr);
			DragEventsProcessor.NativeFieldInfoPtr_m_IsRegistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, "m_IsRegistered");
			DragEventsProcessor.NativeFieldInfoPtr_m_DragState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, "m_DragState");
			DragEventsProcessor.NativeFieldInfoPtr_m_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, "m_Start");
			DragEventsProcessor.NativeFieldInfoPtr_m_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, "m_Target");
			DragEventsProcessor.NativeMethodInfoPtr_get_supportsDragEvents_Protected_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665943);
			DragEventsProcessor.NativeMethodInfoPtr_get_useDragEvents_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665944);
			DragEventsProcessor.NativeMethodInfoPtr_get_dragAndDrop_Protected_get_IDragAndDrop_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665945);
			DragEventsProcessor.NativeMethodInfoPtr_get_isEditorContext_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665946);
			DragEventsProcessor.NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665947);
			DragEventsProcessor.NativeMethodInfoPtr_RegisterCallbacksFromTarget_Private_Void_AttachToPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665948);
			DragEventsProcessor.NativeMethodInfoPtr_RegisterCallbacksFromTarget_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665949);
			DragEventsProcessor.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Private_Void_DetachFromPanelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665950);
			DragEventsProcessor.NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665951);
			DragEventsProcessor.NativeMethodInfoPtr_CanStartDrag_Protected_Abstract_Virtual_New_Boolean_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665952);
			DragEventsProcessor.NativeMethodInfoPtr_StartDrag_FamOrAssem_Abstract_Virtual_New_StartDragArgs_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665953);
			DragEventsProcessor.NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Abstract_Virtual_New_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665954);
			DragEventsProcessor.NativeMethodInfoPtr_OnDrop_FamOrAssem_Abstract_Virtual_New_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665955);
			DragEventsProcessor.NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665956);
			DragEventsProcessor.NativeMethodInfoPtr_OnPointerDownEvent_Private_Void_PointerDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665957);
			DragEventsProcessor.NativeMethodInfoPtr_OnPointerUpEvent_Internal_Void_PointerUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665958);
			DragEventsProcessor.NativeMethodInfoPtr_OnPointerLeaveEvent_Private_Void_PointerLeaveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665959);
			DragEventsProcessor.NativeMethodInfoPtr_OnPointerCancelEvent_Private_Void_PointerCancelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665960);
			DragEventsProcessor.NativeMethodInfoPtr_OnPointerCapturedOut_Private_Void_PointerCaptureOutEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665961);
			DragEventsProcessor.NativeMethodInfoPtr_OnPointerMoveEvent_Private_Void_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665962);
			DragEventsProcessor.NativeMethodInfoPtr_GetDropTarget_Private_DragEventsProcessor_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DragEventsProcessor>.NativeClassPtr, 100665963);
		}

		// Token: 0x06001791 RID: 6033 RVA: 0x000022B4 File Offset: 0x000004B4
		public DragEventsProcessor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x06001792 RID: 6034 RVA: 0x0006F794 File Offset: 0x0006D994
		// (set) Token: 0x06001793 RID: 6035 RVA: 0x0006F7BC File Offset: 0x0006D9BC
		public unsafe bool m_IsRegistered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_IsRegistered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_IsRegistered)) = value;
			}
		}

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x06001794 RID: 6036 RVA: 0x0006F7E0 File Offset: 0x0006D9E0
		// (set) Token: 0x06001795 RID: 6037 RVA: 0x0006F808 File Offset: 0x0006DA08
		public unsafe DragEventsProcessor.DragState m_DragState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_DragState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_DragState)) = value;
			}
		}

		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06001796 RID: 6038 RVA: 0x0006F82C File Offset: 0x0006DA2C
		// (set) Token: 0x06001797 RID: 6039 RVA: 0x0006F854 File Offset: 0x0006DA54
		public unsafe Vector3 m_Start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_Start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_Start)) = value;
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x0006F878 File Offset: 0x0006DA78
		// (set) Token: 0x06001799 RID: 6041 RVA: 0x0006F8AC File Offset: 0x0006DAAC
		public unsafe VisualElement m_Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DragEventsProcessor.NativeFieldInfoPtr_m_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x0600179A RID: 6042 RVA: 0x0006F8D1 File Offset: 0x0006DAD1
		public bool isRegistered
		{
			get
			{
				return this.m_IsRegistered;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x0006F8D9 File Offset: 0x0006DAD9
		public DragEventsProcessor.DragState dragState
		{
			get
			{
				return this.m_DragState;
			}
		}

		// Token: 0x04000FFF RID: 4095
		private static readonly IntPtr NativeFieldInfoPtr_m_IsRegistered;

		// Token: 0x04001000 RID: 4096
		private static readonly IntPtr NativeFieldInfoPtr_m_DragState;

		// Token: 0x04001001 RID: 4097
		private static readonly IntPtr NativeFieldInfoPtr_m_Start;

		// Token: 0x04001002 RID: 4098
		private static readonly IntPtr NativeFieldInfoPtr_m_Target;

		// Token: 0x04001003 RID: 4099
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsDragEvents_Protected_Virtual_New_get_Boolean_0;

		// Token: 0x04001004 RID: 4100
		private static readonly IntPtr NativeMethodInfoPtr_get_useDragEvents_Internal_get_Boolean_0;

		// Token: 0x04001005 RID: 4101
		private static readonly IntPtr NativeMethodInfoPtr_get_dragAndDrop_Protected_get_IDragAndDrop_0;

		// Token: 0x04001006 RID: 4102
		private static readonly IntPtr NativeMethodInfoPtr_get_isEditorContext_Internal_Virtual_New_get_Boolean_0;

		// Token: 0x04001007 RID: 4103
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_VisualElement_0;

		// Token: 0x04001008 RID: 4104
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallbacksFromTarget_Private_Void_AttachToPanelEvent_0;

		// Token: 0x04001009 RID: 4105
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCallbacksFromTarget_Private_Void_0;

		// Token: 0x0400100A RID: 4106
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Private_Void_DetachFromPanelEvent_0;

		// Token: 0x0400100B RID: 4107
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterCallbacksFromTarget_Internal_Void_Boolean_0;

		// Token: 0x0400100C RID: 4108
		private static readonly IntPtr NativeMethodInfoPtr_CanStartDrag_Protected_Abstract_Virtual_New_Boolean_Vector3_0;

		// Token: 0x0400100D RID: 4109
		private static readonly IntPtr NativeMethodInfoPtr_StartDrag_FamOrAssem_Abstract_Virtual_New_StartDragArgs_Vector3_0;

		// Token: 0x0400100E RID: 4110
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Abstract_Virtual_New_Void_Vector3_0;

		// Token: 0x0400100F RID: 4111
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_FamOrAssem_Abstract_Virtual_New_Void_Vector3_0;

		// Token: 0x04001010 RID: 4112
		private static readonly IntPtr NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04001011 RID: 4113
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerDownEvent_Private_Void_PointerDownEvent_0;

		// Token: 0x04001012 RID: 4114
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerUpEvent_Internal_Void_PointerUpEvent_0;

		// Token: 0x04001013 RID: 4115
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerLeaveEvent_Private_Void_PointerLeaveEvent_0;

		// Token: 0x04001014 RID: 4116
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerCancelEvent_Private_Void_PointerCancelEvent_0;

		// Token: 0x04001015 RID: 4117
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerCapturedOut_Private_Void_PointerCaptureOutEvent_0;

		// Token: 0x04001016 RID: 4118
		private static readonly IntPtr NativeMethodInfoPtr_OnPointerMoveEvent_Private_Void_PointerMoveEvent_0;

		// Token: 0x04001017 RID: 4119
		private static readonly IntPtr NativeMethodInfoPtr_GetDropTarget_Private_DragEventsProcessor_Vector2_0;

		// Token: 0x020001AD RID: 429
		public enum DragState
		{
			// Token: 0x04001019 RID: 4121
			None,
			// Token: 0x0400101A RID: 4122
			CanStartDrag,
			// Token: 0x0400101B RID: 4123
			Dragging
		}
	}
}
