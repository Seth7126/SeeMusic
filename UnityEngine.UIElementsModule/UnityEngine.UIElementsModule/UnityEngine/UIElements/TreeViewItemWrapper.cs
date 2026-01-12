using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200019A RID: 410
	public sealed class TreeViewItemWrapper : ValueType
	{
		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600163B RID: 5691 RVA: 0x0006A174 File Offset: 0x00068374
		public unsafe int id
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewItemWrapper.NativeMethodInfoPtr_get_id_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x0600163C RID: 5692 RVA: 0x0006A1CC File Offset: 0x000683CC
		public unsafe IEnumerable<int> childrenIds
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewItemWrapper.NativeMethodInfoPtr_get_childrenIds_Public_get_IEnumerable_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x0600163D RID: 5693 RVA: 0x0006A228 File Offset: 0x00068428
		public unsafe bool hasChildren
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 646242, RefRangeEnd = 646245, XrefRangeStart = 646242, XrefRangeEnd = 646245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewItemWrapper.NativeMethodInfoPtr_get_hasChildren_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0006A280 File Offset: 0x00068480
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 646248, RefRangeEnd = 646249, XrefRangeStart = 646247, XrefRangeEnd = 646248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreeViewItemWrapper(TreeItem item, int depth)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreeViewItemWrapper.NativeMethodInfoPtr__ctor_Public_Void_TreeItem_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x0006A300 File Offset: 0x00068500
		// Note: this type is marked as 'beforefieldinit'.
		static TreeViewItemWrapper()
		{
			Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TreeViewItemWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr);
			TreeViewItemWrapper.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr, "item");
			TreeViewItemWrapper.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr, "depth");
			TreeViewItemWrapper.NativeMethodInfoPtr_get_id_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr, 100665846);
			TreeViewItemWrapper.NativeMethodInfoPtr_get_childrenIds_Public_get_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr, 100665847);
			TreeViewItemWrapper.NativeMethodInfoPtr_get_hasChildren_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr, 100665848);
			TreeViewItemWrapper.NativeMethodInfoPtr__ctor_Public_Void_TreeItem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr, 100665849);
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0000679C File Offset: 0x0000499C
		public TreeViewItemWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x0006A3A8 File Offset: 0x000685A8
		public TreeViewItemWrapper()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreeViewItemWrapper>.NativeClassPtr))
		{
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001642 RID: 5698 RVA: 0x0006A3BC File Offset: 0x000685BC
		// (set) Token: 0x06001643 RID: 5699 RVA: 0x0006A3EE File Offset: 0x000685EE
		public TreeItem item
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewItemWrapper.NativeFieldInfoPtr_item);
				return new TreeItem(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewItemWrapper.NativeFieldInfoPtr_item), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TreeItem>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x06001644 RID: 5700 RVA: 0x0006A424 File Offset: 0x00068624
		// (set) Token: 0x06001645 RID: 5701 RVA: 0x0006A44C File Offset: 0x0006864C
		public unsafe int depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewItemWrapper.NativeFieldInfoPtr_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreeViewItemWrapper.NativeFieldInfoPtr_depth)) = value;
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x06001646 RID: 5702 RVA: 0x00003789 File Offset: 0x00001989
		public int parentId
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x04000F52 RID: 3922
		private static readonly IntPtr NativeFieldInfoPtr_item;

		// Token: 0x04000F53 RID: 3923
		private static readonly IntPtr NativeFieldInfoPtr_depth;

		// Token: 0x04000F54 RID: 3924
		private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_get_Int32_0;

		// Token: 0x04000F55 RID: 3925
		private static readonly IntPtr NativeMethodInfoPtr_get_childrenIds_Public_get_IEnumerable_1_Int32_0;

		// Token: 0x04000F56 RID: 3926
		private static readonly IntPtr NativeMethodInfoPtr_get_hasChildren_Public_get_Boolean_0;

		// Token: 0x04000F57 RID: 3927
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TreeItem_Int32_0;
	}
}
