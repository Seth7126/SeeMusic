using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001A8 RID: 424
	public class DebugUIHandlerCanvas : MonoBehaviour
	{
		// Token: 0x06001370 RID: 4976 RVA: 0x0005F414 File Offset: 0x0005D614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939615, XrefRangeEnd = 939642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0005F458 File Offset: 0x0005D658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939642, XrefRangeEnd = 939660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0005F49C File Offset: 0x0005D69C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505479, RefRangeEnd = 505481, XrefRangeStart = 505479, XrefRangeEnd = 505481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RequestHierarchyReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_RequestHierarchyReset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0005F4E0 File Offset: 0x0005D6E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 939688, RefRangeEnd = 939689, XrefRangeStart = 939660, XrefRangeEnd = 939688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAllHierarchy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_ResetAllHierarchy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0005F524 File Offset: 0x0005D724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 939792, RefRangeEnd = 939793, XrefRangeStart = 939689, XrefRangeEnd = 939792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rebuild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_Rebuild_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0005F568 File Offset: 0x0005D768
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 939862, RefRangeEnd = 939864, XrefRangeStart = 939793, XrefRangeEnd = 939862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Traverse(DebugUI.IContainer container, Transform parentTransform, DebugUIHandlerWidget parentUIHandler, ref DebugUIHandlerWidget selectedHandler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentTransform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentUIHandler);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(selectedHandler);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_Traverse_Private_Void_IContainer_Transform_DebugUIHandlerWidget_byref_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			selectedHandler = ((intPtr4 == 0) ? null : new DebugUIHandlerWidget(intPtr4));
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0005F62C File Offset: 0x0005D82C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939864, XrefRangeEnd = 939885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerWidget GetWidgetFromPath(string queryPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(queryPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_GetWidgetFromPath_Private_DebugUIHandlerWidget_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
			}
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0005F69C File Offset: 0x0005D89C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 939920, RefRangeEnd = 939926, XrefRangeStart = 939885, XrefRangeEnd = 939920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ActivatePanel(int index, DebugUIHandlerWidget selectedWidget = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(selectedWidget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_ActivatePanel_Private_Void_Int32_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0005F708 File Offset: 0x0005D908
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 939950, RefRangeEnd = 939954, XrefRangeStart = 939926, XrefRangeEnd = 939950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromNext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_ChangeSelection_Internal_Void_DebugUIHandlerWidget_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0005F774 File Offset: 0x0005D974
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 939962, RefRangeEnd = 939963, XrefRangeStart = 939954, XrefRangeEnd = 939962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectPreviousItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectPreviousItem_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0005F7B8 File Offset: 0x0005D9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939963, XrefRangeEnd = 939967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectNextPanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectNextPanel_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0005F7FC File Offset: 0x0005D9FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 939972, RefRangeEnd = 939973, XrefRangeStart = 939967, XrefRangeEnd = 939972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectPreviousPanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectPreviousPanel_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137C RID: 4988 RVA: 0x0005F840 File Offset: 0x0005DA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939973, XrefRangeEnd = 939981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectNextItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectNextItem_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137D RID: 4989 RVA: 0x0005F884 File Offset: 0x0005DA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939981, XrefRangeEnd = 939991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeSelectionValue(float multiplier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiplier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_ChangeSelectionValue_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0005F8D8 File Offset: 0x0005DAD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939991, XrefRangeEnd = 939995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ActivateSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_ActivateSelection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0005F91C File Offset: 0x0005DB1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 940048, RefRangeEnd = 940049, XrefRangeStart = 939995, XrefRangeEnd = 940048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_HandleInput_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x0005F960 File Offset: 0x0005DB60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 940060, RefRangeEnd = 940061, XrefRangeStart = 940049, XrefRangeEnd = 940060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScrollTarget(DebugUIHandlerWidget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0005F9BC File Offset: 0x0005DBBC
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerCanvas()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x0005FA08 File Offset: 0x0005DC08
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerCanvas()
		{
			Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerCanvas");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr);
			DebugUIHandlerCanvas.NativeFieldInfoPtr_m_DebugTreeState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "m_DebugTreeState");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_m_PrefabsMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "m_PrefabsMap");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_panelPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "panelPrefab");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_prefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "prefabs");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_m_UIPanels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "m_UIPanels");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_m_SelectedPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "m_SelectedPanel");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_m_SelectedWidget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "m_SelectedWidget");
			DebugUIHandlerCanvas.NativeFieldInfoPtr_m_CurrentQueryPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "m_CurrentQueryPath");
			DebugUIHandlerCanvas.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665403);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665404);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_RequestHierarchyReset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665405);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_ResetAllHierarchy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665406);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_Rebuild_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665407);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_Traverse_Private_Void_IContainer_Transform_DebugUIHandlerWidget_byref_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665408);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_GetWidgetFromPath_Private_DebugUIHandlerWidget_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665409);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_ActivatePanel_Private_Void_Int32_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665410);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_ChangeSelection_Internal_Void_DebugUIHandlerWidget_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665411);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectPreviousItem_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665412);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectNextPanel_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665413);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectPreviousPanel_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665414);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_SelectNextItem_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665415);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_ChangeSelectionValue_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665416);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_ActivateSelection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665417);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_HandleInput_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665418);
			DebugUIHandlerCanvas.NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665419);
			DebugUIHandlerCanvas.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, 100665420);
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x000022B8 File Offset: 0x000004B8
		public DebugUIHandlerCanvas(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x0005FC40 File Offset: 0x0005DE40
		// (set) Token: 0x06001385 RID: 4997 RVA: 0x0005FC68 File Offset: 0x0005DE68
		public unsafe int m_DebugTreeState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_DebugTreeState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_DebugTreeState)) = value;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x0005FC8C File Offset: 0x0005DE8C
		// (set) Token: 0x06001387 RID: 4999 RVA: 0x0005FCC0 File Offset: 0x0005DEC0
		public unsafe Dictionary<Type, Transform> m_PrefabsMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_PrefabsMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, Transform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_PrefabsMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x0005FCE8 File Offset: 0x0005DEE8
		// (set) Token: 0x06001389 RID: 5001 RVA: 0x0005FD1C File Offset: 0x0005DF1C
		public unsafe Transform panelPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_panelPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_panelPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x0005FD44 File Offset: 0x0005DF44
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x0005FD78 File Offset: 0x0005DF78
		public unsafe List<DebugUIPrefabBundle> prefabs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_prefabs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugUIPrefabBundle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_prefabs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x0005FDA0 File Offset: 0x0005DFA0
		// (set) Token: 0x0600138D RID: 5005 RVA: 0x0005FDD4 File Offset: 0x0005DFD4
		public unsafe List<DebugUIHandlerPanel> m_UIPanels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_UIPanels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugUIHandlerPanel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_UIPanels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x0005FDFC File Offset: 0x0005DFFC
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x0005FE24 File Offset: 0x0005E024
		public unsafe int m_SelectedPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_SelectedPanel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_SelectedPanel)) = value;
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x0005FE48 File Offset: 0x0005E048
		// (set) Token: 0x06001391 RID: 5009 RVA: 0x0005FE7C File Offset: 0x0005E07C
		public unsafe DebugUIHandlerWidget m_SelectedWidget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_SelectedWidget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_SelectedWidget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001392 RID: 5010 RVA: 0x0005FEA4 File Offset: 0x0005E0A4
		// (set) Token: 0x06001393 RID: 5011 RVA: 0x0005FECD File Offset: 0x0005E0CD
		public unsafe string m_CurrentQueryPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_CurrentQueryPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.NativeFieldInfoPtr_m_CurrentQueryPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000E1F RID: 3615
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugTreeState;

		// Token: 0x04000E20 RID: 3616
		private static readonly IntPtr NativeFieldInfoPtr_m_PrefabsMap;

		// Token: 0x04000E21 RID: 3617
		private static readonly IntPtr NativeFieldInfoPtr_panelPrefab;

		// Token: 0x04000E22 RID: 3618
		private static readonly IntPtr NativeFieldInfoPtr_prefabs;

		// Token: 0x04000E23 RID: 3619
		private static readonly IntPtr NativeFieldInfoPtr_m_UIPanels;

		// Token: 0x04000E24 RID: 3620
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedPanel;

		// Token: 0x04000E25 RID: 3621
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedWidget;

		// Token: 0x04000E26 RID: 3622
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentQueryPath;

		// Token: 0x04000E27 RID: 3623
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000E28 RID: 3624
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000E29 RID: 3625
		private static readonly IntPtr NativeMethodInfoPtr_RequestHierarchyReset_Internal_Void_0;

		// Token: 0x04000E2A RID: 3626
		private static readonly IntPtr NativeMethodInfoPtr_ResetAllHierarchy_Private_Void_0;

		// Token: 0x04000E2B RID: 3627
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Private_Void_0;

		// Token: 0x04000E2C RID: 3628
		private static readonly IntPtr NativeMethodInfoPtr_Traverse_Private_Void_IContainer_Transform_DebugUIHandlerWidget_byref_DebugUIHandlerWidget_0;

		// Token: 0x04000E2D RID: 3629
		private static readonly IntPtr NativeMethodInfoPtr_GetWidgetFromPath_Private_DebugUIHandlerWidget_String_0;

		// Token: 0x04000E2E RID: 3630
		private static readonly IntPtr NativeMethodInfoPtr_ActivatePanel_Private_Void_Int32_DebugUIHandlerWidget_0;

		// Token: 0x04000E2F RID: 3631
		private static readonly IntPtr NativeMethodInfoPtr_ChangeSelection_Internal_Void_DebugUIHandlerWidget_Boolean_0;

		// Token: 0x04000E30 RID: 3632
		private static readonly IntPtr NativeMethodInfoPtr_SelectPreviousItem_Internal_Void_0;

		// Token: 0x04000E31 RID: 3633
		private static readonly IntPtr NativeMethodInfoPtr_SelectNextPanel_Internal_Void_0;

		// Token: 0x04000E32 RID: 3634
		private static readonly IntPtr NativeMethodInfoPtr_SelectPreviousPanel_Internal_Void_0;

		// Token: 0x04000E33 RID: 3635
		private static readonly IntPtr NativeMethodInfoPtr_SelectNextItem_Internal_Void_0;

		// Token: 0x04000E34 RID: 3636
		private static readonly IntPtr NativeMethodInfoPtr_ChangeSelectionValue_Private_Void_Single_0;

		// Token: 0x04000E35 RID: 3637
		private static readonly IntPtr NativeMethodInfoPtr_ActivateSelection_Private_Void_0;

		// Token: 0x04000E36 RID: 3638
		private static readonly IntPtr NativeMethodInfoPtr_HandleInput_Private_Void_0;

		// Token: 0x04000E37 RID: 3639
		private static readonly IntPtr NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0;

		// Token: 0x04000E38 RID: 3640
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001A9 RID: 425
		[ObfuscatedName("UnityEngine.Rendering.UI.DebugUIHandlerCanvas/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique : Object
		{
			// Token: 0x06001394 RID: 5012 RVA: 0x0005FEF4 File Offset: 0x0005E0F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001395 RID: 5013 RVA: 0x0005FF40 File Offset: 0x0005E140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939609, XrefRangeEnd = 939610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Rebuild_b__12_0(DebugUI.Widget x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeMethodInfoPtr__Rebuild_b__12_0_Internal_Boolean_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001396 RID: 5014 RVA: 0x0005FFA8 File Offset: 0x0005E1A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939610, XrefRangeEnd = 939613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ActivatePanel_b__15_0(DebugUIHandlerPanel p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeMethodInfoPtr__ActivatePanel_b__15_0_Internal_Void_DebugUIHandlerPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001397 RID: 5015 RVA: 0x00060004 File Offset: 0x0005E204
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique()
			{
				Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr);
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr, "<>9");
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr, "<>9__12_0");
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr, "<>9__15_0");
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr, 100665422);
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeMethodInfoPtr__Rebuild_b__12_0_Internal_Boolean_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr, 100665423);
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeMethodInfoPtr__ActivatePanel_b__15_0_Internal_Void_DebugUIHandlerPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>.NativeClassPtr, 100665424);
			}

			// Token: 0x06001398 RID: 5016 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000565 RID: 1381
			// (get) Token: 0x06001399 RID: 5017 RVA: 0x000600A8 File Offset: 0x0005E2A8
			// (set) Token: 0x0600139A RID: 5018 RVA: 0x000600D3 File Offset: 0x0005E2D3
			public unsafe static DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000566 RID: 1382
			// (get) Token: 0x0600139B RID: 5019 RVA: 0x000600E8 File Offset: 0x0005E2E8
			// (set) Token: 0x0600139C RID: 5020 RVA: 0x00060113 File Offset: 0x0005E313
			public unsafe static Func<DebugUI.Widget, bool> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DebugUI.Widget, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000567 RID: 1383
			// (get) Token: 0x0600139D RID: 5021 RVA: 0x00060128 File Offset: 0x0005E328
			// (set) Token: 0x0600139E RID: 5022 RVA: 0x00060153 File Offset: 0x0005E353
			public unsafe static Action<DebugUIHandlerPanel> __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DebugUIHandlerPanel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedObFu2WiBoAc1DeUnique.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E39 RID: 3641
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000E3A RID: 3642
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x04000E3B RID: 3643
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x04000E3C RID: 3644
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000E3D RID: 3645
			private static readonly IntPtr NativeMethodInfoPtr__Rebuild_b__12_0_Internal_Boolean_Widget_0;

			// Token: 0x04000E3E RID: 3646
			private static readonly IntPtr NativeMethodInfoPtr__ActivatePanel_b__15_0_Internal_Void_DebugUIHandlerPanel_0;
		}

		// Token: 0x020001AA RID: 426
		[ObfuscatedName("UnityEngine.Rendering.UI.DebugUIHandlerCanvas/<>c__DisplayClass14_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStquUnique : Object
		{
			// Token: 0x0600139F RID: 5023 RVA: 0x00060168 File Offset: 0x0005E368
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStquUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013A0 RID: 5024 RVA: 0x000601B4 File Offset: 0x0005E3B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 939613, XrefRangeEnd = 939615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetWidgetFromPath_b__0(DebugUIHandlerWidget w)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeMethodInfoPtr__GetWidgetFromPath_b__0_Internal_Boolean_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060013A1 RID: 5025 RVA: 0x0006021C File Offset: 0x0005E41C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStquUnique()
			{
				Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUIHandlerCanvas>.NativeClassPtr, "<>c__DisplayClass14_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique>.NativeClassPtr);
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeFieldInfoPtr_queryPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique>.NativeClassPtr, "queryPath");
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique>.NativeClassPtr, 100665425);
				DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeMethodInfoPtr__GetWidgetFromPath_b__0_Internal_Boolean_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique>.NativeClassPtr, 100665426);
			}

			// Token: 0x060013A2 RID: 5026 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedStquUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000568 RID: 1384
			// (get) Token: 0x060013A3 RID: 5027 RVA: 0x00060284 File Offset: 0x0005E484
			// (set) Token: 0x060013A4 RID: 5028 RVA: 0x000602AD File Offset: 0x0005E4AD
			public unsafe string queryPath
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeFieldInfoPtr_queryPath);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerCanvas.ObjectCompilerGeneratedNPrivateSealedStquUnique.NativeFieldInfoPtr_queryPath), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000E3F RID: 3647
			private static readonly IntPtr NativeFieldInfoPtr_queryPath;

			// Token: 0x04000E40 RID: 3648
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000E41 RID: 3649
			private static readonly IntPtr NativeMethodInfoPtr__GetWidgetFromPath_b__0_Internal_Boolean_DebugUIHandlerWidget_0;
		}
	}
}
