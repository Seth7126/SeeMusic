using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions
{
	// Token: 0x020000CE RID: 206
	public static class ConstantCheck : Object
	{
		// Token: 0x060006D3 RID: 1747 RVA: 0x0002DAA8 File Offset: 0x0002BCA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 856774, RefRangeEnd = 856776, XrefRangeStart = 856772, XrefRangeEnd = 856774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnalyzeTypeIsResult AnalyzeTypeIs(TypeBinaryExpression typeIs)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeIs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantCheck.NativeMethodInfoPtr_AnalyzeTypeIs_Internal_Static_AnalyzeTypeIsResult_TypeBinaryExpression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0002DB00 File Offset: 0x0002BD00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 856794, RefRangeEnd = 856795, XrefRangeStart = 856776, XrefRangeEnd = 856794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnalyzeTypeIsResult AnalyzeTypeIs(Expression operand, Type testType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(operand);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(testType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConstantCheck.NativeMethodInfoPtr_AnalyzeTypeIs_Private_Static_AnalyzeTypeIsResult_Expression_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0002DB70 File Offset: 0x0002BD70
		// Note: this type is marked as 'beforefieldinit'.
		static ConstantCheck()
		{
			Il2CppClassPointerStore<ConstantCheck>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions", "ConstantCheck");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConstantCheck>.NativeClassPtr);
			ConstantCheck.NativeMethodInfoPtr_AnalyzeTypeIs_Internal_Static_AnalyzeTypeIsResult_TypeBinaryExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantCheck>.NativeClassPtr, 100664120);
			ConstantCheck.NativeMethodInfoPtr_AnalyzeTypeIs_Private_Static_AnalyzeTypeIsResult_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConstantCheck>.NativeClassPtr, 100664121);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00002075 File Offset: 0x00000275
		public ConstantCheck(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_AnalyzeTypeIs_Internal_Static_AnalyzeTypeIsResult_TypeBinaryExpression_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_AnalyzeTypeIs_Private_Static_AnalyzeTypeIsResult_Expression_Type_0;
	}
}
