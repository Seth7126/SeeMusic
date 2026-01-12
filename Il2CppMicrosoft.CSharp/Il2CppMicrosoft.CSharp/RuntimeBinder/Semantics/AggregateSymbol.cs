using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200007D RID: 125
	public class AggregateSymbol : NamespaceOrAggregateSymbol
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x000248C4 File Offset: 0x00022AC4
		[CallerCount(0)]
		public unsafe AggregateSymbol GetBaseAgg()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetBaseAgg_Public_AggregateSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0002491C File Offset: 0x00022B1C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 972234, RefRangeEnd = 972255, XrefRangeStart = 972223, XrefRangeEnd = 972234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateType getThisType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_getThisType_Public_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00024974 File Offset: 0x00022B74
		[CallerCount(0)]
		public unsafe bool FindBaseAgg(AggregateSymbol agg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(agg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_FindBaseAgg_Public_Boolean_AggregateSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000249DC File Offset: 0x00022BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972255, XrefRangeEnd = 972256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool isNested()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_isNested_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00024A2C File Offset: 0x00022C2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 972257, RefRangeEnd = 972260, XrefRangeStart = 972256, XrefRangeEnd = 972257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateSymbol GetOuterAgg()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetOuterAgg_Public_AggregateSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00024A84 File Offset: 0x00022C84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972260, RefRangeEnd = 972261, XrefRangeStart = 972260, XrefRangeEnd = 972260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool isPredefAgg(PredefinedType pt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_isPredefAgg_Public_Boolean_PredefinedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00024AE8 File Offset: 0x00022CE8
		[CallerCount(0)]
		public unsafe AggKindEnum AggKind()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_AggKind_Public_AggKindEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00024B38 File Offset: 0x00022D38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972261, RefRangeEnd = 972262, XrefRangeStart = 972261, XrefRangeEnd = 972261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAggKind(AggKindEnum aggKind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aggKind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetAggKind_Public_Void_AggKindEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00024B8C File Offset: 0x00022D8C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 972262, RefRangeEnd = 972266, XrefRangeStart = 972262, XrefRangeEnd = 972262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsClass_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00024BDC File Offset: 0x00022DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972266, RefRangeEnd = 972267, XrefRangeStart = 972266, XrefRangeEnd = 972266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDelegate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsDelegate_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00024C2C File Offset: 0x00022E2C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 972267, RefRangeEnd = 972275, XrefRangeStart = 972267, XrefRangeEnd = 972267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsInterface()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsInterface_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00024C7C File Offset: 0x00022E7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972275, RefRangeEnd = 972276, XrefRangeStart = 972275, XrefRangeEnd = 972275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsStruct()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsStruct_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00024CCC File Offset: 0x00022ECC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 972276, RefRangeEnd = 972279, XrefRangeStart = 972276, XrefRangeEnd = 972276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEnum()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsEnum_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00024D1C File Offset: 0x00022F1C
		[CallerCount(0)]
		public unsafe bool IsValueType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsValueType_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x00024D6C File Offset: 0x00022F6C
		[CallerCount(0)]
		public unsafe bool IsRefType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsRefType_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00024DBC File Offset: 0x00022FBC
		[CallerCount(0)]
		public unsafe bool IsStatic()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsStatic_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00024E0C File Offset: 0x0002300C
		[CallerCount(0)]
		public unsafe bool IsAbstract()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsAbstract_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x00024E5C File Offset: 0x0002305C
		[CallerCount(0)]
		public unsafe void SetAbstract(bool @abstract)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref @abstract;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetAbstract_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00024EB0 File Offset: 0x000230B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498372, RefRangeEnd = 498373, XrefRangeStart = 498372, XrefRangeEnd = 498373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPredefined()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsPredefined_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x00024F00 File Offset: 0x00023100
		[CallerCount(0)]
		public unsafe void SetPredefined(bool predefined)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref predefined;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetPredefined_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00024F54 File Offset: 0x00023154
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 325682, RefRangeEnd = 325683, XrefRangeStart = 325682, XrefRangeEnd = 325683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PredefinedType GetPredefType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetPredefType_Public_PredefinedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00024FA4 File Offset: 0x000231A4
		[CallerCount(0)]
		public unsafe void SetPredefType(PredefinedType predef)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref predef;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetPredefType_Public_Void_PredefinedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00024FF8 File Offset: 0x000231F8
		[CallerCount(0)]
		public unsafe bool IsSealed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsSealed_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00025048 File Offset: 0x00023248
		[CallerCount(0)]
		public unsafe void SetSealed(bool @sealed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref @sealed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetSealed_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002509C File Offset: 0x0002329C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 972292, RefRangeEnd = 972296, XrefRangeStart = 972279, XrefRangeEnd = 972292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasConversion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_HasConversion_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x000250EC File Offset: 0x000232EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972296, XrefRangeEnd = 972299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHasConversion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetHasConversion_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00025130 File Offset: 0x00023330
		[CallerCount(0)]
		public unsafe bool HasPubNoArgCtor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_HasPubNoArgCtor_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00025180 File Offset: 0x00023380
		[CallerCount(0)]
		public unsafe void SetHasPubNoArgCtor(bool hasPubNoArgCtor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hasPubNoArgCtor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetHasPubNoArgCtor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x000251D4 File Offset: 0x000233D4
		[CallerCount(0)]
		public unsafe bool IsSkipUDOps()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_IsSkipUDOps_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x00025224 File Offset: 0x00023424
		[CallerCount(0)]
		public unsafe void SetSkipUDOps(bool skipUDOps)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipUDOps;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetSkipUDOps_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00025278 File Offset: 0x00023478
		[CallerCount(0)]
		public unsafe TypeArray GetTypeVars()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetTypeVars_Public_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000252D0 File Offset: 0x000234D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972314, RefRangeEnd = 972316, XrefRangeStart = 972299, XrefRangeEnd = 972314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTypeVars(TypeArray typeVars)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeVars);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetTypeVars_Public_Void_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002532C File Offset: 0x0002352C
		[CallerCount(0)]
		public unsafe TypeArray GetTypeVarsAll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetTypeVarsAll_Public_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00025384 File Offset: 0x00023584
		[CallerCount(0)]
		public unsafe AggregateType GetBaseClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetBaseClass_Public_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x000253DC File Offset: 0x000235DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBaseClass(AggregateType baseClass)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseClass);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetBaseClass_Public_Void_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00025438 File Offset: 0x00023638
		[CallerCount(0)]
		public unsafe AggregateType GetUnderlyingType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetUnderlyingType_Public_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00025490 File Offset: 0x00023690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUnderlyingType(AggregateType underlyingType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(underlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetUnderlyingType_Public_Void_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000254EC File Offset: 0x000236EC
		[CallerCount(0)]
		public unsafe TypeArray GetIfaces()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetIfaces_Public_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00025544 File Offset: 0x00023744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIfaces(TypeArray ifaces)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ifaces);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetIfaces_Public_Void_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000255A0 File Offset: 0x000237A0
		[CallerCount(0)]
		public unsafe TypeArray GetIfacesAll()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetIfacesAll_Public_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x000255F8 File Offset: 0x000237F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIfacesAll(TypeArray ifacesAll)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ifacesAll);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetIfacesAll_Public_Void_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00025654 File Offset: 0x00023854
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MethodSymbol GetFirstUDConversion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_GetFirstUDConversion_Public_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000256AC File Offset: 0x000238AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFirstUDConversion(MethodSymbol conv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(conv);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_SetFirstUDConversion_Public_Void_MethodSymbol_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x00025708 File Offset: 0x00023908
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972320, RefRangeEnd = 972321, XrefRangeStart = 972316, XrefRangeEnd = 972320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe bool InternalsVisibleTo(Assembly assembly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr_InternalsVisibleTo_Public_Boolean_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00025770 File Offset: 0x00023970
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AggregateSymbol()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AggregateSymbol.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000257BC File Offset: 0x000239BC
		// Note: this type is marked as 'beforefieldinit'.
		static AggregateSymbol()
		{
			Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "AggregateSymbol");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr);
			AggregateSymbol.NativeFieldInfoPtr_AssociatedSystemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "AssociatedSystemType");
			AggregateSymbol.NativeFieldInfoPtr_AssociatedAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "AssociatedAssembly");
			AggregateSymbol.NativeFieldInfoPtr__atsInst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_atsInst");
			AggregateSymbol.NativeFieldInfoPtr__pBaseClass = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_pBaseClass");
			AggregateSymbol.NativeFieldInfoPtr__pUnderlyingType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_pUnderlyingType");
			AggregateSymbol.NativeFieldInfoPtr__ifaces = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_ifaces");
			AggregateSymbol.NativeFieldInfoPtr__ifacesAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_ifacesAll");
			AggregateSymbol.NativeFieldInfoPtr__typeVarsThis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_typeVarsThis");
			AggregateSymbol.NativeFieldInfoPtr__typeVarsAll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_typeVarsAll");
			AggregateSymbol.NativeFieldInfoPtr__pConvFirst = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_pConvFirst");
			AggregateSymbol.NativeFieldInfoPtr__aggKind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_aggKind");
			AggregateSymbol.NativeFieldInfoPtr__isPredefined = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_isPredefined");
			AggregateSymbol.NativeFieldInfoPtr__iPredef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_iPredef");
			AggregateSymbol.NativeFieldInfoPtr__isAbstract = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_isAbstract");
			AggregateSymbol.NativeFieldInfoPtr__isSealed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_isSealed");
			AggregateSymbol.NativeFieldInfoPtr__hasPubNoArgCtor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_hasPubNoArgCtor");
			AggregateSymbol.NativeFieldInfoPtr__isSkipUDOps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_isSkipUDOps");
			AggregateSymbol.NativeFieldInfoPtr__hasConversion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, "_hasConversion");
			AggregateSymbol.NativeMethodInfoPtr_GetBaseAgg_Public_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664103);
			AggregateSymbol.NativeMethodInfoPtr_getThisType_Public_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664104);
			AggregateSymbol.NativeMethodInfoPtr_FindBaseAgg_Public_Boolean_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664105);
			AggregateSymbol.NativeMethodInfoPtr_isNested_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664106);
			AggregateSymbol.NativeMethodInfoPtr_GetOuterAgg_Public_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664107);
			AggregateSymbol.NativeMethodInfoPtr_isPredefAgg_Public_Boolean_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664108);
			AggregateSymbol.NativeMethodInfoPtr_AggKind_Public_AggKindEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664109);
			AggregateSymbol.NativeMethodInfoPtr_SetAggKind_Public_Void_AggKindEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664110);
			AggregateSymbol.NativeMethodInfoPtr_IsClass_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664111);
			AggregateSymbol.NativeMethodInfoPtr_IsDelegate_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664112);
			AggregateSymbol.NativeMethodInfoPtr_IsInterface_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664113);
			AggregateSymbol.NativeMethodInfoPtr_IsStruct_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664114);
			AggregateSymbol.NativeMethodInfoPtr_IsEnum_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664115);
			AggregateSymbol.NativeMethodInfoPtr_IsValueType_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664116);
			AggregateSymbol.NativeMethodInfoPtr_IsRefType_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664117);
			AggregateSymbol.NativeMethodInfoPtr_IsStatic_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664118);
			AggregateSymbol.NativeMethodInfoPtr_IsAbstract_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664119);
			AggregateSymbol.NativeMethodInfoPtr_SetAbstract_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664120);
			AggregateSymbol.NativeMethodInfoPtr_IsPredefined_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664121);
			AggregateSymbol.NativeMethodInfoPtr_SetPredefined_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664122);
			AggregateSymbol.NativeMethodInfoPtr_GetPredefType_Public_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664123);
			AggregateSymbol.NativeMethodInfoPtr_SetPredefType_Public_Void_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664124);
			AggregateSymbol.NativeMethodInfoPtr_IsSealed_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664125);
			AggregateSymbol.NativeMethodInfoPtr_SetSealed_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664126);
			AggregateSymbol.NativeMethodInfoPtr_HasConversion_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664127);
			AggregateSymbol.NativeMethodInfoPtr_SetHasConversion_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664128);
			AggregateSymbol.NativeMethodInfoPtr_HasPubNoArgCtor_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664129);
			AggregateSymbol.NativeMethodInfoPtr_SetHasPubNoArgCtor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664130);
			AggregateSymbol.NativeMethodInfoPtr_IsSkipUDOps_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664131);
			AggregateSymbol.NativeMethodInfoPtr_SetSkipUDOps_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664132);
			AggregateSymbol.NativeMethodInfoPtr_GetTypeVars_Public_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664133);
			AggregateSymbol.NativeMethodInfoPtr_SetTypeVars_Public_Void_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664134);
			AggregateSymbol.NativeMethodInfoPtr_GetTypeVarsAll_Public_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664135);
			AggregateSymbol.NativeMethodInfoPtr_GetBaseClass_Public_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664136);
			AggregateSymbol.NativeMethodInfoPtr_SetBaseClass_Public_Void_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664137);
			AggregateSymbol.NativeMethodInfoPtr_GetUnderlyingType_Public_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664138);
			AggregateSymbol.NativeMethodInfoPtr_SetUnderlyingType_Public_Void_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664139);
			AggregateSymbol.NativeMethodInfoPtr_GetIfaces_Public_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664140);
			AggregateSymbol.NativeMethodInfoPtr_SetIfaces_Public_Void_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664141);
			AggregateSymbol.NativeMethodInfoPtr_GetIfacesAll_Public_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664142);
			AggregateSymbol.NativeMethodInfoPtr_SetIfacesAll_Public_Void_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664143);
			AggregateSymbol.NativeMethodInfoPtr_GetFirstUDConversion_Public_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664144);
			AggregateSymbol.NativeMethodInfoPtr_SetFirstUDConversion_Public_Void_MethodSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664145);
			AggregateSymbol.NativeMethodInfoPtr_InternalsVisibleTo_Public_Boolean_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664146);
			AggregateSymbol.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AggregateSymbol>.NativeClassPtr, 100664147);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00025CD8 File Offset: 0x00023ED8
		public AggregateSymbol(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00025CE4 File Offset: 0x00023EE4
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x00025D18 File Offset: 0x00023F18
		public unsafe Type AssociatedSystemType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr_AssociatedSystemType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr_AssociatedSystemType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00025D40 File Offset: 0x00023F40
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00025D74 File Offset: 0x00023F74
		public unsafe Assembly AssociatedAssembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr_AssociatedAssembly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr_AssociatedAssembly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00025D9C File Offset: 0x00023F9C
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00025DD0 File Offset: 0x00023FD0
		public unsafe AggregateType _atsInst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__atsInst);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__atsInst), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00025DF8 File Offset: 0x00023FF8
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00025E2C File Offset: 0x0002402C
		public unsafe AggregateType _pBaseClass
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__pBaseClass);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__pBaseClass), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00025E54 File Offset: 0x00024054
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00025E88 File Offset: 0x00024088
		public unsafe AggregateType _pUnderlyingType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__pUnderlyingType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__pUnderlyingType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00025EB0 File Offset: 0x000240B0
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00025EE4 File Offset: 0x000240E4
		public unsafe TypeArray _ifaces
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__ifaces);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__ifaces), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00025F0C File Offset: 0x0002410C
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00025F40 File Offset: 0x00024140
		public unsafe TypeArray _ifacesAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__ifacesAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__ifacesAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00025F68 File Offset: 0x00024168
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x00025F9C File Offset: 0x0002419C
		public unsafe TypeArray _typeVarsThis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__typeVarsThis);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__typeVarsThis), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00025FC4 File Offset: 0x000241C4
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00025FF8 File Offset: 0x000241F8
		public unsafe TypeArray _typeVarsAll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__typeVarsAll);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__typeVarsAll), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00026020 File Offset: 0x00024220
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x00026054 File Offset: 0x00024254
		public unsafe MethodSymbol _pConvFirst
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__pConvFirst);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__pConvFirst), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0002607C File Offset: 0x0002427C
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x000260A4 File Offset: 0x000242A4
		public unsafe AggKindEnum _aggKind
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__aggKind);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__aggKind)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x000260C8 File Offset: 0x000242C8
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x000260F0 File Offset: 0x000242F0
		public unsafe bool _isPredefined
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isPredefined);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isPredefined)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00026114 File Offset: 0x00024314
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0002613C File Offset: 0x0002433C
		public unsafe PredefinedType _iPredef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__iPredef);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__iPredef)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00026160 File Offset: 0x00024360
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x00026188 File Offset: 0x00024388
		public unsafe bool _isAbstract
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isAbstract);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isAbstract)) = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x000261AC File Offset: 0x000243AC
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x000261D4 File Offset: 0x000243D4
		public unsafe bool _isSealed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isSealed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isSealed)) = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x000261F8 File Offset: 0x000243F8
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x00026220 File Offset: 0x00024420
		public unsafe bool _hasPubNoArgCtor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__hasPubNoArgCtor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__hasPubNoArgCtor)) = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00026244 File Offset: 0x00024444
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0002626C File Offset: 0x0002446C
		public unsafe bool _isSkipUDOps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isSkipUDOps);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__isSkipUDOps)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00026290 File Offset: 0x00024490
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x000262C4 File Offset: 0x000244C4
		public unsafe Nullable<bool> _hasConversion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__hasConversion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AggregateSymbol.NativeFieldInfoPtr__hasConversion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeFieldInfoPtr_AssociatedSystemType;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeFieldInfoPtr_AssociatedAssembly;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeFieldInfoPtr__atsInst;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeFieldInfoPtr__pBaseClass;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeFieldInfoPtr__pUnderlyingType;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeFieldInfoPtr__ifaces;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeFieldInfoPtr__ifacesAll;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeFieldInfoPtr__typeVarsThis;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeFieldInfoPtr__typeVarsAll;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeFieldInfoPtr__pConvFirst;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeFieldInfoPtr__aggKind;

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeFieldInfoPtr__isPredefined;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeFieldInfoPtr__iPredef;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeFieldInfoPtr__isAbstract;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeFieldInfoPtr__isSealed;

		// Token: 0x04000730 RID: 1840
		private static readonly IntPtr NativeFieldInfoPtr__hasPubNoArgCtor;

		// Token: 0x04000731 RID: 1841
		private static readonly IntPtr NativeFieldInfoPtr__isSkipUDOps;

		// Token: 0x04000732 RID: 1842
		private static readonly IntPtr NativeFieldInfoPtr__hasConversion;

		// Token: 0x04000733 RID: 1843
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseAgg_Public_AggregateSymbol_0;

		// Token: 0x04000734 RID: 1844
		private static readonly IntPtr NativeMethodInfoPtr_getThisType_Public_AggregateType_0;

		// Token: 0x04000735 RID: 1845
		private static readonly IntPtr NativeMethodInfoPtr_FindBaseAgg_Public_Boolean_AggregateSymbol_0;

		// Token: 0x04000736 RID: 1846
		private static readonly IntPtr NativeMethodInfoPtr_isNested_Public_Boolean_0;

		// Token: 0x04000737 RID: 1847
		private static readonly IntPtr NativeMethodInfoPtr_GetOuterAgg_Public_AggregateSymbol_0;

		// Token: 0x04000738 RID: 1848
		private static readonly IntPtr NativeMethodInfoPtr_isPredefAgg_Public_Boolean_PredefinedType_0;

		// Token: 0x04000739 RID: 1849
		private static readonly IntPtr NativeMethodInfoPtr_AggKind_Public_AggKindEnum_0;

		// Token: 0x0400073A RID: 1850
		private static readonly IntPtr NativeMethodInfoPtr_SetAggKind_Public_Void_AggKindEnum_0;

		// Token: 0x0400073B RID: 1851
		private static readonly IntPtr NativeMethodInfoPtr_IsClass_Public_Boolean_0;

		// Token: 0x0400073C RID: 1852
		private static readonly IntPtr NativeMethodInfoPtr_IsDelegate_Public_Boolean_0;

		// Token: 0x0400073D RID: 1853
		private static readonly IntPtr NativeMethodInfoPtr_IsInterface_Public_Boolean_0;

		// Token: 0x0400073E RID: 1854
		private static readonly IntPtr NativeMethodInfoPtr_IsStruct_Public_Boolean_0;

		// Token: 0x0400073F RID: 1855
		private static readonly IntPtr NativeMethodInfoPtr_IsEnum_Public_Boolean_0;

		// Token: 0x04000740 RID: 1856
		private static readonly IntPtr NativeMethodInfoPtr_IsValueType_Public_Boolean_0;

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeMethodInfoPtr_IsRefType_Public_Boolean_0;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeMethodInfoPtr_IsStatic_Public_Boolean_0;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeMethodInfoPtr_IsAbstract_Public_Boolean_0;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeMethodInfoPtr_SetAbstract_Public_Void_Boolean_0;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeMethodInfoPtr_IsPredefined_Public_Boolean_0;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr_SetPredefined_Public_Void_Boolean_0;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefType_Public_PredefinedType_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr_SetPredefType_Public_Void_PredefinedType_0;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_IsSealed_Public_Boolean_0;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeMethodInfoPtr_SetSealed_Public_Void_Boolean_0;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeMethodInfoPtr_HasConversion_Public_Boolean_0;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeMethodInfoPtr_SetHasConversion_Public_Void_0;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_HasPubNoArgCtor_Public_Boolean_0;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeMethodInfoPtr_SetHasPubNoArgCtor_Public_Void_Boolean_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr_IsSkipUDOps_Public_Boolean_0;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeMethodInfoPtr_SetSkipUDOps_Public_Void_Boolean_0;

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeVars_Public_TypeArray_0;

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeMethodInfoPtr_SetTypeVars_Public_Void_TypeArray_0;

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeVarsAll_Public_TypeArray_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseClass_Public_AggregateType_0;

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr_SetBaseClass_Public_Void_AggregateType_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_GetUnderlyingType_Public_AggregateType_0;

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr_SetUnderlyingType_Public_Void_AggregateType_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_GetIfaces_Public_TypeArray_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_SetIfaces_Public_Void_TypeArray_0;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeMethodInfoPtr_GetIfacesAll_Public_TypeArray_0;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeMethodInfoPtr_SetIfacesAll_Public_Void_TypeArray_0;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstUDConversion_Public_MethodSymbol_0;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeMethodInfoPtr_SetFirstUDConversion_Public_Void_MethodSymbol_0;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeMethodInfoPtr_InternalsVisibleTo_Public_Boolean_Assembly_0;

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
