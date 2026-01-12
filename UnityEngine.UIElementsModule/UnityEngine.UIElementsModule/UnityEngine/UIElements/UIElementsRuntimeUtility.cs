using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C2 RID: 194
	public static class UIElementsRuntimeUtility : Object
	{
		// Token: 0x060009AF RID: 2479 RVA: 0x0003289C File Offset: 0x00030A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631944, RefRangeEnd = 631945, XrefRangeStart = 631931, XrefRangeEnd = 631944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_onCreatePanel(Action<BaseRuntimePanel> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_add_onCreatePanel_Public_Static_add_Void_Action_1_BaseRuntimePanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x000328E8 File Offset: 0x00030AE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631958, RefRangeEnd = 631959, XrefRangeStart = 631945, XrefRangeEnd = 631958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_onCreatePanel(Action<BaseRuntimePanel> value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_remove_onCreatePanel_Public_Static_rem_Void_Action_1_BaseRuntimePanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x00032934 File Offset: 0x00030B34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 631965, RefRangeEnd = 631968, XrefRangeStart = 631959, XrefRangeEnd = 631965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventBase CreateEvent(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_CreateEvent_Public_Static_EventBase_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x00032994 File Offset: 0x00030B94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 631991, RefRangeEnd = 631993, XrefRangeStart = 631968, XrefRangeEnd = 631991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BaseRuntimePanel FindOrCreateRuntimePanel(ScriptableObject ownerObject, UIElementsRuntimeUtility.CreateRuntimePanelDelegate createDelegate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(createDelegate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_FindOrCreateRuntimePanel_Public_Static_BaseRuntimePanel_ScriptableObject_CreateRuntimePanelDelegate_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr3) : null;
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x00032A0C File Offset: 0x00030C0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632010, RefRangeEnd = 632012, XrefRangeStart = 631993, XrefRangeEnd = 632010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisposeRuntimePanel(ScriptableObject ownerObject)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_DisposeRuntimePanel_Public_Static_Void_ScriptableObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00032A58 File Offset: 0x00030C58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632045, RefRangeEnd = 632046, XrefRangeStart = 632012, XrefRangeEnd = 632045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterCachedPanelInternal(int instanceID, IPanel panel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RegisterCachedPanelInternal_Private_Static_Void_Int32_IPanel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00032AB8 File Offset: 0x00030CB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632075, RefRangeEnd = 632077, XrefRangeStart = 632046, XrefRangeEnd = 632075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveCachedPanelInternal(int instanceID)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RemoveCachedPanelInternal_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00032B00 File Offset: 0x00030D00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632077, XrefRangeEnd = 632104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RepaintOffscreenPanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RepaintOffscreenPanels_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00032B34 File Offset: 0x00030D34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632122, RefRangeEnd = 632124, XrefRangeStart = 632104, XrefRangeEnd = 632122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RepaintOverlayPanel(BaseRuntimePanel panel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RepaintOverlayPanel_Public_Static_Void_BaseRuntimePanel_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00032B80 File Offset: 0x00030D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632124, XrefRangeEnd = 632128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BeginRenderOverlays(int displayIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_BeginRenderOverlays_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00032BC8 File Offset: 0x00030DC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632152, RefRangeEnd = 632154, XrefRangeStart = 632128, XrefRangeEnd = 632152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderOverlaysBeforePriority(int displayIndex, float maxPriority)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxPriority;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RenderOverlaysBeforePriority_Internal_Static_Void_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00032C20 File Offset: 0x00030E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632154, XrefRangeEnd = 632159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EndRenderOverlays(int displayIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref displayIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_EndRenderOverlays_Internal_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x00032C68 File Offset: 0x00030E68
		// (set) Token: 0x060009BC RID: 2492 RVA: 0x00032CB0 File Offset: 0x00030EB0
		public unsafe static Object activeEventSystem
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632159, XrefRangeEnd = 632163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_get_activeEventSystem_Internal_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632163, XrefRangeEnd = 632169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_set_activeEventSystem_Private_Static_set_Void_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x00032CFC File Offset: 0x00030EFC
		public unsafe static bool useDefaultEventSystem
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632169, XrefRangeEnd = 632180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_get_useDefaultEventSystem_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00032D40 File Offset: 0x00030F40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632219, RefRangeEnd = 632221, XrefRangeStart = 632180, XrefRangeEnd = 632219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterEventSystem(Object eventSystem)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventSystem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RegisterEventSystem_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00032D8C File Offset: 0x00030F8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632240, RefRangeEnd = 632242, XrefRangeStart = 632221, XrefRangeEnd = 632240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterEventSystem(Object eventSystem)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventSystem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_UnregisterEventSystem_Public_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00032DD8 File Offset: 0x00030FD8
		public unsafe static DefaultEventSystem defaultEventSystem
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632242, XrefRangeEnd = 632255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_get_defaultEventSystem_Internal_Static_get_DefaultEventSystem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultEventSystem>(intPtr3) : null;
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00032E20 File Offset: 0x00031020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632255, XrefRangeEnd = 632306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateRuntimePanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_UpdateRuntimePanels_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00032E54 File Offset: 0x00031054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632319, RefRangeEnd = 632321, XrefRangeStart = 632306, XrefRangeEnd = 632319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MarkPotentiallyEmpty(PanelSettings settings)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_MarkPotentiallyEmpty_Internal_Static_Void_PanelSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00032EA0 File Offset: 0x000310A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632347, RefRangeEnd = 632348, XrefRangeStart = 632321, XrefRangeEnd = 632347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveUnusedPanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RemoveUnusedPanels_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00032ED4 File Offset: 0x000310D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632348, XrefRangeEnd = 632360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterPlayerloopCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_RegisterPlayerloopCallback_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x00032F08 File Offset: 0x00031108
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632360, XrefRangeEnd = 632365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnregisterPlayerloopCallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_UnregisterPlayerloopCallback_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x00032F3C File Offset: 0x0003113C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632369, RefRangeEnd = 632370, XrefRangeStart = 632365, XrefRangeEnd = 632369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPanelOrderingDirty()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_SetPanelOrderingDirty_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x00032F70 File Offset: 0x00031170
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 632379, RefRangeEnd = 632385, XrefRangeStart = 632370, XrefRangeEnd = 632379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<Panel> GetSortedPlayerPanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_GetSortedPlayerPanels_Internal_Static_List_1_Panel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Panel>>(intPtr3) : null;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x00032FB8 File Offset: 0x000311B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632418, RefRangeEnd = 632419, XrefRangeStart = 632385, XrefRangeEnd = 632418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SortPanels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_SortPanels_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00032FEC File Offset: 0x000311EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 632441, RefRangeEnd = 632443, XrefRangeStart = 632419, XrefRangeEnd = 632441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 MultiDisplayBottomLeftToPanelPosition(Vector2 position, out Nullable<int> targetDisplay)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_MultiDisplayBottomLeftToPanelPosition_Internal_Static_Vector2_Vector2_byref_Nullable_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			targetDisplay = ((intPtr4 == 0) ? null : new Nullable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x00033070 File Offset: 0x00031270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632443, XrefRangeEnd = 632450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 MultiDisplayToLocalScreenPosition(Vector2 position, out Nullable<int> targetDisplay)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_MultiDisplayToLocalScreenPosition_Internal_Static_Vector2_Vector2_byref_Nullable_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			targetDisplay = ((intPtr4 == 0) ? null : new Nullable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x000330F4 File Offset: 0x000312F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 632450, XrefRangeEnd = 632458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ScreenBottomLeftToPanelPosition(Vector2 position, int targetDisplay)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetDisplay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_ScreenBottomLeftToPanelPosition_Internal_Static_Vector2_Vector2_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0003315C File Offset: 0x0003135C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 632458, RefRangeEnd = 632459, XrefRangeStart = 632458, XrefRangeEnd = 632458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 ScreenBottomLeftToPanelDelta(Vector2 delta)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.NativeMethodInfoPtr_ScreenBottomLeftToPanelDelta_Internal_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x000331B0 File Offset: 0x000313B0
		// Note: this type is marked as 'beforefieldinit'.
		static UIElementsRuntimeUtility()
		{
			Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIElementsRuntimeUtility");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_onCreatePanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "onCreatePanel");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RegisteredPlayerloopCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_RegisteredPlayerloopCallback");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_SortedRuntimePanels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_SortedRuntimePanels");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_PanelOrderingDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_PanelOrderingDirty");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RepaintProfilerMarkerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_RepaintProfilerMarkerName");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RepaintProfilerMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_RepaintProfilerMarker");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_currentOverlayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "currentOverlayIndex");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_field_Private_Static_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "<activeEventSystem>k__BackingField");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_DefaultEventSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_DefaultEventSystem");
			UIElementsRuntimeUtility.NativeFieldInfoPtr_s_PotentiallyEmptyPanelSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "s_PotentiallyEmptyPanelSettings");
			UIElementsRuntimeUtility.NativeMethodInfoPtr_add_onCreatePanel_Public_Static_add_Void_Action_1_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664518);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_remove_onCreatePanel_Public_Static_rem_Void_Action_1_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664519);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_CreateEvent_Public_Static_EventBase_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664521);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_FindOrCreateRuntimePanel_Public_Static_BaseRuntimePanel_ScriptableObject_CreateRuntimePanelDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664522);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_DisposeRuntimePanel_Public_Static_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664523);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RegisterCachedPanelInternal_Private_Static_Void_Int32_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664524);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RemoveCachedPanelInternal_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664525);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RepaintOffscreenPanels_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664526);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RepaintOverlayPanel_Public_Static_Void_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664527);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_BeginRenderOverlays_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664528);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RenderOverlaysBeforePriority_Internal_Static_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664529);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_EndRenderOverlays_Internal_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664530);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_get_activeEventSystem_Internal_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664531);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_set_activeEventSystem_Private_Static_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664532);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_get_useDefaultEventSystem_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664533);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RegisterEventSystem_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664534);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_UnregisterEventSystem_Public_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664535);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_get_defaultEventSystem_Internal_Static_get_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664536);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_UpdateRuntimePanels_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664537);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_MarkPotentiallyEmpty_Internal_Static_Void_PanelSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664538);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RemoveUnusedPanels_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664539);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_RegisterPlayerloopCallback_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664540);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_UnregisterPlayerloopCallback_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664541);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_SetPanelOrderingDirty_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664542);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_GetSortedPlayerPanels_Internal_Static_List_1_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664543);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_SortPanels_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664544);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_MultiDisplayBottomLeftToPanelPosition_Internal_Static_Vector2_Vector2_byref_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664545);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_MultiDisplayToLocalScreenPosition_Internal_Static_Vector2_Vector2_byref_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664546);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_ScreenBottomLeftToPanelPosition_Internal_Static_Vector2_Vector2_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664547);
			UIElementsRuntimeUtility.NativeMethodInfoPtr_ScreenBottomLeftToPanelDelta_Internal_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, 100664548);
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x000022B4 File Offset: 0x000004B4
		public UIElementsRuntimeUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x000334F8 File Offset: 0x000316F8
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x00033523 File Offset: 0x00031723
		public unsafe static Action<BaseRuntimePanel> onCreatePanel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_onCreatePanel, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BaseRuntimePanel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_onCreatePanel, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00033538 File Offset: 0x00031738
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00033556 File Offset: 0x00031756
		public unsafe static bool s_RegisteredPlayerloopCallback
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RegisteredPlayerloopCallback, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RegisteredPlayerloopCallback, (void*)(&value));
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00033568 File Offset: 0x00031768
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00033593 File Offset: 0x00031793
		public unsafe static List<Panel> s_SortedRuntimePanels
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_SortedRuntimePanels, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Panel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_SortedRuntimePanels, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x000335A8 File Offset: 0x000317A8
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x000335C6 File Offset: 0x000317C6
		public unsafe static bool s_PanelOrderingDirty
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_PanelOrderingDirty, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_PanelOrderingDirty, (void*)(&value));
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x000335D8 File Offset: 0x000317D8
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x000335F8 File Offset: 0x000317F8
		public unsafe static string s_RepaintProfilerMarkerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RepaintProfilerMarkerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RepaintProfilerMarkerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x00033610 File Offset: 0x00031810
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x0003362E File Offset: 0x0003182E
		public unsafe static ProfilerMarker s_RepaintProfilerMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RepaintProfilerMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_RepaintProfilerMarker, (void*)(&value));
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00033640 File Offset: 0x00031840
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0003365E File Offset: 0x0003185E
		public unsafe static int currentOverlayIndex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_currentOverlayIndex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_currentOverlayIndex, (void*)(&value));
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00033670 File Offset: 0x00031870
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0003369B File Offset: 0x0003189B
		public unsafe static Object field_Private_Static_Object_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_field_Private_Static_Object_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_field_Private_Static_Object_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x000336B0 File Offset: 0x000318B0
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x000336DB File Offset: 0x000318DB
		public unsafe static DefaultEventSystem s_DefaultEventSystem
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_DefaultEventSystem, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultEventSystem>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_DefaultEventSystem, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x000336F0 File Offset: 0x000318F0
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x0003371B File Offset: 0x0003191B
		public unsafe static List<PanelSettings> s_PotentiallyEmptyPanelSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_PotentiallyEmptyPanelSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PanelSettings>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.NativeFieldInfoPtr_s_PotentiallyEmptyPanelSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060009E3 RID: 2531 RVA: 0x00003789 File Offset: 0x00001989
		public static void RepaintOverlayPanels()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeFieldInfoPtr_onCreatePanel;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeFieldInfoPtr_s_RegisteredPlayerloopCallback;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeFieldInfoPtr_s_SortedRuntimePanels;

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeFieldInfoPtr_s_PanelOrderingDirty;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeFieldInfoPtr_s_RepaintProfilerMarkerName;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeFieldInfoPtr_s_RepaintProfilerMarker;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeFieldInfoPtr_currentOverlayIndex;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_Object_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultEventSystem;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeFieldInfoPtr_s_PotentiallyEmptyPanelSettings;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr_add_onCreatePanel_Public_Static_add_Void_Action_1_BaseRuntimePanel_0;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeMethodInfoPtr_remove_onCreatePanel_Public_Static_rem_Void_Action_1_BaseRuntimePanel_0;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeMethodInfoPtr_CreateEvent_Public_Static_EventBase_Event_0;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeMethodInfoPtr_FindOrCreateRuntimePanel_Public_Static_BaseRuntimePanel_ScriptableObject_CreateRuntimePanelDelegate_0;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeMethodInfoPtr_DisposeRuntimePanel_Public_Static_Void_ScriptableObject_0;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCachedPanelInternal_Private_Static_Void_Int32_IPanel_0;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCachedPanelInternal_Private_Static_Void_Int32_0;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeMethodInfoPtr_RepaintOffscreenPanels_Public_Static_Void_0;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeMethodInfoPtr_RepaintOverlayPanel_Public_Static_Void_BaseRuntimePanel_0;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_BeginRenderOverlays_Internal_Static_Void_Int32_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_RenderOverlaysBeforePriority_Internal_Static_Void_Int32_Single_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_EndRenderOverlays_Internal_Static_Void_Int32_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr_get_activeEventSystem_Internal_Static_get_Object_0;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr_set_activeEventSystem_Private_Static_set_Void_Object_0;

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeMethodInfoPtr_get_useDefaultEventSystem_Internal_Static_get_Boolean_0;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeMethodInfoPtr_RegisterEventSystem_Public_Static_Void_Object_0;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterEventSystem_Public_Static_Void_Object_0;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultEventSystem_Internal_Static_get_DefaultEventSystem_0;

		// Token: 0x04000730 RID: 1840
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRuntimePanels_Public_Static_Void_0;

		// Token: 0x04000731 RID: 1841
		private static readonly IntPtr NativeMethodInfoPtr_MarkPotentiallyEmpty_Internal_Static_Void_PanelSettings_0;

		// Token: 0x04000732 RID: 1842
		private static readonly IntPtr NativeMethodInfoPtr_RemoveUnusedPanels_Internal_Static_Void_0;

		// Token: 0x04000733 RID: 1843
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPlayerloopCallback_Public_Static_Void_0;

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterPlayerloopCallback_Public_Static_Void_0;

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeMethodInfoPtr_SetPanelOrderingDirty_Internal_Static_Void_0;

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedPlayerPanels_Internal_Static_List_1_Panel_0;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeMethodInfoPtr_SortPanels_Private_Static_Void_0;

		// Token: 0x04000738 RID: 1848
		private static readonly IntPtr NativeMethodInfoPtr_MultiDisplayBottomLeftToPanelPosition_Internal_Static_Vector2_Vector2_byref_Nullable_1_Int32_0;

		// Token: 0x04000739 RID: 1849
		private static readonly IntPtr NativeMethodInfoPtr_MultiDisplayToLocalScreenPosition_Internal_Static_Vector2_Vector2_byref_Nullable_1_Int32_0;

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeMethodInfoPtr_ScreenBottomLeftToPanelPosition_Internal_Static_Vector2_Vector2_Int32_0;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeMethodInfoPtr_ScreenBottomLeftToPanelDelta_Internal_Static_Vector2_Vector2_0;

		// Token: 0x020000C3 RID: 195
		public sealed class CreateRuntimePanelDelegate : MulticastDelegate
		{
			// Token: 0x060009E4 RID: 2532 RVA: 0x00033730 File Offset: 0x00031930
			[CallerCount(294)]
			[CachedScanResults(RefRangeStart = 571959, RefRangeEnd = 572253, XrefRangeStart = 571959, XrefRangeEnd = 572253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CreateRuntimePanelDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.CreateRuntimePanelDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009E5 RID: 2533 RVA: 0x000337A8 File Offset: 0x000319A8
			[CallerCount(0)]
			public unsafe BaseRuntimePanel Invoke(ScriptableObject ownerObject)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.CreateRuntimePanelDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_BaseRuntimePanel_ScriptableObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr3) : null;
				}
			}

			// Token: 0x060009E6 RID: 2534 RVA: 0x00033815 File Offset: 0x00031A15
			// Note: this type is marked as 'beforefieldinit'.
			static CreateRuntimePanelDelegate()
			{
				Il2CppClassPointerStore<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "CreateRuntimePanelDelegate");
				UIElementsRuntimeUtility.CreateRuntimePanelDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>.NativeClassPtr, 100664549);
				UIElementsRuntimeUtility.CreateRuntimePanelDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_BaseRuntimePanel_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>.NativeClassPtr, 100664550);
			}

			// Token: 0x060009E7 RID: 2535 RVA: 0x00002ABA File Offset: 0x00000CBA
			public CreateRuntimePanelDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060009E8 RID: 2536 RVA: 0x00033853 File Offset: 0x00031A53
			public static implicit operator UIElementsRuntimeUtility.CreateRuntimePanelDelegate(Func<ScriptableObject, BaseRuntimePanel> A_0)
			{
				return DelegateSupport.ConvertDelegate<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>(A_0);
			}

			// Token: 0x060009E9 RID: 2537 RVA: 0x0003385B File Offset: 0x00031A5B
			public static UIElementsRuntimeUtility.CreateRuntimePanelDelegate operator +(UIElementsRuntimeUtility.CreateRuntimePanelDelegate A_0, UIElementsRuntimeUtility.CreateRuntimePanelDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>();
			}

			// Token: 0x060009EA RID: 2538 RVA: 0x00033869 File Offset: 0x00031A69
			public static UIElementsRuntimeUtility.CreateRuntimePanelDelegate operator -(UIElementsRuntimeUtility.CreateRuntimePanelDelegate A_0, UIElementsRuntimeUtility.CreateRuntimePanelDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<UIElementsRuntimeUtility.CreateRuntimePanelDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400073C RID: 1852
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400073D RID: 1853
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_BaseRuntimePanel_ScriptableObject_0;
		}

		// Token: 0x020000C4 RID: 196
		[ObfuscatedName("UnityEngine.UIElements.UIElementsRuntimeUtility/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique : Object
		{
			// Token: 0x060009EB RID: 2539 RVA: 0x0003387C File Offset: 0x00031A7C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009EC RID: 2540 RVA: 0x000338C8 File Offset: 0x00031AC8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__9_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr___cctor_b__9_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009ED RID: 2541 RVA: 0x0003390C File Offset: 0x00031B0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631879, XrefRangeEnd = 631923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__9_1(int displayIndex, int sortOrder)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref displayIndex;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sortOrder;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr___cctor_b__9_1_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009EE RID: 2542 RVA: 0x00033974 File Offset: 0x00031B74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631923, XrefRangeEnd = 631931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SortPanels_b__47_0(Panel a, Panel b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr__SortPanels_b__47_0_Internal_Int32_Panel_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060009EF RID: 2543 RVA: 0x000339F4 File Offset: 0x00031BF4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique()
			{
				Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UIElementsRuntimeUtility>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr);
				UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr, "<>9");
				UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeFieldInfoPtr___9__47_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr, "<>9__47_0");
				UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr, 100664552);
				UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr___cctor_b__9_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr, 100664553);
				UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr___cctor_b__9_1_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr, 100664554);
				UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeMethodInfoPtr__SortPanels_b__47_0_Internal_Int32_Panel_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>.NativeClassPtr, 100664555);
			}

			// Token: 0x060009F0 RID: 2544 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002FC RID: 764
			// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00033A98 File Offset: 0x00031C98
			// (set) Token: 0x060009F2 RID: 2546 RVA: 0x00033AC3 File Offset: 0x00031CC3
			public unsafe static UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002FD RID: 765
			// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00033AD8 File Offset: 0x00031CD8
			// (set) Token: 0x060009F4 RID: 2548 RVA: 0x00033B03 File Offset: 0x00031D03
			public unsafe static Comparison<Panel> __9__47_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeFieldInfoPtr___9__47_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Panel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UIElementsRuntimeUtility.ObjectCompilerGeneratedNPrivateSealedObCo1PaUnique.NativeFieldInfoPtr___9__47_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400073E RID: 1854
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400073F RID: 1855
			private static readonly IntPtr NativeFieldInfoPtr___9__47_0;

			// Token: 0x04000740 RID: 1856
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000741 RID: 1857
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_0_Internal_Void_0;

			// Token: 0x04000742 RID: 1858
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_1_Internal_Void_Int32_Int32_0;

			// Token: 0x04000743 RID: 1859
			private static readonly IntPtr NativeMethodInfoPtr__SortPanels_b__47_0_Internal_Int32_Panel_Panel_0;
		}

		// Token: 0x020000C5 RID: 197
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
