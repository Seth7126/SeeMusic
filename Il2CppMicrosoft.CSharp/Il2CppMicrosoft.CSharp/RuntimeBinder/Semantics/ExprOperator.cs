using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A2 RID: 162
	public class ExprOperator : ExprWithType
	{
		// Token: 0x060007DF RID: 2015 RVA: 0x0002F4D8 File Offset: 0x0002D6D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973314, XrefRangeEnd = 973316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprOperator(ExpressionKind kind, CType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x0002F550 File Offset: 0x0002D750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973316, XrefRangeEnd = 973320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprOperator(ExpressionKind kind, CType type, Expr call, MethPropWithInst userDefinedMethod)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(call);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(userDefinedMethod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_Expr_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		public unsafe Expr OptionalUserDefinedCall
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr_get_OptionalUserDefinedCall_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr3) : null;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0002F650 File Offset: 0x0002D850
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0002F6A8 File Offset: 0x0002D8A8
		public unsafe MethWithInst PredefinedMethodToCall
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr_get_PredefinedMethodToCall_Public_get_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr_set_PredefinedMethodToCall_Public_set_Void_MethWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0002F704 File Offset: 0x0002D904
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x0002F75C File Offset: 0x0002D95C
		public unsafe MethPropWithInst UserDefinedCallMethod
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr_get_UserDefinedCallMethod_Public_get_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprOperator.NativeMethodInfoPtr_set_UserDefinedCallMethod_Public_set_Void_MethPropWithInst_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002F7B8 File Offset: 0x0002D9B8
		// Note: this type is marked as 'beforefieldinit'.
		static ExprOperator()
		{
			Il2CppClassPointerStore<ExprOperator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprOperator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr);
			ExprOperator.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, "<OptionalUserDefinedCall>k__BackingField");
			ExprOperator.NativeFieldInfoPtr_field_Private_MethWithInst_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, "<PredefinedMethodToCall>k__BackingField");
			ExprOperator.NativeFieldInfoPtr_field_Private_MethPropWithInst_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, "<UserDefinedCallMethod>k__BackingField");
			ExprOperator.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664372);
			ExprOperator.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_Expr_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664373);
			ExprOperator.NativeMethodInfoPtr_get_OptionalUserDefinedCall_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664374);
			ExprOperator.NativeMethodInfoPtr_get_PredefinedMethodToCall_Public_get_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664375);
			ExprOperator.NativeMethodInfoPtr_set_PredefinedMethodToCall_Public_set_Void_MethWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664376);
			ExprOperator.NativeMethodInfoPtr_get_UserDefinedCallMethod_Public_get_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664377);
			ExprOperator.NativeMethodInfoPtr_set_UserDefinedCallMethod_Public_set_Void_MethPropWithInst_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprOperator>.NativeClassPtr, 100664378);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprOperator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0002F8B0 File Offset: 0x0002DAB0
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x0002F8E4 File Offset: 0x0002DAE4
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprOperator.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprOperator.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x0002F90C File Offset: 0x0002DB0C
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x0002F940 File Offset: 0x0002DB40
		public unsafe MethWithInst field_Private_MethWithInst_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprOperator.NativeFieldInfoPtr_field_Private_MethWithInst_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethWithInst>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprOperator.NativeFieldInfoPtr_field_Private_MethWithInst_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060007EC RID: 2028 RVA: 0x0002F968 File Offset: 0x0002DB68
		// (set) Token: 0x060007ED RID: 2029 RVA: 0x0002F99C File Offset: 0x0002DB9C
		public unsafe MethPropWithInst field_Private_MethPropWithInst_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprOperator.NativeFieldInfoPtr_field_Private_MethPropWithInst_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethPropWithInst>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprOperator.NativeFieldInfoPtr_field_Private_MethPropWithInst_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethWithInst_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MethPropWithInst_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_Expr_MethPropWithInst_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalUserDefinedCall_Public_get_Expr_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_get_PredefinedMethodToCall_Public_get_MethWithInst_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_set_PredefinedMethodToCall_Public_set_Void_MethWithInst_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_get_UserDefinedCallMethod_Public_get_MethPropWithInst_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_set_UserDefinedCallMethod_Public_set_Void_MethPropWithInst_0;
	}
}
