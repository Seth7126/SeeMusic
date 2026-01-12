using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200002A RID: 42
	public class PurchasingManager : Object
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007AE8 File Offset: 0x00005CE8
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00007B38 File Offset: 0x00005D38
		public unsafe virtual bool useTransactionLog
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_get_useTransactionLog_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_set_useTransactionLog_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00007B8C File Offset: 0x00005D8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158532, XrefRangeEnd = 1158546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PurchasingManager(TransactionLog tDb, ILogger logger, IStore store, string storeName, IUnityServicesInitializationChecker unityServicesInitializationChecker)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tDb);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(storeName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unityServicesInitializationChecker);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr__ctor_Internal_Void_TransactionLog_ILogger_IStore_String_IUnityServicesInitializationChecker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007C50 File Offset: 0x00005E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158546, XrefRangeEnd = 1158549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitiatePurchase(string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007CAC File Offset: 0x00005EAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158549, XrefRangeEnd = 1158559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitiatePurchase(Product product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_Product_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00007D20 File Offset: 0x00005F20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158582, RefRangeEnd = 1158583, XrefRangeStart = 1158559, XrefRangeEnd = 1158582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitiatePurchase(string purchasableId, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(purchasableId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00007D94 File Offset: 0x00005F94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158583, XrefRangeEnd = 1158593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ConfirmPendingPurchase(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_ConfirmPendingPurchase_Public_Virtual_Final_New_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00007DF0 File Offset: 0x00005FF0
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00007E48 File Offset: 0x00006048
		public unsafe virtual ProductCollection products
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_get_products_Public_Virtual_Final_New_get_ProductCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCollection>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_set_products_Private_set_Void_ProductCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00007EA4 File Offset: 0x000060A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158593, XrefRangeEnd = 1158615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseSucceeded(string id, string receipt, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00007F30 File Offset: 0x00006130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158615, XrefRangeEnd = 1158618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateProductReceiptAndTransactionID(Product product, string receipt, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_UpdateProductReceiptAndTransactionID_Private_Void_Product_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00007FBC File Offset: 0x000061BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158618, XrefRangeEnd = 1158637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAllPurchasesRetrieved(List<Product> purchasedProducts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchasedProducts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Virtual_Final_New_Void_List_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008018 File Offset: 0x00006218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158637, XrefRangeEnd = 1158640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnEntitlementRevoked(Product revokedProduct)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(revokedProduct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_OnEntitlementRevoked_Internal_Static_Void_Product_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008064 File Offset: 0x00006264
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158647, RefRangeEnd = 1158648, XrefRangeStart = 1158640, XrefRangeEnd = 1158647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandlePurchaseRetrieved(Product product, Product purchasedProduct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchasedProduct);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_HandlePurchaseRetrieved_Private_Void_Product_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000080D8 File Offset: 0x000062D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158648, XrefRangeEnd = 1158652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WasPurchaseAlreadyProcessed(string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_WasPurchaseAlreadyProcessed_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00008140 File Offset: 0x00006340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearProductReceipt(Product product)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_ClearProductReceipt_Private_Static_Void_Product_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000818C File Offset: 0x0000638C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158652, XrefRangeEnd = 1158655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSetupFailed(InitializationFailureReason reason, string message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reason;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000081F8 File Offset: 0x000063F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158655, XrefRangeEnd = 1158680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(PurchaseFailureDescription description)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(description);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00008254 File Offset: 0x00006454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158680, XrefRangeEnd = 1158730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnProductsRetrieved(List<ProductDescription> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Final_New_Void_List_1_ProductDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000082B0 File Offset: 0x000064B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158730, XrefRangeEnd = 1158731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string CreateUnifiedReceipt(string rawReceipt, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(rawReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_CreateUnifiedReceipt_Private_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000832C File Offset: 0x0000652C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158748, RefRangeEnd = 1158749, XrefRangeStart = 1158731, XrefRangeEnd = 1158748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPurchaseOnStart()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_ProcessPurchaseOnStart_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00008370 File Offset: 0x00006570
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1158759, RefRangeEnd = 1158762, XrefRangeStart = 1158749, XrefRangeEnd = 1158759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPurchaseIfNew(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_ProcessPurchaseIfNew_Private_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x000083CC File Offset: 0x000065CC
		[CallerCount(0)]
		public unsafe bool HasRecordedTransaction(string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_HasRecordedTransaction_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00008434 File Offset: 0x00006634
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158762, XrefRangeEnd = 1158766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckForInitialization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_CheckForInitialization_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00008478 File Offset: 0x00006678
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1158793, RefRangeEnd = 1158795, XrefRangeStart = 1158766, XrefRangeEnd = 1158793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAvailableProductsToPurchase(bool shouldLogUnavailableProducts = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shouldLogUnavailableProducts;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_HasAvailableProductsToPurchase_Private_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000084DC File Offset: 0x000066DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158846, RefRangeEnd = 1158847, XrefRangeStart = 1158795, XrefRangeEnd = 1158846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(IInternalStoreListener listener, HashSet<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(products);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.NativeMethodInfoPtr_Initialize_Public_Void_IInternalStoreListener_HashSet_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008550 File Offset: 0x00006750
		// Note: this type is marked as 'beforefieldinit'.
		static PurchasingManager()
		{
			Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "PurchasingManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr);
			PurchasingManager.NativeFieldInfoPtr_m_Store = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_Store");
			PurchasingManager.NativeFieldInfoPtr_m_Listener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_Listener");
			PurchasingManager.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_Logger");
			PurchasingManager.NativeFieldInfoPtr_m_TransactionLog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_TransactionLog");
			PurchasingManager.NativeFieldInfoPtr_m_StoreName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_StoreName");
			PurchasingManager.NativeFieldInfoPtr_m_UnityServicesInitializationChecker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_UnityServicesInitializationChecker");
			PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_AdditionalProductsCallback");
			PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsFailCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_AdditionalProductsFailCallback");
			PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsDetailedFailCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "m_AdditionalProductsDetailedFailCallback");
			PurchasingManager.NativeFieldInfoPtr_purchasesProcessedInSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "purchasesProcessedInSession");
			PurchasingManager.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "<useTransactionLog>k__BackingField");
			PurchasingManager.NativeFieldInfoPtr_field_Private_ProductCollection_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "<products>k__BackingField");
			PurchasingManager.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "initialized");
			PurchasingManager.NativeMethodInfoPtr_get_useTransactionLog_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663434);
			PurchasingManager.NativeMethodInfoPtr_set_useTransactionLog_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663435);
			PurchasingManager.NativeMethodInfoPtr__ctor_Internal_Void_TransactionLog_ILogger_IStore_String_IUnityServicesInitializationChecker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663436);
			PurchasingManager.NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663437);
			PurchasingManager.NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_Product_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663438);
			PurchasingManager.NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663439);
			PurchasingManager.NativeMethodInfoPtr_ConfirmPendingPurchase_Public_Virtual_Final_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663440);
			PurchasingManager.NativeMethodInfoPtr_get_products_Public_Virtual_Final_New_get_ProductCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663441);
			PurchasingManager.NativeMethodInfoPtr_set_products_Private_set_Void_ProductCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663442);
			PurchasingManager.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663443);
			PurchasingManager.NativeMethodInfoPtr_UpdateProductReceiptAndTransactionID_Private_Void_Product_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663444);
			PurchasingManager.NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Virtual_Final_New_Void_List_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663445);
			PurchasingManager.NativeMethodInfoPtr_OnEntitlementRevoked_Internal_Static_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663446);
			PurchasingManager.NativeMethodInfoPtr_HandlePurchaseRetrieved_Private_Void_Product_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663447);
			PurchasingManager.NativeMethodInfoPtr_WasPurchaseAlreadyProcessed_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663448);
			PurchasingManager.NativeMethodInfoPtr_ClearProductReceipt_Private_Static_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663449);
			PurchasingManager.NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663450);
			PurchasingManager.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663451);
			PurchasingManager.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Final_New_Void_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663452);
			PurchasingManager.NativeMethodInfoPtr_CreateUnifiedReceipt_Private_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663453);
			PurchasingManager.NativeMethodInfoPtr_ProcessPurchaseOnStart_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663454);
			PurchasingManager.NativeMethodInfoPtr_ProcessPurchaseIfNew_Private_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663455);
			PurchasingManager.NativeMethodInfoPtr_HasRecordedTransaction_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663456);
			PurchasingManager.NativeMethodInfoPtr_CheckForInitialization_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663457);
			PurchasingManager.NativeMethodInfoPtr_HasAvailableProductsToPurchase_Private_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663458);
			PurchasingManager.NativeMethodInfoPtr_Initialize_Public_Void_IInternalStoreListener_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, 100663459);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000027B0 File Offset: 0x000009B0
		public PurchasingManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600014A RID: 330 RVA: 0x0000888C File Offset: 0x00006A8C
		// (set) Token: 0x0600014B RID: 331 RVA: 0x000088C0 File Offset: 0x00006AC0
		public unsafe IStore m_Store
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_Store);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_Store), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000088E8 File Offset: 0x00006AE8
		// (set) Token: 0x0600014D RID: 333 RVA: 0x0000891C File Offset: 0x00006B1C
		public unsafe IInternalStoreListener m_Listener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_Listener);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInternalStoreListener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_Listener), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00008944 File Offset: 0x00006B44
		// (set) Token: 0x0600014F RID: 335 RVA: 0x00008978 File Offset: 0x00006B78
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000089A0 File Offset: 0x00006BA0
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000089D4 File Offset: 0x00006BD4
		public unsafe TransactionLog m_TransactionLog
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_TransactionLog);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TransactionLog>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_TransactionLog), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000089FC File Offset: 0x00006BFC
		// (set) Token: 0x06000153 RID: 339 RVA: 0x00008A25 File Offset: 0x00006C25
		public unsafe string m_StoreName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_StoreName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_StoreName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00008A4C File Offset: 0x00006C4C
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00008A80 File Offset: 0x00006C80
		public unsafe IUnityServicesInitializationChecker m_UnityServicesInitializationChecker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_UnityServicesInitializationChecker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUnityServicesInitializationChecker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_UnityServicesInitializationChecker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00008AA8 File Offset: 0x00006CA8
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00008ADC File Offset: 0x00006CDC
		public unsafe Action m_AdditionalProductsCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00008B04 File Offset: 0x00006D04
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00008B38 File Offset: 0x00006D38
		public unsafe Action<InitializationFailureReason> m_AdditionalProductsFailCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsFailCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InitializationFailureReason>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsFailCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00008B60 File Offset: 0x00006D60
		// (set) Token: 0x0600015B RID: 347 RVA: 0x00008B94 File Offset: 0x00006D94
		public unsafe Action<InitializationFailureReason, string> m_AdditionalProductsDetailedFailCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsDetailedFailCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<InitializationFailureReason, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_m_AdditionalProductsDetailedFailCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00008BBC File Offset: 0x00006DBC
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00008BF0 File Offset: 0x00006DF0
		public unsafe HashSet<string> purchasesProcessedInSession
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_purchasesProcessedInSession);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_purchasesProcessedInSession), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00008C18 File Offset: 0x00006E18
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00008C40 File Offset: 0x00006E40
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00008C64 File Offset: 0x00006E64
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00008C98 File Offset: 0x00006E98
		public unsafe ProductCollection field_Private_ProductCollection_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_field_Private_ProductCollection_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_field_Private_ProductCollection_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00008CC0 File Offset: 0x00006EC0
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00008CE8 File Offset: 0x00006EE8
		public unsafe bool initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.NativeFieldInfoPtr_initialized)) = value;
			}
		}

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_m_Store;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_m_Listener;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_m_TransactionLog;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreName;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_m_UnityServicesInitializationChecker;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalProductsCallback;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalProductsFailCallback;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalProductsDetailedFailCallback;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_purchasesProcessedInSession;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProductCollection_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_get_useTransactionLog_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_set_useTransactionLog_Public_Virtual_Final_New_set_Void_Boolean_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TransactionLog_ILogger_IStore_String_IUnityServicesInitializationChecker_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_Product_String_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_InitiatePurchase_Public_Virtual_Final_New_Void_String_String_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_ConfirmPendingPurchase_Public_Virtual_Final_New_Void_Product_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_get_products_Public_Virtual_Final_New_get_ProductCollection_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_set_products_Private_set_Void_ProductCollection_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_String_String_String_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_UpdateProductReceiptAndTransactionID_Private_Void_Product_String_String_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_OnAllPurchasesRetrieved_Public_Virtual_Final_New_Void_List_1_Product_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_OnEntitlementRevoked_Internal_Static_Void_Product_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_HandlePurchaseRetrieved_Private_Void_Product_Product_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_WasPurchaseAlreadyProcessed_Private_Boolean_String_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_ClearProductReceipt_Private_Static_Void_Product_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_OnSetupFailed_Public_Virtual_Final_New_Void_InitializationFailureReason_String_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Final_New_Void_List_1_ProductDescription_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_CreateUnifiedReceipt_Private_String_String_String_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchaseOnStart_Private_Void_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPurchaseIfNew_Private_Void_Product_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_HasRecordedTransaction_Private_Boolean_String_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_CheckForInitialization_Private_Void_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableProductsToPurchase_Private_Boolean_Boolean_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_IInternalStoreListener_HashSet_1_ProductDefinition_0;

		// Token: 0x0200002B RID: 43
		[ObfuscatedName("UnityEngine.Purchasing.PurchasingManager/<>c__DisplayClass26_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrprUnique : Object
		{
			// Token: 0x06000164 RID: 356 RVA: 0x00008D0C File Offset: 0x00006F0C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000165 RID: 357 RVA: 0x00008D58 File Offset: 0x00006F58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158519, XrefRangeEnd = 1158521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _OnAllPurchasesRetrieved_b__0(Product firstPurchasedProduct)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstPurchasedProduct);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__OnAllPurchasesRetrieved_b__0_Internal_Boolean_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000166 RID: 358 RVA: 0x00008DC0 File Offset: 0x00006FC0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrprUnique()
			{
				Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "<>c__DisplayClass26_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr);
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr, "product");
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr, 100663460);
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeMethodInfoPtr__OnAllPurchasesRetrieved_b__0_Internal_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique>.NativeClassPtr, 100663461);
			}

			// Token: 0x06000167 RID: 359 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedPrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000168 RID: 360 RVA: 0x00008E28 File Offset: 0x00007028
			// (set) Token: 0x06000169 RID: 361 RVA: 0x00008E5C File Offset: 0x0000705C
			public unsafe Product product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedPrprUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeMethodInfoPtr__OnAllPurchasesRetrieved_b__0_Internal_Boolean_Product_0;
		}

		// Token: 0x0200002C RID: 44
		[ObfuscatedName("UnityEngine.Purchasing.PurchasingManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique : Object
		{
			// Token: 0x0600016A RID: 362 RVA: 0x00008E84 File Offset: 0x00007084
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600016B RID: 363 RVA: 0x00008ED0 File Offset: 0x000070D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158521, XrefRangeEnd = 1158532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Product _Initialize_b__44_0(ProductDefinition x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeMethodInfoPtr__Initialize_b__44_0_Internal_Product_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
				}
			}

			// Token: 0x0600016C RID: 364 RVA: 0x00008F40 File Offset: 0x00007140
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique()
			{
				Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PurchasingManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr);
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr, "<>9");
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeFieldInfoPtr___9__44_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr, "<>9__44_0");
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr, 100663463);
				PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeMethodInfoPtr__Initialize_b__44_0_Internal_Product_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>.NativeClassPtr, 100663464);
			}

			// Token: 0x0600016D RID: 365 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x0600016E RID: 366 RVA: 0x00008FBC File Offset: 0x000071BC
			// (set) Token: 0x0600016F RID: 367 RVA: 0x00008FE7 File Offset: 0x000071E7
			public unsafe static PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x06000170 RID: 368 RVA: 0x00008FFC File Offset: 0x000071FC
			// (set) Token: 0x06000171 RID: 369 RVA: 0x00009027 File Offset: 0x00007227
			public unsafe static Func<ProductDefinition, Product> __9__44_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeFieldInfoPtr___9__44_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, Product>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PurchasingManager.ObjectCompilerGeneratedNPrivateSealedObFu2PrPrUnique.NativeFieldInfoPtr___9__44_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeFieldInfoPtr___9__44_0;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeMethodInfoPtr__Initialize_b__44_0_Internal_Product_ProductDefinition_0;
		}
	}
}
