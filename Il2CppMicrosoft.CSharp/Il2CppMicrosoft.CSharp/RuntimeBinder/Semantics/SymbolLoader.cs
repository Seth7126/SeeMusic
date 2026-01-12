using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200008F RID: 143
	public static class SymbolLoader : Object
	{
		// Token: 0x060006DA RID: 1754 RVA: 0x0002A158 File Offset: 0x00028358
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 972837, RefRangeEnd = 972852, XrefRangeStart = 972830, XrefRangeEnd = 972837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol GetPredefAgg(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_GetPredefAgg_Public_Static_AggregateSymbol_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0002A1B4 File Offset: 0x000283B4
		[CallerCount(68)]
		[CachedScanResults(RefRangeStart = 972861, RefRangeEnd = 972929, XrefRangeStart = 972852, XrefRangeEnd = 972861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType GetPredefindType(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_GetPredefindType_Public_Static_AggregateType_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0002A210 File Offset: 0x00028410
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 972943, RefRangeEnd = 972954, XrefRangeStart = 972929, XrefRangeEnd = 972943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Symbol LookupAggMember(Name name, AggregateSymbol agg, symbmask_t mask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(agg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_LookupAggMember_Public_Static_Symbol_Name_AggregateSymbol_symbmask_t_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Symbol>(intPtr3) : null;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0002A29C File Offset: 0x0002849C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972954, XrefRangeEnd = 972957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBaseInterface(AggregateType atsDer, AggregateType pBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(atsDer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_IsBaseInterface_Private_Static_Boolean_AggregateType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0002A30C File Offset: 0x0002850C
		[CallerCount(0)]
		public unsafe static bool IsBaseClassOfClass(CType pDerived, CType pBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pDerived);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_IsBaseClassOfClass_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0002A37C File Offset: 0x0002857C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972962, RefRangeEnd = 972963, XrefRangeStart = 972957, XrefRangeEnd = 972962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBaseClass(CType pDerived, CType pBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pDerived);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_IsBaseClass_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0002A3EC File Offset: 0x000285EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972963, XrefRangeEnd = 972964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasCovariantArrayConversion(ArrayType pSource, ArrayType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasCovariantArrayConversion_Private_Static_Boolean_ArrayType_ArrayType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0002A45C File Offset: 0x0002865C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 972965, RefRangeEnd = 972970, XrefRangeStart = 972964, XrefRangeEnd = 972965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasIdentityOrImplicitReferenceConversion(CType pSource, CType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasIdentityOrImplicitReferenceConversion_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0002A4CC File Offset: 0x000286CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972971, RefRangeEnd = 972972, XrefRangeStart = 972970, XrefRangeEnd = 972971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AreTypesEqualForConversion(CType pType1, CType pType2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pType2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_AreTypesEqualForConversion_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002A53C File Offset: 0x0002873C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972972, XrefRangeEnd = 972976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasArrayConversionToInterface(ArrayType pSource, CType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasArrayConversionToInterface_Private_Static_Boolean_ArrayType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002A5AC File Offset: 0x000287AC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 972983, RefRangeEnd = 972990, XrefRangeStart = 972976, XrefRangeEnd = 972983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasImplicitReferenceConversion(CType pSource, CType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasImplicitReferenceConversion_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0002A61C File Offset: 0x0002881C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972990, XrefRangeEnd = 973002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasAnyBaseInterfaceConversion(CType pDerived, CType pBase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pDerived);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pBase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasAnyBaseInterfaceConversion_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002A68C File Offset: 0x0002888C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973002, XrefRangeEnd = 973003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasInterfaceConversion(AggregateType pSource, AggregateType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasInterfaceConversion_Private_Static_Boolean_AggregateType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0002A6FC File Offset: 0x000288FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasDelegateConversion(AggregateType pSource, AggregateType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasDelegateConversion_Private_Static_Boolean_AggregateType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002A76C File Offset: 0x0002896C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 973010, RefRangeEnd = 973012, XrefRangeStart = 973003, XrefRangeEnd = 973010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasVariantConversion(AggregateType pSource, AggregateType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasVariantConversion_Private_Static_Boolean_AggregateType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0002A7DC File Offset: 0x000289DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973012, XrefRangeEnd = 973013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasImplicitBoxingConversion(CType pSource, CType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasImplicitBoxingConversion_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0002A84C File Offset: 0x00028A4C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 973015, RefRangeEnd = 973024, XrefRangeStart = 973013, XrefRangeEnd = 973015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasBaseConversion(CType pSource, CType pDest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSource);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pDest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_HasBaseConversion_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0002A8BC File Offset: 0x00028ABC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 973025, RefRangeEnd = 973033, XrefRangeStart = 973024, XrefRangeEnd = 973025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBaseAggregate(AggregateSymbol derived, AggregateSymbol @base)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(derived);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@base);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SymbolLoader.NativeMethodInfoPtr_IsBaseAggregate_Public_Static_Boolean_AggregateSymbol_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0002A92C File Offset: 0x00028B2C
		// Note: this type is marked as 'beforefieldinit'.
		static SymbolLoader()
		{
			Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "SymbolLoader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr);
			SymbolLoader.NativeMethodInfoPtr_GetPredefAgg_Public_Static_AggregateSymbol_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664239);
			SymbolLoader.NativeMethodInfoPtr_GetPredefindType_Public_Static_AggregateType_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664240);
			SymbolLoader.NativeMethodInfoPtr_LookupAggMember_Public_Static_Symbol_Name_AggregateSymbol_symbmask_t_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664241);
			SymbolLoader.NativeMethodInfoPtr_IsBaseInterface_Private_Static_Boolean_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664242);
			SymbolLoader.NativeMethodInfoPtr_IsBaseClassOfClass_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664243);
			SymbolLoader.NativeMethodInfoPtr_IsBaseClass_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664244);
			SymbolLoader.NativeMethodInfoPtr_HasCovariantArrayConversion_Private_Static_Boolean_ArrayType_ArrayType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664245);
			SymbolLoader.NativeMethodInfoPtr_HasIdentityOrImplicitReferenceConversion_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664246);
			SymbolLoader.NativeMethodInfoPtr_AreTypesEqualForConversion_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664247);
			SymbolLoader.NativeMethodInfoPtr_HasArrayConversionToInterface_Private_Static_Boolean_ArrayType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664248);
			SymbolLoader.NativeMethodInfoPtr_HasImplicitReferenceConversion_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664249);
			SymbolLoader.NativeMethodInfoPtr_HasAnyBaseInterfaceConversion_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664250);
			SymbolLoader.NativeMethodInfoPtr_HasInterfaceConversion_Private_Static_Boolean_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664251);
			SymbolLoader.NativeMethodInfoPtr_HasDelegateConversion_Private_Static_Boolean_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664252);
			SymbolLoader.NativeMethodInfoPtr_HasVariantConversion_Private_Static_Boolean_AggregateType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664253);
			SymbolLoader.NativeMethodInfoPtr_HasImplicitBoxingConversion_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664254);
			SymbolLoader.NativeMethodInfoPtr_HasBaseConversion_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664255);
			SymbolLoader.NativeMethodInfoPtr_IsBaseAggregate_Public_Static_Boolean_AggregateSymbol_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SymbolLoader>.NativeClassPtr, 100664256);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000020F4 File Offset: 0x000002F4
		public SymbolLoader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400080C RID: 2060
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefAgg_Public_Static_AggregateSymbol_PredefinedType_0;

		// Token: 0x0400080D RID: 2061
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefindType_Public_Static_AggregateType_PredefinedType_0;

		// Token: 0x0400080E RID: 2062
		private static readonly IntPtr NativeMethodInfoPtr_LookupAggMember_Public_Static_Symbol_Name_AggregateSymbol_symbmask_t_0;

		// Token: 0x0400080F RID: 2063
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseInterface_Private_Static_Boolean_AggregateType_AggregateType_0;

		// Token: 0x04000810 RID: 2064
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseClassOfClass_Public_Static_Boolean_CType_CType_0;

		// Token: 0x04000811 RID: 2065
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseClass_Private_Static_Boolean_CType_CType_0;

		// Token: 0x04000812 RID: 2066
		private static readonly IntPtr NativeMethodInfoPtr_HasCovariantArrayConversion_Private_Static_Boolean_ArrayType_ArrayType_0;

		// Token: 0x04000813 RID: 2067
		private static readonly IntPtr NativeMethodInfoPtr_HasIdentityOrImplicitReferenceConversion_Public_Static_Boolean_CType_CType_0;

		// Token: 0x04000814 RID: 2068
		private static readonly IntPtr NativeMethodInfoPtr_AreTypesEqualForConversion_Private_Static_Boolean_CType_CType_0;

		// Token: 0x04000815 RID: 2069
		private static readonly IntPtr NativeMethodInfoPtr_HasArrayConversionToInterface_Private_Static_Boolean_ArrayType_CType_0;

		// Token: 0x04000816 RID: 2070
		private static readonly IntPtr NativeMethodInfoPtr_HasImplicitReferenceConversion_Private_Static_Boolean_CType_CType_0;

		// Token: 0x04000817 RID: 2071
		private static readonly IntPtr NativeMethodInfoPtr_HasAnyBaseInterfaceConversion_Private_Static_Boolean_CType_CType_0;

		// Token: 0x04000818 RID: 2072
		private static readonly IntPtr NativeMethodInfoPtr_HasInterfaceConversion_Private_Static_Boolean_AggregateType_AggregateType_0;

		// Token: 0x04000819 RID: 2073
		private static readonly IntPtr NativeMethodInfoPtr_HasDelegateConversion_Private_Static_Boolean_AggregateType_AggregateType_0;

		// Token: 0x0400081A RID: 2074
		private static readonly IntPtr NativeMethodInfoPtr_HasVariantConversion_Private_Static_Boolean_AggregateType_AggregateType_0;

		// Token: 0x0400081B RID: 2075
		private static readonly IntPtr NativeMethodInfoPtr_HasImplicitBoxingConversion_Private_Static_Boolean_CType_CType_0;

		// Token: 0x0400081C RID: 2076
		private static readonly IntPtr NativeMethodInfoPtr_HasBaseConversion_Public_Static_Boolean_CType_CType_0;

		// Token: 0x0400081D RID: 2077
		private static readonly IntPtr NativeMethodInfoPtr_IsBaseAggregate_Public_Static_Boolean_AggregateSymbol_AggregateSymbol_0;
	}
}
