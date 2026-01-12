using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200005F RID: 95
	public class RectMask2D : UIBehaviour
	{
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00021408 File Offset: 0x0001F608
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00021458 File Offset: 0x0001F658
		public unsafe Vector4 padding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_get_padding_Public_get_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 999415, RefRangeEnd = 999416, XrefRangeStart = 999414, XrefRangeEnd = 999415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_set_padding_Public_set_Void_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x000214AC File Offset: 0x0001F6AC
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x000214FC File Offset: 0x0001F6FC
		public unsafe Vector2Int softness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_get_softness_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999416, XrefRangeEnd = 999417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_set_softness_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x00021550 File Offset: 0x0001F750
		public unsafe Canvas Canvas
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 999442, RefRangeEnd = 999448, XrefRangeStart = 999417, XrefRangeEnd = 999442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_get_Canvas_Internal_get_Canvas_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr3) : null;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x000215A8 File Offset: 0x0001F7A8
		public unsafe Rect canvasRect
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 999454, RefRangeEnd = 999456, XrefRangeStart = 999448, XrefRangeEnd = 999454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_get_canvasRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x000215F8 File Offset: 0x0001F7F8
		public unsafe RectTransform rectTransform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999456, XrefRangeEnd = 999460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr3) : null;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00021650 File Offset: 0x0001F850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999460, XrefRangeEnd = 999492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RectMask2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0002169C File Offset: 0x0001F89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999492, XrefRangeEnd = 999495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000216EC File Offset: 0x0001F8EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999495, XrefRangeEnd = 999507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0002173C File Offset: 0x0001F93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999507, XrefRangeEnd = 999509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0002178C File Offset: 0x0001F98C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999509, XrefRangeEnd = 999518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventCamera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_New_Boolean_Vector2_Camera_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x00021814 File Offset: 0x0001FA14
		public unsafe Rect rootCanvasRect
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 999529, RefRangeEnd = 999530, XrefRangeStart = 999518, XrefRangeEnd = 999529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_get_rootCanvasRect_Private_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00021864 File Offset: 0x0001FA64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999530, XrefRangeEnd = 999608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PerformClipping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_PerformClipping_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x000218B4 File Offset: 0x0001FAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999608, XrefRangeEnd = 999641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateClipSoftness()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_UpdateClipSoftness_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00021904 File Offset: 0x0001FB04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 999654, RefRangeEnd = 999655, XrefRangeStart = 999641, XrefRangeEnd = 999654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddClippable(IClippable clippable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clippable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_AddClippable_Public_Void_IClippable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00021960 File Offset: 0x0001FB60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 999672, RefRangeEnd = 999673, XrefRangeStart = 999655, XrefRangeEnd = 999672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveClippable(IClippable clippable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clippable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RectMask2D.NativeMethodInfoPtr_RemoveClippable_Public_Void_IClippable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x000219BC File Offset: 0x0001FBBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999673, XrefRangeEnd = 999675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnTransformParentChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_OnTransformParentChanged_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00021A0C File Offset: 0x0001FC0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCanvasHierarchyChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RectMask2D.NativeMethodInfoPtr_OnCanvasHierarchyChanged_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00021A5C File Offset: 0x0001FC5C
		// Note: this type is marked as 'beforefieldinit'.
		static RectMask2D()
		{
			Il2CppClassPointerStore<RectMask2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "RectMask2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr);
			RectMask2D.NativeFieldInfoPtr_m_VertexClipper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_VertexClipper");
			RectMask2D.NativeFieldInfoPtr_m_RectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_RectTransform");
			RectMask2D.NativeFieldInfoPtr_m_MaskableTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_MaskableTargets");
			RectMask2D.NativeFieldInfoPtr_m_ClipTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_ClipTargets");
			RectMask2D.NativeFieldInfoPtr_m_ShouldRecalculateClipRects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_ShouldRecalculateClipRects");
			RectMask2D.NativeFieldInfoPtr_m_Clippers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_Clippers");
			RectMask2D.NativeFieldInfoPtr_m_LastClipRectCanvasSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_LastClipRectCanvasSpace");
			RectMask2D.NativeFieldInfoPtr_m_ForceClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_ForceClip");
			RectMask2D.NativeFieldInfoPtr_m_Padding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_Padding");
			RectMask2D.NativeFieldInfoPtr_m_Softness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_Softness");
			RectMask2D.NativeFieldInfoPtr_m_Canvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_Canvas");
			RectMask2D.NativeFieldInfoPtr_m_Corners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, "m_Corners");
			RectMask2D.NativeMethodInfoPtr_get_padding_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664182);
			RectMask2D.NativeMethodInfoPtr_set_padding_Public_set_Void_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664183);
			RectMask2D.NativeMethodInfoPtr_get_softness_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664184);
			RectMask2D.NativeMethodInfoPtr_set_softness_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664185);
			RectMask2D.NativeMethodInfoPtr_get_Canvas_Internal_get_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664186);
			RectMask2D.NativeMethodInfoPtr_get_canvasRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664187);
			RectMask2D.NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664188);
			RectMask2D.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664189);
			RectMask2D.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664190);
			RectMask2D.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664191);
			RectMask2D.NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664192);
			RectMask2D.NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_New_Boolean_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664193);
			RectMask2D.NativeMethodInfoPtr_get_rootCanvasRect_Private_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664194);
			RectMask2D.NativeMethodInfoPtr_PerformClipping_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664195);
			RectMask2D.NativeMethodInfoPtr_UpdateClipSoftness_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664196);
			RectMask2D.NativeMethodInfoPtr_AddClippable_Public_Void_IClippable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664197);
			RectMask2D.NativeMethodInfoPtr_RemoveClippable_Public_Void_IClippable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664198);
			RectMask2D.NativeMethodInfoPtr_OnTransformParentChanged_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664199);
			RectMask2D.NativeMethodInfoPtr_OnCanvasHierarchyChanged_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RectMask2D>.NativeClassPtr, 100664200);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0000BF88 File Offset: 0x0000A188
		public RectMask2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x00021CF8 File Offset: 0x0001FEF8
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00021D2C File Offset: 0x0001FF2C
		public unsafe RectangularVertexClipper m_VertexClipper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_VertexClipper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectangularVertexClipper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_VertexClipper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x00021D54 File Offset: 0x0001FF54
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00021D88 File Offset: 0x0001FF88
		public unsafe RectTransform m_RectTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_RectTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_RectTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x00021DB0 File Offset: 0x0001FFB0
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x00021DE4 File Offset: 0x0001FFE4
		public unsafe HashSet<MaskableGraphic> m_MaskableTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_MaskableTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<MaskableGraphic>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_MaskableTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x00021E0C File Offset: 0x0002000C
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x00021E40 File Offset: 0x00020040
		public unsafe HashSet<IClippable> m_ClipTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_ClipTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<IClippable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_ClipTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x00021E68 File Offset: 0x00020068
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x00021E90 File Offset: 0x00020090
		public unsafe bool m_ShouldRecalculateClipRects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_ShouldRecalculateClipRects);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_ShouldRecalculateClipRects)) = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x00021EB4 File Offset: 0x000200B4
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x00021EE8 File Offset: 0x000200E8
		public unsafe List<RectMask2D> m_Clippers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Clippers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RectMask2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Clippers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x00021F10 File Offset: 0x00020110
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x00021F38 File Offset: 0x00020138
		public unsafe Rect m_LastClipRectCanvasSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_LastClipRectCanvasSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_LastClipRectCanvasSpace)) = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x00021F5C File Offset: 0x0002015C
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x00021F84 File Offset: 0x00020184
		public unsafe bool m_ForceClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_ForceClip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_ForceClip)) = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x00021FA8 File Offset: 0x000201A8
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x00021FD0 File Offset: 0x000201D0
		public unsafe Vector4 m_Padding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Padding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Padding)) = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x00021FF4 File Offset: 0x000201F4
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0002201C File Offset: 0x0002021C
		public unsafe Vector2Int m_Softness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Softness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Softness)) = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x00022040 File Offset: 0x00020240
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x00022074 File Offset: 0x00020274
		public unsafe Canvas m_Canvas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Canvas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Canvas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0002209C File Offset: 0x0002029C
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x000220D0 File Offset: 0x000202D0
		public unsafe Il2CppStructArray<Vector3> m_Corners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Corners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RectMask2D.NativeFieldInfoPtr_m_Corners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeFieldInfoPtr_m_VertexClipper;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeFieldInfoPtr_m_RectTransform;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeFieldInfoPtr_m_MaskableTargets;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeFieldInfoPtr_m_ClipTargets;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeFieldInfoPtr_m_ShouldRecalculateClipRects;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeFieldInfoPtr_m_Clippers;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeFieldInfoPtr_m_LastClipRectCanvasSpace;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeFieldInfoPtr_m_ForceClip;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeFieldInfoPtr_m_Padding;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeFieldInfoPtr_m_Softness;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeFieldInfoPtr_m_Canvas;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeFieldInfoPtr_m_Corners;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_get_padding_Public_get_Vector4_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_set_padding_Public_set_Void_Vector4_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_get_softness_Public_get_Vector2Int_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_set_softness_Public_set_Void_Vector2Int_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_get_Canvas_Internal_get_Canvas_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_get_canvasRect_Public_get_Rect_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_get_rectTransform_Public_get_RectTransform_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Protected_Virtual_Void_0;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_New_Boolean_Vector2_Camera_0;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeMethodInfoPtr_get_rootCanvasRect_Private_get_Rect_0;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeMethodInfoPtr_PerformClipping_Public_Virtual_New_Void_0;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_UpdateClipSoftness_Public_Virtual_New_Void_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_AddClippable_Public_Void_IClippable_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_RemoveClippable_Public_Void_IClippable_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_OnTransformParentChanged_Protected_Virtual_Void_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_OnCanvasHierarchyChanged_Protected_Virtual_Void_0;
	}
}
