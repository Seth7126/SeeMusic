using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200009E RID: 158
	public sealed class ExprMulti : ExprWithType
	{
		// Token: 0x0600079B RID: 1947 RVA: 0x0002DF9C File Offset: 0x0002C19C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973167, RefRangeEnd = 973168, XrefRangeStart = 973163, XrefRangeEnd = 973167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprMulti(CType type, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr left, Expr op)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(op);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMulti.NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0002E044 File Offset: 0x0002C244
		// (set) Token: 0x0600079D RID: 1949 RVA: 0x0002E09C File Offset: 0x0002C29C
		public unsafe Expr Left
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMulti.NativeMethodInfoPtr_get_Left_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMulti.NativeMethodInfoPtr_set_Left_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0002E0F8 File Offset: 0x0002C2F8
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x0002E150 File Offset: 0x0002C350
		public unsafe Expr Operator
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMulti.NativeMethodInfoPtr_get_Operator_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMulti.NativeMethodInfoPtr_set_Operator_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x0002E1AC File Offset: 0x0002C3AC
		// Note: this type is marked as 'beforefieldinit'.
		static ExprMulti()
		{
			Il2CppClassPointerStore<ExprMulti>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprMulti");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr);
			ExprMulti.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, "<Left>k__BackingField");
			ExprMulti.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, "<Operator>k__BackingField");
			ExprMulti.NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, 100664338);
			ExprMulti.NativeMethodInfoPtr_get_Left_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, 100664339);
			ExprMulti.NativeMethodInfoPtr_set_Left_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, 100664340);
			ExprMulti.NativeMethodInfoPtr_get_Operator_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, 100664341);
			ExprMulti.NativeMethodInfoPtr_set_Operator_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMulti>.NativeClassPtr, 100664342);
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprMulti(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0002E268 File Offset: 0x0002C468
		// (set) Token: 0x060007A3 RID: 1955 RVA: 0x0002E29C File Offset: 0x0002C49C
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMulti.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMulti.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0002E2C4 File Offset: 0x0002C4C4
		// (set) Token: 0x060007A5 RID: 1957 RVA: 0x0002E2F8 File Offset: 0x0002C4F8
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMulti.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMulti.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_Expr_0;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeMethodInfoPtr_get_Left_Public_get_Expr_0;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeMethodInfoPtr_set_Left_Public_set_Void_Expr_0;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeMethodInfoPtr_get_Operator_Public_get_Expr_0;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeMethodInfoPtr_set_Operator_Public_set_Void_Expr_0;
	}
}
