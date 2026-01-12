using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000AF RID: 175
	public sealed class ExprWrap : Expr
	{
		// Token: 0x0600086F RID: 2159 RVA: 0x000320F0 File Offset: 0x000302F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973551, RefRangeEnd = 973552, XrefRangeStart = 973547, XrefRangeEnd = 973551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWrap(Expr expression)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprWrap>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWrap.NativeMethodInfoPtr__ctor_Public_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x00032154 File Offset: 0x00030354
		public unsafe Expr OptionalExpression
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWrap.NativeMethodInfoPtr_get_OptionalExpression_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x000321AC File Offset: 0x000303AC
		// Note: this type is marked as 'beforefieldinit'.
		static ExprWrap()
		{
			Il2CppClassPointerStore<ExprWrap>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprWrap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprWrap>.NativeClassPtr);
			ExprWrap.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprWrap>.NativeClassPtr, "<OptionalExpression>k__BackingField");
			ExprWrap.NativeMethodInfoPtr__ctor_Public_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWrap>.NativeClassPtr, 100664434);
			ExprWrap.NativeMethodInfoPtr_get_OptionalExpression_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWrap>.NativeClassPtr, 100664435);
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprWrap(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00032218 File Offset: 0x00030418
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x0003224C File Offset: 0x0003044C
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprWrap.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprWrap.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expr_0;

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalExpression_Public_get_Expr_0;
	}
}
