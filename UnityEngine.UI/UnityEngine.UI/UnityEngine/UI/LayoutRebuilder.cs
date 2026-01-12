using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.Pool;

namespace UnityEngine.UI
{
	// Token: 0x02000050 RID: 80
	public class LayoutRebuilder : Object
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0001CD08 File Offset: 0x0001AF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997871, XrefRangeEnd = 997872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(RectTransform controller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_Initialize_Private_Void_RectTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001CD64 File Offset: 0x0001AF64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997872, XrefRangeEnd = 997873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_Clear_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001CDA8 File Offset: 0x0001AFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997873, XrefRangeEnd = 997877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReapplyDrivenProperties(RectTransform driven)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(driven);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_ReapplyDrivenProperties_Private_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001CDF4 File Offset: 0x0001AFF4
		public unsafe virtual Transform transform
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_get_transform_Public_Virtual_Final_New_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001CE4C File Offset: 0x0001B04C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997877, XrefRangeEnd = 997881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_IsDestroyed_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001CE9C File Offset: 0x0001B09C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 997900, RefRangeEnd = 997902, XrefRangeStart = 997881, XrefRangeEnd = 997900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StripDisabledBehavioursFromList(List<Component> components)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(components);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_StripDisabledBehavioursFromList_Private_Static_Void_List_1_Component_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001CEE8 File Offset: 0x0001B0E8
		[CallerCount(174)]
		[CachedScanResults(RefRangeStart = 997916, RefRangeEnd = 998090, XrefRangeStart = 997902, XrefRangeEnd = 997916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForceRebuildLayoutImmediate(RectTransform layoutRoot)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(layoutRoot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_ForceRebuildLayoutImmediate_Public_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001CF34 File Offset: 0x0001B134
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 998148, RefRangeEnd = 998149, XrefRangeStart = 998090, XrefRangeEnd = 998148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Rebuild(CanvasUpdate executing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref executing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_Rebuild_Public_Virtual_Final_New_Void_CanvasUpdate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001CF88 File Offset: 0x0001B188
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 998208, RefRangeEnd = 998211, XrefRangeStart = 998149, XrefRangeEnd = 998208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformLayoutControl(RectTransform rect, UnityAction<Component> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_PerformLayoutControl_Private_Void_RectTransform_UnityAction_1_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001CFFC File Offset: 0x0001B1FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 998257, RefRangeEnd = 998260, XrefRangeStart = 998211, XrefRangeEnd = 998257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformLayoutCalculation(RectTransform rect, UnityAction<Component> action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_PerformLayoutCalculation_Private_Void_RectTransform_UnityAction_1_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001D070 File Offset: 0x0001B270
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 998340, RefRangeEnd = 998356, XrefRangeStart = 998260, XrefRangeEnd = 998340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MarkLayoutForRebuild(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_MarkLayoutForRebuild_Public_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001D0BC File Offset: 0x0001B2BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 998383, RefRangeEnd = 998384, XrefRangeStart = 998356, XrefRangeEnd = 998383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ValidController(RectTransform layoutRoot, List<Component> comps)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(layoutRoot);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comps);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_ValidController_Private_Static_Boolean_RectTransform_List_1_Component_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001D12C File Offset: 0x0001B32C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998384, XrefRangeEnd = 998406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MarkLayoutRootForRebuild(RectTransform controller)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(controller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_MarkLayoutRootForRebuild_Private_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001D178 File Offset: 0x0001B378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998406, XrefRangeEnd = 998414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LayoutComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_LayoutComplete_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001D1BC File Offset: 0x0001B3BC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GraphicUpdateComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001D200 File Offset: 0x0001B400
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LayoutRebuilder.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001D25C File Offset: 0x0001B45C
		[CallerCount(0)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LayoutRebuilder.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001D2D0 File Offset: 0x0001B4D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998414, XrefRangeEnd = 998418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LayoutRebuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001D328 File Offset: 0x0001B528
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LayoutRebuilder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001D374 File Offset: 0x0001B574
		// Note: this type is marked as 'beforefieldinit'.
		static LayoutRebuilder()
		{
			Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "LayoutRebuilder");
			LayoutRebuilder.NativeFieldInfoPtr_m_ToRebuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, "m_ToRebuild");
			LayoutRebuilder.NativeFieldInfoPtr_m_CachedHashFromTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, "m_CachedHashFromTransform");
			LayoutRebuilder.NativeFieldInfoPtr_s_Rebuilders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, "s_Rebuilders");
			LayoutRebuilder.NativeMethodInfoPtr_Initialize_Private_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664057);
			LayoutRebuilder.NativeMethodInfoPtr_Clear_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664058);
			LayoutRebuilder.NativeMethodInfoPtr_ReapplyDrivenProperties_Private_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664060);
			LayoutRebuilder.NativeMethodInfoPtr_get_transform_Public_Virtual_Final_New_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664061);
			LayoutRebuilder.NativeMethodInfoPtr_IsDestroyed_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664062);
			LayoutRebuilder.NativeMethodInfoPtr_StripDisabledBehavioursFromList_Private_Static_Void_List_1_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664063);
			LayoutRebuilder.NativeMethodInfoPtr_ForceRebuildLayoutImmediate_Public_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664064);
			LayoutRebuilder.NativeMethodInfoPtr_Rebuild_Public_Virtual_Final_New_Void_CanvasUpdate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664065);
			LayoutRebuilder.NativeMethodInfoPtr_PerformLayoutControl_Private_Void_RectTransform_UnityAction_1_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664066);
			LayoutRebuilder.NativeMethodInfoPtr_PerformLayoutCalculation_Private_Void_RectTransform_UnityAction_1_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664067);
			LayoutRebuilder.NativeMethodInfoPtr_MarkLayoutForRebuild_Public_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664068);
			LayoutRebuilder.NativeMethodInfoPtr_ValidController_Private_Static_Boolean_RectTransform_List_1_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664069);
			LayoutRebuilder.NativeMethodInfoPtr_MarkLayoutRootForRebuild_Private_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664070);
			LayoutRebuilder.NativeMethodInfoPtr_LayoutComplete_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664071);
			LayoutRebuilder.NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664072);
			LayoutRebuilder.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664073);
			LayoutRebuilder.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664074);
			LayoutRebuilder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664075);
			LayoutRebuilder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, 100664076);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000025B8 File Offset: 0x000007B8
		public LayoutRebuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001D554 File Offset: 0x0001B754
		// (set) Token: 0x0600058E RID: 1422 RVA: 0x0001D588 File Offset: 0x0001B788
		public unsafe RectTransform m_ToRebuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LayoutRebuilder.NativeFieldInfoPtr_m_ToRebuild);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LayoutRebuilder.NativeFieldInfoPtr_m_ToRebuild), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001D5B0 File Offset: 0x0001B7B0
		// (set) Token: 0x06000590 RID: 1424 RVA: 0x0001D5D8 File Offset: 0x0001B7D8
		public unsafe int m_CachedHashFromTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LayoutRebuilder.NativeFieldInfoPtr_m_CachedHashFromTransform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LayoutRebuilder.NativeFieldInfoPtr_m_CachedHashFromTransform)) = value;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001D5FC File Offset: 0x0001B7FC
		// (set) Token: 0x06000592 RID: 1426 RVA: 0x0001D627 File Offset: 0x0001B827
		public unsafe static ObjectPool<LayoutRebuilder> s_Rebuilders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.NativeFieldInfoPtr_s_Rebuilders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<LayoutRebuilder>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.NativeFieldInfoPtr_s_Rebuilders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeFieldInfoPtr_m_ToRebuild;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedHashFromTransform;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_s_Rebuilders;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_RectTransform_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Private_Void_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr_ReapplyDrivenProperties_Private_Static_Void_RectTransform_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_get_transform_Public_Virtual_Final_New_get_Transform_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_IsDestroyed_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_StripDisabledBehavioursFromList_Private_Static_Void_List_1_Component_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_ForceRebuildLayoutImmediate_Public_Static_Void_RectTransform_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Public_Virtual_Final_New_Void_CanvasUpdate_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_PerformLayoutControl_Private_Void_RectTransform_UnityAction_1_Component_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_PerformLayoutCalculation_Private_Void_RectTransform_UnityAction_1_Component_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_MarkLayoutForRebuild_Public_Static_Void_RectTransform_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_ValidController_Private_Static_Boolean_RectTransform_List_1_Component_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_MarkLayoutRootForRebuild_Private_Static_Void_RectTransform_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_LayoutComplete_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_GraphicUpdateComplete_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000051 RID: 81
		[ObfuscatedName("UnityEngine.UI.LayoutRebuilder/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique : Object
		{
			// Token: 0x06000593 RID: 1427 RVA: 0x0001D63C File Offset: 0x0001B83C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000594 RID: 1428 RVA: 0x0001D688 File Offset: 0x0001B888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997831, XrefRangeEnd = 997835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LayoutRebuilder __cctor_b__5_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr___cctor_b__5_0_Internal_LayoutRebuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LayoutRebuilder>(intPtr3) : null;
			}

			// Token: 0x06000595 RID: 1429 RVA: 0x0001D6E0 File Offset: 0x0001B8E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997835, XrefRangeEnd = 997836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__5_1(LayoutRebuilder x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr___cctor_b__5_1_Internal_Void_LayoutRebuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000596 RID: 1430 RVA: 0x0001D73C File Offset: 0x0001B93C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997836, XrefRangeEnd = 997839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _StripDisabledBehavioursFromList_b__10_0(Component e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__StripDisabledBehavioursFromList_b__10_0_Internal_Boolean_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997839, XrefRangeEnd = 997847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Rebuild_b__12_0(Component e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_0_Internal_Void_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000598 RID: 1432 RVA: 0x0001D800 File Offset: 0x0001BA00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997847, XrefRangeEnd = 997855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Rebuild_b__12_1(Component e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_1_Internal_Void_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x0001D85C File Offset: 0x0001BA5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997855, XrefRangeEnd = 997863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Rebuild_b__12_2(Component e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_2_Internal_Void_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600059A RID: 1434 RVA: 0x0001D8B8 File Offset: 0x0001BAB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 997863, XrefRangeEnd = 997871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Rebuild_b__12_3(Component e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_3_Internal_Void_Component_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600059B RID: 1435 RVA: 0x0001D914 File Offset: 0x0001BB14
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique()
			{
				Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LayoutRebuilder>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, "<>9");
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, "<>9__10_0");
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, "<>9__12_0");
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, "<>9__12_1");
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, "<>9__12_2");
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, "<>9__12_3");
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664078);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr___cctor_b__5_0_Internal_LayoutRebuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664079);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr___cctor_b__5_1_Internal_Void_LayoutRebuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664080);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__StripDisabledBehavioursFromList_b__10_0_Internal_Boolean_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664081);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_0_Internal_Void_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664082);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_1_Internal_Void_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664083);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_2_Internal_Void_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664084);
				LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeMethodInfoPtr__Rebuild_b__12_3_Internal_Void_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>.NativeClassPtr, 100664085);
			}

			// Token: 0x0600059C RID: 1436 RVA: 0x000025B8 File Offset: 0x000007B8
			public ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001DA58 File Offset: 0x0001BC58
			// (set) Token: 0x0600059E RID: 1438 RVA: 0x0001DA83 File Offset: 0x0001BC83
			public unsafe static LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001DA98 File Offset: 0x0001BC98
			// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001DAC3 File Offset: 0x0001BCC3
			public unsafe static Predicate<Component> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Component>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E4 RID: 484
			// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001DAD8 File Offset: 0x0001BCD8
			// (set) Token: 0x060005A2 RID: 1442 RVA: 0x0001DB03 File Offset: 0x0001BD03
			public unsafe static UnityAction<Component> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<Component>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E5 RID: 485
			// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0001DB18 File Offset: 0x0001BD18
			// (set) Token: 0x060005A4 RID: 1444 RVA: 0x0001DB43 File Offset: 0x0001BD43
			public unsafe static UnityAction<Component> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<Component>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E6 RID: 486
			// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001DB58 File Offset: 0x0001BD58
			// (set) Token: 0x060005A6 RID: 1446 RVA: 0x0001DB83 File Offset: 0x0001BD83
			public unsafe static UnityAction<Component> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<Component>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E7 RID: 487
			// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0001DB98 File Offset: 0x0001BD98
			// (set) Token: 0x060005A8 RID: 1448 RVA: 0x0001DBC3 File Offset: 0x0001BDC3
			public unsafe static UnityAction<Component> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityAction<Component>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutRebuilder.ObjectCompilerGeneratedNPrivateSealedObPr1CoUn1CoUn1CoUnique.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__5_0_Internal_LayoutRebuilder_0;

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__5_1_Internal_Void_LayoutRebuilder_0;

			// Token: 0x04000493 RID: 1171
			private static readonly IntPtr NativeMethodInfoPtr__StripDisabledBehavioursFromList_b__10_0_Internal_Boolean_Component_0;

			// Token: 0x04000494 RID: 1172
			private static readonly IntPtr NativeMethodInfoPtr__Rebuild_b__12_0_Internal_Void_Component_0;

			// Token: 0x04000495 RID: 1173
			private static readonly IntPtr NativeMethodInfoPtr__Rebuild_b__12_1_Internal_Void_Component_0;

			// Token: 0x04000496 RID: 1174
			private static readonly IntPtr NativeMethodInfoPtr__Rebuild_b__12_2_Internal_Void_Component_0;

			// Token: 0x04000497 RID: 1175
			private static readonly IntPtr NativeMethodInfoPtr__Rebuild_b__12_3_Internal_Void_Component_0;
		}
	}
}
