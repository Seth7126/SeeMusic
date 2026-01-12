using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000097 RID: 151
	public sealed class ExprAssignment : Expr
	{
		// Token: 0x0600074B RID: 1867 RVA: 0x0002C648 File Offset: 0x0002A848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973118, RefRangeEnd = 973119, XrefRangeStart = 973114, XrefRangeEnd = 973118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprAssignment(Expr lhs, Expr rhs)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lhs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rhs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprAssignment.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0002C6C4 File Offset: 0x0002A8C4
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x0002C71C File Offset: 0x0002A91C
		public unsafe Expr prop_Expr_0
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprAssignment.NativeMethodInfoPtr_get_LHS_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973119, XrefRangeEnd = 973122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprAssignment.NativeMethodInfoPtr_set_LHS_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0002C778 File Offset: 0x0002A978
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x0002C7D0 File Offset: 0x0002A9D0
		public unsafe Expr prop_Expr_1
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprAssignment.NativeMethodInfoPtr_get_RHS_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprAssignment.NativeMethodInfoPtr_set_RHS_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002C82C File Offset: 0x0002AA2C
		// Note: this type is marked as 'beforefieldinit'.
		static ExprAssignment()
		{
			Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprAssignment");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr);
			ExprAssignment.NativeFieldInfoPtr__lhs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, "_lhs");
			ExprAssignment.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, "<RHS>k__BackingField");
			ExprAssignment.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, 100664300);
			ExprAssignment.NativeMethodInfoPtr_get_LHS_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, 100664301);
			ExprAssignment.NativeMethodInfoPtr_set_LHS_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, 100664302);
			ExprAssignment.NativeMethodInfoPtr_get_RHS_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, 100664303);
			ExprAssignment.NativeMethodInfoPtr_set_RHS_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprAssignment>.NativeClassPtr, 100664304);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprAssignment(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0002C8E8 File Offset: 0x0002AAE8
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x0002C91C File Offset: 0x0002AB1C
		public unsafe Expr _lhs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprAssignment.NativeFieldInfoPtr__lhs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprAssignment.NativeFieldInfoPtr__lhs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x0002C944 File Offset: 0x0002AB44
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x0002C978 File Offset: 0x0002AB78
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprAssignment.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprAssignment.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeFieldInfoPtr__lhs;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_get_LHS_Public_get_Expr_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_set_LHS_Public_set_Void_Expr_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_get_RHS_Public_get_Expr_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_set_RHS_Public_set_Void_Expr_0;
	}
}
