using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Concurrent;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000015 RID: 21
	public class GooglePlayStoreService : Object
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000044C8 File Offset: 0x000026C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062114, XrefRangeEnd = 1062140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePlayStoreService(IGoogleBillingClient billingClient, IQuerySkuDetailsService querySkuDetailsService, IGooglePurchaseService purchaseService, IGoogleFinishTransactionService finishTransactionService, IGoogleQueryPurchasesService queryPurchasesService, IBillingClientStateListener billingClientStateListener, IGooglePriceChangeService priceChangeService, IGoogleLastKnownProductService lastKnownProductService, ITelemetryDiagnostics telemetryDiagnostics, ILogger logger)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(querySkuDetailsService);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchaseService);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(finishTransactionService);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(queryPurchasesService);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(billingClientStateListener);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(priceChangeService);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lastKnownProductService);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_IGooglePurchaseService_IGoogleFinishTransactionService_IGoogleQueryPurchasesService_IBillingClientStateListener_IGooglePriceChangeService_IGoogleLastKnownProductService_ITelemetryDiagnostics_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004604 File Offset: 0x00002804
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1062162, RefRangeEnd = 1062163, XrefRangeStart = 1062140, XrefRangeEnd = 1062162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitConnectionWithGooglePlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_InitConnectionWithGooglePlay_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004648 File Offset: 0x00002848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062163, XrefRangeEnd = 1062167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartConnection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_StartConnection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000468C File Offset: 0x0000288C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062167, XrefRangeEnd = 1062173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResumeConnection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_ResumeConnection_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000046D0 File Offset: 0x000028D0
		[CallerCount(0)]
		public unsafe void OnConnected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_OnConnected_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004714 File Offset: 0x00002914
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062227, RefRangeEnd = 1062229, XrefRangeStart = 1062173, XrefRangeEnd = 1062227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DequeueQueryProducts(GoogleBillingResponseCode googleBillingResponseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref googleBillingResponseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePlayStoreService.NativeMethodInfoPtr_DequeueQueryProducts_Protected_Virtual_New_Void_GoogleBillingResponseCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004774 File Offset: 0x00002974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062229, XrefRangeEnd = 1062252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DequeueFetchPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePlayStoreService.NativeMethodInfoPtr_DequeueFetchPurchases_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000047C4 File Offset: 0x000029C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062252, XrefRangeEnd = 1062256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisconnected(GoogleBillingResponseCode googleBillingResponseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref googleBillingResponseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_OnDisconnected_Private_Void_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004818 File Offset: 0x00002A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062256, XrefRangeEnd = 1062260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttemptReconnection(GoogleBillingResponseCode googleBillingResponseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref googleBillingResponseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_AttemptReconnection_Private_Void_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000486C File Offset: 0x00002A6C
		[CallerCount(0)]
		public unsafe bool AreConnectionAttemptsExhausted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_AreConnectionAttemptsExhausted_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000048BC File Offset: 0x00002ABC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 620416, RefRangeEnd = 620417, XrefRangeStart = 620416, XrefRangeEnd = 620417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnReconnectionFailure(GoogleBillingResponseCode googleBillingResponseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref googleBillingResponseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_OnReconnectionFailure_Private_Void_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004910 File Offset: 0x00002B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062260, XrefRangeEnd = 1062275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onProductsReceived);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onRetrieveProductsFailed);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePlayStoreService.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000049A4 File Offset: 0x00002BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062275, XrefRangeEnd = 1062287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleRetrieveProductsNotConnected(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onProductsReceived);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onRetrieveProductsFailed);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_HandleRetrieveProductsNotConnected_Private_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004A30 File Offset: 0x00002C30
		[CallerCount(0)]
		public unsafe virtual void Purchase(ProductDefinition product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004A8C File Offset: 0x00002C8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062301, RefRangeEnd = 1062303, XrefRangeStart = 1062287, XrefRangeEnd = 1062301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Purchase(ProductDefinition product, Product oldProduct, Nullable<GooglePlayProrationMode> desiredProrationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldProduct);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(desiredProrationMode));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GooglePlayStoreService.NativeMethodInfoPtr_Purchase_Public_Virtual_New_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004B28 File Offset: 0x00002D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062303, XrefRangeEnd = 1062306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onTransactionFinished);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004BB4 File Offset: 0x00002DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062306, XrefRangeEnd = 1062313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FetchPurchases(Action<List<IGooglePurchase>> onQueryPurchaseSucceed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onQueryPurchaseSucceed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_Action_1_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004C10 File Offset: 0x00002E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062313, XrefRangeEnd = 1062324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task TryFetchPurchases(Action<List<IGooglePurchase>> onQueryPurchaseSucceed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onQueryPurchaseSucceed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService.NativeMethodInfoPtr_TryFetchPurchases_Private_Task_Action_1_List_1_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004C80 File Offset: 0x00002E80
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePlayStoreService()
		{
			Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePlayStoreService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr);
			GooglePlayStoreService.NativeFieldInfoPtr_m_CurrentConnectionAttempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_CurrentConnectionAttempts");
			GooglePlayStoreService.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_BillingClient");
			GooglePlayStoreService.NativeFieldInfoPtr_m_BillingClientStateListener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_BillingClientStateListener");
			GooglePlayStoreService.NativeFieldInfoPtr_m_QuerySkuDetailsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_QuerySkuDetailsService");
			GooglePlayStoreService.NativeFieldInfoPtr_m_ProductsToQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_ProductsToQuery");
			GooglePlayStoreService.NativeFieldInfoPtr_m_OnPurchaseSucceededQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_OnPurchaseSucceededQueue");
			GooglePlayStoreService.NativeFieldInfoPtr_m_GooglePurchaseService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_GooglePurchaseService");
			GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleFinishTransactionService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_GoogleFinishTransactionService");
			GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleQueryPurchasesService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_GoogleQueryPurchasesService");
			GooglePlayStoreService.NativeFieldInfoPtr_m_GooglePriceChangeService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_GooglePriceChangeService");
			GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleLastKnownProductService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_GoogleLastKnownProductService");
			GooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_TelemetryDiagnostics");
			GooglePlayStoreService.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "m_Logger");
			GooglePlayStoreService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_IGooglePurchaseService_IGoogleFinishTransactionService_IGoogleQueryPurchasesService_IBillingClientStateListener_IGooglePriceChangeService_IGoogleLastKnownProductService_ITelemetryDiagnostics_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663345);
			GooglePlayStoreService.NativeMethodInfoPtr_InitConnectionWithGooglePlay_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663346);
			GooglePlayStoreService.NativeMethodInfoPtr_StartConnection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663347);
			GooglePlayStoreService.NativeMethodInfoPtr_ResumeConnection_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663348);
			GooglePlayStoreService.NativeMethodInfoPtr_OnConnected_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663349);
			GooglePlayStoreService.NativeMethodInfoPtr_DequeueQueryProducts_Protected_Virtual_New_Void_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663350);
			GooglePlayStoreService.NativeMethodInfoPtr_DequeueFetchPurchases_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663351);
			GooglePlayStoreService.NativeMethodInfoPtr_OnDisconnected_Private_Void_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663352);
			GooglePlayStoreService.NativeMethodInfoPtr_AttemptReconnection_Private_Void_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663353);
			GooglePlayStoreService.NativeMethodInfoPtr_AreConnectionAttemptsExhausted_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663354);
			GooglePlayStoreService.NativeMethodInfoPtr_OnReconnectionFailure_Private_Void_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663355);
			GooglePlayStoreService.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663356);
			GooglePlayStoreService.NativeMethodInfoPtr_HandleRetrieveProductsNotConnected_Private_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663357);
			GooglePlayStoreService.NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663358);
			GooglePlayStoreService.NativeMethodInfoPtr_Purchase_Public_Virtual_New_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663359);
			GooglePlayStoreService.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663360);
			GooglePlayStoreService.NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_Action_1_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663361);
			GooglePlayStoreService.NativeMethodInfoPtr_TryFetchPurchases_Private_Task_Action_1_List_1_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, 100663362);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePlayStoreService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00004F1C File Offset: 0x0000311C
		// (set) Token: 0x060000A5 RID: 165 RVA: 0x00004F44 File Offset: 0x00003144
		public unsafe int m_CurrentConnectionAttempts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_CurrentConnectionAttempts);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_CurrentConnectionAttempts)) = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00004F68 File Offset: 0x00003168
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x00004F9C File Offset: 0x0000319C
		public unsafe IGoogleBillingClient m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00004FC4 File Offset: 0x000031C4
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x00004FF8 File Offset: 0x000031F8
		public unsafe IBillingClientStateListener m_BillingClientStateListener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_BillingClientStateListener);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IBillingClientStateListener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_BillingClientStateListener), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00005020 File Offset: 0x00003220
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00005054 File Offset: 0x00003254
		public unsafe IQuerySkuDetailsService m_QuerySkuDetailsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_QuerySkuDetailsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IQuerySkuDetailsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_QuerySkuDetailsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0000507C File Offset: 0x0000327C
		// (set) Token: 0x060000AD RID: 173 RVA: 0x000050B0 File Offset: 0x000032B0
		public unsafe ConcurrentQueue<ProductDescriptionQuery> m_ProductsToQuery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_ProductsToQuery);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<ProductDescriptionQuery>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_ProductsToQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000050D8 File Offset: 0x000032D8
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000510C File Offset: 0x0000330C
		public unsafe ConcurrentQueue<Action<List<IGooglePurchase>>> m_OnPurchaseSucceededQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_OnPurchaseSucceededQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentQueue<Action<List<IGooglePurchase>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_OnPurchaseSucceededQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00005134 File Offset: 0x00003334
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005168 File Offset: 0x00003368
		public unsafe IGooglePurchaseService m_GooglePurchaseService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GooglePurchaseService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchaseService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GooglePurchaseService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00005190 File Offset: 0x00003390
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000051C4 File Offset: 0x000033C4
		public unsafe IGoogleFinishTransactionService m_GoogleFinishTransactionService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleFinishTransactionService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleFinishTransactionService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleFinishTransactionService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000051EC File Offset: 0x000033EC
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00005220 File Offset: 0x00003420
		public unsafe IGoogleQueryPurchasesService m_GoogleQueryPurchasesService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleQueryPurchasesService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleQueryPurchasesService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleQueryPurchasesService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005248 File Offset: 0x00003448
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x0000527C File Offset: 0x0000347C
		public unsafe IGooglePriceChangeService m_GooglePriceChangeService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GooglePriceChangeService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePriceChangeService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GooglePriceChangeService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000052A4 File Offset: 0x000034A4
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000052D8 File Offset: 0x000034D8
		public unsafe IGoogleLastKnownProductService m_GoogleLastKnownProductService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleLastKnownProductService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleLastKnownProductService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_GoogleLastKnownProductService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00005300 File Offset: 0x00003500
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00005334 File Offset: 0x00003534
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000535C File Offset: 0x0000355C
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00005390 File Offset: 0x00003590
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentConnectionAttempts;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClientStateListener;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeFieldInfoPtr_m_QuerySkuDetailsService;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_m_ProductsToQuery;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_m_OnPurchaseSucceededQueue;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePurchaseService;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleFinishTransactionService;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleQueryPurchasesService;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePriceChangeService;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleLastKnownProductService;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_IGooglePurchaseService_IGoogleFinishTransactionService_IGoogleQueryPurchasesService_IBillingClientStateListener_IGooglePriceChangeService_IGoogleLastKnownProductService_ITelemetryDiagnostics_ILogger_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_InitConnectionWithGooglePlay_Internal_Void_0;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr_StartConnection_Private_Void_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_ResumeConnection_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_OnConnected_Private_Void_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_DequeueQueryProducts_Protected_Virtual_New_Void_GoogleBillingResponseCode_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_DequeueFetchPurchases_Protected_Virtual_New_Void_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_OnDisconnected_Private_Void_GoogleBillingResponseCode_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_AttemptReconnection_Private_Void_GoogleBillingResponseCode_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_AreConnectionAttemptsExhausted_Private_Boolean_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_OnReconnectionFailure_Private_Void_GoogleBillingResponseCode_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_HandleRetrieveProductsNotConnected_Private_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_ProductDefinition_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_New_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_FetchPurchases_Public_Virtual_Final_New_Void_Action_1_List_1_IGooglePurchase_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_TryFetchPurchases_Private_Task_Action_1_List_1_IGooglePurchase_0;

		// Token: 0x02000016 RID: 22
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreService/<FetchPurchases>d__31")]
		public sealed class _FetchPurchases_d__31 : ValueType
		{
			// Token: 0x060000BE RID: 190 RVA: 0x000053B8 File Offset: 0x000035B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062050, XrefRangeEnd = 1062075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService._FetchPurchases_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00005400 File Offset: 0x00003600
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService._FetchPurchases_d__31.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x00005460 File Offset: 0x00003660
			// Note: this type is marked as 'beforefieldinit'.
			static _FetchPurchases_d__31()
			{
				Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "<FetchPurchases>d__31");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr);
				GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, "<>1__state");
				GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, "<>t__builder");
				GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, "<>4__this");
				GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_onQueryPurchaseSucceed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, "onQueryPurchaseSucceed");
				GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, "<>u__1");
				GooglePlayStoreService._FetchPurchases_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, 100663363);
				GooglePlayStoreService._FetchPurchases_d__31.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr, 100663364);
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x000036AF File Offset: 0x000018AF
			public _FetchPurchases_d__31(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x00005517 File Offset: 0x00003717
			public _FetchPurchases_d__31()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreService._FetchPurchases_d__31>.NativeClassPtr))
			{
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x0000552C File Offset: 0x0000372C
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005554 File Offset: 0x00003754
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005578 File Offset: 0x00003778
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x000055AA File Offset: 0x000037AA
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x060000C7 RID: 199 RVA: 0x000055E0 File Offset: 0x000037E0
			// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005614 File Offset: 0x00003814
			public unsafe GooglePlayStoreService field_Public_GooglePlayStoreService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePlayStoreService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x0000563C File Offset: 0x0000383C
			// (set) Token: 0x060000CA RID: 202 RVA: 0x00005670 File Offset: 0x00003870
			public unsafe Action<List<IGooglePurchase>> onQueryPurchaseSucceed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_onQueryPurchaseSucceed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr_onQueryPurchaseSucceed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x060000CB RID: 203 RVA: 0x00005698 File Offset: 0x00003898
			// (set) Token: 0x060000CC RID: 204 RVA: 0x000056CA File Offset: 0x000038CA
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._FetchPurchases_d__31.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0;

			// Token: 0x0400006E RID: 110
			private static readonly IntPtr NativeFieldInfoPtr_onQueryPurchaseSucceed;

			// Token: 0x0400006F RID: 111
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000017 RID: 23
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreService/<TryFetchPurchases>d__32")]
		public sealed class _TryFetchPurchases_d__32 : ValueType
		{
			// Token: 0x060000CD RID: 205 RVA: 0x00005700 File Offset: 0x00003900
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062075, XrefRangeEnd = 1062110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService._TryFetchPurchases_d__32.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000CE RID: 206 RVA: 0x00005748 File Offset: 0x00003948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062110, XrefRangeEnd = 1062114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreService._TryFetchPurchases_d__32.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000CF RID: 207 RVA: 0x000057A8 File Offset: 0x000039A8
			// Note: this type is marked as 'beforefieldinit'.
			static _TryFetchPurchases_d__32()
			{
				Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreService>.NativeClassPtr, "<TryFetchPurchases>d__32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr);
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, "<>1__state");
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, "<>t__builder");
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_onQueryPurchaseSucceed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, "onQueryPurchaseSucceed");
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, "<>4__this");
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, "<>u__1");
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, 100663365);
				GooglePlayStoreService._TryFetchPurchases_d__32.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr, 100663366);
			}

			// Token: 0x060000D0 RID: 208 RVA: 0x000036AF File Offset: 0x000018AF
			public _TryFetchPurchases_d__32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000D1 RID: 209 RVA: 0x0000585F File Offset: 0x00003A5F
			public _TryFetchPurchases_d__32()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreService._TryFetchPurchases_d__32>.NativeClassPtr))
			{
			}

			// Token: 0x17000032 RID: 50
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005874 File Offset: 0x00003A74
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x0000589C File Offset: 0x00003A9C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000033 RID: 51
			// (get) Token: 0x060000D4 RID: 212 RVA: 0x000058C0 File Offset: 0x00003AC0
			// (set) Token: 0x060000D5 RID: 213 RVA: 0x000058F2 File Offset: 0x00003AF2
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005928 File Offset: 0x00003B28
			// (set) Token: 0x060000D7 RID: 215 RVA: 0x0000595C File Offset: 0x00003B5C
			public unsafe Action<List<IGooglePurchase>> onQueryPurchaseSucceed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_onQueryPurchaseSucceed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_onQueryPurchaseSucceed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005984 File Offset: 0x00003B84
			// (set) Token: 0x060000D9 RID: 217 RVA: 0x000059B8 File Offset: 0x00003BB8
			public unsafe GooglePlayStoreService field_Public_GooglePlayStoreService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePlayStoreService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000DA RID: 218 RVA: 0x000059E0 File Offset: 0x00003BE0
			// (set) Token: 0x060000DB RID: 219 RVA: 0x00005A14 File Offset: 0x00003C14
			public unsafe TaskAwaiter<List<IGooglePurchase>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<List<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreService._TryFetchPurchases_d__32.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000072 RID: 114
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000073 RID: 115
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000074 RID: 116
			private static readonly IntPtr NativeFieldInfoPtr_onQueryPurchaseSucceed;

			// Token: 0x04000075 RID: 117
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePlayStoreService_0;

			// Token: 0x04000076 RID: 118
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000077 RID: 119
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000078 RID: 120
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
