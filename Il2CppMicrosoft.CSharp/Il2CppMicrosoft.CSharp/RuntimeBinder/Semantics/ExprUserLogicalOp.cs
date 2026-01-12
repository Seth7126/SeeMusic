using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B3 RID: 179
	public sealed class ExprUserLogicalOp : ExprWithType
	{
		// Token: 0x06000892 RID: 2194 RVA: 0x00032BBC File Offset: 0x00030DBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973585, RefRangeEnd = 973586, XrefRangeStart = 973574, XrefRangeEnd = 973585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprUserLogicalOp(CType type, Expr trueFalseCall, ExprCall operatorCall)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(trueFalseCall);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(operatorCall);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00032C50 File Offset: 0x00030E50
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x00032CA8 File Offset: 0x00030EA8
		public unsafe Expr TrueFalseCall
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr_get_TrueFalseCall_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr_set_TrueFalseCall_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00032D04 File Offset: 0x00030F04
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x00032D5C File Offset: 0x00030F5C
		public unsafe ExprCall OperatorCall
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr_get_OperatorCall_Public_get_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr_set_OperatorCall_Public_set_Void_ExprCall_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x00032DB8 File Offset: 0x00030FB8
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x00032E10 File Offset: 0x00031010
		public unsafe Expr FirstOperandToExamine
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr_get_FirstOperandToExamine_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserLogicalOp.NativeMethodInfoPtr_set_FirstOperandToExamine_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00032E6C File Offset: 0x0003106C
		// Note: this type is marked as 'beforefieldinit'.
		static ExprUserLogicalOp()
		{
			Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprUserLogicalOp");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr);
			ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, "<TrueFalseCall>k__BackingField");
			ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_ExprCall_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, "<OperatorCall>k__BackingField");
			ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, "<FirstOperandToExamine>k__BackingField");
			ExprUserLogicalOp.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664449);
			ExprUserLogicalOp.NativeMethodInfoPtr_get_TrueFalseCall_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664450);
			ExprUserLogicalOp.NativeMethodInfoPtr_set_TrueFalseCall_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664451);
			ExprUserLogicalOp.NativeMethodInfoPtr_get_OperatorCall_Public_get_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664452);
			ExprUserLogicalOp.NativeMethodInfoPtr_set_OperatorCall_Public_set_Void_ExprCall_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664453);
			ExprUserLogicalOp.NativeMethodInfoPtr_get_FirstOperandToExamine_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664454);
			ExprUserLogicalOp.NativeMethodInfoPtr_set_FirstOperandToExamine_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserLogicalOp>.NativeClassPtr, 100664455);
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprUserLogicalOp(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x00032F64 File Offset: 0x00031164
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x00032F98 File Offset: 0x00031198
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00032FC0 File Offset: 0x000311C0
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x00032FF4 File Offset: 0x000311F4
		public unsafe ExprCall field_Private_ExprCall_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_ExprCall_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprCall>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_ExprCall_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0003301C File Offset: 0x0003121C
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00033050 File Offset: 0x00031250
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserLogicalOp.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExprCall_0;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_ExprCall_0;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeMethodInfoPtr_get_TrueFalseCall_Public_get_Expr_0;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeMethodInfoPtr_set_TrueFalseCall_Public_set_Void_Expr_0;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr_get_OperatorCall_Public_get_ExprCall_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_set_OperatorCall_Public_set_Void_ExprCall_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_get_FirstOperandToExamine_Public_get_Expr_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_set_FirstOperandToExamine_Public_set_Void_Expr_0;
	}
}
