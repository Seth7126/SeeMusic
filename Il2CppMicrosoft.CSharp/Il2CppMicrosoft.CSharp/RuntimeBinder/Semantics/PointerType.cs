using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000C1 RID: 193
	public sealed class PointerType : CType
	{
		// Token: 0x060009BA RID: 2490 RVA: 0x0003A1C4 File Offset: 0x000383C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974588, XrefRangeEnd = 974590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerType(CType referentType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(referentType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr__ctor_Public_Void_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060009BB RID: 2491 RVA: 0x0003A228 File Offset: 0x00038428
		public unsafe CType ReferentType
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_get_ReferentType_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0003A280 File Offset: 0x00038480
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsUnsafe()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_IsUnsafe_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060009BD RID: 2493 RVA: 0x0003A2D0 File Offset: 0x000384D0
		public unsafe override Type AssociatedSystemType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974590, XrefRangeEnd = 974591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0003A328 File Offset: 0x00038528
		public unsafe override CType BaseOrParameterOrElementType
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060009BF RID: 2495 RVA: 0x0003A380 File Offset: 0x00038580
		public unsafe override EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0003A3D0 File Offset: 0x000385D0
		public unsafe override ConstValKind ConstValKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0003A420 File Offset: 0x00038620
		// Note: this type is marked as 'beforefieldinit'.
		static PointerType()
		{
			Il2CppClassPointerStore<PointerType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "PointerType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerType>.NativeClassPtr);
			PointerType.NativeFieldInfoPtr_field_Private_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerType>.NativeClassPtr, "<ReferentType>k__BackingField");
			PointerType.NativeMethodInfoPtr__ctor_Public_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664660);
			PointerType.NativeMethodInfoPtr_get_ReferentType_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664661);
			PointerType.NativeMethodInfoPtr_IsUnsafe_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664662);
			PointerType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664663);
			PointerType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664664);
			PointerType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664665);
			PointerType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerType>.NativeClassPtr, 100664666);
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00038470 File Offset: 0x00036670
		public PointerType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x0003A4F0 File Offset: 0x000386F0
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x0003A524 File Offset: 0x00038724
		public unsafe CType field_Private_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerType.NativeFieldInfoPtr_field_Private_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerType.NativeFieldInfoPtr_field_Private_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A2A RID: 2602
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CType_0;

		// Token: 0x04000A2B RID: 2603
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_0;

		// Token: 0x04000A2C RID: 2604
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferentType_Public_get_CType_0;

		// Token: 0x04000A2D RID: 2605
		private static readonly IntPtr NativeMethodInfoPtr_IsUnsafe_Public_Virtual_Boolean_0;

		// Token: 0x04000A2E RID: 2606
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_get_Type_0;

		// Token: 0x04000A2F RID: 2607
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_get_CType_0;

		// Token: 0x04000A30 RID: 2608
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

		// Token: 0x04000A31 RID: 2609
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_get_ConstValKind_0;
	}
}
