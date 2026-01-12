using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x0200033E RID: 830
	public class BestFitAllocator : Object
	{
		// Token: 0x06002C45 RID: 11333 RVA: 0x000CEC00 File Offset: 0x000CCE00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 670034, RefRangeEnd = 670040, XrefRangeStart = 670009, XrefRangeEnd = 670034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BestFitAllocator(uint size)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x000CEC60 File Offset: 0x000CCE60
		public unsafe uint totalSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_get_totalSize_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06002C47 RID: 11335 RVA: 0x000CECB0 File Offset: 0x000CCEB0
		public unsafe uint highWatermark
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 670040, RefRangeEnd = 670041, XrefRangeStart = 670040, XrefRangeEnd = 670040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_get_highWatermark_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x000CED00 File Offset: 0x000CCF00
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 670071, RefRangeEnd = 670077, XrefRangeStart = 670041, XrefRangeEnd = 670071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Alloc Allocate(uint size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_Allocate_Public_Alloc_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Alloc(intPtr);
			}
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x000CED60 File Offset: 0x000CCF60
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 670099, RefRangeEnd = 670108, XrefRangeStart = 670077, XrefRangeEnd = 670099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Free(Alloc alloc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(alloc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_Free_Public_Void_Alloc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x000CEDC0 File Offset: 0x000CCFC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 670120, RefRangeEnd = 670122, XrefRangeStart = 670108, XrefRangeEnd = 670120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BestFitAllocator.Block CoalesceBlockWithPrevious(BestFitAllocator.Block block)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_CoalesceBlockWithPrevious_Private_Block_Block_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr3) : null;
			}
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x000CEE30 File Offset: 0x000CD030
		[CallerCount(0)]
		public unsafe BestFitAllocator.Block BestFitFindAvailableBlock(uint size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_BestFitFindAvailableBlock_Private_Block_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr3) : null;
			}
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x000CEE98 File Offset: 0x000CD098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670122, XrefRangeEnd = 670137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SplitBlock(BestFitAllocator.Block block, uint size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.NativeMethodInfoPtr_SplitBlock_Private_Void_Block_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x000CEF04 File Offset: 0x000CD104
		// Note: this type is marked as 'beforefieldinit'.
		static BestFitAllocator()
		{
			Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "BestFitAllocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr);
			BestFitAllocator.NativeFieldInfoPtr_field_Private_UInt32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "<totalSize>k__BackingField");
			BestFitAllocator.NativeFieldInfoPtr_m_FirstBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "m_FirstBlock");
			BestFitAllocator.NativeFieldInfoPtr_m_FirstAvailableBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "m_FirstAvailableBlock");
			BestFitAllocator.NativeFieldInfoPtr_m_BlockPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "m_BlockPool");
			BestFitAllocator.NativeFieldInfoPtr_m_HighWatermark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "m_HighWatermark");
			BestFitAllocator.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668272);
			BestFitAllocator.NativeMethodInfoPtr_get_totalSize_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668273);
			BestFitAllocator.NativeMethodInfoPtr_get_highWatermark_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668274);
			BestFitAllocator.NativeMethodInfoPtr_Allocate_Public_Alloc_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668275);
			BestFitAllocator.NativeMethodInfoPtr_Free_Public_Void_Alloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668276);
			BestFitAllocator.NativeMethodInfoPtr_CoalesceBlockWithPrevious_Private_Block_Block_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668277);
			BestFitAllocator.NativeMethodInfoPtr_BestFitFindAvailableBlock_Private_Block_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668278);
			BestFitAllocator.NativeMethodInfoPtr_SplitBlock_Private_Void_Block_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, 100668279);
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x000022B4 File Offset: 0x000004B4
		public BestFitAllocator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06002C4F RID: 11343 RVA: 0x000CF038 File Offset: 0x000CD238
		// (set) Token: 0x06002C50 RID: 11344 RVA: 0x000CF060 File Offset: 0x000CD260
		public unsafe uint field_Private_UInt32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_field_Private_UInt32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_field_Private_UInt32_0)) = value;
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x000CF084 File Offset: 0x000CD284
		// (set) Token: 0x06002C52 RID: 11346 RVA: 0x000CF0B8 File Offset: 0x000CD2B8
		public unsafe BestFitAllocator.Block m_FirstBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_FirstBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_FirstBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x000CF0E0 File Offset: 0x000CD2E0
		// (set) Token: 0x06002C54 RID: 11348 RVA: 0x000CF114 File Offset: 0x000CD314
		public unsafe BestFitAllocator.Block m_FirstAvailableBlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_FirstAvailableBlock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_FirstAvailableBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x000CF13C File Offset: 0x000CD33C
		// (set) Token: 0x06002C56 RID: 11350 RVA: 0x000CF170 File Offset: 0x000CD370
		public unsafe BestFitAllocator.BlockPool m_BlockPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_BlockPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.BlockPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_BlockPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x000CF198 File Offset: 0x000CD398
		// (set) Token: 0x06002C58 RID: 11352 RVA: 0x000CF1C0 File Offset: 0x000CD3C0
		public unsafe uint m_HighWatermark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_HighWatermark);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.NativeFieldInfoPtr_m_HighWatermark)) = value;
			}
		}

		// Token: 0x04001EE1 RID: 7905
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt32_0;

		// Token: 0x04001EE2 RID: 7906
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstBlock;

		// Token: 0x04001EE3 RID: 7907
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstAvailableBlock;

		// Token: 0x04001EE4 RID: 7908
		private static readonly IntPtr NativeFieldInfoPtr_m_BlockPool;

		// Token: 0x04001EE5 RID: 7909
		private static readonly IntPtr NativeFieldInfoPtr_m_HighWatermark;

		// Token: 0x04001EE6 RID: 7910
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_0;

		// Token: 0x04001EE7 RID: 7911
		private static readonly IntPtr NativeMethodInfoPtr_get_totalSize_Public_get_UInt32_0;

		// Token: 0x04001EE8 RID: 7912
		private static readonly IntPtr NativeMethodInfoPtr_get_highWatermark_Public_get_UInt32_0;

		// Token: 0x04001EE9 RID: 7913
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Public_Alloc_UInt32_0;

		// Token: 0x04001EEA RID: 7914
		private static readonly IntPtr NativeMethodInfoPtr_Free_Public_Void_Alloc_0;

		// Token: 0x04001EEB RID: 7915
		private static readonly IntPtr NativeMethodInfoPtr_CoalesceBlockWithPrevious_Private_Block_Block_0;

		// Token: 0x04001EEC RID: 7916
		private static readonly IntPtr NativeMethodInfoPtr_BestFitFindAvailableBlock_Private_Block_UInt32_0;

		// Token: 0x04001EED RID: 7917
		private static readonly IntPtr NativeMethodInfoPtr_SplitBlock_Private_Void_Block_UInt32_0;

		// Token: 0x0200033F RID: 831
		public class BlockPool : LinkedPool<BestFitAllocator.Block>
		{
			// Token: 0x06002C59 RID: 11353 RVA: 0x000CF1E4 File Offset: 0x000CD3E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669985, XrefRangeEnd = 669991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static BestFitAllocator.Block CreateBlock()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.BlockPool.NativeMethodInfoPtr_CreateBlock_Private_Static_Block_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr3) : null;
			}

			// Token: 0x06002C5A RID: 11354 RVA: 0x000CF22C File Offset: 0x000CD42C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ResetBlock(BestFitAllocator.Block block)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(block);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.BlockPool.NativeMethodInfoPtr_ResetBlock_Private_Static_Void_Block_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002C5B RID: 11355 RVA: 0x000CF278 File Offset: 0x000CD478
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 669991, XrefRangeEnd = 670006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BlockPool()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestFitAllocator.BlockPool>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.BlockPool.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C5C RID: 11356 RVA: 0x000CF2C4 File Offset: 0x000CD4C4
			// Note: this type is marked as 'beforefieldinit'.
			static BlockPool()
			{
				Il2CppClassPointerStore<BestFitAllocator.BlockPool>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "BlockPool");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BestFitAllocator.BlockPool>.NativeClassPtr);
				BestFitAllocator.BlockPool.NativeMethodInfoPtr_CreateBlock_Private_Static_Block_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator.BlockPool>.NativeClassPtr, 100668280);
				BestFitAllocator.BlockPool.NativeMethodInfoPtr_ResetBlock_Private_Static_Void_Block_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator.BlockPool>.NativeClassPtr, 100668281);
				BestFitAllocator.BlockPool.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator.BlockPool>.NativeClassPtr, 100668282);
			}

			// Token: 0x06002C5D RID: 11357 RVA: 0x000CF32B File Offset: 0x000CD52B
			public BlockPool(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001EEE RID: 7918
			private static readonly IntPtr NativeMethodInfoPtr_CreateBlock_Private_Static_Block_0;

			// Token: 0x04001EEF RID: 7919
			private static readonly IntPtr NativeMethodInfoPtr_ResetBlock_Private_Static_Void_Block_0;

			// Token: 0x04001EF0 RID: 7920
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000340 RID: 832
		public class Block : LinkedPoolItem<BestFitAllocator.Block>
		{
			// Token: 0x17000DF1 RID: 3569
			// (get) Token: 0x06002C5E RID: 11358 RVA: 0x000CF334 File Offset: 0x000CD534
			public unsafe uint size
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.Block.NativeMethodInfoPtr_get_size_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002C5F RID: 11359 RVA: 0x000CF384 File Offset: 0x000CD584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 670006, XrefRangeEnd = 670009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Block()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BestFitAllocator.Block.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002C60 RID: 11360 RVA: 0x000CF3D0 File Offset: 0x000CD5D0
			// Note: this type is marked as 'beforefieldinit'.
			static Block()
			{
				Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BestFitAllocator>.NativeClassPtr, "Block");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr);
				BestFitAllocator.Block.NativeFieldInfoPtr_start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "start");
				BestFitAllocator.Block.NativeFieldInfoPtr_end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "end");
				BestFitAllocator.Block.NativeFieldInfoPtr_prev = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "prev");
				BestFitAllocator.Block.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "next");
				BestFitAllocator.Block.NativeFieldInfoPtr_prevAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "prevAvailable");
				BestFitAllocator.Block.NativeFieldInfoPtr_nextAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "nextAvailable");
				BestFitAllocator.Block.NativeFieldInfoPtr_allocated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, "allocated");
				BestFitAllocator.Block.NativeMethodInfoPtr_get_size_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, 100668283);
				BestFitAllocator.Block.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BestFitAllocator.Block>.NativeClassPtr, 100668284);
			}

			// Token: 0x06002C61 RID: 11361 RVA: 0x000CF4AF File Offset: 0x000CD6AF
			public Block(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000DEA RID: 3562
			// (get) Token: 0x06002C62 RID: 11362 RVA: 0x000CF4B8 File Offset: 0x000CD6B8
			// (set) Token: 0x06002C63 RID: 11363 RVA: 0x000CF4E0 File Offset: 0x000CD6E0
			public unsafe uint start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_start)) = value;
				}
			}

			// Token: 0x17000DEB RID: 3563
			// (get) Token: 0x06002C64 RID: 11364 RVA: 0x000CF504 File Offset: 0x000CD704
			// (set) Token: 0x06002C65 RID: 11365 RVA: 0x000CF52C File Offset: 0x000CD72C
			public unsafe uint end
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_end);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_end)) = value;
				}
			}

			// Token: 0x17000DEC RID: 3564
			// (get) Token: 0x06002C66 RID: 11366 RVA: 0x000CF550 File Offset: 0x000CD750
			// (set) Token: 0x06002C67 RID: 11367 RVA: 0x000CF584 File Offset: 0x000CD784
			public unsafe BestFitAllocator.Block prev
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_prev);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_prev), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DED RID: 3565
			// (get) Token: 0x06002C68 RID: 11368 RVA: 0x000CF5AC File Offset: 0x000CD7AC
			// (set) Token: 0x06002C69 RID: 11369 RVA: 0x000CF5E0 File Offset: 0x000CD7E0
			public unsafe BestFitAllocator.Block next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DEE RID: 3566
			// (get) Token: 0x06002C6A RID: 11370 RVA: 0x000CF608 File Offset: 0x000CD808
			// (set) Token: 0x06002C6B RID: 11371 RVA: 0x000CF63C File Offset: 0x000CD83C
			public unsafe BestFitAllocator.Block prevAvailable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_prevAvailable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_prevAvailable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DEF RID: 3567
			// (get) Token: 0x06002C6C RID: 11372 RVA: 0x000CF664 File Offset: 0x000CD864
			// (set) Token: 0x06002C6D RID: 11373 RVA: 0x000CF698 File Offset: 0x000CD898
			public unsafe BestFitAllocator.Block nextAvailable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_nextAvailable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BestFitAllocator.Block>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_nextAvailable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000DF0 RID: 3568
			// (get) Token: 0x06002C6E RID: 11374 RVA: 0x000CF6C0 File Offset: 0x000CD8C0
			// (set) Token: 0x06002C6F RID: 11375 RVA: 0x000CF6E8 File Offset: 0x000CD8E8
			public unsafe bool allocated
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_allocated);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BestFitAllocator.Block.NativeFieldInfoPtr_allocated)) = value;
				}
			}

			// Token: 0x04001EF1 RID: 7921
			private static readonly IntPtr NativeFieldInfoPtr_start;

			// Token: 0x04001EF2 RID: 7922
			private static readonly IntPtr NativeFieldInfoPtr_end;

			// Token: 0x04001EF3 RID: 7923
			private static readonly IntPtr NativeFieldInfoPtr_prev;

			// Token: 0x04001EF4 RID: 7924
			private static readonly IntPtr NativeFieldInfoPtr_next;

			// Token: 0x04001EF5 RID: 7925
			private static readonly IntPtr NativeFieldInfoPtr_prevAvailable;

			// Token: 0x04001EF6 RID: 7926
			private static readonly IntPtr NativeFieldInfoPtr_nextAvailable;

			// Token: 0x04001EF7 RID: 7927
			private static readonly IntPtr NativeFieldInfoPtr_allocated;

			// Token: 0x04001EF8 RID: 7928
			private static readonly IntPtr NativeMethodInfoPtr_get_size_Public_get_UInt32_0;

			// Token: 0x04001EF9 RID: 7929
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
