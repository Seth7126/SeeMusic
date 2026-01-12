using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Stores.Util;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200002F RID: 47
	public class QuerySkuDetailsService : Object
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00009D80 File Offset: 0x00007F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063312, XrefRangeEnd = 1063320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuerySkuDetailsService(IGoogleBillingClient billingClient, IGoogleCachedQuerySkuDetailsService googleCachedQuerySkuDetailsService, ISkuDetailsConverter skuDetailsConverter, IRetryPolicy retryPolicy, IGoogleProductCallback googleProductCallback, IUtil util, ITelemetryDiagnostics telemetryDiagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleCachedQuerySkuDetailsService);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetailsConverter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(retryPolicy);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleProductCallback);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGoogleCachedQuerySkuDetailsService_ISkuDetailsConverter_IRetryPolicy_IGoogleProductCallback_IUtil_ITelemetryDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00009E74 File Offset: 0x00008074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063320, XrefRangeEnd = 1063334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void QueryAsyncSku(ProductDefinition product, Action<List<AndroidJavaObject>> onSkuDetailsResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ProductDefinition_Action_1_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00009EE8 File Offset: 0x000080E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063334, XrefRangeEnd = 1063348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<ProductDescription>> onSkuDetailsResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00009F5C File Offset: 0x0000815C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1063372, RefRangeEnd = 1063374, XrefRangeStart = 1063348, XrefRangeEnd = 1063372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void QueryAsyncSku(ReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009FD0 File Offset: 0x000081D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063384, RefRangeEnd = 1063385, XrefRangeStart = 1063374, XrefRangeEnd = 1063384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueryAsyncSkuWithRetries(IReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse, Action retryQuery)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(retryQuery);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSkuWithRetries_Private_Void_IReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000A05C File Offset: 0x0000825C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063421, RefRangeEnd = 1063422, XrefRangeStart = 1063385, XrefRangeEnd = 1063421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryQueryAsyncSkuWithRetries(IReadOnlyCollection<ProductDefinition> products, Action<List<AndroidJavaObject>> onSkuDetailsResponse, Action retryQuery)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSkuDetailsResponse);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(retryQuery);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_TryQueryAsyncSkuWithRetries_Private_Void_IReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000A0E8 File Offset: 0x000082E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063422, XrefRangeEnd = 1063424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldRetryQuery(IEnumerable<ProductDefinition> requestedProducts, ISkuDetailsQueryResponse queryResponse)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestedProducts);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(queryResponse);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_ShouldRetryQuery_Private_Boolean_IEnumerable_1_ProductDefinition_ISkuDetailsQueryResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000A168 File Offset: 0x00008368
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1063454, RefRangeEnd = 1063456, XrefRangeStart = 1063424, XrefRangeEnd = 1063454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AreAllSkuDetailsCached(IEnumerable<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_AreAllSkuDetailsCached_Private_Boolean_IEnumerable_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000A1D0 File Offset: 0x000083D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063456, XrefRangeEnd = 1063470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<AndroidJavaObject> GetCachedSkuDetails(IEnumerable<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_GetCachedSkuDetails_Private_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<AndroidJavaObject>>(intPtr3) : null;
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000A240 File Offset: 0x00008440
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063510, RefRangeEnd = 1063511, XrefRangeStart = 1063470, XrefRangeEnd = 1063510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QueryInAppsAsync(IEnumerable<ProductDefinition> products, ISkuDetailsResponseConsolidator consolidator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(consolidator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QueryInAppsAsync_Private_Void_IEnumerable_1_ProductDefinition_ISkuDetailsResponseConsolidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000A2B4 File Offset: 0x000084B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1063551, RefRangeEnd = 1063552, XrefRangeStart = 1063511, XrefRangeEnd = 1063551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuerySubsAsync(IEnumerable<ProductDefinition> products, ISkuDetailsResponseConsolidator consolidator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(consolidator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QuerySubsAsync_Private_Void_IEnumerable_1_ProductDefinition_ISkuDetailsResponseConsolidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000A328 File Offset: 0x00008528
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1063565, RefRangeEnd = 1063567, XrefRangeStart = 1063552, XrefRangeEnd = 1063565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuerySkuDetails(List<string> skus, string type, ISkuDetailsResponseConsolidator consolidator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(consolidator);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.NativeMethodInfoPtr_QuerySkuDetails_Private_Void_List_1_String_String_ISkuDetailsResponseConsolidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000A3B4 File Offset: 0x000085B4
		// Note: this type is marked as 'beforefieldinit'.
		static QuerySkuDetailsService()
		{
			Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "QuerySkuDetailsService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr);
			QuerySkuDetailsService.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_BillingClient");
			QuerySkuDetailsService.NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_GoogleCachedQuerySkuDetailsService");
			QuerySkuDetailsService.NativeFieldInfoPtr_m_SkuDetailsConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_SkuDetailsConverter");
			QuerySkuDetailsService.NativeFieldInfoPtr_m_RetryPolicy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_RetryPolicy");
			QuerySkuDetailsService.NativeFieldInfoPtr_m_GoogleProductCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_GoogleProductCallback");
			QuerySkuDetailsService.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_Util");
			QuerySkuDetailsService.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "m_TelemetryDiagnostics");
			QuerySkuDetailsService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGoogleCachedQuerySkuDetailsService_ISkuDetailsConverter_IRetryPolicy_IGoogleProductCallback_IUtil_ITelemetryDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663448);
			QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ProductDefinition_Action_1_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663449);
			QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663450);
			QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663451);
			QuerySkuDetailsService.NativeMethodInfoPtr_QueryAsyncSkuWithRetries_Private_Void_IReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663452);
			QuerySkuDetailsService.NativeMethodInfoPtr_TryQueryAsyncSkuWithRetries_Private_Void_IReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663453);
			QuerySkuDetailsService.NativeMethodInfoPtr_ShouldRetryQuery_Private_Boolean_IEnumerable_1_ProductDefinition_ISkuDetailsQueryResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663454);
			QuerySkuDetailsService.NativeMethodInfoPtr_AreAllSkuDetailsCached_Private_Boolean_IEnumerable_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663455);
			QuerySkuDetailsService.NativeMethodInfoPtr_GetCachedSkuDetails_Private_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663456);
			QuerySkuDetailsService.NativeMethodInfoPtr_QueryInAppsAsync_Private_Void_IEnumerable_1_ProductDefinition_ISkuDetailsResponseConsolidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663457);
			QuerySkuDetailsService.NativeMethodInfoPtr_QuerySubsAsync_Private_Void_IEnumerable_1_ProductDefinition_ISkuDetailsResponseConsolidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663458);
			QuerySkuDetailsService.NativeMethodInfoPtr_QuerySkuDetails_Private_Void_List_1_String_String_ISkuDetailsResponseConsolidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, 100663459);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00002510 File Offset: 0x00000710
		public QuerySkuDetailsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000A560 File Offset: 0x00008760
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000A594 File Offset: 0x00008794
		public unsafe IGoogleBillingClient m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000A5BC File Offset: 0x000087BC
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000A5F0 File Offset: 0x000087F0
		public unsafe IGoogleCachedQuerySkuDetailsService m_GoogleCachedQuerySkuDetailsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleCachedQuerySkuDetailsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000A618 File Offset: 0x00008818
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000A64C File Offset: 0x0000884C
		public unsafe ISkuDetailsConverter m_SkuDetailsConverter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_SkuDetailsConverter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISkuDetailsConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_SkuDetailsConverter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001DA RID: 474 RVA: 0x0000A674 File Offset: 0x00008874
		// (set) Token: 0x060001DB RID: 475 RVA: 0x0000A6A8 File Offset: 0x000088A8
		public unsafe IRetryPolicy m_RetryPolicy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_RetryPolicy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRetryPolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_RetryPolicy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000A6D0 File Offset: 0x000088D0
		// (set) Token: 0x060001DD RID: 477 RVA: 0x0000A704 File Offset: 0x00008904
		public unsafe IGoogleProductCallback m_GoogleProductCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_GoogleProductCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleProductCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_GoogleProductCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000A72C File Offset: 0x0000892C
		// (set) Token: 0x060001DF RID: 479 RVA: 0x0000A760 File Offset: 0x00008960
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000A788 File Offset: 0x00008988
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000A7BC File Offset: 0x000089BC
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleCachedQuerySkuDetailsService;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeFieldInfoPtr_m_SkuDetailsConverter;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeFieldInfoPtr_m_RetryPolicy;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleProductCallback;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGoogleCachedQuerySkuDetailsService_ISkuDetailsConverter_IRetryPolicy_IGoogleProductCallback_IUtil_ITelemetryDiagnostics_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ProductDefinition_Action_1_List_1_AndroidJavaObject_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_ProductDescription_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_QueryAsyncSku_Public_Virtual_Final_New_Void_ReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_QueryAsyncSkuWithRetries_Private_Void_IReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_Action_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_TryQueryAsyncSkuWithRetries_Private_Void_IReadOnlyCollection_1_ProductDefinition_Action_1_List_1_AndroidJavaObject_Action_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_ShouldRetryQuery_Private_Boolean_IEnumerable_1_ProductDefinition_ISkuDetailsQueryResponse_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_AreAllSkuDetailsCached_Private_Boolean_IEnumerable_1_ProductDefinition_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedSkuDetails_Private_IEnumerable_1_AndroidJavaObject_IEnumerable_1_ProductDefinition_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_QueryInAppsAsync_Private_Void_IEnumerable_1_ProductDefinition_ISkuDetailsResponseConsolidator_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_QuerySubsAsync_Private_Void_IEnumerable_1_ProductDefinition_ISkuDetailsResponseConsolidator_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_QuerySkuDetails_Private_Void_List_1_String_String_ISkuDetailsResponseConsolidator_0;

		// Token: 0x02000030 RID: 48
		[ObfuscatedName("UnityEngine.Purchasing.QuerySkuDetailsService/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique : Object
		{
			// Token: 0x060001E2 RID: 482 RVA: 0x0000A7E4 File Offset: 0x000089E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x0000A830 File Offset: 0x00008A30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063211, XrefRangeEnd = 1063296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _QueryAsyncSku_b__0(List<AndroidJavaObject> skus)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeMethodInfoPtr__QueryAsyncSku_b__0_Internal_Void_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0000A88C File Offset: 0x00008A8C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique()
			{
				Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeFieldInfoPtr_onSkuDetailsResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr, "onSkuDetailsResponse");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr, "<>4__this");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr, 100663460);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeMethodInfoPtr__QueryAsyncSku_b__0_Internal_Void_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique>.NativeClassPtr, 100663461);
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000A908 File Offset: 0x00008B08
			// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000A93C File Offset: 0x00008B3C
			public unsafe Action<List<ProductDescription>> onSkuDetailsResponse
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeFieldInfoPtr_onSkuDetailsResponse);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<ProductDescription>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeFieldInfoPtr_onSkuDetailsResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000A964 File Offset: 0x00008B64
			// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000A998 File Offset: 0x00008B98
			public unsafe QuerySkuDetailsService field_Public_QuerySkuDetailsService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuerySkuDetailsService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedAc1LiPr1onQuUnique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeFieldInfoPtr_onSkuDetailsResponse;

			// Token: 0x04000118 RID: 280
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0;

			// Token: 0x04000119 RID: 281
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400011A RID: 282
			private static readonly IntPtr NativeMethodInfoPtr__QueryAsyncSku_b__0_Internal_Void_List_1_AndroidJavaObject_0;
		}

		// Token: 0x02000031 RID: 49
		[ObfuscatedName("UnityEngine.Purchasing.QuerySkuDetailsService/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique : Object
		{
			// Token: 0x060001EA RID: 490 RVA: 0x0000A9C0 File Offset: 0x00008BC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001EB RID: 491 RVA: 0x0000AA0C File Offset: 0x00008C0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063296, XrefRangeEnd = 1063297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _QueryAsyncSku_b__0(Action retryAction)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(retryAction);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeMethodInfoPtr__QueryAsyncSku_b__0_Internal_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001EC RID: 492 RVA: 0x0000AA68 File Offset: 0x00008C68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063297, XrefRangeEnd = 1063301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _QueryAsyncSku_g__OnActionRetry_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeMethodInfoPtr__QueryAsyncSku_g__OnActionRetry_1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001ED RID: 493 RVA: 0x0000AAAC File Offset: 0x00008CAC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique()
			{
				Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, "<>4__this");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, "products");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_onSkuDetailsResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, "onSkuDetailsResponse");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_retryCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, "retryCount");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, 100663462);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeMethodInfoPtr__QueryAsyncSku_b__0_Internal_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, 100663463);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeMethodInfoPtr__QueryAsyncSku_g__OnActionRetry_1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique>.NativeClassPtr, 100663464);
			}

			// Token: 0x060001EE RID: 494 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x060001EF RID: 495 RVA: 0x0000AB64 File Offset: 0x00008D64
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000AB98 File Offset: 0x00008D98
			public unsafe QuerySkuDetailsService field_Public_QuerySkuDetailsService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuerySkuDetailsService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000ABC0 File Offset: 0x00008DC0
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000ABF4 File Offset: 0x00008DF4
			public unsafe ReadOnlyCollection<ProductDefinition> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000AC1C File Offset: 0x00008E1C
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000AC50 File Offset: 0x00008E50
			public unsafe Action<List<AndroidJavaObject>> onSkuDetailsResponse
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_onSkuDetailsResponse);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<AndroidJavaObject>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_onSkuDetailsResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000AC78 File Offset: 0x00008E78
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000ACA0 File Offset: 0x00008EA0
			public unsafe int retryCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_retryCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuRe1PrprAcLi1AnonUnique.NativeFieldInfoPtr_retryCount)) = value;
				}
			}

			// Token: 0x0400011B RID: 283
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0;

			// Token: 0x0400011C RID: 284
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x0400011D RID: 285
			private static readonly IntPtr NativeFieldInfoPtr_onSkuDetailsResponse;

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeFieldInfoPtr_retryCount;

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeMethodInfoPtr__QueryAsyncSku_b__0_Internal_Void_Action_0;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeMethodInfoPtr__QueryAsyncSku_g__OnActionRetry_1_Internal_Void_0;
		}

		// Token: 0x02000032 RID: 50
		[ObfuscatedName("UnityEngine.Purchasing.QuerySkuDetailsService/<>c__DisplayClass12_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique : Object
		{
			// Token: 0x060001F7 RID: 503 RVA: 0x0000ACC4 File Offset: 0x00008EC4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001F8 RID: 504 RVA: 0x0000AD10 File Offset: 0x00008F10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063301, XrefRangeEnd = 1063312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _TryQueryAsyncSkuWithRetries_b__0(ISkuDetailsQueryResponse skuDetailsQueryResponse)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(skuDetailsQueryResponse);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeMethodInfoPtr__TryQueryAsyncSkuWithRetries_b__0_Internal_Void_ISkuDetailsQueryResponse_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001F9 RID: 505 RVA: 0x0000AD6C File Offset: 0x00008F6C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique()
			{
				Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr, "<>4__this");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr, "products");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_retryQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr, "retryQuery");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_onSkuDetailsResponse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr, "onSkuDetailsResponse");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr, 100663465);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeMethodInfoPtr__TryQueryAsyncSkuWithRetries_b__0_Internal_Void_ISkuDetailsQueryResponse_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique>.NativeClassPtr, 100663466);
			}

			// Token: 0x060001FA RID: 506 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001FB RID: 507 RVA: 0x0000AE10 File Offset: 0x00009010
			// (set) Token: 0x060001FC RID: 508 RVA: 0x0000AE44 File Offset: 0x00009044
			public unsafe QuerySkuDetailsService field_Public_QuerySkuDetailsService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuerySkuDetailsService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x060001FD RID: 509 RVA: 0x0000AE6C File Offset: 0x0000906C
			// (set) Token: 0x060001FE RID: 510 RVA: 0x0000AEA0 File Offset: 0x000090A0
			public unsafe IReadOnlyCollection<ProductDefinition> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x060001FF RID: 511 RVA: 0x0000AEC8 File Offset: 0x000090C8
			// (set) Token: 0x06000200 RID: 512 RVA: 0x0000AEFC File Offset: 0x000090FC
			public unsafe Action retryQuery
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_retryQuery);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_retryQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000AF24 File Offset: 0x00009124
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000AF58 File Offset: 0x00009158
			public unsafe Action<List<AndroidJavaObject>> onSkuDetailsResponse
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_onSkuDetailsResponse);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<AndroidJavaObject>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedQuIR1PrprAcreLiAc1Unique.NativeFieldInfoPtr_onSkuDetailsResponse), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_QuerySkuDetailsService_0;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr_retryQuery;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr_onSkuDetailsResponse;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeMethodInfoPtr__TryQueryAsyncSkuWithRetries_b__0_Internal_Void_ISkuDetailsQueryResponse_0;
		}

		// Token: 0x02000033 RID: 51
		[ObfuscatedName("UnityEngine.Purchasing.QuerySkuDetailsService/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique : Object
		{
			// Token: 0x06000203 RID: 515 RVA: 0x0000AF80 File Offset: 0x00009180
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000204 RID: 516 RVA: 0x0000AFCC File Offset: 0x000091CC
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AreAllSkuDetailsCached_b__14_0(bool isCached)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref isCached;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__AreAllSkuDetailsCached_b__14_0_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000205 RID: 517 RVA: 0x0000B030 File Offset: 0x00009230
			[CallerCount(0)]
			public unsafe bool _QueryInAppsAsync_b__16_0(ProductDefinition product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QueryInAppsAsync_b__16_0_Internal_Boolean_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000206 RID: 518 RVA: 0x0000B098 File Offset: 0x00009298
			[CallerCount(0)]
			public unsafe string _QueryInAppsAsync_b__16_1(ProductDefinition product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QueryInAppsAsync_b__16_1_Internal_String_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000207 RID: 519 RVA: 0x0000B0FC File Offset: 0x000092FC
			[CallerCount(0)]
			public unsafe bool _QuerySubsAsync_b__17_0(ProductDefinition product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QuerySubsAsync_b__17_0_Internal_Boolean_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000208 RID: 520 RVA: 0x0000B164 File Offset: 0x00009364
			[CallerCount(0)]
			public unsafe string _QuerySubsAsync_b__17_1(ProductDefinition product)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QuerySubsAsync_b__17_1_Internal_String_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000209 RID: 521 RVA: 0x0000B1C8 File Offset: 0x000093C8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique()
			{
				Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuerySkuDetailsService>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, "<>9");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, "<>9__14_0");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, "<>9__16_0");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__16_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, "<>9__16_1");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, "<>9__17_0");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__17_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, "<>9__17_1");
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, 100663468);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__AreAllSkuDetailsCached_b__14_0_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, 100663469);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QueryInAppsAsync_b__16_0_Internal_Boolean_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, 100663470);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QueryInAppsAsync_b__16_1_Internal_String_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, 100663471);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QuerySubsAsync_b__17_0_Internal_Boolean_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, 100663472);
				QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeMethodInfoPtr__QuerySubsAsync_b__17_1_Internal_String_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>.NativeClassPtr, 100663473);
			}

			// Token: 0x0600020A RID: 522 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x0600020B RID: 523 RVA: 0x0000B2E4 File Offset: 0x000094E4
			// (set) Token: 0x0600020C RID: 524 RVA: 0x0000B30F File Offset: 0x0000950F
			public unsafe static QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x0600020D RID: 525 RVA: 0x0000B324 File Offset: 0x00009524
			// (set) Token: 0x0600020E RID: 526 RVA: 0x0000B34F File Offset: 0x0000954F
			public unsafe static Func<bool, bool> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x0600020F RID: 527 RVA: 0x0000B364 File Offset: 0x00009564
			// (set) Token: 0x06000210 RID: 528 RVA: 0x0000B38F File Offset: 0x0000958F
			public unsafe static Func<ProductDefinition, bool> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000211 RID: 529 RVA: 0x0000B3A4 File Offset: 0x000095A4
			// (set) Token: 0x06000212 RID: 530 RVA: 0x0000B3CF File Offset: 0x000095CF
			public unsafe static Func<ProductDefinition, string> __9__16_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__16_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__16_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000B3E4 File Offset: 0x000095E4
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000B40F File Offset: 0x0000960F
			public unsafe static Func<ProductDefinition, bool> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000B424 File Offset: 0x00009624
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000B44F File Offset: 0x0000964F
			public unsafe static Func<ProductDefinition, string> __9__17_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__17_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuerySkuDetailsService.ObjectCompilerGeneratedNPrivateSealedObFu2BoPrBoFu2StPrUnique.NativeFieldInfoPtr___9__17_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000128 RID: 296
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000129 RID: 297
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x0400012A RID: 298
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x0400012B RID: 299
			private static readonly IntPtr NativeFieldInfoPtr___9__16_1;

			// Token: 0x0400012C RID: 300
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x0400012D RID: 301
			private static readonly IntPtr NativeFieldInfoPtr___9__17_1;

			// Token: 0x0400012E RID: 302
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400012F RID: 303
			private static readonly IntPtr NativeMethodInfoPtr__AreAllSkuDetailsCached_b__14_0_Internal_Boolean_Boolean_0;

			// Token: 0x04000130 RID: 304
			private static readonly IntPtr NativeMethodInfoPtr__QueryInAppsAsync_b__16_0_Internal_Boolean_ProductDefinition_0;

			// Token: 0x04000131 RID: 305
			private static readonly IntPtr NativeMethodInfoPtr__QueryInAppsAsync_b__16_1_Internal_String_ProductDefinition_0;

			// Token: 0x04000132 RID: 306
			private static readonly IntPtr NativeMethodInfoPtr__QuerySubsAsync_b__17_0_Internal_Boolean_ProductDefinition_0;

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeMethodInfoPtr__QuerySubsAsync_b__17_1_Internal_String_ProductDefinition_0;
		}
	}
}
