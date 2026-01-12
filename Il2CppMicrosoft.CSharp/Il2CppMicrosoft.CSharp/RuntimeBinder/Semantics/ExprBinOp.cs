using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000098 RID: 152
	public sealed class ExprBinOp : ExprOperator
	{
		// Token: 0x06000756 RID: 1878 RVA: 0x0002C9A0 File Offset: 0x0002ABA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973126, RefRangeEnd = 973127, XrefRangeStart = 973122, XrefRangeEnd = 973126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprBinOp(ExpressionKind kind, CType type, Expr left, Expr right)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0002CA48 File Offset: 0x0002AC48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973133, RefRangeEnd = 973134, XrefRangeStart = 973127, XrefRangeEnd = 973133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprBinOp(ExpressionKind kind, CType type, Expr left, Expr right, Expr call, MethPropWithInst userMethod)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_Expr_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0002CB20 File Offset: 0x0002AD20
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x0002CB78 File Offset: 0x0002AD78
		public unsafe Expr OptionalLeftChild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr_get_OptionalLeftChild_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr_set_OptionalLeftChild_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x0002CBD4 File Offset: 0x0002ADD4
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x0002CC2C File Offset: 0x0002AE2C
		public unsafe Expr OptionalRightChild
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr_get_OptionalRightChild_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr_set_OptionalRightChild_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001CD RID: 461
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x0002CC88 File Offset: 0x0002AE88
		public unsafe bool IsLifted
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr_set_IsLifted_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002CCDC File Offset: 0x0002AEDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973134, RefRangeEnd = 973135, XrefRangeStart = 973134, XrefRangeEnd = 973134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAssignment()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprBinOp.NativeMethodInfoPtr_SetAssignment_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0002CD20 File Offset: 0x0002AF20
		// Note: this type is marked as 'beforefieldinit'.
		static ExprBinOp()
		{
			Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprBinOp");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr);
			ExprBinOp.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, "<OptionalLeftChild>k__BackingField");
			ExprBinOp.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, "<OptionalRightChild>k__BackingField");
			ExprBinOp.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, "<IsLifted>k__BackingField");
			ExprBinOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664305);
			ExprBinOp.NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_Expr_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664306);
			ExprBinOp.NativeMethodInfoPtr_get_OptionalLeftChild_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664307);
			ExprBinOp.NativeMethodInfoPtr_set_OptionalLeftChild_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664308);
			ExprBinOp.NativeMethodInfoPtr_get_OptionalRightChild_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664309);
			ExprBinOp.NativeMethodInfoPtr_set_OptionalRightChild_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664310);
			ExprBinOp.NativeMethodInfoPtr_set_IsLifted_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664311);
			ExprBinOp.NativeMethodInfoPtr_SetAssignment_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprBinOp>.NativeClassPtr, 100664312);
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0002CE2C File Offset: 0x0002B02C
		public ExprBinOp(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0002CE38 File Offset: 0x0002B038
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x0002CE6C File Offset: 0x0002B06C
		public new unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBinOp.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBinOp.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0002CE94 File Offset: 0x0002B094
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x0002CEC8 File Offset: 0x0002B0C8
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBinOp.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBinOp.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0002CEF0 File Offset: 0x0002B0F0
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x0002CF18 File Offset: 0x0002B118
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBinOp.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprBinOp.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_0;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ExpressionKind_CType_Expr_Expr_Expr_MethPropWithInst_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalLeftChild_Public_get_Expr_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalLeftChild_Public_set_Void_Expr_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalRightChild_Public_get_Expr_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalRightChild_Public_set_Void_Expr_0;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeMethodInfoPtr_set_IsLifted_Public_set_Void_Boolean_0;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeMethodInfoPtr_SetAssignment_Public_Void_0;
	}
}
