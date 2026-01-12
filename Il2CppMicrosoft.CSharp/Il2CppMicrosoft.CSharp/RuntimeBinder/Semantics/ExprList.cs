using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x020000A8 RID: 168
	public sealed class ExprList : Expr
	{
		// Token: 0x0600081D RID: 2077 RVA: 0x000307EC File Offset: 0x0002E9EC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 973389, RefRangeEnd = 973395, XrefRangeStart = 973386, XrefRangeEnd = 973389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExprList(Expr optionalElement, Expr optionalNextListNode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExprList>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionalElement);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalNextListNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprList.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00030868 File Offset: 0x0002EA68
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x000308C0 File Offset: 0x0002EAC0
		public unsafe Expr OptionalElement
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprList.NativeMethodInfoPtr_get_OptionalElement_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprList.NativeMethodInfoPtr_set_OptionalElement_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0003091C File Offset: 0x0002EB1C
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x00030974 File Offset: 0x0002EB74
		public unsafe Expr OptionalNextListNode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprList.NativeMethodInfoPtr_get_OptionalNextListNode_Public_get_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExprList.NativeMethodInfoPtr_set_OptionalNextListNode_Public_set_Void_Expr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x000309D0 File Offset: 0x0002EBD0
		// Note: this type is marked as 'beforefieldinit'.
		static ExprList()
		{
			Il2CppClassPointerStore<ExprList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExprList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExprList>.NativeClassPtr);
			ExprList.NativeFieldInfoPtr_field_Private_Expr_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprList>.NativeClassPtr, "<OptionalElement>k__BackingField");
			ExprList.NativeFieldInfoPtr_field_Private_Expr_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExprList>.NativeClassPtr, "<OptionalNextListNode>k__BackingField");
			ExprList.NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprList>.NativeClassPtr, 100664400);
			ExprList.NativeMethodInfoPtr_get_OptionalElement_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprList>.NativeClassPtr, 100664401);
			ExprList.NativeMethodInfoPtr_set_OptionalElement_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprList>.NativeClassPtr, 100664402);
			ExprList.NativeMethodInfoPtr_get_OptionalNextListNode_Public_get_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprList>.NativeClassPtr, 100664403);
			ExprList.NativeMethodInfoPtr_set_OptionalNextListNode_Public_set_Void_Expr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExprList>.NativeClassPtr, 100664404);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00008CFB File Offset: 0x00006EFB
		public ExprList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x00030A8C File Offset: 0x0002EC8C
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x00030AC0 File Offset: 0x0002ECC0
		public unsafe Expr field_Private_Expr_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprList.NativeFieldInfoPtr_field_Private_Expr_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprList.NativeFieldInfoPtr_field_Private_Expr_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x00030AE8 File Offset: 0x0002ECE8
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x00030B1C File Offset: 0x0002ED1C
		public unsafe Expr field_Private_Expr_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprList.NativeFieldInfoPtr_field_Private_Expr_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expr>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExprList.NativeFieldInfoPtr_field_Private_Expr_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expr_1;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expr_Expr_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalElement_Public_get_Expr_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalElement_Public_set_Void_Expr_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionalNextListNode_Public_get_Expr_0;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr_set_OptionalNextListNode_Public_set_Void_Expr_0;
	}
}
