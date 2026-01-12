using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000AA RID: 170
	public sealed class ExprMemberGroup : ExprWithType
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x00030CC8 File Offset: 0x0002EEC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 973415, RefRangeEnd = 973417, XrefRangeStart = 973400, XrefRangeEnd = 973415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprMemberGroup(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, Name name, TypeArray typeArgs, EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique symKind, CType parentType, Expr optionalObject, CMemberLookupResults memberLookupResults)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(typeArgs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref symKind;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalObject);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(memberLookupResults);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Name_TypeArray_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_CType_Expr_CMemberLookupResults_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00030DB0 File Offset: 0x0002EFB0
		public unsafe Name Name
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_Name_Public_get_Name_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Name>(intPtr3) : null;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00030E08 File Offset: 0x0002F008
		public unsafe TypeArray TypeArgs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_TypeArgs_Public_get_TypeArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00030E60 File Offset: 0x0002F060
		public unsafe EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique SymKind
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_SymKind_Public_get_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00030EB0 File Offset: 0x0002F0B0
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x00030F08 File Offset: 0x0002F108
		public unsafe Expr OptionalObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_OptionalObject_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_set_OptionalObject_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000227 RID: 551
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x00030F64 File Offset: 0x0002F164
		public unsafe Expr OptionalLHS
		{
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_set_OptionalLHS_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00030FC0 File Offset: 0x0002F1C0
		public unsafe CMemberLookupResults MemberLookupResults
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_MemberLookupResults_Public_get_CMemberLookupResults_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CMemberLookupResults>(intPtr3) : null;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00031018 File Offset: 0x0002F218
		public unsafe CType ParentType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_ParentType_Public_get_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CType>(intPtr3) : null;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00031070 File Offset: 0x0002F270
		public unsafe bool IsDelegate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprMemberGroup.NativeMethodInfoPtr_get_IsDelegate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000838 RID: 2104 RVA: 0x000310C0 File Offset: 0x0002F2C0
		// Note: this type is marked as 'beforefieldinit'.
		static ExprMemberGroup()
		{
			Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprMemberGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr);
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_Name_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<Name>k__BackingField");
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_TypeArray_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<TypeArgs>k__BackingField");
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<SymKind>k__BackingField");
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<OptionalObject>k__BackingField");
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<OptionalLHS>k__BackingField");
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_CMemberLookupResults_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<MemberLookupResults>k__BackingField");
			ExprMemberGroup.NativeFieldInfoPtr_field_Private_CType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, "<ParentType>k__BackingField");
			ExprMemberGroup.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Name_TypeArray_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_CType_Expr_CMemberLookupResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664407);
			ExprMemberGroup.NativeMethodInfoPtr_get_Name_Public_get_Name_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664408);
			ExprMemberGroup.NativeMethodInfoPtr_get_TypeArgs_Public_get_TypeArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664409);
			ExprMemberGroup.NativeMethodInfoPtr_get_SymKind_Public_get_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664410);
			ExprMemberGroup.NativeMethodInfoPtr_get_OptionalObject_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664411);
			ExprMemberGroup.NativeMethodInfoPtr_set_OptionalObject_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664412);
			ExprMemberGroup.NativeMethodInfoPtr_set_OptionalLHS_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664413);
			ExprMemberGroup.NativeMethodInfoPtr_get_MemberLookupResults_Public_get_CMemberLookupResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664414);
			ExprMemberGroup.NativeMethodInfoPtr_get_ParentType_Public_get_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664415);
			ExprMemberGroup.NativeMethodInfoPtr_get_IsDelegate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprMemberGroup>.NativeClassPtr, 100664416);
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprMemberGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00031244 File Offset: 0x0002F444
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00031278 File Offset: 0x0002F478
		public unsafe Name field_Private_Name_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_Name_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Name>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_Name_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x000312A0 File Offset: 0x0002F4A0
		// (set) Token: 0x0600083D RID: 2109 RVA: 0x000312D4 File Offset: 0x0002F4D4
		public unsafe TypeArray field_Private_TypeArray_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_TypeArray_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_TypeArray_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x000312FC File Offset: 0x0002F4FC
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x00031324 File Offset: 0x0002F524
		public unsafe EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique field_Private_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0)) = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00031348 File Offset: 0x0002F548
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x0003137C File Offset: 0x0002F57C
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x000313A4 File Offset: 0x0002F5A4
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x000313D8 File Offset: 0x0002F5D8
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00031400 File Offset: 0x0002F600
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x00031434 File Offset: 0x0002F634
		public unsafe CMemberLookupResults field_Private_CMemberLookupResults_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_CMemberLookupResults_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CMemberLookupResults>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_CMemberLookupResults_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x0003145C File Offset: 0x0002F65C
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00031490 File Offset: 0x0002F690
		public new unsafe CType field_Private_CType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_CType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprMemberGroup.NativeFieldInfoPtr_field_Private_CType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Name_0;

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TypeArray_0;

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CMemberLookupResults_0;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CType_0;

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_Name_TypeArray_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_CType_Expr_CMemberLookupResults_0;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_Name_0;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeArgs_Public_get_TypeArray_0;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeMethodInfoPtr_get_SymKind_Public_get_EnumPrivateSealedvaSK11SKSKSKSKSKSKSKUnique_0;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalObject_Public_get_Expr_0;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalObject_Public_set_Void_Expr_0;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalLHS_Public_set_Void_Expr_0;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberLookupResults_Public_get_CMemberLookupResults_0;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_get_ParentType_Public_get_CType_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDelegate_Public_get_Boolean_0;
	}
}
