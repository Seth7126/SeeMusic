using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000119 RID: 281
	public class ReusableListViewItem : ReusableCollectionItem
	{
		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00045BC8 File Offset: 0x00043DC8
		public unsafe override VisualElement rootElement
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableListViewItem.NativeMethodInfoPtr_get_rootElement_Public_Virtual_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x00045C2C File Offset: 0x00043E2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636751, RefRangeEnd = 636752, XrefRangeStart = 636749, XrefRangeEnd = 636751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(VisualElement item, bool usesAnimatedDragger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usesAnimatedDragger;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableListViewItem.NativeMethodInfoPtr_Init_Public_Void_VisualElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x00045C98 File Offset: 0x00043E98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636801, RefRangeEnd = 636802, XrefRangeStart = 636752, XrefRangeEnd = 636801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateHierarchy(bool usesAnimatedDragger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref usesAnimatedDragger;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableListViewItem.NativeMethodInfoPtr_UpdateHierarchy_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x00045CEC File Offset: 0x00043EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636809, RefRangeEnd = 636810, XrefRangeStart = 636802, XrefRangeEnd = 636809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDragHandle(bool needsDragHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref needsDragHandle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableListViewItem.NativeMethodInfoPtr_UpdateDragHandle_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x00045D40 File Offset: 0x00043F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636810, XrefRangeEnd = 636817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PreAttachElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableListViewItem.NativeMethodInfoPtr_PreAttachElement_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x00045D90 File Offset: 0x00043F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636817, XrefRangeEnd = 636824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DetachElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableListViewItem.NativeMethodInfoPtr_DetachElement_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x00045DE0 File Offset: 0x00043FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636824, XrefRangeEnd = 636832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetDragGhost(bool dragGhost)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragGhost;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableListViewItem.NativeMethodInfoPtr_SetDragGhost_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x00045E40 File Offset: 0x00044040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636832, XrefRangeEnd = 636833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReusableListViewItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableListViewItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x00045E8C File Offset: 0x0004408C
		// Note: this type is marked as 'beforefieldinit'.
		static ReusableListViewItem()
		{
			Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ReusableListViewItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr);
			ReusableListViewItem.NativeFieldInfoPtr_m_Container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, "m_Container");
			ReusableListViewItem.NativeFieldInfoPtr_m_DragHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, "m_DragHandle");
			ReusableListViewItem.NativeFieldInfoPtr_m_ItemContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, "m_ItemContainer");
			ReusableListViewItem.NativeMethodInfoPtr_get_rootElement_Public_Virtual_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665017);
			ReusableListViewItem.NativeMethodInfoPtr_Init_Public_Void_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665018);
			ReusableListViewItem.NativeMethodInfoPtr_UpdateHierarchy_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665019);
			ReusableListViewItem.NativeMethodInfoPtr_UpdateDragHandle_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665020);
			ReusableListViewItem.NativeMethodInfoPtr_PreAttachElement_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665021);
			ReusableListViewItem.NativeMethodInfoPtr_DetachElement_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665022);
			ReusableListViewItem.NativeMethodInfoPtr_SetDragGhost_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665023);
			ReusableListViewItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableListViewItem>.NativeClassPtr, 100665024);
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x00045F98 File Offset: 0x00044198
		public ReusableListViewItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00045FA4 File Offset: 0x000441A4
		// (set) Token: 0x06000DDC RID: 3548 RVA: 0x00045FD8 File Offset: 0x000441D8
		public unsafe VisualElement m_Container
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableListViewItem.NativeFieldInfoPtr_m_Container);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableListViewItem.NativeFieldInfoPtr_m_Container), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00046000 File Offset: 0x00044200
		// (set) Token: 0x06000DDE RID: 3550 RVA: 0x00046034 File Offset: 0x00044234
		public unsafe VisualElement m_DragHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableListViewItem.NativeFieldInfoPtr_m_DragHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableListViewItem.NativeFieldInfoPtr_m_DragHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x0004605C File Offset: 0x0004425C
		// (set) Token: 0x06000DE0 RID: 3552 RVA: 0x00046090 File Offset: 0x00044290
		public unsafe VisualElement m_ItemContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableListViewItem.NativeFieldInfoPtr_m_ItemContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableListViewItem.NativeFieldInfoPtr_m_ItemContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeFieldInfoPtr_m_Container;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeFieldInfoPtr_m_DragHandle;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeFieldInfoPtr_m_ItemContainer;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr_get_rootElement_Public_Virtual_get_VisualElement_0;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_VisualElement_Boolean_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr_UpdateHierarchy_Private_Void_Boolean_0;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDragHandle_Public_Void_Boolean_0;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeMethodInfoPtr_PreAttachElement_Public_Virtual_Void_0;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeMethodInfoPtr_DetachElement_Public_Virtual_Void_0;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeMethodInfoPtr_SetDragGhost_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
