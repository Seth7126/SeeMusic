using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000095 RID: 149
	public sealed class ExprArrayIndex : ExprWithType
	{
		// Token: 0x0600072B RID: 1835 RVA: 0x0002BC60 File Offset: 0x00029E60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973107, RefRangeEnd = 973108, XrefRangeStart = 973103, XrefRangeEnd = 973107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprArrayIndex(CType type, Expr array, Expr index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(array);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(index);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayIndex.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0002BCF4 File Offset: 0x00029EF4
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0002BD4C File Offset: 0x00029F4C
		public unsafe Expr Array
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayIndex.NativeMethodInfoPtr_get_Array_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayIndex.NativeMethodInfoPtr_set_Array_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0002BDA8 File Offset: 0x00029FA8
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0002BE00 File Offset: 0x0002A000
		public unsafe Expr Index
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayIndex.NativeMethodInfoPtr_get_Index_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayIndex.NativeMethodInfoPtr_set_Index_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0002BE5C File Offset: 0x0002A05C
		// Note: this type is marked as 'beforefieldinit'.
		static ExprArrayIndex()
		{
			Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprArrayIndex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr);
			ExprArrayIndex.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, "<Array>k__BackingField");
			ExprArrayIndex.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, "<Index>k__BackingField");
			ExprArrayIndex.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, 100664286);
			ExprArrayIndex.NativeMethodInfoPtr_get_Array_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, 100664287);
			ExprArrayIndex.NativeMethodInfoPtr_set_Array_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, 100664288);
			ExprArrayIndex.NativeMethodInfoPtr_get_Index_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, 100664289);
			ExprArrayIndex.NativeMethodInfoPtr_set_Index_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayIndex>.NativeClassPtr, 100664290);
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprArrayIndex(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0002BF24 File Offset: 0x0002A124
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x0002BF58 File Offset: 0x0002A158
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayIndex.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayIndex.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002BF80 File Offset: 0x0002A180
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0002BFB4 File Offset: 0x0002A1B4
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayIndex.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayIndex.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_0;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr_get_Array_Public_get_Expr_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeMethodInfoPtr_set_Array_Public_set_Void_Expr_0;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeMethodInfoPtr_get_Index_Public_get_Expr_0;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeMethodInfoPtr_set_Index_Public_set_Void_Expr_0;
	}
}
