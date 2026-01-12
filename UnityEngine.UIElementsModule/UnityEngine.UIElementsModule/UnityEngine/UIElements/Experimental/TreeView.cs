using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x0200037E RID: 894
	public class TreeView : BaseVerticalCollectionView
	{
		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x0600307F RID: 12415 RVA: 0x000E3D5C File Offset: 0x000E1F5C
		public new unsafe TreeViewController viewController
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 676882, RefRangeEnd = 676898, XrefRangeStart = 676881, XrefRangeEnd = 676882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_get_viewController_Internal_get_TreeViewController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreeViewController>(intPtr3) : null;
			}
		}

		// Token: 0x06003080 RID: 12416 RVA: 0x000E3DB4 File Offset: 0x000E1FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 676898, XrefRangeEnd = 676902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ICollectionDragAndDropController CreateDragAndDropController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeView.NativeMethodInfoPtr_CreateDragAndDropController_Internal_Virtual_ICollectionDragAndDropController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollectionDragAndDropController>(intPtr3) : null;
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06003081 RID: 12417 RVA: 0x000E3E18 File Offset: 0x000E2018
		// (set) Token: 0x0600309D RID: 12445 RVA: 0x000E41F9 File Offset: 0x000E23F9
		public unsafe List<int> expandedItemIds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_get_expandedItemIds_Internal_get_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr3) : null;
			}
			set
			{
				this.m_ExpandedItemIds = value;
			}
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000E3E70 File Offset: 0x000E2070
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676948, RefRangeEnd = 676949, XrefRangeStart = 676902, XrefRangeEnd = 676948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpanded(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_IsExpanded_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000E3ED4 File Offset: 0x000E20D4
		// Note: this type is marked as 'beforefieldinit'.
		static TreeView()
		{
			Il2CppClassPointerStore<TreeView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "TreeView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeView>.NativeClassPtr);
			TreeView.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "ussClassName");
			TreeView.NativeFieldInfoPtr_itemUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "itemUssClassName");
			TreeView.NativeFieldInfoPtr_itemToggleUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "itemToggleUssClassName");
			TreeView.NativeFieldInfoPtr_itemIndentsContainerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "itemIndentsContainerUssClassName");
			TreeView.NativeFieldInfoPtr_itemIndentUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "itemIndentUssClassName");
			TreeView.NativeFieldInfoPtr_itemContentContainerUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "itemContentContainerUssClassName");
			TreeView.NativeFieldInfoPtr_m_ExpandedItemIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_ExpandedItemIds");
			TreeView.NativeMethodInfoPtr_get_viewController_Internal_get_TreeViewController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100668793);
			TreeView.NativeMethodInfoPtr_CreateDragAndDropController_Internal_Virtual_ICollectionDragAndDropController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100668794);
			TreeView.NativeMethodInfoPtr_get_expandedItemIds_Internal_get_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100668795);
			TreeView.NativeMethodInfoPtr_IsExpanded_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100668796);
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x00057704 File Offset: 0x00055904
		public TreeView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x000E3FE0 File Offset: 0x000E21E0
		// (set) Token: 0x06003086 RID: 12422 RVA: 0x000E4000 File Offset: 0x000E2200
		public new unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06003087 RID: 12423 RVA: 0x000E4018 File Offset: 0x000E2218
		// (set) Token: 0x06003088 RID: 12424 RVA: 0x000E4038 File Offset: 0x000E2238
		public new unsafe static string itemUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_itemUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_itemUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06003089 RID: 12425 RVA: 0x000E4050 File Offset: 0x000E2250
		// (set) Token: 0x0600308A RID: 12426 RVA: 0x000E4070 File Offset: 0x000E2270
		public unsafe static string itemToggleUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_itemToggleUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_itemToggleUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x0600308B RID: 12427 RVA: 0x000E4088 File Offset: 0x000E2288
		// (set) Token: 0x0600308C RID: 12428 RVA: 0x000E40A8 File Offset: 0x000E22A8
		public unsafe static string itemIndentsContainerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_itemIndentsContainerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_itemIndentsContainerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x0600308D RID: 12429 RVA: 0x000E40C0 File Offset: 0x000E22C0
		// (set) Token: 0x0600308E RID: 12430 RVA: 0x000E40E0 File Offset: 0x000E22E0
		public unsafe static string itemIndentUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_itemIndentUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_itemIndentUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x0600308F RID: 12431 RVA: 0x000E40F8 File Offset: 0x000E22F8
		// (set) Token: 0x06003090 RID: 12432 RVA: 0x000E4118 File Offset: 0x000E2318
		public unsafe static string itemContentContainerUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_itemContentContainerUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_itemContentContainerUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06003091 RID: 12433 RVA: 0x000E4130 File Offset: 0x000E2330
		// (set) Token: 0x06003092 RID: 12434 RVA: 0x000E4164 File Offset: 0x000E2364
		public unsafe List<int> m_ExpandedItemIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ExpandedItemIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ExpandedItemIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06003093 RID: 12435 RVA: 0x000E4189 File Offset: 0x000E2389
		// (set) Token: 0x06003094 RID: 12436 RVA: 0x000E4196 File Offset: 0x000E2396
		public new IList itemsSource
		{
			get
			{
				return this.viewController.itemsSource;
			}
			set
			{
				base.GetOrCreateViewController().itemsSource = value;
			}
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x000E41A8 File Offset: 0x000E23A8
		public IEnumerable<int> GetRootIds()
		{
			return this.viewController.GetRootItemIds();
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x000E41C8 File Offset: 0x000E23C8
		public int GetTreeCount()
		{
			return this.viewController.GetTreeCount();
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x000E41E5 File Offset: 0x000E23E5
		public override void CreateVirtualizationController()
		{
			base.CreateVirtualizationController();
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x00003789 File Offset: 0x00001989
		public override void CreateViewController()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x00003789 File Offset: 0x00001989
		public void SetViewController(TreeViewController controller)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000E41EF File Offset: 0x000E23EF
		public new void OnItemIndexChanged(int srcIndex, int dstIndex)
		{
			base.RefreshItems();
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x0600309B RID: 12443 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x0600309C RID: 12444 RVA: 0x00003789 File Offset: 0x00001989
		public bool autoExpand
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000E4204 File Offset: 0x000E2404
		public int GetIdForIndex(int index)
		{
			return this.viewController.GetIdForIndex(index);
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000E4224 File Offset: 0x000E2424
		public int GetParentIdForIndex(int index)
		{
			return this.viewController.GetParentId(this.GetIdForIndex(index));
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000E4248 File Offset: 0x000E2448
		public IEnumerable<int> GetChildrenIdsForIndex(int index)
		{
			return this.viewController.GetChildrenIdsByIndex(index);
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000E4268 File Offset: 0x000E2468
		public bool TryRemoveItem(int id)
		{
			bool flag = this.viewController.TryRemoveItem(id, true);
			bool flag2;
			if (flag)
			{
				base.RefreshItems();
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000E4298 File Offset: 0x000E2498
		public override void OnViewDataReady()
		{
			base.OnViewDataReady();
			bool flag = this.viewController != null;
			if (flag)
			{
				this.viewController.RebuildTree();
				base.RefreshItems();
			}
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000E42D0 File Offset: 0x000E24D0
		public void OnScrollViewKeyDown(KeyDownEvent evt)
		{
			int selectedIndex = base.selectedIndex;
			bool flag = true;
			KeyCode keyCode = evt.keyCode;
			KeyCode keyCode2 = keyCode;
			if (keyCode2 != KeyCode.RightArrow)
			{
				if (keyCode2 != KeyCode.LeftArrow)
				{
					flag = false;
				}
				else
				{
					bool flag2 = evt.altKey || this.IsExpandedByIndex(selectedIndex);
					if (flag2)
					{
						this.CollapseItemByIndex(selectedIndex, evt.altKey);
					}
				}
			}
			else
			{
				bool flag3 = evt.altKey || !this.IsExpandedByIndex(selectedIndex);
				if (flag3)
				{
					this.ExpandItemByIndex(selectedIndex, evt.altKey);
				}
			}
			bool flag4 = flag;
			if (flag4)
			{
				evt.StopPropagation();
			}
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x000E4369 File Offset: 0x000E2569
		public void SetSelectionById(int id)
		{
			this.SetSelectionById(new int[] { id });
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000E437D File Offset: 0x000E257D
		public void SetSelectionById(IEnumerable<int> ids)
		{
			this.SetSelectionInternalById(ids, true);
		}

		// Token: 0x060030A6 RID: 12454 RVA: 0x000E4389 File Offset: 0x000E2589
		public void SetSelectionByIdWithoutNotify(IEnumerable<int> ids)
		{
			this.SetSelectionInternalById(ids, false);
		}

		// Token: 0x060030A7 RID: 12455 RVA: 0x00003789 File Offset: 0x00001989
		public void SetSelectionInternalById(IEnumerable<int> ids, bool sendNotification)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030A8 RID: 12456 RVA: 0x00003789 File Offset: 0x00001989
		public void CopyExpandedStates(ITreeViewItem source, ITreeViewItem target)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030A9 RID: 12457 RVA: 0x000E4395 File Offset: 0x000E2595
		public void CollapseItem(int id, [Optional] bool collapseAllChildren)
		{
			this.viewController.CollapseItem(id, collapseAllChildren);
			base.RefreshItems();
		}

		// Token: 0x060030AA RID: 12458 RVA: 0x000E43AD File Offset: 0x000E25AD
		public void ExpandItem(int id, [Optional] bool expandAllChildren)
		{
			this.viewController.ExpandItem(id, expandAllChildren, true);
			base.RefreshItems();
		}

		// Token: 0x060030AB RID: 12459 RVA: 0x00003789 File Offset: 0x00001989
		public void ExpandRootItems()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060030AC RID: 12460 RVA: 0x000E43C6 File Offset: 0x000E25C6
		public void ExpandAll()
		{
			this.viewController.ExpandAll();
		}

		// Token: 0x060030AD RID: 12461 RVA: 0x000E43D5 File Offset: 0x000E25D5
		public void CollapseAll()
		{
			this.viewController.CollapseAll();
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x000E43E4 File Offset: 0x000E25E4
		public void OnTreeViewMouseUp(MouseUpEvent evt)
		{
			base.scrollView.contentContainer.Focus();
		}

		// Token: 0x060030AF RID: 12463 RVA: 0x000E43F8 File Offset: 0x000E25F8
		public bool IsExpandedByIndex(int index)
		{
			return this.viewController.IsExpandedByIndex(index);
		}

		// Token: 0x060030B0 RID: 12464 RVA: 0x000E4418 File Offset: 0x000E2618
		public void CollapseItemByIndex(int index, bool collapseAll)
		{
			bool flag = !this.viewController.HasChildrenByIndex(index);
			if (!flag)
			{
				this.viewController.CollapseItemByIndex(index, collapseAll);
				base.RefreshItems();
				base.SaveViewData();
			}
		}

		// Token: 0x060030B1 RID: 12465 RVA: 0x000E4458 File Offset: 0x000E2658
		public void ExpandItemByIndex(int index, bool expandAll)
		{
			bool flag = !this.viewController.HasChildrenByIndex(index);
			if (!flag)
			{
				this.viewController.ExpandItemByIndex(index, expandAll, true);
				base.RefreshItems();
				base.SaveViewData();
			}
		}

		// Token: 0x060030B2 RID: 12466 RVA: 0x000E4498 File Offset: 0x000E2698
		public int <SetSelectionInternalById>b__42_0(int id)
		{
			this.viewController.ExpandItem(id, false, true);
			return this.viewController.GetIndexForId(id);
		}

		// Token: 0x04002298 RID: 8856
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04002299 RID: 8857
		private static readonly IntPtr NativeFieldInfoPtr_itemUssClassName;

		// Token: 0x0400229A RID: 8858
		private static readonly IntPtr NativeFieldInfoPtr_itemToggleUssClassName;

		// Token: 0x0400229B RID: 8859
		private static readonly IntPtr NativeFieldInfoPtr_itemIndentsContainerUssClassName;

		// Token: 0x0400229C RID: 8860
		private static readonly IntPtr NativeFieldInfoPtr_itemIndentUssClassName;

		// Token: 0x0400229D RID: 8861
		private static readonly IntPtr NativeFieldInfoPtr_itemContentContainerUssClassName;

		// Token: 0x0400229E RID: 8862
		private static readonly IntPtr NativeFieldInfoPtr_m_ExpandedItemIds;

		// Token: 0x0400229F RID: 8863
		private static readonly IntPtr NativeMethodInfoPtr_get_viewController_Internal_get_TreeViewController_0;

		// Token: 0x040022A0 RID: 8864
		private static readonly IntPtr NativeMethodInfoPtr_CreateDragAndDropController_Internal_Virtual_ICollectionDragAndDropController_0;

		// Token: 0x040022A1 RID: 8865
		private static readonly IntPtr NativeMethodInfoPtr_get_expandedItemIds_Internal_get_List_1_Int32_0;

		// Token: 0x040022A2 RID: 8866
		private static readonly IntPtr NativeMethodInfoPtr_IsExpanded_Public_Boolean_Int32_0;

		// Token: 0x0200037F RID: 895
		public new class UxmlFactory : UxmlFactory<TreeView, TreeView.UxmlTraits>
		{
		}

		// Token: 0x02000380 RID: 896
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x02000381 RID: 897
			public sealed class <get_uxmlChildElementsDescription>d__7
			{
			}
		}
	}
}
