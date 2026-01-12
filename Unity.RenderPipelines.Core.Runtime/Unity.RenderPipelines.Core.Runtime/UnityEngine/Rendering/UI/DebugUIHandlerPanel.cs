using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001B9 RID: 441
	public class DebugUIHandlerPanel : MonoBehaviour
	{
		// Token: 0x06001495 RID: 5269 RVA: 0x000647CC File Offset: 0x000629CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940688, XrefRangeEnd = 940702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00064810 File Offset: 0x00062A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940702, XrefRangeEnd = 940704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPanel(DebugUI.Panel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_SetPanel_Internal_Void_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x0006486C File Offset: 0x00062A6C
		[CallerCount(0)]
		public unsafe DebugUI.Panel GetPanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_GetPanel_Internal_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr3) : null;
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x000648C4 File Offset: 0x00062AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940704, XrefRangeEnd = 940708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectNextItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_SelectNextItem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x00064908 File Offset: 0x00062B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940708, XrefRangeEnd = 940713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SelectPreviousItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_SelectPreviousItem_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0006494C File Offset: 0x00062B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940713, XrefRangeEnd = 940719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnScrollbarClicked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_OnScrollbarClicked_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x00064990 File Offset: 0x00062B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScrollTarget(DebugUIHandlerWidget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000649EC File Offset: 0x00062BEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 940738, RefRangeEnd = 940739, XrefRangeStart = 940719, XrefRangeEnd = 940738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateScroll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_UpdateScroll_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x00064A30 File Offset: 0x00062C30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 940749, RefRangeEnd = 940751, XrefRangeStart = 940739, XrefRangeEnd = 940749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetYPosInScroll(RectTransform target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_GetYPosInScroll_Private_Single_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x00064A98 File Offset: 0x00062C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940751, XrefRangeEnd = 940756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerWidget GetFirstItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_GetFirstItem_Internal_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr3) : null;
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x00064AF0 File Offset: 0x00062CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940756, XrefRangeEnd = 940762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetDebugManager()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr_ResetDebugManager_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x00064B34 File Offset: 0x00062D34
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerPanel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerPanel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00064B80 File Offset: 0x00062D80
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerPanel()
		{
			Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerPanel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr);
			DebugUIHandlerPanel.NativeFieldInfoPtr_nameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "nameLabel");
			DebugUIHandlerPanel.NativeFieldInfoPtr_scrollRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "scrollRect");
			DebugUIHandlerPanel.NativeFieldInfoPtr_viewport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "viewport");
			DebugUIHandlerPanel.NativeFieldInfoPtr_Canvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "Canvas");
			DebugUIHandlerPanel.NativeFieldInfoPtr_m_ScrollTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "m_ScrollTransform");
			DebugUIHandlerPanel.NativeFieldInfoPtr_m_ContentTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "m_ContentTransform");
			DebugUIHandlerPanel.NativeFieldInfoPtr_m_MaskTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "m_MaskTransform");
			DebugUIHandlerPanel.NativeFieldInfoPtr_m_ScrollTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "m_ScrollTarget");
			DebugUIHandlerPanel.NativeFieldInfoPtr_m_Panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, "m_Panel");
			DebugUIHandlerPanel.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665526);
			DebugUIHandlerPanel.NativeMethodInfoPtr_SetPanel_Internal_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665527);
			DebugUIHandlerPanel.NativeMethodInfoPtr_GetPanel_Internal_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665528);
			DebugUIHandlerPanel.NativeMethodInfoPtr_SelectNextItem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665529);
			DebugUIHandlerPanel.NativeMethodInfoPtr_SelectPreviousItem_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665530);
			DebugUIHandlerPanel.NativeMethodInfoPtr_OnScrollbarClicked_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665531);
			DebugUIHandlerPanel.NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665532);
			DebugUIHandlerPanel.NativeMethodInfoPtr_UpdateScroll_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665533);
			DebugUIHandlerPanel.NativeMethodInfoPtr_GetYPosInScroll_Private_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665534);
			DebugUIHandlerPanel.NativeMethodInfoPtr_GetFirstItem_Internal_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665535);
			DebugUIHandlerPanel.NativeMethodInfoPtr_ResetDebugManager_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665536);
			DebugUIHandlerPanel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerPanel>.NativeClassPtr, 100665537);
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x000022B8 File Offset: 0x000004B8
		public DebugUIHandlerPanel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x00064D54 File Offset: 0x00062F54
		// (set) Token: 0x060014A4 RID: 5284 RVA: 0x00064D88 File Offset: 0x00062F88
		public unsafe Text nameLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_nameLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_nameLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x00064DB0 File Offset: 0x00062FB0
		// (set) Token: 0x060014A6 RID: 5286 RVA: 0x00064DE4 File Offset: 0x00062FE4
		public unsafe ScrollRect scrollRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_scrollRect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollRect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_scrollRect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x00064E0C File Offset: 0x0006300C
		// (set) Token: 0x060014A8 RID: 5288 RVA: 0x00064E40 File Offset: 0x00063040
		public unsafe RectTransform viewport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_viewport);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_viewport), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x00064E68 File Offset: 0x00063068
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x00064E9C File Offset: 0x0006309C
		public unsafe DebugUIHandlerCanvas Canvas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_Canvas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerCanvas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_Canvas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x00064EC4 File Offset: 0x000630C4
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x00064EF8 File Offset: 0x000630F8
		public unsafe RectTransform m_ScrollTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_ScrollTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_ScrollTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x00064F20 File Offset: 0x00063120
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x00064F54 File Offset: 0x00063154
		public unsafe RectTransform m_ContentTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_ContentTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_ContentTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x00064F7C File Offset: 0x0006317C
		// (set) Token: 0x060014B0 RID: 5296 RVA: 0x00064FB0 File Offset: 0x000631B0
		public unsafe RectTransform m_MaskTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_MaskTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_MaskTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x00064FD8 File Offset: 0x000631D8
		// (set) Token: 0x060014B2 RID: 5298 RVA: 0x0006500C File Offset: 0x0006320C
		public unsafe DebugUIHandlerWidget m_ScrollTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_ScrollTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerWidget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_ScrollTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x00065034 File Offset: 0x00063234
		// (set) Token: 0x060014B4 RID: 5300 RVA: 0x00065068 File Offset: 0x00063268
		public unsafe DebugUI.Panel m_Panel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_Panel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerPanel.NativeFieldInfoPtr_m_Panel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EDD RID: 3805
		private static readonly IntPtr NativeFieldInfoPtr_nameLabel;

		// Token: 0x04000EDE RID: 3806
		private static readonly IntPtr NativeFieldInfoPtr_scrollRect;

		// Token: 0x04000EDF RID: 3807
		private static readonly IntPtr NativeFieldInfoPtr_viewport;

		// Token: 0x04000EE0 RID: 3808
		private static readonly IntPtr NativeFieldInfoPtr_Canvas;

		// Token: 0x04000EE1 RID: 3809
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollTransform;

		// Token: 0x04000EE2 RID: 3810
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentTransform;

		// Token: 0x04000EE3 RID: 3811
		private static readonly IntPtr NativeFieldInfoPtr_m_MaskTransform;

		// Token: 0x04000EE4 RID: 3812
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollTarget;

		// Token: 0x04000EE5 RID: 3813
		private static readonly IntPtr NativeFieldInfoPtr_m_Panel;

		// Token: 0x04000EE6 RID: 3814
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000EE7 RID: 3815
		private static readonly IntPtr NativeMethodInfoPtr_SetPanel_Internal_Void_Panel_0;

		// Token: 0x04000EE8 RID: 3816
		private static readonly IntPtr NativeMethodInfoPtr_GetPanel_Internal_Panel_0;

		// Token: 0x04000EE9 RID: 3817
		private static readonly IntPtr NativeMethodInfoPtr_SelectNextItem_Public_Void_0;

		// Token: 0x04000EEA RID: 3818
		private static readonly IntPtr NativeMethodInfoPtr_SelectPreviousItem_Public_Void_0;

		// Token: 0x04000EEB RID: 3819
		private static readonly IntPtr NativeMethodInfoPtr_OnScrollbarClicked_Public_Void_0;

		// Token: 0x04000EEC RID: 3820
		private static readonly IntPtr NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0;

		// Token: 0x04000EED RID: 3821
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScroll_Internal_Void_0;

		// Token: 0x04000EEE RID: 3822
		private static readonly IntPtr NativeMethodInfoPtr_GetYPosInScroll_Private_Single_RectTransform_0;

		// Token: 0x04000EEF RID: 3823
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstItem_Internal_DebugUIHandlerWidget_0;

		// Token: 0x04000EF0 RID: 3824
		private static readonly IntPtr NativeMethodInfoPtr_ResetDebugManager_Public_Void_0;

		// Token: 0x04000EF1 RID: 3825
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
