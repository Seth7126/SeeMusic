using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000B2 RID: 178
	public sealed class ExprUserDefinedConversion : Expr
	{
		// Token: 0x06000884 RID: 2180 RVA: 0x00032770 File Offset: 0x00030970
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973573, RefRangeEnd = 973574, XrefRangeStart = 973567, XrefRangeEnd = 973573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprUserDefinedConversion(Expr argument, Expr call, MethWithInst method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(argument);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserDefinedConversion.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00032804 File Offset: 0x00030A04
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x0003285C File Offset: 0x00030A5C
		public unsafe Expr Argument
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserDefinedConversion.NativeMethodInfoPtr_get_Argument_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserDefinedConversion.NativeMethodInfoPtr_set_Argument_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x000328B8 File Offset: 0x00030AB8
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00032910 File Offset: 0x00030B10
		public unsafe Expr UserDefinedCall
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserDefinedConversion.NativeMethodInfoPtr_get_UserDefinedCall_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserDefinedConversion.NativeMethodInfoPtr_set_UserDefinedCall_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x0003296C File Offset: 0x00030B6C
		public unsafe MethWithInst UserDefinedCallMethod
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprUserDefinedConversion.NativeMethodInfoPtr_get_UserDefinedCallMethod_Public_get_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr3) : null;
			}
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000329C4 File Offset: 0x00030BC4
		// Note: this type is marked as 'beforefieldinit'.
		static ExprUserDefinedConversion()
		{
			Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprUserDefinedConversion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr);
			ExprUserDefinedConversion.NativeFieldInfoPtr__userDefinedCall = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, "_userDefinedCall");
			ExprUserDefinedConversion.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, "<Argument>k__BackingField");
			ExprUserDefinedConversion.NativeFieldInfoPtr_field_Private_MethWithInst_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, "<UserDefinedCallMethod>k__BackingField");
			ExprUserDefinedConversion.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, 100664443);
			ExprUserDefinedConversion.NativeMethodInfoPtr_get_Argument_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, 100664444);
			ExprUserDefinedConversion.NativeMethodInfoPtr_set_Argument_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, 100664445);
			ExprUserDefinedConversion.NativeMethodInfoPtr_get_UserDefinedCall_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, 100664446);
			ExprUserDefinedConversion.NativeMethodInfoPtr_set_UserDefinedCall_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, 100664447);
			ExprUserDefinedConversion.NativeMethodInfoPtr_get_UserDefinedCallMethod_Public_get_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprUserDefinedConversion>.NativeClassPtr, 100664448);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprUserDefinedConversion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00032AA8 File Offset: 0x00030CA8
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x00032ADC File Offset: 0x00030CDC
		public unsafe Expr _userDefinedCall
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserDefinedConversion.NativeFieldInfoPtr__userDefinedCall);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserDefinedConversion.NativeFieldInfoPtr__userDefinedCall), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x00032B04 File Offset: 0x00030D04
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x00032B38 File Offset: 0x00030D38
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserDefinedConversion.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserDefinedConversion.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00032B60 File Offset: 0x00030D60
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x00032B94 File Offset: 0x00030D94
		public unsafe MethWithInst field_Private_MethWithInst_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserDefinedConversion.NativeFieldInfoPtr_field_Private_MethWithInst_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprUserDefinedConversion.NativeFieldInfoPtr_field_Private_MethWithInst_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeFieldInfoPtr__userDefinedCall;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethWithInst_0;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_MethWithInst_0;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeMethodInfoPtr_get_Argument_Public_get_Expr_0;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeMethodInfoPtr_set_Argument_Public_set_Void_Expr_0;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDefinedCall_Public_get_Expr_0;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeMethodInfoPtr_set_UserDefinedCall_Public_set_Void_Expr_0;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDefinedCallMethod_Public_get_MethWithInst_0;
	}
}
