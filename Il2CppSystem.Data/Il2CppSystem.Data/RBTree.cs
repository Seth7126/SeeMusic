using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Data
{
	// Token: 0x0200007B RID: 123
	public class RBTree<K> : Object
	{
		// Token: 0x06000A12 RID: 2578 RVA: 0x0003BA14 File Offset: 0x00039C14
		[CallerCount(0)]
		public unsafe virtual int CompareNode(K record1, K record2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = record1;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref record1;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(K).IsValueType)
			{
				K k2 = record2;
				intPtr2 = ((k2 is string) ? IL2CPP.ManagedStringToIl2Cpp(k2 as string) : IL2CPP.Il2CppObjectBaseToPtr(k2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref record2;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RBTree<K>.NativeMethodInfoPtr_CompareNode_Protected_Abstract_Virtual_New_Int32_K_K_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0003BB1C File Offset: 0x00039D1C
		[CallerCount(0)]
		public unsafe virtual int CompareSateliteTreeNode(K record1, K record2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = record1;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref record1;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(K).IsValueType)
			{
				K k2 = record2;
				intPtr2 = ((k2 is string) ? IL2CPP.ManagedStringToIl2Cpp(k2 as string) : IL2CPP.Il2CppObjectBaseToPtr(k2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref record2;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RBTree<K>.NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Abstract_Virtual_New_Int32_K_K_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0003BC24 File Offset: 0x00039E24
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 696216, RefRangeEnd = 696220, XrefRangeStart = 696215, XrefRangeEnd = 696216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RBTree(TreeAccessMethod accessMethod)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref accessMethod;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr__ctor_Protected_Void_TreeAccessMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0003BC84 File Offset: 0x00039E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696220, XrefRangeEnd = 696227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTree()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_InitTree_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0003BCC8 File Offset: 0x00039EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696227, XrefRangeEnd = 696228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreePage(RBTree<K>.TreePage page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_FreePage_Private_Void_TreePage_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0003BD24 File Offset: 0x00039F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696228, XrefRangeEnd = 696246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RBTree<K>.TreePage AllocPage(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_AllocPage_Private_TreePage_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RBTree<K>.TreePage>(intPtr3) : null;
			}
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0003BD8C File Offset: 0x00039F8C
		[CallerCount(0)]
		public unsafe void MarkPageFull(RBTree<K>.TreePage page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_MarkPageFull_Private_Void_TreePage_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0003BDE8 File Offset: 0x00039FE8
		[CallerCount(0)]
		public unsafe void MarkPageFree(RBTree<K>.TreePage page)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(page);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_MarkPageFree_Private_Void_TreePage_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0003BE44 File Offset: 0x0003A044
		[CallerCount(0)]
		public unsafe static int GetIntValueFromBitMap(uint bitMap)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bitMap;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetIntValueFromBitMap_Private_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0003BE98 File Offset: 0x0003A098
		[CallerCount(0)]
		public unsafe void FreeNode(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_FreeNode_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0003BEEC File Offset: 0x0003A0EC
		[CallerCount(0)]
		public unsafe int GetIndexOfPageWithFreeSlot(bool allocatedPage)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocatedPage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetIndexOfPageWithFreeSlot_Private_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0003BF50 File Offset: 0x0003A150
		public unsafe int Count
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 696246, RefRangeEnd = 696249, XrefRangeStart = 696246, XrefRangeEnd = 696246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x0003BFA0 File Offset: 0x0003A1A0
		public unsafe bool HasDuplicates
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 696249, RefRangeEnd = 696252, XrefRangeStart = 696249, XrefRangeEnd = 696249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_get_HasDuplicates_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0003BFF0 File Offset: 0x0003A1F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696252, XrefRangeEnd = 696258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetNewNode(K key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = key;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetNewNode_Private_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0003C098 File Offset: 0x0003A298
		[CallerCount(0)]
		public unsafe int Successor(int x_id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x_id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Successor_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0003C0FC File Offset: 0x0003A2FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696258, XrefRangeEnd = 696260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Successor(ref int nodeId, ref int mainTreeNodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &mainTreeNodeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Successor_Private_Boolean_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0003C174 File Offset: 0x0003A374
		[CallerCount(0)]
		public unsafe int Minimum(int x_id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x_id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Minimum_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0003C1D8 File Offset: 0x0003A3D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696260, XrefRangeEnd = 696264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LeftRotate(int root_id, int x_id, int mainTreeNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref root_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x_id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTreeNode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_LeftRotate_Private_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0003C260 File Offset: 0x0003A460
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696264, XrefRangeEnd = 696268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RightRotate(int root_id, int x_id, int mainTreeNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref root_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x_id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTreeNode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RightRotate_Private_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0003C2E8 File Offset: 0x0003A4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696268, XrefRangeEnd = 696284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RBInsert(int root_id, int x_id, int mainTreeNodeID, int position, bool append)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref root_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x_id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTreeNodeID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RBInsert_Private_Int32_Int32_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0003C398 File Offset: 0x0003A598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696284, RefRangeEnd = 696285, XrefRangeStart = 696284, XrefRangeEnd = 696284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateNodeKey(K currentKey, K newKey)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = currentKey;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref currentKey;
				}
				ptr2 = intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2;
			if (!typeof(K).IsValueType)
			{
				K k2 = newKey;
				intPtr2 = ((k2 is string) ? IL2CPP.ManagedStringToIl2Cpp(k2 as string) : IL2CPP.Il2CppObjectBaseToPtr(k2 as Il2CppObjectBase));
			}
			else
			{
				intPtr2 = ref newKey;
			}
			ptr3 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_UpdateNodeKey_Public_Void_K_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0003C488 File Offset: 0x0003A688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696285, RefRangeEnd = 696286, XrefRangeStart = 696285, XrefRangeEnd = 696285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe K DeleteByIndex(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_DeleteByIndex_Public_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<K>(intPtr, false, true);
			}
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0003C4E8 File Offset: 0x0003A6E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696286, RefRangeEnd = 696287, XrefRangeStart = 696286, XrefRangeEnd = 696286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RBDelete(int z_id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref z_id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RBDelete_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0003C54C File Offset: 0x0003A74C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696287, XrefRangeEnd = 696299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int RBDeleteX(int root_id, int z_id, int mainTreeNodeID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref root_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z_id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTreeNodeID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RBDeleteX_Private_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0003C5D4 File Offset: 0x0003A7D4
		[CallerCount(0)]
		public unsafe int RBDeleteFixup(int root_id, int x_id, int px_id, int mainTreeNodeID)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref root_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x_id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref px_id;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTreeNodeID;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RBDeleteFixup_Private_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0003C670 File Offset: 0x0003A870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696299, XrefRangeEnd = 696302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SearchSubTree(int root_id, K key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref root_id;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(K).IsValueType)
			{
				K k = key;
				intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref key;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SearchSubTree_Private_Int32_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x17000284 RID: 644
		public unsafe K this[int index]
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 696302, RefRangeEnd = 696305, XrefRangeStart = 696302, XrefRangeEnd = 696302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_get_Item_Public_get_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<K>(intPtr, false, true);
				}
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0003C788 File Offset: 0x0003A988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696305, XrefRangeEnd = 696310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RBTree<K>.NodePath GetNodeByKey(K key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = key;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetNodeByKey_Private_NodePath_K_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return new RBTree<K>.NodePath(intPtr2);
			}
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0003C828 File Offset: 0x0003AA28
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 696310, RefRangeEnd = 696314, XrefRangeStart = 696310, XrefRangeEnd = 696310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndexByKey(K key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = key;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref key;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetIndexByKey_Public_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0003C8D0 File Offset: 0x0003AAD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696314, RefRangeEnd = 696316, XrefRangeStart = 696314, XrefRangeEnd = 696314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetIndexByNode(int node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref node;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetIndexByNode_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0003C934 File Offset: 0x0003AB34
		[CallerCount(0)]
		public unsafe int GetIndexByNodePath(RBTree<K>.NodePath path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(path));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetIndexByNodePath_Private_Int32_NodePath_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0003C9A0 File Offset: 0x0003ABA0
		[CallerCount(0)]
		public unsafe int ComputeIndexByNode(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_ComputeIndexByNode_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0003CA04 File Offset: 0x0003AC04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696316, XrefRangeEnd = 696317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ComputeIndexWithSatelliteByNode(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_ComputeIndexWithSatelliteByNode_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0003CA68 File Offset: 0x0003AC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696317, XrefRangeEnd = 696319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RBTree<K>.NodePath GetNodeByIndex(int userIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref userIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetNodeByIndex_Private_NodePath_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RBTree<K>.NodePath(intPtr);
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0003CAC8 File Offset: 0x0003ACC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696319, XrefRangeEnd = 696321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ComputeNodeByIndex(int index, out int satelliteRootId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &satelliteRootId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_ComputeNodeByIndex_Private_Int32_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0003CB40 File Offset: 0x0003AD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696321, XrefRangeEnd = 696322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ComputeNodeByIndex(int x_id, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x_id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_ComputeNodeByIndex_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696322, RefRangeEnd = 696323, XrefRangeStart = 696322, XrefRangeEnd = 696322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Insert(K item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = item;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Insert_Public_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0003CC60 File Offset: 0x0003AE60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696322, RefRangeEnd = 696323, XrefRangeStart = 696322, XrefRangeEnd = 696323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(K item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(K).IsValueType)
				{
					K k = item;
					intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref item;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Add_Public_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0003CD08 File Offset: 0x0003AF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696323, XrefRangeEnd = 696326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0003CD60 File Offset: 0x0003AF60
		[CallerCount(0)]
		public unsafe int IndexOf(int nodeId, K item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(K).IsValueType)
			{
				K k = item;
				intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_IndexOf_Public_Int32_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0003CE18 File Offset: 0x0003B018
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696326, RefRangeEnd = 696327, XrefRangeStart = 696326, XrefRangeEnd = 696326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Insert(int position, K item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(K).IsValueType)
			{
				K k = item;
				intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Insert_Public_Int32_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0003CED0 File Offset: 0x0003B0D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696327, RefRangeEnd = 696329, XrefRangeStart = 696327, XrefRangeEnd = 696327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int InsertAt(int position, K item, bool append)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(K).IsValueType)
			{
				K k = item;
				intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref item;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref append;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_InsertAt_Public_Int32_Int32_K_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0003CF9C File Offset: 0x0003B19C
		[CallerCount(0)]
		public unsafe void RemoveAt(int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0003CFF0 File Offset: 0x0003B1F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696329, RefRangeEnd = 696330, XrefRangeStart = 696329, XrefRangeEnd = 696329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0003D034 File Offset: 0x0003B234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696330, XrefRangeEnd = 696334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Array array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_CopyTo_Public_Void_Array_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0003D0A0 File Offset: 0x0003B2A0
		[CallerCount(0)]
		public unsafe void CopyTo(Il2CppArrayBase<K> array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0003D10C File Offset: 0x0003B30C
		[CallerCount(0)]
		public unsafe void SetRight(int nodeId, int rightNodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rightNodeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetRight_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0003D174 File Offset: 0x0003B374
		[CallerCount(0)]
		public unsafe void SetLeft(int nodeId, int leftNodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref leftNodeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetLeft_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0003D1DC File Offset: 0x0003B3DC
		[CallerCount(0)]
		public unsafe void SetParent(int nodeId, int parentNodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentNodeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetParent_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0003D244 File Offset: 0x0003B444
		[CallerCount(0)]
		public unsafe void SetColor(int nodeId, RBTree<K>.NodeColor color)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetColor_Private_Void_Int32_NodeColor_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0003D2AC File Offset: 0x0003B4AC
		[CallerCount(0)]
		public unsafe void SetKey(int nodeId, K key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(K).IsValueType)
			{
				K k = key;
				intPtr = ((k is string) ? IL2CPP.ManagedStringToIl2Cpp(k as string) : IL2CPP.Il2CppObjectBaseToPtr(k as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref key;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetKey_Private_Void_Int32_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0003D358 File Offset: 0x0003B558
		[CallerCount(0)]
		public unsafe void SetNext(int nodeId, int nextNodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextNodeId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetNext_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0003D3C0 File Offset: 0x0003B5C0
		[CallerCount(0)]
		public unsafe void SetSubTreeSize(int nodeId, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SetSubTreeSize_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0003D428 File Offset: 0x0003B628
		[CallerCount(0)]
		public unsafe void IncreaseSize(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_IncreaseSize_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0003D47C File Offset: 0x0003B67C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696334, XrefRangeEnd = 696335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RecomputeSize(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_RecomputeSize_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0003D4D0 File Offset: 0x0003B6D0
		[CallerCount(0)]
		public unsafe void DecreaseSize(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_DecreaseSize_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0003D524 File Offset: 0x0003B724
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 696335, RefRangeEnd = 696344, XrefRangeStart = 696335, XrefRangeEnd = 696335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Right(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Right_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0003D588 File Offset: 0x0003B788
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 696344, RefRangeEnd = 696353, XrefRangeStart = 696344, XrefRangeEnd = 696344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Left(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Left_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0003D5EC File Offset: 0x0003B7EC
		[CallerCount(0)]
		public unsafe int Parent(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Parent_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0003D650 File Offset: 0x0003B850
		[CallerCount(0)]
		public unsafe RBTree<K>.NodeColor color(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_color_Private_NodeColor_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0003D6B4 File Offset: 0x0003B8B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 696353, RefRangeEnd = 696355, XrefRangeStart = 696353, XrefRangeEnd = 696353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Next(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Next_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0003D718 File Offset: 0x0003B918
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 696355, RefRangeEnd = 696356, XrefRangeStart = 696355, XrefRangeEnd = 696355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int SubTreeSize(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_SubTreeSize_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0003D77C File Offset: 0x0003B97C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 696356, RefRangeEnd = 696365, XrefRangeStart = 696356, XrefRangeEnd = 696356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe K Key(int nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodeId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NativeMethodInfoPtr_Key_Public_K_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<K>(intPtr, false, true);
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0003D7DC File Offset: 0x0003B9DC
		// Note: this type is marked as 'beforefieldinit'.
		static RBTree()
		{
			Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "RBTree`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr);
			RBTree<K>.NativeFieldInfoPtr__pageTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_pageTable");
			RBTree<K>.NativeFieldInfoPtr__pageTableMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_pageTableMap");
			RBTree<K>.NativeFieldInfoPtr__inUsePageCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_inUsePageCount");
			RBTree<K>.NativeFieldInfoPtr__nextFreePageLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_nextFreePageLine");
			RBTree<K>.NativeFieldInfoPtr_root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "root");
			RBTree<K>.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_version");
			RBTree<K>.NativeFieldInfoPtr__inUseNodeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_inUseNodeCount");
			RBTree<K>.NativeFieldInfoPtr__inUseSatelliteTreeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_inUseSatelliteTreeCount");
			RBTree<K>.NativeFieldInfoPtr__accessMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "_accessMethod");
			RBTree<K>.NativeMethodInfoPtr_CompareNode_Protected_Abstract_Virtual_New_Int32_K_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664881);
			RBTree<K>.NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Abstract_Virtual_New_Int32_K_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664882);
			RBTree<K>.NativeMethodInfoPtr__ctor_Protected_Void_TreeAccessMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664883);
			RBTree<K>.NativeMethodInfoPtr_InitTree_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664884);
			RBTree<K>.NativeMethodInfoPtr_FreePage_Private_Void_TreePage_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664885);
			RBTree<K>.NativeMethodInfoPtr_AllocPage_Private_TreePage_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664886);
			RBTree<K>.NativeMethodInfoPtr_MarkPageFull_Private_Void_TreePage_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664887);
			RBTree<K>.NativeMethodInfoPtr_MarkPageFree_Private_Void_TreePage_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664888);
			RBTree<K>.NativeMethodInfoPtr_GetIntValueFromBitMap_Private_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664889);
			RBTree<K>.NativeMethodInfoPtr_FreeNode_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664890);
			RBTree<K>.NativeMethodInfoPtr_GetIndexOfPageWithFreeSlot_Private_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664891);
			RBTree<K>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664892);
			RBTree<K>.NativeMethodInfoPtr_get_HasDuplicates_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664893);
			RBTree<K>.NativeMethodInfoPtr_GetNewNode_Private_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664894);
			RBTree<K>.NativeMethodInfoPtr_Successor_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664895);
			RBTree<K>.NativeMethodInfoPtr_Successor_Private_Boolean_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664896);
			RBTree<K>.NativeMethodInfoPtr_Minimum_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664897);
			RBTree<K>.NativeMethodInfoPtr_LeftRotate_Private_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664898);
			RBTree<K>.NativeMethodInfoPtr_RightRotate_Private_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664899);
			RBTree<K>.NativeMethodInfoPtr_RBInsert_Private_Int32_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664900);
			RBTree<K>.NativeMethodInfoPtr_UpdateNodeKey_Public_Void_K_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664901);
			RBTree<K>.NativeMethodInfoPtr_DeleteByIndex_Public_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664902);
			RBTree<K>.NativeMethodInfoPtr_RBDelete_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664903);
			RBTree<K>.NativeMethodInfoPtr_RBDeleteX_Private_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664904);
			RBTree<K>.NativeMethodInfoPtr_RBDeleteFixup_Private_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664905);
			RBTree<K>.NativeMethodInfoPtr_SearchSubTree_Private_Int32_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664906);
			RBTree<K>.NativeMethodInfoPtr_get_Item_Public_get_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664907);
			RBTree<K>.NativeMethodInfoPtr_GetNodeByKey_Private_NodePath_K_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664908);
			RBTree<K>.NativeMethodInfoPtr_GetIndexByKey_Public_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664909);
			RBTree<K>.NativeMethodInfoPtr_GetIndexByNode_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664910);
			RBTree<K>.NativeMethodInfoPtr_GetIndexByNodePath_Private_Int32_NodePath_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664911);
			RBTree<K>.NativeMethodInfoPtr_ComputeIndexByNode_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664912);
			RBTree<K>.NativeMethodInfoPtr_ComputeIndexWithSatelliteByNode_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664913);
			RBTree<K>.NativeMethodInfoPtr_GetNodeByIndex_Private_NodePath_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664914);
			RBTree<K>.NativeMethodInfoPtr_ComputeNodeByIndex_Private_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664915);
			RBTree<K>.NativeMethodInfoPtr_ComputeNodeByIndex_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664916);
			RBTree<K>.NativeMethodInfoPtr_Insert_Public_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664917);
			RBTree<K>.NativeMethodInfoPtr_Add_Public_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664918);
			RBTree<K>.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664919);
			RBTree<K>.NativeMethodInfoPtr_IndexOf_Public_Int32_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664920);
			RBTree<K>.NativeMethodInfoPtr_Insert_Public_Int32_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664921);
			RBTree<K>.NativeMethodInfoPtr_InsertAt_Public_Int32_Int32_K_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664922);
			RBTree<K>.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664923);
			RBTree<K>.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664924);
			RBTree<K>.NativeMethodInfoPtr_CopyTo_Public_Void_Array_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664925);
			RBTree<K>.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664926);
			RBTree<K>.NativeMethodInfoPtr_SetRight_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664927);
			RBTree<K>.NativeMethodInfoPtr_SetLeft_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664928);
			RBTree<K>.NativeMethodInfoPtr_SetParent_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664929);
			RBTree<K>.NativeMethodInfoPtr_SetColor_Private_Void_Int32_NodeColor_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664930);
			RBTree<K>.NativeMethodInfoPtr_SetKey_Private_Void_Int32_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664931);
			RBTree<K>.NativeMethodInfoPtr_SetNext_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664932);
			RBTree<K>.NativeMethodInfoPtr_SetSubTreeSize_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664933);
			RBTree<K>.NativeMethodInfoPtr_IncreaseSize_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664934);
			RBTree<K>.NativeMethodInfoPtr_RecomputeSize_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664935);
			RBTree<K>.NativeMethodInfoPtr_DecreaseSize_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664936);
			RBTree<K>.NativeMethodInfoPtr_Right_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664937);
			RBTree<K>.NativeMethodInfoPtr_Left_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664938);
			RBTree<K>.NativeMethodInfoPtr_Parent_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664939);
			RBTree<K>.NativeMethodInfoPtr_color_Private_NodeColor_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664940);
			RBTree<K>.NativeMethodInfoPtr_Next_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664941);
			RBTree<K>.NativeMethodInfoPtr_SubTreeSize_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664942);
			RBTree<K>.NativeMethodInfoPtr_Key_Public_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, 100664943);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000022B0 File Offset: 0x000004B0
		public RBTree(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x0003DDE8 File Offset: 0x0003BFE8
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x0003DE1C File Offset: 0x0003C01C
		public unsafe Il2CppReferenceArray<RBTree<K>.TreePage> _pageTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__pageTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RBTree<K>.TreePage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__pageTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x0003DE44 File Offset: 0x0003C044
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0003DE78 File Offset: 0x0003C078
		public unsafe Il2CppStructArray<int> _pageTableMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__pageTableMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__pageTableMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x0003DEA0 File Offset: 0x0003C0A0
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x0003DEC8 File Offset: 0x0003C0C8
		public unsafe int _inUsePageCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__inUsePageCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__inUsePageCount)) = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x0003DEEC File Offset: 0x0003C0EC
		// (set) Token: 0x06000A5A RID: 2650 RVA: 0x0003DF14 File Offset: 0x0003C114
		public unsafe int _nextFreePageLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__nextFreePageLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__nextFreePageLine)) = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000A5B RID: 2651 RVA: 0x0003DF38 File Offset: 0x0003C138
		// (set) Token: 0x06000A5C RID: 2652 RVA: 0x0003DF60 File Offset: 0x0003C160
		public unsafe int root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr_root);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr_root)) = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000A5D RID: 2653 RVA: 0x0003DF84 File Offset: 0x0003C184
		// (set) Token: 0x06000A5E RID: 2654 RVA: 0x0003DFAC File Offset: 0x0003C1AC
		public unsafe int _version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__version)) = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000A5F RID: 2655 RVA: 0x0003DFD0 File Offset: 0x0003C1D0
		// (set) Token: 0x06000A60 RID: 2656 RVA: 0x0003DFF8 File Offset: 0x0003C1F8
		public unsafe int _inUseNodeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__inUseNodeCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__inUseNodeCount)) = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000A61 RID: 2657 RVA: 0x0003E01C File Offset: 0x0003C21C
		// (set) Token: 0x06000A62 RID: 2658 RVA: 0x0003E044 File Offset: 0x0003C244
		public unsafe int _inUseSatelliteTreeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__inUseSatelliteTreeCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__inUseSatelliteTreeCount)) = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x0003E068 File Offset: 0x0003C268
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x0003E090 File Offset: 0x0003C290
		public unsafe TreeAccessMethod _accessMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__accessMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NativeFieldInfoPtr__accessMethod)) = value;
			}
		}

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr__pageTable;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr__pageTableMap;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeFieldInfoPtr__inUsePageCount;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeFieldInfoPtr__nextFreePageLine;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeFieldInfoPtr_root;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeFieldInfoPtr__inUseNodeCount;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeFieldInfoPtr__inUseSatelliteTreeCount;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeFieldInfoPtr__accessMethod;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_CompareNode_Protected_Abstract_Virtual_New_Int32_K_K_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_CompareSateliteTreeNode_Protected_Abstract_Virtual_New_Int32_K_K_0;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_TreeAccessMethod_0;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeMethodInfoPtr_InitTree_Private_Void_0;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeMethodInfoPtr_FreePage_Private_Void_TreePage_K_0;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeMethodInfoPtr_AllocPage_Private_TreePage_K_Int32_0;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeMethodInfoPtr_MarkPageFull_Private_Void_TreePage_K_0;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeMethodInfoPtr_MarkPageFree_Private_Void_TreePage_K_0;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeMethodInfoPtr_GetIntValueFromBitMap_Private_Static_Int32_UInt32_0;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeMethodInfoPtr_FreeNode_Private_Void_Int32_0;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexOfPageWithFreeSlot_Private_Int32_Boolean_0;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeMethodInfoPtr_get_HasDuplicates_Public_get_Boolean_0;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeMethodInfoPtr_GetNewNode_Private_Int32_K_0;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeMethodInfoPtr_Successor_Private_Int32_Int32_0;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeMethodInfoPtr_Successor_Private_Boolean_byref_Int32_byref_Int32_0;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeMethodInfoPtr_Minimum_Private_Int32_Int32_0;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_LeftRotate_Private_Int32_Int32_Int32_Int32_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr_RightRotate_Private_Int32_Int32_Int32_Int32_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_RBInsert_Private_Int32_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeMethodInfoPtr_UpdateNodeKey_Public_Void_K_K_0;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeMethodInfoPtr_DeleteByIndex_Public_K_Int32_0;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_RBDelete_Public_Int32_Int32_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_RBDeleteX_Private_Int32_Int32_Int32_Int32_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_RBDeleteFixup_Private_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_SearchSubTree_Private_Int32_Int32_K_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_K_Int32_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_GetNodeByKey_Private_NodePath_K_K_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexByKey_Public_Int32_K_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexByNode_Public_Int32_Int32_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexByNodePath_Private_Int32_NodePath_K_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_ComputeIndexByNode_Private_Int32_Int32_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_ComputeIndexWithSatelliteByNode_Private_Int32_Int32_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr_GetNodeByIndex_Private_NodePath_K_Int32_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_ComputeNodeByIndex_Private_Int32_Int32_byref_Int32_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_ComputeNodeByIndex_Private_Int32_Int32_Int32_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Int32_K_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_K_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_Int32_K_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Int32_Int32_K_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_InsertAt_Public_Int32_Int32_K_Boolean_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Array_Int32_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppArrayBase_1_K_Int32_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_SetRight_Private_Void_Int32_Int32_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_SetLeft_Private_Void_Int32_Int32_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_SetParent_Private_Void_Int32_Int32_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_SetColor_Private_Void_Int32_NodeColor_K_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr_SetKey_Private_Void_Int32_K_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_SetNext_Private_Void_Int32_Int32_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_SetSubTreeSize_Private_Void_Int32_Int32_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr_IncreaseSize_Private_Void_Int32_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_RecomputeSize_Private_Void_Int32_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_DecreaseSize_Private_Void_Int32_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_Right_Public_Int32_Int32_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_Left_Public_Int32_Int32_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_Parent_Public_Int32_Int32_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_color_Private_NodeColor_K_Int32_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Int32_Int32_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_SubTreeSize_Public_Int32_Int32_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_Key_Public_K_Int32_0;

		// Token: 0x0200007C RID: 124
		public enum NodeColor
		{
			// Token: 0x040008D7 RID: 2263
			red,
			// Token: 0x040008D8 RID: 2264
			black
		}

		// Token: 0x0200007D RID: 125
		public sealed class Node : ValueType
		{
			// Token: 0x06000A65 RID: 2661 RVA: 0x0003E0B4 File Offset: 0x0003C2B4
			// Note: this type is marked as 'beforefieldinit'.
			static Node()
			{
				Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "Node"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr);
				RBTree<K>.Node.NativeFieldInfoPtr__selfId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_selfId");
				RBTree<K>.Node.NativeFieldInfoPtr__leftId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_leftId");
				RBTree<K>.Node.NativeFieldInfoPtr__rightId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_rightId");
				RBTree<K>.Node.NativeFieldInfoPtr__parentId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_parentId");
				RBTree<K>.Node.NativeFieldInfoPtr__nextId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_nextId");
				RBTree<K>.Node.NativeFieldInfoPtr__subTreeSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_subTreeSize");
				RBTree<K>.Node.NativeFieldInfoPtr__keyOfNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_keyOfNode");
				RBTree<K>.Node.NativeFieldInfoPtr__nodeColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr, "_nodeColor");
			}

			// Token: 0x06000A66 RID: 2662 RVA: 0x0000E777 File Offset: 0x0000C977
			public Node(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000A67 RID: 2663 RVA: 0x0003E1BA File Offset: 0x0003C3BA
			public Node()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.Node>.NativeClassPtr))
			{
			}

			// Token: 0x17000285 RID: 645
			// (get) Token: 0x06000A68 RID: 2664 RVA: 0x0003E1CC File Offset: 0x0003C3CC
			// (set) Token: 0x06000A69 RID: 2665 RVA: 0x0003E1F4 File Offset: 0x0003C3F4
			public unsafe int _selfId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__selfId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__selfId)) = value;
				}
			}

			// Token: 0x17000286 RID: 646
			// (get) Token: 0x06000A6A RID: 2666 RVA: 0x0003E218 File Offset: 0x0003C418
			// (set) Token: 0x06000A6B RID: 2667 RVA: 0x0003E240 File Offset: 0x0003C440
			public unsafe int _leftId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__leftId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__leftId)) = value;
				}
			}

			// Token: 0x17000287 RID: 647
			// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0003E264 File Offset: 0x0003C464
			// (set) Token: 0x06000A6D RID: 2669 RVA: 0x0003E28C File Offset: 0x0003C48C
			public unsafe int _rightId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__rightId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__rightId)) = value;
				}
			}

			// Token: 0x17000288 RID: 648
			// (get) Token: 0x06000A6E RID: 2670 RVA: 0x0003E2B0 File Offset: 0x0003C4B0
			// (set) Token: 0x06000A6F RID: 2671 RVA: 0x0003E2D8 File Offset: 0x0003C4D8
			public unsafe int _parentId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__parentId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__parentId)) = value;
				}
			}

			// Token: 0x17000289 RID: 649
			// (get) Token: 0x06000A70 RID: 2672 RVA: 0x0003E2FC File Offset: 0x0003C4FC
			// (set) Token: 0x06000A71 RID: 2673 RVA: 0x0003E324 File Offset: 0x0003C524
			public unsafe int _nextId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__nextId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__nextId)) = value;
				}
			}

			// Token: 0x1700028A RID: 650
			// (get) Token: 0x06000A72 RID: 2674 RVA: 0x0003E348 File Offset: 0x0003C548
			// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0003E370 File Offset: 0x0003C570
			public unsafe int _subTreeSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__subTreeSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__subTreeSize)) = value;
				}
			}

			// Token: 0x1700028B RID: 651
			// (get) Token: 0x06000A74 RID: 2676 RVA: 0x0003E394 File Offset: 0x0003C594
			// (set) Token: 0x06000A75 RID: 2677 RVA: 0x0003E3C0 File Offset: 0x0003C5C0
			public unsafe K _keyOfNode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__keyOfNode);
					return IL2CPP.PointerToValueGeneric<K>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__keyOfNode);
					Type typeFromHandle = typeof(K);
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

			// Token: 0x1700028C RID: 652
			// (get) Token: 0x06000A76 RID: 2678 RVA: 0x0003E47C File Offset: 0x0003C67C
			// (set) Token: 0x06000A77 RID: 2679 RVA: 0x0003E4A4 File Offset: 0x0003C6A4
			public unsafe RBTree<K>.NodeColor _nodeColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__nodeColor);
					return *intPtr;
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.Node.NativeFieldInfoPtr__nodeColor), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RBTree<K>.NodeColor>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040008D9 RID: 2265
			private static readonly IntPtr NativeFieldInfoPtr__selfId;

			// Token: 0x040008DA RID: 2266
			private static readonly IntPtr NativeFieldInfoPtr__leftId;

			// Token: 0x040008DB RID: 2267
			private static readonly IntPtr NativeFieldInfoPtr__rightId;

			// Token: 0x040008DC RID: 2268
			private static readonly IntPtr NativeFieldInfoPtr__parentId;

			// Token: 0x040008DD RID: 2269
			private static readonly IntPtr NativeFieldInfoPtr__nextId;

			// Token: 0x040008DE RID: 2270
			private static readonly IntPtr NativeFieldInfoPtr__subTreeSize;

			// Token: 0x040008DF RID: 2271
			private static readonly IntPtr NativeFieldInfoPtr__keyOfNode;

			// Token: 0x040008E0 RID: 2272
			private static readonly IntPtr NativeFieldInfoPtr__nodeColor;
		}

		// Token: 0x0200007E RID: 126
		public sealed class NodePath : ValueType
		{
			// Token: 0x06000A78 RID: 2680 RVA: 0x0003E4D8 File Offset: 0x0003C6D8
			[CallerCount(40)]
			[CachedScanResults(RefRangeStart = 506549, RefRangeEnd = 506589, XrefRangeStart = 506549, XrefRangeEnd = 506589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NodePath(int nodeID, int mainTreeNodeID)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref nodeID;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainTreeNodeID;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.NodePath.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A79 RID: 2681 RVA: 0x0003E550 File Offset: 0x0003C750
			// Note: this type is marked as 'beforefieldinit'.
			static NodePath()
			{
				Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "NodePath"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr);
				RBTree<K>.NodePath.NativeFieldInfoPtr__nodeID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr, "_nodeID");
				RBTree<K>.NodePath.NativeFieldInfoPtr__mainTreeNodeID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr, "_mainTreeNodeID");
				RBTree<K>.NodePath.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr, 100664944);
			}

			// Token: 0x06000A7A RID: 2682 RVA: 0x0000E777 File Offset: 0x0000C977
			public NodePath(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000A7B RID: 2683 RVA: 0x0003E5F2 File Offset: 0x0003C7F2
			public NodePath()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.NodePath>.NativeClassPtr))
			{
			}

			// Token: 0x1700028D RID: 653
			// (get) Token: 0x06000A7C RID: 2684 RVA: 0x0003E604 File Offset: 0x0003C804
			// (set) Token: 0x06000A7D RID: 2685 RVA: 0x0003E62C File Offset: 0x0003C82C
			public unsafe int _nodeID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NodePath.NativeFieldInfoPtr__nodeID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NodePath.NativeFieldInfoPtr__nodeID)) = value;
				}
			}

			// Token: 0x1700028E RID: 654
			// (get) Token: 0x06000A7E RID: 2686 RVA: 0x0003E650 File Offset: 0x0003C850
			// (set) Token: 0x06000A7F RID: 2687 RVA: 0x0003E678 File Offset: 0x0003C878
			public unsafe int _mainTreeNodeID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NodePath.NativeFieldInfoPtr__mainTreeNodeID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.NodePath.NativeFieldInfoPtr__mainTreeNodeID)) = value;
				}
			}

			// Token: 0x040008E1 RID: 2273
			private static readonly IntPtr NativeFieldInfoPtr__nodeID;

			// Token: 0x040008E2 RID: 2274
			private static readonly IntPtr NativeFieldInfoPtr__mainTreeNodeID;

			// Token: 0x040008E3 RID: 2275
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_0;
		}

		// Token: 0x0200007F RID: 127
		public sealed class TreePage : Object
		{
			// Token: 0x06000A80 RID: 2688 RVA: 0x0003E69C File Offset: 0x0003C89C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696170, XrefRangeEnd = 696192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreePage(int size)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref size;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.TreePage.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A81 RID: 2689 RVA: 0x0003E6FC File Offset: 0x0003C8FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696192, XrefRangeEnd = 696193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int AllocSlot(RBTree<K> tree)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.TreePage.NativeMethodInfoPtr_AllocSlot_Internal_Int32_RBTree_1_K_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000294 RID: 660
			// (get) Token: 0x06000A82 RID: 2690 RVA: 0x0003E764 File Offset: 0x0003C964
			// (set) Token: 0x06000A83 RID: 2691 RVA: 0x0003E7B4 File Offset: 0x0003C9B4
			public unsafe int InUseCount
			{
				[CallerCount(16)]
				[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.TreePage.NativeMethodInfoPtr_get_InUseCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.TreePage.NativeMethodInfoPtr_set_InUseCount_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x06000A84 RID: 2692 RVA: 0x0003E808 File Offset: 0x0003CA08
			// (set) Token: 0x06000A85 RID: 2693 RVA: 0x0003E858 File Offset: 0x0003CA58
			public unsafe int PageId
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.TreePage.NativeMethodInfoPtr_get_PageId_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.TreePage.NativeMethodInfoPtr_set_PageId_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000A86 RID: 2694 RVA: 0x0003E8AC File Offset: 0x0003CAAC
			// Note: this type is marked as 'beforefieldinit'.
			static TreePage()
			{
				Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "TreePage"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr);
				RBTree<K>.TreePage.NativeFieldInfoPtr__slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, "_slots");
				RBTree<K>.TreePage.NativeFieldInfoPtr__slotMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, "_slotMap");
				RBTree<K>.TreePage.NativeFieldInfoPtr__inUseCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, "_inUseCount");
				RBTree<K>.TreePage.NativeFieldInfoPtr__pageId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, "_pageId");
				RBTree<K>.TreePage.NativeFieldInfoPtr__nextFreeSlotLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, "_nextFreeSlotLine");
				RBTree<K>.TreePage.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, 100664945);
				RBTree<K>.TreePage.NativeMethodInfoPtr_AllocSlot_Internal_Int32_RBTree_1_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, 100664946);
				RBTree<K>.TreePage.NativeMethodInfoPtr_get_InUseCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, 100664947);
				RBTree<K>.TreePage.NativeMethodInfoPtr_set_InUseCount_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, 100664948);
				RBTree<K>.TreePage.NativeMethodInfoPtr_get_PageId_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, 100664949);
				RBTree<K>.TreePage.NativeMethodInfoPtr_set_PageId_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.TreePage>.NativeClassPtr, 100664950);
			}

			// Token: 0x06000A87 RID: 2695 RVA: 0x000022B0 File Offset: 0x000004B0
			public TreePage(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700028F RID: 655
			// (get) Token: 0x06000A88 RID: 2696 RVA: 0x0003E9F0 File Offset: 0x0003CBF0
			// (set) Token: 0x06000A89 RID: 2697 RVA: 0x0003EA24 File Offset: 0x0003CC24
			public unsafe Il2CppReferenceArray<RBTree<K>.Node> _slots
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__slots);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RBTree<K>.Node>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__slots), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000290 RID: 656
			// (get) Token: 0x06000A8A RID: 2698 RVA: 0x0003EA4C File Offset: 0x0003CC4C
			// (set) Token: 0x06000A8B RID: 2699 RVA: 0x0003EA80 File Offset: 0x0003CC80
			public unsafe Il2CppStructArray<int> _slotMap
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__slotMap);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__slotMap), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000291 RID: 657
			// (get) Token: 0x06000A8C RID: 2700 RVA: 0x0003EAA8 File Offset: 0x0003CCA8
			// (set) Token: 0x06000A8D RID: 2701 RVA: 0x0003EAD0 File Offset: 0x0003CCD0
			public unsafe int _inUseCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__inUseCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__inUseCount)) = value;
				}
			}

			// Token: 0x17000292 RID: 658
			// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0003EAF4 File Offset: 0x0003CCF4
			// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0003EB1C File Offset: 0x0003CD1C
			public unsafe int _pageId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__pageId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__pageId)) = value;
				}
			}

			// Token: 0x17000293 RID: 659
			// (get) Token: 0x06000A90 RID: 2704 RVA: 0x0003EB40 File Offset: 0x0003CD40
			// (set) Token: 0x06000A91 RID: 2705 RVA: 0x0003EB68 File Offset: 0x0003CD68
			public unsafe int _nextFreeSlotLine
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__nextFreeSlotLine);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.TreePage.NativeFieldInfoPtr__nextFreeSlotLine)) = value;
				}
			}

			// Token: 0x040008E4 RID: 2276
			private static readonly IntPtr NativeFieldInfoPtr__slots;

			// Token: 0x040008E5 RID: 2277
			private static readonly IntPtr NativeFieldInfoPtr__slotMap;

			// Token: 0x040008E6 RID: 2278
			private static readonly IntPtr NativeFieldInfoPtr__inUseCount;

			// Token: 0x040008E7 RID: 2279
			private static readonly IntPtr NativeFieldInfoPtr__pageId;

			// Token: 0x040008E8 RID: 2280
			private static readonly IntPtr NativeFieldInfoPtr__nextFreeSlotLine;

			// Token: 0x040008E9 RID: 2281
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x040008EA RID: 2282
			private static readonly IntPtr NativeMethodInfoPtr_AllocSlot_Internal_Int32_RBTree_1_K_0;

			// Token: 0x040008EB RID: 2283
			private static readonly IntPtr NativeMethodInfoPtr_get_InUseCount_Internal_get_Int32_0;

			// Token: 0x040008EC RID: 2284
			private static readonly IntPtr NativeMethodInfoPtr_set_InUseCount_Internal_set_Void_Int32_0;

			// Token: 0x040008ED RID: 2285
			private static readonly IntPtr NativeMethodInfoPtr_get_PageId_Internal_get_Int32_0;

			// Token: 0x040008EE RID: 2286
			private static readonly IntPtr NativeMethodInfoPtr_set_PageId_Internal_set_Void_Int32_0;
		}

		// Token: 0x02000080 RID: 128
		public sealed class RBTreeEnumerator : ValueType
		{
			// Token: 0x06000A92 RID: 2706 RVA: 0x0003EB8C File Offset: 0x0003CD8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696193, XrefRangeEnd = 696194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RBTreeEnumerator(RBTree<K> tree)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_RBTree_1_K_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000A93 RID: 2707 RVA: 0x0003EBF4 File Offset: 0x0003CDF4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 696198, RefRangeEnd = 696200, XrefRangeStart = 696194, XrefRangeEnd = 696198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RBTreeEnumerator(RBTree<K> tree, int position)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_RBTree_1_K_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A94 RID: 2708 RVA: 0x0003EC70 File Offset: 0x0003CE70
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A95 RID: 2709 RVA: 0x0003ECB8 File Offset: 0x0003CEB8
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 696204, RefRangeEnd = 696211, XrefRangeStart = 696200, XrefRangeEnd = 696204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700029B RID: 667
			// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0003ED10 File Offset: 0x0003CF10
			public unsafe K Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_K_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<K>(intPtr, false, true);
				}
			}

			// Token: 0x1700029C RID: 668
			// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0003ED64 File Offset: 0x0003CF64
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 696211, XrefRangeEnd = 696215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000A98 RID: 2712 RVA: 0x0003EDC0 File Offset: 0x0003CFC0
			[CallerCount(0)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A99 RID: 2713 RVA: 0x0003EE08 File Offset: 0x0003D008
			// Note: this type is marked as 'beforefieldinit'.
			static RBTreeEnumerator()
			{
				Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RBTree<K>>.NativeClassPtr, "RBTreeEnumerator"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<K>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr);
				RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__tree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, "_tree");
				RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, "_version");
				RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, "_index");
				RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__mainTreeNodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, "_mainTreeNodeId");
				RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, "_current");
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_RBTree_1_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664951);
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr__ctor_Internal_Void_RBTree_1_K_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664952);
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664953);
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664954);
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_K_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664955);
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664956);
				RBTree<K>.RBTreeEnumerator.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr, 100664957);
			}

			// Token: 0x06000A9A RID: 2714 RVA: 0x0000E777 File Offset: 0x0000C977
			public RBTreeEnumerator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000A9B RID: 2715 RVA: 0x0003EF5E File Offset: 0x0003D15E
			public RBTreeEnumerator()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RBTree<K>.RBTreeEnumerator>.NativeClassPtr))
			{
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x06000A9C RID: 2716 RVA: 0x0003EF70 File Offset: 0x0003D170
			// (set) Token: 0x06000A9D RID: 2717 RVA: 0x0003EFA4 File Offset: 0x0003D1A4
			public unsafe RBTree<K> _tree
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__tree);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RBTree<K>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__tree), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x06000A9E RID: 2718 RVA: 0x0003EFCC File Offset: 0x0003D1CC
			// (set) Token: 0x06000A9F RID: 2719 RVA: 0x0003EFF4 File Offset: 0x0003D1F4
			public unsafe int _version
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__version);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__version)) = value;
				}
			}

			// Token: 0x17000298 RID: 664
			// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x0003F018 File Offset: 0x0003D218
			// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x0003F040 File Offset: 0x0003D240
			public unsafe int _index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__index)) = value;
				}
			}

			// Token: 0x17000299 RID: 665
			// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x0003F064 File Offset: 0x0003D264
			// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x0003F08C File Offset: 0x0003D28C
			public unsafe int _mainTreeNodeId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__mainTreeNodeId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__mainTreeNodeId)) = value;
				}
			}

			// Token: 0x1700029A RID: 666
			// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x0003F0B0 File Offset: 0x0003D2B0
			// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x0003F0DC File Offset: 0x0003D2DC
			public unsafe K _current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__current);
					return IL2CPP.PointerToValueGeneric<K>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RBTree<K>.RBTreeEnumerator.NativeFieldInfoPtr__current);
					Type typeFromHandle = typeof(K);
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

			// Token: 0x040008EF RID: 2287
			private static readonly IntPtr NativeFieldInfoPtr__tree;

			// Token: 0x040008F0 RID: 2288
			private static readonly IntPtr NativeFieldInfoPtr__version;

			// Token: 0x040008F1 RID: 2289
			private static readonly IntPtr NativeFieldInfoPtr__index;

			// Token: 0x040008F2 RID: 2290
			private static readonly IntPtr NativeFieldInfoPtr__mainTreeNodeId;

			// Token: 0x040008F3 RID: 2291
			private static readonly IntPtr NativeFieldInfoPtr__current;

			// Token: 0x040008F4 RID: 2292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RBTree_1_K_0;

			// Token: 0x040008F5 RID: 2293
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RBTree_1_K_Int32_0;

			// Token: 0x040008F6 RID: 2294
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x040008F7 RID: 2295
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Virtual_Final_New_Boolean_0;

			// Token: 0x040008F8 RID: 2296
			private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Virtual_Final_New_get_K_0;

			// Token: 0x040008F9 RID: 2297
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040008FA RID: 2298
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;
		}
	}
}
