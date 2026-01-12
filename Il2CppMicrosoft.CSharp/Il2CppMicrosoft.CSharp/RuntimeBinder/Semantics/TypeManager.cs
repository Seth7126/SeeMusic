using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000C9 RID: 201
	public static class TypeManager : Object
	{
		// Token: 0x06000A22 RID: 2594 RVA: 0x0003C450 File Offset: 0x0003A650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 974892, RefRangeEnd = 974894, XrefRangeStart = 974862, XrefRangeEnd = 974892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArrayType GetArray(CType elementType, int args, bool isSZArray)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(elementType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref args;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSZArray;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetArray_Public_Static_ArrayType_CType_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArrayType>(intPtr3) : null;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0003C4D4 File Offset: 0x0003A6D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 974942, RefRangeEnd = 974945, XrefRangeStart = 974894, XrefRangeEnd = 974942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType GetAggregate(AggregateSymbol agg, AggregateType atsOuter, TypeArray typeArgs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(agg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsOuter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetAggregate_Public_Static_AggregateType_AggregateSymbol_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0003C564 File Offset: 0x0003A764
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 974956, RefRangeEnd = 974964, XrefRangeStart = 974945, XrefRangeEnd = 974956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType GetAggregate(AggregateSymbol agg, TypeArray typeArgsAll)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(agg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsAll);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetAggregate_Public_Static_AggregateType_AggregateSymbol_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0003C5DC File Offset: 0x0003A7DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974988, RefRangeEnd = 974989, XrefRangeStart = 974964, XrefRangeEnd = 974988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PointerType GetPointer(CType baseType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetPointer_Public_Static_PointerType_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerType>(intPtr3) : null;
			}
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0003C63C File Offset: 0x0003A83C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 975013, RefRangeEnd = 975041, XrefRangeStart = 974989, XrefRangeEnd = 975013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static NullableType GetNullable(CType pUnderlyingType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pUnderlyingType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetNullable_Public_Static_NullableType_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NullableType>(intPtr3) : null;
			}
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x0003C69C File Offset: 0x0003A89C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 975071, RefRangeEnd = 975078, XrefRangeStart = 975041, XrefRangeEnd = 975071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParameterModifierType GetParameterModifier(CType paramType, bool isOut)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paramType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOut;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetParameterModifier_Public_Static_ParameterModifierType_CType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParameterModifierType>(intPtr3) : null;
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x0003C710 File Offset: 0x0003A910
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975078, XrefRangeEnd = 975085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol GetNullable()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetNullable_Public_Static_AggregateSymbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0003C758 File Offset: 0x0003A958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975085, XrefRangeEnd = 975097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstType(CType typeSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth, bool denormMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denormMeth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Private_Static_CType_CType_TypeArray_TypeArray_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0003C7FC File Offset: 0x0003A9FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975097, XrefRangeEnd = 975109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType SubstType(AggregateType typeSrc, TypeArray typeArgsCls)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_AggregateType_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0003C874 File Offset: 0x0003AA74
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 975127, RefRangeEnd = 975134, XrefRangeStart = 975109, XrefRangeEnd = 975127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstType(CType typeSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Private_Static_CType_CType_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0003C904 File Offset: 0x0003AB04
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975156, RefRangeEnd = 975160, XrefRangeStart = 975134, XrefRangeEnd = 975156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray SubstTypeArray(TypeArray taSrc, SubstContext ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_SubstContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0003C97C File Offset: 0x0003AB7C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 975176, RefRangeEnd = 975183, XrefRangeStart = 975160, XrefRangeEnd = 975176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray SubstTypeArray(TypeArray taSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0003CA0C File Offset: 0x0003AC0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975183, XrefRangeEnd = 975187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray SubstTypeArray(TypeArray taSrc, TypeArray typeArgsCls)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0003CA84 File Offset: 0x0003AC84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 975194, RefRangeEnd = 975196, XrefRangeStart = 975187, XrefRangeEnd = 975194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType SubstTypeCore(AggregateType type, SubstContext ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeCore_Private_Static_AggregateType_AggregateType_SubstContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0003CAFC File Offset: 0x0003ACFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975207, RefRangeEnd = 975211, XrefRangeStart = 975196, XrefRangeEnd = 975207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstTypeCore(CType type, SubstContext pctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeCore_Private_Static_CType_CType_SubstContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0003CB74 File Offset: 0x0003AD74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975223, RefRangeEnd = 975224, XrefRangeStart = 975211, XrefRangeEnd = 975223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SubstEqualTypes(CType typeDst, CType typeSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth, bool denormMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref denormMeth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstEqualTypes_Public_Static_Boolean_CType_CType_TypeArray_TypeArray_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0003CC28 File Offset: 0x0003AE28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975241, RefRangeEnd = 975242, XrefRangeStart = 975224, XrefRangeEnd = 975241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SubstEqualTypeArrays(TypeArray taDst, TypeArray taSrc, TypeArray typeArgsCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taDst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsCls);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstEqualTypeArrays_Public_Static_Boolean_TypeArray_TypeArray_TypeArray_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0003CCC8 File Offset: 0x0003AEC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975251, RefRangeEnd = 975252, XrefRangeStart = 975242, XrefRangeEnd = 975251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SubstEqualTypesCore(CType typeDst, CType typeSrc, SubstContext pctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstEqualTypesCore_Private_Static_Boolean_CType_CType_SubstContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0003CD50 File Offset: 0x0003AF50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975254, RefRangeEnd = 975255, XrefRangeStart = 975252, XrefRangeEnd = 975254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TypeContainsType(CType type, CType typeFind)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeFind);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_TypeContainsType_Public_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0003CDC0 File Offset: 0x0003AFC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 975264, RefRangeEnd = 975267, XrefRangeStart = 975255, XrefRangeEnd = 975264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TypeContainsTyVars(CType type, TypeArray typeVars)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeVars);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_TypeContainsTyVars_Public_Static_Boolean_CType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0003CE30 File Offset: 0x0003B030
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 975271, RefRangeEnd = 975280, XrefRangeStart = 975267, XrefRangeEnd = 975271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateSymbol GetPredefAgg(PredefinedType pt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetPredefAgg_Public_Static_AggregateSymbol_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0003CE8C File Offset: 0x0003B08C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 975284, RefRangeEnd = 975286, XrefRangeStart = 975280, XrefRangeEnd = 975284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AggregateType SubstType(AggregateType typeSrc, SubstContext ctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_AggregateType_AggregateType_SubstContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0003CF04 File Offset: 0x0003B104
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975290, RefRangeEnd = 975291, XrefRangeStart = 975286, XrefRangeEnd = 975290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstType(CType typeSrc, SubstContext pctx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pctx);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_SubstContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0003CF7C File Offset: 0x0003B17C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 975298, RefRangeEnd = 975313, XrefRangeStart = 975291, XrefRangeEnd = 975298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstType(CType typeSrc, AggregateType atsCls)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCls);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0003CFF4 File Offset: 0x0003B1F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 975317, RefRangeEnd = 975319, XrefRangeStart = 975313, XrefRangeEnd = 975317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstType(CType typeSrc, AggregateType atsCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCls);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0003D084 File Offset: 0x0003B284
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975325, RefRangeEnd = 975326, XrefRangeStart = 975319, XrefRangeEnd = 975325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType SubstType(CType typeSrc, CType typeCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeCls);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_CType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0003D114 File Offset: 0x0003B314
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 975330, RefRangeEnd = 975334, XrefRangeStart = 975326, XrefRangeEnd = 975330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray SubstTypeArray(TypeArray taSrc, AggregateType atsCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCls);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x0003D1A4 File Offset: 0x0003B3A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 975341, RefRangeEnd = 975344, XrefRangeStart = 975334, XrefRangeEnd = 975341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeArray SubstTypeArray(TypeArray taSrc, AggregateType atsCls)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(taSrc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCls);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
		}

		// Token: 0x06000A3E RID: 2622 RVA: 0x0003D21C File Offset: 0x0003B41C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975361, RefRangeEnd = 975362, XrefRangeStart = 975344, XrefRangeEnd = 975361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SubstEqualTypes(CType typeDst, CType typeSrc, CType typeCls, TypeArray typeArgsMeth)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeCls);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgsMeth);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstEqualTypes_Private_Static_Boolean_CType_CType_CType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0003D2BC File Offset: 0x0003B4BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 975366, RefRangeEnd = 975368, XrefRangeStart = 975362, XrefRangeEnd = 975366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SubstEqualTypes(CType typeDst, CType typeSrc, CType typeCls)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeDst);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeCls);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_SubstEqualTypes_Public_Static_Boolean_CType_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0003D344 File Offset: 0x0003B544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975368, XrefRangeEnd = 975379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterType GetStdMethTypeVar(int iv)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref iv;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetStdMethTypeVar_Public_Static_TypeParameterType_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
			}
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0003D3A0 File Offset: 0x0003B5A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 975385, RefRangeEnd = 975386, XrefRangeStart = 975379, XrefRangeEnd = 975385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeParameterType GetTypeParameter(TypeParameterSymbol pSymbol)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pSymbol);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetTypeParameter_Public_Static_TypeParameterType_TypeParameterSymbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
			}
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0003D400 File Offset: 0x0003B600
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 975398, RefRangeEnd = 975401, XrefRangeStart = 975386, XrefRangeEnd = 975398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CType GetBestAccessibleType(AggregateSymbol context, CType typeSrc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_GetBestAccessibleType_Internal_Static_CType_AggregateSymbol_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0003D478 File Offset: 0x0003B678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975401, XrefRangeEnd = 975428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryVarianceAdjustmentToGetAccessibleType(AggregateSymbol context, AggregateType typeSrc, out CType typeDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_TryVarianceAdjustmentToGetAccessibleType_Private_Static_Boolean_AggregateSymbol_AggregateType_byref_CType_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			typeDst = ((intPtr4 == 0) ? null : new CType(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0003D518 File Offset: 0x0003B718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 975428, XrefRangeEnd = 975430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryArrayVarianceAdjustmentToGetAccessibleType(AggregateSymbol context, ArrayType typeSrc, out CType typeDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(context);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeSrc);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_TryArrayVarianceAdjustmentToGetAccessibleType_Private_Static_Boolean_AggregateSymbol_ArrayType_byref_CType_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			typeDst = ((intPtr4 == 0) ? null : new CType(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0003D5B8 File Offset: 0x0003B7B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 975483, RefRangeEnd = 975485, XrefRangeStart = 975430, XrefRangeEnd = 975483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InternalsVisibleTo(Assembly assemblyThatDefinesAttribute, Assembly assemblyToCheck)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assemblyThatDefinesAttribute);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assemblyToCheck);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.NativeMethodInfoPtr_InternalsVisibleTo_Internal_Static_Boolean_Assembly_Assembly_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0003D628 File Offset: 0x0003B828
		// Note: this type is marked as 'beforefieldinit'.
		static TypeManager()
		{
			Il2CppClassPointerStore<TypeManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "TypeManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeManager>.NativeClassPtr);
			TypeManager.NativeFieldInfoPtr_s_internalsVisibleToCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, "s_internalsVisibleToCache");
			TypeManager.NativeFieldInfoPtr_s_stvcMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, "s_stvcMethod");
			TypeManager.NativeMethodInfoPtr_GetArray_Public_Static_ArrayType_CType_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664725);
			TypeManager.NativeMethodInfoPtr_GetAggregate_Public_Static_AggregateType_AggregateSymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664726);
			TypeManager.NativeMethodInfoPtr_GetAggregate_Public_Static_AggregateType_AggregateSymbol_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664727);
			TypeManager.NativeMethodInfoPtr_GetPointer_Public_Static_PointerType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664728);
			TypeManager.NativeMethodInfoPtr_GetNullable_Public_Static_NullableType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664729);
			TypeManager.NativeMethodInfoPtr_GetParameterModifier_Public_Static_ParameterModifierType_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664730);
			TypeManager.NativeMethodInfoPtr_GetNullable_Public_Static_AggregateSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664731);
			TypeManager.NativeMethodInfoPtr_SubstType_Private_Static_CType_CType_TypeArray_TypeArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664732);
			TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_AggregateType_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664733);
			TypeManager.NativeMethodInfoPtr_SubstType_Private_Static_CType_CType_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664734);
			TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664735);
			TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664736);
			TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664737);
			TypeManager.NativeMethodInfoPtr_SubstTypeCore_Private_Static_AggregateType_AggregateType_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664738);
			TypeManager.NativeMethodInfoPtr_SubstTypeCore_Private_Static_CType_CType_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664739);
			TypeManager.NativeMethodInfoPtr_SubstEqualTypes_Public_Static_Boolean_CType_CType_TypeArray_TypeArray_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664740);
			TypeManager.NativeMethodInfoPtr_SubstEqualTypeArrays_Public_Static_Boolean_TypeArray_TypeArray_TypeArray_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664741);
			TypeManager.NativeMethodInfoPtr_SubstEqualTypesCore_Private_Static_Boolean_CType_CType_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664742);
			TypeManager.NativeMethodInfoPtr_TypeContainsType_Public_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664743);
			TypeManager.NativeMethodInfoPtr_TypeContainsTyVars_Public_Static_Boolean_CType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664744);
			TypeManager.NativeMethodInfoPtr_GetPredefAgg_Public_Static_AggregateSymbol_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664745);
			TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_AggregateType_AggregateType_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664746);
			TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_SubstContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664747);
			TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664748);
			TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664749);
			TypeManager.NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_CType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664750);
			TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664751);
			TypeManager.NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664752);
			TypeManager.NativeMethodInfoPtr_SubstEqualTypes_Private_Static_Boolean_CType_CType_CType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664753);
			TypeManager.NativeMethodInfoPtr_SubstEqualTypes_Public_Static_Boolean_CType_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664754);
			TypeManager.NativeMethodInfoPtr_GetStdMethTypeVar_Public_Static_TypeParameterType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664755);
			TypeManager.NativeMethodInfoPtr_GetTypeParameter_Public_Static_TypeParameterType_TypeParameterSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664756);
			TypeManager.NativeMethodInfoPtr_GetBestAccessibleType_Internal_Static_CType_AggregateSymbol_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664757);
			TypeManager.NativeMethodInfoPtr_TryVarianceAdjustmentToGetAccessibleType_Private_Static_Boolean_AggregateSymbol_AggregateType_byref_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664758);
			TypeManager.NativeMethodInfoPtr_TryArrayVarianceAdjustmentToGetAccessibleType_Private_Static_Boolean_AggregateSymbol_ArrayType_byref_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664759);
			TypeManager.NativeMethodInfoPtr_InternalsVisibleTo_Internal_Static_Boolean_Assembly_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, 100664760);
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x000020F4 File Offset: 0x000002F4
		public TypeManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0003D950 File Offset: 0x0003BB50
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0003D97B File Offset: 0x0003BB7B
		public unsafe static Dictionary<ValueTuple<Assembly, Assembly>, bool> s_internalsVisibleToCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeManager.NativeFieldInfoPtr_s_internalsVisibleToCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ValueTuple<Assembly, Assembly>, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeManager.NativeFieldInfoPtr_s_internalsVisibleToCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0003D990 File Offset: 0x0003BB90
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0003D9BB File Offset: 0x0003BBBB
		public unsafe static TypeManager.StdTypeVarColl s_stvcMethod
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TypeManager.NativeFieldInfoPtr_s_stvcMethod, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeManager.StdTypeVarColl>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TypeManager.NativeFieldInfoPtr_s_stvcMethod, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeFieldInfoPtr_s_internalsVisibleToCache;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeFieldInfoPtr_s_stvcMethod;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_GetArray_Public_Static_ArrayType_CType_Int32_Boolean_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_GetAggregate_Public_Static_AggregateType_AggregateSymbol_AggregateType_TypeArray_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_GetAggregate_Public_Static_AggregateType_AggregateSymbol_TypeArray_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_GetPointer_Public_Static_PointerType_CType_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_GetNullable_Public_Static_NullableType_CType_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr_GetParameterModifier_Public_Static_ParameterModifierType_CType_Boolean_0;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr_GetNullable_Public_Static_AggregateSymbol_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Private_Static_CType_CType_TypeArray_TypeArray_Boolean_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Public_Static_AggregateType_AggregateType_TypeArray_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Private_Static_CType_CType_TypeArray_TypeArray_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_SubstContext_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_TypeArray_TypeArray_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_TypeArray_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeCore_Private_Static_AggregateType_AggregateType_SubstContext_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeCore_Private_Static_CType_CType_SubstContext_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_SubstEqualTypes_Public_Static_Boolean_CType_CType_TypeArray_TypeArray_Boolean_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_SubstEqualTypeArrays_Public_Static_Boolean_TypeArray_TypeArray_TypeArray_TypeArray_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_SubstEqualTypesCore_Private_Static_Boolean_CType_CType_SubstContext_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_TypeContainsType_Public_Static_Boolean_CType_CType_0;

		// Token: 0x04000A95 RID: 2709
		private static readonly IntPtr NativeMethodInfoPtr_TypeContainsTyVars_Public_Static_Boolean_CType_TypeArray_0;

		// Token: 0x04000A96 RID: 2710
		private static readonly IntPtr NativeMethodInfoPtr_GetPredefAgg_Public_Static_AggregateSymbol_PredefinedType_0;

		// Token: 0x04000A97 RID: 2711
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Public_Static_AggregateType_AggregateType_SubstContext_0;

		// Token: 0x04000A98 RID: 2712
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_SubstContext_0;

		// Token: 0x04000A99 RID: 2713
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_AggregateType_0;

		// Token: 0x04000A9A RID: 2714
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_AggregateType_TypeArray_0;

		// Token: 0x04000A9B RID: 2715
		private static readonly IntPtr NativeMethodInfoPtr_SubstType_Public_Static_CType_CType_CType_TypeArray_0;

		// Token: 0x04000A9C RID: 2716
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_AggregateType_TypeArray_0;

		// Token: 0x04000A9D RID: 2717
		private static readonly IntPtr NativeMethodInfoPtr_SubstTypeArray_Public_Static_TypeArray_TypeArray_AggregateType_0;

		// Token: 0x04000A9E RID: 2718
		private static readonly IntPtr NativeMethodInfoPtr_SubstEqualTypes_Private_Static_Boolean_CType_CType_CType_TypeArray_0;

		// Token: 0x04000A9F RID: 2719
		private static readonly IntPtr NativeMethodInfoPtr_SubstEqualTypes_Public_Static_Boolean_CType_CType_CType_0;

		// Token: 0x04000AA0 RID: 2720
		private static readonly IntPtr NativeMethodInfoPtr_GetStdMethTypeVar_Public_Static_TypeParameterType_Int32_0;

		// Token: 0x04000AA1 RID: 2721
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeParameter_Public_Static_TypeParameterType_TypeParameterSymbol_0;

		// Token: 0x04000AA2 RID: 2722
		private static readonly IntPtr NativeMethodInfoPtr_GetBestAccessibleType_Internal_Static_CType_AggregateSymbol_CType_0;

		// Token: 0x04000AA3 RID: 2723
		private static readonly IntPtr NativeMethodInfoPtr_TryVarianceAdjustmentToGetAccessibleType_Private_Static_Boolean_AggregateSymbol_AggregateType_byref_CType_0;

		// Token: 0x04000AA4 RID: 2724
		private static readonly IntPtr NativeMethodInfoPtr_TryArrayVarianceAdjustmentToGetAccessibleType_Private_Static_Boolean_AggregateSymbol_ArrayType_byref_CType_0;

		// Token: 0x04000AA5 RID: 2725
		private static readonly IntPtr NativeMethodInfoPtr_InternalsVisibleTo_Internal_Static_Boolean_Assembly_Assembly_0;

		// Token: 0x020000CA RID: 202
		public sealed class StdTypeVarColl : Object
		{
			// Token: 0x06000A4C RID: 2636 RVA: 0x0003D9D0 File Offset: 0x0003BBD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974819, XrefRangeEnd = 974828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StdTypeVarColl()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeManager.StdTypeVarColl>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.StdTypeVarColl.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A4D RID: 2637 RVA: 0x0003DA1C File Offset: 0x0003BC1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974828, XrefRangeEnd = 974849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeParameterType GetTypeVarSym(int iv, bool fMeth)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref iv;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fMeth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.StdTypeVarColl.NativeMethodInfoPtr_GetTypeVarSym_Public_TypeParameterType_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeParameterType>(intPtr3) : null;
			}

			// Token: 0x06000A4E RID: 2638 RVA: 0x0003DA98 File Offset: 0x0003BC98
			// Note: this type is marked as 'beforefieldinit'.
			static StdTypeVarColl()
			{
				Il2CppClassPointerStore<TypeManager.StdTypeVarColl>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, "StdTypeVarColl");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeManager.StdTypeVarColl>.NativeClassPtr);
				TypeManager.StdTypeVarColl.NativeFieldInfoPtr_prgptvs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeManager.StdTypeVarColl>.NativeClassPtr, "prgptvs");
				TypeManager.StdTypeVarColl.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager.StdTypeVarColl>.NativeClassPtr, 100664762);
				TypeManager.StdTypeVarColl.NativeMethodInfoPtr_GetTypeVarSym_Public_TypeParameterType_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager.StdTypeVarColl>.NativeClassPtr, 100664763);
			}

			// Token: 0x06000A4F RID: 2639 RVA: 0x000020F4 File Offset: 0x000002F4
			public StdTypeVarColl(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002CF RID: 719
			// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0003DB00 File Offset: 0x0003BD00
			// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0003DB34 File Offset: 0x0003BD34
			public unsafe List<TypeParameterType> prgptvs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeManager.StdTypeVarColl.NativeFieldInfoPtr_prgptvs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TypeParameterType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeManager.StdTypeVarColl.NativeFieldInfoPtr_prgptvs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000AA6 RID: 2726
			private static readonly IntPtr NativeFieldInfoPtr_prgptvs;

			// Token: 0x04000AA7 RID: 2727
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000AA8 RID: 2728
			private static readonly IntPtr NativeMethodInfoPtr_GetTypeVarSym_Public_TypeParameterType_Int32_Boolean_0;
		}

		// Token: 0x020000CB RID: 203
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.Semantics.TypeManager/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAsasUnique : Object
		{
			// Token: 0x06000A52 RID: 2642 RVA: 0x0003DB5C File Offset: 0x0003BD5C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAsasUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A53 RID: 2643 RVA: 0x0003DBA8 File Offset: 0x0003BDA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974849, XrefRangeEnd = 974858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _InternalsVisibleTo_b__1(AssemblyName an)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(an);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__InternalsVisibleTo_b__1_Internal_Boolean_AssemblyName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000A54 RID: 2644 RVA: 0x0003DC10 File Offset: 0x0003BE10
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAsasUnique()
			{
				Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr);
				TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeFieldInfoPtr_assyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr, "assyName");
				TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr, 100664764);
				TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeMethodInfoPtr__InternalsVisibleTo_b__1_Internal_Boolean_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique>.NativeClassPtr, 100664765);
			}

			// Token: 0x06000A55 RID: 2645 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedAsasUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D0 RID: 720
			// (get) Token: 0x06000A56 RID: 2646 RVA: 0x0003DC78 File Offset: 0x0003BE78
			// (set) Token: 0x06000A57 RID: 2647 RVA: 0x0003DCAC File Offset: 0x0003BEAC
			public unsafe AssemblyName assyName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeFieldInfoPtr_assyName);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssemblyName>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TypeManager.ObjectCompilerGeneratedNPrivateSealedAsasUnique.NativeFieldInfoPtr_assyName), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000AA9 RID: 2729
			private static readonly IntPtr NativeFieldInfoPtr_assyName;

			// Token: 0x04000AAA RID: 2730
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000AAB RID: 2731
			private static readonly IntPtr NativeMethodInfoPtr__InternalsVisibleTo_b__1_Internal_Boolean_AssemblyName_0;
		}

		// Token: 0x020000CC RID: 204
		[ObfuscatedName("Microsoft.CSharp.RuntimeBinder.Semantics.TypeManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique : Object
		{
			// Token: 0x06000A58 RID: 2648 RVA: 0x0003DCD4 File Offset: 0x0003BED4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A59 RID: 2649 RVA: 0x0003DD20 File Offset: 0x0003BF20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974858, XrefRangeEnd = 974862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AssemblyName _InternalsVisibleTo_b__38_0(InternalsVisibleToAttribute ivta)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ivta);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeMethodInfoPtr__InternalsVisibleTo_b__38_0_Internal_AssemblyName_InternalsVisibleToAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssemblyName>(intPtr3) : null;
				}
			}

			// Token: 0x06000A5A RID: 2650 RVA: 0x0003DD90 File Offset: 0x0003BF90
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique()
			{
				Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TypeManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr);
				TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr, "<>9");
				TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr, "<>9__38_0");
				TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr, 100664767);
				TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeMethodInfoPtr__InternalsVisibleTo_b__38_0_Internal_AssemblyName_InternalsVisibleToAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>.NativeClassPtr, 100664768);
			}

			// Token: 0x06000A5B RID: 2651 RVA: 0x000020F4 File Offset: 0x000002F4
			public ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002D1 RID: 721
			// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0003DE0C File Offset: 0x0003C00C
			// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0003DE37 File Offset: 0x0003C037
			public unsafe static TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002D2 RID: 722
			// (get) Token: 0x06000A5E RID: 2654 RVA: 0x0003DE4C File Offset: 0x0003C04C
			// (set) Token: 0x06000A5F RID: 2655 RVA: 0x0003DE77 File Offset: 0x0003C077
			public unsafe static Func<InternalsVisibleToAttribute, AssemblyName> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<InternalsVisibleToAttribute, AssemblyName>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TypeManager.ObjectCompilerGeneratedNPrivateSealedObFu2InAsUnique.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000AAC RID: 2732
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000AAD RID: 2733
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x04000AAE RID: 2734
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000AAF RID: 2735
			private static readonly IntPtr NativeMethodInfoPtr__InternalsVisibleTo_b__38_0_Internal_AssemblyName_InternalsVisibleToAttribute_0;
		}
	}
}
