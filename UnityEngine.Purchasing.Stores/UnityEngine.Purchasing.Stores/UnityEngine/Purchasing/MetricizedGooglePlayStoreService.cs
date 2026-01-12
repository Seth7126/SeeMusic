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
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200002A RID: 42
	public class MetricizedGooglePlayStoreService : GooglePlayStoreService
	{
		// Token: 0x06000198 RID: 408 RVA: 0x00009014 File Offset: 0x00007214
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063136, RefRangeEnd = 1063137, XrefRangeStart = 1063108, XrefRangeEnd = 1063136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetricizedGooglePlayStoreService(IGoogleBillingClient billingClient, IQuerySkuDetailsService querySkuDetailsService, IGooglePurchaseService purchaseService, IGoogleFinishTransactionService finishTransactionService, IGoogleQueryPurchasesService queryPurchasesService, IBillingClientStateListener billingClientStateListener, IGooglePriceChangeService priceChangeService, IGoogleLastKnownProductService lastKnownProductService, ITelemetryDiagnostics telemetryDiagnostics, ITelemetryMetricsService telemetryMetricsService, ILogger logger)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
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
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsService);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_IGooglePurchaseService_IGoogleFinishTransactionService_IGoogleQueryPurchasesService_IBillingClientStateListener_IGooglePriceChangeService_IGoogleLastKnownProductService_ITelemetryDiagnostics_ITelemetryMetricsService_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000916C File Offset: 0x0000736C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063137, XrefRangeEnd = 1063155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DequeueQueryProducts(GoogleBillingResponseCode googleBillingResponseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref googleBillingResponseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedGooglePlayStoreService.NativeMethodInfoPtr_DequeueQueryProducts_Protected_Virtual_Void_GoogleBillingResponseCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000091CC File Offset: 0x000073CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063155, XrefRangeEnd = 1063168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void DequeueFetchPurchases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedGooglePlayStoreService.NativeMethodInfoPtr_DequeueFetchPurchases_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000921C File Offset: 0x0000741C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063168, XrefRangeEnd = 1063189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedGooglePlayStoreService.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000092B0 File Offset: 0x000074B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063189, XrefRangeEnd = 1063209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Purchase(ProductDefinition product, Product oldProduct, Nullable<GooglePlayProrationMode> desiredProrationMode)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedGooglePlayStoreService.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000934C File Offset: 0x0000754C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063209, XrefRangeEnd = 1063210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__0(GoogleBillingResponseCode googleBillingResponseCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref googleBillingResponseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.NativeMethodInfoPtr___n__0_Private_Void_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000093A0 File Offset: 0x000075A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__1(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onProductsReceived, Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.NativeMethodInfoPtr___n__1_Private_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000942C File Offset: 0x0000762C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063210, XrefRangeEnd = 1063211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__2(ProductDefinition product, Product oldProduct, Nullable<GooglePlayProrationMode> desiredProrationMode)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.NativeMethodInfoPtr___n__2_Private_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000094BC File Offset: 0x000076BC
		// Note: this type is marked as 'beforefieldinit'.
		static MetricizedGooglePlayStoreService()
		{
			Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "MetricizedGooglePlayStoreService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr);
			MetricizedGooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryMetricsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, "m_TelemetryMetricsService");
			MetricizedGooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, "m_TelemetryDiagnostics");
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_IGooglePurchaseService_IGoogleFinishTransactionService_IGoogleQueryPurchasesService_IBillingClientStateListener_IGooglePriceChangeService_IGoogleLastKnownProductService_ITelemetryDiagnostics_ITelemetryMetricsService_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663434);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr_DequeueQueryProducts_Protected_Virtual_Void_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663435);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr_DequeueFetchPurchases_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663436);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663437);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663438);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr___n__0_Private_Void_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663439);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr___n__1_Private_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663440);
			MetricizedGooglePlayStoreService.NativeMethodInfoPtr___n__2_Private_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, 100663441);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000095B4 File Offset: 0x000077B4
		public MetricizedGooglePlayStoreService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000095C0 File Offset: 0x000077C0
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x000095F4 File Offset: 0x000077F4
		public unsafe ITelemetryMetricsService m_TelemetryMetricsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryMetricsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryMetricsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000961C File Offset: 0x0000781C
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00009650 File Offset: 0x00007850
		public new unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryMetricsService;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IQuerySkuDetailsService_IGooglePurchaseService_IGoogleFinishTransactionService_IGoogleQueryPurchasesService_IBillingClientStateListener_IGooglePriceChangeService_IGoogleLastKnownProductService_ITelemetryDiagnostics_ITelemetryMetricsService_ILogger_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_DequeueQueryProducts_Protected_Virtual_Void_GoogleBillingResponseCode_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_DequeueFetchPurchases_Protected_Virtual_Void_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Void_GoogleBillingResponseCode_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr___n__1_Private_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_Action_2_GoogleRetrieveProductsFailureReason_GoogleBillingResponseCode_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr___n__2_Private_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x0200002B RID: 43
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedGooglePlayStoreService/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeGogoUnique : Object
		{
			// Token: 0x060001A6 RID: 422 RVA: 0x00009678 File Offset: 0x00007878
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeGogoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001A7 RID: 423 RVA: 0x000096C4 File Offset: 0x000078C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063090, XrefRangeEnd = 1063092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _DequeueQueryProducts_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeMethodInfoPtr__DequeueQueryProducts_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001A8 RID: 424 RVA: 0x00009708 File Offset: 0x00007908
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeGogoUnique()
			{
				Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr);
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr, "<>4__this");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeFieldInfoPtr_googleBillingResponseCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr, "googleBillingResponseCode");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr, 100663442);
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeMethodInfoPtr__DequeueQueryProducts_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique>.NativeClassPtr, 100663443);
			}

			// Token: 0x060001A9 RID: 425 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeGogoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000063 RID: 99
			// (get) Token: 0x060001AA RID: 426 RVA: 0x00009784 File Offset: 0x00007984
			// (set) Token: 0x060001AB RID: 427 RVA: 0x000097B8 File Offset: 0x000079B8
			public unsafe MetricizedGooglePlayStoreService field_Public_MetricizedGooglePlayStoreService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedGooglePlayStoreService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000064 RID: 100
			// (get) Token: 0x060001AC RID: 428 RVA: 0x000097E0 File Offset: 0x000079E0
			// (set) Token: 0x060001AD RID: 429 RVA: 0x00009808 File Offset: 0x00007A08
			public unsafe GoogleBillingResponseCode googleBillingResponseCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeFieldInfoPtr_googleBillingResponseCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeGogoUnique.NativeFieldInfoPtr_googleBillingResponseCode)) = value;
				}
			}

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeFieldInfoPtr_googleBillingResponseCode;

			// Token: 0x040000F1 RID: 241
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeMethodInfoPtr__DequeueQueryProducts_b__0_Internal_Void_0;
		}

		// Token: 0x0200002C RID: 44
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedGooglePlayStoreService/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique : Object
		{
			// Token: 0x060001AE RID: 430 RVA: 0x0000982C File Offset: 0x00007A2C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AF RID: 431 RVA: 0x00009878 File Offset: 0x00007A78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063092, XrefRangeEnd = 1063107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RetrieveProducts_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001B0 RID: 432 RVA: 0x000098BC File Offset: 0x00007ABC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique()
			{
				Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr);
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr, "<>4__this");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr, "products");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_onProductsReceived = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr, "onProductsReceived");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_onRetrieveProductsFailed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr, "onRetrieveProductsFailed");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr, 100663444);
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique>.NativeClassPtr, 100663445);
			}

			// Token: 0x060001B1 RID: 433 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x060001B2 RID: 434 RVA: 0x00009960 File Offset: 0x00007B60
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x00009994 File Offset: 0x00007B94
			public unsafe MetricizedGooglePlayStoreService field_Public_MetricizedGooglePlayStoreService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedGooglePlayStoreService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x000099BC File Offset: 0x00007BBC
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x000099F0 File Offset: 0x00007BF0
			public unsafe ReadOnlyCollection<ProductDefinition> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009A18 File Offset: 0x00007C18
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x00009A4C File Offset: 0x00007C4C
			public unsafe Action<List<ProductDescription>> onProductsReceived
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_onProductsReceived);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<ProductDescription>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_onProductsReceived), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00009A74 File Offset: 0x00007C74
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x00009AA8 File Offset: 0x00007CA8
			public unsafe Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode> onRetrieveProductsFailed
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_onRetrieveProductsFailed);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GoogleRetrieveProductsFailureReason, GoogleBillingResponseCode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprAcLi1onPrUnique.NativeFieldInfoPtr_onRetrieveProductsFailed), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0;

			// Token: 0x040000F4 RID: 244
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x040000F5 RID: 245
			private static readonly IntPtr NativeFieldInfoPtr_onProductsReceived;

			// Token: 0x040000F6 RID: 246
			private static readonly IntPtr NativeFieldInfoPtr_onRetrieveProductsFailed;

			// Token: 0x040000F7 RID: 247
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000F8 RID: 248
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0;
		}

		// Token: 0x0200002D RID: 45
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedGooglePlayStoreService/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique : Object
		{
			// Token: 0x060001BA RID: 442 RVA: 0x00009AD0 File Offset: 0x00007CD0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BB RID: 443 RVA: 0x00009B1C File Offset: 0x00007D1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063107, XrefRangeEnd = 1063108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Purchase_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00009B60 File Offset: 0x00007D60
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique()
			{
				Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedGooglePlayStoreService>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr);
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr, "<>4__this");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr, "product");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_oldProduct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr, "oldProduct");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_desiredProrationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr, "desiredProrationMode");
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr, 100663446);
				MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique>.NativeClassPtr, 100663447);
			}

			// Token: 0x060001BD RID: 445 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x060001BE RID: 446 RVA: 0x00009C04 File Offset: 0x00007E04
			// (set) Token: 0x060001BF RID: 447 RVA: 0x00009C38 File Offset: 0x00007E38
			public unsafe MetricizedGooglePlayStoreService field_Public_MetricizedGooglePlayStoreService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedGooglePlayStoreService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x060001C0 RID: 448 RVA: 0x00009C60 File Offset: 0x00007E60
			// (set) Token: 0x060001C1 RID: 449 RVA: 0x00009C94 File Offset: 0x00007E94
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x060001C2 RID: 450 RVA: 0x00009CBC File Offset: 0x00007EBC
			// (set) Token: 0x060001C3 RID: 451 RVA: 0x00009CF0 File Offset: 0x00007EF0
			public unsafe Product oldProduct
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_oldProduct);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_oldProduct), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x060001C4 RID: 452 RVA: 0x00009D18 File Offset: 0x00007F18
			// (set) Token: 0x060001C5 RID: 453 RVA: 0x00009D4A File Offset: 0x00007F4A
			public Nullable<GooglePlayProrationMode> desiredProrationMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_desiredProrationMode);
					return new Nullable<GooglePlayProrationMode>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<GooglePlayProrationMode>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreService.ObjectCompilerGeneratedNPrivateSealedMePrprolPrNu1GodeUnique.NativeFieldInfoPtr_desiredProrationMode), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<GooglePlayProrationMode>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000F9 RID: 249
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreService_0;

			// Token: 0x040000FA RID: 250
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x040000FB RID: 251
			private static readonly IntPtr NativeFieldInfoPtr_oldProduct;

			// Token: 0x040000FC RID: 252
			private static readonly IntPtr NativeFieldInfoPtr_desiredProrationMode;

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0;
		}
	}
}
