using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A5 RID: 165
	public sealed class ExpressionIterator : Object
	{
		// Token: 0x060007FE RID: 2046 RVA: 0x0002FED0 File Offset: 0x0002E0D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973336, RefRangeEnd = 973337, XrefRangeStart = 973327, XrefRangeEnd = 973336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionIterator(Expr pExpr)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionIterator.NativeMethodInfoPtr__ctor_Public_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0002FF34 File Offset: 0x0002E134
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973337, RefRangeEnd = 973338, XrefRangeStart = 973337, XrefRangeEnd = 973337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AtEnd()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionIterator.NativeMethodInfoPtr_AtEnd_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0002FF84 File Offset: 0x0002E184
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expr Current()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionIterator.NativeMethodInfoPtr_Current_Public_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002FFDC File Offset: 0x0002E1DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973338, XrefRangeEnd = 973340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionIterator.NativeMethodInfoPtr_MoveNext_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00030020 File Offset: 0x0002E220
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 973361, RefRangeEnd = 973363, XrefRangeStart = 973340, XrefRangeEnd = 973361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Count(Expr pExpr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionIterator.NativeMethodInfoPtr_Count_Public_Static_Int32_Expr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00030078 File Offset: 0x0002E278
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 973371, RefRangeEnd = 973373, XrefRangeStart = 973363, XrefRangeEnd = 973371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(Expr pExpr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pExpr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionIterator.NativeMethodInfoPtr_Init_Private_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x000300D4 File Offset: 0x0002E2D4
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionIterator()
		{
			Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExpressionIterator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr);
			ExpressionIterator.NativeFieldInfoPtr__pList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, "_pList");
			ExpressionIterator.NativeFieldInfoPtr__pCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, "_pCurrent");
			ExpressionIterator.NativeMethodInfoPtr__ctor_Public_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, 100664387);
			ExpressionIterator.NativeMethodInfoPtr_AtEnd_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, 100664388);
			ExpressionIterator.NativeMethodInfoPtr_Current_Public_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, 100664389);
			ExpressionIterator.NativeMethodInfoPtr_MoveNext_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, 100664390);
			ExpressionIterator.NativeMethodInfoPtr_Count_Public_Static_Int32_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, 100664391);
			ExpressionIterator.NativeMethodInfoPtr_Init_Private_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionIterator>.NativeClassPtr, 100664392);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x000020F4 File Offset: 0x000002F4
		public ExpressionIterator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x000301A4 File Offset: 0x0002E3A4
		// (set) Token: 0x06000807 RID: 2055 RVA: 0x000301D8 File Offset: 0x0002E3D8
		public unsafe ExprList _pList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionIterator.NativeFieldInfoPtr__pList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionIterator.NativeFieldInfoPtr__pList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00030200 File Offset: 0x0002E400
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00030234 File Offset: 0x0002E434
		public unsafe Expr _pCurrent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionIterator.NativeFieldInfoPtr__pCurrent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionIterator.NativeFieldInfoPtr__pCurrent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeFieldInfoPtr__pList;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeFieldInfoPtr__pCurrent;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expr_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_AtEnd_Public_Boolean_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_Current_Public_Expr_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Public_Void_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr_Count_Public_Static_Int32_Expr_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_Expr_0;
	}
}
