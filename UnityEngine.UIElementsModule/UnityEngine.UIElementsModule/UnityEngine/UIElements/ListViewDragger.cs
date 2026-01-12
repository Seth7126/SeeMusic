using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001B9 RID: 441
	public class ListViewDragger : DragEventsProcessor
	{
		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060017F1 RID: 6129 RVA: 0x000712C0 File Offset: 0x0006F4C0
		public unsafe BaseVerticalCollectionView targetView
		{
			[CallerCount(65)]
			[CachedScanResults(RefRangeStart = 647867, RefRangeEnd = 647932, XrefRangeStart = 647866, XrefRangeEnd = 647867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_get_targetView_Protected_get_BaseVerticalCollectionView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseVerticalCollectionView>(intPtr3) : null;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x00071318 File Offset: 0x0006F518
		public unsafe ScrollView targetScrollView
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647932, XrefRangeEnd = 647933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_get_targetScrollView_Protected_get_ScrollView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr3) : null;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060017F3 RID: 6131 RVA: 0x00071370 File Offset: 0x0006F570
		// (set) Token: 0x060017F4 RID: 6132 RVA: 0x000713C8 File Offset: 0x0006F5C8
		public unsafe ICollectionDragAndDropController dragAndDropController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_get_dragAndDropController_Public_get_ICollectionDragAndDropController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollectionDragAndDropController>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_set_dragAndDropController_Public_set_Void_ICollectionDragAndDropController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x00071424 File Offset: 0x0006F624
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647955, RefRangeEnd = 647957, XrefRangeStart = 647933, XrefRangeEnd = 647955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListViewDragger(BaseVerticalCollectionView listView)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listView);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017F6 RID: 6134 RVA: 0x00071488 File Offset: 0x0006F688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647957, XrefRangeEnd = 647971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanStartDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDragger.NativeMethodInfoPtr_CanStartDrag_Protected_Virtual_Boolean_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060017F7 RID: 6135 RVA: 0x000714F8 File Offset: 0x0006F6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647971, XrefRangeEnd = 648002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override StartDragArgs StartDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDragger.NativeMethodInfoPtr_StartDrag_FamOrAssem_Virtual_StartDragArgs_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StartDragArgs(intPtr);
			}
		}

		// Token: 0x060017F8 RID: 6136 RVA: 0x00071560 File Offset: 0x0006F760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648002, XrefRangeEnd = 648020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDragger.NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Virtual_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017F9 RID: 6137 RVA: 0x000715C0 File Offset: 0x0006F7C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648020, XrefRangeEnd = 648027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DragVisualMode GetVisualMode(Vector3 pointerPosition, ref ListViewDragger.DragPosition dragPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dragPosition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_GetVisualMode_Private_DragVisualMode_Vector3_byref_DragPosition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x0007163C File Offset: 0x0006F83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648027, XrefRangeEnd = 648037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDrop(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDragger.NativeMethodInfoPtr_OnDrop_FamOrAssem_Virtual_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x0007169C File Offset: 0x0006F89C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648059, RefRangeEnd = 648061, XrefRangeStart = 648037, XrefRangeEnd = 648059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDragAndScroll(Vector2 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_HandleDragAndScroll_Internal_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x000716F0 File Offset: 0x0006F8F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648148, RefRangeEnd = 648149, XrefRangeStart = 648061, XrefRangeEnd = 648148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDragAndDropUI(ListViewDragger.DragPosition dragPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dragPosition));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_ApplyDragAndDropUI_Protected_Void_DragPosition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x00071750 File Offset: 0x0006F950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648149, XrefRangeEnd = 648166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetDragPosition(Vector2 pointerPosition, ref ListViewDragger.DragPosition dragPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dragPosition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDragger.NativeMethodInfoPtr_TryGetDragPosition_Protected_Virtual_New_Boolean_Vector2_byref_DragPosition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060017FE RID: 6142 RVA: 0x000717D8 File Offset: 0x0006F9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648166, XrefRangeEnd = 648171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTreePosition(Vector2 pointerPosition, ref ListViewDragger.DragPosition dragPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dragPosition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_HandleTreePosition_Private_Void_Vector2_byref_DragPosition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017FF RID: 6143 RVA: 0x00071848 File Offset: 0x0006FA48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648230, RefRangeEnd = 648231, XrefRangeStart = 648171, XrefRangeEnd = 648230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSiblingInsertionAtAvailableDepthsAndChangeTargetIfNeeded(ref ListViewDragger.DragPosition dragPosition, Vector2 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(dragPosition);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_HandleSiblingInsertionAtAvailableDepthsAndChangeTargetIfNeeded_Private_Void_byref_DragPosition_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001800 RID: 6144 RVA: 0x000718B8 File Offset: 0x0006FAB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648251, RefRangeEnd = 648252, XrefRangeStart = 648231, XrefRangeEnd = 648251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetPreviousAndNextItemsIgnoringDraggedItems(int insertAtIndex, out int previousItemId, out int nextItemId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref insertAtIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &previousItemId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nextItemId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_GetPreviousAndNextItemsIgnoringDraggedItems_Private_Void_Int32_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001801 RID: 6145 RVA: 0x00071934 File Offset: 0x0006FB34
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648259, RefRangeEnd = 648263, XrefRangeStart = 648252, XrefRangeEnd = 648259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DragAndDropArgs MakeDragAndDropArgs(ListViewDragger.DragPosition dragPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dragPosition));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_MakeDragAndDropArgs_Protected_DragAndDropArgs_DragPosition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DragAndDropArgs(intPtr);
			}
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x0007199C File Offset: 0x0006FB9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648263, XrefRangeEnd = 648269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetHoverBarTopPosition(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_GetHoverBarTopPosition_Private_Single_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x00071A04 File Offset: 0x0006FC04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 648276, RefRangeEnd = 648277, XrefRangeStart = 648269, XrefRangeEnd = 648276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlaceHoverBarAtElement(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_PlaceHoverBarAtElement_Private_Void_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x00071A60 File Offset: 0x0006FC60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 648304, RefRangeEnd = 648306, XrefRangeStart = 648277, XrefRangeEnd = 648304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlaceHoverBarAt(float top, float indentationPadding = -1f, float siblingBottom = -1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref top;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indentationPadding;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref siblingBottom;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_PlaceHoverBarAt_Private_Void_Single_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x00071ADC File Offset: 0x0006FCDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648306, XrefRangeEnd = 648354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ClearDragAndDropUI(bool dragCancelled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragCancelled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDragger.NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x00071B3C File Offset: 0x0006FD3C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648376, RefRangeEnd = 648380, XrefRangeStart = 648354, XrefRangeEnd = 648376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReusableCollectionItem GetRecycledItem(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr_GetRecycledItem_Protected_ReusableCollectionItem_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr3) : null;
			}
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x00071BA4 File Offset: 0x0006FDA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648380, XrefRangeEnd = 648388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _ApplyDragAndDropUI_g__GeometryChangedCallback_26_0(GeometryChangedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.NativeMethodInfoPtr__ApplyDragAndDropUI_g__GeometryChangedCallback_26_0_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x00071C00 File Offset: 0x0006FE00
		// Note: this type is marked as 'beforefieldinit'.
		static ListViewDragger()
		{
			Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ListViewDragger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr);
			ListViewDragger.NativeFieldInfoPtr_m_LastDragPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "m_LastDragPosition");
			ListViewDragger.NativeFieldInfoPtr_m_DragHoverBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "m_DragHoverBar");
			ListViewDragger.NativeFieldInfoPtr_m_DragHoverItemMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "m_DragHoverItemMarker");
			ListViewDragger.NativeFieldInfoPtr_m_DragHoverSiblingMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "m_DragHoverSiblingMarker");
			ListViewDragger.NativeFieldInfoPtr_m_LeftIndentation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "m_LeftIndentation");
			ListViewDragger.NativeFieldInfoPtr_m_SiblingBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "m_SiblingBottom");
			ListViewDragger.NativeFieldInfoPtr_field_Private_ICollectionDragAndDropController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "<dragAndDropController>k__BackingField");
			ListViewDragger.NativeMethodInfoPtr_get_targetView_Protected_get_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666007);
			ListViewDragger.NativeMethodInfoPtr_get_targetScrollView_Protected_get_ScrollView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666008);
			ListViewDragger.NativeMethodInfoPtr_get_dragAndDropController_Public_get_ICollectionDragAndDropController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666009);
			ListViewDragger.NativeMethodInfoPtr_set_dragAndDropController_Public_set_Void_ICollectionDragAndDropController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666010);
			ListViewDragger.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666011);
			ListViewDragger.NativeMethodInfoPtr_CanStartDrag_Protected_Virtual_Boolean_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666012);
			ListViewDragger.NativeMethodInfoPtr_StartDrag_FamOrAssem_Virtual_StartDragArgs_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666013);
			ListViewDragger.NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Virtual_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666014);
			ListViewDragger.NativeMethodInfoPtr_GetVisualMode_Private_DragVisualMode_Vector3_byref_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666015);
			ListViewDragger.NativeMethodInfoPtr_OnDrop_FamOrAssem_Virtual_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666016);
			ListViewDragger.NativeMethodInfoPtr_HandleDragAndScroll_Internal_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666017);
			ListViewDragger.NativeMethodInfoPtr_ApplyDragAndDropUI_Protected_Void_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666018);
			ListViewDragger.NativeMethodInfoPtr_TryGetDragPosition_Protected_Virtual_New_Boolean_Vector2_byref_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666019);
			ListViewDragger.NativeMethodInfoPtr_HandleTreePosition_Private_Void_Vector2_byref_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666020);
			ListViewDragger.NativeMethodInfoPtr_HandleSiblingInsertionAtAvailableDepthsAndChangeTargetIfNeeded_Private_Void_byref_DragPosition_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666021);
			ListViewDragger.NativeMethodInfoPtr_GetPreviousAndNextItemsIgnoringDraggedItems_Private_Void_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666022);
			ListViewDragger.NativeMethodInfoPtr_MakeDragAndDropArgs_Protected_DragAndDropArgs_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666023);
			ListViewDragger.NativeMethodInfoPtr_GetHoverBarTopPosition_Private_Single_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666024);
			ListViewDragger.NativeMethodInfoPtr_PlaceHoverBarAtElement_Private_Void_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666025);
			ListViewDragger.NativeMethodInfoPtr_PlaceHoverBarAt_Private_Void_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666026);
			ListViewDragger.NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666027);
			ListViewDragger.NativeMethodInfoPtr_GetRecycledItem_Protected_ReusableCollectionItem_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666028);
			ListViewDragger.NativeMethodInfoPtr__ApplyDragAndDropUI_g__GeometryChangedCallback_26_0_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, 100666029);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x00071E88 File Offset: 0x00070088
		public ListViewDragger(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x0600180A RID: 6154 RVA: 0x00071E94 File Offset: 0x00070094
		// (set) Token: 0x0600180B RID: 6155 RVA: 0x00071EC6 File Offset: 0x000700C6
		public ListViewDragger.DragPosition m_LastDragPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_LastDragPosition);
				return new ListViewDragger.DragPosition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_LastDragPosition), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600180C RID: 6156 RVA: 0x00071EFC File Offset: 0x000700FC
		// (set) Token: 0x0600180D RID: 6157 RVA: 0x00071F30 File Offset: 0x00070130
		public unsafe VisualElement m_DragHoverBar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_DragHoverBar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_DragHoverBar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600180E RID: 6158 RVA: 0x00071F58 File Offset: 0x00070158
		// (set) Token: 0x0600180F RID: 6159 RVA: 0x00071F8C File Offset: 0x0007018C
		public unsafe VisualElement m_DragHoverItemMarker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_DragHoverItemMarker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_DragHoverItemMarker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001810 RID: 6160 RVA: 0x00071FB4 File Offset: 0x000701B4
		// (set) Token: 0x06001811 RID: 6161 RVA: 0x00071FE8 File Offset: 0x000701E8
		public unsafe VisualElement m_DragHoverSiblingMarker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_DragHoverSiblingMarker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_DragHoverSiblingMarker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001812 RID: 6162 RVA: 0x00072010 File Offset: 0x00070210
		// (set) Token: 0x06001813 RID: 6163 RVA: 0x00072038 File Offset: 0x00070238
		public unsafe float m_LeftIndentation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_LeftIndentation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_LeftIndentation)) = value;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x0007205C File Offset: 0x0007025C
		// (set) Token: 0x06001815 RID: 6165 RVA: 0x00072084 File Offset: 0x00070284
		public unsafe float m_SiblingBottom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_SiblingBottom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_m_SiblingBottom)) = value;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x000720A8 File Offset: 0x000702A8
		// (set) Token: 0x06001817 RID: 6167 RVA: 0x000720DC File Offset: 0x000702DC
		public unsafe ICollectionDragAndDropController field_Private_ICollectionDragAndDropController_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_field_Private_ICollectionDragAndDropController_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollectionDragAndDropController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.NativeFieldInfoPtr_field_Private_ICollectionDragAndDropController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400105A RID: 4186
		private static readonly IntPtr NativeFieldInfoPtr_m_LastDragPosition;

		// Token: 0x0400105B RID: 4187
		private static readonly IntPtr NativeFieldInfoPtr_m_DragHoverBar;

		// Token: 0x0400105C RID: 4188
		private static readonly IntPtr NativeFieldInfoPtr_m_DragHoverItemMarker;

		// Token: 0x0400105D RID: 4189
		private static readonly IntPtr NativeFieldInfoPtr_m_DragHoverSiblingMarker;

		// Token: 0x0400105E RID: 4190
		private static readonly IntPtr NativeFieldInfoPtr_m_LeftIndentation;

		// Token: 0x0400105F RID: 4191
		private static readonly IntPtr NativeFieldInfoPtr_m_SiblingBottom;

		// Token: 0x04001060 RID: 4192
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICollectionDragAndDropController_0;

		// Token: 0x04001061 RID: 4193
		private static readonly IntPtr NativeMethodInfoPtr_get_targetView_Protected_get_BaseVerticalCollectionView_0;

		// Token: 0x04001062 RID: 4194
		private static readonly IntPtr NativeMethodInfoPtr_get_targetScrollView_Protected_get_ScrollView_0;

		// Token: 0x04001063 RID: 4195
		private static readonly IntPtr NativeMethodInfoPtr_get_dragAndDropController_Public_get_ICollectionDragAndDropController_0;

		// Token: 0x04001064 RID: 4196
		private static readonly IntPtr NativeMethodInfoPtr_set_dragAndDropController_Public_set_Void_ICollectionDragAndDropController_0;

		// Token: 0x04001065 RID: 4197
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0;

		// Token: 0x04001066 RID: 4198
		private static readonly IntPtr NativeMethodInfoPtr_CanStartDrag_Protected_Virtual_Boolean_Vector3_0;

		// Token: 0x04001067 RID: 4199
		private static readonly IntPtr NativeMethodInfoPtr_StartDrag_FamOrAssem_Virtual_StartDragArgs_Vector3_0;

		// Token: 0x04001068 RID: 4200
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Virtual_Void_Vector3_0;

		// Token: 0x04001069 RID: 4201
		private static readonly IntPtr NativeMethodInfoPtr_GetVisualMode_Private_DragVisualMode_Vector3_byref_DragPosition_0;

		// Token: 0x0400106A RID: 4202
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_FamOrAssem_Virtual_Void_Vector3_0;

		// Token: 0x0400106B RID: 4203
		private static readonly IntPtr NativeMethodInfoPtr_HandleDragAndScroll_Internal_Void_Vector2_0;

		// Token: 0x0400106C RID: 4204
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDragAndDropUI_Protected_Void_DragPosition_0;

		// Token: 0x0400106D RID: 4205
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDragPosition_Protected_Virtual_New_Boolean_Vector2_byref_DragPosition_0;

		// Token: 0x0400106E RID: 4206
		private static readonly IntPtr NativeMethodInfoPtr_HandleTreePosition_Private_Void_Vector2_byref_DragPosition_0;

		// Token: 0x0400106F RID: 4207
		private static readonly IntPtr NativeMethodInfoPtr_HandleSiblingInsertionAtAvailableDepthsAndChangeTargetIfNeeded_Private_Void_byref_DragPosition_Vector2_0;

		// Token: 0x04001070 RID: 4208
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviousAndNextItemsIgnoringDraggedItems_Private_Void_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04001071 RID: 4209
		private static readonly IntPtr NativeMethodInfoPtr_MakeDragAndDropArgs_Protected_DragAndDropArgs_DragPosition_0;

		// Token: 0x04001072 RID: 4210
		private static readonly IntPtr NativeMethodInfoPtr_GetHoverBarTopPosition_Private_Single_ReusableCollectionItem_0;

		// Token: 0x04001073 RID: 4211
		private static readonly IntPtr NativeMethodInfoPtr_PlaceHoverBarAtElement_Private_Void_ReusableCollectionItem_0;

		// Token: 0x04001074 RID: 4212
		private static readonly IntPtr NativeMethodInfoPtr_PlaceHoverBarAt_Private_Void_Single_Single_Single_0;

		// Token: 0x04001075 RID: 4213
		private static readonly IntPtr NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04001076 RID: 4214
		private static readonly IntPtr NativeMethodInfoPtr_GetRecycledItem_Protected_ReusableCollectionItem_Vector3_0;

		// Token: 0x04001077 RID: 4215
		private static readonly IntPtr NativeMethodInfoPtr__ApplyDragAndDropUI_g__GeometryChangedCallback_26_0_Private_Void_GeometryChangedEvent_0;

		// Token: 0x020001BA RID: 442
		public sealed class DragPosition : ValueType
		{
			// Token: 0x06001818 RID: 6168 RVA: 0x00072104 File Offset: 0x00070304
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647861, XrefRangeEnd = 647862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(ListViewDragger.DragPosition other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.DragPosition.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DragPosition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001819 RID: 6169 RVA: 0x00072178 File Offset: 0x00070378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647862, XrefRangeEnd = 647866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.DragPosition.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600181A RID: 6170 RVA: 0x000721E4 File Offset: 0x000703E4
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDragger.DragPosition.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600181B RID: 6171 RVA: 0x0007223C File Offset: 0x0007043C
			// Note: this type is marked as 'beforefieldinit'.
			static DragPosition()
			{
				Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ListViewDragger>.NativeClassPtr, "DragPosition");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr);
				ListViewDragger.DragPosition.NativeFieldInfoPtr_insertAtIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, "insertAtIndex");
				ListViewDragger.DragPosition.NativeFieldInfoPtr_parentId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, "parentId");
				ListViewDragger.DragPosition.NativeFieldInfoPtr_childIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, "childIndex");
				ListViewDragger.DragPosition.NativeFieldInfoPtr_recycledItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, "recycledItem");
				ListViewDragger.DragPosition.NativeFieldInfoPtr_dropPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, "dropPosition");
				ListViewDragger.DragPosition.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, 100666030);
				ListViewDragger.DragPosition.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, 100666031);
				ListViewDragger.DragPosition.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr, 100666032);
			}

			// Token: 0x0600181C RID: 6172 RVA: 0x0000679C File Offset: 0x0000499C
			public DragPosition(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600181D RID: 6173 RVA: 0x00072307 File Offset: 0x00070507
			public DragPosition()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListViewDragger.DragPosition>.NativeClassPtr))
			{
			}

			// Token: 0x1700075E RID: 1886
			// (get) Token: 0x0600181E RID: 6174 RVA: 0x0007231C File Offset: 0x0007051C
			// (set) Token: 0x0600181F RID: 6175 RVA: 0x00072344 File Offset: 0x00070544
			public unsafe int insertAtIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_insertAtIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_insertAtIndex)) = value;
				}
			}

			// Token: 0x1700075F RID: 1887
			// (get) Token: 0x06001820 RID: 6176 RVA: 0x00072368 File Offset: 0x00070568
			// (set) Token: 0x06001821 RID: 6177 RVA: 0x00072390 File Offset: 0x00070590
			public unsafe int parentId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_parentId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_parentId)) = value;
				}
			}

			// Token: 0x17000760 RID: 1888
			// (get) Token: 0x06001822 RID: 6178 RVA: 0x000723B4 File Offset: 0x000705B4
			// (set) Token: 0x06001823 RID: 6179 RVA: 0x000723DC File Offset: 0x000705DC
			public unsafe int childIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_childIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_childIndex)) = value;
				}
			}

			// Token: 0x17000761 RID: 1889
			// (get) Token: 0x06001824 RID: 6180 RVA: 0x00072400 File Offset: 0x00070600
			// (set) Token: 0x06001825 RID: 6181 RVA: 0x00072434 File Offset: 0x00070634
			public unsafe ReusableCollectionItem recycledItem
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_recycledItem);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_recycledItem), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000762 RID: 1890
			// (get) Token: 0x06001826 RID: 6182 RVA: 0x0007245C File Offset: 0x0007065C
			// (set) Token: 0x06001827 RID: 6183 RVA: 0x00072484 File Offset: 0x00070684
			public unsafe DragAndDropPosition dropPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_dropPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDragger.DragPosition.NativeFieldInfoPtr_dropPosition)) = value;
				}
			}

			// Token: 0x04001078 RID: 4216
			private static readonly IntPtr NativeFieldInfoPtr_insertAtIndex;

			// Token: 0x04001079 RID: 4217
			private static readonly IntPtr NativeFieldInfoPtr_parentId;

			// Token: 0x0400107A RID: 4218
			private static readonly IntPtr NativeFieldInfoPtr_childIndex;

			// Token: 0x0400107B RID: 4219
			private static readonly IntPtr NativeFieldInfoPtr_recycledItem;

			// Token: 0x0400107C RID: 4220
			private static readonly IntPtr NativeFieldInfoPtr_dropPosition;

			// Token: 0x0400107D RID: 4221
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DragPosition_0;

			// Token: 0x0400107E RID: 4222
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x0400107F RID: 4223
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
		}
	}
}
