using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000BF RID: 191
	public sealed class NullableType : CType
	{
		// Token: 0x0600099E RID: 2462 RVA: 0x000398DC File Offset: 0x00037ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974547, XrefRangeEnd = 974549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullableType(CType underlyingType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullableType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr__ctor_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00039940 File Offset: 0x00037B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974549, XrefRangeEnd = 974570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override AggregateType GetAts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00039998 File Offset: 0x00037B98
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override CType StripNubs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_StripNubs_Public_Virtual_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000399F0 File Offset: 0x00037BF0
		[CallerCount(0)]
		public unsafe override CType StripNubs(out bool wasNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &wasNullable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_StripNubs_Public_Virtual_CType_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00039A5C File Offset: 0x00037C5C
		public unsafe CType UnderlyingType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_UnderlyingType_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00039AB4 File Offset: 0x00037CB4
		public unsafe override bool IsValueType
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00039B04 File Offset: 0x00037D04
		public unsafe override bool IsStructType
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_IsStructType_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00039B54 File Offset: 0x00037D54
		public unsafe override Type AssociatedSystemType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974570, XrefRangeEnd = 974585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00039BAC File Offset: 0x00037DAC
		public unsafe override CType BaseOrParameterOrElementType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x00039C04 File Offset: 0x00037E04
		public unsafe override EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00039C54 File Offset: 0x00037E54
		public unsafe override ConstValKind ConstValKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullableType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x00039CA4 File Offset: 0x00037EA4
		// Note: this type is marked as 'beforefieldinit'.
		static NullableType()
		{
			Il2CppClassPointerStore<NullableType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "NullableType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullableType>.NativeClassPtr);
			NullableType.NativeFieldInfoPtr__ats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableType>.NativeClassPtr, "_ats");
			NullableType.NativeFieldInfoPtr_field_Private_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullableType>.NativeClassPtr, "<UnderlyingType>k__BackingField");
			NullableType.NativeMethodInfoPtr__ctor_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664644);
			NullableType.NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664645);
			NullableType.NativeMethodInfoPtr_StripNubs_Public_Virtual_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664646);
			NullableType.NativeMethodInfoPtr_StripNubs_Public_Virtual_CType_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664647);
			NullableType.NativeMethodInfoPtr_get_UnderlyingType_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664648);
			NullableType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664649);
			NullableType.NativeMethodInfoPtr_get_IsStructType_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664650);
			NullableType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664651);
			NullableType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664652);
			NullableType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664653);
			NullableType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullableType>.NativeClassPtr, 100664654);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00038470 File Offset: 0x00036670
		public NullableType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060009AB RID: 2475 RVA: 0x00039DD8 File Offset: 0x00037FD8
		// (set) Token: 0x060009AC RID: 2476 RVA: 0x00039E0C File Offset: 0x0003800C
		public unsafe AggregateType _ats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableType.NativeFieldInfoPtr__ats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableType.NativeFieldInfoPtr__ats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00039E34 File Offset: 0x00038034
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x00039E68 File Offset: 0x00038068
		public unsafe CType field_Private_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableType.NativeFieldInfoPtr_field_Private_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullableType.NativeFieldInfoPtr_field_Private_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A16 RID: 2582
		private static readonly IntPtr NativeFieldInfoPtr__ats;

		// Token: 0x04000A17 RID: 2583
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CType_0;

		// Token: 0x04000A18 RID: 2584
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_0;

		// Token: 0x04000A19 RID: 2585
		private static readonly IntPtr NativeMethodInfoPtr_GetAts_Public_Virtual_AggregateType_0;

		// Token: 0x04000A1A RID: 2586
		private static readonly IntPtr NativeMethodInfoPtr_StripNubs_Public_Virtual_CType_0;

		// Token: 0x04000A1B RID: 2587
		private static readonly IntPtr NativeMethodInfoPtr_StripNubs_Public_Virtual_CType_byref_Boolean_0;

		// Token: 0x04000A1C RID: 2588
		private static readonly IntPtr NativeMethodInfoPtr_get_UnderlyingType_Public_get_CType_0;

		// Token: 0x04000A1D RID: 2589
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000A1E RID: 2590
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStructType_Public_Virtual_get_Boolean_0;

		// Token: 0x04000A1F RID: 2591
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0;

		// Token: 0x04000A20 RID: 2592
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0;

		// Token: 0x04000A21 RID: 2593
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

		// Token: 0x04000A22 RID: 2594
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0;
	}
}
