using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Semantics
{
	// Token: 0x02000068 RID: 104
	public static class ExpressionKindExtensions : Object
	{
		// Token: 0x060004B5 RID: 1205 RVA: 0x0001F5C4 File Offset: 0x0001D7C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 970734, RefRangeEnd = 970738, XrefRangeStart = 970734, XrefRangeEnd = 970734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsRelational(this ExpressionKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionKindExtensions.NativeMethodInfoPtr_IsRelational_Public_Static_Boolean_ExpressionKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0001F618 File Offset: 0x0001D818
		[CallerCount(0)]
		public unsafe static bool IsUnaryOperator(this ExpressionKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionKindExtensions.NativeMethodInfoPtr_IsUnaryOperator_Public_Static_Boolean_ExpressionKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0001F66C File Offset: 0x0001D86C
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionKindExtensions()
		{
			Il2CppClassPointerStore<ExpressionKindExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Semantics", "ExpressionKindExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionKindExtensions>.NativeClassPtr);
			ExpressionKindExtensions.NativeMethodInfoPtr_IsRelational_Public_Static_Boolean_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionKindExtensions>.NativeClassPtr, 100663992);
			ExpressionKindExtensions.NativeMethodInfoPtr_IsUnaryOperator_Public_Static_Boolean_ExpressionKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionKindExtensions>.NativeClassPtr, 100663993);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000020F4 File Offset: 0x000002F4
		public ExpressionKindExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeMethodInfoPtr_IsRelational_Public_Static_Boolean_ExpressionKind_0;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeMethodInfoPtr_IsUnaryOperator_Public_Static_Boolean_ExpressionKind_0;
	}
}
