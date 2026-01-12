using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B1 RID: 177
	public sealed class ExprUnaryOp : ExprOperator
	{
		// Token: 0x0600087C RID: 2172 RVA: 0x0003247C File Offset: 0x0003067C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973560, RefRangeEnd = 973561, XrefRangeStart = 973557, XrefRangeEnd = 973560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprUnaryOp(ExpressionKind kind, CType type, Expr operand)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUnaryOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0003250C File Offset: 0x0003070C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973566, RefRangeEnd = 973567, XrefRangeStart = 973561, XrefRangeEnd = 973566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprUnaryOp(ExpressionKind kind, CType type, Expr operand, Expr call, MethPropWithInst userMethod)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operand);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUnaryOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600087E RID: 2174 RVA: 0x000325CC File Offset: 0x000307CC
		// (set) Token: 0x0600087F RID: 2175 RVA: 0x00032624 File Offset: 0x00030824
		public unsafe Expr Child
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUnaryOp.NativeMethodInfoPtr_get_Child_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUnaryOp.NativeMethodInfoPtr_set_Child_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00032680 File Offset: 0x00030880
		// Note: this type is marked as 'beforefieldinit'.
		static ExprUnaryOp()
		{
			Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprUnaryOp");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr);
			ExprUnaryOp.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr, "<Child>k__BackingField");
			ExprUnaryOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr, 100664439);
			ExprUnaryOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr, 100664440);
			ExprUnaryOp.NativeMethodInfoPtr_get_Child_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr, 100664441);
			ExprUnaryOp.NativeMethodInfoPtr_set_Child_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUnaryOp>.NativeClassPtr, 100664442);
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x0002CE2C File Offset: 0x0002B02C
		public ExprUnaryOp(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x00032714 File Offset: 0x00030914
		// (set) Token: 0x06000883 RID: 2179 RVA: 0x00032748 File Offset: 0x00030948
		public new unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUnaryOp.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUnaryOp.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_0;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_MethPropWithInst_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeMethodInfoPtr_get_Child_Public_get_Expr_0;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeMethodInfoPtr_set_Child_Public_set_Void_Expr_0;
	}
}
