using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x020000CA RID: 202
	public class UIElementsUtility : Object
	{
		// Token: 0x06000A15 RID: 2581 RVA: 0x0003445C File Offset: 0x0003265C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632638, XrefRangeEnd = 632650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIElementsUtility()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x000344A8 File Offset: 0x000326A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632650, XrefRangeEnd = 632656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IUIElementsUtility_MakeCurrentIMGUIContainerDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_MakeCurrentIMGUIContainerDirty_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000344F8 File Offset: 0x000326F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632656, XrefRangeEnd = 632665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IUIElementsUtility_TakeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_TakeCapture_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x00034548 File Offset: 0x00032748
		[CallerCount(71)]
		[CachedScanResults(RefRangeStart = 252147, RefRangeEnd = 252218, XrefRangeStart = 252147, XrefRangeEnd = 252218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IUIElementsUtility_ReleaseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_ReleaseCapture_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00034598 File Offset: 0x00032798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632665, XrefRangeEnd = 632680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IUIElementsUtility_ProcessEvent(int instanceID, IntPtr nativeEventPtr, ref bool eventHandled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativeEventPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &eventHandled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_ProcessEvent_Private_Virtual_Final_New_Boolean_Int32_IntPtr_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x00034624 File Offset: 0x00032824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632680, XrefRangeEnd = 632692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IUIElementsUtility_CleanupRoots()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_CleanupRoots_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00034674 File Offset: 0x00032874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632692, XrefRangeEnd = 632704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool UnityEngine_UIElements_IUIElementsUtility_EndContainerGUIFromException(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_EndContainerGUIFromException_Private_Virtual_Final_New_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000346DC File Offset: 0x000328DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632704, XrefRangeEnd = 632712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterCachedPanel(int instanceID, Panel panel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_RegisterCachedPanel_Public_Static_Void_Int32_Panel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0003473C File Offset: 0x0003293C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 632720, RefRangeEnd = 632723, XrefRangeStart = 632712, XrefRangeEnd = 632720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveCachedPanel(int instanceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_RemoveCachedPanel_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00034784 File Offset: 0x00032984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632723, XrefRangeEnd = 632731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetPanel(int instanceID, out Panel panel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_TryGetPanel_Public_Static_Boolean_Int32_byref_Panel_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			panel = ((intPtr4 == 0) ? null : new Panel(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00034808 File Offset: 0x00032A08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632762, RefRangeEnd = 632763, XrefRangeStart = 632731, XrefRangeEnd = 632762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginContainerGUI(GUILayoutUtility.LayoutCache cache, Event evt, IMGUIContainer container)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(container);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_BeginContainerGUI_Internal_Static_Void_LayoutCache_Event_IMGUIContainer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00034884 File Offset: 0x00032A84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632800, RefRangeEnd = 632801, XrefRangeStart = 632763, XrefRangeEnd = 632800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndContainerGUI(Event evt, Rect layoutSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layoutSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_EndContainerGUI_Internal_Static_Void_Event_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000348E4 File Offset: 0x00032AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632801, XrefRangeEnd = 632807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventBase CreateEvent(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_CreateEvent_Internal_Static_EventBase_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x00034944 File Offset: 0x00032B44
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 632855, RefRangeEnd = 632858, XrefRangeStart = 632807, XrefRangeEnd = 632855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventBase CreateEvent(Event systemEvent, EventType eventType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_CreateEvent_Internal_Static_EventBase_Event_EventType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000349B8 File Offset: 0x00032BB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632911, RefRangeEnd = 632912, XrefRangeStart = 632858, XrefRangeEnd = 632911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoDispatch(BaseVisualElementPanel panel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_DoDispatch_Private_Static_Boolean_BaseVisualElementPanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x00034A10 File Offset: 0x00032C10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632932, RefRangeEnd = 632934, XrefRangeStart = 632912, XrefRangeEnd = 632932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetAllPanels(List<Panel> panels, ContextType contextType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref contextType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_GetAllPanels_Internal_Static_Void_List_1_Panel_ContextType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x00034A70 File Offset: 0x00032C70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632941, RefRangeEnd = 632943, XrefRangeStart = 632934, XrefRangeEnd = 632941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<int, Panel>.Enumerator GetPanelsIterator()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_GetPanelsIterator_Internal_Static_Enumerator_Int32_Panel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Dictionary<int, Panel>.Enumerator(intPtr);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x00034AAC File Offset: 0x00032CAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632948, RefRangeEnd = 632949, XrefRangeStart = 632943, XrefRangeEnd = 632948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float PixelsPerUnitScaleForElement(VisualElement ve, Sprite sprite)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprite);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsUtility.NativeMethodInfoPtr_PixelsPerUnitScaleForElement_Internal_Static_Single_VisualElement_Sprite_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x00034B1C File Offset: 0x00032D1C
		// Note: this type is marked as 'beforefieldinit'.
		static UIElementsUtility()
		{
			Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIElementsUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr);
			UIElementsUtility.NativeFieldInfoPtr_s_ContainerStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_ContainerStack");
			UIElementsUtility.NativeFieldInfoPtr_s_UIElementsCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_UIElementsCache");
			UIElementsUtility.NativeFieldInfoPtr_s_EventInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_EventInstance");
			UIElementsUtility.NativeFieldInfoPtr_editorPlayModeTintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "editorPlayModeTintColor");
			UIElementsUtility.NativeFieldInfoPtr_singleLineHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "singleLineHeight");
			UIElementsUtility.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_Instance");
			UIElementsUtility.NativeFieldInfoPtr_s_PanelsIterationList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_PanelsIterationList");
			UIElementsUtility.NativeFieldInfoPtr_s_RepaintProfilerMarkerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_RepaintProfilerMarkerName");
			UIElementsUtility.NativeFieldInfoPtr_s_EventProfilerMarkerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_EventProfilerMarkerName");
			UIElementsUtility.NativeFieldInfoPtr_s_RepaintProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_RepaintProfilerMarker");
			UIElementsUtility.NativeFieldInfoPtr_s_EventProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, "s_EventProfilerMarker");
			UIElementsUtility.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664578);
			UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_MakeCurrentIMGUIContainerDirty_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664579);
			UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_TakeCapture_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664580);
			UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_ReleaseCapture_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664581);
			UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_ProcessEvent_Private_Virtual_Final_New_Boolean_Int32_IntPtr_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664582);
			UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_CleanupRoots_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664583);
			UIElementsUtility.NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_EndContainerGUIFromException_Private_Virtual_Final_New_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664584);
			UIElementsUtility.NativeMethodInfoPtr_RegisterCachedPanel_Public_Static_Void_Int32_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664585);
			UIElementsUtility.NativeMethodInfoPtr_RemoveCachedPanel_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664586);
			UIElementsUtility.NativeMethodInfoPtr_TryGetPanel_Public_Static_Boolean_Int32_byref_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664587);
			UIElementsUtility.NativeMethodInfoPtr_BeginContainerGUI_Internal_Static_Void_LayoutCache_Event_IMGUIContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664588);
			UIElementsUtility.NativeMethodInfoPtr_EndContainerGUI_Internal_Static_Void_Event_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664589);
			UIElementsUtility.NativeMethodInfoPtr_CreateEvent_Internal_Static_EventBase_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664590);
			UIElementsUtility.NativeMethodInfoPtr_CreateEvent_Internal_Static_EventBase_Event_EventType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664591);
			UIElementsUtility.NativeMethodInfoPtr_DoDispatch_Private_Static_Boolean_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664592);
			UIElementsUtility.NativeMethodInfoPtr_GetAllPanels_Internal_Static_Void_List_1_Panel_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664593);
			UIElementsUtility.NativeMethodInfoPtr_GetPanelsIterator_Internal_Static_Enumerator_Int32_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664594);
			UIElementsUtility.NativeMethodInfoPtr_PixelsPerUnitScaleForElement_Internal_Static_Single_VisualElement_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsUtility>.NativeClassPtr, 100664595);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIElementsUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00034D90 File Offset: 0x00032F90
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x00034DBB File Offset: 0x00032FBB
		public unsafe static Stack<IMGUIContainer> s_ContainerStack
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_ContainerStack, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<IMGUIContainer>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_ContainerStack, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00034DD0 File Offset: 0x00032FD0
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x00034DFB File Offset: 0x00032FFB
		public unsafe static Dictionary<int, Panel> s_UIElementsCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_UIElementsCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Panel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_UIElementsCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00034E10 File Offset: 0x00033010
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x00034E3B File Offset: 0x0003303B
		public unsafe static Event s_EventInstance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_EventInstance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_EventInstance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00034E50 File Offset: 0x00033050
		// (set) Token: 0x06000A30 RID: 2608 RVA: 0x00034E6E File Offset: 0x0003306E
		public unsafe static Color editorPlayModeTintColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_editorPlayModeTintColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_editorPlayModeTintColor, (void*)(&value));
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x00034E80 File Offset: 0x00033080
		// (set) Token: 0x06000A32 RID: 2610 RVA: 0x00034E9E File Offset: 0x0003309E
		public unsafe static float singleLineHeight
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_singleLineHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_singleLineHeight, (void*)(&value));
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00034EB0 File Offset: 0x000330B0
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x00034EDB File Offset: 0x000330DB
		public unsafe static UIElementsUtility s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIElementsUtility>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x00034EF0 File Offset: 0x000330F0
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x00034F1B File Offset: 0x0003311B
		public unsafe static List<Panel> s_PanelsIterationList
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_PanelsIterationList, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Panel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_PanelsIterationList, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x00034F30 File Offset: 0x00033130
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x00034F50 File Offset: 0x00033150
		public unsafe static string s_RepaintProfilerMarkerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_RepaintProfilerMarkerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_RepaintProfilerMarkerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x00034F68 File Offset: 0x00033168
		// (set) Token: 0x06000A3A RID: 2618 RVA: 0x00034F88 File Offset: 0x00033188
		public unsafe static string s_EventProfilerMarkerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_EventProfilerMarkerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_EventProfilerMarkerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x00034FA0 File Offset: 0x000331A0
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x00034FBE File Offset: 0x000331BE
		public unsafe static ProfilerMarker s_RepaintProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_RepaintProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_RepaintProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x00034FD0 File Offset: 0x000331D0
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x00034FEE File Offset: 0x000331EE
		public unsafe static ProfilerMarker s_EventProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIElementsUtility.NativeFieldInfoPtr_s_EventProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsUtility.NativeFieldInfoPtr_s_EventProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x00003789 File Offset: 0x00001989
		public static IMGUIContainer GetCurrentIMGUIContainer()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x00003789 File Offset: 0x00001989
		public void UnityEngine.UIElements.IUIElementsUtility.UpdateSchedulers()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x00003789 File Offset: 0x00001989
		public void UnityEngine.UIElements.IUIElementsUtility.RequestRepaintForPanels(Action<ScriptableObject> repaintCallback)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x00003789 File Offset: 0x00001989
		public static Panel FindOrCreateEditorPanel(ScriptableObject ownerObject)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeFieldInfoPtr_s_ContainerStack;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeFieldInfoPtr_s_UIElementsCache;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeFieldInfoPtr_s_EventInstance;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeFieldInfoPtr_editorPlayModeTintColor;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeFieldInfoPtr_singleLineHeight;

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeFieldInfoPtr_s_PanelsIterationList;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeFieldInfoPtr_s_RepaintProfilerMarkerName;

		// Token: 0x04000762 RID: 1890
		private static readonly IntPtr NativeFieldInfoPtr_s_EventProfilerMarkerName;

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeFieldInfoPtr_s_RepaintProfilerMarker;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeFieldInfoPtr_s_EventProfilerMarker;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_MakeCurrentIMGUIContainerDirty_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_TakeCapture_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_ReleaseCapture_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_ProcessEvent_Private_Virtual_Final_New_Boolean_Int32_IntPtr_byref_Boolean_0;

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_CleanupRoots_Private_Virtual_Final_New_Boolean_0;

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IUIElementsUtility_EndContainerGUIFromException_Private_Virtual_Final_New_Boolean_Exception_0;

		// Token: 0x0400076C RID: 1900
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCachedPanel_Public_Static_Void_Int32_Panel_0;

		// Token: 0x0400076D RID: 1901
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCachedPanel_Public_Static_Void_Int32_0;

		// Token: 0x0400076E RID: 1902
		private static readonly IntPtr NativeMethodInfoPtr_TryGetPanel_Public_Static_Boolean_Int32_byref_Panel_0;

		// Token: 0x0400076F RID: 1903
		private static readonly IntPtr NativeMethodInfoPtr_BeginContainerGUI_Internal_Static_Void_LayoutCache_Event_IMGUIContainer_0;

		// Token: 0x04000770 RID: 1904
		private static readonly IntPtr NativeMethodInfoPtr_EndContainerGUI_Internal_Static_Void_Event_Rect_0;

		// Token: 0x04000771 RID: 1905
		private static readonly IntPtr NativeMethodInfoPtr_CreateEvent_Internal_Static_EventBase_Event_0;

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeMethodInfoPtr_CreateEvent_Internal_Static_EventBase_Event_EventType_0;

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeMethodInfoPtr_DoDispatch_Private_Static_Boolean_BaseVisualElementPanel_0;

		// Token: 0x04000774 RID: 1908
		private static readonly IntPtr NativeMethodInfoPtr_GetAllPanels_Internal_Static_Void_List_1_Panel_ContextType_0;

		// Token: 0x04000775 RID: 1909
		private static readonly IntPtr NativeMethodInfoPtr_GetPanelsIterator_Internal_Static_Enumerator_Int32_Panel_0;

		// Token: 0x04000776 RID: 1910
		private static readonly IntPtr NativeMethodInfoPtr_PixelsPerUnitScaleForElement_Internal_Static_Single_VisualElement_Sprite_0;
	}
}
