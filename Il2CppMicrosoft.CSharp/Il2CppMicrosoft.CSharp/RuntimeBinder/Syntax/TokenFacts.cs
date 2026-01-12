using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMicrosoft.CSharp.RuntimeBinder.Syntax
{
	// Token: 0x02000033 RID: 51
	public static class TokenFacts : Object
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0000EE64 File Offset: 0x0000D064
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 964324, RefRangeEnd = 964327, XrefRangeStart = 964268, XrefRangeEnd = 964324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetText(TokenKind kind)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TokenFacts.NativeMethodInfoPtr_GetText_Internal_Static_String_TokenKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000EEB2 File Offset: 0x0000D0B2
		// Note: this type is marked as 'beforefieldinit'.
		static TokenFacts()
		{
			Il2CppClassPointerStore<TokenFacts>.NativeClassPtr = IL2CPP.GetIl2CppClass("Microsoft.CSharp.dll", "Microsoft.CSharp.RuntimeBinder.Syntax", "TokenFacts");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TokenFacts>.NativeClassPtr);
			TokenFacts.NativeMethodInfoPtr_GetText_Internal_Static_String_TokenKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TokenFacts>.NativeClassPtr, 100663621);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000020F4 File Offset: 0x000002F4
		public TokenFacts(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_GetText_Internal_Static_String_TokenKind_0;
	}
}
