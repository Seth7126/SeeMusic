using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A6 RID: 166
	public sealed class ExprField : ExprWithType
	{
		// Token: 0x0600080A RID: 2058 RVA: 0x0003025C File Offset: 0x0002E45C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 973379, RefRangeEnd = 973381, XrefRangeStart = 973373, XrefRangeEnd = 973379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprField(CType type, Expr optionalObject, FieldWithType field)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprField>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalObject);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(field);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprField.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_FieldWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000302F0 File Offset: 0x0002E4F0
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00030348 File Offset: 0x0002E548
		public unsafe Expr OptionalObject
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprField.NativeMethodInfoPtr_get_OptionalObject_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprField.NativeMethodInfoPtr_set_OptionalObject_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x000303A4 File Offset: 0x0002E5A4
		public unsafe FieldWithType FieldWithType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprField.NativeMethodInfoPtr_get_FieldWithType_Public_get_FieldWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FieldWithType>(intPtr3) : null;
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000303FC File Offset: 0x0002E5FC
		// Note: this type is marked as 'beforefieldinit'.
		static ExprField()
		{
			Il2CppClassPointerStore<ExprField>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprField");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprField>.NativeClassPtr);
			ExprField.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprField>.NativeClassPtr, "<OptionalObject>k__BackingField");
			ExprField.NativeFieldInfoPtr_field_Private_FieldWithType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprField>.NativeClassPtr, "<FieldWithType>k__BackingField");
			ExprField.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_FieldWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprField>.NativeClassPtr, 100664393);
			ExprField.NativeMethodInfoPtr_get_OptionalObject_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprField>.NativeClassPtr, 100664394);
			ExprField.NativeMethodInfoPtr_set_OptionalObject_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprField>.NativeClassPtr, 100664395);
			ExprField.NativeMethodInfoPtr_get_FieldWithType_Public_get_FieldWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprField>.NativeClassPtr, 100664396);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprField(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000304A4 File Offset: 0x0002E6A4
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x000304D8 File Offset: 0x0002E6D8
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprField.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprField.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00030500 File Offset: 0x0002E700
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x00030534 File Offset: 0x0002E734
		public unsafe FieldWithType field_Private_FieldWithType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprField.NativeFieldInfoPtr_field_Private_FieldWithType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldWithType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprField.NativeFieldInfoPtr_field_Private_FieldWithType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_FieldWithType_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_FieldWithType_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalObject_Public_get_Expr_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalObject_Public_set_Void_Expr_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_get_FieldWithType_Public_get_FieldWithType_0;
	}
}
