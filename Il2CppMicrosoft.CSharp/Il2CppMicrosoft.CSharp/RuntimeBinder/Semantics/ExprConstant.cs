using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A0 RID: 160
	public sealed class ExprConstant : ExprWithType
	{
		// Token: 0x060007B2 RID: 1970 RVA: 0x0002E704 File Offset: 0x0002C904
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 973177, RefRangeEnd = 973182, XrefRangeStart = 973174, XrefRangeEnd = 973177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprConstant(CType type, ConstVal value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr__ctor_Public_Void_CType_ConstVal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x0002E784 File Offset: 0x0002C984
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x0002E7DC File Offset: 0x0002C9DC
		public unsafe Expr OptionalConstructorCall
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_get_OptionalConstructorCall_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_set_OptionalConstructorCall_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x0002E838 File Offset: 0x0002CA38
		public unsafe bool IsZero
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 973186, RefRangeEnd = 973188, XrefRangeStart = 973182, XrefRangeEnd = 973186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_get_IsZero_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0002E888 File Offset: 0x0002CA88
		public unsafe ConstVal Val
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_get_Val_Public_get_ConstVal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConstVal(intPtr);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x0002E8D4 File Offset: 0x0002CAD4
		public unsafe ulong UInt64Value
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 973192, RefRangeEnd = 973193, XrefRangeStart = 973188, XrefRangeEnd = 973192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_get_UInt64Value_Public_get_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0002E924 File Offset: 0x0002CB24
		public unsafe long Int64Value
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 973197, RefRangeEnd = 973199, XrefRangeStart = 973193, XrefRangeEnd = 973197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_get_Int64Value_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0002E974 File Offset: 0x0002CB74
		public unsafe override Object Object
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973199, XrefRangeEnd = 973307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprConstant.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x0002E9CC File Offset: 0x0002CBCC
		// Note: this type is marked as 'beforefieldinit'.
		static ExprConstant()
		{
			Il2CppClassPointerStore<ExprConstant>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprConstant");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr);
			ExprConstant.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, "<OptionalConstructorCall>k__BackingField");
			ExprConstant.NativeFieldInfoPtr_field_Private_ConstVal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, "<Val>k__BackingField");
			ExprConstant.NativeMethodInfoPtr__ctor_Public_Void_CType_ConstVal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664349);
			ExprConstant.NativeMethodInfoPtr_get_OptionalConstructorCall_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664350);
			ExprConstant.NativeMethodInfoPtr_set_OptionalConstructorCall_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664351);
			ExprConstant.NativeMethodInfoPtr_get_IsZero_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664352);
			ExprConstant.NativeMethodInfoPtr_get_Val_Public_get_ConstVal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664353);
			ExprConstant.NativeMethodInfoPtr_get_UInt64Value_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664354);
			ExprConstant.NativeMethodInfoPtr_get_Int64Value_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664355);
			ExprConstant.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprConstant>.NativeClassPtr, 100664356);
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprConstant(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0002EAC4 File Offset: 0x0002CCC4
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x0002EAF8 File Offset: 0x0002CCF8
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprConstant.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprConstant.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0002EB20 File Offset: 0x0002CD20
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x0002EB52 File Offset: 0x0002CD52
		public ConstVal field_Private_ConstVal_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprConstant.NativeFieldInfoPtr_field_Private_ConstVal_0);
				return new ConstVal(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprConstant.NativeFieldInfoPtr_field_Private_ConstVal_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ConstVal>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ConstVal_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_ConstVal_0;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalConstructorCall_Public_get_Expr_0;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalConstructorCall_Public_set_Void_Expr_0;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_get_IsZero_Public_get_Boolean_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_get_Val_Public_get_ConstVal_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_get_UInt64Value_Public_get_UInt64_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_get_Int64Value_Public_get_Int64_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0;
	}
}
