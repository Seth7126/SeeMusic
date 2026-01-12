using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200005A RID: 90
	public static class ExprFactory : Object
	{
		// Token: 0x06000475 RID: 1141 RVA: 0x0001D780 File Offset: 0x0001B980
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 970291, RefRangeEnd = 970305, XrefRangeStart = 970287, XrefRangeEnd = 970291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCall CreateCall(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, CType type, Expr arguments, ExprMemberGroup memberGroup, MethWithInst method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberGroup);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateCall_Public_Static_ExprCall_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_ExprMemberGroup_MethWithInst_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001D83C File Offset: 0x0001BA3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970309, RefRangeEnd = 970310, XrefRangeStart = 970305, XrefRangeEnd = 970309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprField CreateField(CType type, Expr optionalObject, FieldWithType field)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateField_Public_Static_ExprField_CType_Expr_FieldWithType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprField>(intPtr3) : null;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001D8CC File Offset: 0x0001BACC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970314, RefRangeEnd = 970315, XrefRangeStart = 970310, XrefRangeEnd = 970314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprArrayInit CreateArrayInit(CType type, Expr arguments, Expr argumentDimensions, Il2CppStructArray<int> dimSizes, int dimSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentDimensions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dimSizes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dimSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateArrayInit_Public_Static_ExprArrayInit_CType_Expr_Expr_Il2CppStructArray_1_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprArrayInit>(intPtr3) : null;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001D988 File Offset: 0x0001BB88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970319, RefRangeEnd = 970320, XrefRangeStart = 970315, XrefRangeEnd = 970319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprProperty CreateProperty(CType type, Expr optionalObjectThrough, Expr arguments, ExprMemberGroup memberGroup, PropWithType property, MethWithType setMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalObjectThrough);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberGroup);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(setMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateProperty_Public_Static_ExprProperty_CType_Expr_Expr_ExprMemberGroup_PropWithType_MethWithType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprProperty>(intPtr3) : null;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001DA60 File Offset: 0x0001BC60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970324, RefRangeEnd = 970325, XrefRangeStart = 970320, XrefRangeEnd = 970324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMemberGroup CreateMemGroup(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Name name, TypeArray typeArgs, EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique symKind, CType parentType, Expr obj, CMemberLookupResults memberLookupResults)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref symKind;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberLookupResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateMemGroup_Public_Static_ExprMemberGroup_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Name_TypeArray_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_CType_Expr_CMemberLookupResults_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMemberGroup>(intPtr3) : null;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001DB44 File Offset: 0x0001BD44
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 970349, RefRangeEnd = 970365, XrefRangeStart = 970325, XrefRangeEnd = 970349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMemberGroup CreateMemGroup(Expr obj, MethPropWithInst method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateMemGroup_Public_Static_ExprMemberGroup_Expr_MethPropWithInst_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMemberGroup>(intPtr3) : null;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001DBBC File Offset: 0x0001BDBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970369, RefRangeEnd = 970370, XrefRangeStart = 970365, XrefRangeEnd = 970369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUserDefinedConversion CreateUserDefinedConversion(Expr arg, Expr call, MethWithInst method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateUserDefinedConversion_Public_Static_ExprUserDefinedConversion_Expr_Expr_MethWithInst_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUserDefinedConversion>(intPtr3) : null;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001DC4C File Offset: 0x0001BE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 970370, XrefRangeEnd = 970371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCast CreateCast(CType type, Expr argument)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateCast_Public_Static_ExprCast_CType_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCast>(intPtr3) : null;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001DCC4 File Offset: 0x0001BEC4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 970375, RefRangeEnd = 970383, XrefRangeStart = 970371, XrefRangeEnd = 970375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCast CreateCast(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, CType type, Expr argument)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateCast_Public_Static_ExprCast_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCast>(intPtr3) : null;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001DD50 File Offset: 0x0001BF50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970387, RefRangeEnd = 970388, XrefRangeStart = 970383, XrefRangeEnd = 970387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprLocal CreateLocal(LocalVariableSymbol local)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(local);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateLocal_Public_Static_ExprLocal_LocalVariableSymbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprLocal>(intPtr3) : null;
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001DDB0 File Offset: 0x0001BFB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970392, RefRangeEnd = 970394, XrefRangeStart = 970388, XrefRangeEnd = 970392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBoundLambda CreateAnonymousMethod(AggregateType delegateType, Scope argumentScope, Expr expression)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(delegateType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentScope);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateAnonymousMethod_Public_Static_ExprBoundLambda_AggregateType_Scope_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBoundLambda>(intPtr3) : null;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0001DE40 File Offset: 0x0001C040
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 970406, RefRangeEnd = 970411, XrefRangeStart = 970394, XrefRangeEnd = 970406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMethodInfo CreateMethodInfo(MethPropWithInst mwi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mwi);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateMethodInfo_Public_Static_ExprMethodInfo_MethPropWithInst_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMethodInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970421, RefRangeEnd = 970422, XrefRangeStart = 970411, XrefRangeEnd = 970421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMethodInfo CreateMethodInfo(MethodSymbol method, AggregateType methodType, TypeArray methodParameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(methodParameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateMethodInfo_Public_Static_ExprMethodInfo_MethodSymbol_AggregateType_TypeArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMethodInfo>(intPtr3) : null;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0001DF30 File Offset: 0x0001C130
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970431, RefRangeEnd = 970433, XrefRangeStart = 970422, XrefRangeEnd = 970431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprPropertyInfo CreatePropertyInfo(PropertySymbol prop, AggregateType propertyType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prop);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(propertyType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreatePropertyInfo_Public_Static_ExprPropertyInfo_PropertySymbol_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprPropertyInfo>(intPtr3) : null;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0001DFA8 File Offset: 0x0001C1A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970442, RefRangeEnd = 970443, XrefRangeStart = 970433, XrefRangeEnd = 970442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprFieldInfo CreateFieldInfo(FieldSymbol field, AggregateType fieldType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fieldType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateFieldInfo_Public_Static_ExprFieldInfo_FieldSymbol_AggregateType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprFieldInfo>(intPtr3) : null;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0001E020 File Offset: 0x0001C220
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 970452, RefRangeEnd = 970468, XrefRangeStart = 970443, XrefRangeEnd = 970452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprTypeOf CreateTypeOf(CType sourceType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateTypeOf_Public_Static_ExprTypeOf_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprTypeOf>(intPtr3) : null;
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0001E080 File Offset: 0x0001C280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970472, RefRangeEnd = 970473, XrefRangeStart = 970468, XrefRangeEnd = 970472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUserLogicalOp CreateUserLogOp(CType type, Expr trueFalseCall, ExprCall operatorCall)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(trueFalseCall);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operatorCall);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateUserLogOp_Public_Static_ExprUserLogicalOp_CType_Expr_ExprCall_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUserLogicalOp>(intPtr3) : null;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0001E110 File Offset: 0x0001C310
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970477, RefRangeEnd = 970479, XrefRangeStart = 970473, XrefRangeEnd = 970477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConcat CreateConcat(Expr first, Expr second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateConcat_Public_Static_ExprConcat_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConcat>(intPtr3) : null;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0001E188 File Offset: 0x0001C388
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970492, RefRangeEnd = 970493, XrefRangeStart = 970479, XrefRangeEnd = 970492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConstant CreateStringConstant(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateStringConstant_Public_Static_ExprConstant_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConstant>(intPtr3) : null;
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001E1E8 File Offset: 0x0001C3E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970497, RefRangeEnd = 970499, XrefRangeStart = 970493, XrefRangeEnd = 970497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMultiGet CreateMultiGet(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, CType type, ExprMulti multi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(multi);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateMultiGet_Public_Static_ExprMultiGet_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_ExprMulti_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMultiGet>(intPtr3) : null;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0001E274 File Offset: 0x0001C474
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970503, RefRangeEnd = 970505, XrefRangeStart = 970499, XrefRangeEnd = 970503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprMulti CreateMulti(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, CType type, Expr left, Expr op)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateMulti_Public_Static_ExprMulti_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMulti>(intPtr3) : null;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0001E318 File Offset: 0x0001C518
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 970517, RefRangeEnd = 970522, XrefRangeStart = 970505, XrefRangeEnd = 970517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr CreateZeroInit(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateZeroInit_Public_Static_Expr_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001E378 File Offset: 0x0001C578
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 970526, RefRangeEnd = 970534, XrefRangeStart = 970522, XrefRangeEnd = 970526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConstant CreateConstant(CType type, ConstVal constVal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(constVal));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateConstant_Public_Static_ExprConstant_CType_ConstVal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConstant>(intPtr3) : null;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001E3F4 File Offset: 0x0001C5F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970555, RefRangeEnd = 970556, XrefRangeStart = 970534, XrefRangeEnd = 970555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConstant CreateIntegerConstant(int x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateIntegerConstant_Public_Static_ExprConstant_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConstant>(intPtr3) : null;
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0001E450 File Offset: 0x0001C650
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970577, RefRangeEnd = 970578, XrefRangeStart = 970556, XrefRangeEnd = 970577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConstant CreateBoolConstant(bool b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateBoolConstant_Public_Static_ExprConstant_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConstant>(intPtr3) : null;
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0001E4AC File Offset: 0x0001C6AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970582, RefRangeEnd = 970583, XrefRangeStart = 970578, XrefRangeEnd = 970582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprArrayIndex CreateArrayIndex(CType type, Expr array, Expr index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(index);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateArrayIndex_Public_Static_ExprArrayIndex_CType_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprArrayIndex>(intPtr3) : null;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001E53C File Offset: 0x0001C73C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 970587, RefRangeEnd = 970602, XrefRangeStart = 970583, XrefRangeEnd = 970587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp CreateBinop(ExpressionKind exprKind, CType type, Expr left, Expr right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exprKind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateBinop_Public_Static_ExprBinOp_ExpressionKind_CType_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001E5E0 File Offset: 0x0001C7E0
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 970606, RefRangeEnd = 970612, XrefRangeStart = 970602, XrefRangeEnd = 970606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUnaryOp CreateUnaryOp(ExpressionKind exprKind, CType type, Expr operand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exprKind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateUnaryOp_Public_Static_ExprUnaryOp_ExpressionKind_CType_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUnaryOp>(intPtr3) : null;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0001E66C File Offset: 0x0001C86C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970614, RefRangeEnd = 970618, XrefRangeStart = 970612, XrefRangeEnd = 970614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprOperator CreateOperator(ExpressionKind exprKind, CType type, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exprKind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateOperator_Public_Static_ExprOperator_ExpressionKind_CType_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprOperator>(intPtr3) : null;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001E710 File Offset: 0x0001C910
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970622, RefRangeEnd = 970623, XrefRangeStart = 970618, XrefRangeEnd = 970622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp CreateUserDefinedBinop(ExpressionKind exprKind, CType type, Expr left, Expr right, Expr call, MethPropWithInst userMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exprKind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateUserDefinedBinop_Public_Static_ExprBinOp_ExpressionKind_CType_Expr_Expr_Expr_MethPropWithInst_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970627, RefRangeEnd = 970628, XrefRangeStart = 970623, XrefRangeEnd = 970627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUnaryOp CreateUserDefinedUnaryOperator(ExpressionKind exprKind, CType type, Expr operand, ExprCall call, MethPropWithInst userMethod)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref exprKind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateUserDefinedUnaryOperator_Public_Static_ExprUnaryOp_ExpressionKind_CType_Expr_ExprCall_MethPropWithInst_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUnaryOp>(intPtr3) : null;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001E8A0 File Offset: 0x0001CAA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970629, RefRangeEnd = 970630, XrefRangeStart = 970628, XrefRangeEnd = 970629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprUnaryOp CreateNeg(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr operand)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateNeg_Public_Static_ExprUnaryOp_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprUnaryOp>(intPtr3) : null;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001E914 File Offset: 0x0001CB14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 970631, RefRangeEnd = 970634, XrefRangeStart = 970630, XrefRangeEnd = 970631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp CreateSequence(Expr first, Expr second)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateSequence_Public_Static_ExprBinOp_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001E98C File Offset: 0x0001CB8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970638, RefRangeEnd = 970640, XrefRangeStart = 970634, XrefRangeEnd = 970638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprAssignment CreateAssignment(Expr left, Expr right)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateAssignment_Public_Static_ExprAssignment_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprAssignment>(intPtr3) : null;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001EA04 File Offset: 0x0001CC04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970644, RefRangeEnd = 970645, XrefRangeStart = 970640, XrefRangeEnd = 970644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprNamedArgumentSpecification CreateNamedArgumentSpecification(Name name, Expr value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateNamedArgumentSpecification_Public_Static_ExprNamedArgumentSpecification_Name_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprNamedArgumentSpecification>(intPtr3) : null;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001EA7C File Offset: 0x0001CC7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970649, RefRangeEnd = 970653, XrefRangeStart = 970645, XrefRangeEnd = 970649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprWrap CreateWrap(Expr expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateWrap_Public_Static_ExprWrap_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprWrap>(intPtr3) : null;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001EADC File Offset: 0x0001CCDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970655, RefRangeEnd = 970657, XrefRangeStart = 970653, XrefRangeEnd = 970655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp CreateSave(ExprWrap wrap)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(wrap);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateSave_Public_Static_ExprBinOp_ExprWrap_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001EB3C File Offset: 0x0001CD3C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 970665, RefRangeEnd = 970672, XrefRangeStart = 970657, XrefRangeEnd = 970665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprConstant CreateNull()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateNull_Public_Static_ExprConstant_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprConstant>(intPtr3) : null;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001EB84 File Offset: 0x0001CD84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970682, RefRangeEnd = 970686, XrefRangeStart = 970672, XrefRangeEnd = 970682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AppendItemToList(Expr newItem, ref Expr first, ref Expr last)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newItem);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(first);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(last);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_AppendItemToList_Public_Static_Void_Expr_byref_Expr_byref_Expr_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			first = ((intPtr5 == 0) ? null : new Expr(intPtr5));
			IntPtr intPtr6 = intPtr2;
			last = ((intPtr6 == 0) ? null : new Expr(intPtr6));
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001EC40 File Offset: 0x0001CE40
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 970690, RefRangeEnd = 970701, XrefRangeStart = 970686, XrefRangeEnd = 970690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprList CreateList(Expr op1, Expr op2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprList>(intPtr3) : null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001ECB8 File Offset: 0x0001CEB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 970709, RefRangeEnd = 970711, XrefRangeStart = 970701, XrefRangeEnd = 970709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprList CreateList(Expr op1, Expr op2, Expr op3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprList>(intPtr3) : null;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001ED48 File Offset: 0x0001CF48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 970723, RefRangeEnd = 970724, XrefRangeStart = 970711, XrefRangeEnd = 970723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprList CreateList(Expr op1, Expr op2, Expr op3, Expr op4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(op1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op3);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprList>(intPtr3) : null;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001EDF0 File Offset: 0x0001CFF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970728, RefRangeEnd = 970732, XrefRangeStart = 970724, XrefRangeEnd = 970728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprClass CreateClass(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprFactory.NativeMethodInfoPtr_CreateClass_Public_Static_ExprClass_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprClass>(intPtr3) : null;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001EE50 File Offset: 0x0001D050
		// Note: this type is marked as 'beforefieldinit'.
		static ExprFactory()
		{
			Il2CppClassPointerStore<ExprFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr);
			ExprFactory.NativeMethodInfoPtr_CreateCall_Public_Static_ExprCall_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_ExprMemberGroup_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663947);
			ExprFactory.NativeMethodInfoPtr_CreateField_Public_Static_ExprField_CType_Expr_FieldWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663948);
			ExprFactory.NativeMethodInfoPtr_CreateArrayInit_Public_Static_ExprArrayInit_CType_Expr_Expr_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663949);
			ExprFactory.NativeMethodInfoPtr_CreateProperty_Public_Static_ExprProperty_CType_Expr_Expr_ExprMemberGroup_PropWithType_MethWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663950);
			ExprFactory.NativeMethodInfoPtr_CreateMemGroup_Public_Static_ExprMemberGroup_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Name_TypeArray_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_CType_Expr_CMemberLookupResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663951);
			ExprFactory.NativeMethodInfoPtr_CreateMemGroup_Public_Static_ExprMemberGroup_Expr_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663952);
			ExprFactory.NativeMethodInfoPtr_CreateUserDefinedConversion_Public_Static_ExprUserDefinedConversion_Expr_Expr_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663953);
			ExprFactory.NativeMethodInfoPtr_CreateCast_Public_Static_ExprCast_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663954);
			ExprFactory.NativeMethodInfoPtr_CreateCast_Public_Static_ExprCast_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663955);
			ExprFactory.NativeMethodInfoPtr_CreateLocal_Public_Static_ExprLocal_LocalVariableSymbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663956);
			ExprFactory.NativeMethodInfoPtr_CreateAnonymousMethod_Public_Static_ExprBoundLambda_AggregateType_Scope_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663957);
			ExprFactory.NativeMethodInfoPtr_CreateMethodInfo_Public_Static_ExprMethodInfo_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663958);
			ExprFactory.NativeMethodInfoPtr_CreateMethodInfo_Public_Static_ExprMethodInfo_MethodSymbol_AggregateType_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663959);
			ExprFactory.NativeMethodInfoPtr_CreatePropertyInfo_Public_Static_ExprPropertyInfo_PropertySymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663960);
			ExprFactory.NativeMethodInfoPtr_CreateFieldInfo_Public_Static_ExprFieldInfo_FieldSymbol_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663961);
			ExprFactory.NativeMethodInfoPtr_CreateTypeOf_Public_Static_ExprTypeOf_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663962);
			ExprFactory.NativeMethodInfoPtr_CreateUserLogOp_Public_Static_ExprUserLogicalOp_CType_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663963);
			ExprFactory.NativeMethodInfoPtr_CreateConcat_Public_Static_ExprConcat_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663964);
			ExprFactory.NativeMethodInfoPtr_CreateStringConstant_Public_Static_ExprConstant_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663965);
			ExprFactory.NativeMethodInfoPtr_CreateMultiGet_Public_Static_ExprMultiGet_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_ExprMulti_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663966);
			ExprFactory.NativeMethodInfoPtr_CreateMulti_Public_Static_ExprMulti_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663967);
			ExprFactory.NativeMethodInfoPtr_CreateZeroInit_Public_Static_Expr_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663968);
			ExprFactory.NativeMethodInfoPtr_CreateConstant_Public_Static_ExprConstant_CType_ConstVal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663969);
			ExprFactory.NativeMethodInfoPtr_CreateIntegerConstant_Public_Static_ExprConstant_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663970);
			ExprFactory.NativeMethodInfoPtr_CreateBoolConstant_Public_Static_ExprConstant_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663971);
			ExprFactory.NativeMethodInfoPtr_CreateArrayIndex_Public_Static_ExprArrayIndex_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663972);
			ExprFactory.NativeMethodInfoPtr_CreateBinop_Public_Static_ExprBinOp_ExpressionKind_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663973);
			ExprFactory.NativeMethodInfoPtr_CreateUnaryOp_Public_Static_ExprUnaryOp_ExpressionKind_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663974);
			ExprFactory.NativeMethodInfoPtr_CreateOperator_Public_Static_ExprOperator_ExpressionKind_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663975);
			ExprFactory.NativeMethodInfoPtr_CreateUserDefinedBinop_Public_Static_ExprBinOp_ExpressionKind_CType_Expr_Expr_Expr_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663976);
			ExprFactory.NativeMethodInfoPtr_CreateUserDefinedUnaryOperator_Public_Static_ExprUnaryOp_ExpressionKind_CType_Expr_ExprCall_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663977);
			ExprFactory.NativeMethodInfoPtr_CreateNeg_Public_Static_ExprUnaryOp_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663978);
			ExprFactory.NativeMethodInfoPtr_CreateSequence_Public_Static_ExprBinOp_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663979);
			ExprFactory.NativeMethodInfoPtr_CreateAssignment_Public_Static_ExprAssignment_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663980);
			ExprFactory.NativeMethodInfoPtr_CreateNamedArgumentSpecification_Public_Static_ExprNamedArgumentSpecification_Name_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663981);
			ExprFactory.NativeMethodInfoPtr_CreateWrap_Public_Static_ExprWrap_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663982);
			ExprFactory.NativeMethodInfoPtr_CreateSave_Public_Static_ExprBinOp_ExprWrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663983);
			ExprFactory.NativeMethodInfoPtr_CreateNull_Public_Static_ExprConstant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663984);
			ExprFactory.NativeMethodInfoPtr_AppendItemToList_Public_Static_Void_Expr_byref_Expr_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663985);
			ExprFactory.NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663986);
			ExprFactory.NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663987);
			ExprFactory.NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663988);
			ExprFactory.NativeMethodInfoPtr_CreateClass_Public_Static_ExprClass_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprFactory>.NativeClassPtr, 100663989);
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000020F4 File Offset: 0x000002F4
		public ExprFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeMethodInfoPtr_CreateCall_Public_Static_ExprCall_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_ExprMemberGroup_MethWithInst_0;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeMethodInfoPtr_CreateField_Public_Static_ExprField_CType_Expr_FieldWithType_0;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeMethodInfoPtr_CreateArrayInit_Public_Static_ExprArrayInit_CType_Expr_Expr_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeMethodInfoPtr_CreateProperty_Public_Static_ExprProperty_CType_Expr_Expr_ExprMemberGroup_PropWithType_MethWithType_0;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeMethodInfoPtr_CreateMemGroup_Public_Static_ExprMemberGroup_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Name_TypeArray_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_CType_Expr_CMemberLookupResults_0;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeMethodInfoPtr_CreateMemGroup_Public_Static_ExprMemberGroup_Expr_MethPropWithInst_0;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeMethodInfoPtr_CreateUserDefinedConversion_Public_Static_ExprUserDefinedConversion_Expr_Expr_MethWithInst_0;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeMethodInfoPtr_CreateCast_Public_Static_ExprCast_CType_Expr_0;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeMethodInfoPtr_CreateCast_Public_Static_ExprCast_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_0;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeMethodInfoPtr_CreateLocal_Public_Static_ExprLocal_LocalVariableSymbol_0;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeMethodInfoPtr_CreateAnonymousMethod_Public_Static_ExprBoundLambda_AggregateType_Scope_Expr_0;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeMethodInfoPtr_CreateMethodInfo_Public_Static_ExprMethodInfo_MethPropWithInst_0;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeMethodInfoPtr_CreateMethodInfo_Public_Static_ExprMethodInfo_MethodSymbol_AggregateType_TypeArray_0;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeMethodInfoPtr_CreatePropertyInfo_Public_Static_ExprPropertyInfo_PropertySymbol_AggregateType_0;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeMethodInfoPtr_CreateFieldInfo_Public_Static_ExprFieldInfo_FieldSymbol_AggregateType_0;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeMethodInfoPtr_CreateTypeOf_Public_Static_ExprTypeOf_CType_0;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_CreateUserLogOp_Public_Static_ExprUserLogicalOp_CType_Expr_ExprCall_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_CreateConcat_Public_Static_ExprConcat_Expr_Expr_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_CreateStringConstant_Public_Static_ExprConstant_String_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_CreateMultiGet_Public_Static_ExprMultiGet_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_ExprMulti_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr_CreateMulti_Public_Static_ExprMulti_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_Expr_0;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeMethodInfoPtr_CreateZeroInit_Public_Static_Expr_CType_0;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeMethodInfoPtr_CreateConstant_Public_Static_ExprConstant_CType_ConstVal_0;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeMethodInfoPtr_CreateIntegerConstant_Public_Static_ExprConstant_Int32_0;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeMethodInfoPtr_CreateBoolConstant_Public_Static_ExprConstant_Boolean_0;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeMethodInfoPtr_CreateArrayIndex_Public_Static_ExprArrayIndex_CType_Expr_Expr_0;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeMethodInfoPtr_CreateBinop_Public_Static_ExprBinOp_ExpressionKind_CType_Expr_Expr_0;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnaryOp_Public_Static_ExprUnaryOp_ExpressionKind_CType_Expr_0;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeMethodInfoPtr_CreateOperator_Public_Static_ExprOperator_ExpressionKind_CType_Expr_Expr_0;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeMethodInfoPtr_CreateUserDefinedBinop_Public_Static_ExprBinOp_ExpressionKind_CType_Expr_Expr_Expr_MethPropWithInst_0;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeMethodInfoPtr_CreateUserDefinedUnaryOperator_Public_Static_ExprUnaryOp_ExpressionKind_CType_Expr_ExprCall_MethPropWithInst_0;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeMethodInfoPtr_CreateNeg_Public_Static_ExprUnaryOp_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_0;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeMethodInfoPtr_CreateSequence_Public_Static_ExprBinOp_Expr_Expr_0;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeMethodInfoPtr_CreateAssignment_Public_Static_ExprAssignment_Expr_Expr_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeMethodInfoPtr_CreateNamedArgumentSpecification_Public_Static_ExprNamedArgumentSpecification_Name_Expr_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeMethodInfoPtr_CreateWrap_Public_Static_ExprWrap_Expr_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeMethodInfoPtr_CreateSave_Public_Static_ExprBinOp_ExprWrap_0;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeMethodInfoPtr_CreateNull_Public_Static_ExprConstant_0;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeMethodInfoPtr_AppendItemToList_Public_Static_Void_Expr_byref_Expr_byref_Expr_0;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_0;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_Expr_0;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeMethodInfoPtr_CreateList_Public_Static_ExprList_Expr_Expr_Expr_Expr_0;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeMethodInfoPtr_CreateClass_Public_Static_ExprClass_CType_0;
	}
}
