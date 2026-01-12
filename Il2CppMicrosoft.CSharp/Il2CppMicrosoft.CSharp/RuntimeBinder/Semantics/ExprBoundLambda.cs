using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000099 RID: 153
	public sealed class ExprBoundLambda : ExprWithType
	{
		// Token: 0x06000766 RID: 1894 RVA: 0x0002CF3C File Offset: 0x0002B13C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973139, RefRangeEnd = 973140, XrefRangeStart = 973135, XrefRangeEnd = 973139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprBoundLambda(AggregateType type, Scope argumentScope, Expr expression)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentScope);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBoundLambda.NativeMethodInfoPtr__ctor_Public_Void_AggregateType_Scope_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0002CFD0 File Offset: 0x0002B1D0
		public unsafe Expr Expression
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBoundLambda.NativeMethodInfoPtr_get_Expression_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0002D028 File Offset: 0x0002B228
		public unsafe AggregateType DelegateType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973140, XrefRangeEnd = 973142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBoundLambda.NativeMethodInfoPtr_get_DelegateType_Public_get_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AggregateType>(intPtr3) : null;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0002D080 File Offset: 0x0002B280
		public unsafe Scope ArgumentScope
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBoundLambda.NativeMethodInfoPtr_get_ArgumentScope_Public_get_Scope_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Scope>(intPtr3) : null;
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x0002D0D8 File Offset: 0x0002B2D8
		// Note: this type is marked as 'beforefieldinit'.
		static ExprBoundLambda()
		{
			Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprBoundLambda");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr);
			ExprBoundLambda.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr, "<Expression>k__BackingField");
			ExprBoundLambda.NativeFieldInfoPtr_field_Private_Scope_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr, "<ArgumentScope>k__BackingField");
			ExprBoundLambda.NativeMethodInfoPtr__ctor_Public_Void_AggregateType_Scope_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr, 100664313);
			ExprBoundLambda.NativeMethodInfoPtr_get_Expression_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr, 100664314);
			ExprBoundLambda.NativeMethodInfoPtr_get_DelegateType_Public_get_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr, 100664315);
			ExprBoundLambda.NativeMethodInfoPtr_get_ArgumentScope_Public_get_Scope_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBoundLambda>.NativeClassPtr, 100664316);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprBoundLambda(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0002D180 File Offset: 0x0002B380
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x0002D1B4 File Offset: 0x0002B3B4
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBoundLambda.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBoundLambda.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x0002D1DC File Offset: 0x0002B3DC
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x0002D210 File Offset: 0x0002B410
		public unsafe Scope field_Private_Scope_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBoundLambda.NativeFieldInfoPtr_field_Private_Scope_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Scope>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBoundLambda.NativeFieldInfoPtr_field_Private_Scope_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Scope_0;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AggregateType_Scope_Expr_0;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeMethodInfoPtr_get_Expression_Public_get_Expr_0;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeMethodInfoPtr_get_DelegateType_Public_get_AggregateType_0;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeMethodInfoPtr_get_ArgumentScope_Public_get_Scope_0;
	}
}
