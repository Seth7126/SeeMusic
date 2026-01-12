using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x0200009B RID: 155
	public sealed class ExprCast : ExprWithType
	{
		// Token: 0x06000788 RID: 1928 RVA: 0x0002D9F0 File Offset: 0x0002BBF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 973151, RefRangeEnd = 973152, XrefRangeStart = 973148, XrefRangeEnd = 973151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprCast(EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique flags, CType type, Expr argument)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprCast>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argument);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCast.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0002DA80 File Offset: 0x0002BC80
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x0002DAD8 File Offset: 0x0002BCD8
		public unsafe Expr Argument
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCast.NativeMethodInfoPtr_get_Argument_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCast.NativeMethodInfoPtr_set_Argument_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0002DB34 File Offset: 0x0002BD34
		public unsafe bool IsBoxingCast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCast.NativeMethodInfoPtr_get_IsBoxingCast_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x0002DB84 File Offset: 0x0002BD84
		public unsafe override Object Object
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 973152, XrefRangeEnd = 973156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprCast.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x0002DBDC File Offset: 0x0002BDDC
		// Note: this type is marked as 'beforefieldinit'.
		static ExprCast()
		{
			Il2CppClassPointerStore<ExprCast>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprCast");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprCast>.NativeClassPtr);
			ExprCast.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprCast>.NativeClassPtr, "<Argument>k__BackingField");
			ExprCast.NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCast>.NativeClassPtr, 100664329);
			ExprCast.NativeMethodInfoPtr_get_Argument_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCast>.NativeClassPtr, 100664330);
			ExprCast.NativeMethodInfoPtr_set_Argument_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCast>.NativeClassPtr, 100664331);
			ExprCast.NativeMethodInfoPtr_get_IsBoxingCast_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCast>.NativeClassPtr, 100664332);
			ExprCast.NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprCast>.NativeClassPtr, 100664333);
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x0002BF18 File Offset: 0x0002A118
		public ExprCast(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0002DC84 File Offset: 0x0002BE84
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x0002DCB8 File Offset: 0x0002BEB8
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCast.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprCast.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EnumPrivateSealedvaEX63EXEXEXEXEXEXEXUnique_CType_Expr_0;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeMethodInfoPtr_get_Argument_Public_get_Expr_0;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeMethodInfoPtr_set_Argument_Public_set_Void_Expr_0;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBoxingCast_Public_get_Boolean_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_Virtual_get_Object_0;
	}
}
