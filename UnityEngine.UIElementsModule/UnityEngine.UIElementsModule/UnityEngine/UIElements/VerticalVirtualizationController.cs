using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Pool;

namespace UnityEngine.UIElements
{
	// Token: 0x0200011A RID: 282
	public class VerticalVirtualizationController<T> : CollectionVirtualizationController where T : ReusableCollectionItem, new()
	{
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x000460B8 File Offset: 0x000442B8
		public unsafe override IEnumerable<ReusableCollectionItem> activeItems
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636841, XrefRangeEnd = 636844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_activeItems_Public_Virtual_get_IEnumerable_1_ReusableCollectionItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ReusableCollectionItem>>(intPtr3) : null;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x0004611C File Offset: 0x0004431C
		public unsafe int itemsCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636844, XrefRangeEnd = 636848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_itemsCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0004616C File Offset: 0x0004436C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636848, XrefRangeEnd = 636859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool VisibleItemPredicate(T i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = i;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref i;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_VisibleItemPredicate_Protected_Virtual_New_Boolean_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0004621C File Offset: 0x0004441C
		public unsafe T firstVisibleItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_firstVisibleItem_Internal_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0004626C File Offset: 0x0004446C
		public unsafe T lastVisibleItem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_lastVisibleItem_Internal_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x000462BC File Offset: 0x000444BC
		public unsafe override int visibleItemCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_visibleItemCount_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00046318 File Offset: 0x00044518
		public unsafe SerializedVirtualizationData serializedData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_serializedData_Protected_get_SerializedVirtualizationData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializedVirtualizationData>(intPtr3) : null;
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00046370 File Offset: 0x00044570
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x000463CC File Offset: 0x000445CC
		public unsafe override int firstVisibleIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_firstVisibleIndex_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_set_firstVisibleIndex_Protected_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x0004642C File Offset: 0x0004462C
		public unsafe float lastHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_lastHeight_Protected_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0004647C File Offset: 0x0004467C
		public unsafe virtual bool alwaysRebindOnRefresh
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_alwaysRebindOnRefresh_Protected_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x000464D8 File Offset: 0x000446D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636859, XrefRangeEnd = 636904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VerticalVirtualizationController(BaseVerticalCollectionView collectionView)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collectionView);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr__ctor_Protected_Void_BaseVerticalCollectionView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0004653C File Offset: 0x0004473C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636904, XrefRangeEnd = 636921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Refresh(bool rebuild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rebuild;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_Refresh_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0004659C File Offset: 0x0004479C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636921, XrefRangeEnd = 636942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(T recycledItem, int newIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = recycledItem;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref recycledItem;
				}
				ptr2 = intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_Setup_Protected_Void_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x00046648 File Offset: 0x00044848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636942, XrefRangeEnd = 636950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFocus(VisualElement leafTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(leafTarget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_OnFocus_Public_Virtual_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000466AC File Offset: 0x000448AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636950, XrefRangeEnd = 636951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnBlur(VisualElement willFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(willFocus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_OnBlur_Public_Virtual_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x00046710 File Offset: 0x00044910
		[CallerCount(0)]
		public unsafe void HandleFocus(ReusableCollectionItem recycledItem, int previousIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recycledItem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref previousIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_HandleFocus_Private_Void_ReusableCollectionItem_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0004677C File Offset: 0x0004497C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636951, XrefRangeEnd = 636998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBackground()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_UpdateBackground_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x000467CC File Offset: 0x000449CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636998, XrefRangeEnd = 637011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartDragItem(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_StartDragItem_Internal_Virtual_Void_ReusableCollectionItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x00046830 File Offset: 0x00044A30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637011, XrefRangeEnd = 637028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EndDrag(int dropIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dropIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_EndDrag_Internal_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00046890 File Offset: 0x00044A90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637028, XrefRangeEnd = 637032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeItemIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scrollViewIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_GetOrMakeItemAtIndex_Internal_Virtual_New_T_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x00046910 File Offset: 0x00044B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637032, XrefRangeEnd = 637033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ReleaseItem(int activeItemsIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeItemsIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VerticalVirtualizationController<T>.NativeMethodInfoPtr_ReleaseItem_Internal_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x00046970 File Offset: 0x00044B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 637033, XrefRangeEnd = 637035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetDraggedIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.NativeMethodInfoPtr_GetDraggedIndex_Protected_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x000469C0 File Offset: 0x00044BC0
		// Note: this type is marked as 'beforefieldinit'.
		static VerticalVirtualizationController()
		{
			Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "VerticalVirtualizationController`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr);
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_Pool");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_CollectionView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_CollectionView");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_ActiveItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_ActiveItems");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_DraggedItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_DraggedItem");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_LastFocusedElementIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_LastFocusedElementIndex");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_LastFocusedElementTreeChildIndexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_LastFocusedElementTreeChildIndexes");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_VisibleItemPredicateDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_VisibleItemPredicateDelegate");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollInsertionList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_ScrollInsertionList");
			VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_EmptyRows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "m_EmptyRows");
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_activeItems_Public_Virtual_get_IEnumerable_1_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665025);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_itemsCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665026);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_VisibleItemPredicate_Protected_Virtual_New_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665027);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_firstVisibleItem_Internal_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665028);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_lastVisibleItem_Internal_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665029);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_visibleItemCount_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665030);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_serializedData_Protected_get_SerializedVirtualizationData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665031);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_firstVisibleIndex_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665032);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_set_firstVisibleIndex_Protected_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665033);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_lastHeight_Protected_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665034);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_get_alwaysRebindOnRefresh_Protected_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665035);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr__ctor_Protected_Void_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665036);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_Refresh_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665037);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_Setup_Protected_Void_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665038);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_OnFocus_Public_Virtual_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665039);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_OnBlur_Public_Virtual_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665040);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_HandleFocus_Private_Void_ReusableCollectionItem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665041);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_UpdateBackground_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665042);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_StartDragItem_Internal_Virtual_Void_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665043);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_EndDrag_Internal_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665044);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_GetOrMakeItemAtIndex_Internal_Virtual_New_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665045);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_ReleaseItem_Internal_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665046);
			VerticalVirtualizationController<T>.NativeMethodInfoPtr_GetDraggedIndex_Protected_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, 100665047);
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00046CAB File Offset: 0x00044EAB
		public VerticalVirtualizationController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00046CB4 File Offset: 0x00044EB4
		// (set) Token: 0x06000DFB RID: 3579 RVA: 0x00046CE8 File Offset: 0x00044EE8
		public unsafe ObjectPool<T> m_Pool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_Pool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_Pool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000DFC RID: 3580 RVA: 0x00046D10 File Offset: 0x00044F10
		// (set) Token: 0x06000DFD RID: 3581 RVA: 0x00046D44 File Offset: 0x00044F44
		public unsafe BaseVerticalCollectionView m_CollectionView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_CollectionView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVerticalCollectionView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_CollectionView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000DFE RID: 3582 RVA: 0x00046D6C File Offset: 0x00044F6C
		// (set) Token: 0x06000DFF RID: 3583 RVA: 0x00046DA0 File Offset: 0x00044FA0
		public unsafe List<T> m_ActiveItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_ActiveItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_ActiveItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000E00 RID: 3584 RVA: 0x00046DC8 File Offset: 0x00044FC8
		// (set) Token: 0x06000E01 RID: 3585 RVA: 0x00046DF4 File Offset: 0x00044FF4
		public unsafe T m_DraggedItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_DraggedItem);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_DraggedItem);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00046EB0 File Offset: 0x000450B0
		// (set) Token: 0x06000E03 RID: 3587 RVA: 0x00046ED8 File Offset: 0x000450D8
		public unsafe int m_LastFocusedElementIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_LastFocusedElementIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_LastFocusedElementIndex)) = value;
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00046EFC File Offset: 0x000450FC
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x00046F30 File Offset: 0x00045130
		public unsafe List<int> m_LastFocusedElementTreeChildIndexes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_LastFocusedElementTreeChildIndexes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_LastFocusedElementTreeChildIndexes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x00046F58 File Offset: 0x00045158
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00046F8C File Offset: 0x0004518C
		public unsafe Func<T, bool> m_VisibleItemPredicateDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_VisibleItemPredicateDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_VisibleItemPredicateDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x00046FB4 File Offset: 0x000451B4
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x00046FE8 File Offset: 0x000451E8
		public unsafe List<T> m_ScrollInsertionList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollInsertionList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollInsertionList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00047010 File Offset: 0x00045210
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x00047044 File Offset: 0x00045244
		public unsafe VisualElement m_EmptyRows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_EmptyRows);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VerticalVirtualizationController<T>.NativeFieldInfoPtr_m_EmptyRows), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeFieldInfoPtr_m_CollectionView;

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveItems;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeFieldInfoPtr_m_DraggedItem;

		// Token: 0x04000A13 RID: 2579
		private static readonly IntPtr NativeFieldInfoPtr_m_LastFocusedElementIndex;

		// Token: 0x04000A14 RID: 2580
		private static readonly IntPtr NativeFieldInfoPtr_m_LastFocusedElementTreeChildIndexes;

		// Token: 0x04000A15 RID: 2581
		private static readonly IntPtr NativeFieldInfoPtr_m_VisibleItemPredicateDelegate;

		// Token: 0x04000A16 RID: 2582
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollInsertionList;

		// Token: 0x04000A17 RID: 2583
		private static readonly IntPtr NativeFieldInfoPtr_m_EmptyRows;

		// Token: 0x04000A18 RID: 2584
		private static readonly IntPtr NativeMethodInfoPtr_get_activeItems_Public_Virtual_get_IEnumerable_1_ReusableCollectionItem_0;

		// Token: 0x04000A19 RID: 2585
		private static readonly IntPtr NativeMethodInfoPtr_get_itemsCount_Internal_get_Int32_0;

		// Token: 0x04000A1A RID: 2586
		private static readonly IntPtr NativeMethodInfoPtr_VisibleItemPredicate_Protected_Virtual_New_Boolean_T_0;

		// Token: 0x04000A1B RID: 2587
		private static readonly IntPtr NativeMethodInfoPtr_get_firstVisibleItem_Internal_get_T_0;

		// Token: 0x04000A1C RID: 2588
		private static readonly IntPtr NativeMethodInfoPtr_get_lastVisibleItem_Internal_get_T_0;

		// Token: 0x04000A1D RID: 2589
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleItemCount_Public_Virtual_get_Int32_0;

		// Token: 0x04000A1E RID: 2590
		private static readonly IntPtr NativeMethodInfoPtr_get_serializedData_Protected_get_SerializedVirtualizationData_0;

		// Token: 0x04000A1F RID: 2591
		private static readonly IntPtr NativeMethodInfoPtr_get_firstVisibleIndex_Public_Virtual_get_Int32_0;

		// Token: 0x04000A20 RID: 2592
		private static readonly IntPtr NativeMethodInfoPtr_set_firstVisibleIndex_Protected_Virtual_set_Void_Int32_0;

		// Token: 0x04000A21 RID: 2593
		private static readonly IntPtr NativeMethodInfoPtr_get_lastHeight_Protected_get_Single_0;

		// Token: 0x04000A22 RID: 2594
		private static readonly IntPtr NativeMethodInfoPtr_get_alwaysRebindOnRefresh_Protected_Virtual_New_get_Boolean_0;

		// Token: 0x04000A23 RID: 2595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_BaseVerticalCollectionView_0;

		// Token: 0x04000A24 RID: 2596
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000A25 RID: 2597
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Protected_Void_T_Int32_0;

		// Token: 0x04000A26 RID: 2598
		private static readonly IntPtr NativeMethodInfoPtr_OnFocus_Public_Virtual_Void_VisualElement_0;

		// Token: 0x04000A27 RID: 2599
		private static readonly IntPtr NativeMethodInfoPtr_OnBlur_Public_Virtual_Void_VisualElement_0;

		// Token: 0x04000A28 RID: 2600
		private static readonly IntPtr NativeMethodInfoPtr_HandleFocus_Private_Void_ReusableCollectionItem_Int32_0;

		// Token: 0x04000A29 RID: 2601
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBackground_Public_Virtual_Void_0;

		// Token: 0x04000A2A RID: 2602
		private static readonly IntPtr NativeMethodInfoPtr_StartDragItem_Internal_Virtual_Void_ReusableCollectionItem_0;

		// Token: 0x04000A2B RID: 2603
		private static readonly IntPtr NativeMethodInfoPtr_EndDrag_Internal_Virtual_Void_Int32_0;

		// Token: 0x04000A2C RID: 2604
		private static readonly IntPtr NativeMethodInfoPtr_GetOrMakeItemAtIndex_Internal_Virtual_New_T_Int32_Int32_0;

		// Token: 0x04000A2D RID: 2605
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseItem_Internal_Virtual_New_Void_Int32_0;

		// Token: 0x04000A2E RID: 2606
		private static readonly IntPtr NativeMethodInfoPtr_GetDraggedIndex_Protected_Int32_0;

		// Token: 0x0200011B RID: 283
		[ObfuscatedName("UnityEngine.UIElements.VerticalVirtualizationController`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique : Object
		{
			// Token: 0x06000E0C RID: 3596 RVA: 0x0004706C File Offset: 0x0004526C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E0D RID: 3597 RVA: 0x000470B8 File Offset: 0x000452B8
			[CallerCount(0)]
			public unsafe T __ctor_b__30_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeMethodInfoPtr___ctor_b__30_0_Internal_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06000E0E RID: 3598 RVA: 0x00047108 File Offset: 0x00045308
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636833, XrefRangeEnd = 636841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__30_1(T i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = i;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref i;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeMethodInfoPtr___ctor_b__30_1_Internal_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x06000E0F RID: 3599 RVA: 0x000471A0 File Offset: 0x000453A0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique()
			{
				Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VerticalVirtualizationController<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr);
				VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr, "<>9");
				VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr, "<>9__30_0");
				VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr, "<>9__30_1");
				VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr, 100665049);
				VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeMethodInfoPtr___ctor_b__30_0_Internal_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr, 100665050);
				VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeMethodInfoPtr___ctor_b__30_1_Internal_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>.NativeClassPtr, 100665051);
			}

			// Token: 0x06000E10 RID: 3600 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06000E11 RID: 3601 RVA: 0x00047280 File Offset: 0x00045480
			// (set) Token: 0x06000E12 RID: 3602 RVA: 0x000472AB File Offset: 0x000454AB
			public unsafe static VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06000E13 RID: 3603 RVA: 0x000472C0 File Offset: 0x000454C0
			// (set) Token: 0x06000E14 RID: 3604 RVA: 0x000472EB File Offset: 0x000454EB
			public unsafe static Func<T> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00047300 File Offset: 0x00045500
			// (set) Token: 0x06000E16 RID: 3606 RVA: 0x0004732B File Offset: 0x0004552B
			public unsafe static Action<T> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(VerticalVirtualizationController<T>.ObjectCompilerGeneratedNPrivateSealed1TFuAc1T1TUnique.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A2F RID: 2607
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000A30 RID: 2608
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x04000A31 RID: 2609
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x04000A32 RID: 2610
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000A33 RID: 2611
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__30_0_Internal_T_0;

			// Token: 0x04000A34 RID: 2612
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__30_1_Internal_Void_T_0;
		}
	}
}
