using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x02000118 RID: 280
	public class ReusableCollectionItem : Object
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x0004504C File Offset: 0x0004324C
		public unsafe virtual VisualElement rootElement
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableCollectionItem.NativeMethodInfoPtr_get_rootElement_Public_Virtual_New_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x000450B0 File Offset: 0x000432B0
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x00045108 File Offset: 0x00043308
		public unsafe VisualElement bindableElement
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_get_bindableElement_Public_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_set_bindableElement_Protected_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00045164 File Offset: 0x00043364
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x000451BC File Offset: 0x000433BC
		public unsafe UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues> animator
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_get_animator_Public_get_ValueAnimation_1_StyleValues_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_set_animator_Public_set_Void_ValueAnimation_1_StyleValues_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00045218 File Offset: 0x00043418
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00045268 File Offset: 0x00043468
		public unsafe int index
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_get_index_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_set_index_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x000452BC File Offset: 0x000434BC
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0004530C File Offset: 0x0004350C
		public unsafe int id
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_get_id_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_set_id_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00045360 File Offset: 0x00043560
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x000453B0 File Offset: 0x000435B0
		public unsafe bool isDragGhost
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_get_isDragGhost_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_set_isDragGhost_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00045404 File Offset: 0x00043604
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 636688, RefRangeEnd = 636690, XrefRangeStart = 636683, XrefRangeEnd = 636688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onGeometryChanged(Action<ReusableCollectionItem> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_add_onGeometryChanged_Public_add_Void_Action_1_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00045460 File Offset: 0x00043660
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 636695, RefRangeEnd = 636697, XrefRangeStart = 636690, XrefRangeEnd = 636695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onGeometryChanged(Action<ReusableCollectionItem> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_remove_onGeometryChanged_Public_rem_Void_Action_1_ReusableCollectionItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000454BC File Offset: 0x000436BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636706, RefRangeEnd = 636707, XrefRangeStart = 636697, XrefRangeEnd = 636706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReusableCollectionItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00045508 File Offset: 0x00043708
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init(VisualElement item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableCollectionItem.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0004556C File Offset: 0x0004376C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636716, RefRangeEnd = 636717, XrefRangeStart = 636707, XrefRangeEnd = 636716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PreAttachElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableCollectionItem.NativeMethodInfoPtr_PreAttachElement_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x000455BC File Offset: 0x000437BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636726, RefRangeEnd = 636727, XrefRangeStart = 636717, XrefRangeEnd = 636726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DetachElement()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableCollectionItem.NativeMethodInfoPtr_DetachElement_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0004560C File Offset: 0x0004380C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 636727, XrefRangeEnd = 636734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetSelected(bool selected)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref selected;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableCollectionItem.NativeMethodInfoPtr_SetSelected_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0004566C File Offset: 0x0004386C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 636748, RefRangeEnd = 636749, XrefRangeStart = 636734, XrefRangeEnd = 636748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetDragGhost(bool dragGhost)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dragGhost;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReusableCollectionItem.NativeMethodInfoPtr_SetDragGhost_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x000456CC File Offset: 0x000438CC
		[CallerCount(0)]
		public unsafe void OnGeometryChanged(GeometryChangedEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReusableCollectionItem.NativeMethodInfoPtr_OnGeometryChanged_Protected_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x00045728 File Offset: 0x00043928
		// Note: this type is marked as 'beforefieldinit'.
		static ReusableCollectionItem()
		{
			Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ReusableCollectionItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr);
			ReusableCollectionItem.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "<bindableElement>k__BackingField");
			ReusableCollectionItem.NativeFieldInfoPtr_field_Private_ValueAnimation_1_StyleValues_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "<animator>k__BackingField");
			ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "<index>k__BackingField");
			ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "<id>k__BackingField");
			ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "<isDragGhost>k__BackingField");
			ReusableCollectionItem.NativeFieldInfoPtr_onGeometryChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "onGeometryChanged");
			ReusableCollectionItem.NativeFieldInfoPtr_m_GeometryChangedEventCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, "m_GeometryChangedEventCallback");
			ReusableCollectionItem.NativeMethodInfoPtr_get_rootElement_Public_Virtual_New_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100664997);
			ReusableCollectionItem.NativeMethodInfoPtr_get_bindableElement_Public_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100664998);
			ReusableCollectionItem.NativeMethodInfoPtr_set_bindableElement_Protected_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100664999);
			ReusableCollectionItem.NativeMethodInfoPtr_get_animator_Public_get_ValueAnimation_1_StyleValues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665000);
			ReusableCollectionItem.NativeMethodInfoPtr_set_animator_Public_set_Void_ValueAnimation_1_StyleValues_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665001);
			ReusableCollectionItem.NativeMethodInfoPtr_get_index_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665002);
			ReusableCollectionItem.NativeMethodInfoPtr_set_index_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665003);
			ReusableCollectionItem.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665004);
			ReusableCollectionItem.NativeMethodInfoPtr_set_id_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665005);
			ReusableCollectionItem.NativeMethodInfoPtr_get_isDragGhost_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665006);
			ReusableCollectionItem.NativeMethodInfoPtr_set_isDragGhost_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665007);
			ReusableCollectionItem.NativeMethodInfoPtr_add_onGeometryChanged_Public_add_Void_Action_1_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665008);
			ReusableCollectionItem.NativeMethodInfoPtr_remove_onGeometryChanged_Public_rem_Void_Action_1_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665009);
			ReusableCollectionItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665010);
			ReusableCollectionItem.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665011);
			ReusableCollectionItem.NativeMethodInfoPtr_PreAttachElement_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665012);
			ReusableCollectionItem.NativeMethodInfoPtr_DetachElement_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665013);
			ReusableCollectionItem.NativeMethodInfoPtr_SetSelected_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665014);
			ReusableCollectionItem.NativeMethodInfoPtr_SetDragGhost_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665015);
			ReusableCollectionItem.NativeMethodInfoPtr_OnGeometryChanged_Protected_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReusableCollectionItem>.NativeClassPtr, 100665016);
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x000022B4 File Offset: 0x000004B4
		public ReusableCollectionItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00045974 File Offset: 0x00043B74
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x000459A8 File Offset: 0x00043BA8
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x000459D0 File Offset: 0x00043BD0
		// (set) Token: 0x06000DC6 RID: 3526 RVA: 0x00045A04 File Offset: 0x00043C04
		public unsafe UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues> field_Private_ValueAnimation_1_StyleValues_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_ValueAnimation_1_StyleValues_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.Experimental.ValueAnimation<UnityEngine.UIElements.Experimental.StyleValues>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_ValueAnimation_1_StyleValues_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00045A2C File Offset: 0x00043C2C
		// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x00045A54 File Offset: 0x00043C54
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x00045A78 File Offset: 0x00043C78
		// (set) Token: 0x06000DCA RID: 3530 RVA: 0x00045AA0 File Offset: 0x00043CA0
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00045AC4 File Offset: 0x00043CC4
		// (set) Token: 0x06000DCC RID: 3532 RVA: 0x00045AEC File Offset: 0x00043CEC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00045B10 File Offset: 0x00043D10
		// (set) Token: 0x06000DCE RID: 3534 RVA: 0x00045B44 File Offset: 0x00043D44
		public unsafe Action<ReusableCollectionItem> onGeometryChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_onGeometryChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ReusableCollectionItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_onGeometryChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00045B6C File Offset: 0x00043D6C
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00045BA0 File Offset: 0x00043DA0
		public unsafe EventCallback<GeometryChangedEvent> m_GeometryChangedEventCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_m_GeometryChangedEventCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventCallback<GeometryChangedEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ReusableCollectionItem.NativeFieldInfoPtr_m_GeometryChangedEventCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ValueAnimation_1_StyleValues_0;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeFieldInfoPtr_onGeometryChanged;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeFieldInfoPtr_m_GeometryChangedEventCallback;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_get_rootElement_Public_Virtual_New_get_VisualElement_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_get_bindableElement_Public_get_VisualElement_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_set_bindableElement_Protected_set_Void_VisualElement_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_get_animator_Public_get_ValueAnimation_1_StyleValues_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_set_animator_Public_set_Void_ValueAnimation_1_StyleValues_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_get_index_Public_get_Int32_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_set_index_Public_set_Void_Int32_0;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeMethodInfoPtr_set_id_Public_set_Void_Int32_0;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeMethodInfoPtr_get_isDragGhost_Internal_get_Boolean_0;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr_set_isDragGhost_Private_set_Void_Boolean_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr_add_onGeometryChanged_Public_add_Void_Action_1_ReusableCollectionItem_0;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeMethodInfoPtr_remove_onGeometryChanged_Public_rem_Void_Action_1_ReusableCollectionItem_0;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040009FE RID: 2558
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_New_Void_VisualElement_0;

		// Token: 0x040009FF RID: 2559
		private static readonly IntPtr NativeMethodInfoPtr_PreAttachElement_Public_Virtual_New_Void_0;

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeMethodInfoPtr_DetachElement_Public_Virtual_New_Void_0;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeMethodInfoPtr_SetSelected_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeMethodInfoPtr_SetDragGhost_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeMethodInfoPtr_OnGeometryChanged_Protected_Void_GeometryChangedEvent_0;
	}
}
