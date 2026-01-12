using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UI
{
	// Token: 0x0200005C RID: 92
	[Serializable]
	public sealed class Navigation : ValueType
	{
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x00020664 File Offset: 0x0001E864
		// (set) Token: 0x06000636 RID: 1590 RVA: 0x000206BC File Offset: 0x0001E8BC
		public unsafe Navigation.Mode mode
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_mode_Public_get_Mode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_set_mode_Public_set_Void_Mode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x00020718 File Offset: 0x0001E918
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x00020770 File Offset: 0x0001E970
		public unsafe bool wrapAround
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_wrapAround_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844828, RefRangeEnd = 844829, XrefRangeStart = 844828, XrefRangeEnd = 844829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_set_wrapAround_Public_set_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x000207CC File Offset: 0x0001E9CC
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x00020828 File Offset: 0x0001EA28
		public unsafe Selectable selectOnUp
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_selectOnUp_Public_get_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 71315, RefRangeEnd = 71316, XrefRangeStart = 71315, XrefRangeEnd = 71316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_set_selectOnUp_Public_set_Void_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x00020888 File Offset: 0x0001EA88
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x000208E4 File Offset: 0x0001EAE4
		public unsafe Selectable selectOnDown
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_selectOnDown_Public_get_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_set_selectOnDown_Public_set_Void_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x00020944 File Offset: 0x0001EB44
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x000209A0 File Offset: 0x0001EBA0
		public unsafe Selectable selectOnLeft
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_selectOnLeft_Public_get_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_set_selectOnLeft_Public_set_Void_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x00020A00 File Offset: 0x0001EC00
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x00020A5C File Offset: 0x0001EC5C
		public unsafe Selectable selectOnRight
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_selectOnRight_Public_get_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_set_selectOnRight_Public_set_Void_Selectable_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x00020ABC File Offset: 0x0001ECBC
		public unsafe static Navigation defaultNavigation
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_get_defaultNavigation_Public_Static_get_Navigation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Navigation(intPtr);
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00020AF8 File Offset: 0x0001ECF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 999311, XrefRangeEnd = 999324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Navigation other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Navigation.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Navigation_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00020B6C File Offset: 0x0001ED6C
		// Note: this type is marked as 'beforefieldinit'.
		static Navigation()
		{
			Il2CppClassPointerStore<Navigation>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "Navigation");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Navigation>.NativeClassPtr);
			Navigation.NativeFieldInfoPtr_m_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Navigation>.NativeClassPtr, "m_Mode");
			Navigation.NativeFieldInfoPtr_m_WrapAround = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Navigation>.NativeClassPtr, "m_WrapAround");
			Navigation.NativeFieldInfoPtr_m_SelectOnUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Navigation>.NativeClassPtr, "m_SelectOnUp");
			Navigation.NativeFieldInfoPtr_m_SelectOnDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Navigation>.NativeClassPtr, "m_SelectOnDown");
			Navigation.NativeFieldInfoPtr_m_SelectOnLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Navigation>.NativeClassPtr, "m_SelectOnLeft");
			Navigation.NativeFieldInfoPtr_m_SelectOnRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Navigation>.NativeClassPtr, "m_SelectOnRight");
			Navigation.NativeMethodInfoPtr_get_mode_Public_get_Mode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664159);
			Navigation.NativeMethodInfoPtr_set_mode_Public_set_Void_Mode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664160);
			Navigation.NativeMethodInfoPtr_get_wrapAround_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664161);
			Navigation.NativeMethodInfoPtr_set_wrapAround_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664162);
			Navigation.NativeMethodInfoPtr_get_selectOnUp_Public_get_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664163);
			Navigation.NativeMethodInfoPtr_set_selectOnUp_Public_set_Void_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664164);
			Navigation.NativeMethodInfoPtr_get_selectOnDown_Public_get_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664165);
			Navigation.NativeMethodInfoPtr_set_selectOnDown_Public_set_Void_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664166);
			Navigation.NativeMethodInfoPtr_get_selectOnLeft_Public_get_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664167);
			Navigation.NativeMethodInfoPtr_set_selectOnLeft_Public_set_Void_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664168);
			Navigation.NativeMethodInfoPtr_get_selectOnRight_Public_get_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664169);
			Navigation.NativeMethodInfoPtr_set_selectOnRight_Public_set_Void_Selectable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664170);
			Navigation.NativeMethodInfoPtr_get_defaultNavigation_Public_Static_get_Navigation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664171);
			Navigation.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Navigation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Navigation>.NativeClassPtr, 100664172);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x00005F97 File Offset: 0x00004197
		public Navigation(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00020D2C File Offset: 0x0001EF2C
		public Navigation()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Navigation>.NativeClassPtr))
		{
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00020D40 File Offset: 0x0001EF40
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00020D68 File Offset: 0x0001EF68
		public unsafe Navigation.Mode m_Mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_Mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_Mode)) = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x00020D8C File Offset: 0x0001EF8C
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x00020DB4 File Offset: 0x0001EFB4
		public unsafe bool m_WrapAround
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_WrapAround);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_WrapAround)) = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x00020DD8 File Offset: 0x0001EFD8
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x00020E0C File Offset: 0x0001F00C
		public unsafe Selectable m_SelectOnUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnUp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnUp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00020E34 File Offset: 0x0001F034
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x00020E68 File Offset: 0x0001F068
		public unsafe Selectable m_SelectOnDown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnDown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnDown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x00020E90 File Offset: 0x0001F090
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x00020EC4 File Offset: 0x0001F0C4
		public unsafe Selectable m_SelectOnLeft
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnLeft);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnLeft), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x00020EEC File Offset: 0x0001F0EC
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x00020F20 File Offset: 0x0001F120
		public unsafe Selectable m_SelectOnRight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnRight);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Selectable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Navigation.NativeFieldInfoPtr_m_SelectOnRight), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeFieldInfoPtr_m_Mode;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeFieldInfoPtr_m_WrapAround;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectOnUp;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectOnDown;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectOnLeft;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectOnRight;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr_get_mode_Public_get_Mode_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_set_mode_Public_set_Void_Mode_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_get_wrapAround_Public_get_Boolean_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_set_wrapAround_Public_set_Void_Boolean_0;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeMethodInfoPtr_get_selectOnUp_Public_get_Selectable_0;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeMethodInfoPtr_set_selectOnUp_Public_set_Void_Selectable_0;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeMethodInfoPtr_get_selectOnDown_Public_get_Selectable_0;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeMethodInfoPtr_set_selectOnDown_Public_set_Void_Selectable_0;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeMethodInfoPtr_get_selectOnLeft_Public_get_Selectable_0;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeMethodInfoPtr_set_selectOnLeft_Public_set_Void_Selectable_0;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_get_selectOnRight_Public_get_Selectable_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_set_selectOnRight_Public_set_Void_Selectable_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultNavigation_Public_Static_get_Navigation_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Navigation_0;

		// Token: 0x0200005D RID: 93
		[Flags]
		public enum Mode
		{
			// Token: 0x0400050D RID: 1293
			None = 0,
			// Token: 0x0400050E RID: 1294
			Horizontal = 1,
			// Token: 0x0400050F RID: 1295
			Vertical = 2,
			// Token: 0x04000510 RID: 1296
			Automatic = 3,
			// Token: 0x04000511 RID: 1297
			Explicit = 4
		}
	}
}
