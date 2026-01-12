using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000C5 RID: 197
	public class CType : Object
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0003AE68 File Offset: 0x00039068
		[CallerCount(337)]
		[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CType(TypeKind kind)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CType.NativeMethodInfoPtr__ctor_FamAndAssem_Void_TypeKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x0003AEC8 File Offset: 0x000390C8
		public unsafe bool IsWindowsRuntimeType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 974731, RefRangeEnd = 974734, XrefRangeStart = 974730, XrefRangeEnd = 974731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CType.NativeMethodInfoPtr_get_IsWindowsRuntimeType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x0003AF18 File Offset: 0x00039118
		public unsafe virtual Type AssociatedSystemType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974734, XrefRangeEnd = 974737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060009E8 RID: 2536 RVA: 0x0003AF7C File Offset: 0x0003917C
		public unsafe TypeKind TypeKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CType.NativeMethodInfoPtr_get_TypeKind_Public_get_TypeKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0003AFCC File Offset: 0x000391CC
		public unsafe virtual CType BaseOrParameterOrElementType
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_New_get_CType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x0003B030 File Offset: 0x00039230
		public unsafe virtual EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique FundamentalType
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_New_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0003B08C File Offset: 0x0003928C
		public unsafe virtual ConstValKind ConstValKind
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_New_get_ConstValKind_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0003B0E8 File Offset: 0x000392E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974737, XrefRangeEnd = 974738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CType GetNakedType(bool fStripNub)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fStripNub;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CType.NativeMethodInfoPtr_GetNakedType_Public_CType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0003B150 File Offset: 0x00039350
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual CType StripNubs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_StripNubs_Public_Virtual_New_CType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0003B1B4 File Offset: 0x000393B4
		[CallerCount(0)]
		public unsafe virtual CType StripNubs(out bool wasNullable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &wasNullable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_StripNubs_Public_Virtual_New_CType_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0003B228 File Offset: 0x00039428
		public unsafe virtual bool IsDelegateType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsDelegateType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x0003B284 File Offset: 0x00039484
		public unsafe virtual bool IsSimpleType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsSimpleType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x0003B2E0 File Offset: 0x000394E0
		public unsafe virtual bool IsSimpleOrEnum
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsSimpleOrEnum_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x0003B33C File Offset: 0x0003953C
		public unsafe virtual bool IsSimpleOrEnumOrString
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsSimpleOrEnumOrString_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x0003B398 File Offset: 0x00039598
		public unsafe virtual bool IsNumericType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsNumericType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x0003B3F4 File Offset: 0x000395F4
		public unsafe virtual bool IsStructType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsStructType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x0003B450 File Offset: 0x00039650
		public unsafe virtual bool IsEnumType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsEnumType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0003B4AC File Offset: 0x000396AC
		public unsafe virtual bool IsInterfaceType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsInterfaceType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0003B508 File Offset: 0x00039708
		public unsafe virtual bool IsClassType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsClassType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x0003B564 File Offset: 0x00039764
		public unsafe virtual AggregateType UnderlyingEnumType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974738, XrefRangeEnd = 974741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_UnderlyingEnumType_Public_Virtual_New_get_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0003B5C8 File Offset: 0x000397C8
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsUnsafe()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_IsUnsafe_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0003B624 File Offset: 0x00039824
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPredefType(PredefinedType pt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_IsPredefType_Public_Virtual_New_Boolean_PredefinedType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0003B694 File Offset: 0x00039894
		public unsafe virtual bool IsPredefined
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsPredefined_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x0003B6F0 File Offset: 0x000398F0
		public unsafe virtual PredefinedType PredefinedType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974741, XrefRangeEnd = 974744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_PredefinedType_Public_Virtual_New_get_PredefinedType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0003B74C File Offset: 0x0003994C
		public unsafe virtual bool IsStaticClass
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsStaticClass_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0003B7A8 File Offset: 0x000399A8
		public unsafe virtual bool IsValueType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x0003B804 File Offset: 0x00039A04
		public unsafe virtual bool IsNonNullableValueType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0003B860 File Offset: 0x00039A60
		public unsafe virtual bool IsReferenceType
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0003B8BC File Offset: 0x00039ABC
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AggregateType GetAts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CType.NativeMethodInfoPtr_GetAts_Public_Virtual_New_AggregateType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0003B920 File Offset: 0x00039B20
		// Note: this type is marked as 'beforefieldinit'.
		static CType()
		{
			Il2CppClassPointerStore<CType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "CType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CType>.NativeClassPtr);
			CType.NativeFieldInfoPtr_field_Private_TypeKind_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CType>.NativeClassPtr, "<TypeKind>k__BackingField");
			CType.NativeMethodInfoPtr__ctor_FamAndAssem_Void_TypeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664683);
			CType.NativeMethodInfoPtr_get_IsWindowsRuntimeType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664684);
			CType.NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664685);
			CType.NativeMethodInfoPtr_get_TypeKind_Public_get_TypeKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664686);
			CType.NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_New_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664687);
			CType.NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_New_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664688);
			CType.NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_New_get_ConstValKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664689);
			CType.NativeMethodInfoPtr_GetNakedType_Public_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664690);
			CType.NativeMethodInfoPtr_StripNubs_Public_Virtual_New_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664691);
			CType.NativeMethodInfoPtr_StripNubs_Public_Virtual_New_CType_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664692);
			CType.NativeMethodInfoPtr_get_IsDelegateType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664693);
			CType.NativeMethodInfoPtr_get_IsSimpleType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664694);
			CType.NativeMethodInfoPtr_get_IsSimpleOrEnum_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664695);
			CType.NativeMethodInfoPtr_get_IsSimpleOrEnumOrString_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664696);
			CType.NativeMethodInfoPtr_get_IsNumericType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664697);
			CType.NativeMethodInfoPtr_get_IsStructType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664698);
			CType.NativeMethodInfoPtr_get_IsEnumType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664699);
			CType.NativeMethodInfoPtr_get_IsInterfaceType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664700);
			CType.NativeMethodInfoPtr_get_IsClassType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664701);
			CType.NativeMethodInfoPtr_get_UnderlyingEnumType_Public_Virtual_New_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664702);
			CType.NativeMethodInfoPtr_IsUnsafe_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664703);
			CType.NativeMethodInfoPtr_IsPredefType_Public_Virtual_New_Boolean_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664704);
			CType.NativeMethodInfoPtr_get_IsPredefined_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664705);
			CType.NativeMethodInfoPtr_get_PredefinedType_Public_Virtual_New_get_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664706);
			CType.NativeMethodInfoPtr_get_IsStaticClass_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664707);
			CType.NativeMethodInfoPtr_get_IsValueType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664708);
			CType.NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664709);
			CType.NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664710);
			CType.NativeMethodInfoPtr_GetAts_Public_Virtual_New_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CType>.NativeClassPtr, 100664711);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x000020F4 File Offset: 0x000002F4
		public CType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0003BBA8 File Offset: 0x00039DA8
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x0003BBD0 File Offset: 0x00039DD0
		public unsafe TypeKind field_Private_TypeKind_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CType.NativeFieldInfoPtr_field_Private_TypeKind_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CType.NativeFieldInfoPtr_field_Private_TypeKind_0)) = value;
			}
		}

		// Token: 0x04000A46 RID: 2630
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeKind_0;

		// Token: 0x04000A47 RID: 2631
		private static readonly IntPtr NativeMethodInfoPtr__ctor_FamAndAssem_Void_TypeKind_0;

		// Token: 0x04000A48 RID: 2632
		private static readonly IntPtr NativeMethodInfoPtr_get_IsWindowsRuntimeType_Public_get_Boolean_0;

		// Token: 0x04000A49 RID: 2633
		private static readonly IntPtr NativeMethodInfoPtr_get_AssociatedSystemType_Public_Virtual_New_get_Type_0;

		// Token: 0x04000A4A RID: 2634
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeKind_Public_get_TypeKind_0;

		// Token: 0x04000A4B RID: 2635
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseOrParameterOrElementType_Public_Virtual_New_get_CType_0;

		// Token: 0x04000A4C RID: 2636
		private static readonly IntPtr NativeMethodInfoPtr_get_FundamentalType_Public_Virtual_New_get_EnumPrivateSealedvaFT20FTFTFTFTFTFTFTUnique_0;

		// Token: 0x04000A4D RID: 2637
		private static readonly IntPtr NativeMethodInfoPtr_get_ConstValKind_Public_Virtual_New_get_ConstValKind_0;

		// Token: 0x04000A4E RID: 2638
		private static readonly IntPtr NativeMethodInfoPtr_GetNakedType_Public_CType_Boolean_0;

		// Token: 0x04000A4F RID: 2639
		private static readonly IntPtr NativeMethodInfoPtr_StripNubs_Public_Virtual_New_CType_0;

		// Token: 0x04000A50 RID: 2640
		private static readonly IntPtr NativeMethodInfoPtr_StripNubs_Public_Virtual_New_CType_byref_Boolean_0;

		// Token: 0x04000A51 RID: 2641
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDelegateType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A52 RID: 2642
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimpleType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A53 RID: 2643
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimpleOrEnum_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A54 RID: 2644
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSimpleOrEnumOrString_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A55 RID: 2645
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNumericType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A56 RID: 2646
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStructType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A57 RID: 2647
		private static readonly IntPtr NativeMethodInfoPtr_get_IsEnumType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A58 RID: 2648
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInterfaceType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A59 RID: 2649
		private static readonly IntPtr NativeMethodInfoPtr_get_IsClassType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A5A RID: 2650
		private static readonly IntPtr NativeMethodInfoPtr_get_UnderlyingEnumType_Public_Virtual_New_get_AggregateType_0;

		// Token: 0x04000A5B RID: 2651
		private static readonly IntPtr NativeMethodInfoPtr_IsUnsafe_Public_Virtual_New_Boolean_0;

		// Token: 0x04000A5C RID: 2652
		private static readonly IntPtr NativeMethodInfoPtr_IsPredefType_Public_Virtual_New_Boolean_PredefinedType_0;

		// Token: 0x04000A5D RID: 2653
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPredefined_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A5E RID: 2654
		private static readonly IntPtr NativeMethodInfoPtr_get_PredefinedType_Public_Virtual_New_get_PredefinedType_0;

		// Token: 0x04000A5F RID: 2655
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStaticClass_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A60 RID: 2656
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A61 RID: 2657
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNonNullableValueType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A62 RID: 2658
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReferenceType_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeMethodInfoPtr_GetAts_Public_Virtual_New_AggregateType_0;
	}
}
