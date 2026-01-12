using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000034 RID: 52
	public static class ProductPurchaseUpdater : Object
	{
		// Token: 0x060001AF RID: 431 RVA: 0x0000A1E0 File Offset: 0x000083E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159147, RefRangeEnd = 1159148, XrefRangeStart = 1159143, XrefRangeEnd = 1159147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateProductReceiptAndTransactionID(Product product, string receipt, string transactionId, string storeName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(storeName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductPurchaseUpdater.NativeMethodInfoPtr_UpdateProductReceiptAndTransactionID_Internal_Static_Void_Product_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A272 File Offset: 0x00008472
		// Note: this type is marked as 'beforefieldinit'.
		static ProductPurchaseUpdater()
		{
			Il2CppClassPointerStore<ProductPurchaseUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "ProductPurchaseUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductPurchaseUpdater>.NativeClassPtr);
			ProductPurchaseUpdater.NativeMethodInfoPtr_UpdateProductReceiptAndTransactionID_Internal_Static_Void_Product_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductPurchaseUpdater>.NativeClassPtr, 100663488);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000027B0 File Offset: 0x000009B0
		public ProductPurchaseUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_UpdateProductReceiptAndTransactionID_Internal_Static_Void_Product_String_String_String_0;
	}
}
