using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A3 RID: 163
	public class ExprWithArgs : ExprWithType
	{
		// Token: 0x060007EE RID: 2030 RVA: 0x0002F9C4 File Offset: 0x0002DBC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprWithArgs(ExpressionKind kind, CType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithArgs.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0002FA3C File Offset: 0x0002DC3C
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0002FA94 File Offset: 0x0002DC94
		public unsafe ExprMemberGroup MemberGroup
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithArgs.NativeMethodInfoPtr_get_MemberGroup_Public_get_ExprMemberGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExprMemberGroup>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithArgs.NativeMethodInfoPtr_set_MemberGroup_Public_set_Void_ExprMemberGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0002FAF0 File Offset: 0x0002DCF0
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0002FB48 File Offset: 0x0002DD48
		public unsafe Expr OptionalArguments
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithArgs.NativeMethodInfoPtr_get_OptionalArguments_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprWithArgs.NativeMethodInfoPtr_set_OptionalArguments_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002FBA4 File Offset: 0x0002DDA4
		[CallerCount(0)]
		public unsafe virtual SymWithType GetSymWithType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExprWithArgs.NativeMethodInfoPtr_GetSymWithType_Public_Abstract_Virtual_New_SymWithType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SymWithType>(intPtr3) : null;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002FC08 File Offset: 0x0002DE08
		// Note: this type is marked as 'beforefieldinit'.
		static ExprWithArgs()
		{
			Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprWithArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr);
			ExprWithArgs.NativeFieldInfoPtr_field_Private_ExprMemberGroup_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, "<MemberGroup>k__BackingField");
			ExprWithArgs.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, "<OptionalArguments>k__BackingField");
			ExprWithArgs.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, 100664379);
			ExprWithArgs.NativeMethodInfoPtr_get_MemberGroup_Public_get_ExprMemberGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, 100664380);
			ExprWithArgs.NativeMethodInfoPtr_set_MemberGroup_Public_set_Void_ExprMemberGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, 100664381);
			ExprWithArgs.NativeMethodInfoPtr_get_OptionalArguments_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, 100664382);
			ExprWithArgs.NativeMethodInfoPtr_set_OptionalArguments_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, 100664383);
			ExprWithArgs.NativeMethodInfoPtr_GetSymWithType_Public_Abstract_Virtual_New_SymWithType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprWithArgs>.NativeClassPtr, 100664384);
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprWithArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0002FCD8 File Offset: 0x0002DED8
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x0002FD0C File Offset: 0x0002DF0C
		public unsafe ExprMemberGroup field_Private_ExprMemberGroup_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprWithArgs.NativeFieldInfoPtr_field_Private_ExprMemberGroup_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExprMemberGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprWithArgs.NativeFieldInfoPtr_field_Private_ExprMemberGroup_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0002FD34 File Offset: 0x0002DF34
		// (set) Token: 0x060007F9 RID: 2041 RVA: 0x0002FD68 File Offset: 0x0002DF68
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprWithArgs.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprWithArgs.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExprMemberGroup_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionKind_CType_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberGroup_Public_get_ExprMemberGroup_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_set_MemberGroup_Public_set_Void_ExprMemberGroup_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalArguments_Public_get_Expr_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalArguments_Public_set_Void_Expr_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr_GetSymWithType_Public_Abstract_Virtual_New_SymWithType_0;
	}
}
