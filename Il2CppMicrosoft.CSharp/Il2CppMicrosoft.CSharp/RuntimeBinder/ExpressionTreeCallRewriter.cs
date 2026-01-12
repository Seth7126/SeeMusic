using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder
{
	// Token: 0x0200001A RID: 26
	public sealed class ExpressionTreeCallRewriter : ExprVisitorBase
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00008008 File Offset: 0x00006208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960789, XrefRangeEnd = 960799, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionTreeCallRewriter(Il2CppReferenceArray<Expression> listOfParameters)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listOfParameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000806C File Offset: 0x0000626C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960799, XrefRangeEnd = 960817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression Rewrite(ExprBinOp binOp, Il2CppReferenceArray<Expression> listOfParameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binOp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(listOfParameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_Rewrite_Public_Static_Expression_ExprBinOp_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000080E4 File Offset: 0x000062E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960817, XrefRangeEnd = 960822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitSAVE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_VisitSAVE_Protected_Virtual_Expr_ExprBinOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00008154 File Offset: 0x00006354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960822, XrefRangeEnd = 960864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitCALL(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_VisitCALL_Protected_Virtual_Expr_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000081C4 File Offset: 0x000063C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960864, XrefRangeEnd = 960870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitWRAP(ExprWrap pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_VisitWRAP_Protected_Virtual_Expr_ExprWrap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00008234 File Offset: 0x00006434
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960870, XrefRangeEnd = 960875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateLambda(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateLambda_Private_Expr_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000082A4 File Offset: 0x000064A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 960920, RefRangeEnd = 960921, XrefRangeStart = 960875, XrefRangeEnd = 960920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateCall(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateCall_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00008314 File Offset: 0x00006514
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 960944, RefRangeEnd = 960945, XrefRangeStart = 960921, XrefRangeEnd = 960944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateArrayIndex(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateArrayIndex_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00008384 File Offset: 0x00006584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 960959, RefRangeEnd = 960960, XrefRangeStart = 960945, XrefRangeEnd = 960959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateConvert(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateConvert_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000083F4 File Offset: 0x000065F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 960975, RefRangeEnd = 960976, XrefRangeStart = 960960, XrefRangeEnd = 960975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateProperty(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateProperty_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00008464 File Offset: 0x00006664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 960989, RefRangeEnd = 960990, XrefRangeStart = 960976, XrefRangeEnd = 960989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateField(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateField_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000084D4 File Offset: 0x000066D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960990, XrefRangeEnd = 961002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateInvoke(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateInvoke_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00008544 File Offset: 0x00006744
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961017, RefRangeEnd = 961018, XrefRangeStart = 961002, XrefRangeEnd = 961017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateNew(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateNew_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000085B4 File Offset: 0x000067B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961029, RefRangeEnd = 961030, XrefRangeStart = 961018, XrefRangeEnd = 961029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression GenerateConstantType(ExprCall pExpr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateConstantType_Private_Static_Expression_ExprCall_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00008614 File Offset: 0x00006814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961040, RefRangeEnd = 961041, XrefRangeStart = 961030, XrefRangeEnd = 961040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateAssignment(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateAssignment_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008684 File Offset: 0x00006884
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961049, RefRangeEnd = 961050, XrefRangeStart = 961041, XrefRangeEnd = 961049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateBinaryOperator(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateBinaryOperator_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000086F4 File Offset: 0x000068F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961071, RefRangeEnd = 961072, XrefRangeStart = 961050, XrefRangeEnd = 961071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateUserDefinedBinaryOperator(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateUserDefinedBinaryOperator_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008764 File Offset: 0x00006964
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961087, RefRangeEnd = 961088, XrefRangeStart = 961072, XrefRangeEnd = 961087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateUnaryOperator(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateUnaryOperator_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000087D4 File Offset: 0x000069D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 961098, RefRangeEnd = 961099, XrefRangeStart = 961088, XrefRangeEnd = 961098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GenerateUserDefinedUnaryOperator(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateUserDefinedUnaryOperator_Private_Expression_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00008844 File Offset: 0x00006A44
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 961125, RefRangeEnd = 961148, XrefRangeStart = 961099, XrefRangeEnd = 961125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GetExpression(Expr pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GetExpression_Private_Expression_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000088B4 File Offset: 0x00006AB4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 961168, RefRangeEnd = 961174, XrefRangeStart = 961148, XrefRangeEnd = 961168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<Expression> GetArgumentsFromArrayInit(ExprArrayInit arrinit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arrinit);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.NativeMethodInfoPtr_GetArgumentsFromArrayInit_Private_Il2CppReferenceArray_1_Expression_ExprArrayInit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008924 File Offset: 0x00006B24
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionTreeCallRewriter()
		{
			Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder", "ExpressionTreeCallRewriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr);
			ExpressionTreeCallRewriter.NativeFieldInfoPtr__DictionaryOfParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, "_DictionaryOfParameters");
			ExpressionTreeCallRewriter.NativeFieldInfoPtr__ListOfParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, "_ListOfParameters");
			ExpressionTreeCallRewriter.NativeFieldInfoPtr__currentParameterIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, "_currentParameterIndex");
			ExpressionTreeCallRewriter.NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663444);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_Rewrite_Public_Static_Expression_ExprBinOp_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663445);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_VisitSAVE_Protected_Virtual_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663446);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_VisitCALL_Protected_Virtual_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663447);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_VisitWRAP_Protected_Virtual_Expr_ExprWrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663448);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateLambda_Private_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663449);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateCall_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663450);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateArrayIndex_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663451);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateConvert_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663452);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateProperty_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663453);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateField_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663454);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateInvoke_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663455);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateNew_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663456);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateConstantType_Private_Static_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663457);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateAssignment_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663458);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateBinaryOperator_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663459);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateUserDefinedBinaryOperator_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663460);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateUnaryOperator_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663461);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GenerateUserDefinedUnaryOperator_Private_Expression_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663462);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GetExpression_Private_Expression_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663463);
			ExpressionTreeCallRewriter.NativeMethodInfoPtr_GetArgumentsFromArrayInit_Private_Il2CppReferenceArray_1_Expression_ExprArrayInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, 100663464);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00008B34 File Offset: 0x00006D34
		public ExpressionTreeCallRewriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00008B40 File Offset: 0x00006D40
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00008B74 File Offset: 0x00006D74
		public unsafe Dictionary<ExprCall, Expression> _DictionaryOfParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.NativeFieldInfoPtr__DictionaryOfParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ExprCall, Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.NativeFieldInfoPtr__DictionaryOfParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00008B9C File Offset: 0x00006D9C
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00008BD0 File Offset: 0x00006DD0
		public unsafe Il2CppReferenceArray<Expression> _ListOfParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.NativeFieldInfoPtr__ListOfParameters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.NativeFieldInfoPtr__ListOfParameters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00008BF8 File Offset: 0x00006DF8
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00008C20 File Offset: 0x00006E20
		public unsafe int _currentParameterIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.NativeFieldInfoPtr__currentParameterIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.NativeFieldInfoPtr__currentParameterIndex)) = value;
			}
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr__DictionaryOfParameters;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr__ListOfParameters;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr__currentParameterIndex;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_Rewrite_Public_Static_Expression_ExprBinOp_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_VisitSAVE_Protected_Virtual_Expr_ExprBinOp_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_VisitCALL_Protected_Virtual_Expr_ExprCall_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_VisitWRAP_Protected_Virtual_Expr_ExprWrap_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_GenerateLambda_Private_Expr_ExprCall_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCall_Private_Expression_ExprCall_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_GenerateArrayIndex_Private_Expression_ExprCall_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConvert_Private_Expression_ExprCall_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_GenerateProperty_Private_Expression_ExprCall_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_GenerateField_Private_Expression_ExprCall_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_GenerateInvoke_Private_Expression_ExprCall_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_GenerateNew_Private_Expression_ExprCall_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConstantType_Private_Static_Expression_ExprCall_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_GenerateAssignment_Private_Expression_ExprCall_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBinaryOperator_Private_Expression_ExprCall_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedBinaryOperator_Private_Expression_ExprCall_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUnaryOperator_Private_Expression_ExprCall_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedUnaryOperator_Private_Expression_ExprCall_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_GetExpression_Private_Expression_Expr_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_GetArgumentsFromArrayInit_Private_Il2CppReferenceArray_1_Expression_ExprArrayInit_0;

		// Token: 0x0200001B RID: 27
		public sealed class ExpressionExpr : Expr
		{
			// Token: 0x0600011E RID: 286 RVA: 0x00008C44 File Offset: 0x00006E44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 960787, XrefRangeEnd = 960789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpressionExpr(Expression e)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionTreeCallRewriter.ExpressionExpr>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeCallRewriter.ExpressionExpr.NativeMethodInfoPtr__ctor_Public_Void_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600011F RID: 287 RVA: 0x00008CA8 File Offset: 0x00006EA8
			// Note: this type is marked as 'beforefieldinit'.
			static ExpressionExpr()
			{
				Il2CppClassPointerStore<ExpressionTreeCallRewriter.ExpressionExpr>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionTreeCallRewriter>.NativeClassPtr, "ExpressionExpr");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionTreeCallRewriter.ExpressionExpr>.NativeClassPtr);
				ExpressionTreeCallRewriter.ExpressionExpr.NativeFieldInfoPtr_Expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionTreeCallRewriter.ExpressionExpr>.NativeClassPtr, "Expression");
				ExpressionTreeCallRewriter.ExpressionExpr.NativeMethodInfoPtr__ctor_Public_Void_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeCallRewriter.ExpressionExpr>.NativeClassPtr, 100663465);
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00008CFB File Offset: 0x00006EFB
			public ExpressionExpr(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000121 RID: 289 RVA: 0x00008D04 File Offset: 0x00006F04
			// (set) Token: 0x06000122 RID: 290 RVA: 0x00008D38 File Offset: 0x00006F38
			public unsafe Expression Expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.ExpressionExpr.NativeFieldInfoPtr_Expression);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionTreeCallRewriter.ExpressionExpr.NativeFieldInfoPtr_Expression), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeFieldInfoPtr_Expression;

			// Token: 0x040000F4 RID: 244
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_0;
		}
	}
}
