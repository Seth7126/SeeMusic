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
	// Token: 0x020001A1 RID: 417
	public class InternalTreeView : VisualElement
	{
		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x060016B1 RID: 5809 RVA: 0x0006BDC8 File Offset: 0x00069FC8
		public unsafe Action<VisualElement, ITreeViewItem> unbindItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_ITreeViewItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, ITreeViewItem>>(intPtr3) : null;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x060016FA RID: 5882 RVA: 0x0006D070 File Offset: 0x0006B270
		// (set) Token: 0x060016B2 RID: 5810 RVA: 0x0006BE20 File Offset: 0x0006A020
		public unsafe int itemHeight
		{
			get
			{
				return (int)this.m_ListView.fixedItemHeight;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_set_itemHeight_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x0006D0C0 File Offset: 0x0006B2C0
		// (set) Token: 0x060016B3 RID: 5811 RVA: 0x0006BE74 File Offset: 0x0006A074
		public unsafe bool showBorder
		{
			get
			{
				return this.m_ListView.showBorder;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x0006D0E0 File Offset: 0x0006B2E0
		// (set) Token: 0x060016B4 RID: 5812 RVA: 0x0006BEC8 File Offset: 0x0006A0C8
		public unsafe SelectionType selectionType
		{
			get
			{
				return this.m_ListView.selectionType;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x0006D100 File Offset: 0x0006B300
		// (set) Token: 0x060016B5 RID: 5813 RVA: 0x0006BF1C File Offset: 0x0006A11C
		public unsafe AlternatingRowBackground showAlternatingRowBackgrounds
		{
			get
			{
				return this.m_ListView.showAlternatingRowBackgrounds;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060016B6 RID: 5814 RVA: 0x0006BF70 File Offset: 0x0006A170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646864, XrefRangeEnd = 646967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InternalTreeView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x0006BFBC File Offset: 0x0006A1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646967, XrefRangeEnd = 646970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshItems()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_RefreshItems_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x0006C000 File Offset: 0x0006A200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646970, XrefRangeEnd = 646973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rebuild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_Rebuild_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x0006C044 File Offset: 0x0006A244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646973, XrefRangeEnd = 646979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnViewDataReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InternalTreeView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x0006C094 File Offset: 0x0006A294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646979, XrefRangeEnd = 646986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<ITreeViewItem> GetAllItems(IEnumerable<ITreeViewItem> rootItems)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rootItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_GetAllItems_Public_Static_IEnumerable_1_ITreeViewItem_IEnumerable_1_ITreeViewItem_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr3) : null;
			}
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x0006C0F4 File Offset: 0x0006A2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646986, XrefRangeEnd = 646993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_OnKeyDown_Public_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x0006C150 File Offset: 0x0006A350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ListViewRefresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_ListViewRefresh_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x0006C194 File Offset: 0x0006A394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646993, XrefRangeEnd = 647022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemsChosen(IEnumerable<Object> chosenItems)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chosenItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_OnItemsChosen_Private_Void_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016BE RID: 5822 RVA: 0x0006C1F0 File Offset: 0x0006A3F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647022, XrefRangeEnd = 647054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSelectionChange(IEnumerable<Object> selectedListItems)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selectedListItems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_OnSelectionChange_Private_Void_IEnumerable_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x0006C24C File Offset: 0x0006A44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTreeViewMouseUp(MouseUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_OnTreeViewMouseUp_Private_Void_MouseUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x0006C2A8 File Offset: 0x0006A4A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647054, XrefRangeEnd = 647139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnItemMouseUp(MouseUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_OnItemMouseUp_Private_Void_MouseUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x0006C304 File Offset: 0x0006A504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647139, XrefRangeEnd = 647213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement MakeTreeItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_MakeTreeItem_Private_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x0006C35C File Offset: 0x0006A55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647213, XrefRangeEnd = 647227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_UnbindTreeItem_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x0006C3C8 File Offset: 0x0006A5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647227, XrefRangeEnd = 647275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_BindTreeItem_Private_Void_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x0006C434 File Offset: 0x0006A634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647275, XrefRangeEnd = 647282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetItemId(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_GetItemId_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x0006C498 File Offset: 0x0006A698
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 647292, RefRangeEnd = 647297, XrefRangeStart = 647282, XrefRangeEnd = 647292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpandedByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_IsExpandedByIndex_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x0006C4FC File Offset: 0x0006A6FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647321, RefRangeEnd = 647323, XrefRangeStart = 647297, XrefRangeEnd = 647321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CollapseItemByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_CollapseItemByIndex_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C7 RID: 5831 RVA: 0x0006C550 File Offset: 0x0006A750
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647354, RefRangeEnd = 647356, XrefRangeStart = 647323, XrefRangeEnd = 647354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandItemByIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_ExpandItemByIndex_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x0006C5A4 File Offset: 0x0006A7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647356, XrefRangeEnd = 647375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ToggleExpandedState(ChangeEvent<bool> evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_ToggleExpandedState_Private_Void_ChangeEvent_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x0006C600 File Offset: 0x0006A800
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 647409, RefRangeEnd = 647412, XrefRangeStart = 647375, XrefRangeEnd = 647409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateWrappers(IEnumerable<ITreeViewItem> treeViewItems, int depth, ref List<InternalTreeView.TreeViewItemWrapper> wrappers)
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
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_ITreeViewItem_Int32_byref_List_1_TreeViewItemWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			wrappers = ((intPtr4 == 0) ? null : new List(intPtr4));
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x0006C6A4 File Offset: 0x0006A8A4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 647415, RefRangeEnd = 647419, XrefRangeStart = 647412, XrefRangeEnd = 647415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegenerateWrappers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_RegenerateWrappers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x0006C6E8 File Offset: 0x0006A8E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647419, XrefRangeEnd = 647428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x0006C744 File Offset: 0x0006A944
		// Note: this type is marked as 'beforefieldinit'.
		static InternalTreeView()
		{
			Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "InternalTreeView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr);
			InternalTreeView.NativeFieldInfoPtr_s_ListViewName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "s_ListViewName");
			InternalTreeView.NativeFieldInfoPtr_s_ItemToggleName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "s_ItemToggleName");
			InternalTreeView.NativeFieldInfoPtr_s_ItemIndentsContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "s_ItemIndentsContainerName");
			InternalTreeView.NativeFieldInfoPtr_s_ItemIndentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "s_ItemIndentName");
			InternalTreeView.NativeFieldInfoPtr_s_ItemContentContainerName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "s_ItemContentContainerName");
			InternalTreeView.NativeFieldInfoPtr_itemUssClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "itemUssClassName");
			InternalTreeView.NativeFieldInfoPtr_m_MakeItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_MakeItem");
			InternalTreeView.NativeFieldInfoPtr_onItemsChosen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "onItemsChosen");
			InternalTreeView.NativeFieldInfoPtr_onSelectionChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "onSelectionChange");
			InternalTreeView.NativeFieldInfoPtr_m_SelectedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_SelectedItems");
			InternalTreeView.NativeFieldInfoPtr_m_BindItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_BindItem");
			InternalTreeView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "<unbindItem>k__BackingField");
			InternalTreeView.NativeFieldInfoPtr_m_RootItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_RootItems");
			InternalTreeView.NativeFieldInfoPtr_m_ExpandedItemIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_ExpandedItemIds");
			InternalTreeView.NativeFieldInfoPtr_m_ItemWrappers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_ItemWrappers");
			InternalTreeView.NativeFieldInfoPtr_m_ListView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_ListView");
			InternalTreeView.NativeFieldInfoPtr_m_ScrollView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "m_ScrollView");
			InternalTreeView.NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665880);
			InternalTreeView.NativeMethodInfoPtr_set_itemHeight_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665881);
			InternalTreeView.NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665882);
			InternalTreeView.NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665883);
			InternalTreeView.NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665884);
			InternalTreeView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665885);
			InternalTreeView.NativeMethodInfoPtr_RefreshItems_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665886);
			InternalTreeView.NativeMethodInfoPtr_Rebuild_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665887);
			InternalTreeView.NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665888);
			InternalTreeView.NativeMethodInfoPtr_GetAllItems_Public_Static_IEnumerable_1_ITreeViewItem_IEnumerable_1_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665889);
			InternalTreeView.NativeMethodInfoPtr_OnKeyDown_Public_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665890);
			InternalTreeView.NativeMethodInfoPtr_ListViewRefresh_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665891);
			InternalTreeView.NativeMethodInfoPtr_OnItemsChosen_Private_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665892);
			InternalTreeView.NativeMethodInfoPtr_OnSelectionChange_Private_Void_IEnumerable_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665893);
			InternalTreeView.NativeMethodInfoPtr_OnTreeViewMouseUp_Private_Void_MouseUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665894);
			InternalTreeView.NativeMethodInfoPtr_OnItemMouseUp_Private_Void_MouseUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665895);
			InternalTreeView.NativeMethodInfoPtr_MakeTreeItem_Private_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665896);
			InternalTreeView.NativeMethodInfoPtr_UnbindTreeItem_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665897);
			InternalTreeView.NativeMethodInfoPtr_BindTreeItem_Private_Void_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665898);
			InternalTreeView.NativeMethodInfoPtr_GetItemId_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665899);
			InternalTreeView.NativeMethodInfoPtr_IsExpandedByIndex_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665900);
			InternalTreeView.NativeMethodInfoPtr_CollapseItemByIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665901);
			InternalTreeView.NativeMethodInfoPtr_ExpandItemByIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665902);
			InternalTreeView.NativeMethodInfoPtr_ToggleExpandedState_Private_Void_ChangeEvent_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665903);
			InternalTreeView.NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_ITreeViewItem_Int32_byref_List_1_TreeViewItemWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665904);
			InternalTreeView.NativeMethodInfoPtr_RegenerateWrappers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665905);
			InternalTreeView.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, 100665906);
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x00003CDC File Offset: 0x00001EDC
		public InternalTreeView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x0006CAE4 File Offset: 0x0006ACE4
		// (set) Token: 0x060016CF RID: 5839 RVA: 0x0006CB04 File Offset: 0x0006AD04
		public unsafe static string s_ListViewName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalTreeView.NativeFieldInfoPtr_s_ListViewName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalTreeView.NativeFieldInfoPtr_s_ListViewName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x0006CB1C File Offset: 0x0006AD1C
		// (set) Token: 0x060016D1 RID: 5841 RVA: 0x0006CB3C File Offset: 0x0006AD3C
		public unsafe static string s_ItemToggleName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalTreeView.NativeFieldInfoPtr_s_ItemToggleName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalTreeView.NativeFieldInfoPtr_s_ItemToggleName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x0006CB54 File Offset: 0x0006AD54
		// (set) Token: 0x060016D3 RID: 5843 RVA: 0x0006CB74 File Offset: 0x0006AD74
		public unsafe static string s_ItemIndentsContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalTreeView.NativeFieldInfoPtr_s_ItemIndentsContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalTreeView.NativeFieldInfoPtr_s_ItemIndentsContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x0006CB8C File Offset: 0x0006AD8C
		// (set) Token: 0x060016D5 RID: 5845 RVA: 0x0006CBAC File Offset: 0x0006ADAC
		public unsafe static string s_ItemIndentName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalTreeView.NativeFieldInfoPtr_s_ItemIndentName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalTreeView.NativeFieldInfoPtr_s_ItemIndentName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x0006CBC4 File Offset: 0x0006ADC4
		// (set) Token: 0x060016D7 RID: 5847 RVA: 0x0006CBE4 File Offset: 0x0006ADE4
		public unsafe static string s_ItemContentContainerName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalTreeView.NativeFieldInfoPtr_s_ItemContentContainerName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalTreeView.NativeFieldInfoPtr_s_ItemContentContainerName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x0006CBFC File Offset: 0x0006ADFC
		// (set) Token: 0x060016D9 RID: 5849 RVA: 0x0006CC1C File Offset: 0x0006AE1C
		public unsafe static string itemUssClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InternalTreeView.NativeFieldInfoPtr_itemUssClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InternalTreeView.NativeFieldInfoPtr_itemUssClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x060016DA RID: 5850 RVA: 0x0006CC34 File Offset: 0x0006AE34
		// (set) Token: 0x060016DB RID: 5851 RVA: 0x0006CC68 File Offset: 0x0006AE68
		public unsafe Func<VisualElement> m_MakeItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_MakeItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<VisualElement>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_MakeItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x060016DC RID: 5852 RVA: 0x0006CC90 File Offset: 0x0006AE90
		// (set) Token: 0x060016DD RID: 5853 RVA: 0x0006CCC4 File Offset: 0x0006AEC4
		public unsafe Action<IEnumerable<ITreeViewItem>> onItemsChosen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_onItemsChosen);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<ITreeViewItem>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_onItemsChosen), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x060016DE RID: 5854 RVA: 0x0006CCEC File Offset: 0x0006AEEC
		// (set) Token: 0x060016DF RID: 5855 RVA: 0x0006CD20 File Offset: 0x0006AF20
		public unsafe Action<IEnumerable<ITreeViewItem>> onSelectionChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_onSelectionChange);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<ITreeViewItem>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_onSelectionChange), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x0006CD48 File Offset: 0x0006AF48
		// (set) Token: 0x060016E1 RID: 5857 RVA: 0x0006CD7C File Offset: 0x0006AF7C
		public unsafe List<ITreeViewItem> m_SelectedItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_SelectedItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_SelectedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x060016E2 RID: 5858 RVA: 0x0006CDA4 File Offset: 0x0006AFA4
		// (set) Token: 0x060016E3 RID: 5859 RVA: 0x0006CDD8 File Offset: 0x0006AFD8
		public unsafe Action<VisualElement, ITreeViewItem> m_BindItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_BindItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_BindItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x060016E4 RID: 5860 RVA: 0x0006CE00 File Offset: 0x0006B000
		// (set) Token: 0x060016E5 RID: 5861 RVA: 0x0006CE34 File Offset: 0x0006B034
		public unsafe Action<VisualElement, ITreeViewItem> field_Private_Action_2_VisualElement_ITreeViewItem_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<VisualElement, ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x0006CE5C File Offset: 0x0006B05C
		// (set) Token: 0x060016E7 RID: 5863 RVA: 0x0006CE90 File Offset: 0x0006B090
		public unsafe IList<ITreeViewItem> m_RootItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_RootItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IList<ITreeViewItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_RootItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x0006CEB8 File Offset: 0x0006B0B8
		// (set) Token: 0x060016E9 RID: 5865 RVA: 0x0006CEEC File Offset: 0x0006B0EC
		public unsafe List<int> m_ExpandedItemIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ExpandedItemIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ExpandedItemIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x0006CF14 File Offset: 0x0006B114
		// (set) Token: 0x060016EB RID: 5867 RVA: 0x0006CF48 File Offset: 0x0006B148
		public unsafe List<InternalTreeView.TreeViewItemWrapper> m_ItemWrappers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ItemWrappers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InternalTreeView.TreeViewItemWrapper>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ItemWrappers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x0006CF70 File Offset: 0x0006B170
		// (set) Token: 0x060016ED RID: 5869 RVA: 0x0006CFA4 File Offset: 0x0006B1A4
		public unsafe ListView m_ListView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ListView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ListView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x0006CFCC File Offset: 0x0006B1CC
		// (set) Token: 0x060016EF RID: 5871 RVA: 0x0006D000 File Offset: 0x0006B200
		public unsafe ScrollView m_ScrollView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ScrollView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.NativeFieldInfoPtr_m_ScrollView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onItemsChosen(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onItemsChosen(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x00003789 File Offset: 0x00001989
		public void add_onSelectionChange(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_onSelectionChange(Action<IEnumerable<ITreeViewItem>> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x00003789 File Offset: 0x00001989
		public ITreeViewItem selectedItem
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x00003789 File Offset: 0x00001989
		public IEnumerable<ITreeViewItem> selectedItems
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060016F6 RID: 5878 RVA: 0x0006D028 File Offset: 0x0006B228
		// (set) Token: 0x060016F7 RID: 5879 RVA: 0x0006D040 File Offset: 0x0006B240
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

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060016F8 RID: 5880 RVA: 0x0006D051 File Offset: 0x0006B251
		public IEnumerable<ITreeViewItem> items
		{
			get
			{
				return InternalTreeView.GetAllItems(this.m_RootItems);
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060016F9 RID: 5881 RVA: 0x0006D05E File Offset: 0x0006B25E
		public float resolvedItemHeight
		{
			get
			{
				return this.m_ListView.ResolveItemHeight(-1f);
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x0006D090 File Offset: 0x0006B290
		// (set) Token: 0x060016FC RID: 5884 RVA: 0x0006D0AD File Offset: 0x0006B2AD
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

		// Token: 0x06001700 RID: 5888 RVA: 0x0006D11D File Offset: 0x0006B31D
		public void SetSelection(int id)
		{
			this.SetSelection(new int[] { id });
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x0006D131 File Offset: 0x0006B331
		public void SetSelection(IEnumerable<int> ids)
		{
			this.SetSelectionInternal(ids, true);
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0006D13D File Offset: 0x0006B33D
		public void SetSelectionWithoutNotify(IEnumerable<int> ids)
		{
			this.SetSelectionInternal(ids, false);
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x00003789 File Offset: 0x00001989
		public void SetSelectionInternal(IEnumerable<int> ids, bool sendNotification)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x0006D14C File Offset: 0x0006B34C
		public void SetSelectionByIndices(IEnumerable<int> indexes, bool sendNotification)
		{
			bool flag = indexes == null;
			if (!flag)
			{
				this.ListViewRefresh();
				this.m_ListView.SetSelectionInternal(indexes, sendNotification);
			}
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x0006D17C File Offset: 0x0006B37C
		public void AddToSelection(int id)
		{
			int itemIndex = this.GetItemIndex(id, true);
			this.ListViewRefresh();
			this.m_ListView.AddToSelection(itemIndex);
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x0006D1A8 File Offset: 0x0006B3A8
		public void RemoveFromSelection(int id)
		{
			int itemIndex = this.GetItemIndex(id, false);
			this.m_ListView.RemoveFromSelection(itemIndex);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00003789 File Offset: 0x00001989
		public int GetItemIndex(int id, [Optional] bool expand)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x0006D1CC File Offset: 0x0006B3CC
		public void ClearSelection()
		{
			this.m_ListView.ClearSelection();
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x0006D1DB File Offset: 0x0006B3DB
		public void ScrollTo(VisualElement visualElement)
		{
			this.m_ListView.ScrollTo(visualElement);
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x0006D1EC File Offset: 0x0006B3EC
		public void ScrollToItem(int id)
		{
			int itemIndex = this.GetItemIndex(id, true);
			this.RefreshItems();
			this.m_ListView.ScrollToItem(itemIndex);
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00003789 File Offset: 0x00001989
		public void CopyExpandedStates(ITreeViewItem source, ITreeViewItem target)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00003789 File Offset: 0x00001989
		public bool IsExpanded(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x00003789 File Offset: 0x00001989
		public void CollapseItem(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00003789 File Offset: 0x00001989
		public void ExpandItem(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x00003789 File Offset: 0x00001989
		public ITreeViewItem FindItem(int id)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x0006D218 File Offset: 0x0006B418
		public void CollapseAll()
		{
			bool flag = this.m_ExpandedItemIds.Count == 0;
			if (!flag)
			{
				this.m_ExpandedItemIds.Clear();
				this.RegenerateWrappers();
				this.RefreshItems();
			}
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x0006D254 File Offset: 0x0006B454
		public int <SetSelectionInternal>b__69_0(int id)
		{
			return this.GetItemIndex(id, true);
		}

		// Token: 0x04000F97 RID: 3991
		private static readonly IntPtr NativeFieldInfoPtr_s_ListViewName;

		// Token: 0x04000F98 RID: 3992
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemToggleName;

		// Token: 0x04000F99 RID: 3993
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemIndentsContainerName;

		// Token: 0x04000F9A RID: 3994
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemIndentName;

		// Token: 0x04000F9B RID: 3995
		private static readonly IntPtr NativeFieldInfoPtr_s_ItemContentContainerName;

		// Token: 0x04000F9C RID: 3996
		private static readonly IntPtr NativeFieldInfoPtr_itemUssClassName;

		// Token: 0x04000F9D RID: 3997
		private static readonly IntPtr NativeFieldInfoPtr_m_MakeItem;

		// Token: 0x04000F9E RID: 3998
		private static readonly IntPtr NativeFieldInfoPtr_onItemsChosen;

		// Token: 0x04000F9F RID: 3999
		private static readonly IntPtr NativeFieldInfoPtr_onSelectionChange;

		// Token: 0x04000FA0 RID: 4000
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedItems;

		// Token: 0x04000FA1 RID: 4001
		private static readonly IntPtr NativeFieldInfoPtr_m_BindItem;

		// Token: 0x04000FA2 RID: 4002
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_2_VisualElement_ITreeViewItem_0;

		// Token: 0x04000FA3 RID: 4003
		private static readonly IntPtr NativeFieldInfoPtr_m_RootItems;

		// Token: 0x04000FA4 RID: 4004
		private static readonly IntPtr NativeFieldInfoPtr_m_ExpandedItemIds;

		// Token: 0x04000FA5 RID: 4005
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemWrappers;

		// Token: 0x04000FA6 RID: 4006
		private static readonly IntPtr NativeFieldInfoPtr_m_ListView;

		// Token: 0x04000FA7 RID: 4007
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollView;

		// Token: 0x04000FA8 RID: 4008
		private static readonly IntPtr NativeMethodInfoPtr_get_unbindItem_Public_get_Action_2_VisualElement_ITreeViewItem_0;

		// Token: 0x04000FA9 RID: 4009
		private static readonly IntPtr NativeMethodInfoPtr_set_itemHeight_Public_set_Void_Int32_0;

		// Token: 0x04000FAA RID: 4010
		private static readonly IntPtr NativeMethodInfoPtr_set_showBorder_Public_set_Void_Boolean_0;

		// Token: 0x04000FAB RID: 4011
		private static readonly IntPtr NativeMethodInfoPtr_set_selectionType_Public_set_Void_SelectionType_0;

		// Token: 0x04000FAC RID: 4012
		private static readonly IntPtr NativeMethodInfoPtr_set_showAlternatingRowBackgrounds_Public_set_Void_AlternatingRowBackground_0;

		// Token: 0x04000FAD RID: 4013
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000FAE RID: 4014
		private static readonly IntPtr NativeMethodInfoPtr_RefreshItems_Public_Void_0;

		// Token: 0x04000FAF RID: 4015
		private static readonly IntPtr NativeMethodInfoPtr_Rebuild_Public_Void_0;

		// Token: 0x04000FB0 RID: 4016
		private static readonly IntPtr NativeMethodInfoPtr_OnViewDataReady_Internal_Virtual_Void_0;

		// Token: 0x04000FB1 RID: 4017
		private static readonly IntPtr NativeMethodInfoPtr_GetAllItems_Public_Static_IEnumerable_1_ITreeViewItem_IEnumerable_1_ITreeViewItem_0;

		// Token: 0x04000FB2 RID: 4018
		private static readonly IntPtr NativeMethodInfoPtr_OnKeyDown_Public_Void_KeyDownEvent_0;

		// Token: 0x04000FB3 RID: 4019
		private static readonly IntPtr NativeMethodInfoPtr_ListViewRefresh_Private_Void_0;

		// Token: 0x04000FB4 RID: 4020
		private static readonly IntPtr NativeMethodInfoPtr_OnItemsChosen_Private_Void_IEnumerable_1_Object_0;

		// Token: 0x04000FB5 RID: 4021
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectionChange_Private_Void_IEnumerable_1_Object_0;

		// Token: 0x04000FB6 RID: 4022
		private static readonly IntPtr NativeMethodInfoPtr_OnTreeViewMouseUp_Private_Void_MouseUpEvent_0;

		// Token: 0x04000FB7 RID: 4023
		private static readonly IntPtr NativeMethodInfoPtr_OnItemMouseUp_Private_Void_MouseUpEvent_0;

		// Token: 0x04000FB8 RID: 4024
		private static readonly IntPtr NativeMethodInfoPtr_MakeTreeItem_Private_VisualElement_0;

		// Token: 0x04000FB9 RID: 4025
		private static readonly IntPtr NativeMethodInfoPtr_UnbindTreeItem_Private_Void_VisualElement_Int32_0;

		// Token: 0x04000FBA RID: 4026
		private static readonly IntPtr NativeMethodInfoPtr_BindTreeItem_Private_Void_VisualElement_Int32_0;

		// Token: 0x04000FBB RID: 4027
		private static readonly IntPtr NativeMethodInfoPtr_GetItemId_Internal_Int32_Int32_0;

		// Token: 0x04000FBC RID: 4028
		private static readonly IntPtr NativeMethodInfoPtr_IsExpandedByIndex_Private_Boolean_Int32_0;

		// Token: 0x04000FBD RID: 4029
		private static readonly IntPtr NativeMethodInfoPtr_CollapseItemByIndex_Private_Void_Int32_0;

		// Token: 0x04000FBE RID: 4030
		private static readonly IntPtr NativeMethodInfoPtr_ExpandItemByIndex_Private_Void_Int32_0;

		// Token: 0x04000FBF RID: 4031
		private static readonly IntPtr NativeMethodInfoPtr_ToggleExpandedState_Private_Void_ChangeEvent_1_Boolean_0;

		// Token: 0x04000FC0 RID: 4032
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrappers_Private_Void_IEnumerable_1_ITreeViewItem_Int32_byref_List_1_TreeViewItemWrapper_0;

		// Token: 0x04000FC1 RID: 4033
		private static readonly IntPtr NativeMethodInfoPtr_RegenerateWrappers_Private_Void_0;

		// Token: 0x04000FC2 RID: 4034
		private static readonly IntPtr NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x020001A2 RID: 418
		public new class UxmlFactory : UxmlFactory<InternalTreeView, InternalTreeView.UxmlTraits>
		{
			// Token: 0x06001712 RID: 5906 RVA: 0x0006D260 File Offset: 0x0006B460
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 646749, RefRangeEnd = 646750, XrefRangeStart = 646746, XrefRangeEnd = 646749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalTreeView.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001713 RID: 5907 RVA: 0x0006D2AB File Offset: 0x0006B4AB
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<InternalTreeView.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalTreeView.UxmlFactory>.NativeClassPtr);
				InternalTreeView.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView.UxmlFactory>.NativeClassPtr, 100665908);
			}

			// Token: 0x06001714 RID: 5908 RVA: 0x0006D2DF File Offset: 0x0006B4DF
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FC3 RID: 4035
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001A3 RID: 419
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x06001715 RID: 5909 RVA: 0x0006D2E8 File Offset: 0x0006B4E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646750, XrefRangeEnd = 646761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InternalTreeView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001716 RID: 5910 RVA: 0x0006D384 File Offset: 0x0006B584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646761, XrefRangeEnd = 646807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001717 RID: 5911 RVA: 0x0006D3D0 File Offset: 0x0006B5D0
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr);
				InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ItemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr, "m_ItemHeight");
				InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr, "m_ShowBorder");
				InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr, "m_SelectionType");
				InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr, "m_ShowAlternatingRowBackgrounds");
				InternalTreeView.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr, 100665909);
				InternalTreeView.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView.UxmlTraits>.NativeClassPtr, 100665910);
			}

			// Token: 0x06001718 RID: 5912 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000708 RID: 1800
			// (get) Token: 0x06001719 RID: 5913 RVA: 0x0006D474 File Offset: 0x0006B674
			// (set) Token: 0x0600171A RID: 5914 RVA: 0x0006D4A8 File Offset: 0x0006B6A8
			public unsafe UxmlIntAttributeDescription m_ItemHeight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ItemHeight);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlIntAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ItemHeight), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000709 RID: 1801
			// (get) Token: 0x0600171B RID: 5915 RVA: 0x0006D4D0 File Offset: 0x0006B6D0
			// (set) Token: 0x0600171C RID: 5916 RVA: 0x0006D504 File Offset: 0x0006B704
			public unsafe UxmlBoolAttributeDescription m_ShowBorder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowBorder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700070A RID: 1802
			// (get) Token: 0x0600171D RID: 5917 RVA: 0x0006D52C File Offset: 0x0006B72C
			// (set) Token: 0x0600171E RID: 5918 RVA: 0x0006D560 File Offset: 0x0006B760
			public unsafe UxmlEnumAttributeDescription<SelectionType> m_SelectionType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<SelectionType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_SelectionType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700070B RID: 1803
			// (get) Token: 0x0600171F RID: 5919 RVA: 0x0006D588 File Offset: 0x0006B788
			// (set) Token: 0x06001720 RID: 5920 RVA: 0x0006D5BC File Offset: 0x0006B7BC
			public unsafe UxmlEnumAttributeDescription<AlternatingRowBackground> m_ShowAlternatingRowBackgrounds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlEnumAttributeDescription<AlternatingRowBackground>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.UxmlTraits.NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000FC4 RID: 4036
			private static readonly IntPtr NativeFieldInfoPtr_m_ItemHeight;

			// Token: 0x04000FC5 RID: 4037
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowBorder;

			// Token: 0x04000FC6 RID: 4038
			private static readonly IntPtr NativeFieldInfoPtr_m_SelectionType;

			// Token: 0x04000FC7 RID: 4039
			private static readonly IntPtr NativeFieldInfoPtr_m_ShowAlternatingRowBackgrounds;

			// Token: 0x04000FC8 RID: 4040
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000FC9 RID: 4041
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020001A4 RID: 420
			public sealed class <get_uxmlChildElementsDescription>d__5
			{
			}
		}

		// Token: 0x020001A5 RID: 421
		public sealed class TreeViewItemWrapper : ValueType
		{
			// Token: 0x1700070E RID: 1806
			// (get) Token: 0x06001721 RID: 5921 RVA: 0x0006D5E4 File Offset: 0x0006B7E4
			public unsafe int id
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646807, XrefRangeEnd = 646811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView.TreeViewItemWrapper.NativeMethodInfoPtr_get_id_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001722 RID: 5922 RVA: 0x0006D63C File Offset: 0x0006B83C
			// Note: this type is marked as 'beforefieldinit'.
			static TreeViewItemWrapper()
			{
				Il2CppClassPointerStore<InternalTreeView.TreeViewItemWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "TreeViewItemWrapper");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalTreeView.TreeViewItemWrapper>.NativeClassPtr);
				InternalTreeView.TreeViewItemWrapper.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView.TreeViewItemWrapper>.NativeClassPtr, "depth");
				InternalTreeView.TreeViewItemWrapper.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView.TreeViewItemWrapper>.NativeClassPtr, "item");
				InternalTreeView.TreeViewItemWrapper.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView.TreeViewItemWrapper>.NativeClassPtr, 100665911);
			}

			// Token: 0x06001723 RID: 5923 RVA: 0x0000679C File Offset: 0x0000499C
			public TreeViewItemWrapper(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001724 RID: 5924 RVA: 0x0006D6A3 File Offset: 0x0006B8A3
			public TreeViewItemWrapper()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalTreeView.TreeViewItemWrapper>.NativeClassPtr))
			{
			}

			// Token: 0x1700070C RID: 1804
			// (get) Token: 0x06001725 RID: 5925 RVA: 0x0006D6B8 File Offset: 0x0006B8B8
			// (set) Token: 0x06001726 RID: 5926 RVA: 0x0006D6E0 File Offset: 0x0006B8E0
			public unsafe int depth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.TreeViewItemWrapper.NativeFieldInfoPtr_depth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.TreeViewItemWrapper.NativeFieldInfoPtr_depth)) = value;
				}
			}

			// Token: 0x1700070D RID: 1805
			// (get) Token: 0x06001727 RID: 5927 RVA: 0x0006D704 File Offset: 0x0006B904
			// (set) Token: 0x06001728 RID: 5928 RVA: 0x0006D738 File Offset: 0x0006B938
			public unsafe ITreeViewItem item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.TreeViewItemWrapper.NativeFieldInfoPtr_item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView.TreeViewItemWrapper.NativeFieldInfoPtr_item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000FCA RID: 4042
			private static readonly IntPtr NativeFieldInfoPtr_depth;

			// Token: 0x04000FCB RID: 4043
			private static readonly IntPtr NativeFieldInfoPtr_item;

			// Token: 0x04000FCC RID: 4044
			private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;
		}

		// Token: 0x020001A6 RID: 422
		[ObfuscatedName("UnityEngine.UIElements.InternalTreeView/<GetAllItems>d__64")]
		public sealed class _GetAllItems_d__64 : Object
		{
			// Token: 0x06001729 RID: 5929 RVA: 0x0006D760 File Offset: 0x0006B960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetAllItems_d__64(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600172A RID: 5930 RVA: 0x0006D7C0 File Offset: 0x0006B9C0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600172B RID: 5931 RVA: 0x0006D804 File Offset: 0x0006BA04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646811, XrefRangeEnd = 646848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x0600172C RID: 5932 RVA: 0x0006D854 File Offset: 0x0006BA54
			public unsafe ITreeViewItem System.Collections.Generic.IEnumerator<UnityEngine.UIElements.ITreeViewItem>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_ITreeViewItem__get_Current_Private_Virtual_Final_New_get_ITreeViewItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr3) : null;
				}
			}

			// Token: 0x0600172D RID: 5933 RVA: 0x0006D8AC File Offset: 0x0006BAAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646848, XrefRangeEnd = 646854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x0600172E RID: 5934 RVA: 0x0006D8F0 File Offset: 0x0006BAF0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600172F RID: 5935 RVA: 0x0006D948 File Offset: 0x0006BB48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 646854, XrefRangeEnd = 646864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<ITreeViewItem> System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ITreeViewItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ITreeViewItem>>(intPtr3) : null;
			}

			// Token: 0x06001730 RID: 5936 RVA: 0x0006D9A0 File Offset: 0x0006BBA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06001731 RID: 5937 RVA: 0x0006D9F8 File Offset: 0x0006BBF8
			// Note: this type is marked as 'beforefieldinit'.
			static _GetAllItems_d__64()
			{
				Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InternalTreeView>.NativeClassPtr, "<GetAllItems>d__64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr);
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<>1__state");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_ITreeViewItem_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<>2__current");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<>l__initialThreadId");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_rootItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "rootItems");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr___3__rootItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<>3__rootItems");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__iteratorStack_5__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<iteratorStack>5__1");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentIterator_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<currentIterator>5__2");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__hasNext_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<hasNext>5__3");
				InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentItem_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, "<currentItem>5__4");
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665912);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665913);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665914);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_ITreeViewItem__get_Current_Private_Virtual_Final_New_get_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665915);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665916);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665917);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ITreeViewItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665918);
				InternalTreeView._GetAllItems_d__64.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalTreeView._GetAllItems_d__64>.NativeClassPtr, 100665919);
			}

			// Token: 0x06001732 RID: 5938 RVA: 0x000022B4 File Offset: 0x000004B4
			public _GetAllItems_d__64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700070F RID: 1807
			// (get) Token: 0x06001733 RID: 5939 RVA: 0x0006DB78 File Offset: 0x0006BD78
			// (set) Token: 0x06001734 RID: 5940 RVA: 0x0006DBA0 File Offset: 0x0006BDA0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000710 RID: 1808
			// (get) Token: 0x06001735 RID: 5941 RVA: 0x0006DBC4 File Offset: 0x0006BDC4
			// (set) Token: 0x06001736 RID: 5942 RVA: 0x0006DBF8 File Offset: 0x0006BDF8
			public unsafe ITreeViewItem field_Private_ITreeViewItem_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_ITreeViewItem_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_ITreeViewItem_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000711 RID: 1809
			// (get) Token: 0x06001737 RID: 5943 RVA: 0x0006DC20 File Offset: 0x0006BE20
			// (set) Token: 0x06001738 RID: 5944 RVA: 0x0006DC48 File Offset: 0x0006BE48
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x17000712 RID: 1810
			// (get) Token: 0x06001739 RID: 5945 RVA: 0x0006DC6C File Offset: 0x0006BE6C
			// (set) Token: 0x0600173A RID: 5946 RVA: 0x0006DCA0 File Offset: 0x0006BEA0
			public unsafe IEnumerable<ITreeViewItem> rootItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_rootItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr_rootItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000713 RID: 1811
			// (get) Token: 0x0600173B RID: 5947 RVA: 0x0006DCC8 File Offset: 0x0006BEC8
			// (set) Token: 0x0600173C RID: 5948 RVA: 0x0006DCFC File Offset: 0x0006BEFC
			public unsafe IEnumerable<ITreeViewItem> __3__rootItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr___3__rootItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<ITreeViewItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr___3__rootItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000714 RID: 1812
			// (get) Token: 0x0600173D RID: 5949 RVA: 0x0006DD24 File Offset: 0x0006BF24
			// (set) Token: 0x0600173E RID: 5950 RVA: 0x0006DD58 File Offset: 0x0006BF58
			public unsafe Stack<IEnumerator<ITreeViewItem>> _iteratorStack_5__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__iteratorStack_5__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<IEnumerator<ITreeViewItem>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__iteratorStack_5__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000715 RID: 1813
			// (get) Token: 0x0600173F RID: 5951 RVA: 0x0006DD80 File Offset: 0x0006BF80
			// (set) Token: 0x06001740 RID: 5952 RVA: 0x0006DDB4 File Offset: 0x0006BFB4
			public unsafe IEnumerator<ITreeViewItem> _currentIterator_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentIterator_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<ITreeViewItem>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentIterator_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000716 RID: 1814
			// (get) Token: 0x06001741 RID: 5953 RVA: 0x0006DDDC File Offset: 0x0006BFDC
			// (set) Token: 0x06001742 RID: 5954 RVA: 0x0006DE04 File Offset: 0x0006C004
			public unsafe bool _hasNext_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__hasNext_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__hasNext_5__3)) = value;
				}
			}

			// Token: 0x17000717 RID: 1815
			// (get) Token: 0x06001743 RID: 5955 RVA: 0x0006DE28 File Offset: 0x0006C028
			// (set) Token: 0x06001744 RID: 5956 RVA: 0x0006DE5C File Offset: 0x0006C05C
			public unsafe ITreeViewItem _currentItem_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentItem_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITreeViewItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalTreeView._GetAllItems_d__64.NativeFieldInfoPtr__currentItem_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000FCD RID: 4045
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000FCE RID: 4046
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ITreeViewItem_0;

			// Token: 0x04000FCF RID: 4047
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x04000FD0 RID: 4048
			private static readonly IntPtr NativeFieldInfoPtr_rootItems;

			// Token: 0x04000FD1 RID: 4049
			private static readonly IntPtr NativeFieldInfoPtr___3__rootItems;

			// Token: 0x04000FD2 RID: 4050
			private static readonly IntPtr NativeFieldInfoPtr__iteratorStack_5__1;

			// Token: 0x04000FD3 RID: 4051
			private static readonly IntPtr NativeFieldInfoPtr__currentIterator_5__2;

			// Token: 0x04000FD4 RID: 4052
			private static readonly IntPtr NativeFieldInfoPtr__hasNext_5__3;

			// Token: 0x04000FD5 RID: 4053
			private static readonly IntPtr NativeFieldInfoPtr__currentItem_5__4;

			// Token: 0x04000FD6 RID: 4054
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000FD7 RID: 4055
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000FD8 RID: 4056
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000FD9 RID: 4057
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_UnityEngine_UIElements_ITreeViewItem__get_Current_Private_Virtual_Final_New_get_ITreeViewItem_0;

			// Token: 0x04000FDA RID: 4058
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000FDB RID: 4059
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000FDC RID: 4060
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_UnityEngine_UIElements_ITreeViewItem__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ITreeViewItem_0;

			// Token: 0x04000FDD RID: 4061
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020001A7 RID: 423
		public sealed class <GetAllItems>d__64
		{
		}
	}
}
