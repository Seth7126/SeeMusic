using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200007B RID: 123
	public static class CSemanticChecker : Object
	{
		// Token: 0x06000599 RID: 1433 RVA: 0x00024060 File Offset: 0x00022260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 972104, RefRangeEnd = 972105, XrefRangeStart = 972104, XrefRangeEnd = 972104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckForStaticClass(CType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_CheckForStaticClass_Public_Static_Void_CType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000240AC File Offset: 0x000222AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 972124, RefRangeEnd = 972128, XrefRangeStart = 972105, XrefRangeEnd = 972124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaAC4vACACUnique CheckAccess2(Symbol symCheck, AggregateType atsCheck, Symbol symWhere, CType typeThru)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symCheck);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symWhere);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeThru);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_CheckAccess2_Public_Static_EnumPrivateSealedvaAC4vACACUnique_Symbol_AggregateType_Symbol_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0002414C File Offset: 0x0002234C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 972135, RefRangeEnd = 972142, XrefRangeStart = 972128, XrefRangeEnd = 972135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckTypeAccess(CType type, Symbol symWhere)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symWhere);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_CheckTypeAccess_Public_Static_Boolean_CType_Symbol_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000241BC File Offset: 0x000223BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972144, RefRangeEnd = 972146, XrefRangeStart = 972142, XrefRangeEnd = 972144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EnumPrivateSealedvaAC4vACACUnique CheckAccessCore(Symbol symCheck, AggregateType atsCheck, Symbol symWhere, CType typeThru)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symCheck);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symWhere);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeThru);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_CheckAccessCore_Private_Static_EnumPrivateSealedvaAC4vACACUnique_Symbol_AggregateType_Symbol_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0002425C File Offset: 0x0002245C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 972148, RefRangeEnd = 972151, XrefRangeStart = 972146, XrefRangeEnd = 972148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckBogus(Symbol sym)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sym);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_CheckBogus_Public_Static_Boolean_Symbol_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x000242B4 File Offset: 0x000224B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 972151, XrefRangeEnd = 972180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeBinderException ReportAccessError(SymWithType swtBad, Symbol symWhere, CType typeQual)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(swtBad);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symWhere);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeQual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_ReportAccessError_Public_Static_RuntimeBinderException_SymWithType_Symbol_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeBinderException>(intPtr3) : null;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00024344 File Offset: 0x00022544
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 972181, RefRangeEnd = 972183, XrefRangeStart = 972180, XrefRangeEnd = 972181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckAccess(Symbol symCheck, AggregateType atsCheck, Symbol symWhere, CType typeThru)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(symCheck);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atsCheck);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(symWhere);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeThru);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CSemanticChecker.NativeMethodInfoPtr_CheckAccess_Public_Static_Boolean_Symbol_AggregateType_Symbol_CType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x000243E4 File Offset: 0x000225E4
		// Note: this type is marked as 'beforefieldinit'.
		static CSemanticChecker()
		{
			Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "CSemanticChecker");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr);
			CSemanticChecker.NativeMethodInfoPtr_CheckForStaticClass_Public_Static_Void_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664091);
			CSemanticChecker.NativeMethodInfoPtr_CheckAccess2_Public_Static_EnumPrivateSealedvaAC4vACACUnique_Symbol_AggregateType_Symbol_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664092);
			CSemanticChecker.NativeMethodInfoPtr_CheckTypeAccess_Public_Static_Boolean_CType_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664093);
			CSemanticChecker.NativeMethodInfoPtr_CheckAccessCore_Private_Static_EnumPrivateSealedvaAC4vACACUnique_Symbol_AggregateType_Symbol_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664094);
			CSemanticChecker.NativeMethodInfoPtr_CheckBogus_Public_Static_Boolean_Symbol_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664095);
			CSemanticChecker.NativeMethodInfoPtr_ReportAccessError_Public_Static_RuntimeBinderException_SymWithType_Symbol_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664096);
			CSemanticChecker.NativeMethodInfoPtr_CheckAccess_Public_Static_Boolean_Symbol_AggregateType_Symbol_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CSemanticChecker>.NativeClassPtr, 100664097);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000020F4 File Offset: 0x000002F4
		public CSemanticChecker(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeMethodInfoPtr_CheckForStaticClass_Public_Static_Void_CType_0;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeMethodInfoPtr_CheckAccess2_Public_Static_EnumPrivateSealedvaAC4vACACUnique_Symbol_AggregateType_Symbol_CType_0;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeMethodInfoPtr_CheckTypeAccess_Public_Static_Boolean_CType_Symbol_0;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeMethodInfoPtr_CheckAccessCore_Private_Static_EnumPrivateSealedvaAC4vACACUnique_Symbol_AggregateType_Symbol_CType_0;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeMethodInfoPtr_CheckBogus_Public_Static_Boolean_Symbol_0;

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeMethodInfoPtr_ReportAccessError_Public_Static_RuntimeBinderException_SymWithType_Symbol_CType_0;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeMethodInfoPtr_CheckAccess_Public_Static_Boolean_Symbol_AggregateType_Symbol_CType_0;
	}
}
