using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A9 RID: 425
	public class BaseReorderableDragAndDropController : Object
	{
		// Token: 0x0600174A RID: 5962 RVA: 0x0006E004 File Offset: 0x0006C204
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<int> GetSortedSelectedIds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseReorderableDragAndDropController.NativeMethodInfoPtr_GetSortedSelectedIds_Public_Virtual_Final_New_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
		}

		// Token: 0x0600174B RID: 5963 RVA: 0x0006E05C File Offset: 0x0006C25C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 647438, RefRangeEnd = 647440, XrefRangeStart = 647428, XrefRangeEnd = 647438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseReorderableDragAndDropController(BaseVerticalCollectionView view)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(view);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseReorderableDragAndDropController.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x0600174C RID: 5964 RVA: 0x0006E0C0 File Offset: 0x0006C2C0
		// (set) Token: 0x0600174D RID: 5965 RVA: 0x0006E11C File Offset: 0x0006C31C
		public unsafe virtual bool enableReordering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_get_enableReordering_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_set_enableReordering_Public_Virtual_New_set_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x0006E17C File Offset: 0x0006C37C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 647440, RefRangeEnd = 647474, XrefRangeStart = 647440, XrefRangeEnd = 647440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CanStartDrag(IEnumerable<int> itemIndices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(itemIndices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_CanStartDrag_Public_Virtual_New_Boolean_IEnumerable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x0006E1F0 File Offset: 0x0006C3F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 647525, RefRangeEnd = 647526, XrefRangeStart = 647474, XrefRangeEnd = 647525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual StartDragArgs SetupDragAndDrop(IEnumerable<int> itemIds, bool skipText = false)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_SetupDragAndDrop_Public_Virtual_New_StartDragArgs_IEnumerable_1_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new StartDragArgs(intPtr);
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0006E270 File Offset: 0x0006C470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 647526, XrefRangeEnd = 647527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int CompareId(int id1, int id2)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_CompareId_Protected_Virtual_New_Int32_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x0006E2F0 File Offset: 0x0006C4F0
		[CallerCount(0)]
		public unsafe virtual DragVisualMode HandleDragAndDrop(IListDragAndDropArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_HandleDragAndDrop_Public_Abstract_Virtual_New_DragVisualMode_IListDragAndDropArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x0006E364 File Offset: 0x0006C564
		[CallerCount(0)]
		public unsafe virtual void OnDrop(IListDragAndDropArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_OnDrop_Public_Abstract_Virtual_New_Void_IListDragAndDropArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0006E3C8 File Offset: 0x0006C5C8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DragCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseReorderableDragAndDropController.NativeMethodInfoPtr_DragCleanup_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0006E418 File Offset: 0x0006C618
		// Note: this type is marked as 'beforefieldinit'.
		static BaseReorderableDragAndDropController()
		{
			Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseReorderableDragAndDropController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr);
			BaseReorderableDragAndDropController.NativeFieldInfoPtr_m_View = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, "m_View");
			BaseReorderableDragAndDropController.NativeFieldInfoPtr_m_SortedSelectedIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, "m_SortedSelectedIds");
			BaseReorderableDragAndDropController.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, "<enableReordering>k__BackingField");
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_GetSortedSelectedIds_Public_Virtual_Final_New_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665923);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665924);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_get_enableReordering_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665925);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_set_enableReordering_Public_Virtual_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665926);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_CanStartDrag_Public_Virtual_New_Boolean_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665927);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_SetupDragAndDrop_Public_Virtual_New_StartDragArgs_IEnumerable_1_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665928);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_CompareId_Protected_Virtual_New_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665929);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_HandleDragAndDrop_Public_Abstract_Virtual_New_DragVisualMode_IListDragAndDropArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665930);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_OnDrop_Public_Abstract_Virtual_New_Void_IListDragAndDropArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665931);
			BaseReorderableDragAndDropController.NativeMethodInfoPtr_DragCleanup_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseReorderableDragAndDropController>.NativeClassPtr, 100665932);
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000022B4 File Offset: 0x000004B4
		public BaseReorderableDragAndDropController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x0006E54C File Offset: 0x0006C74C
		// (set) Token: 0x06001757 RID: 5975 RVA: 0x0006E580 File Offset: 0x0006C780
		public unsafe BaseVerticalCollectionView m_View
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseReorderableDragAndDropController.NativeFieldInfoPtr_m_View);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVerticalCollectionView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseReorderableDragAndDropController.NativeFieldInfoPtr_m_View), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001758 RID: 5976 RVA: 0x0006E5A8 File Offset: 0x0006C7A8
		// (set) Token: 0x06001759 RID: 5977 RVA: 0x0006E5DC File Offset: 0x0006C7DC
		public unsafe List<int> m_SortedSelectedIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseReorderableDragAndDropController.NativeFieldInfoPtr_m_SortedSelectedIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseReorderableDragAndDropController.NativeFieldInfoPtr_m_SortedSelectedIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x0006E604 File Offset: 0x0006C804
		// (set) Token: 0x0600175B RID: 5979 RVA: 0x0006E62C File Offset: 0x0006C82C
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseReorderableDragAndDropController.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseReorderableDragAndDropController.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000FE1 RID: 4065
		private static readonly IntPtr NativeFieldInfoPtr_m_View;

		// Token: 0x04000FE2 RID: 4066
		private static readonly IntPtr NativeFieldInfoPtr_m_SortedSelectedIds;

		// Token: 0x04000FE3 RID: 4067
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000FE4 RID: 4068
		private static readonly IntPtr NativeMethodInfoPtr_GetSortedSelectedIds_Public_Virtual_Final_New_IEnumerable_1_Int32_0;

		// Token: 0x04000FE5 RID: 4069
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0;

		// Token: 0x04000FE6 RID: 4070
		private static readonly IntPtr NativeMethodInfoPtr_get_enableReordering_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000FE7 RID: 4071
		private static readonly IntPtr NativeMethodInfoPtr_set_enableReordering_Public_Virtual_New_set_Void_Boolean_0;

		// Token: 0x04000FE8 RID: 4072
		private static readonly IntPtr NativeMethodInfoPtr_CanStartDrag_Public_Virtual_New_Boolean_IEnumerable_1_Int32_0;

		// Token: 0x04000FE9 RID: 4073
		private static readonly IntPtr NativeMethodInfoPtr_SetupDragAndDrop_Public_Virtual_New_StartDragArgs_IEnumerable_1_Int32_Boolean_0;

		// Token: 0x04000FEA RID: 4074
		private static readonly IntPtr NativeMethodInfoPtr_CompareId_Protected_Virtual_New_Int32_Int32_Int32_0;

		// Token: 0x04000FEB RID: 4075
		private static readonly IntPtr NativeMethodInfoPtr_HandleDragAndDrop_Public_Abstract_Virtual_New_DragVisualMode_IListDragAndDropArgs_0;

		// Token: 0x04000FEC RID: 4076
		private static readonly IntPtr NativeMethodInfoPtr_OnDrop_Public_Abstract_Virtual_New_Void_IListDragAndDropArgs_0;

		// Token: 0x04000FED RID: 4077
		private static readonly IntPtr NativeMethodInfoPtr_DragCleanup_Public_Virtual_New_Void_0;
	}
}
