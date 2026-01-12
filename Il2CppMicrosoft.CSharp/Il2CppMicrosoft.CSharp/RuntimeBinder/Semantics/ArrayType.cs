using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000BC RID: 188
	public sealed class ArrayType : CType
	{
		// Token: 0x0600097D RID: 2429 RVA: 0x00038F78 File Offset: 0x00037178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974532, XrefRangeEnd = 974534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ArrayType(CType elementType, int rank, bool isSZArray)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ArrayType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rank;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSZArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr__ctor_Public_Void_CType_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00039000 File Offset: 0x00037200
		public unsafe int Rank
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_Rank_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x00039050 File Offset: 0x00037250
		public unsafe bool IsSZArray
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_IsSZArray_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x000390A0 File Offset: 0x000372A0
		public unsafe CType ElementType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_ElementType_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x000390F8 File Offset: 0x000372F8
		public unsafe CType BaseElementType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 974537, RefRangeEnd = 974538, XrefRangeStart = 974534, XrefRangeEnd = 974537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_BaseElementType_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00039150 File Offset: 0x00037350
		public unsafe override bool IsReferenceType
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000391A0 File Offset: 0x000373A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974538, XrefRangeEnd = 974543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsUnsafe()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_IsUnsafe_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000391F0 File Offset: 0x000373F0
		public unsafe override Type AssociatedSystemType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974543, XrefRangeEnd = 974544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x00039248 File Offset: 0x00037448
		public unsafe override CType BaseOrParameterOrElementType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x000392A0 File Offset: 0x000374A0
		public unsafe override EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000987 RID: 2439 RVA: 0x000392F0 File Offset: 0x000374F0
		public unsafe override ConstValKind ConstValKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00039340 File Offset: 0x00037540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974544, XrefRangeEnd = 974545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override AggregateType GetAts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ArrayType.NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00039398 File Offset: 0x00037598
		// Note: this type is marked as 'beforefieldinit'.
		static ArrayType()
		{
			Il2CppClassPointerStore<ArrayType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ArrayType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ArrayType>.NativeClassPtr);
			ArrayType.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, "<Rank>k__BackingField");
			ArrayType.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, "<IsSZArray>k__BackingField");
			ArrayType.NativeFieldInfoPtr_field_Private_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, "<ElementType>k__BackingField");
			ArrayType.NativeMethodInfoPtr__ctor_Public_Void_CType_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664625);
			ArrayType.NativeMethodInfoPtr_get_Rank_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664626);
			ArrayType.NativeMethodInfoPtr_get_IsSZArray_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664627);
			ArrayType.NativeMethodInfoPtr_get_ElementType_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664628);
			ArrayType.NativeMethodInfoPtr_get_BaseElementType_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664629);
			ArrayType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664630);
			ArrayType.NativeMethodInfoPtr_IsUnsafe_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664631);
			ArrayType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664632);
			ArrayType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664633);
			ArrayType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664634);
			ArrayType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664635);
			ArrayType.NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ArrayType>.NativeClassPtr, 100664636);
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00038470 File Offset: 0x00036670
		public ArrayType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x000394F4 File Offset: 0x000376F4
		// (set) Token: 0x0600098C RID: 2444 RVA: 0x0003951C File Offset: 0x0003771C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayType.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayType.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00039540 File Offset: 0x00037740
		// (set) Token: 0x0600098E RID: 2446 RVA: 0x00039568 File Offset: 0x00037768
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayType.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayType.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0003958C File Offset: 0x0003778C
		// (set) Token: 0x06000990 RID: 2448 RVA: 0x000395C0 File Offset: 0x000377C0
		public unsafe CType field_Private_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayType.NativeFieldInfoPtr_field_Private_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ArrayType.NativeFieldInfoPtr_field_Private_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A00 RID: 2560
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000A01 RID: 2561
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000A02 RID: 2562
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CType_0;

		// Token: 0x04000A03 RID: 2563
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_Int32_Boolean_0;

		// Token: 0x04000A04 RID: 2564
		private static readonly IntPtr NativeMethodInfoPtr_get_Rank_Public_get_Int32_0;

		// Token: 0x04000A05 RID: 2565
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSZArray_Public_get_Boolean_0;

		// Token: 0x04000A06 RID: 2566
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementType_Public_get_CType_0;

		// Token: 0x04000A07 RID: 2567
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseElementType_Public_get_CType_0;

		// Token: 0x04000A08 RID: 2568
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000A09 RID: 2569
		private static readonly IntPtr NativeMethodInfoPtr_IsUnsafe_Public_Virtual_Boolean_0;

		// Token: 0x04000A0A RID: 2570
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0;

		// Token: 0x04000A0B RID: 2571
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0;

		// Token: 0x04000A0C RID: 2572
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

		// Token: 0x04000A0D RID: 2573
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0;

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0;
	}
}
