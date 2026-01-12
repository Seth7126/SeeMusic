using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic.Utils
{
	// Token: 0x0200035C RID: 860
	public static class ExpressionVisitorUtils : Object
	{
		// Token: 0x06001C3F RID: 7231 RVA: 0x0009E658 File Offset: 0x0009C858
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 875421, RefRangeEnd = 875423, XrefRangeStart = 875412, XrefRangeEnd = 875421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Expression> VisitBlockExpressions(ExpressionVisitor visitor, BlockExpression block)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(block);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitorUtils.NativeMethodInfoPtr_VisitBlockExpressions_Public_Static_Il2CppReferenceArray_1_Expression_ExpressionVisitor_BlockExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x0009E6D0 File Offset: 0x0009C8D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 875442, RefRangeEnd = 875443, XrefRangeStart = 875423, XrefRangeEnd = 875442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterExpression> VisitParameters(ExpressionVisitor visitor, IParameterProvider nodes, string callerName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(callerName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitorUtils.NativeMethodInfoPtr_VisitParameters_Public_Static_Il2CppReferenceArray_1_ParameterExpression_ExpressionVisitor_IParameterProvider_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterExpression>>(intPtr3) : null;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0009E760 File Offset: 0x0009C960
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 875459, RefRangeEnd = 875465, XrefRangeStart = 875443, XrefRangeEnd = 875459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Expression> VisitArguments(ExpressionVisitor visitor, IArgumentProvider nodes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visitor);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionVisitorUtils.NativeMethodInfoPtr_VisitArguments_Public_Static_Il2CppReferenceArray_1_Expression_ExpressionVisitor_IArgumentProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x0009E7D8 File Offset: 0x0009C9D8
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionVisitorUtils()
		{
			Il2CppClassPointerStore<ExpressionVisitorUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic.Utils", "ExpressionVisitorUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionVisitorUtils>.NativeClassPtr);
			ExpressionVisitorUtils.NativeMethodInfoPtr_VisitBlockExpressions_Public_Static_Il2CppReferenceArray_1_Expression_ExpressionVisitor_BlockExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitorUtils>.NativeClassPtr, 100666777);
			ExpressionVisitorUtils.NativeMethodInfoPtr_VisitParameters_Public_Static_Il2CppReferenceArray_1_ParameterExpression_ExpressionVisitor_IParameterProvider_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitorUtils>.NativeClassPtr, 100666778);
			ExpressionVisitorUtils.NativeMethodInfoPtr_VisitArguments_Public_Static_Il2CppReferenceArray_1_Expression_ExpressionVisitor_IArgumentProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionVisitorUtils>.NativeClassPtr, 100666779);
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x00002075 File Offset: 0x00000275
		public ExpressionVisitorUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400130B RID: 4875
		private static readonly IntPtr NativeMethodInfoPtr_VisitBlockExpressions_Public_Static_Il2CppReferenceArray_1_Expression_ExpressionVisitor_BlockExpression_0;

		// Token: 0x0400130C RID: 4876
		private static readonly IntPtr NativeMethodInfoPtr_VisitParameters_Public_Static_Il2CppReferenceArray_1_ParameterExpression_ExpressionVisitor_IParameterProvider_String_0;

		// Token: 0x0400130D RID: 4877
		private static readonly IntPtr NativeMethodInfoPtr_VisitArguments_Public_Static_Il2CppReferenceArray_1_Expression_ExpressionVisitor_IArgumentProvider_0;
	}
}
