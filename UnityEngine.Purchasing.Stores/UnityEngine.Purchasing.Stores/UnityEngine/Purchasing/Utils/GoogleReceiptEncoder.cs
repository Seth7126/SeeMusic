using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing.Utils
{
	// Token: 0x020000EA RID: 234
	public static class GoogleReceiptEncoder : Object
	{
		// Token: 0x06000881 RID: 2177 RVA: 0x00027E20 File Offset: 0x00026020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069805, XrefRangeEnd = 1069826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncodeReceipt(string purchaseOriginalJson, string purchaseSignature, List<string> skuDetailsJson)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(purchaseOriginalJson);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseSignature);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetailsJson);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleReceiptEncoder.NativeMethodInfoPtr_EncodeReceipt_Internal_Static_String_String_String_List_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00027EA3 File Offset: 0x000260A3
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleReceiptEncoder()
		{
			Il2CppClassPointerStore<GoogleReceiptEncoder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Utils", "GoogleReceiptEncoder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleReceiptEncoder>.NativeClassPtr);
			GoogleReceiptEncoder.NativeMethodInfoPtr_EncodeReceipt_Internal_Static_String_String_String_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleReceiptEncoder>.NativeClassPtr, 100664121);
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleReceiptEncoder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400057A RID: 1402
		private static readonly IntPtr NativeMethodInfoPtr_EncodeReceipt_Internal_Static_String_String_String_List_1_String_0;
	}
}
