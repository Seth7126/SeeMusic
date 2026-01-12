using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200010F RID: 271
	public class ListViewController : CollectionViewController
	{
		// Token: 0x06000CD7 RID: 3287 RVA: 0x00040928 File Offset: 0x0003EB28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635643, RefRangeEnd = 635644, XrefRangeStart = 635639, XrefRangeEnd = 635643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_itemsSourceSizeChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_add_itemsSourceSizeChanged_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00040984 File Offset: 0x0003EB84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635648, RefRangeEnd = 635649, XrefRangeStart = 635644, XrefRangeEnd = 635648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_itemsSourceSizeChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_remove_itemsSourceSizeChanged_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x000409E0 File Offset: 0x0003EBE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635654, RefRangeEnd = 635655, XrefRangeStart = 635649, XrefRangeEnd = 635654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_itemsAdded(Action<IEnumerable<int>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_add_itemsAdded_Public_add_Void_Action_1_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00040A3C File Offset: 0x0003EC3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635660, RefRangeEnd = 635661, XrefRangeStart = 635655, XrefRangeEnd = 635660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_itemsAdded(Action<IEnumerable<int>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_remove_itemsAdded_Public_rem_Void_Action_1_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00040A98 File Offset: 0x0003EC98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635666, RefRangeEnd = 635667, XrefRangeStart = 635661, XrefRangeEnd = 635666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_itemsRemoved(Action<IEnumerable<int>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_add_itemsRemoved_Public_add_Void_Action_1_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00040AF4 File Offset: 0x0003ECF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635672, RefRangeEnd = 635673, XrefRangeStart = 635667, XrefRangeEnd = 635672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_itemsRemoved(Action<IEnumerable<int>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_remove_itemsRemoved_Public_rem_Void_Action_1_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00040B50 File Offset: 0x0003ED50
		public unsafe ListView listView
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 635674, RefRangeEnd = 635678, XrefRangeStart = 635673, XrefRangeEnd = 635674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_get_listView_Private_get_ListView_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ListView>(intPtr3) : null;
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00040BA8 File Offset: 0x0003EDA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635678, XrefRangeEnd = 635716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reusableItem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_InvokeMakeItem_Internal_Virtual_Void_ReusableCollectionItem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00040C0C File Offset: 0x0003EE0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635716, XrefRangeEnd = 635730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void InvokeBindItem(ReusableCollectionItem reusableItem, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reusableItem);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_InvokeBindItem_Internal_Virtual_Void_ReusableCollectionItem_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00040C84 File Offset: 0x0003EE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635730, XrefRangeEnd = 635731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool NeedsDragHandle(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_NeedsDragHandle_Public_Virtual_New_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00040CF4 File Offset: 0x0003EEF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635731, XrefRangeEnd = 635792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddItems(int itemCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref itemCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_AddItems_Public_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00040D54 File Offset: 0x0003EF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635792, XrefRangeEnd = 635806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Move(int index, int newIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_Move_Public_Virtual_New_Void_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x00040DC8 File Offset: 0x0003EFC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635806, XrefRangeEnd = 635825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveItem(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_RemoveItem_Public_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x00040E28 File Offset: 0x0003F028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635825, XrefRangeEnd = 635844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveItems(List<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_RemoveItems_Public_Virtual_New_Void_List_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x00040E8C File Offset: 0x0003F08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635844, XrefRangeEnd = 635864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveItems(int itemCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref itemCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ListViewController.NativeMethodInfoPtr_RemoveItems_Internal_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x00040EEC File Offset: 0x0003F0EC
		[CallerCount(0)]
		public unsafe void RaiseOnSizeChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_RaiseOnSizeChanged_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x00040F30 File Offset: 0x0003F130
		[CallerCount(0)]
		public unsafe void RaiseItemsAdded(IEnumerable<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_RaiseItemsAdded_Protected_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x00040F8C File Offset: 0x0003F18C
		[CallerCount(0)]
		public unsafe void RaiseItemsRemoved(IEnumerable<int> indices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(indices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_RaiseItemsRemoved_Protected_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00040FE8 File Offset: 0x0003F1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635864, XrefRangeEnd = 635869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Array AddToArray(Array source, int itemCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref itemCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_AddToArray_Private_Static_Array_Array_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0004105C File Offset: 0x0003F25C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 635882, RefRangeEnd = 635883, XrefRangeStart = 635869, XrefRangeEnd = 635882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Array RemoveFromArray(Array source, List<int> indicesToRemove)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indicesToRemove);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_RemoveFromArray_Private_Static_Array_Array_List_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x000410D4 File Offset: 0x0003F2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635883, XrefRangeEnd = 635892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Swap(int lhs, int rhs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lhs;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_Swap_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0004113C File Offset: 0x0003F33C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 635897, RefRangeEnd = 635899, XrefRangeStart = 635892, XrefRangeEnd = 635897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureItemSourceCanBeResized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr_EnsureItemSourceCanBeResized_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x00041180 File Offset: 0x0003F380
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ListViewController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ListViewController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x000411CC File Offset: 0x0003F3CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 635899, XrefRangeEnd = 635901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _AddItems_g__IsGenericList_14_0(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ListViewController.NativeMethodInfoPtr__AddItems_g__IsGenericList_14_0_Internal_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x00041224 File Offset: 0x0003F424
		// Note: this type is marked as 'beforefieldinit'.
		static ListViewController()
		{
			Il2CppClassPointerStore<ListViewController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ListViewController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ListViewController>.NativeClassPtr);
			ListViewController.NativeFieldInfoPtr_itemsSourceSizeChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, "itemsSourceSizeChanged");
			ListViewController.NativeFieldInfoPtr_itemsAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, "itemsAdded");
			ListViewController.NativeFieldInfoPtr_itemsRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, "itemsRemoved");
			ListViewController.NativeMethodInfoPtr_add_itemsSourceSizeChanged_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664878);
			ListViewController.NativeMethodInfoPtr_remove_itemsSourceSizeChanged_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664879);
			ListViewController.NativeMethodInfoPtr_add_itemsAdded_Public_add_Void_Action_1_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664880);
			ListViewController.NativeMethodInfoPtr_remove_itemsAdded_Public_rem_Void_Action_1_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664881);
			ListViewController.NativeMethodInfoPtr_add_itemsRemoved_Public_add_Void_Action_1_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664882);
			ListViewController.NativeMethodInfoPtr_remove_itemsRemoved_Public_rem_Void_Action_1_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664883);
			ListViewController.NativeMethodInfoPtr_get_listView_Private_get_ListView_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664884);
			ListViewController.NativeMethodInfoPtr_InvokeMakeItem_Internal_Virtual_Void_ReusableCollectionItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664885);
			ListViewController.NativeMethodInfoPtr_InvokeBindItem_Internal_Virtual_Void_ReusableCollectionItem_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664886);
			ListViewController.NativeMethodInfoPtr_NeedsDragHandle_Public_Virtual_New_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664887);
			ListViewController.NativeMethodInfoPtr_AddItems_Public_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664888);
			ListViewController.NativeMethodInfoPtr_Move_Public_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664889);
			ListViewController.NativeMethodInfoPtr_RemoveItem_Public_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664890);
			ListViewController.NativeMethodInfoPtr_RemoveItems_Public_Virtual_New_Void_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664891);
			ListViewController.NativeMethodInfoPtr_RemoveItems_Internal_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664892);
			ListViewController.NativeMethodInfoPtr_RaiseOnSizeChanged_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664893);
			ListViewController.NativeMethodInfoPtr_RaiseItemsAdded_Protected_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664894);
			ListViewController.NativeMethodInfoPtr_RaiseItemsRemoved_Protected_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664895);
			ListViewController.NativeMethodInfoPtr_AddToArray_Private_Static_Array_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664896);
			ListViewController.NativeMethodInfoPtr_RemoveFromArray_Private_Static_Array_Array_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664897);
			ListViewController.NativeMethodInfoPtr_Swap_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664898);
			ListViewController.NativeMethodInfoPtr_EnsureItemSourceCanBeResized_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664899);
			ListViewController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664900);
			ListViewController.NativeMethodInfoPtr__AddItems_g__IsGenericList_14_0_Internal_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ListViewController>.NativeClassPtr, 100664901);
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x00041470 File Offset: 0x0003F670
		public ListViewController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x0004147C File Offset: 0x0003F67C
		// (set) Token: 0x06000CF2 RID: 3314 RVA: 0x000414B0 File Offset: 0x0003F6B0
		public unsafe Action itemsSourceSizeChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewController.NativeFieldInfoPtr_itemsSourceSizeChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewController.NativeFieldInfoPtr_itemsSourceSizeChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x000414D8 File Offset: 0x0003F6D8
		// (set) Token: 0x06000CF4 RID: 3316 RVA: 0x0004150C File Offset: 0x0003F70C
		public unsafe Action<IEnumerable<int>> itemsAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewController.NativeFieldInfoPtr_itemsAdded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewController.NativeFieldInfoPtr_itemsAdded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00041534 File Offset: 0x0003F734
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x00041568 File Offset: 0x0003F768
		public unsafe Action<IEnumerable<int>> itemsRemoved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewController.NativeFieldInfoPtr_itemsRemoved);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IEnumerable<int>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ListViewController.NativeFieldInfoPtr_itemsRemoved), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeFieldInfoPtr_itemsSourceSizeChanged;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeFieldInfoPtr_itemsAdded;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeFieldInfoPtr_itemsRemoved;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_add_itemsSourceSizeChanged_Public_add_Void_Action_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_remove_itemsSourceSizeChanged_Public_rem_Void_Action_0;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeMethodInfoPtr_add_itemsAdded_Public_add_Void_Action_1_IEnumerable_1_Int32_0;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeMethodInfoPtr_remove_itemsAdded_Public_rem_Void_Action_1_IEnumerable_1_Int32_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_add_itemsRemoved_Public_add_Void_Action_1_IEnumerable_1_Int32_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_remove_itemsRemoved_Public_rem_Void_Action_1_IEnumerable_1_Int32_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_get_listView_Private_get_ListView_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_InvokeMakeItem_Internal_Virtual_Void_ReusableCollectionItem_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_InvokeBindItem_Internal_Virtual_Void_ReusableCollectionItem_Int32_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_NeedsDragHandle_Public_Virtual_New_Boolean_Int32_0;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeMethodInfoPtr_AddItems_Public_Virtual_New_Void_Int32_0;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeMethodInfoPtr_Move_Public_Virtual_New_Void_Int32_Int32_0;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeMethodInfoPtr_RemoveItem_Public_Virtual_New_Void_Int32_0;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr_RemoveItems_Public_Virtual_New_Void_List_1_Int32_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr_RemoveItems_Internal_Virtual_New_Void_Int32_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr_RaiseOnSizeChanged_Protected_Void_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_RaiseItemsAdded_Protected_Void_IEnumerable_1_Int32_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_RaiseItemsRemoved_Protected_Void_IEnumerable_1_Int32_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_AddToArray_Private_Static_Array_Array_Int32_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_RemoveFromArray_Private_Static_Array_Array_List_1_Int32_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_Swap_Private_Void_Int32_Int32_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_EnsureItemSourceCanBeResized_Private_Void_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr__AddItems_g__IsGenericList_14_0_Internal_Static_Boolean_Type_0;
	}
}
