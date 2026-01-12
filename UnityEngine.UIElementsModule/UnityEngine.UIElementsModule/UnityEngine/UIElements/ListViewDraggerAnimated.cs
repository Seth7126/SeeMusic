using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001BC RID: 444
	public class ListViewDraggerAnimated : ListViewDragger
	{
		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x0600182C RID: 6188 RVA: 0x000725E8 File Offset: 0x000707E8
		// (set) Token: 0x0600182D RID: 6189 RVA: 0x00072638 File Offset: 0x00070838
		public unsafe bool isDragging
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerAnimated.NativeMethodInfoPtr_get_isDragging_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerAnimated.NativeMethodInfoPtr_set_isDragging_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x0007268C File Offset: 0x0007088C
		public unsafe ReusableCollectionItem draggedItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerAnimated.NativeMethodInfoPtr_get_draggedItem_Public_get_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr3) : null;
			}
		}

		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x000726E4 File Offset: 0x000708E4
		public unsafe override bool supportsDragEvents
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDraggerAnimated.NativeMethodInfoPtr_get_supportsDragEvents_Protected_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x00072740 File Offset: 0x00070940
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647955, RefRangeEnd = 647957, XrefRangeStart = 647955, XrefRangeEnd = 647957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListViewDraggerAnimated(BaseVerticalCollectionView listView)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listView);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerAnimated.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x000727A4 File Offset: 0x000709A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648433, XrefRangeEnd = 648496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override StartDragArgs StartDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDraggerAnimated.NativeMethodInfoPtr_StartDrag_FamOrAssem_Virtual_StartDragArgs_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StartDragArgs(intPtr);
			}
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x0007280C File Offset: 0x00070A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648496, XrefRangeEnd = 648568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateDrag(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDraggerAnimated.NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Virtual_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0007286C File Offset: 0x00070A6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 648602, RefRangeEnd = 648606, XrefRangeStart = 648568, XrefRangeEnd = 648602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Animate(ReusableCollectionItem element, float paddingTop)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paddingTop;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewDraggerAnimated.NativeMethodInfoPtr_Animate_Private_Void_ReusableCollectionItem_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x000728D8 File Offset: 0x00070AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648606, XrefRangeEnd = 648642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDrop(Vector3 pointerPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDraggerAnimated.NativeMethodInfoPtr_OnDrop_FamOrAssem_Virtual_Void_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x00072938 File Offset: 0x00070B38
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ClearDragAndDropUI(bool dragCancelled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragCancelled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDraggerAnimated.NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x00072998 File Offset: 0x00070B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 648642, XrefRangeEnd = 648643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool TryGetDragPosition(Vector2 pointerPosition, ref ListViewDragger.DragPosition dragPosition)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewDraggerAnimated.NativeMethodInfoPtr_TryGetDragPosition_Protected_Virtual_Boolean_Vector2_byref_DragPosition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x00072A20 File Offset: 0x00070C20
		// Note: this type is marked as 'beforefieldinit'.
		static ListViewDraggerAnimated()
		{
			Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ListViewDraggerAnimated");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr);
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_DragStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_DragStartIndex");
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_CurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_CurrentIndex");
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_SelectionHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_SelectionHeight");
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_LocalOffsetOnStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_LocalOffsetOnStart");
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_CurrentPointerPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_CurrentPointerPosition");
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_Item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_Item");
			ListViewDraggerAnimated.NativeFieldInfoPtr_m_OffsetItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "m_OffsetItem");
			ListViewDraggerAnimated.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, "<isDragging>k__BackingField");
			ListViewDraggerAnimated.NativeMethodInfoPtr_get_isDragging_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666035);
			ListViewDraggerAnimated.NativeMethodInfoPtr_set_isDragging_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666036);
			ListViewDraggerAnimated.NativeMethodInfoPtr_get_draggedItem_Public_get_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666037);
			ListViewDraggerAnimated.NativeMethodInfoPtr_get_supportsDragEvents_Protected_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666038);
			ListViewDraggerAnimated.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666039);
			ListViewDraggerAnimated.NativeMethodInfoPtr_StartDrag_FamOrAssem_Virtual_StartDragArgs_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666040);
			ListViewDraggerAnimated.NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Virtual_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666041);
			ListViewDraggerAnimated.NativeMethodInfoPtr_Animate_Private_Void_ReusableCollectionItem_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666042);
			ListViewDraggerAnimated.NativeMethodInfoPtr_OnDrop_FamOrAssem_Virtual_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666043);
			ListViewDraggerAnimated.NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666044);
			ListViewDraggerAnimated.NativeMethodInfoPtr_TryGetDragPosition_Protected_Virtual_Boolean_Vector2_byref_DragPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewDraggerAnimated>.NativeClassPtr, 100666045);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x00072BCC File Offset: 0x00070DCC
		public ListViewDraggerAnimated(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06001839 RID: 6201 RVA: 0x00072BD8 File Offset: 0x00070DD8
		// (set) Token: 0x0600183A RID: 6202 RVA: 0x00072C00 File Offset: 0x00070E00
		public unsafe int m_DragStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_DragStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_DragStartIndex)) = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x0600183B RID: 6203 RVA: 0x00072C24 File Offset: 0x00070E24
		// (set) Token: 0x0600183C RID: 6204 RVA: 0x00072C4C File Offset: 0x00070E4C
		public unsafe int m_CurrentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_CurrentIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_CurrentIndex)) = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x0600183D RID: 6205 RVA: 0x00072C70 File Offset: 0x00070E70
		// (set) Token: 0x0600183E RID: 6206 RVA: 0x00072C98 File Offset: 0x00070E98
		public unsafe float m_SelectionHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_SelectionHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_SelectionHeight)) = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600183F RID: 6207 RVA: 0x00072CBC File Offset: 0x00070EBC
		// (set) Token: 0x06001840 RID: 6208 RVA: 0x00072CE4 File Offset: 0x00070EE4
		public unsafe float m_LocalOffsetOnStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_LocalOffsetOnStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_LocalOffsetOnStart)) = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06001841 RID: 6209 RVA: 0x00072D08 File Offset: 0x00070F08
		// (set) Token: 0x06001842 RID: 6210 RVA: 0x00072D30 File Offset: 0x00070F30
		public unsafe Vector3 m_CurrentPointerPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_CurrentPointerPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_CurrentPointerPosition)) = value;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06001843 RID: 6211 RVA: 0x00072D54 File Offset: 0x00070F54
		// (set) Token: 0x06001844 RID: 6212 RVA: 0x00072D88 File Offset: 0x00070F88
		public unsafe ReusableCollectionItem m_Item
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_Item);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_Item), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x00072DB0 File Offset: 0x00070FB0
		// (set) Token: 0x06001846 RID: 6214 RVA: 0x00072DE4 File Offset: 0x00070FE4
		public unsafe ReusableCollectionItem m_OffsetItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_OffsetItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReusableCollectionItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_m_OffsetItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06001847 RID: 6215 RVA: 0x00072E0C File Offset: 0x0007100C
		// (set) Token: 0x06001848 RID: 6216 RVA: 0x00072E34 File Offset: 0x00071034
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewDraggerAnimated.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04001082 RID: 4226
		private static readonly IntPtr NativeFieldInfoPtr_m_DragStartIndex;

		// Token: 0x04001083 RID: 4227
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentIndex;

		// Token: 0x04001084 RID: 4228
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectionHeight;

		// Token: 0x04001085 RID: 4229
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalOffsetOnStart;

		// Token: 0x04001086 RID: 4230
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentPointerPosition;

		// Token: 0x04001087 RID: 4231
		private static readonly IntPtr NativeFieldInfoPtr_m_Item;

		// Token: 0x04001088 RID: 4232
		private static readonly IntPtr NativeFieldInfoPtr_m_OffsetItem;

		// Token: 0x04001089 RID: 4233
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400108A RID: 4234
		private static readonly IntPtr NativeMethodInfoPtr_get_isDragging_Public_get_Boolean_0;

		// Token: 0x0400108B RID: 4235
		private static readonly IntPtr NativeMethodInfoPtr_set_isDragging_Private_set_Void_Boolean_0;

		// Token: 0x0400108C RID: 4236
		private static readonly IntPtr NativeMethodInfoPtr_get_draggedItem_Public_get_ReusableCollectionItem_0;

		// Token: 0x0400108D RID: 4237
		private static readonly IntPtr NativeMethodInfoPtr_get_supportsDragEvents_Protected_Virtual_get_Boolean_0;

		// Token: 0x0400108E RID: 4238
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0;

		// Token: 0x0400108F RID: 4239
		private static readonly IntPtr NativeMethodInfoPtr_StartDrag_FamOrAssem_Virtual_StartDragArgs_Vector3_0;

		// Token: 0x04001090 RID: 4240
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDrag_FamOrAssem_Virtual_Void_Vector3_0;

		// Token: 0x04001091 RID: 4241
		private static readonly IntPtr NativeMethodInfoPtr_Animate_Private_Void_ReusableCollectionItem_Single_0;

		// Token: 0x04001092 RID: 4242
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_FamOrAssem_Virtual_Void_Vector3_0;

		// Token: 0x04001093 RID: 4243
		private static readonly IntPtr NativeMethodInfoPtr_ClearDragAndDropUI_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04001094 RID: 4244
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDragPosition_Protected_Virtual_Boolean_Vector2_byref_DragPosition_0;
	}
}
