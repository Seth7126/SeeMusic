using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024C RID: 588
	public sealed class UIDocument : MonoBehaviour
	{
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x0008BC34 File Offset: 0x00089E34
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x0008BC8C File Offset: 0x00089E8C
		public unsafe PanelSettings panelSettings
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 652911, RefRangeEnd = 652991, XrefRangeStart = 652911, XrefRangeEnd = 652911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_get_panelSettings_Public_get_PanelSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PanelSettings>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 653032, RefRangeEnd = 653035, XrefRangeStart = 652991, XrefRangeEnd = 653032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_set_panelSettings_Public_set_Void_PanelSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x0008BCE8 File Offset: 0x00089EE8
		// (set) Token: 0x06001DA0 RID: 7584 RVA: 0x0008BD40 File Offset: 0x00089F40
		public unsafe UIDocument parentUI
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_get_parentUI_Public_get_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UIDocument>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_set_parentUI_Private_set_Void_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x0008BD9C File Offset: 0x00089F9C
		// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x0008BDF4 File Offset: 0x00089FF4
		public unsafe VisualTreeAsset visualTreeAsset
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 649186, RefRangeEnd = 649213, XrefRangeStart = 649186, XrefRangeEnd = 649213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_get_visualTreeAsset_Public_get_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653035, XrefRangeEnd = 653037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_set_visualTreeAsset_Public_set_Void_VisualTreeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x0008BE50 File Offset: 0x0008A050
		public unsafe VisualElement rootVisualElement
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 626443, RefRangeEnd = 626452, XrefRangeStart = 626443, XrefRangeEnd = 626452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_get_rootVisualElement_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001DA4 RID: 7588 RVA: 0x0008BEA8 File Offset: 0x0008A0A8
		public unsafe int firstChildInserIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_get_firstChildInserIndex_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001DA5 RID: 7589 RVA: 0x0008BEF8 File Offset: 0x0008A0F8
		// (set) Token: 0x06001DA6 RID: 7590 RVA: 0x0008BF48 File Offset: 0x0008A148
		public unsafe float sortingOrder
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_get_sortingOrder_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653037, XrefRangeEnd = 653038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x0008BF9C File Offset: 0x0008A19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653038, XrefRangeEnd = 653039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplySortingOrder()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_ApplySortingOrder_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x0008BFE0 File Offset: 0x0008A1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653039, XrefRangeEnd = 653045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIDocument()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UIDocument>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0008C02C File Offset: 0x0008A22C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653045, XrefRangeEnd = 653046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0008C070 File Offset: 0x0008A270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653046, XrefRangeEnd = 653056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x0008C0B4 File Offset: 0x0008A2B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 653076, RefRangeEnd = 653079, XrefRangeStart = 653056, XrefRangeEnd = 653076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupFromHierarchy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_SetupFromHierarchy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x0008C0F8 File Offset: 0x0008A2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653079, XrefRangeEnd = 653088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UIDocument FindUIDocumentParent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_FindUIDocumentParent_Private_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UIDocument>(intPtr3) : null;
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x0008C150 File Offset: 0x0008A350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653088, XrefRangeEnd = 653102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x0008C194 File Offset: 0x0008A394
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653113, RefRangeEnd = 653114, XrefRangeStart = 653102, XrefRangeEnd = 653113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChildAndInsertContentToVisualTree(UIDocument child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_AddChildAndInsertContentToVisualTree_Private_Void_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x0008C1F0 File Offset: 0x0008A3F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653114, XrefRangeEnd = 653118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveChild(UIDocument child)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(child);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_RemoveChild_Private_Void_UIDocument_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0008C24C File Offset: 0x0008A44C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 653190, RefRangeEnd = 653193, XrefRangeStart = 653118, XrefRangeEnd = 653190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecreateUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_RecreateUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x0008C290 File Offset: 0x0008A490
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 653200, RefRangeEnd = 653201, XrefRangeStart = 653193, XrefRangeEnd = 653200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupRootClassList()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_SetupRootClassList_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x0008C2D4 File Offset: 0x0008A4D4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 653210, RefRangeEnd = 653216, XrefRangeStart = 653201, XrefRangeEnd = 653210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRootVisualElementToTree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_AddRootVisualElementToTree_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x0008C318 File Offset: 0x0008A518
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653224, RefRangeEnd = 653226, XrefRangeStart = 653216, XrefRangeEnd = 653224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveFromHierarchy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_RemoveFromHierarchy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x0008C35C File Offset: 0x0008A55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653226, XrefRangeEnd = 653228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x0008C3A0 File Offset: 0x0008A5A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653228, XrefRangeEnd = 653256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTransformChildrenChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_OnTransformChildrenChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x0008C3E4 File Offset: 0x0008A5E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 653256, XrefRangeEnd = 653257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTransformParentChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_OnTransformParentChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0008C428 File Offset: 0x0008A628
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 653267, RefRangeEnd = 653269, XrefRangeStart = 653257, XrefRangeEnd = 653267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReactToHierarchyChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UIDocument.NativeMethodInfoPtr_ReactToHierarchyChanged_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x0008C46C File Offset: 0x0008A66C
		// Note: this type is marked as 'beforefieldinit'.
		static UIDocument()
		{
			Il2CppClassPointerStore<UIDocument>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UIDocument");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UIDocument>.NativeClassPtr);
			UIDocument.NativeFieldInfoPtr_k_RootStyleClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "k_RootStyleClassName");
			UIDocument.NativeFieldInfoPtr_k_VisualElementNameSuffix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "k_VisualElementNameSuffix");
			UIDocument.NativeFieldInfoPtr_k_DefaultSortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "k_DefaultSortingOrder");
			UIDocument.NativeFieldInfoPtr_s_CurrentUIDocumentCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "s_CurrentUIDocumentCounter");
			UIDocument.NativeFieldInfoPtr_m_UIDocumentCreationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_UIDocumentCreationIndex");
			UIDocument.NativeFieldInfoPtr_m_PanelSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_PanelSettings");
			UIDocument.NativeFieldInfoPtr_m_PreviousPanelSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_PreviousPanelSettings");
			UIDocument.NativeFieldInfoPtr_m_ParentUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_ParentUI");
			UIDocument.NativeFieldInfoPtr_m_ChildrenContent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_ChildrenContent");
			UIDocument.NativeFieldInfoPtr_m_ChildrenContentCopy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_ChildrenContentCopy");
			UIDocument.NativeFieldInfoPtr_sourceAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "sourceAsset");
			UIDocument.NativeFieldInfoPtr_m_RootVisualElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_RootVisualElement");
			UIDocument.NativeFieldInfoPtr_m_FirstChildInsertIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_FirstChildInsertIndex");
			UIDocument.NativeFieldInfoPtr_m_SortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, "m_SortingOrder");
			UIDocument.NativeMethodInfoPtr_get_panelSettings_Public_get_PanelSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666749);
			UIDocument.NativeMethodInfoPtr_set_panelSettings_Public_set_Void_PanelSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666750);
			UIDocument.NativeMethodInfoPtr_get_parentUI_Public_get_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666751);
			UIDocument.NativeMethodInfoPtr_set_parentUI_Private_set_Void_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666752);
			UIDocument.NativeMethodInfoPtr_get_visualTreeAsset_Public_get_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666753);
			UIDocument.NativeMethodInfoPtr_set_visualTreeAsset_Public_set_Void_VisualTreeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666754);
			UIDocument.NativeMethodInfoPtr_get_rootVisualElement_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666755);
			UIDocument.NativeMethodInfoPtr_get_firstChildInserIndex_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666756);
			UIDocument.NativeMethodInfoPtr_get_sortingOrder_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666757);
			UIDocument.NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666758);
			UIDocument.NativeMethodInfoPtr_ApplySortingOrder_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666759);
			UIDocument.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666760);
			UIDocument.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666761);
			UIDocument.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666762);
			UIDocument.NativeMethodInfoPtr_SetupFromHierarchy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666763);
			UIDocument.NativeMethodInfoPtr_FindUIDocumentParent_Private_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666764);
			UIDocument.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666765);
			UIDocument.NativeMethodInfoPtr_AddChildAndInsertContentToVisualTree_Private_Void_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666766);
			UIDocument.NativeMethodInfoPtr_RemoveChild_Private_Void_UIDocument_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666767);
			UIDocument.NativeMethodInfoPtr_RecreateUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666768);
			UIDocument.NativeMethodInfoPtr_SetupRootClassList_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666769);
			UIDocument.NativeMethodInfoPtr_AddRootVisualElementToTree_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666770);
			UIDocument.NativeMethodInfoPtr_RemoveFromHierarchy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666771);
			UIDocument.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666772);
			UIDocument.NativeMethodInfoPtr_OnTransformChildrenChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666773);
			UIDocument.NativeMethodInfoPtr_OnTransformParentChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666774);
			UIDocument.NativeMethodInfoPtr_ReactToHierarchyChanged_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UIDocument>.NativeClassPtr, 100666775);
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x0008C7D0 File Offset: 0x0008A9D0
		public UIDocument(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06001DBA RID: 7610 RVA: 0x0008C7DC File Offset: 0x0008A9DC
		// (set) Token: 0x06001DBB RID: 7611 RVA: 0x0008C7FC File Offset: 0x0008A9FC
		public unsafe static string k_RootStyleClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIDocument.NativeFieldInfoPtr_k_RootStyleClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIDocument.NativeFieldInfoPtr_k_RootStyleClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06001DBC RID: 7612 RVA: 0x0008C814 File Offset: 0x0008AA14
		// (set) Token: 0x06001DBD RID: 7613 RVA: 0x0008C834 File Offset: 0x0008AA34
		public unsafe static string k_VisualElementNameSuffix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UIDocument.NativeFieldInfoPtr_k_VisualElementNameSuffix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIDocument.NativeFieldInfoPtr_k_VisualElementNameSuffix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001DBE RID: 7614 RVA: 0x0008C84C File Offset: 0x0008AA4C
		// (set) Token: 0x06001DBF RID: 7615 RVA: 0x0008C86A File Offset: 0x0008AA6A
		public unsafe static int k_DefaultSortingOrder
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIDocument.NativeFieldInfoPtr_k_DefaultSortingOrder, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIDocument.NativeFieldInfoPtr_k_DefaultSortingOrder, (void*)(&value));
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x0008C87C File Offset: 0x0008AA7C
		// (set) Token: 0x06001DC1 RID: 7617 RVA: 0x0008C89A File Offset: 0x0008AA9A
		public unsafe static int s_CurrentUIDocumentCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UIDocument.NativeFieldInfoPtr_s_CurrentUIDocumentCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UIDocument.NativeFieldInfoPtr_s_CurrentUIDocumentCounter, (void*)(&value));
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x0008C8AC File Offset: 0x0008AAAC
		// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x0008C8D4 File Offset: 0x0008AAD4
		public unsafe int m_UIDocumentCreationIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_UIDocumentCreationIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_UIDocumentCreationIndex)) = value;
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x0008C8F8 File Offset: 0x0008AAF8
		// (set) Token: 0x06001DC5 RID: 7621 RVA: 0x0008C92C File Offset: 0x0008AB2C
		public unsafe PanelSettings m_PanelSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_PanelSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_PanelSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x0008C954 File Offset: 0x0008AB54
		// (set) Token: 0x06001DC7 RID: 7623 RVA: 0x0008C988 File Offset: 0x0008AB88
		public unsafe PanelSettings m_PreviousPanelSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_PreviousPanelSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PanelSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_PreviousPanelSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x0008C9B0 File Offset: 0x0008ABB0
		// (set) Token: 0x06001DC9 RID: 7625 RVA: 0x0008C9E4 File Offset: 0x0008ABE4
		public unsafe UIDocument m_ParentUI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_ParentUI);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIDocument>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_ParentUI), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06001DCA RID: 7626 RVA: 0x0008CA0C File Offset: 0x0008AC0C
		// (set) Token: 0x06001DCB RID: 7627 RVA: 0x0008CA40 File Offset: 0x0008AC40
		public unsafe UIDocumentList m_ChildrenContent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_ChildrenContent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIDocumentList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_ChildrenContent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06001DCC RID: 7628 RVA: 0x0008CA68 File Offset: 0x0008AC68
		// (set) Token: 0x06001DCD RID: 7629 RVA: 0x0008CA9C File Offset: 0x0008AC9C
		public unsafe List<UIDocument> m_ChildrenContentCopy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_ChildrenContentCopy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UIDocument>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_ChildrenContentCopy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06001DCE RID: 7630 RVA: 0x0008CAC4 File Offset: 0x0008ACC4
		// (set) Token: 0x06001DCF RID: 7631 RVA: 0x0008CAF8 File Offset: 0x0008ACF8
		public unsafe VisualTreeAsset sourceAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_sourceAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualTreeAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_sourceAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06001DD0 RID: 7632 RVA: 0x0008CB20 File Offset: 0x0008AD20
		// (set) Token: 0x06001DD1 RID: 7633 RVA: 0x0008CB54 File Offset: 0x0008AD54
		public unsafe VisualElement m_RootVisualElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_RootVisualElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_RootVisualElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06001DD2 RID: 7634 RVA: 0x0008CB7C File Offset: 0x0008AD7C
		// (set) Token: 0x06001DD3 RID: 7635 RVA: 0x0008CBA4 File Offset: 0x0008ADA4
		public unsafe int m_FirstChildInsertIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_FirstChildInsertIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_FirstChildInsertIndex)) = value;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x0008CBC8 File Offset: 0x0008ADC8
		// (set) Token: 0x06001DD5 RID: 7637 RVA: 0x0008CBF0 File Offset: 0x0008ADF0
		public unsafe float m_SortingOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_SortingOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UIDocument.NativeFieldInfoPtr_m_SortingOrder)) = value;
			}
		}

		// Token: 0x04001454 RID: 5204
		private static readonly IntPtr NativeFieldInfoPtr_k_RootStyleClassName;

		// Token: 0x04001455 RID: 5205
		private static readonly IntPtr NativeFieldInfoPtr_k_VisualElementNameSuffix;

		// Token: 0x04001456 RID: 5206
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultSortingOrder;

		// Token: 0x04001457 RID: 5207
		private static readonly IntPtr NativeFieldInfoPtr_s_CurrentUIDocumentCounter;

		// Token: 0x04001458 RID: 5208
		private static readonly IntPtr NativeFieldInfoPtr_m_UIDocumentCreationIndex;

		// Token: 0x04001459 RID: 5209
		private static readonly IntPtr NativeFieldInfoPtr_m_PanelSettings;

		// Token: 0x0400145A RID: 5210
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPanelSettings;

		// Token: 0x0400145B RID: 5211
		private static readonly IntPtr NativeFieldInfoPtr_m_ParentUI;

		// Token: 0x0400145C RID: 5212
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildrenContent;

		// Token: 0x0400145D RID: 5213
		private static readonly IntPtr NativeFieldInfoPtr_m_ChildrenContentCopy;

		// Token: 0x0400145E RID: 5214
		private static readonly IntPtr NativeFieldInfoPtr_sourceAsset;

		// Token: 0x0400145F RID: 5215
		private static readonly IntPtr NativeFieldInfoPtr_m_RootVisualElement;

		// Token: 0x04001460 RID: 5216
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstChildInsertIndex;

		// Token: 0x04001461 RID: 5217
		private static readonly IntPtr NativeFieldInfoPtr_m_SortingOrder;

		// Token: 0x04001462 RID: 5218
		private static readonly IntPtr NativeMethodInfoPtr_get_panelSettings_Public_get_PanelSettings_0;

		// Token: 0x04001463 RID: 5219
		private static readonly IntPtr NativeMethodInfoPtr_set_panelSettings_Public_set_Void_PanelSettings_0;

		// Token: 0x04001464 RID: 5220
		private static readonly IntPtr NativeMethodInfoPtr_get_parentUI_Public_get_UIDocument_0;

		// Token: 0x04001465 RID: 5221
		private static readonly IntPtr NativeMethodInfoPtr_set_parentUI_Private_set_Void_UIDocument_0;

		// Token: 0x04001466 RID: 5222
		private static readonly IntPtr NativeMethodInfoPtr_get_visualTreeAsset_Public_get_VisualTreeAsset_0;

		// Token: 0x04001467 RID: 5223
		private static readonly IntPtr NativeMethodInfoPtr_set_visualTreeAsset_Public_set_Void_VisualTreeAsset_0;

		// Token: 0x04001468 RID: 5224
		private static readonly IntPtr NativeMethodInfoPtr_get_rootVisualElement_Public_get_VisualElement_0;

		// Token: 0x04001469 RID: 5225
		private static readonly IntPtr NativeMethodInfoPtr_get_firstChildInserIndex_Internal_get_Int32_0;

		// Token: 0x0400146A RID: 5226
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingOrder_Public_get_Single_0;

		// Token: 0x0400146B RID: 5227
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingOrder_Public_set_Void_Single_0;

		// Token: 0x0400146C RID: 5228
		private static readonly IntPtr NativeMethodInfoPtr_ApplySortingOrder_Internal_Void_0;

		// Token: 0x0400146D RID: 5229
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400146E RID: 5230
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400146F RID: 5231
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04001470 RID: 5232
		private static readonly IntPtr NativeMethodInfoPtr_SetupFromHierarchy_Private_Void_0;

		// Token: 0x04001471 RID: 5233
		private static readonly IntPtr NativeMethodInfoPtr_FindUIDocumentParent_Private_UIDocument_0;

		// Token: 0x04001472 RID: 5234
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x04001473 RID: 5235
		private static readonly IntPtr NativeMethodInfoPtr_AddChildAndInsertContentToVisualTree_Private_Void_UIDocument_0;

		// Token: 0x04001474 RID: 5236
		private static readonly IntPtr NativeMethodInfoPtr_RemoveChild_Private_Void_UIDocument_0;

		// Token: 0x04001475 RID: 5237
		private static readonly IntPtr NativeMethodInfoPtr_RecreateUI_Private_Void_0;

		// Token: 0x04001476 RID: 5238
		private static readonly IntPtr NativeMethodInfoPtr_SetupRootClassList_Private_Void_0;

		// Token: 0x04001477 RID: 5239
		private static readonly IntPtr NativeMethodInfoPtr_AddRootVisualElementToTree_Private_Void_0;

		// Token: 0x04001478 RID: 5240
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromHierarchy_Private_Void_0;

		// Token: 0x04001479 RID: 5241
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400147A RID: 5242
		private static readonly IntPtr NativeMethodInfoPtr_OnTransformChildrenChanged_Private_Void_0;

		// Token: 0x0400147B RID: 5243
		private static readonly IntPtr NativeMethodInfoPtr_OnTransformParentChanged_Private_Void_0;

		// Token: 0x0400147C RID: 5244
		private static readonly IntPtr NativeMethodInfoPtr_ReactToHierarchyChanged_Internal_Void_0;
	}
}
