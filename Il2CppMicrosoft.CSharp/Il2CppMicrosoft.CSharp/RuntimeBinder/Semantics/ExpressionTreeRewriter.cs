using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B5 RID: 181
	public sealed class ExpressionTreeRewriter : ExprVisitorBase
	{
		// Token: 0x060008E9 RID: 2281 RVA: 0x000356A0 File Offset: 0x000338A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973755, RefRangeEnd = 973756, XrefRangeStart = 973749, XrefRangeEnd = 973755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprBinOp Rewrite(ExprBoundLambda expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_Rewrite_Public_Static_ExprBinOp_ExprBoundLambda_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x00035700 File Offset: 0x00033900
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973756, XrefRangeEnd = 973757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr Dispatch(Expr expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_Dispatch_Protected_Virtual_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00035770 File Offset: 0x00033970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973757, XrefRangeEnd = 973770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitASSIGNMENT(ExprAssignment assignment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assignment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitASSIGNMENT_Protected_Virtual_Expr_ExprAssignment_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x000357E0 File Offset: 0x000339E0
		[CallerCount(0)]
		public unsafe override Expr VisitMULTIGET(ExprMultiGet pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitMULTIGET_Protected_Virtual_Expr_ExprMultiGet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x00035850 File Offset: 0x00033A50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973770, XrefRangeEnd = 973773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitMULTI(ExprMulti pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitMULTI_Protected_Virtual_Expr_ExprMulti_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x000358C0 File Offset: 0x00033AC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973825, RefRangeEnd = 973826, XrefRangeStart = 973773, XrefRangeEnd = 973825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprBinOp VisitBoundLambda(ExprBoundLambda anonmeth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anonmeth);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitBoundLambda_Private_ExprBinOp_ExprBoundLambda_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprBinOp>(intPtr3) : null;
			}
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00035930 File Offset: 0x00033B30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973826, XrefRangeEnd = 973827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitCONSTANT(ExprConstant expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCONSTANT_Protected_Virtual_Expr_ExprConstant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x000359A0 File Offset: 0x00033BA0
		[CallerCount(0)]
		public unsafe override Expr VisitLOCAL(ExprLocal local)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(local);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitLOCAL_Protected_Virtual_Expr_ExprLocal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x00035A10 File Offset: 0x00033C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973827, XrefRangeEnd = 973833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitFIELD(ExprField expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitFIELD_Protected_Virtual_Expr_ExprField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00035A80 File Offset: 0x00033C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973833, XrefRangeEnd = 973835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitUSERDEFINEDCONVERSION(ExprUserDefinedConversion expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitUSERDEFINEDCONVERSION_Protected_Virtual_Expr_ExprUserDefinedConversion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00035AF0 File Offset: 0x00033CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973835, XrefRangeEnd = 973841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitCAST(ExprCast pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCAST_Protected_Virtual_Expr_ExprCast_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00035B60 File Offset: 0x00033D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973841, XrefRangeEnd = 973850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitCONCAT(ExprConcat expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCONCAT_Protected_Virtual_Expr_ExprConcat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00035BD0 File Offset: 0x00033DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973850, XrefRangeEnd = 973853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitBINOP(ExprBinOp expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitBINOP_Protected_Virtual_Expr_ExprBinOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x00035C40 File Offset: 0x00033E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973853, XrefRangeEnd = 973856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitUNARYOP(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitUNARYOP_Protected_Virtual_Expr_ExprUnaryOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x00035CB0 File Offset: 0x00033EB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973856, XrefRangeEnd = 973864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitARRAYINDEX(ExprArrayIndex pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitARRAYINDEX_Protected_Virtual_Expr_ExprArrayIndex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x00035D20 File Offset: 0x00033F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973864, XrefRangeEnd = 973880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitCALL(ExprCall expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCALL_Protected_Virtual_Expr_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x00035D90 File Offset: 0x00033F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973880, XrefRangeEnd = 973886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitPROP(ExprProperty expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitPROP_Protected_Virtual_Expr_ExprProperty_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x00035E00 File Offset: 0x00034000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973886, XrefRangeEnd = 973894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitARRINIT(ExprArrayInit expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitARRINIT_Protected_Virtual_Expr_ExprArrayInit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00035E70 File Offset: 0x00034070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitZEROINIT(ExprZeroInit expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitZEROINIT_Protected_Virtual_Expr_ExprZeroInit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x00035EE0 File Offset: 0x000340E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expr VisitTYPEOF(ExprTypeOf expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_VisitTYPEOF_Protected_Virtual_Expr_ExprTypeOf_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00035F50 File Offset: 0x00034150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973894, XrefRangeEnd = 973899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateDelegateInvoke(ExprCall expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateDelegateInvoke_Private_Expr_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x00035FC0 File Offset: 0x000341C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973944, RefRangeEnd = 973945, XrefRangeStart = 973899, XrefRangeEnd = 973944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateBuiltInBinaryOperator(ExprBinOp expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateBuiltInBinaryOperator_Private_Expr_ExprBinOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x00036030 File Offset: 0x00034230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973945, RefRangeEnd = 973946, XrefRangeStart = 973945, XrefRangeEnd = 973945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateBuiltInUnaryOperator(ExprUnaryOp expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateBuiltInUnaryOperator_Private_Expr_ExprUnaryOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x000360A0 File Offset: 0x000342A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973962, RefRangeEnd = 973963, XrefRangeStart = 973946, XrefRangeEnd = 973962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateUserDefinedBinaryOperator(ExprBinOp expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedBinaryOperator_Private_Expr_ExprBinOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x00036110 File Offset: 0x00034310
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973973, RefRangeEnd = 973974, XrefRangeStart = 973963, XrefRangeEnd = 973973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateUserDefinedUnaryOperator(ExprUnaryOp expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedUnaryOperator_Private_Expr_ExprUnaryOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00036180 File Offset: 0x00034380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973990, RefRangeEnd = 973991, XrefRangeStart = 973974, XrefRangeEnd = 973990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateUserDefinedComparisonOperator(ExprBinOp expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedComparisonOperator_Private_Expr_ExprBinOp_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x000361F0 File Offset: 0x000343F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973996, RefRangeEnd = 973997, XrefRangeStart = 973991, XrefRangeEnd = 973996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateConversion(Expr arg, CType CType, bool bChecked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(CType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bChecked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConversion_Private_Expr_Expr_CType_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x00036288 File Offset: 0x00034488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973997, XrefRangeEnd = 973999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr GenerateConversionWithSource(Expr pTarget, CType pType, bool bChecked)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pTarget);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bChecked;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConversionWithSource_Private_Static_Expr_Expr_CType_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00036314 File Offset: 0x00034514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973999, XrefRangeEnd = 974002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateValueAccessConversion(Expr pArgument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pArgument);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateValueAccessConversion_Private_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00036384 File Offset: 0x00034584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974002, XrefRangeEnd = 974004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateUserDefinedConversion(Expr arg, CType type, MethWithInst method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Expr_Expr_CType_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00036424 File Offset: 0x00034624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974029, RefRangeEnd = 974030, XrefRangeStart = 974004, XrefRangeEnd = 974029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr GenerateUserDefinedConversion(Expr arg, CType CType, Expr target, MethWithInst method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(CType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Static_Expr_Expr_CType_Expr_MethWithInst_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x000364CC File Offset: 0x000346CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 974035, RefRangeEnd = 974037, XrefRangeStart = 974030, XrefRangeEnd = 974035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateUserDefinedConversion(ExprUserDefinedConversion pExpr, Expr pArgument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pArgument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Expr_ExprUserDefinedConversion_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00036554 File Offset: 0x00034754
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 974041, RefRangeEnd = 974043, XrefRangeStart = 974037, XrefRangeEnd = 974041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr GenerateParameter(string name, CType CType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(CType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateParameter_Private_Static_Expr_String_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x000365CC File Offset: 0x000347CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974043, XrefRangeEnd = 974047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MethodSymbol GetPreDefMethod(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique pdm)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pdm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GetPreDefMethod_Private_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodSymbol>(intPtr3) : null;
			}
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x00036628 File Offset: 0x00034828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974047, XrefRangeEnd = 974048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprTypeOf CreateTypeOf(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_CreateTypeOf_Private_Static_ExprTypeOf_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprTypeOf>(intPtr3) : null;
			}
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00036688 File Offset: 0x00034888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974048, XrefRangeEnd = 974055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr CreateWraps(ExprBoundLambda anonmeth)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(anonmeth);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_CreateWraps_Private_Static_Expr_ExprBoundLambda_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600090D RID: 2317 RVA: 0x000366E8 File Offset: 0x000348E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974055, XrefRangeEnd = 974060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateConstructor(ExprCall expr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConstructor_Private_Expr_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x00036758 File Offset: 0x00034958
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 974082, RefRangeEnd = 974088, XrefRangeStart = 974060, XrefRangeEnd = 974082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateArgsList(Expr oldArgs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldArgs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateArgsList_Private_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x000367C8 File Offset: 0x000349C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974106, RefRangeEnd = 974107, XrefRangeStart = 974088, XrefRangeEnd = 974106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr GenerateIndexList(Expr oldIndices)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldIndices);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateIndexList_Private_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000910 RID: 2320 RVA: 0x00036838 File Offset: 0x00034A38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 974117, RefRangeEnd = 974120, XrefRangeStart = 974107, XrefRangeEnd = 974117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expr GenerateConstant(Expr expr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConstant_Private_Static_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x00036898 File Offset: 0x00034A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974120, XrefRangeEnd = 974139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCall GenerateCall(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique pdm, Expr arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pdm;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x0003690C File Offset: 0x00034B0C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 974159, RefRangeEnd = 974182, XrefRangeStart = 974139, XrefRangeEnd = 974159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCall GenerateCall(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique pdm, Expr arg1, Expr arg2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pdm;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00036998 File Offset: 0x00034B98
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 974202, RefRangeEnd = 974206, XrefRangeStart = 974182, XrefRangeEnd = 974202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCall GenerateCall(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique pdm, Expr arg1, Expr arg2, Expr arg3)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pdm;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00036A3C File Offset: 0x00034C3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974226, RefRangeEnd = 974227, XrefRangeStart = 974206, XrefRangeEnd = 974226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprCall GenerateCall(EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique pdm, Expr arg1, Expr arg2, Expr arg3, Expr arg4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pdm;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg1);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg3);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg4);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00036AF8 File Offset: 0x00034CF8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 974238, RefRangeEnd = 974246, XrefRangeStart = 974227, XrefRangeEnd = 974238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ExprArrayInit GenerateParamsArray(Expr args, PredefinedType pt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateParamsArray_Private_Static_ExprArrayInit_Expr_PredefinedType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprArrayInit>(intPtr3) : null;
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00036B6C File Offset: 0x00034D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 974266, RefRangeEnd = 974267, XrefRangeStart = 974246, XrefRangeEnd = 974266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FixLiftedUserDefinedBinaryOperators(ExprBinOp expr, ref Expr pp1, ref Expr pp2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expr);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(pp1);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(pp2);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_FixLiftedUserDefinedBinaryOperators_Private_Static_Void_ExprBinOp_byref_Expr_byref_Expr_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			pp1 = ((intPtr5 == 0) ? null : new Expr(intPtr5));
			IntPtr intPtr6 = intPtr2;
			pp2 = ((intPtr6 == 0) ? null : new Expr(intPtr6));
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00036C28 File Offset: 0x00034E28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 974270, RefRangeEnd = 974272, XrefRangeStart = 974267, XrefRangeEnd = 974270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableValueType(CType pType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_IsNullableValueType_Private_Static_Boolean_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00036C80 File Offset: 0x00034E80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 974272, XrefRangeEnd = 974276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNullableValueAccess(Expr pExpr, Expr pObject)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_IsNullableValueAccess_Private_Static_Boolean_Expr_Expr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00036CF0 File Offset: 0x00034EF0
		[CallerCount(0)]
		public unsafe static bool isEnumToDecimalConversion(CType argtype, CType desttype)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(argtype);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(desttype);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr_isEnumToDecimalConversion_Private_Static_Boolean_CType_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00036D60 File Offset: 0x00034F60
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionTreeRewriter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionTreeRewriter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x00036DAC File Offset: 0x00034FAC
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionTreeRewriter()
		{
			Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExpressionTreeRewriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr);
			ExpressionTreeRewriter.NativeMethodInfoPtr_Rewrite_Public_Static_ExprBinOp_ExprBoundLambda_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664526);
			ExpressionTreeRewriter.NativeMethodInfoPtr_Dispatch_Protected_Virtual_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664527);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitASSIGNMENT_Protected_Virtual_Expr_ExprAssignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664528);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitMULTIGET_Protected_Virtual_Expr_ExprMultiGet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664529);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitMULTI_Protected_Virtual_Expr_ExprMulti_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664530);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitBoundLambda_Private_ExprBinOp_ExprBoundLambda_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664531);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCONSTANT_Protected_Virtual_Expr_ExprConstant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664532);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitLOCAL_Protected_Virtual_Expr_ExprLocal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664533);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitFIELD_Protected_Virtual_Expr_ExprField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664534);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitUSERDEFINEDCONVERSION_Protected_Virtual_Expr_ExprUserDefinedConversion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664535);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCAST_Protected_Virtual_Expr_ExprCast_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664536);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCONCAT_Protected_Virtual_Expr_ExprConcat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664537);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitBINOP_Protected_Virtual_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664538);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitUNARYOP_Protected_Virtual_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664539);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitARRAYINDEX_Protected_Virtual_Expr_ExprArrayIndex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664540);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitCALL_Protected_Virtual_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664541);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitPROP_Protected_Virtual_Expr_ExprProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664542);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitARRINIT_Protected_Virtual_Expr_ExprArrayInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664543);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitZEROINIT_Protected_Virtual_Expr_ExprZeroInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664544);
			ExpressionTreeRewriter.NativeMethodInfoPtr_VisitTYPEOF_Protected_Virtual_Expr_ExprTypeOf_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664545);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateDelegateInvoke_Private_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664546);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateBuiltInBinaryOperator_Private_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664547);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateBuiltInUnaryOperator_Private_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664548);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedBinaryOperator_Private_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664549);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedUnaryOperator_Private_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664550);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedComparisonOperator_Private_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664551);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConversion_Private_Expr_Expr_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664552);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConversionWithSource_Private_Static_Expr_Expr_CType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664553);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateValueAccessConversion_Private_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664554);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Expr_Expr_CType_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664555);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Static_Expr_Expr_CType_Expr_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664556);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Expr_ExprUserDefinedConversion_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664557);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateParameter_Private_Static_Expr_String_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664558);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GetPreDefMethod_Private_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664559);
			ExpressionTreeRewriter.NativeMethodInfoPtr_CreateTypeOf_Private_Static_ExprTypeOf_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664560);
			ExpressionTreeRewriter.NativeMethodInfoPtr_CreateWraps_Private_Static_Expr_ExprBoundLambda_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664561);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConstructor_Private_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664562);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateArgsList_Private_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664563);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateIndexList_Private_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664564);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateConstant_Private_Static_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664565);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664566);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664567);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664568);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664569);
			ExpressionTreeRewriter.NativeMethodInfoPtr_GenerateParamsArray_Private_Static_ExprArrayInit_Expr_PredefinedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664570);
			ExpressionTreeRewriter.NativeMethodInfoPtr_FixLiftedUserDefinedBinaryOperators_Private_Static_Void_ExprBinOp_byref_Expr_byref_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664571);
			ExpressionTreeRewriter.NativeMethodInfoPtr_IsNullableValueType_Private_Static_Boolean_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664572);
			ExpressionTreeRewriter.NativeMethodInfoPtr_IsNullableValueAccess_Private_Static_Boolean_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664573);
			ExpressionTreeRewriter.NativeMethodInfoPtr_isEnumToDecimalConversion_Private_Static_Boolean_CType_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664574);
			ExpressionTreeRewriter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionTreeRewriter>.NativeClassPtr, 100664575);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00008B34 File Offset: 0x00006D34
		public ExpressionTreeRewriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_Rewrite_Public_Static_ExprBinOp_ExprBoundLambda_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_Dispatch_Protected_Virtual_Expr_Expr_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_VisitASSIGNMENT_Protected_Virtual_Expr_ExprAssignment_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_VisitMULTIGET_Protected_Virtual_Expr_ExprMultiGet_0;

		// Token: 0x0400098B RID: 2443
		private static readonly IntPtr NativeMethodInfoPtr_VisitMULTI_Protected_Virtual_Expr_ExprMulti_0;

		// Token: 0x0400098C RID: 2444
		private static readonly IntPtr NativeMethodInfoPtr_VisitBoundLambda_Private_ExprBinOp_ExprBoundLambda_0;

		// Token: 0x0400098D RID: 2445
		private static readonly IntPtr NativeMethodInfoPtr_VisitCONSTANT_Protected_Virtual_Expr_ExprConstant_0;

		// Token: 0x0400098E RID: 2446
		private static readonly IntPtr NativeMethodInfoPtr_VisitLOCAL_Protected_Virtual_Expr_ExprLocal_0;

		// Token: 0x0400098F RID: 2447
		private static readonly IntPtr NativeMethodInfoPtr_VisitFIELD_Protected_Virtual_Expr_ExprField_0;

		// Token: 0x04000990 RID: 2448
		private static readonly IntPtr NativeMethodInfoPtr_VisitUSERDEFINEDCONVERSION_Protected_Virtual_Expr_ExprUserDefinedConversion_0;

		// Token: 0x04000991 RID: 2449
		private static readonly IntPtr NativeMethodInfoPtr_VisitCAST_Protected_Virtual_Expr_ExprCast_0;

		// Token: 0x04000992 RID: 2450
		private static readonly IntPtr NativeMethodInfoPtr_VisitCONCAT_Protected_Virtual_Expr_ExprConcat_0;

		// Token: 0x04000993 RID: 2451
		private static readonly IntPtr NativeMethodInfoPtr_VisitBINOP_Protected_Virtual_Expr_ExprBinOp_0;

		// Token: 0x04000994 RID: 2452
		private static readonly IntPtr NativeMethodInfoPtr_VisitUNARYOP_Protected_Virtual_Expr_ExprUnaryOp_0;

		// Token: 0x04000995 RID: 2453
		private static readonly IntPtr NativeMethodInfoPtr_VisitARRAYINDEX_Protected_Virtual_Expr_ExprArrayIndex_0;

		// Token: 0x04000996 RID: 2454
		private static readonly IntPtr NativeMethodInfoPtr_VisitCALL_Protected_Virtual_Expr_ExprCall_0;

		// Token: 0x04000997 RID: 2455
		private static readonly IntPtr NativeMethodInfoPtr_VisitPROP_Protected_Virtual_Expr_ExprProperty_0;

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeMethodInfoPtr_VisitARRINIT_Protected_Virtual_Expr_ExprArrayInit_0;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeMethodInfoPtr_VisitZEROINIT_Protected_Virtual_Expr_ExprZeroInit_0;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeMethodInfoPtr_VisitTYPEOF_Protected_Virtual_Expr_ExprTypeOf_0;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeMethodInfoPtr_GenerateDelegateInvoke_Private_Expr_ExprCall_0;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBuiltInBinaryOperator_Private_Expr_ExprBinOp_0;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeMethodInfoPtr_GenerateBuiltInUnaryOperator_Private_Expr_ExprUnaryOp_0;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedBinaryOperator_Private_Expr_ExprBinOp_0;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedUnaryOperator_Private_Expr_ExprUnaryOp_0;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedComparisonOperator_Private_Expr_ExprBinOp_0;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConversion_Private_Expr_Expr_CType_Boolean_0;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConversionWithSource_Private_Static_Expr_Expr_CType_Boolean_0;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeMethodInfoPtr_GenerateValueAccessConversion_Private_Expr_Expr_0;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Expr_Expr_CType_MethWithInst_0;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Static_Expr_Expr_CType_Expr_MethWithInst_0;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUserDefinedConversion_Private_Expr_ExprUserDefinedConversion_Expr_0;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_GenerateParameter_Private_Static_Expr_String_CType_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr_GetPreDefMethod_Private_Static_MethodSymbol_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_CreateTypeOf_Private_Static_ExprTypeOf_CType_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_CreateWraps_Private_Static_Expr_ExprBoundLambda_0;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConstructor_Private_Expr_ExprCall_0;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeMethodInfoPtr_GenerateArgsList_Private_Expr_Expr_0;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeMethodInfoPtr_GenerateIndexList_Private_Expr_Expr_0;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeMethodInfoPtr_GenerateConstant_Private_Static_Expr_Expr_0;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_0;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_Expr_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_GenerateCall_Private_Static_ExprCall_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_Expr_Expr_Expr_Expr_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_GenerateParamsArray_Private_Static_ExprArrayInit_Expr_PredefinedType_0;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeMethodInfoPtr_FixLiftedUserDefinedBinaryOperators_Private_Static_Void_ExprBinOp_byref_Expr_byref_Expr_0;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableValueType_Private_Static_Boolean_CType_0;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeMethodInfoPtr_IsNullableValueAccess_Private_Static_Boolean_Expr_Expr_0;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr_isEnumToDecimalConversion_Private_Static_Boolean_CType_CType_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
