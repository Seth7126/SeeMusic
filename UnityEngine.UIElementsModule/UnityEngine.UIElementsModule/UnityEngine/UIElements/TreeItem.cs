using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000199 RID: 409
	public sealed class TreeItem : ValueType
	{
		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x0600162D RID: 5677 RVA: 0x00069DA8 File Offset: 0x00067FA8
		public unsafe int id
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeItem.NativeMethodInfoPtr_get_id_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x0600162E RID: 5678 RVA: 0x00069E00 File Offset: 0x00068000
		public unsafe int parentId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeItem.NativeMethodInfoPtr_get_parentId_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x0600162F RID: 5679 RVA: 0x00069E58 File Offset: 0x00068058
		public unsafe IEnumerable<int> childrenIds
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeItem.NativeMethodInfoPtr_get_childrenIds_Public_get_IEnumerable_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001630 RID: 5680 RVA: 0x00069EB4 File Offset: 0x000680B4
		public unsafe bool hasChildren
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 646242, RefRangeEnd = 646245, XrefRangeStart = 646241, XrefRangeEnd = 646242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeItem.NativeMethodInfoPtr_get_hasChildren_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00069F0C File Offset: 0x0006810C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646246, RefRangeEnd = 646247, XrefRangeStart = 646245, XrefRangeEnd = 646246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreeItem(int id, int parentId = -1, IEnumerable<int> childrenIds = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeItem>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(childrenIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeItem.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_IEnumerable_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x00069F9C File Offset: 0x0006819C
		// Note: this type is marked as 'beforefieldinit'.
		static TreeItem()
		{
			Il2CppClassPointerStore<TreeItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TreeItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeItem>.NativeClassPtr);
			TreeItem.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, "<id>k__BackingField");
			TreeItem.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, "<parentId>k__BackingField");
			TreeItem.NativeFieldInfoPtr_field_Private_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, "<childrenIds>k__BackingField");
			TreeItem.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, 100665841);
			TreeItem.NativeMethodInfoPtr_get_parentId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, 100665842);
			TreeItem.NativeMethodInfoPtr_get_childrenIds_Public_get_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, 100665843);
			TreeItem.NativeMethodInfoPtr_get_hasChildren_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, 100665844);
			TreeItem.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, 100665845);
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x0000679C File Offset: 0x0000499C
		public TreeItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x0006A06C File Offset: 0x0006826C
		public TreeItem()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeItem>.NativeClassPtr))
		{
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x0006A080 File Offset: 0x00068280
		// (set) Token: 0x06001636 RID: 5686 RVA: 0x0006A0A8 File Offset: 0x000682A8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeItem.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeItem.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001637 RID: 5687 RVA: 0x0006A0CC File Offset: 0x000682CC
		// (set) Token: 0x06001638 RID: 5688 RVA: 0x0006A0F4 File Offset: 0x000682F4
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeItem.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeItem.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001639 RID: 5689 RVA: 0x0006A118 File Offset: 0x00068318
		// (set) Token: 0x0600163A RID: 5690 RVA: 0x0006A14C File Offset: 0x0006834C
		public unsafe IEnumerable<int> field_Private_IEnumerable_1_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeItem.NativeFieldInfoPtr_field_Private_IEnumerable_1_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeItem.NativeFieldInfoPtr_field_Private_IEnumerable_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F49 RID: 3913
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000F4A RID: 3914
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x04000F4B RID: 3915
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IEnumerable_1_Int32_0;

		// Token: 0x04000F4C RID: 3916
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;

		// Token: 0x04000F4D RID: 3917
		private static readonly IntPtr NativeMethodInfoPtr_get_parentId_Public_get_Int32_0;

		// Token: 0x04000F4E RID: 3918
		private static readonly IntPtr NativeMethodInfoPtr_get_childrenIds_Public_get_IEnumerable_1_Int32_0;

		// Token: 0x04000F4F RID: 3919
		private static readonly IntPtr NativeMethodInfoPtr_get_hasChildren_Public_get_Boolean_0;

		// Token: 0x04000F50 RID: 3920
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_IEnumerable_1_Int32_0;

		// Token: 0x04000F51 RID: 3921
		public const int invalidId = -1;
	}
}
