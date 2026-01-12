using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000035 RID: 53
	public static class UnifiedReceiptFormatter : Object
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0000A2AC File Offset: 0x000084AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1159157, RefRangeEnd = 1159165, XrefRangeStart = 1159148, XrefRangeEnd = 1159157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatUnifiedReceipt(string platformReceipt, string transactionId, string storeName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(platformReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(storeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnifiedReceiptFormatter.NativeMethodInfoPtr_FormatUnifiedReceipt_Internal_Static_String_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A32F File Offset: 0x0000852F
		// Note: this type is marked as 'beforefieldinit'.
		static UnifiedReceiptFormatter()
		{
			Il2CppClassPointerStore<UnifiedReceiptFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "UnifiedReceiptFormatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnifiedReceiptFormatter>.NativeClassPtr);
			UnifiedReceiptFormatter.NativeMethodInfoPtr_FormatUnifiedReceipt_Internal_Static_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnifiedReceiptFormatter>.NativeClassPtr, 100663489);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000027B0 File Offset: 0x000009B0
		public UnifiedReceiptFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_FormatUnifiedReceipt_Internal_Static_String_String_String_String_0;
	}
}
