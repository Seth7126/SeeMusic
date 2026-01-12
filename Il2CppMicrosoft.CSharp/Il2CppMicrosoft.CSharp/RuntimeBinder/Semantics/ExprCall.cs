using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200009A RID: 154
	public sealed class ExprCall : ExprWithArgs
	{
		// Token: 0x06000770 RID: 1904 RVA: 0x0002D238 File Offset: 0x0002B438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973147, RefRangeEnd = 973148, XrefRangeStart = 973142, XrefRangeEnd = 973147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCall(CType type, EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Expr arguments, ExprMemberGroup member, MethWithInst method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprCall>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arguments);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(member);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(method);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_ExprMemberGroup_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0002D2F8 File Offset: 0x0002B4F8
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x0002D350 File Offset: 0x0002B550
		public unsafe MethWithInst MethWithInst
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_get_MethWithInst_Public_get_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_set_MethWithInst_Public_set_Void_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0002D3AC File Offset: 0x0002B5AC
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x0002D3FC File Offset: 0x0002B5FC
		public unsafe EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique PredefinedMethod
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_get_PredefinedMethod_Public_get_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_set_PredefinedMethod_Public_set_Void_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x0002D450 File Offset: 0x0002B650
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x0002D4A0 File Offset: 0x0002B6A0
		public unsafe NullableCallLiftKind NullableCallLiftKind
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_get_NullableCallLiftKind_Public_get_NullableCallLiftKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 536480, RefRangeEnd = 536489, XrefRangeStart = 536480, XrefRangeEnd = 536489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_set_NullableCallLiftKind_Public_set_Void_NullableCallLiftKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0002D4F4 File Offset: 0x0002B6F4
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x0002D54C File Offset: 0x0002B74C
		public unsafe Expr PConversions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_get_PConversions_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_set_PConversions_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x0002D5A8 File Offset: 0x0002B7A8
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x0002D600 File Offset: 0x0002B800
		public unsafe Expr CastOfNonLiftedResultToLiftedType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_get_CastOfNonLiftedResultToLiftedType_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_set_CastOfNonLiftedResultToLiftedType_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600077B RID: 1915 RVA: 0x0002D65C File Offset: 0x0002B85C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override SymWithType GetSymWithType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCall.NativeMethodInfoPtr_GetSymWithType_Public_Virtual_SymWithType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr3) : null;
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x0002D6B4 File Offset: 0x0002B8B4
		// Note: this type is marked as 'beforefieldinit'.
		static ExprCall()
		{
			Il2CppClassPointerStore<ExprCall>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprCall");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprCall>.NativeClassPtr);
			ExprCall.NativeFieldInfoPtr_field_Private_MethWithInst_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, "<MethWithInst>k__BackingField");
			ExprCall.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, "<PredefinedMethod>k__BackingField");
			ExprCall.NativeFieldInfoPtr_field_Private_NullableCallLiftKind_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, "<NullableCallLiftKind>k__BackingField");
			ExprCall.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, "<PConversions>k__BackingField");
			ExprCall.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, "<CastOfNonLiftedResultToLiftedType>k__BackingField");
			ExprCall.NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_ExprMemberGroup_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664317);
			ExprCall.NativeMethodInfoPtr_get_MethWithInst_Public_get_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664318);
			ExprCall.NativeMethodInfoPtr_set_MethWithInst_Public_set_Void_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664319);
			ExprCall.NativeMethodInfoPtr_get_PredefinedMethod_Public_get_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664320);
			ExprCall.NativeMethodInfoPtr_set_PredefinedMethod_Public_set_Void_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664321);
			ExprCall.NativeMethodInfoPtr_get_NullableCallLiftKind_Public_get_NullableCallLiftKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664322);
			ExprCall.NativeMethodInfoPtr_set_NullableCallLiftKind_Public_set_Void_NullableCallLiftKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664323);
			ExprCall.NativeMethodInfoPtr_get_PConversions_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664324);
			ExprCall.NativeMethodInfoPtr_set_PConversions_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664325);
			ExprCall.NativeMethodInfoPtr_get_CastOfNonLiftedResultToLiftedType_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664326);
			ExprCall.NativeMethodInfoPtr_set_CastOfNonLiftedResultToLiftedType_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664327);
			ExprCall.NativeMethodInfoPtr_GetSymWithType_Public_Virtual_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCall>.NativeClassPtr, 100664328);
		}

		// Token: 0x0600077D RID: 1917 RVA: 0x0002D838 File Offset: 0x0002BA38
		public ExprCall(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0002D844 File Offset: 0x0002BA44
		// (set) Token: 0x0600077F RID: 1919 RVA: 0x0002D878 File Offset: 0x0002BA78
		public unsafe MethWithInst field_Private_MethWithInst_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_MethWithInst_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_MethWithInst_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0002D8A0 File Offset: 0x0002BAA0
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x0002D8C8 File Offset: 0x0002BAC8
		public unsafe EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique field_Private_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0)) = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0002D8EC File Offset: 0x0002BAEC
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x0002D914 File Offset: 0x0002BB14
		public unsafe NullableCallLiftKind field_Private_NullableCallLiftKind_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_NullableCallLiftKind_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_NullableCallLiftKind_0)) = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0002D938 File Offset: 0x0002BB38
		// (set) Token: 0x06000785 RID: 1925 RVA: 0x0002D96C File Offset: 0x0002BB6C
		public new unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0002D994 File Offset: 0x0002BB94
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x0002D9C8 File Offset: 0x0002BBC8
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCall.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethWithInst_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_NullableCallLiftKind_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CType_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Expr_ExprMemberGroup_MethWithInst_0;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr_get_MethWithInst_Public_get_MethWithInst_0;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeMethodInfoPtr_set_MethWithInst_Public_set_Void_MethWithInst_0;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeMethodInfoPtr_get_PredefinedMethod_Public_get_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr_set_PredefinedMethod_Public_set_Void_EnumPrivateSealedvaPM83PMPMPMPMPMPMPMUnique_0;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeMethodInfoPtr_get_NullableCallLiftKind_Public_get_NullableCallLiftKind_0;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeMethodInfoPtr_set_NullableCallLiftKind_Public_set_Void_NullableCallLiftKind_0;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_get_PConversions_Public_get_Expr_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_set_PConversions_Public_set_Void_Expr_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr_get_CastOfNonLiftedResultToLiftedType_Public_get_Expr_0;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeMethodInfoPtr_set_CastOfNonLiftedResultToLiftedType_Public_set_Void_Expr_0;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeMethodInfoPtr_GetSymWithType_Public_Virtual_SymWithType_0;
	}
}
