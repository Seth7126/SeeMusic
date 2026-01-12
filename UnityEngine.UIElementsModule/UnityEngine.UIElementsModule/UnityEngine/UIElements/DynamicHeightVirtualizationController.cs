using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000113 RID: 275
	public class DynamicHeightVirtualizationController<T> : VerticalVirtualizationController<T> where T : ReusableCollectionItem, new()
	{
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00042C90 File Offset: 0x00040E90
		public unsafe float defaultExpectedHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636208, XrefRangeEnd = 636212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_defaultExpectedHeight_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00042CE0 File Offset: 0x00040EE0
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00042D30 File Offset: 0x00040F30
		public unsafe float contentPadding
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_contentPadding_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636212, XrefRangeEnd = 636220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_contentPadding_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00042D84 File Offset: 0x00040F84
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x00042DD4 File Offset: 0x00040FD4
		public unsafe float contentHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_contentHeight_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636220, XrefRangeEnd = 636228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_contentHeight_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00042E28 File Offset: 0x00041028
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00042E78 File Offset: 0x00041078
		public unsafe int anchoredIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_anchoredIndex_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636228, XrefRangeEnd = 636230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_anchoredIndex_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00042ECC File Offset: 0x000410CC
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x00042F1C File Offset: 0x0004111C
		public unsafe float anchorOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_anchorOffset_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636230, XrefRangeEnd = 636232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_anchorOffset_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00042F70 File Offset: 0x00041170
		public unsafe float viewportMaxOffset
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636232, XrefRangeEnd = 636234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_viewportMaxOffset_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00042FC0 File Offset: 0x000411C0
		public unsafe override bool alwaysRebindOnRefresh
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_alwaysRebindOnRefresh_Protected_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0004301C File Offset: 0x0004121C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636234, XrefRangeEnd = 636277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicHeightVirtualizationController(BaseVerticalCollectionView collectionView)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collectionView);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00043080 File Offset: 0x00041280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636277, XrefRangeEnd = 636292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Refresh(bool rebuild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rebuild;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_Refresh_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x000430E0 File Offset: 0x000412E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636292, XrefRangeEnd = 636302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ScrollToItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScrollToItem_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00043140 File Offset: 0x00041340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636302, XrefRangeEnd = 636315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Resize(Vector2 size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_Resize_Public_Virtual_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000431A0 File Offset: 0x000413A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636315, XrefRangeEnd = 636316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnScroll(Vector2 scrollOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scrollOffset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_OnScroll_Public_Virtual_Void_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x00043200 File Offset: 0x00041400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636316, XrefRangeEnd = 636335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnScrollUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_OnScrollUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00043244 File Offset: 0x00041444
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636335, XrefRangeEnd = 636359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CycleItems(int firstIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref firstIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_CycleItems_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x00043298 File Offset: 0x00041498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636359, XrefRangeEnd = 636362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool NeedsFill()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_NeedsFill_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x000432E8 File Offset: 0x000414E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636362, XrefRangeEnd = 636376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Fill()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_Fill_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0004332C File Offset: 0x0004152C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636376, XrefRangeEnd = 636377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateScrollViewContainer(float previousHeight, float newHeight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref previousHeight;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UpdateScrollViewContainer_Private_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00043394 File Offset: 0x00041594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636377, XrefRangeEnd = 636403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyScrollViewUpdate(bool dimensionsOnly = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dimensionsOnly;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ApplyScrollViewUpdate_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x000433E8 File Offset: 0x000415E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636403, XrefRangeEnd = 636404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAnchor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UpdateAnchor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0004342C File Offset: 0x0004162C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636404, XrefRangeEnd = 636410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScheduleFill()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScheduleFill_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00043470 File Offset: 0x00041670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636410, XrefRangeEnd = 636416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScheduleScroll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScheduleScroll_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x000434B4 File Offset: 0x000416B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636416, XrefRangeEnd = 636422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScheduleScrollDirectionReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScheduleScrollDirectionReset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x000434F8 File Offset: 0x000416F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636422, XrefRangeEnd = 636425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetScroll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ResetScroll_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0004353C File Offset: 0x0004173C
		[CallerCount(0)]
		public unsafe override int GetIndexFromPosition(Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetIndexFromPosition_Public_Virtual_Int32_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x000435AC File Offset: 0x000417AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636425, XrefRangeEnd = 636429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetExpectedItemHeight(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetExpectedItemHeight_Public_Virtual_Single_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0004361C File Offset: 0x0004181C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636429, XrefRangeEnd = 636430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetFirstVisibleItem(float offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetFirstVisibleItem_Private_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00043680 File Offset: 0x00041880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636430, XrefRangeEnd = 636433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetExpectedContentHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetExpectedContentHeight_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000436DC File Offset: 0x000418DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636433, XrefRangeEnd = 636438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetContentHeightForIndex(int lastIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lastIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetContentHeightForIndex_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00043740 File Offset: 0x00041940
		[CallerCount(0)]
		public unsafe DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo GetCachedContentHeight(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetCachedContentHeight_Private_ContentHeightCacheInfo_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo(intPtr);
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x000437A0 File Offset: 0x000419A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636438, XrefRangeEnd = 636463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterItemHeight(int index, float height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_RegisterItemHeight_Private_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00043808 File Offset: 0x00041A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636463, XrefRangeEnd = 636485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterItemHeight(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UnregisterItemHeight_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0004385C File Offset: 0x00041A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636485, XrefRangeEnd = 636535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanItemHeightCache()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_CleanItemHeightCache_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x000438A0 File Offset: 0x00041AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636535, XrefRangeEnd = 636540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRecycledItemGeometryChanged(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_OnRecycledItemGeometryChanged_Private_Void_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x000438FC File Offset: 0x00041AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636540, XrefRangeEnd = 636573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateRegisteredHeight(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UpdateRegisteredHeight_Private_Boolean_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00043964 File Offset: 0x00041B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636573, XrefRangeEnd = 636574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetOrMakeItemAtIndex_Internal_Virtual_T_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000439E4 File Offset: 0x00041BE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636574, XrefRangeEnd = 636579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ReleaseItem(int activeItemsIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeItemsIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ReleaseItem_Internal_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00043A44 File Offset: 0x00041C44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636579, XrefRangeEnd = 636584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartDragItem(ReusableCollectionItem item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_StartDragItem_Internal_Virtual_Void_ReusableCollectionItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00043AA8 File Offset: 0x00041CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636584, XrefRangeEnd = 636588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EndDrag(int dropIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dropIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_EndDrag_Internal_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x00043B08 File Offset: 0x00041D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636588, XrefRangeEnd = 636600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HideItem(int activeItemsIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeItemsIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_HideItem_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x00043B5C File Offset: 0x00041D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636600, XrefRangeEnd = 636605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkWaitingForLayout(T item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = item;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_MarkWaitingForLayout_Private_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x00043BF4 File Offset: 0x00041DF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636605, XrefRangeEnd = 636606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsIndexOutOfBounds(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_IsIndexOutOfBounds_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x00043C58 File Offset: 0x00041E58
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicHeightVirtualizationController()
		{
			Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DynamicHeightVirtualizationController`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr);
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_HighestCachedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_HighestCachedIndex");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ItemHeightCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ItemHeightCache");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ContentHeightCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ContentHeightCache");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_WaitingCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_WaitingCache");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ForcedFirstVisibleItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ForcedFirstVisibleItem");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ForcedLastVisibleItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ForcedLastVisibleItem");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_StickToBottom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_StickToBottom");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_LastChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_LastChange");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ScrollDirection");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_DelayedScrollOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_DelayedScrollOffset");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_AccumulatedHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_AccumulatedHeight");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_MinimumItemHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_MinimumItemHeight");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_FillCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_FillCallback");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ScrollCallback");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollResetCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ScrollResetCallback");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_GeometryChangedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_GeometryChangedCallback");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScheduledItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ScheduledItem");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollScheduledItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ScrollScheduledItem");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollResetScheduledItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_ScrollResetScheduledItem");
			DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_IndexOutOfBoundsPredicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "m_IndexOutOfBoundsPredicate");
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_defaultExpectedHeight_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664940);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_contentPadding_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664941);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_contentPadding_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664942);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_contentHeight_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664943);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_contentHeight_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664944);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_anchoredIndex_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664945);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_anchoredIndex_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664946);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_anchorOffset_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664947);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_set_anchorOffset_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664948);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_viewportMaxOffset_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664949);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_get_alwaysRebindOnRefresh_Protected_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664950);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664951);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_Refresh_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664952);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScrollToItem_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664953);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_Resize_Public_Virtual_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664954);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_OnScroll_Public_Virtual_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664955);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_OnScrollUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664956);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_CycleItems_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664957);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_NeedsFill_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664958);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_Fill_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664959);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UpdateScrollViewContainer_Private_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664960);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ApplyScrollViewUpdate_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664961);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UpdateAnchor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664962);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScheduleFill_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664963);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScheduleScroll_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664964);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ScheduleScrollDirectionReset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664965);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ResetScroll_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664966);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetIndexFromPosition_Public_Virtual_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664967);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetExpectedItemHeight_Public_Virtual_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664968);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetFirstVisibleItem_Private_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664969);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetExpectedContentHeight_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664970);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetContentHeightForIndex_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664971);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetCachedContentHeight_Private_ContentHeightCacheInfo_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664972);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_RegisterItemHeight_Private_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664973);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UnregisterItemHeight_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664974);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_CleanItemHeightCache_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664975);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_OnRecycledItemGeometryChanged_Private_Void_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664976);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_UpdateRegisteredHeight_Private_Boolean_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664977);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_GetOrMakeItemAtIndex_Internal_Virtual_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664978);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_ReleaseItem_Internal_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664979);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_StartDragItem_Internal_Virtual_Void_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664980);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_EndDrag_Internal_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664981);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_HideItem_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664982);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_MarkWaitingForLayout_Private_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664983);
			DynamicHeightVirtualizationController<T>.NativeMethodInfoPtr_IsIndexOutOfBounds_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, 100664984);
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x000441D7 File Offset: 0x000423D7
		public DynamicHeightVirtualizationController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x000441E0 File Offset: 0x000423E0
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x00044208 File Offset: 0x00042408
		public unsafe int m_HighestCachedIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_HighestCachedIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_HighestCachedIndex)) = value;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0004422C File Offset: 0x0004242C
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00044260 File Offset: 0x00042460
		public unsafe Dictionary<int, float> m_ItemHeightCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ItemHeightCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ItemHeightCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00044288 File Offset: 0x00042488
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x000442BC File Offset: 0x000424BC
		public unsafe Dictionary<int, DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo> m_ContentHeightCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ContentHeightCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ContentHeightCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x000442E4 File Offset: 0x000424E4
		// (set) Token: 0x06000D76 RID: 3446 RVA: 0x00044318 File Offset: 0x00042518
		public unsafe HashSet<int> m_WaitingCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_WaitingCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_WaitingCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00044340 File Offset: 0x00042540
		// (set) Token: 0x06000D78 RID: 3448 RVA: 0x00044368 File Offset: 0x00042568
		public unsafe int m_ForcedFirstVisibleItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ForcedFirstVisibleItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ForcedFirstVisibleItem)) = value;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x0004438C File Offset: 0x0004258C
		// (set) Token: 0x06000D7A RID: 3450 RVA: 0x000443B4 File Offset: 0x000425B4
		public unsafe int m_ForcedLastVisibleItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ForcedLastVisibleItem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ForcedLastVisibleItem)) = value;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x000443D8 File Offset: 0x000425D8
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x00044400 File Offset: 0x00042600
		public unsafe bool m_StickToBottom
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_StickToBottom);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_StickToBottom)) = value;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00044424 File Offset: 0x00042624
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x0004444C File Offset: 0x0004264C
		public unsafe DynamicHeightVirtualizationController<T>.VirtualizationChange m_LastChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_LastChange);
				return *intPtr;
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_LastChange), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.VirtualizationChange>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x00044480 File Offset: 0x00042680
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x000444A8 File Offset: 0x000426A8
		public unsafe DynamicHeightVirtualizationController<T>.ScrollDirection m_ScrollDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollDirection);
				return *intPtr;
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollDirection), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ScrollDirection>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x000444DC File Offset: 0x000426DC
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x00044504 File Offset: 0x00042704
		public unsafe Vector2 m_DelayedScrollOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_DelayedScrollOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_DelayedScrollOffset)) = value;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00044528 File Offset: 0x00042728
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x00044550 File Offset: 0x00042750
		public unsafe float m_AccumulatedHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_AccumulatedHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_AccumulatedHeight)) = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00044574 File Offset: 0x00042774
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0004459C File Offset: 0x0004279C
		public unsafe float m_MinimumItemHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_MinimumItemHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_MinimumItemHeight)) = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x000445C0 File Offset: 0x000427C0
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x000445F4 File Offset: 0x000427F4
		public unsafe Action m_FillCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_FillCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_FillCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x0004461C File Offset: 0x0004281C
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x00044650 File Offset: 0x00042850
		public unsafe Action m_ScrollCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x00044678 File Offset: 0x00042878
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x000446AC File Offset: 0x000428AC
		public unsafe Action m_ScrollResetCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollResetCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollResetCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x000446D4 File Offset: 0x000428D4
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x00044708 File Offset: 0x00042908
		public unsafe Action<ReusableCollectionItem> m_GeometryChangedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_GeometryChangedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ReusableCollectionItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_GeometryChangedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x00044730 File Offset: 0x00042930
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x00044764 File Offset: 0x00042964
		public unsafe IVisualElementScheduledItem m_ScheduledItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScheduledItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScheduledItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x0004478C File Offset: 0x0004298C
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x000447C0 File Offset: 0x000429C0
		public unsafe IVisualElementScheduledItem m_ScrollScheduledItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollScheduledItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollScheduledItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x000447E8 File Offset: 0x000429E8
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x0004481C File Offset: 0x00042A1C
		public unsafe IVisualElementScheduledItem m_ScrollResetScheduledItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollResetScheduledItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IVisualElementScheduledItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_ScrollResetScheduledItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00044844 File Offset: 0x00042A44
		// (set) Token: 0x06000D96 RID: 3478 RVA: 0x00044878 File Offset: 0x00042A78
		public unsafe Predicate<int> m_IndexOutOfBoundsPredicate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_IndexOutOfBoundsPredicate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.NativeFieldInfoPtr_m_IndexOutOfBoundsPredicate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x00003789 File Offset: 0x00001989
		public IDictionary<int, float> itemHeightCache
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeFieldInfoPtr_m_HighestCachedIndex;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemHeightCache;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeFieldInfoPtr_m_ContentHeightCache;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeFieldInfoPtr_m_WaitingCache;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeFieldInfoPtr_m_ForcedFirstVisibleItem;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeFieldInfoPtr_m_ForcedLastVisibleItem;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeFieldInfoPtr_m_StickToBottom;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeFieldInfoPtr_m_LastChange;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollDirection;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr_m_DelayedScrollOffset;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr_m_AccumulatedHeight;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr_m_MinimumItemHeight;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeFieldInfoPtr_m_FillCallback;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollCallback;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollResetCallback;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeFieldInfoPtr_m_GeometryChangedCallback;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeFieldInfoPtr_m_ScheduledItem;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollScheduledItem;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeFieldInfoPtr_m_ScrollResetScheduledItem;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexOutOfBoundsPredicate;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultExpectedHeight_Private_get_Single_0;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeMethodInfoPtr_get_contentPadding_Private_get_Single_0;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_set_contentPadding_Private_set_Void_Single_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr_get_contentHeight_Private_get_Single_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_set_contentHeight_Private_set_Void_Single_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_get_anchoredIndex_Private_get_Int32_0;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeMethodInfoPtr_set_anchoredIndex_Private_set_Void_Int32_0;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeMethodInfoPtr_get_anchorOffset_Private_get_Single_0;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeMethodInfoPtr_set_anchorOffset_Private_set_Void_Single_0;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeMethodInfoPtr_get_viewportMaxOffset_Private_get_Single_0;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeMethodInfoPtr_get_alwaysRebindOnRefresh_Protected_Virtual_get_Boolean_0;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseVerticalCollectionView_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Virtual_Void_Boolean_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_ScrollToItem_Public_Virtual_Void_Int32_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Virtual_Void_Vector2_0;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeMethodInfoPtr_OnScroll_Public_Virtual_Void_Vector2_0;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeMethodInfoPtr_OnScrollUpdate_Private_Void_0;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeMethodInfoPtr_CycleItems_Private_Void_Int32_0;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr_NeedsFill_Private_Boolean_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr_Fill_Private_Void_0;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr_UpdateScrollViewContainer_Private_Void_Single_Single_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr_ApplyScrollViewUpdate_Private_Void_Boolean_0;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAnchor_Private_Void_0;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleFill_Private_Void_0;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleScroll_Private_Void_0;

		// Token: 0x040009BE RID: 2494
		private static readonly IntPtr NativeMethodInfoPtr_ScheduleScrollDirectionReset_Private_Void_0;

		// Token: 0x040009BF RID: 2495
		private static readonly IntPtr NativeMethodInfoPtr_ResetScroll_Private_Void_0;

		// Token: 0x040009C0 RID: 2496
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexFromPosition_Public_Virtual_Int32_Vector2_0;

		// Token: 0x040009C1 RID: 2497
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedItemHeight_Public_Virtual_Single_Int32_0;

		// Token: 0x040009C2 RID: 2498
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstVisibleItem_Private_Int32_Single_0;

		// Token: 0x040009C3 RID: 2499
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedContentHeight_Public_Virtual_Single_0;

		// Token: 0x040009C4 RID: 2500
		private static readonly IntPtr NativeMethodInfoPtr_GetContentHeightForIndex_Private_Single_Int32_0;

		// Token: 0x040009C5 RID: 2501
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedContentHeight_Private_ContentHeightCacheInfo_T_Int32_0;

		// Token: 0x040009C6 RID: 2502
		private static readonly IntPtr NativeMethodInfoPtr_RegisterItemHeight_Private_Void_Int32_Single_0;

		// Token: 0x040009C7 RID: 2503
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterItemHeight_Private_Void_Int32_0;

		// Token: 0x040009C8 RID: 2504
		private static readonly IntPtr NativeMethodInfoPtr_CleanItemHeightCache_Private_Void_0;

		// Token: 0x040009C9 RID: 2505
		private static readonly IntPtr NativeMethodInfoPtr_OnRecycledItemGeometryChanged_Private_Void_ReusableCollectionItem_0;

		// Token: 0x040009CA RID: 2506
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRegisteredHeight_Private_Boolean_ReusableCollectionItem_0;

		// Token: 0x040009CB RID: 2507
		private static readonly IntPtr NativeMethodInfoPtr_GetOrMakeItemAtIndex_Internal_Virtual_T_Int32_Int32_0;

		// Token: 0x040009CC RID: 2508
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseItem_Internal_Virtual_Void_Int32_0;

		// Token: 0x040009CD RID: 2509
		private static readonly IntPtr NativeMethodInfoPtr_StartDragItem_Internal_Virtual_Void_ReusableCollectionItem_0;

		// Token: 0x040009CE RID: 2510
		private static readonly IntPtr NativeMethodInfoPtr_EndDrag_Internal_Virtual_Void_Int32_0;

		// Token: 0x040009CF RID: 2511
		private static readonly IntPtr NativeMethodInfoPtr_HideItem_Private_Void_Int32_0;

		// Token: 0x040009D0 RID: 2512
		private static readonly IntPtr NativeMethodInfoPtr_MarkWaitingForLayout_Private_Void_T_0;

		// Token: 0x040009D1 RID: 2513
		private static readonly IntPtr NativeMethodInfoPtr_IsIndexOutOfBounds_Private_Boolean_Int32_0;

		// Token: 0x02000114 RID: 276
		public sealed class ContentHeightCacheInfo : ValueType
		{
			// Token: 0x06000D98 RID: 3480 RVA: 0x000448A0 File Offset: 0x00042AA0
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 636189, RefRangeEnd = 636208, XrefRangeStart = 636189, XrefRangeEnd = 636189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContentHeightCacheInfo(float sum, int count)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeMethodInfoPtr__ctor_Public_Void_Single_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D99 RID: 3481 RVA: 0x00044918 File Offset: 0x00042B18
			// Note: this type is marked as 'beforefieldinit'.
			static ContentHeightCacheInfo()
			{
				Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>>.NativeClassPtr, "ContentHeightCacheInfo"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr);
				DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeFieldInfoPtr_sum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr, "sum");
				DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr, "count");
				DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeMethodInfoPtr__ctor_Public_Void_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr, 100664985);
			}

			// Token: 0x06000D9A RID: 3482 RVA: 0x0000679C File Offset: 0x0000499C
			public ContentHeightCacheInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000D9B RID: 3483 RVA: 0x000449BA File Offset: 0x00042BBA
			public ContentHeightCacheInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo>.NativeClassPtr))
			{
			}

			// Token: 0x170003DE RID: 990
			// (get) Token: 0x06000D9C RID: 3484 RVA: 0x000449CC File Offset: 0x00042BCC
			// (set) Token: 0x06000D9D RID: 3485 RVA: 0x000449F4 File Offset: 0x00042BF4
			public unsafe float sum
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeFieldInfoPtr_sum);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeFieldInfoPtr_sum)) = value;
				}
			}

			// Token: 0x170003DF RID: 991
			// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00044A18 File Offset: 0x00042C18
			// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00044A40 File Offset: 0x00042C40
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicHeightVirtualizationController<T>.ContentHeightCacheInfo.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x040009D2 RID: 2514
			private static readonly IntPtr NativeFieldInfoPtr_sum;

			// Token: 0x040009D3 RID: 2515
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x040009D4 RID: 2516
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Int32_0;
		}

		// Token: 0x02000115 RID: 277
		public enum VirtualizationChange
		{
			// Token: 0x040009D6 RID: 2518
			None,
			// Token: 0x040009D7 RID: 2519
			Resize,
			// Token: 0x040009D8 RID: 2520
			Scroll,
			// Token: 0x040009D9 RID: 2521
			ForcedScroll
		}

		// Token: 0x02000116 RID: 278
		public enum ScrollDirection
		{
			// Token: 0x040009DB RID: 2523
			Idle,
			// Token: 0x040009DC RID: 2524
			Up,
			// Token: 0x040009DD RID: 2525
			Down
		}
	}
}
