using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000112 RID: 274
	public class CollectionVirtualizationController : Object
	{
		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00042424 File Offset: 0x00040624
		// (set) Token: 0x06000D2C RID: 3372 RVA: 0x00042480 File Offset: 0x00040680
		public unsafe virtual int firstVisibleIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_get_firstVisibleIndex_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_set_firstVisibleIndex_Protected_Abstract_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x000424E0 File Offset: 0x000406E0
		public unsafe virtual int visibleItemCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_get_visibleItemCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x0004253C File Offset: 0x0004073C
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CollectionVirtualizationController(ScrollView scrollView)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scrollView);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CollectionVirtualizationController.NativeMethodInfoPtr__ctor_Protected_Void_ScrollView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000425A0 File Offset: 0x000407A0
		[CallerCount(0)]
		public unsafe virtual void Refresh(bool rebuild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rebuild;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_Refresh_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00042600 File Offset: 0x00040800
		[CallerCount(0)]
		public unsafe virtual void ScrollToItem(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_ScrollToItem_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00042660 File Offset: 0x00040860
		[CallerCount(0)]
		public unsafe virtual void Resize(Vector2 size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_Resize_Public_Abstract_Virtual_New_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x000426C0 File Offset: 0x000408C0
		[CallerCount(0)]
		public unsafe virtual void OnScroll(Vector2 offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_OnScroll_Public_Abstract_Virtual_New_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00042720 File Offset: 0x00040920
		[CallerCount(0)]
		public unsafe virtual int GetIndexFromPosition(Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_GetIndexFromPosition_Public_Abstract_Virtual_New_Int32_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00042790 File Offset: 0x00040990
		[CallerCount(0)]
		public unsafe virtual float GetExpectedItemHeight(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_GetExpectedItemHeight_Public_Abstract_Virtual_New_Single_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00042800 File Offset: 0x00040A00
		[CallerCount(0)]
		public unsafe virtual float GetExpectedContentHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_GetExpectedContentHeight_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0004285C File Offset: 0x00040A5C
		[CallerCount(0)]
		public unsafe virtual void OnFocus(VisualElement leafTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(leafTarget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_OnFocus_Public_Abstract_Virtual_New_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x000428C0 File Offset: 0x00040AC0
		[CallerCount(0)]
		public unsafe virtual void OnBlur(VisualElement willFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(willFocus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_OnBlur_Public_Abstract_Virtual_New_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x00042924 File Offset: 0x00040B24
		[CallerCount(0)]
		public unsafe virtual void UpdateBackground()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_UpdateBackground_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00042974 File Offset: 0x00040B74
		public unsafe virtual IEnumerable<ReusableCollectionItem> activeItems
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_get_activeItems_Public_Abstract_Virtual_New_get_IEnumerable_1_ReusableCollectionItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ReusableCollectionItem>>(intPtr3) : null;
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x000429D8 File Offset: 0x00040BD8
		[CallerCount(0)]
		public unsafe virtual void StartDragItem(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_StartDragItem_Internal_Abstract_Virtual_New_Void_ReusableCollectionItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x00042A3C File Offset: 0x00040C3C
		[CallerCount(0)]
		public unsafe virtual void EndDrag(int dropIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dropIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CollectionVirtualizationController.NativeMethodInfoPtr_EndDrag_Internal_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x00042A9C File Offset: 0x00040C9C
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionVirtualizationController()
		{
			Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "CollectionVirtualizationController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr);
			CollectionVirtualizationController.NativeFieldInfoPtr_m_ScrollView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, "m_ScrollView");
			CollectionVirtualizationController.NativeMethodInfoPtr_get_firstVisibleIndex_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664923);
			CollectionVirtualizationController.NativeMethodInfoPtr_set_firstVisibleIndex_Protected_Abstract_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664924);
			CollectionVirtualizationController.NativeMethodInfoPtr_get_visibleItemCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664925);
			CollectionVirtualizationController.NativeMethodInfoPtr__ctor_Protected_Void_ScrollView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664926);
			CollectionVirtualizationController.NativeMethodInfoPtr_Refresh_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664927);
			CollectionVirtualizationController.NativeMethodInfoPtr_ScrollToItem_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664928);
			CollectionVirtualizationController.NativeMethodInfoPtr_Resize_Public_Abstract_Virtual_New_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664929);
			CollectionVirtualizationController.NativeMethodInfoPtr_OnScroll_Public_Abstract_Virtual_New_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664930);
			CollectionVirtualizationController.NativeMethodInfoPtr_GetIndexFromPosition_Public_Abstract_Virtual_New_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664931);
			CollectionVirtualizationController.NativeMethodInfoPtr_GetExpectedItemHeight_Public_Abstract_Virtual_New_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664932);
			CollectionVirtualizationController.NativeMethodInfoPtr_GetExpectedContentHeight_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664933);
			CollectionVirtualizationController.NativeMethodInfoPtr_OnFocus_Public_Abstract_Virtual_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664934);
			CollectionVirtualizationController.NativeMethodInfoPtr_OnBlur_Public_Abstract_Virtual_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664935);
			CollectionVirtualizationController.NativeMethodInfoPtr_UpdateBackground_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664936);
			CollectionVirtualizationController.NativeMethodInfoPtr_get_activeItems_Public_Abstract_Virtual_New_get_IEnumerable_1_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664937);
			CollectionVirtualizationController.NativeMethodInfoPtr_StartDragItem_Internal_Abstract_Virtual_New_Void_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664938);
			CollectionVirtualizationController.NativeMethodInfoPtr_EndDrag_Internal_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionVirtualizationController>.NativeClassPtr, 100664939);
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x000022B4 File Offset: 0x000004B4
		public CollectionVirtualizationController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00042C34 File Offset: 0x00040E34
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x00042C68 File Offset: 0x00040E68
		public unsafe ScrollView m_ScrollView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CollectionVirtualizationController.NativeFieldInfoPtr_m_ScrollView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScrollView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CollectionVirtualizationController.NativeFieldInfoPtr_m_ScrollView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollView;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_get_firstVisibleIndex_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_set_firstVisibleIndex_Protected_Abstract_Virtual_New_set_Void_Int32_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleItemCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ScrollView_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_ScrollToItem_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Abstract_Virtual_New_Void_Vector2_0;

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_OnScroll_Public_Abstract_Virtual_New_Void_Vector2_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexFromPosition_Public_Abstract_Virtual_New_Int32_Vector2_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedItemHeight_Public_Abstract_Virtual_New_Single_Int32_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedContentHeight_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeMethodInfoPtr_OnFocus_Public_Abstract_Virtual_New_Void_VisualElement_0;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeMethodInfoPtr_OnBlur_Public_Abstract_Virtual_New_Void_VisualElement_0;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBackground_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr_get_activeItems_Public_Abstract_Virtual_New_get_IEnumerable_1_ReusableCollectionItem_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr_StartDragItem_Internal_Abstract_Virtual_New_Void_ReusableCollectionItem_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_EndDrag_Internal_Abstract_Virtual_New_Void_Int32_0;
	}
}
