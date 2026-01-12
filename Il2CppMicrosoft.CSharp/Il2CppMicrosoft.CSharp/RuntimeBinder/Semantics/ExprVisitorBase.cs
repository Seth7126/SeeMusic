using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B4 RID: 180
	public class ExprVisitorBase : Object
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x00033078 File Offset: 0x00031278
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 973586, RefRangeEnd = 973592, XrefRangeStart = 973586, XrefRangeEnd = 973586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr Visit(Expr pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprVisitorBase.NativeMethodInfoPtr_Visit_Protected_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000330E8 File Offset: 0x000312E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973624, RefRangeEnd = 973625, XrefRangeStart = 973592, XrefRangeEnd = 973624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr Dispatch(Expr pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_Dispatch_Protected_Virtual_New_Expr_Expr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00033160 File Offset: 0x00031360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973747, RefRangeEnd = 973748, XrefRangeStart = 973625, XrefRangeEnd = 973747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void VisitChildren(Expr pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprVisitorBase.NativeMethodInfoPtr_VisitChildren_Private_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000331BC File Offset: 0x000313BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973748, XrefRangeEnd = 973749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitEXPR(Expr pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitEXPR_Protected_Virtual_New_Expr_Expr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00033234 File Offset: 0x00031434
		[CallerCount(0)]
		public unsafe virtual Expr VisitBINOP(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitBINOP_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x000332AC File Offset: 0x000314AC
		[CallerCount(0)]
		public unsafe virtual Expr VisitLIST(ExprList pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLIST_Protected_Virtual_New_Expr_ExprList_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00033324 File Offset: 0x00031524
		[CallerCount(0)]
		public unsafe virtual Expr VisitASSIGNMENT(ExprAssignment pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitASSIGNMENT_Protected_Virtual_New_Expr_ExprAssignment_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0003339C File Offset: 0x0003159C
		[CallerCount(0)]
		public unsafe virtual Expr VisitARRAYINDEX(ExprArrayIndex pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitARRAYINDEX_Protected_Virtual_New_Expr_ExprArrayIndex_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00033414 File Offset: 0x00031614
		[CallerCount(0)]
		public unsafe virtual Expr VisitUNARYOP(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitUNARYOP_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0003348C File Offset: 0x0003168C
		[CallerCount(0)]
		public unsafe virtual Expr VisitUSERLOGOP(ExprUserLogicalOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitUSERLOGOP_Protected_Virtual_New_Expr_ExprUserLogicalOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00033504 File Offset: 0x00031704
		[CallerCount(0)]
		public unsafe virtual Expr VisitTYPEOF(ExprTypeOf pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitTYPEOF_Protected_Virtual_New_Expr_ExprTypeOf_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0003357C File Offset: 0x0003177C
		[CallerCount(0)]
		public unsafe virtual Expr VisitCAST(ExprCast pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitCAST_Protected_Virtual_New_Expr_ExprCast_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x000335F4 File Offset: 0x000317F4
		[CallerCount(0)]
		public unsafe virtual Expr VisitUSERDEFINEDCONVERSION(ExprUserDefinedConversion pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitUSERDEFINEDCONVERSION_Protected_Virtual_New_Expr_ExprUserDefinedConversion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0003366C File Offset: 0x0003186C
		[CallerCount(0)]
		public unsafe virtual Expr VisitZEROINIT(ExprZeroInit pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitZEROINIT_Protected_Virtual_New_Expr_ExprZeroInit_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x000336E4 File Offset: 0x000318E4
		[CallerCount(0)]
		public unsafe virtual Expr VisitMEMGRP(ExprMemberGroup pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitMEMGRP_Protected_Virtual_New_Expr_ExprMemberGroup_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0003375C File Offset: 0x0003195C
		[CallerCount(0)]
		public unsafe virtual Expr VisitCALL(ExprCall pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitCALL_Protected_Virtual_New_Expr_ExprCall_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x000337D4 File Offset: 0x000319D4
		[CallerCount(0)]
		public unsafe virtual Expr VisitPROP(ExprProperty pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitPROP_Protected_Virtual_New_Expr_ExprProperty_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0003384C File Offset: 0x00031A4C
		[CallerCount(0)]
		public unsafe virtual Expr VisitFIELD(ExprField pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitFIELD_Protected_Virtual_New_Expr_ExprField_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000338C4 File Offset: 0x00031AC4
		[CallerCount(0)]
		public unsafe virtual Expr VisitLOCAL(ExprLocal pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLOCAL_Protected_Virtual_New_Expr_ExprLocal_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0003393C File Offset: 0x00031B3C
		[CallerCount(0)]
		public unsafe virtual Expr VisitCONSTANT(ExprConstant pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitCONSTANT_Protected_Virtual_New_Expr_ExprConstant_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x000339B4 File Offset: 0x00031BB4
		[CallerCount(0)]
		public unsafe virtual Expr VisitMULTIGET(ExprMultiGet pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitMULTIGET_Protected_Virtual_New_Expr_ExprMultiGet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00033A2C File Offset: 0x00031C2C
		[CallerCount(0)]
		public unsafe virtual Expr VisitMULTI(ExprMulti pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitMULTI_Protected_Virtual_New_Expr_ExprMulti_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00033AA4 File Offset: 0x00031CA4
		[CallerCount(0)]
		public unsafe virtual Expr VisitWRAP(ExprWrap pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitWRAP_Protected_Virtual_New_Expr_ExprWrap_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00033B1C File Offset: 0x00031D1C
		[CallerCount(0)]
		public unsafe virtual Expr VisitCONCAT(ExprConcat pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitCONCAT_Protected_Virtual_New_Expr_ExprConcat_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00033B94 File Offset: 0x00031D94
		[CallerCount(0)]
		public unsafe virtual Expr VisitARRINIT(ExprArrayInit pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitARRINIT_Protected_Virtual_New_Expr_ExprArrayInit_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00033C0C File Offset: 0x00031E0C
		[CallerCount(0)]
		public unsafe virtual Expr VisitFIELDINFO(ExprFieldInfo pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitFIELDINFO_Protected_Virtual_New_Expr_ExprFieldInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00033C84 File Offset: 0x00031E84
		[CallerCount(0)]
		public unsafe virtual Expr VisitMETHODINFO(ExprMethodInfo pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitMETHODINFO_Protected_Virtual_New_Expr_ExprMethodInfo_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00033CFC File Offset: 0x00031EFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitEQUALS(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitEQUALS_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00033D74 File Offset: 0x00031F74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitCOMPARE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitCOMPARE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00033DEC File Offset: 0x00031FEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitEQ(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitEQ_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00033E64 File Offset: 0x00032064
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitNE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitNE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00033EDC File Offset: 0x000320DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitLE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00033F54 File Offset: 0x00032154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitGE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitGE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00033FCC File Offset: 0x000321CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitADD(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitADD_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00034044 File Offset: 0x00032244
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitSUB(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitSUB_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000340BC File Offset: 0x000322BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitDIV(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDIV_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00034134 File Offset: 0x00032334
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitBITAND(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitBITAND_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x000341AC File Offset: 0x000323AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitBITOR(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitBITOR_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x00034224 File Offset: 0x00032424
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitLSHIFT(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLSHIFT_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x0003429C File Offset: 0x0003249C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitLOGAND(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLOGAND_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x00034314 File Offset: 0x00032514
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitSEQUENCE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitSEQUENCE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0003438C File Offset: 0x0003258C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitSAVE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitSAVE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00034404 File Offset: 0x00032604
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitINDIR(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitINDIR_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0003447C File Offset: 0x0003267C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitSTRINGEQ(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitSTRINGEQ_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x000344F4 File Offset: 0x000326F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitDELEGATEEQ(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATEEQ_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0003456C File Offset: 0x0003276C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitDELEGATEADD(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATEADD_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x000345E4 File Offset: 0x000327E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitLT(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLT_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x0003465C File Offset: 0x0003285C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitMUL(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitMUL_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x000346D4 File Offset: 0x000328D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitBITXOR(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitBITXOR_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0003474C File Offset: 0x0003294C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitRSHIFT(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitRSHIFT_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x000347C4 File Offset: 0x000329C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitLOGOR(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLOGOR_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0003483C File Offset: 0x00032A3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitSTRINGNE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitSTRINGNE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x000348B4 File Offset: 0x00032AB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitDELEGATENE(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATENE_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0003492C File Offset: 0x00032B2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitGT(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitGT_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x000349A4 File Offset: 0x00032BA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitMOD(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitMOD_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00034A1C File Offset: 0x00032C1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitSWAP(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitSWAP_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00034A94 File Offset: 0x00032C94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 505877, RefRangeEnd = 505879, XrefRangeStart = 505877, XrefRangeEnd = 505879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Expr VisitDELEGATESUB(ExprBinOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATESUB_Protected_Virtual_New_Expr_ExprBinOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00034B0C File Offset: 0x00032D0C
		[CallerCount(0)]
		public unsafe virtual Expr VisitTRUE(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitTRUE_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x00034B84 File Offset: 0x00032D84
		[CallerCount(0)]
		public unsafe virtual Expr VisitINC(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitINC_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x00034BFC File Offset: 0x00032DFC
		[CallerCount(0)]
		public unsafe virtual Expr VisitLOGNOT(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitLOGNOT_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x00034C74 File Offset: 0x00032E74
		[CallerCount(0)]
		public unsafe virtual Expr VisitNEG(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitNEG_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x00034CEC File Offset: 0x00032EEC
		[CallerCount(0)]
		public unsafe virtual Expr VisitBITNOT(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitBITNOT_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x00034D64 File Offset: 0x00032F64
		[CallerCount(0)]
		public unsafe virtual Expr VisitADDR(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitADDR_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x00034DDC File Offset: 0x00032FDC
		[CallerCount(0)]
		public unsafe virtual Expr VisitDECIMALNEG(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDECIMALNEG_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00034E54 File Offset: 0x00033054
		[CallerCount(0)]
		public unsafe virtual Expr VisitDECIMALDEC(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDECIMALDEC_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E2 RID: 2274 RVA: 0x00034ECC File Offset: 0x000330CC
		[CallerCount(0)]
		public unsafe virtual Expr VisitFALSE(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitFALSE_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00034F44 File Offset: 0x00033144
		[CallerCount(0)]
		public unsafe virtual Expr VisitDEC(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDEC_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E4 RID: 2276 RVA: 0x00034FBC File Offset: 0x000331BC
		[CallerCount(0)]
		public unsafe virtual Expr VisitUPLUS(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitUPLUS_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E5 RID: 2277 RVA: 0x00035034 File Offset: 0x00033234
		[CallerCount(0)]
		public unsafe virtual Expr VisitDECIMALINC(ExprUnaryOp pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprVisitorBase.NativeMethodInfoPtr_VisitDECIMALINC_Protected_Virtual_New_Expr_ExprUnaryOp_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x000350AC File Offset: 0x000332AC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprVisitorBase()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprVisitorBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x000350F8 File Offset: 0x000332F8
		// Note: this type is marked as 'beforefieldinit'.
		static ExprVisitorBase()
		{
			Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprVisitorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr);
			ExprVisitorBase.NativeMethodInfoPtr_Visit_Protected_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664456);
			ExprVisitorBase.NativeMethodInfoPtr_Dispatch_Protected_Virtual_New_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664457);
			ExprVisitorBase.NativeMethodInfoPtr_VisitChildren_Private_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664458);
			ExprVisitorBase.NativeMethodInfoPtr_VisitEXPR_Protected_Virtual_New_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664459);
			ExprVisitorBase.NativeMethodInfoPtr_VisitBINOP_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664460);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLIST_Protected_Virtual_New_Expr_ExprList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664461);
			ExprVisitorBase.NativeMethodInfoPtr_VisitASSIGNMENT_Protected_Virtual_New_Expr_ExprAssignment_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664462);
			ExprVisitorBase.NativeMethodInfoPtr_VisitARRAYINDEX_Protected_Virtual_New_Expr_ExprArrayIndex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664463);
			ExprVisitorBase.NativeMethodInfoPtr_VisitUNARYOP_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664464);
			ExprVisitorBase.NativeMethodInfoPtr_VisitUSERLOGOP_Protected_Virtual_New_Expr_ExprUserLogicalOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664465);
			ExprVisitorBase.NativeMethodInfoPtr_VisitTYPEOF_Protected_Virtual_New_Expr_ExprTypeOf_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664466);
			ExprVisitorBase.NativeMethodInfoPtr_VisitCAST_Protected_Virtual_New_Expr_ExprCast_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664467);
			ExprVisitorBase.NativeMethodInfoPtr_VisitUSERDEFINEDCONVERSION_Protected_Virtual_New_Expr_ExprUserDefinedConversion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664468);
			ExprVisitorBase.NativeMethodInfoPtr_VisitZEROINIT_Protected_Virtual_New_Expr_ExprZeroInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664469);
			ExprVisitorBase.NativeMethodInfoPtr_VisitMEMGRP_Protected_Virtual_New_Expr_ExprMemberGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664470);
			ExprVisitorBase.NativeMethodInfoPtr_VisitCALL_Protected_Virtual_New_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664471);
			ExprVisitorBase.NativeMethodInfoPtr_VisitPROP_Protected_Virtual_New_Expr_ExprProperty_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664472);
			ExprVisitorBase.NativeMethodInfoPtr_VisitFIELD_Protected_Virtual_New_Expr_ExprField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664473);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLOCAL_Protected_Virtual_New_Expr_ExprLocal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664474);
			ExprVisitorBase.NativeMethodInfoPtr_VisitCONSTANT_Protected_Virtual_New_Expr_ExprConstant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664475);
			ExprVisitorBase.NativeMethodInfoPtr_VisitMULTIGET_Protected_Virtual_New_Expr_ExprMultiGet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664476);
			ExprVisitorBase.NativeMethodInfoPtr_VisitMULTI_Protected_Virtual_New_Expr_ExprMulti_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664477);
			ExprVisitorBase.NativeMethodInfoPtr_VisitWRAP_Protected_Virtual_New_Expr_ExprWrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664478);
			ExprVisitorBase.NativeMethodInfoPtr_VisitCONCAT_Protected_Virtual_New_Expr_ExprConcat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664479);
			ExprVisitorBase.NativeMethodInfoPtr_VisitARRINIT_Protected_Virtual_New_Expr_ExprArrayInit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664480);
			ExprVisitorBase.NativeMethodInfoPtr_VisitFIELDINFO_Protected_Virtual_New_Expr_ExprFieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664481);
			ExprVisitorBase.NativeMethodInfoPtr_VisitMETHODINFO_Protected_Virtual_New_Expr_ExprMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664482);
			ExprVisitorBase.NativeMethodInfoPtr_VisitEQUALS_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664483);
			ExprVisitorBase.NativeMethodInfoPtr_VisitCOMPARE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664484);
			ExprVisitorBase.NativeMethodInfoPtr_VisitEQ_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664485);
			ExprVisitorBase.NativeMethodInfoPtr_VisitNE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664486);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664487);
			ExprVisitorBase.NativeMethodInfoPtr_VisitGE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664488);
			ExprVisitorBase.NativeMethodInfoPtr_VisitADD_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664489);
			ExprVisitorBase.NativeMethodInfoPtr_VisitSUB_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664490);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDIV_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664491);
			ExprVisitorBase.NativeMethodInfoPtr_VisitBITAND_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664492);
			ExprVisitorBase.NativeMethodInfoPtr_VisitBITOR_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664493);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLSHIFT_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664494);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLOGAND_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664495);
			ExprVisitorBase.NativeMethodInfoPtr_VisitSEQUENCE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664496);
			ExprVisitorBase.NativeMethodInfoPtr_VisitSAVE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664497);
			ExprVisitorBase.NativeMethodInfoPtr_VisitINDIR_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664498);
			ExprVisitorBase.NativeMethodInfoPtr_VisitSTRINGEQ_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664499);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATEEQ_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664500);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATEADD_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664501);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLT_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664502);
			ExprVisitorBase.NativeMethodInfoPtr_VisitMUL_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664503);
			ExprVisitorBase.NativeMethodInfoPtr_VisitBITXOR_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664504);
			ExprVisitorBase.NativeMethodInfoPtr_VisitRSHIFT_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664505);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLOGOR_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664506);
			ExprVisitorBase.NativeMethodInfoPtr_VisitSTRINGNE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664507);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATENE_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664508);
			ExprVisitorBase.NativeMethodInfoPtr_VisitGT_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664509);
			ExprVisitorBase.NativeMethodInfoPtr_VisitMOD_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664510);
			ExprVisitorBase.NativeMethodInfoPtr_VisitSWAP_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664511);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDELEGATESUB_Protected_Virtual_New_Expr_ExprBinOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664512);
			ExprVisitorBase.NativeMethodInfoPtr_VisitTRUE_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664513);
			ExprVisitorBase.NativeMethodInfoPtr_VisitINC_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664514);
			ExprVisitorBase.NativeMethodInfoPtr_VisitLOGNOT_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664515);
			ExprVisitorBase.NativeMethodInfoPtr_VisitNEG_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664516);
			ExprVisitorBase.NativeMethodInfoPtr_VisitBITNOT_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664517);
			ExprVisitorBase.NativeMethodInfoPtr_VisitADDR_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664518);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDECIMALNEG_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664519);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDECIMALDEC_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664520);
			ExprVisitorBase.NativeMethodInfoPtr_VisitFALSE_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664521);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDEC_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664522);
			ExprVisitorBase.NativeMethodInfoPtr_VisitUPLUS_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664523);
			ExprVisitorBase.NativeMethodInfoPtr_VisitDECIMALINC_Protected_Virtual_New_Expr_ExprUnaryOp_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664524);
			ExprVisitorBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprVisitorBase>.NativeClassPtr, 100664525);
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x000020F4 File Offset: 0x000002F4
		public ExprVisitorBase(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_Visit_Protected_Expr_Expr_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_Dispatch_Protected_Virtual_New_Expr_Expr_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_VisitChildren_Private_Void_Expr_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr_VisitEXPR_Protected_Virtual_New_Expr_Expr_0;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeMethodInfoPtr_VisitBINOP_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr_VisitLIST_Protected_Virtual_New_Expr_ExprList_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_VisitASSIGNMENT_Protected_Virtual_New_Expr_ExprAssignment_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_VisitARRAYINDEX_Protected_Virtual_New_Expr_ExprArrayIndex_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_VisitUNARYOP_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_VisitUSERLOGOP_Protected_Virtual_New_Expr_ExprUserLogicalOp_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_VisitTYPEOF_Protected_Virtual_New_Expr_ExprTypeOf_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_VisitCAST_Protected_Virtual_New_Expr_ExprCast_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_VisitUSERDEFINEDCONVERSION_Protected_Virtual_New_Expr_ExprUserDefinedConversion_0;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeMethodInfoPtr_VisitZEROINIT_Protected_Virtual_New_Expr_ExprZeroInit_0;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeMethodInfoPtr_VisitMEMGRP_Protected_Virtual_New_Expr_ExprMemberGroup_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_VisitCALL_Protected_Virtual_New_Expr_ExprCall_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_VisitPROP_Protected_Virtual_New_Expr_ExprProperty_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_VisitFIELD_Protected_Virtual_New_Expr_ExprField_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_VisitLOCAL_Protected_Virtual_New_Expr_ExprLocal_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_VisitCONSTANT_Protected_Virtual_New_Expr_ExprConstant_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_VisitMULTIGET_Protected_Virtual_New_Expr_ExprMultiGet_0;

		// Token: 0x04000956 RID: 2390
		private static readonly IntPtr NativeMethodInfoPtr_VisitMULTI_Protected_Virtual_New_Expr_ExprMulti_0;

		// Token: 0x04000957 RID: 2391
		private static readonly IntPtr NativeMethodInfoPtr_VisitWRAP_Protected_Virtual_New_Expr_ExprWrap_0;

		// Token: 0x04000958 RID: 2392
		private static readonly IntPtr NativeMethodInfoPtr_VisitCONCAT_Protected_Virtual_New_Expr_ExprConcat_0;

		// Token: 0x04000959 RID: 2393
		private static readonly IntPtr NativeMethodInfoPtr_VisitARRINIT_Protected_Virtual_New_Expr_ExprArrayInit_0;

		// Token: 0x0400095A RID: 2394
		private static readonly IntPtr NativeMethodInfoPtr_VisitFIELDINFO_Protected_Virtual_New_Expr_ExprFieldInfo_0;

		// Token: 0x0400095B RID: 2395
		private static readonly IntPtr NativeMethodInfoPtr_VisitMETHODINFO_Protected_Virtual_New_Expr_ExprMethodInfo_0;

		// Token: 0x0400095C RID: 2396
		private static readonly IntPtr NativeMethodInfoPtr_VisitEQUALS_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400095D RID: 2397
		private static readonly IntPtr NativeMethodInfoPtr_VisitCOMPARE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400095E RID: 2398
		private static readonly IntPtr NativeMethodInfoPtr_VisitEQ_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400095F RID: 2399
		private static readonly IntPtr NativeMethodInfoPtr_VisitNE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000960 RID: 2400
		private static readonly IntPtr NativeMethodInfoPtr_VisitLE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000961 RID: 2401
		private static readonly IntPtr NativeMethodInfoPtr_VisitGE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000962 RID: 2402
		private static readonly IntPtr NativeMethodInfoPtr_VisitADD_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000963 RID: 2403
		private static readonly IntPtr NativeMethodInfoPtr_VisitSUB_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000964 RID: 2404
		private static readonly IntPtr NativeMethodInfoPtr_VisitDIV_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000965 RID: 2405
		private static readonly IntPtr NativeMethodInfoPtr_VisitBITAND_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000966 RID: 2406
		private static readonly IntPtr NativeMethodInfoPtr_VisitBITOR_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000967 RID: 2407
		private static readonly IntPtr NativeMethodInfoPtr_VisitLSHIFT_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000968 RID: 2408
		private static readonly IntPtr NativeMethodInfoPtr_VisitLOGAND_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000969 RID: 2409
		private static readonly IntPtr NativeMethodInfoPtr_VisitSEQUENCE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400096A RID: 2410
		private static readonly IntPtr NativeMethodInfoPtr_VisitSAVE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400096B RID: 2411
		private static readonly IntPtr NativeMethodInfoPtr_VisitINDIR_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeMethodInfoPtr_VisitSTRINGEQ_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_VisitDELEGATEEQ_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_VisitDELEGATEADD_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_VisitLT_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_VisitMUL_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_VisitBITXOR_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_VisitRSHIFT_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_VisitLOGOR_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_VisitSTRINGNE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_VisitDELEGATENE_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_VisitGT_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_VisitMOD_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_VisitSWAP_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_VisitDELEGATESUB_Protected_Virtual_New_Expr_ExprBinOp_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_VisitTRUE_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_VisitINC_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_VisitLOGNOT_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_VisitNEG_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_VisitBITNOT_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_VisitADDR_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_VisitDECIMALNEG_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_VisitDECIMALDEC_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_VisitFALSE_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr_VisitDEC_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_VisitUPLUS_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_VisitDECIMALINC_Protected_Virtual_New_Expr_ExprUnaryOp_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
