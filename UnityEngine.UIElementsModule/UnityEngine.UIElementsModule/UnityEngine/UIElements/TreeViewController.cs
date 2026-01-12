using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x02000110 RID: 272
	public class TreeViewController : CollectionViewController
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00041590 File Offset: 0x0003F790
		public unsafe UnityEngine.UIElements.Experimental.TreeView treeView
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 635902, RefRangeEnd = 635909, XrefRangeStart = 635901, XrefRangeEnd = 635902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_get_treeView_Protected_get_TreeView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.TreeView>(intPtr3) : null;
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000415E8 File Offset: 0x0003F7E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635944, RefRangeEnd = 635945, XrefRangeStart = 635909, XrefRangeEnd = 635944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RebuildTree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_RebuildTree_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0004162C File Offset: 0x0003F82C
		[CallerCount(41)]
		[CachedScanResults(RefRangeStart = 628198, RefRangeEnd = 628239, XrefRangeStart = 628198, XrefRangeEnd = 628239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<int> GetRootItemIds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_GetRootItemIds_Public_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x00041684 File Offset: 0x0003F884
		[CallerCount(0)]
		public unsafe virtual IEnumerable<int> GetAllItemIds(IEnumerable<int> rootIds = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewController.NativeMethodInfoPtr_GetAllItemIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_IEnumerable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x000416FC File Offset: 0x0003F8FC
		[CallerCount(0)]
		public unsafe virtual int GetParentId(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewController.NativeMethodInfoPtr_GetParentId_Public_Abstract_Virtual_New_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0004176C File Offset: 0x0003F96C
		[CallerCount(0)]
		public unsafe virtual IEnumerable<int> GetChildrenIds(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewController.NativeMethodInfoPtr_GetChildrenIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x000417E0 File Offset: 0x0003F9E0
		[CallerCount(0)]
		public unsafe virtual void Move(int id, int newParentId, int childIndex = -1, bool rebuildTree = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newParentId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref childIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rebuildTree;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewController.NativeMethodInfoPtr_Move_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x00041878 File Offset: 0x0003FA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635945, XrefRangeEnd = 635948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasChildren(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewController.NativeMethodInfoPtr_HasChildren_Public_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x000418E8 File Offset: 0x0003FAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635948, XrefRangeEnd = 635953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasChildrenByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_HasChildrenByIndex_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0004194C File Offset: 0x0003FB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635953, XrefRangeEnd = 635958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<int> GetChildrenIdsByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_GetChildrenIdsByIndex_Public_IEnumerable_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x000419B4 File Offset: 0x0003FBB4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 635982, RefRangeEnd = 635987, XrefRangeStart = 635958, XrefRangeEnd = 635982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetChildIndexForId(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_GetChildIndexForId_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x00041A18 File Offset: 0x0003FC18
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 635987, RefRangeEnd = 635992, XrefRangeStart = 635987, XrefRangeEnd = 635987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndentationDepth(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_GetIndentationDepth_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x00041A7C File Offset: 0x0003FC7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635997, RefRangeEnd = 635998, XrefRangeStart = 635992, XrefRangeEnd = 635997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpanded(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_IsExpanded_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x00041AE0 File Offset: 0x0003FCE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636007, RefRangeEnd = 636008, XrefRangeStart = 635998, XrefRangeEnd = 636007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpandedByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_IsExpandedByIndex_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x00041B44 File Offset: 0x0003FD44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 636111, RefRangeEnd = 636113, XrefRangeStart = 636008, XrefRangeEnd = 636111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandItemByIndex(int index, bool expandAllChildren, bool refresh = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expandAllChildren;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref refresh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_ExpandItemByIndex_Public_Void_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x00041BC0 File Offset: 0x0003FDC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636123, RefRangeEnd = 636124, XrefRangeStart = 636113, XrefRangeEnd = 636123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandItem(int id, bool expandAllChildren, bool refresh = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expandAllChildren;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref refresh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_ExpandItem_Public_Void_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x00041C3C File Offset: 0x0003FE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636124, XrefRangeEnd = 636131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegenerateWrappers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_RegenerateWrappers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x00041C80 File Offset: 0x0003FE80
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 636184, RefRangeEnd = 636188, XrefRangeStart = 636131, XrefRangeEnd = 636184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateWrappers(IEnumerable<int> treeViewItemIds, int depth, ref List<TreeViewItemWrapper> wrappers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(treeViewItemIds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(wrappers);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_Int32_Int32_byref_List_1_TreeViewItemWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			wrappers = ((intPtr4 == 0) ? null : new List(intPtr4));
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x00041D24 File Offset: 0x0003FF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636188, XrefRangeEnd = 636189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsIndexValid(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_IsIndexValid_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D0A RID: 3338 RVA: 0x00041D88 File Offset: 0x0003FF88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635638, RefRangeEnd = 635639, XrefRangeStart = 635638, XrefRangeEnd = 635639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseItemParentChanged(int id, int newParentId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newParentId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewController.NativeMethodInfoPtr_RaiseItemParentChanged_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D0B RID: 3339 RVA: 0x00041DF0 File Offset: 0x0003FFF0
		// Note: this type is marked as 'beforefieldinit'.
		static TreeViewController()
		{
			Il2CppClassPointerStore<TreeViewController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TreeViewController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr);
			TreeViewController.NativeFieldInfoPtr_m_TreeItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "m_TreeItems");
			TreeViewController.NativeFieldInfoPtr_m_RootIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "m_RootIndices");
			TreeViewController.NativeFieldInfoPtr_m_ItemWrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "m_ItemWrappers");
			TreeViewController.NativeFieldInfoPtr_m_TreeItemIdsWithItemWrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "m_TreeItemIdsWithItemWrappers");
			TreeViewController.NativeFieldInfoPtr_m_WrapperInsertionList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "m_WrapperInsertionList");
			TreeViewController.NativeFieldInfoPtr_K_ExpandItemByIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "K_ExpandItemByIndex");
			TreeViewController.NativeFieldInfoPtr_k_CreateWrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, "k_CreateWrappers");
			TreeViewController.NativeMethodInfoPtr_get_treeView_Protected_get_TreeView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664902);
			TreeViewController.NativeMethodInfoPtr_RebuildTree_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664903);
			TreeViewController.NativeMethodInfoPtr_GetRootItemIds_Public_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664904);
			TreeViewController.NativeMethodInfoPtr_GetAllItemIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664905);
			TreeViewController.NativeMethodInfoPtr_GetParentId_Public_Abstract_Virtual_New_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664906);
			TreeViewController.NativeMethodInfoPtr_GetChildrenIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664907);
			TreeViewController.NativeMethodInfoPtr_Move_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664908);
			TreeViewController.NativeMethodInfoPtr_HasChildren_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664909);
			TreeViewController.NativeMethodInfoPtr_HasChildrenByIndex_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664910);
			TreeViewController.NativeMethodInfoPtr_GetChildrenIdsByIndex_Public_IEnumerable_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664911);
			TreeViewController.NativeMethodInfoPtr_GetChildIndexForId_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664912);
			TreeViewController.NativeMethodInfoPtr_GetIndentationDepth_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664913);
			TreeViewController.NativeMethodInfoPtr_IsExpanded_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664914);
			TreeViewController.NativeMethodInfoPtr_IsExpandedByIndex_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664915);
			TreeViewController.NativeMethodInfoPtr_ExpandItemByIndex_Public_Void_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664916);
			TreeViewController.NativeMethodInfoPtr_ExpandItem_Public_Void_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664917);
			TreeViewController.NativeMethodInfoPtr_RegenerateWrappers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664918);
			TreeViewController.NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_Int32_Int32_byref_List_1_TreeViewItemWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664919);
			TreeViewController.NativeMethodInfoPtr_IsIndexValid_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664920);
			TreeViewController.NativeMethodInfoPtr_RaiseItemParentChanged_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewController>.NativeClassPtr, 100664921);
		}

		// Token: 0x06000D0C RID: 3340 RVA: 0x00041470 File Offset: 0x0003F670
		public TreeViewController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x0004203C File Offset: 0x0004023C
		// (set) Token: 0x06000D0E RID: 3342 RVA: 0x00042070 File Offset: 0x00040270
		public unsafe Dictionary<int, TreeItem> m_TreeItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_TreeItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, TreeItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_TreeItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x00042098 File Offset: 0x00040298
		// (set) Token: 0x06000D10 RID: 3344 RVA: 0x000420CC File Offset: 0x000402CC
		public unsafe List<int> m_RootIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_RootIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_RootIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x000420F4 File Offset: 0x000402F4
		// (set) Token: 0x06000D12 RID: 3346 RVA: 0x00042128 File Offset: 0x00040328
		public unsafe List<TreeViewItemWrapper> m_ItemWrappers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_ItemWrappers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TreeViewItemWrapper>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_ItemWrappers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00042150 File Offset: 0x00040350
		// (set) Token: 0x06000D14 RID: 3348 RVA: 0x00042184 File Offset: 0x00040384
		public unsafe HashSet<int> m_TreeItemIdsWithItemWrappers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_TreeItemIdsWithItemWrappers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_TreeItemIdsWithItemWrappers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x000421AC File Offset: 0x000403AC
		// (set) Token: 0x06000D16 RID: 3350 RVA: 0x000421E0 File Offset: 0x000403E0
		public unsafe List<TreeViewItemWrapper> m_WrapperInsertionList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_WrapperInsertionList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TreeViewItemWrapper>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewController.NativeFieldInfoPtr_m_WrapperInsertionList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x00042208 File Offset: 0x00040408
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x00042226 File Offset: 0x00040426
		public unsafe static ProfilerMarker K_ExpandItemByIndex
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TreeViewController.NativeFieldInfoPtr_K_ExpandItemByIndex, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeViewController.NativeFieldInfoPtr_K_ExpandItemByIndex, (void*)(&value));
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00042238 File Offset: 0x00040438
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x00042256 File Offset: 0x00040456
		public unsafe static ProfilerMarker k_CreateWrappers
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(TreeViewController.NativeFieldInfoPtr_k_CreateWrappers, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeViewController.NativeFieldInfoPtr_k_CreateWrappers, (void*)(&value));
			}
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x00003789 File Offset: 0x00001989
		public override void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x00042268 File Offset: 0x00040468
		public override void InvokeBindItem(ReusableCollectionItem reusableItem, int index)
		{
			ReusableTreeViewItem reusableTreeViewItem = reusableItem.TryCast<ReusableTreeViewItem>();
			bool flag = reusableTreeViewItem != null;
			if (flag)
			{
				reusableTreeViewItem.Indent(this.GetIndentationDepthByIndex(index));
				reusableTreeViewItem.SetExpandedWithoutNotify(this.IsExpandedByIndex(index));
				reusableTreeViewItem.SetToggleVisibility(this.HasChildrenByIndex(index));
			}
			base.InvokeBindItem(reusableItem, index);
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x000422BC File Offset: 0x000404BC
		public override void InvokeDestroyItem(ReusableCollectionItem reusableItem)
		{
			ReusableTreeViewItem reusableTreeViewItem = reusableItem.TryCast<ReusableTreeViewItem>();
			bool flag = reusableTreeViewItem != null;
			if (flag)
			{
				reusableTreeViewItem.remove_onPointerUp(new Action<PointerUpEvent>(this.OnItemPointerUp));
				reusableTreeViewItem.remove_onToggleValueChanged(new Action<ChangeEvent<bool>>(this.ToggleExpandedState));
			}
			base.InvokeDestroyItem(reusableItem);
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00003789 File Offset: 0x00001989
		public override void BindItem(VisualElement element, int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D1F RID: 3359 RVA: 0x00003789 File Offset: 0x00001989
		public void OnItemPointerUp(PointerUpEvent evt)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0004230C File Offset: 0x0004050C
		public void ToggleExpandedState(ChangeEvent<bool> evt)
		{
			Toggle toggle = evt.target.TryCast<Toggle>();
			int index = toggle.userData.Cast<ReusableTreeViewItem>().index;
			bool flag = this.IsExpandedByIndex(index);
			bool flag2 = flag;
			if (flag2)
			{
				this.CollapseItemByIndex(index, false);
			}
			else
			{
				this.ExpandItemByIndex(index, false, true);
			}
			this.treeView.scrollView.contentContainer.Focus();
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x00042370 File Offset: 0x00040570
		public override int GetItemsCount()
		{
			List<TreeViewItemWrapper> itemWrappers = this.m_ItemWrappers;
			return (itemWrappers != null) ? itemWrappers.Count : 0;
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x00042394 File Offset: 0x00040594
		public virtual int GetTreeCount()
		{
			return this.m_TreeItems.Count;
		}

		// Token: 0x06000D23 RID: 3363 RVA: 0x00003789 File Offset: 0x00001989
		public override int GetIndexForId(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D24 RID: 3364 RVA: 0x00003789 File Offset: 0x00001989
		public override int GetIdForIndex(int index)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x00003789 File Offset: 0x00001989
		public bool Exists(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D26 RID: 3366 RVA: 0x000423B4 File Offset: 0x000405B4
		public int GetIndentationDepthByIndex(int index)
		{
			int idForIndex = this.GetIdForIndex(index);
			return this.GetIndentationDepth(idForIndex);
		}

		// Token: 0x06000D27 RID: 3367 RVA: 0x00003789 File Offset: 0x00001989
		public void CollapseItemByIndex(int index, bool collapseAllChildren)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D28 RID: 3368 RVA: 0x00003789 File Offset: 0x00001989
		public void CollapseItem(int id, bool collapseAllChildren)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00003789 File Offset: 0x00001989
		public void ExpandAll()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x000423D8 File Offset: 0x000405D8
		public void CollapseAll()
		{
			bool flag = this.treeView.expandedItemIds.Count == 0;
			if (!flag)
			{
				this.treeView.expandedItemIds.Clear();
				this.RegenerateWrappers();
				this.treeView.RefreshItems();
			}
		}

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeFieldInfoPtr_m_TreeItems;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeFieldInfoPtr_m_RootIndices;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemWrappers;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeFieldInfoPtr_m_TreeItemIdsWithItemWrappers;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeFieldInfoPtr_m_WrapperInsertionList;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeFieldInfoPtr_K_ExpandItemByIndex;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeFieldInfoPtr_k_CreateWrappers;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_get_treeView_Protected_get_TreeView_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_RebuildTree_Public_Void_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_GetRootItemIds_Public_IEnumerable_1_Int32_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_GetAllItemIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_IEnumerable_1_Int32_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_GetParentId_Public_Abstract_Virtual_New_Int32_Int32_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_GetChildrenIds_Public_Abstract_Virtual_New_IEnumerable_1_Int32_Int32_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_Move_Public_Abstract_Virtual_New_Void_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_HasChildren_Public_Virtual_New_Boolean_Int32_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_HasChildrenByIndex_Public_Boolean_Int32_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_GetChildrenIdsByIndex_Public_IEnumerable_1_Int32_Int32_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_GetChildIndexForId_Public_Int32_Int32_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_GetIndentationDepth_Public_Int32_Int32_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_IsExpanded_Public_Boolean_Int32_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_IsExpandedByIndex_Public_Boolean_Int32_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_ExpandItemByIndex_Public_Void_Int32_Boolean_Boolean_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_ExpandItem_Public_Void_Int32_Boolean_Boolean_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_RegenerateWrappers_Internal_Void_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_Int32_Int32_byref_List_1_TreeViewItemWrapper_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_IsIndexValid_Private_Boolean_Int32_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_RaiseItemParentChanged_Internal_Void_Int32_Int32_0;

		// Token: 0x02000111 RID: 273
		public sealed class <>c__DisplayClass14_0
		{
		}
	}
}
