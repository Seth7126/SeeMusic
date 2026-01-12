using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000192 RID: 402
	public class TreeView : VisualElement
	{
		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x00067D58 File Offset: 0x00065F58
		public unsafe Action<VisualElement, ITreeViewItem> unbindItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_ITreeViewItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, ITreeViewItem>>(intPtr3) : null;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x00069000 File Offset: 0x00067200
		// (set) Token: 0x0600159C RID: 5532 RVA: 0x00067DB0 File Offset: 0x00065FB0
		public unsafe int itemHeight
		{
			get
			{
				return (int)this.m_ListView.fixedItemHeight;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645650, XrefRangeEnd = 645652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_set_itemHeight_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x00069050 File Offset: 0x00067250
		// (set) Token: 0x0600159D RID: 5533 RVA: 0x00067E04 File Offset: 0x00066004
		public unsafe bool showBorder
		{
			get
			{
				return this.m_ListView.showBorder;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645652, XrefRangeEnd = 645654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x00069070 File Offset: 0x00067270
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x00067E58 File Offset: 0x00066058
		public unsafe SelectionType selectionType
		{
			get
			{
				return this.m_ListView.selectionType;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645654, XrefRangeEnd = 645656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x00069090 File Offset: 0x00067290
		// (set) Token: 0x0600159F RID: 5535 RVA: 0x00067EAC File Offset: 0x000660AC
		public unsafe AlternatingRowBackground showAlternatingRowBackgrounds
		{
			get
			{
				return this.m_ListView.showAlternatingRowBackgrounds;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645656, XrefRangeEnd = 645658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x00067F00 File Offset: 0x00066100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645658, XrefRangeEnd = 645761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreeView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x00067F4C File Offset: 0x0006614C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645761, XrefRangeEnd = 645764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_RefreshItems_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x00067F90 File Offset: 0x00066190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645764, XrefRangeEnd = 645767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rebuild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_Rebuild_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x00067FD4 File Offset: 0x000661D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645767, XrefRangeEnd = 645773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x00068024 File Offset: 0x00066224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645773, XrefRangeEnd = 645780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<ITreeViewItem> GetAllItems(IEnumerable<ITreeViewItem> rootItems)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_GetAllItems_Public_Static_IEnumerable_1_ITreeViewItem_IEnumerable_1_ITreeViewItem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr3) : null;
			}
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x00068084 File Offset: 0x00066284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645780, XrefRangeEnd = 645788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_OnKeyDown_Public_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x000680E0 File Offset: 0x000662E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645788, XrefRangeEnd = 645790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ListViewRefresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_ListViewRefresh_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x00068124 File Offset: 0x00066324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645790, XrefRangeEnd = 645819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemsChosen(IEnumerable<Object> chosenItems)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chosenItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_OnItemsChosen_Private_Void_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00068180 File Offset: 0x00066380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645819, XrefRangeEnd = 645851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSelectionChange(IEnumerable<Object> selectedListItems)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selectedListItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_OnSelectionChange_Private_Void_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x000681DC File Offset: 0x000663DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645851, XrefRangeEnd = 645852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTreeViewMouseUp(MouseUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_OnTreeViewMouseUp_Private_Void_MouseUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x00068238 File Offset: 0x00066438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645852, XrefRangeEnd = 645938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemMouseUp(MouseUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_OnItemMouseUp_Private_Void_MouseUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x00068294 File Offset: 0x00066494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645938, XrefRangeEnd = 646027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement MakeTreeItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_MakeTreeItem_Private_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x000682EC File Offset: 0x000664EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646027, XrefRangeEnd = 646039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindTreeItem(VisualElement element, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_UnbindTreeItem_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x00068358 File Offset: 0x00066558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646039, XrefRangeEnd = 646087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindTreeItem(VisualElement element, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_BindTreeItem_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x000683C4 File Offset: 0x000665C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646087, XrefRangeEnd = 646094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetItemId(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_GetItemId_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00068428 File Offset: 0x00066628
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 646104, RefRangeEnd = 646109, XrefRangeStart = 646094, XrefRangeEnd = 646104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpandedByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_IsExpandedByIndex_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0006848C File Offset: 0x0006668C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 646133, RefRangeEnd = 646135, XrefRangeStart = 646109, XrefRangeEnd = 646133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CollapseItemByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_CollapseItemByIndex_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x000684E0 File Offset: 0x000666E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 646166, RefRangeEnd = 646168, XrefRangeStart = 646135, XrefRangeEnd = 646166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandItemByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_ExpandItemByIndex_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x00068534 File Offset: 0x00066734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646168, XrefRangeEnd = 646188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleExpandedState(ChangeEvent<bool> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_ToggleExpandedState_Private_Void_ChangeEvent_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00068590 File Offset: 0x00066790
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 646222, RefRangeEnd = 646225, XrefRangeStart = 646188, XrefRangeEnd = 646222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateWrappers(IEnumerable<ITreeViewItem> treeViewItems, int depth, ref List<TreeView.TreeViewItemWrapper> wrappers)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(treeViewItems);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(wrappers);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_ITreeViewItem_Int32_byref_List_1_TreeViewItemWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			wrappers = ((intPtr4 == 0) ? null : new List(intPtr4));
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00068634 File Offset: 0x00066834
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 646228, RefRangeEnd = 646232, XrefRangeStart = 646225, XrefRangeEnd = 646228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegenerateWrappers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_RegenerateWrappers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00068678 File Offset: 0x00066878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646232, XrefRangeEnd = 646241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x000686D4 File Offset: 0x000668D4
		// Note: this type is marked as 'beforefieldinit'.
		static TreeView()
		{
			Il2CppClassPointerStore<TreeView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TreeView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeView>.NativeClassPtr);
			TreeView.NativeFieldInfoPtr_s_ListViewName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "s_ListViewName");
			TreeView.NativeFieldInfoPtr_s_ItemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "s_ItemName");
			TreeView.NativeFieldInfoPtr_s_ItemToggleName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "s_ItemToggleName");
			TreeView.NativeFieldInfoPtr_s_ItemIndentsContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "s_ItemIndentsContainerName");
			TreeView.NativeFieldInfoPtr_s_ItemIndentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "s_ItemIndentName");
			TreeView.NativeFieldInfoPtr_s_ItemContentContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "s_ItemContentContainerName");
			TreeView.NativeFieldInfoPtr_m_MakeItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_MakeItem");
			TreeView.NativeFieldInfoPtr_onItemsChosen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "onItemsChosen");
			TreeView.NativeFieldInfoPtr_onSelectionChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "onSelectionChange");
			TreeView.NativeFieldInfoPtr_m_SelectedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_SelectedItems");
			TreeView.NativeFieldInfoPtr_m_BindItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_BindItem");
			TreeView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "<unbindItem>k__BackingField");
			TreeView.NativeFieldInfoPtr_m_RootItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_RootItems");
			TreeView.NativeFieldInfoPtr_m_ExpandedItemIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_ExpandedItemIds");
			TreeView.NativeFieldInfoPtr_m_ItemWrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_ItemWrappers");
			TreeView.NativeFieldInfoPtr_m_ListView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_ListView");
			TreeView.NativeFieldInfoPtr_m_ScrollView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "m_ScrollView");
			TreeView.NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665801);
			TreeView.NativeMethodInfoPtr_set_itemHeight_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665802);
			TreeView.NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665803);
			TreeView.NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665804);
			TreeView.NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665805);
			TreeView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665806);
			TreeView.NativeMethodInfoPtr_RefreshItems_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665807);
			TreeView.NativeMethodInfoPtr_Rebuild_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665808);
			TreeView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665809);
			TreeView.NativeMethodInfoPtr_GetAllItems_Public_Static_IEnumerable_1_ITreeViewItem_IEnumerable_1_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665810);
			TreeView.NativeMethodInfoPtr_OnKeyDown_Public_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665811);
			TreeView.NativeMethodInfoPtr_ListViewRefresh_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665812);
			TreeView.NativeMethodInfoPtr_OnItemsChosen_Private_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665813);
			TreeView.NativeMethodInfoPtr_OnSelectionChange_Private_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665814);
			TreeView.NativeMethodInfoPtr_OnTreeViewMouseUp_Private_Void_MouseUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665815);
			TreeView.NativeMethodInfoPtr_OnItemMouseUp_Private_Void_MouseUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665816);
			TreeView.NativeMethodInfoPtr_MakeTreeItem_Private_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665817);
			TreeView.NativeMethodInfoPtr_UnbindTreeItem_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665818);
			TreeView.NativeMethodInfoPtr_BindTreeItem_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665819);
			TreeView.NativeMethodInfoPtr_GetItemId_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665820);
			TreeView.NativeMethodInfoPtr_IsExpandedByIndex_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665821);
			TreeView.NativeMethodInfoPtr_CollapseItemByIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665822);
			TreeView.NativeMethodInfoPtr_ExpandItemByIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665823);
			TreeView.NativeMethodInfoPtr_ToggleExpandedState_Private_Void_ChangeEvent_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665824);
			TreeView.NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_ITreeViewItem_Int32_byref_List_1_TreeViewItemWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665825);
			TreeView.NativeMethodInfoPtr_RegenerateWrappers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665826);
			TreeView.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView>.NativeClassPtr, 100665827);
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00003CDC File Offset: 0x00001EDC
		public TreeView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x00068A74 File Offset: 0x00066C74
		// (set) Token: 0x060015B9 RID: 5561 RVA: 0x00068A94 File Offset: 0x00066C94
		public unsafe static string s_ListViewName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_s_ListViewName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_s_ListViewName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x00068AAC File Offset: 0x00066CAC
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x00068ACC File Offset: 0x00066CCC
		public unsafe static string s_ItemName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_s_ItemName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_s_ItemName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x00068AE4 File Offset: 0x00066CE4
		// (set) Token: 0x060015BD RID: 5565 RVA: 0x00068B04 File Offset: 0x00066D04
		public unsafe static string s_ItemToggleName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_s_ItemToggleName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_s_ItemToggleName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x00068B1C File Offset: 0x00066D1C
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x00068B3C File Offset: 0x00066D3C
		public unsafe static string s_ItemIndentsContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_s_ItemIndentsContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_s_ItemIndentsContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x00068B54 File Offset: 0x00066D54
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x00068B74 File Offset: 0x00066D74
		public unsafe static string s_ItemIndentName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_s_ItemIndentName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_s_ItemIndentName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x00068B8C File Offset: 0x00066D8C
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x00068BAC File Offset: 0x00066DAC
		public unsafe static string s_ItemContentContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TreeView.NativeFieldInfoPtr_s_ItemContentContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TreeView.NativeFieldInfoPtr_s_ItemContentContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00068BC4 File Offset: 0x00066DC4
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x00068BF8 File Offset: 0x00066DF8
		public unsafe Func<VisualElement> m_MakeItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_MakeItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_MakeItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x060015C6 RID: 5574 RVA: 0x00068C20 File Offset: 0x00066E20
		// (set) Token: 0x060015C7 RID: 5575 RVA: 0x00068C54 File Offset: 0x00066E54
		public unsafe Action<IEnumerable<ITreeViewItem>> onItemsChosen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_onItemsChosen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<ITreeViewItem>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_onItemsChosen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00068C7C File Offset: 0x00066E7C
		// (set) Token: 0x060015C9 RID: 5577 RVA: 0x00068CB0 File Offset: 0x00066EB0
		public unsafe Action<IEnumerable<ITreeViewItem>> onSelectionChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_onSelectionChange);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<ITreeViewItem>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_onSelectionChange), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00068CD8 File Offset: 0x00066ED8
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x00068D0C File Offset: 0x00066F0C
		public unsafe List<ITreeViewItem> m_SelectedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_SelectedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_SelectedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00068D34 File Offset: 0x00066F34
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x00068D68 File Offset: 0x00066F68
		public unsafe Action<VisualElement, ITreeViewItem> m_BindItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_BindItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_BindItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x00068D90 File Offset: 0x00066F90
		// (set) Token: 0x060015CF RID: 5583 RVA: 0x00068DC4 File Offset: 0x00066FC4
		public unsafe Action<VisualElement, ITreeViewItem> field_Private_Action_2_VisualElement_ITreeViewItem_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x00068DEC File Offset: 0x00066FEC
		// (set) Token: 0x060015D1 RID: 5585 RVA: 0x00068E20 File Offset: 0x00067020
		public unsafe IList<ITreeViewItem> m_RootItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_RootItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_RootItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x00068E48 File Offset: 0x00067048
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x00068E7C File Offset: 0x0006707C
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

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x00068EA4 File Offset: 0x000670A4
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x00068ED8 File Offset: 0x000670D8
		public unsafe List<TreeView.TreeViewItemWrapper> m_ItemWrappers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ItemWrappers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TreeView.TreeViewItemWrapper>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ItemWrappers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00068F00 File Offset: 0x00067100
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x00068F34 File Offset: 0x00067134
		public unsafe ListView m_ListView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ListView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ListView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x00068F5C File Offset: 0x0006715C
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x00068F90 File Offset: 0x00067190
		public unsafe ScrollView m_ScrollView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ScrollView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.NativeFieldInfoPtr_m_ScrollView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onItemsChosen(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onItemsChosen(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onSelectionChange(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onSelectionChange(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060015DE RID: 5598 RVA: 0x00003789 File Offset: 0x00001989
		public ITreeViewItem selectedItem
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x00003789 File Offset: 0x00001989
		public IEnumerable<ITreeViewItem> selectedItems
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x00068FB8 File Offset: 0x000671B8
		// (set) Token: 0x060015E1 RID: 5601 RVA: 0x00068FD0 File Offset: 0x000671D0
		public IList<ITreeViewItem> rootItems
		{
			get
			{
				return this.m_RootItems;
			}
			set
			{
				this.m_RootItems = value;
				this.Rebuild();
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x00068FE1 File Offset: 0x000671E1
		public IEnumerable<ITreeViewItem> items
		{
			get
			{
				return TreeView.GetAllItems(this.m_RootItems);
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00068FEE File Offset: 0x000671EE
		public float resolvedItemHeight
		{
			get
			{
				return this.m_ListView.ResolveItemHeight(-1f);
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00069020 File Offset: 0x00067220
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x0006903D File Offset: 0x0006723D
		public bool horizontalScrollingEnabled
		{
			get
			{
				return this.m_ListView.horizontalScrollingEnabled;
			}
			set
			{
				this.m_ListView.horizontalScrollingEnabled = value;
			}
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x000690AD File Offset: 0x000672AD
		public void SetSelection(int id)
		{
			this.SetSelection(new int[] { id });
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000690C1 File Offset: 0x000672C1
		public void SetSelection(IEnumerable<int> ids)
		{
			this.SetSelectionInternal(ids, true);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000690CD File Offset: 0x000672CD
		public void SetSelectionWithoutNotify(IEnumerable<int> ids)
		{
			this.SetSelectionInternal(ids, false);
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x00003789 File Offset: 0x00001989
		public void SetSelectionInternal(IEnumerable<int> ids, bool sendNotification)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000690DC File Offset: 0x000672DC
		public void AddToSelection(int id)
		{
			int itemIndex = this.GetItemIndex(id, true);
			this.ListViewRefresh();
			this.m_ListView.AddToSelection(itemIndex);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00069108 File Offset: 0x00067308
		public void RemoveFromSelection(int id)
		{
			int itemIndex = this.GetItemIndex(id, false);
			this.m_ListView.RemoveFromSelection(itemIndex);
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x00003789 File Offset: 0x00001989
		public int GetItemIndex(int id, [Optional] bool expand)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x0006912C File Offset: 0x0006732C
		public void ClearSelection()
		{
			this.m_ListView.ClearSelection();
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0006913B File Offset: 0x0006733B
		public void ScrollTo(VisualElement visualElement)
		{
			this.m_ListView.ScrollTo(visualElement);
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x0006914C File Offset: 0x0006734C
		public void ScrollToItem(int id)
		{
			int itemIndex = this.GetItemIndex(id, true);
			this.RefreshItems();
			this.m_ListView.ScrollToItem(itemIndex);
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x00003789 File Offset: 0x00001989
		public void CopyExpandedStates(ITreeViewItem source, ITreeViewItem target)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x00003789 File Offset: 0x00001989
		public bool IsExpanded(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x00003789 File Offset: 0x00001989
		public void CollapseItem(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x00003789 File Offset: 0x00001989
		public void ExpandItem(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00003789 File Offset: 0x00001989
		public ITreeViewItem FindItem(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x00069177 File Offset: 0x00067377
		public int <SetSelectionInternal>b__69_0(int id)
		{
			return this.GetItemIndex(id, true);
		}

		// Token: 0x04000F02 RID: 3842
		private static readonly IntPtr NativeFieldInfoPtr_s_ListViewName;

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemName;

		// Token: 0x04000F04 RID: 3844
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemToggleName;

		// Token: 0x04000F05 RID: 3845
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemIndentsContainerName;

		// Token: 0x04000F06 RID: 3846
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemIndentName;

		// Token: 0x04000F07 RID: 3847
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemContentContainerName;

		// Token: 0x04000F08 RID: 3848
		private static readonly IntPtr NativeFieldInfoPtr_m_MakeItem;

		// Token: 0x04000F09 RID: 3849
		private static readonly IntPtr NativeFieldInfoPtr_onItemsChosen;

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeFieldInfoPtr_onSelectionChange;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedItems;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeFieldInfoPtr_m_BindItem;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeFieldInfoPtr_m_RootItems;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeFieldInfoPtr_m_ExpandedItemIds;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemWrappers;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeFieldInfoPtr_m_ListView;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollView;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_ITreeViewItem_0;

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeMethodInfoPtr_set_itemHeight_Public_set_Void_Int32_0;

		// Token: 0x04000F15 RID: 3861
		private static readonly IntPtr NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0;

		// Token: 0x04000F16 RID: 3862
		private static readonly IntPtr NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0;

		// Token: 0x04000F17 RID: 3863
		private static readonly IntPtr NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0;

		// Token: 0x04000F18 RID: 3864
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000F19 RID: 3865
		private static readonly IntPtr NativeMethodInfoPtr_RefreshItems_Public_Void_0;

		// Token: 0x04000F1A RID: 3866
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Public_Void_0;

		// Token: 0x04000F1B RID: 3867
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000F1C RID: 3868
		private static readonly IntPtr NativeMethodInfoPtr_GetAllItems_Public_Static_IEnumerable_1_ITreeViewItem_IEnumerable_1_ITreeViewItem_0;

		// Token: 0x04000F1D RID: 3869
		private static readonly IntPtr NativeMethodInfoPtr_OnKeyDown_Public_Void_KeyDownEvent_0;

		// Token: 0x04000F1E RID: 3870
		private static readonly IntPtr NativeMethodInfoPtr_ListViewRefresh_Private_Void_0;

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeMethodInfoPtr_OnItemsChosen_Private_Void_IEnumerable_1_Object_0;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectionChange_Private_Void_IEnumerable_1_Object_0;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeMethodInfoPtr_OnTreeViewMouseUp_Private_Void_MouseUpEvent_0;

		// Token: 0x04000F22 RID: 3874
		private static readonly IntPtr NativeMethodInfoPtr_OnItemMouseUp_Private_Void_MouseUpEvent_0;

		// Token: 0x04000F23 RID: 3875
		private static readonly IntPtr NativeMethodInfoPtr_MakeTreeItem_Private_VisualElement_0;

		// Token: 0x04000F24 RID: 3876
		private static readonly IntPtr NativeMethodInfoPtr_UnbindTreeItem_Private_Void_VisualElement_Int32_0;

		// Token: 0x04000F25 RID: 3877
		private static readonly IntPtr NativeMethodInfoPtr_BindTreeItem_Private_Void_VisualElement_Int32_0;

		// Token: 0x04000F26 RID: 3878
		private static readonly IntPtr NativeMethodInfoPtr_GetItemId_Private_Int32_Int32_0;

		// Token: 0x04000F27 RID: 3879
		private static readonly IntPtr NativeMethodInfoPtr_IsExpandedByIndex_Private_Boolean_Int32_0;

		// Token: 0x04000F28 RID: 3880
		private static readonly IntPtr NativeMethodInfoPtr_CollapseItemByIndex_Private_Void_Int32_0;

		// Token: 0x04000F29 RID: 3881
		private static readonly IntPtr NativeMethodInfoPtr_ExpandItemByIndex_Private_Void_Int32_0;

		// Token: 0x04000F2A RID: 3882
		private static readonly IntPtr NativeMethodInfoPtr_ToggleExpandedState_Private_Void_ChangeEvent_1_Boolean_0;

		// Token: 0x04000F2B RID: 3883
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_ITreeViewItem_Int32_byref_List_1_TreeViewItemWrapper_0;

		// Token: 0x04000F2C RID: 3884
		private static readonly IntPtr NativeMethodInfoPtr_RegenerateWrappers_Private_Void_0;

		// Token: 0x04000F2D RID: 3885
		private static readonly IntPtr NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x02000193 RID: 403
		public new class UxmlFactory : UxmlFactory<TreeView, TreeView.UxmlTraits>
		{
			// Token: 0x060015FA RID: 5626 RVA: 0x00069184 File Offset: 0x00067384
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 645532, RefRangeEnd = 645533, XrefRangeStart = 645529, XrefRangeEnd = 645532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeView.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015FB RID: 5627 RVA: 0x000691CF File Offset: 0x000673CF
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<TreeView.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeView.UxmlFactory>.NativeClassPtr);
				TreeView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView.UxmlFactory>.NativeClassPtr, 100665829);
			}

			// Token: 0x060015FC RID: 5628 RVA: 0x00069203 File Offset: 0x00067403
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F2E RID: 3886
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000194 RID: 404
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x060015FD RID: 5629 RVA: 0x0006920C File Offset: 0x0006740C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645533, XrefRangeEnd = 645544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreeView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015FE RID: 5630 RVA: 0x000692A8 File Offset: 0x000674A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645544, XrefRangeEnd = 645590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015FF RID: 5631 RVA: 0x000692F4 File Offset: 0x000674F4
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr);
				TreeView.UxmlTraits.NativeFieldInfoPtr_m_ItemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr, "m_ItemHeight");
				TreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr, "m_ShowBorder");
				TreeView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr, "m_SelectionType");
				TreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr, "m_ShowAlternatingRowBackgrounds");
				TreeView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr, 100665830);
				TreeView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView.UxmlTraits>.NativeClassPtr, 100665831);
			}

			// Token: 0x06001600 RID: 5632 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006A3 RID: 1699
			// (get) Token: 0x06001601 RID: 5633 RVA: 0x00069398 File Offset: 0x00067598
			// (set) Token: 0x06001602 RID: 5634 RVA: 0x000693CC File Offset: 0x000675CC
			public unsafe UxmlIntAttributeDescription m_ItemHeight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_ItemHeight);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_ItemHeight), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006A4 RID: 1700
			// (get) Token: 0x06001603 RID: 5635 RVA: 0x000693F4 File Offset: 0x000675F4
			// (set) Token: 0x06001604 RID: 5636 RVA: 0x00069428 File Offset: 0x00067628
			public unsafe UxmlBoolAttributeDescription m_ShowBorder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006A5 RID: 1701
			// (get) Token: 0x06001605 RID: 5637 RVA: 0x00069450 File Offset: 0x00067650
			// (set) Token: 0x06001606 RID: 5638 RVA: 0x00069484 File Offset: 0x00067684
			public unsafe UxmlEnumAttributeDescription<SelectionType> m_SelectionType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<SelectionType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006A6 RID: 1702
			// (get) Token: 0x06001607 RID: 5639 RVA: 0x000694AC File Offset: 0x000676AC
			// (set) Token: 0x06001608 RID: 5640 RVA: 0x000694E0 File Offset: 0x000676E0
			public unsafe UxmlEnumAttributeDescription<AlternatingRowBackground> m_ShowAlternatingRowBackgrounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<AlternatingRowBackground>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F2F RID: 3887
			private static readonly IntPtr NativeFieldInfoPtr_m_ItemHeight;

			// Token: 0x04000F30 RID: 3888
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowBorder;

			// Token: 0x04000F31 RID: 3889
			private static readonly IntPtr NativeFieldInfoPtr_m_SelectionType;

			// Token: 0x04000F32 RID: 3890
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds;

			// Token: 0x04000F33 RID: 3891
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000F34 RID: 3892
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x02000195 RID: 405
			public sealed class <get_uxmlChildElementsDescription>d__5
			{
			}
		}

		// Token: 0x02000196 RID: 406
		public sealed class TreeViewItemWrapper : ValueType
		{
			// Token: 0x170006A9 RID: 1705
			// (get) Token: 0x06001609 RID: 5641 RVA: 0x00069508 File Offset: 0x00067708
			public unsafe int id
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645590, XrefRangeEnd = 645594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView.TreeViewItemWrapper.NativeMethodInfoPtr_get_id_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600160A RID: 5642 RVA: 0x00069560 File Offset: 0x00067760
			// Note: this type is marked as 'beforefieldinit'.
			static TreeViewItemWrapper()
			{
				Il2CppClassPointerStore<TreeView.TreeViewItemWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "TreeViewItemWrapper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeView.TreeViewItemWrapper>.NativeClassPtr);
				TreeView.TreeViewItemWrapper.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView.TreeViewItemWrapper>.NativeClassPtr, "depth");
				TreeView.TreeViewItemWrapper.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView.TreeViewItemWrapper>.NativeClassPtr, "item");
				TreeView.TreeViewItemWrapper.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView.TreeViewItemWrapper>.NativeClassPtr, 100665832);
			}

			// Token: 0x0600160B RID: 5643 RVA: 0x0000679C File Offset: 0x0000499C
			public TreeViewItemWrapper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600160C RID: 5644 RVA: 0x000695C7 File Offset: 0x000677C7
			public TreeViewItemWrapper()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeView.TreeViewItemWrapper>.NativeClassPtr))
			{
			}

			// Token: 0x170006A7 RID: 1703
			// (get) Token: 0x0600160D RID: 5645 RVA: 0x000695DC File Offset: 0x000677DC
			// (set) Token: 0x0600160E RID: 5646 RVA: 0x00069604 File Offset: 0x00067804
			public unsafe int depth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.TreeViewItemWrapper.NativeFieldInfoPtr_depth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.TreeViewItemWrapper.NativeFieldInfoPtr_depth)) = value;
				}
			}

			// Token: 0x170006A8 RID: 1704
			// (get) Token: 0x0600160F RID: 5647 RVA: 0x00069628 File Offset: 0x00067828
			// (set) Token: 0x06001610 RID: 5648 RVA: 0x0006965C File Offset: 0x0006785C
			public unsafe ITreeViewItem item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.TreeViewItemWrapper.NativeFieldInfoPtr_item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView.TreeViewItemWrapper.NativeFieldInfoPtr_item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F35 RID: 3893
			private static readonly IntPtr NativeFieldInfoPtr_depth;

			// Token: 0x04000F36 RID: 3894
			private static readonly IntPtr NativeFieldInfoPtr_item;

			// Token: 0x04000F37 RID: 3895
			private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;
		}

		// Token: 0x02000197 RID: 407
		[ObfuscatedName("UnityEngine.UIElements.TreeView/<GetAllItems>d__64")]
		public sealed class _GetAllItems_d__64 : Object
		{
			// Token: 0x06001611 RID: 5649 RVA: 0x00069684 File Offset: 0x00067884
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645594, XrefRangeEnd = 645597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetAllItems_d__64(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001612 RID: 5650 RVA: 0x000696E4 File Offset: 0x000678E4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001613 RID: 5651 RVA: 0x00069728 File Offset: 0x00067928
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645597, XrefRangeEnd = 645634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170006B3 RID: 1715
			// (get) Token: 0x06001614 RID: 5652 RVA: 0x00069778 File Offset: 0x00067978
			public unsafe ITreeViewItem System.Collections.Generic.IEnumerator<UnityEngine.UIElements.ITreeViewItem>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_ITreeViewItem__get_Current_Private_Virtual_Final_New_get_ITreeViewItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr3) : null;
				}
			}

			// Token: 0x06001615 RID: 5653 RVA: 0x000697D0 File Offset: 0x000679D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645634, XrefRangeEnd = 645640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170006B4 RID: 1716
			// (get) Token: 0x06001616 RID: 5654 RVA: 0x00069814 File Offset: 0x00067A14
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001617 RID: 5655 RVA: 0x0006986C File Offset: 0x00067A6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 645640, XrefRangeEnd = 645650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<ITreeViewItem> System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ITreeViewItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ITreeViewItem>>(intPtr3) : null;
			}

			// Token: 0x06001618 RID: 5656 RVA: 0x000698C4 File Offset: 0x00067AC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06001619 RID: 5657 RVA: 0x0006991C File Offset: 0x00067B1C
			// Note: this type is marked as 'beforefieldinit'.
			static _GetAllItems_d__64()
			{
				Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreeView>.NativeClassPtr, "<GetAllItems>d__64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr);
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<>1__state");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_ITreeViewItem_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<>2__current");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<>l__initialThreadId");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr_rootItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "rootItems");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr___3__rootItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<>3__rootItems");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr__iteratorStack_5__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<iteratorStack>5__1");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentIterator_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<currentIterator>5__2");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr__hasNext_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<hasNext>5__3");
				TreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentItem_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, "<currentItem>5__4");
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665833);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665834);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665835);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_ITreeViewItem__get_Current_Private_Virtual_Final_New_get_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665836);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665837);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665838);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665839);
				TreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeView._GetAllItems_d__64>.NativeClassPtr, 100665840);
			}

			// Token: 0x0600161A RID: 5658 RVA: 0x000022B4 File Offset: 0x000004B4
			public _GetAllItems_d__64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006AA RID: 1706
			// (get) Token: 0x0600161B RID: 5659 RVA: 0x00069A9C File Offset: 0x00067C9C
			// (set) Token: 0x0600161C RID: 5660 RVA: 0x00069AC4 File Offset: 0x00067CC4
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170006AB RID: 1707
			// (get) Token: 0x0600161D RID: 5661 RVA: 0x00069AE8 File Offset: 0x00067CE8
			// (set) Token: 0x0600161E RID: 5662 RVA: 0x00069B1C File Offset: 0x00067D1C
			public unsafe ITreeViewItem field_Private_ITreeViewItem_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_ITreeViewItem_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_ITreeViewItem_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006AC RID: 1708
			// (get) Token: 0x0600161F RID: 5663 RVA: 0x00069B44 File Offset: 0x00067D44
			// (set) Token: 0x06001620 RID: 5664 RVA: 0x00069B6C File Offset: 0x00067D6C
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x170006AD RID: 1709
			// (get) Token: 0x06001621 RID: 5665 RVA: 0x00069B90 File Offset: 0x00067D90
			// (set) Token: 0x06001622 RID: 5666 RVA: 0x00069BC4 File Offset: 0x00067DC4
			public unsafe IEnumerable<ITreeViewItem> rootItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_rootItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr_rootItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006AE RID: 1710
			// (get) Token: 0x06001623 RID: 5667 RVA: 0x00069BEC File Offset: 0x00067DEC
			// (set) Token: 0x06001624 RID: 5668 RVA: 0x00069C20 File Offset: 0x00067E20
			public unsafe IEnumerable<ITreeViewItem> __3__rootItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr___3__rootItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr___3__rootItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006AF RID: 1711
			// (get) Token: 0x06001625 RID: 5669 RVA: 0x00069C48 File Offset: 0x00067E48
			// (set) Token: 0x06001626 RID: 5670 RVA: 0x00069C7C File Offset: 0x00067E7C
			public unsafe Stack<IEnumerator<ITreeViewItem>> _iteratorStack_5__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__iteratorStack_5__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<IEnumerator<ITreeViewItem>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__iteratorStack_5__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006B0 RID: 1712
			// (get) Token: 0x06001627 RID: 5671 RVA: 0x00069CA4 File Offset: 0x00067EA4
			// (set) Token: 0x06001628 RID: 5672 RVA: 0x00069CD8 File Offset: 0x00067ED8
			public unsafe IEnumerator<ITreeViewItem> _currentIterator_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentIterator_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<ITreeViewItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentIterator_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006B1 RID: 1713
			// (get) Token: 0x06001629 RID: 5673 RVA: 0x00069D00 File Offset: 0x00067F00
			// (set) Token: 0x0600162A RID: 5674 RVA: 0x00069D28 File Offset: 0x00067F28
			public unsafe bool _hasNext_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__hasNext_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__hasNext_5__3)) = value;
				}
			}

			// Token: 0x170006B2 RID: 1714
			// (get) Token: 0x0600162B RID: 5675 RVA: 0x00069D4C File Offset: 0x00067F4C
			// (set) Token: 0x0600162C RID: 5676 RVA: 0x00069D80 File Offset: 0x00067F80
			public unsafe ITreeViewItem _currentItem_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentItem_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentItem_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F38 RID: 3896
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000F39 RID: 3897
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITreeViewItem_0;

			// Token: 0x04000F3A RID: 3898
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000F3B RID: 3899
			private static readonly IntPtr NativeFieldInfoPtr_rootItems;

			// Token: 0x04000F3C RID: 3900
			private static readonly IntPtr NativeFieldInfoPtr___3__rootItems;

			// Token: 0x04000F3D RID: 3901
			private static readonly IntPtr NativeFieldInfoPtr__iteratorStack_5__1;

			// Token: 0x04000F3E RID: 3902
			private static readonly IntPtr NativeFieldInfoPtr__currentIterator_5__2;

			// Token: 0x04000F3F RID: 3903
			private static readonly IntPtr NativeFieldInfoPtr__hasNext_5__3;

			// Token: 0x04000F40 RID: 3904
			private static readonly IntPtr NativeFieldInfoPtr__currentItem_5__4;

			// Token: 0x04000F41 RID: 3905
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000F42 RID: 3906
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000F43 RID: 3907
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000F44 RID: 3908
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_ITreeViewItem__get_Current_Private_Virtual_Final_New_get_ITreeViewItem_0;

			// Token: 0x04000F45 RID: 3909
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000F46 RID: 3910
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000F47 RID: 3911
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ITreeViewItem_0;

			// Token: 0x04000F48 RID: 3912
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02000198 RID: 408
		public sealed class <GetAllItems>d__64
		{
		}
	}
}
