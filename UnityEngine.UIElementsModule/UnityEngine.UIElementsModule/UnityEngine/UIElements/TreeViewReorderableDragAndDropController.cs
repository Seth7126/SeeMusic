using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BE RID: 446
	public class TreeViewReorderableDragAndDropController : BaseReorderableDragAndDropController
	{
		// Token: 0x06001850 RID: 6224 RVA: 0x0007307C File Offset: 0x0007127C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648675, RefRangeEnd = 648676, XrefRangeStart = 648667, XrefRangeEnd = 648675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreeViewReorderableDragAndDropController(UnityEngine.UIElements.Experimental.TreeView view)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(view);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewReorderableDragAndDropController.NativeMethodInfoPtr__ctor_Public_Void_TreeView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001851 RID: 6225 RVA: 0x000730E0 File Offset: 0x000712E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648676, XrefRangeEnd = 648734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int CompareId(int id1, int id2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_CompareId_Protected_Virtual_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001852 RID: 6226 RVA: 0x00073160 File Offset: 0x00071360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648734, XrefRangeEnd = 648739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(itemIds);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipText;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_SetupDragAndDrop_Public_Virtual_StartDragArgs_IEnumerable_1_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StartDragArgs(intPtr);
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x000731E0 File Offset: 0x000713E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648739, XrefRangeEnd = 648745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_HandleDragAndDrop_Public_Virtual_DragVisualMode_IListDragAndDropArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x00073254 File Offset: 0x00071454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648745, XrefRangeEnd = 648797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDrop(IListDragAndDropArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_OnDrop_Public_Virtual_Void_IListDragAndDropArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x000732B8 File Offset: 0x000714B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648797, XrefRangeEnd = 648802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DragCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_DragCleanup_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00073308 File Offset: 0x00071508
		// Note: this type is marked as 'beforefieldinit'.
		static TreeViewReorderableDragAndDropController()
		{
			Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TreeViewReorderableDragAndDropController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr);
			TreeViewReorderableDragAndDropController.NativeFieldInfoPtr_m_DropData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, "m_DropData");
			TreeViewReorderableDragAndDropController.NativeFieldInfoPtr_m_TreeView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, "m_TreeView");
			TreeViewReorderableDragAndDropController.NativeMethodInfoPtr__ctor_Public_Void_TreeView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, 100666049);
			TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_CompareId_Protected_Virtual_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, 100666050);
			TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_SetupDragAndDrop_Public_Virtual_StartDragArgs_IEnumerable_1_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, 100666051);
			TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_HandleDragAndDrop_Public_Virtual_DragVisualMode_IListDragAndDropArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, 100666052);
			TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_OnDrop_Public_Virtual_Void_IListDragAndDropArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, 100666053);
			TreeViewReorderableDragAndDropController.NativeMethodInfoPtr_DragCleanup_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, 100666054);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00073014 File Offset: 0x00071214
		public TreeViewReorderableDragAndDropController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001858 RID: 6232 RVA: 0x000733D8 File Offset: 0x000715D8
		// (set) Token: 0x06001859 RID: 6233 RVA: 0x0007340C File Offset: 0x0007160C
		public unsafe TreeViewReorderableDragAndDropController.DropData m_DropData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewReorderableDragAndDropController.NativeFieldInfoPtr_m_DropData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TreeViewReorderableDragAndDropController.DropData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewReorderableDragAndDropController.NativeFieldInfoPtr_m_DropData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x0600185A RID: 6234 RVA: 0x00073434 File Offset: 0x00071634
		// (set) Token: 0x0600185B RID: 6235 RVA: 0x00073468 File Offset: 0x00071668
		public unsafe UnityEngine.UIElements.Experimental.TreeView m_TreeView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewReorderableDragAndDropController.NativeFieldInfoPtr_m_TreeView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.TreeView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewReorderableDragAndDropController.NativeFieldInfoPtr_m_TreeView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001099 RID: 4249
		private static readonly IntPtr NativeFieldInfoPtr_m_DropData;

		// Token: 0x0400109A RID: 4250
		private static readonly IntPtr NativeFieldInfoPtr_m_TreeView;

		// Token: 0x0400109B RID: 4251
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TreeView_0;

		// Token: 0x0400109C RID: 4252
		private static readonly IntPtr NativeMethodInfoPtr_CompareId_Protected_Virtual_Int32_Int32_Int32_0;

		// Token: 0x0400109D RID: 4253
		private static readonly IntPtr NativeMethodInfoPtr_SetupDragAndDrop_Public_Virtual_StartDragArgs_IEnumerable_1_Int32_Boolean_0;

		// Token: 0x0400109E RID: 4254
		private static readonly IntPtr NativeMethodInfoPtr_HandleDragAndDrop_Public_Virtual_DragVisualMode_IListDragAndDropArgs_0;

		// Token: 0x0400109F RID: 4255
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_Public_Virtual_Void_IListDragAndDropArgs_0;

		// Token: 0x040010A0 RID: 4256
		private static readonly IntPtr NativeMethodInfoPtr_DragCleanup_Public_Virtual_Void_0;

		// Token: 0x020001BF RID: 447
		public class DropData : Object
		{
			// Token: 0x0600185C RID: 6236 RVA: 0x00073490 File Offset: 0x00071690
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DropData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.DropData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewReorderableDragAndDropController.DropData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600185D RID: 6237 RVA: 0x000734DC File Offset: 0x000716DC
			// Note: this type is marked as 'beforefieldinit'.
			static DropData()
			{
				Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.DropData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, "DropData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.DropData>.NativeClassPtr);
				TreeViewReorderableDragAndDropController.DropData.NativeFieldInfoPtr_draggedIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.DropData>.NativeClassPtr, "draggedIds");
				TreeViewReorderableDragAndDropController.DropData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.DropData>.NativeClassPtr, 100666055);
			}

			// Token: 0x0600185E RID: 6238 RVA: 0x000022B4 File Offset: 0x000004B4
			public DropData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000771 RID: 1905
			// (get) Token: 0x0600185F RID: 6239 RVA: 0x00073530 File Offset: 0x00071730
			// (set) Token: 0x06001860 RID: 6240 RVA: 0x00073564 File Offset: 0x00071764
			public unsafe Il2CppStructArray<int> draggedIds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewReorderableDragAndDropController.DropData.NativeFieldInfoPtr_draggedIds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewReorderableDragAndDropController.DropData.NativeFieldInfoPtr_draggedIds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040010A1 RID: 4257
			private static readonly IntPtr NativeFieldInfoPtr_draggedIds;

			// Token: 0x040010A2 RID: 4258
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001C0 RID: 448
		[StructLayout(2)]
		public struct TreeItemState
		{
			// Token: 0x06001861 RID: 6241 RVA: 0x0007358C File Offset: 0x0007178C
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 506549, RefRangeEnd = 506589, XrefRangeStart = 506549, XrefRangeEnd = 506589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreeItemState(int parentId, int childIndex)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref parentId;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref childIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewReorderableDragAndDropController.TreeItemState.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001862 RID: 6242 RVA: 0x000735E4 File Offset: 0x000717E4
			// Note: this type is marked as 'beforefieldinit'.
			static TreeItemState()
			{
				Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.TreeItemState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController>.NativeClassPtr, "TreeItemState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.TreeItemState>.NativeClassPtr);
				TreeViewReorderableDragAndDropController.TreeItemState.NativeFieldInfoPtr_parentId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.TreeItemState>.NativeClassPtr, "parentId");
				TreeViewReorderableDragAndDropController.TreeItemState.NativeFieldInfoPtr_childIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.TreeItemState>.NativeClassPtr, "childIndex");
				TreeViewReorderableDragAndDropController.TreeItemState.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.TreeItemState>.NativeClassPtr, 100666056);
			}

			// Token: 0x06001863 RID: 6243 RVA: 0x0007364B File Offset: 0x0007184B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TreeViewReorderableDragAndDropController.TreeItemState>.NativeClassPtr, ref this));
			}

			// Token: 0x040010A3 RID: 4259
			private static readonly IntPtr NativeFieldInfoPtr_parentId;

			// Token: 0x040010A4 RID: 4260
			private static readonly IntPtr NativeFieldInfoPtr_childIndex;

			// Token: 0x040010A5 RID: 4261
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

			// Token: 0x040010A6 RID: 4262
			[FieldOffset(0)]
			public int parentId;

			// Token: 0x040010A7 RID: 4263
			[FieldOffset(4)]
			public int childIndex;
		}
	}
}
