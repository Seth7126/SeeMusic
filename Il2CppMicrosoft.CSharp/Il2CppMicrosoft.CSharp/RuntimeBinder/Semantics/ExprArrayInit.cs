using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000096 RID: 150
	public sealed class ExprArrayInit : ExprWithType
	{
		// Token: 0x06000736 RID: 1846 RVA: 0x0002BFDC File Offset: 0x0002A1DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973113, RefRangeEnd = 973114, XrefRangeStart = 973108, XrefRangeEnd = 973113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprArrayInit(CType type, Expr arguments, Expr argumentDimensions, Il2CppStructArray<int> dimensionSizes, int dimensionSize)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentDimensions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dimensionSizes);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dimensionSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0002C09C File Offset: 0x0002A29C
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x0002C0F4 File Offset: 0x0002A2F4
		public unsafe Expr OptionalArguments
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_get_OptionalArguments_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_set_OptionalArguments_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0002C150 File Offset: 0x0002A350
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x0002C1A8 File Offset: 0x0002A3A8
		public unsafe Expr OptionalArgumentDimensions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_get_OptionalArgumentDimensions_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_set_OptionalArgumentDimensions_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0002C204 File Offset: 0x0002A404
		public unsafe Il2CppStructArray<int> DimensionSizes
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_get_DimensionSizes_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0002C25C File Offset: 0x0002A45C
		public unsafe int DimensionSize
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_set_DimensionSize_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0002C2B0 File Offset: 0x0002A4B0
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0002C300 File Offset: 0x0002A500
		public unsafe bool GeneratedForParamArray
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_get_GeneratedForParamArray_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprArrayInit.NativeMethodInfoPtr_set_GeneratedForParamArray_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0002C354 File Offset: 0x0002A554
		// Note: this type is marked as 'beforefieldinit'.
		static ExprArrayInit()
		{
			Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprArrayInit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr);
			ExprArrayInit.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, "<OptionalArguments>k__BackingField");
			ExprArrayInit.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, "<OptionalArgumentDimensions>k__BackingField");
			ExprArrayInit.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, "<DimensionSizes>k__BackingField");
			ExprArrayInit.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, "<DimensionSize>k__BackingField");
			ExprArrayInit.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, "<GeneratedForParamArray>k__BackingField");
			ExprArrayInit.NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664291);
			ExprArrayInit.NativeMethodInfoPtr_get_OptionalArguments_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664292);
			ExprArrayInit.NativeMethodInfoPtr_set_OptionalArguments_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664293);
			ExprArrayInit.NativeMethodInfoPtr_get_OptionalArgumentDimensions_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664294);
			ExprArrayInit.NativeMethodInfoPtr_set_OptionalArgumentDimensions_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664295);
			ExprArrayInit.NativeMethodInfoPtr_get_DimensionSizes_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664296);
			ExprArrayInit.NativeMethodInfoPtr_set_DimensionSize_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664297);
			ExprArrayInit.NativeMethodInfoPtr_get_GeneratedForParamArray_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664298);
			ExprArrayInit.NativeMethodInfoPtr_set_GeneratedForParamArray_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprArrayInit>.NativeClassPtr, 100664299);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprArrayInit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0002C49C File Offset: 0x0002A69C
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0002C4D0 File Offset: 0x0002A6D0
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0002C4F8 File Offset: 0x0002A6F8
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x0002C52C File Offset: 0x0002A72C
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0002C554 File Offset: 0x0002A754
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x0002C588 File Offset: 0x0002A788
		public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0002C5B0 File Offset: 0x0002A7B0
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x0002C5D8 File Offset: 0x0002A7D8
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0002C5FC File Offset: 0x0002A7FC
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x0002C624 File Offset: 0x0002A824
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprArrayInit.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_Expr_Expr_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalArguments_Public_get_Expr_0;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalArguments_Public_set_Void_Expr_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalArgumentDimensions_Public_get_Expr_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalArgumentDimensions_Public_set_Void_Expr_0;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeMethodInfoPtr_get_DimensionSizes_Public_get_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeMethodInfoPtr_set_DimensionSize_Public_set_Void_Int32_0;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeMethodInfoPtr_get_GeneratedForParamArray_Public_get_Boolean_0;

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeMethodInfoPtr_set_GeneratedForParamArray_Public_set_Void_Boolean_0;
	}
}
