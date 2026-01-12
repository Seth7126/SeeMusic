using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml.Schema
{
	// Token: 0x0200016E RID: 366
	public sealed class LeafRangeNode : LeafNode
	{
		// Token: 0x06001C4E RID: 7246 RVA: 0x0009C494 File Offset: 0x0009A694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524042, XrefRangeEnd = 524043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LeafRangeNode(Decimal min, Decimal max)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr__ctor_Public_Void_Decimal_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x0009C504 File Offset: 0x0009A704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 524043, XrefRangeEnd = 524044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LeafRangeNode(int pos, Decimal min, Decimal max)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_Decimal_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06001C50 RID: 7248 RVA: 0x0009C588 File Offset: 0x0009A788
		public unsafe Decimal Max
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr_get_Max_Public_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06001C51 RID: 7249 RVA: 0x0009C5D8 File Offset: 0x0009A7D8
		public unsafe Decimal Min
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr_get_Min_Public_get_Decimal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x0009C628 File Offset: 0x0009A828
		// (set) Token: 0x06001C53 RID: 7251 RVA: 0x0009C680 File Offset: 0x0009A880
		public unsafe BitSet NextIteration
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr_get_NextIteration_Public_get_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr_set_NextIteration_Public_set_Void_BitSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x0009C6DC File Offset: 0x0009A8DC
		public unsafe override bool IsRangeNode
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr_get_IsRangeNode_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x0009C72C File Offset: 0x0009A92C
		[CallerCount(0)]
		public unsafe override void ExpandTree(InteriorNode parent, SymbolsDictionary symbols, Positions positions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symbols);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(positions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeafRangeNode.NativeMethodInfoPtr_ExpandTree_Public_Virtual_Void_InteriorNode_SymbolsDictionary_Positions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x0009C7B8 File Offset: 0x0009A9B8
		// Note: this type is marked as 'beforefieldinit'.
		static LeafRangeNode()
		{
			Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml.Schema", "LeafRangeNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr);
			LeafRangeNode.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, "min");
			LeafRangeNode.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, "max");
			LeafRangeNode.NativeFieldInfoPtr_nextIteration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, "nextIteration");
			LeafRangeNode.NativeMethodInfoPtr__ctor_Public_Void_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667222);
			LeafRangeNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667223);
			LeafRangeNode.NativeMethodInfoPtr_get_Max_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667224);
			LeafRangeNode.NativeMethodInfoPtr_get_Min_Public_get_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667225);
			LeafRangeNode.NativeMethodInfoPtr_get_NextIteration_Public_get_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667226);
			LeafRangeNode.NativeMethodInfoPtr_set_NextIteration_Public_set_Void_BitSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667227);
			LeafRangeNode.NativeMethodInfoPtr_get_IsRangeNode_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667228);
			LeafRangeNode.NativeMethodInfoPtr_ExpandTree_Public_Virtual_Void_InteriorNode_SymbolsDictionary_Positions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeafRangeNode>.NativeClassPtr, 100667229);
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x0009C8C4 File Offset: 0x0009AAC4
		public LeafRangeNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x0009C8D0 File Offset: 0x0009AAD0
		// (set) Token: 0x06001C59 RID: 7257 RVA: 0x0009C8F8 File Offset: 0x0009AAF8
		public unsafe Decimal min
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeafRangeNode.NativeFieldInfoPtr_min);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeafRangeNode.NativeFieldInfoPtr_min)) = value;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x0009C91C File Offset: 0x0009AB1C
		// (set) Token: 0x06001C5B RID: 7259 RVA: 0x0009C944 File Offset: 0x0009AB44
		public unsafe Decimal max
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeafRangeNode.NativeFieldInfoPtr_max);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeafRangeNode.NativeFieldInfoPtr_max)) = value;
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x0009C968 File Offset: 0x0009AB68
		// (set) Token: 0x06001C5D RID: 7261 RVA: 0x0009C99C File Offset: 0x0009AB9C
		public unsafe BitSet nextIteration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeafRangeNode.NativeFieldInfoPtr_nextIteration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LeafRangeNode.NativeFieldInfoPtr_nextIteration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040016B6 RID: 5814
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x040016B7 RID: 5815
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x040016B8 RID: 5816
		private static readonly IntPtr NativeFieldInfoPtr_nextIteration;

		// Token: 0x040016B9 RID: 5817
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Decimal_Decimal_0;

		// Token: 0x040016BA RID: 5818
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Decimal_Decimal_0;

		// Token: 0x040016BB RID: 5819
		private static readonly IntPtr NativeMethodInfoPtr_get_Max_Public_get_Decimal_0;

		// Token: 0x040016BC RID: 5820
		private static readonly IntPtr NativeMethodInfoPtr_get_Min_Public_get_Decimal_0;

		// Token: 0x040016BD RID: 5821
		private static readonly IntPtr NativeMethodInfoPtr_get_NextIteration_Public_get_BitSet_0;

		// Token: 0x040016BE RID: 5822
		private static readonly IntPtr NativeMethodInfoPtr_set_NextIteration_Public_set_Void_BitSet_0;

		// Token: 0x040016BF RID: 5823
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRangeNode_Public_Virtual_get_Boolean_0;

		// Token: 0x040016C0 RID: 5824
		private static readonly IntPtr NativeMethodInfoPtr_ExpandTree_Public_Virtual_Void_InteriorNode_SymbolsDictionary_Positions_0;
	}
}
