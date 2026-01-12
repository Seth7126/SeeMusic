using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000057 RID: 87
	public class GooglePlayStoreRetrieveProductsService : Object
	{
		// Token: 0x06000368 RID: 872 RVA: 0x000112B0 File Offset: 0x0000F4B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064369, XrefRangeEnd = 1064374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePlayStoreRetrieveProductsService(IGooglePlayStoreService googlePlayStoreService, IGoogleFetchPurchases googleFetchPurchases, IGooglePlayConfigurationInternal googlePlayConfigurationInternal, IGooglePlayStoreExtensions googlePlayStoreExtensions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleFetchPurchases);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePlayConfigurationInternal);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreExtensions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGoogleFetchPurchases_IGooglePlayConfigurationInternal_IGooglePlayStoreExtensions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0001135C File Offset: 0x0000F55C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600036A RID: 874 RVA: 0x000113B8 File Offset: 0x0000F5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064374, XrefRangeEnd = 1064392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, bool wantPurchases = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wantPurchases;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00011424 File Offset: 0x0000F624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064392, XrefRangeEnd = 1064409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnProductsRetrievedWithPurchaseFetch(List<ProductDescription> retrievedProducts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retrievedProducts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_OnProductsRetrievedWithPurchaseFetch_Private_Void_List_1_ProductDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00011480 File Offset: 0x0000F680
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064409, XrefRangeEnd = 1064412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnProductsRetrieved(List<ProductDescription> retrievedProducts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retrievedProducts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_OnProductsRetrieved_Private_Void_List_1_ProductDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000114DC File Offset: 0x0000F6DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064412, XrefRangeEnd = 1064424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRetrieveProductsFailed(GoogleRetrieveProductsFailureReason reason, GoogleBillingResponseCode responseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref reason;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref responseCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_OnRetrieveProductsFailed_Private_Void_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00011544 File Offset: 0x0000F744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064424, XrefRangeEnd = 1064428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResumeConnection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_ResumeConnection_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00011588 File Offset: 0x0000F788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064480, RefRangeEnd = 1064481, XrefRangeStart = 1064428, XrefRangeEnd = 1064480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ProductDescription> MakePurchasesIntoProducts(List<ProductDescription> retrievedProducts, IEnumerable<Product> purchaseProducts)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(retrievedProducts);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchaseProducts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_MakePurchasesIntoProducts_Private_List_1_ProductDescription_List_1_ProductDescription_IEnumerable_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr3) : null;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00011610 File Offset: 0x0000F810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064493, RefRangeEnd = 1064494, XrefRangeStart = 1064481, XrefRangeEnd = 1064493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPurchasedProductDeferred(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_IsPurchasedProductDeferred_Private_Boolean_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00011678 File Offset: 0x0000F878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064494, XrefRangeEnd = 1064501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Product CreateNewProductUnifiedReceipt(Product product)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_CreateNewProductUnifiedReceipt_Private_Static_Product_Product_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Product>(intPtr3) : null;
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000116D8 File Offset: 0x0000F8D8
		[CallerCount(0)]
		public unsafe virtual bool HasInitiallyRetrievedProducts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_HasInitiallyRetrievedProducts_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00011728 File Offset: 0x0000F928
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePlayStoreRetrieveProductsService()
		{
			Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePlayStoreRetrieveProductsService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr);
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayStoreService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_GooglePlayStoreService");
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GoogleFetchPurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_GoogleFetchPurchases");
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_StoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_StoreCallback");
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayConfigurationInternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_GooglePlayConfigurationInternal");
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayStoreExtensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_GooglePlayStoreExtensions");
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_HasInitiallyRetrievedProducts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_HasInitiallyRetrievedProducts");
			GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_RetrieveProductsFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "m_RetrieveProductsFailed");
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGoogleFetchPurchases_IGooglePlayConfigurationInternal_IGooglePlayStoreExtensions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663601);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663602);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663603);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_OnProductsRetrievedWithPurchaseFetch_Private_Void_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663604);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_OnProductsRetrieved_Private_Void_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663605);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_OnRetrieveProductsFailed_Private_Void_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663606);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_ResumeConnection_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663607);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_MakePurchasesIntoProducts_Private_List_1_ProductDescription_List_1_ProductDescription_IEnumerable_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663608);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_IsPurchasedProductDeferred_Private_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663609);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_CreateNewProductUnifiedReceipt_Private_Static_Product_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663610);
			GooglePlayStoreRetrieveProductsService.NativeMethodInfoPtr_HasInitiallyRetrievedProducts_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, 100663611);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePlayStoreRetrieveProductsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000118C0 File Offset: 0x0000FAC0
		// (set) Token: 0x06000376 RID: 886 RVA: 0x000118F4 File Offset: 0x0000FAF4
		public unsafe IGooglePlayStoreService m_GooglePlayStoreService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayStoreService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayStoreService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0001191C File Offset: 0x0000FB1C
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00011950 File Offset: 0x0000FB50
		public unsafe IGoogleFetchPurchases m_GoogleFetchPurchases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GoogleFetchPurchases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleFetchPurchases>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GoogleFetchPurchases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00011978 File Offset: 0x0000FB78
		// (set) Token: 0x0600037A RID: 890 RVA: 0x000119AC File Offset: 0x0000FBAC
		public unsafe IStoreCallback m_StoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_StoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_StoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600037B RID: 891 RVA: 0x000119D4 File Offset: 0x0000FBD4
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00011A08 File Offset: 0x0000FC08
		public unsafe IGooglePlayConfigurationInternal m_GooglePlayConfigurationInternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayConfigurationInternal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayConfigurationInternal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayConfigurationInternal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00011A30 File Offset: 0x0000FC30
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00011A64 File Offset: 0x0000FC64
		public unsafe IGooglePlayStoreExtensions m_GooglePlayStoreExtensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayStoreExtensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreExtensions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_GooglePlayStoreExtensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00011A8C File Offset: 0x0000FC8C
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00011AB4 File Offset: 0x0000FCB4
		public unsafe bool m_HasInitiallyRetrievedProducts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_HasInitiallyRetrievedProducts);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_HasInitiallyRetrievedProducts)) = value;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00011AD8 File Offset: 0x0000FCD8
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00011B00 File Offset: 0x0000FD00
		public unsafe bool m_RetrieveProductsFailed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_RetrieveProductsFailed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.NativeFieldInfoPtr_m_RetrieveProductsFailed)) = value;
			}
		}

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreService;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleFetchPurchases;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreCallback;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayConfigurationInternal;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreExtensions;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInitiallyRetrievedProducts;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr_m_RetrieveProductsFailed;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGoogleFetchPurchases_IGooglePlayConfigurationInternal_IGooglePlayStoreExtensions_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Boolean_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrievedWithPurchaseFetch_Private_Void_List_1_ProductDescription_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrieved_Private_Void_List_1_ProductDescription_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_OnRetrieveProductsFailed_Private_Void_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_ResumeConnection_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_MakePurchasesIntoProducts_Private_List_1_ProductDescription_List_1_ProductDescription_IEnumerable_1_Product_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_IsPurchasedProductDeferred_Private_Boolean_Product_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_CreateNewProductUnifiedReceipt_Private_Static_Product_Product_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_HasInitiallyRetrievedProducts_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x02000058 RID: 88
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreRetrieveProductsService/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique : Object
		{
			// Token: 0x06000383 RID: 899 RVA: 0x00011B24 File Offset: 0x0000FD24
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000384 RID: 900 RVA: 0x00011B70 File Offset: 0x0000FD70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064363, XrefRangeEnd = 1064367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnProductsRetrievedWithPurchaseFetch_b__0(List<Product> purchaseProducts)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchaseProducts);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeMethodInfoPtr__OnProductsRetrievedWithPurchaseFetch_b__0_Internal_Void_List_1_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000385 RID: 901 RVA: 0x00011BCC File Offset: 0x0000FDCC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique()
			{
				Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr);
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeFieldInfoPtr_field_Public_GooglePlayStoreRetrieveProductsService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr, "<>4__this");
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeFieldInfoPtr_retrievedProducts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr, "retrievedProducts");
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr, 100663612);
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeMethodInfoPtr__OnProductsRetrievedWithPurchaseFetch_b__0_Internal_Void_List_1_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique>.NativeClassPtr, 100663613);
			}

			// Token: 0x06000386 RID: 902 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x06000387 RID: 903 RVA: 0x00011C48 File Offset: 0x0000FE48
			// (set) Token: 0x06000388 RID: 904 RVA: 0x00011C7C File Offset: 0x0000FE7C
			public unsafe GooglePlayStoreRetrieveProductsService field_Public_GooglePlayStoreRetrieveProductsService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeFieldInfoPtr_field_Public_GooglePlayStoreRetrieveProductsService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePlayStoreRetrieveProductsService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeFieldInfoPtr_field_Public_GooglePlayStoreRetrieveProductsService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000389 RID: 905 RVA: 0x00011CA4 File Offset: 0x0000FEA4
			// (set) Token: 0x0600038A RID: 906 RVA: 0x00011CD8 File Offset: 0x0000FED8
			public unsafe List<ProductDescription> retrievedProducts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeFieldInfoPtr_retrievedProducts);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedGoLi1PrreUnique.NativeFieldInfoPtr_retrievedProducts), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000212 RID: 530
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePlayStoreRetrieveProductsService_0;

			// Token: 0x04000213 RID: 531
			private static readonly IntPtr NativeFieldInfoPtr_retrievedProducts;

			// Token: 0x04000214 RID: 532
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000215 RID: 533
			private static readonly IntPtr NativeMethodInfoPtr__OnProductsRetrievedWithPurchaseFetch_b__0_Internal_Void_List_1_Product_0;
		}

		// Token: 0x02000059 RID: 89
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreRetrieveProductsService/<>c__DisplayClass14_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrpuUnique : Object
		{
			// Token: 0x0600038B RID: 907 RVA: 0x00011D00 File Offset: 0x0000FF00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrpuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600038C RID: 908 RVA: 0x00011D4C File Offset: 0x0000FF4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064367, XrefRangeEnd = 1064369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MakePurchasesIntoProducts_b__0(ProductDescription product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeMethodInfoPtr__MakePurchasesIntoProducts_b__0_Internal_Boolean_ProductDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600038D RID: 909 RVA: 0x00011DB4 File Offset: 0x0000FFB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrpuUnique()
			{
				Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService>.NativeClassPtr, "<>c__DisplayClass14_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique>.NativeClassPtr);
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeFieldInfoPtr_purchaseProduct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique>.NativeClassPtr, "purchaseProduct");
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique>.NativeClassPtr, 100663614);
				GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeMethodInfoPtr__MakePurchasesIntoProducts_b__0_Internal_Boolean_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique>.NativeClassPtr, 100663615);
			}

			// Token: 0x0600038E RID: 910 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedPrpuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x0600038F RID: 911 RVA: 0x00011E1C File Offset: 0x0001001C
			// (set) Token: 0x06000390 RID: 912 RVA: 0x00011E50 File Offset: 0x00010050
			public unsafe Product purchaseProduct
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeFieldInfoPtr_purchaseProduct);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreRetrieveProductsService.ObjectCompilerGeneratedNPrivateSealedPrpuUnique.NativeFieldInfoPtr_purchaseProduct), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000216 RID: 534
			private static readonly IntPtr NativeFieldInfoPtr_purchaseProduct;

			// Token: 0x04000217 RID: 535
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000218 RID: 536
			private static readonly IntPtr NativeMethodInfoPtr__MakePurchasesIntoProducts_b__0_Internal_Boolean_ProductDescription_0;
		}
	}
}
