using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Security;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000078 RID: 120
	public class AppleStoreImpl : JSONStore
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x0001590C File Offset: 0x00013B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065943, XrefRangeEnd = 1065958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppleStoreImpl(IUtil util, ITelemetryDiagnostics telemetryDiagnostics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(util);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr__ctor_Protected_Void_IUtil_ITelemetryDiagnostics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00015988 File Offset: 0x00013B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065958, XrefRangeEnd = 1065971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNativeStore(INativeAppleStore apple)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(apple);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeAppleStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x000159E4 File Offset: 0x00013BE4
		public unsafe virtual string appReceipt
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1065995, RefRangeEnd = 1066001, XrefRangeStart = 1065971, XrefRangeEnd = 1065995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_get_appReceipt_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00015A30 File Offset: 0x00013C30
		public unsafe Nullable<double> appReceiptModificationDate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066001, XrefRangeEnd = 1066007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_get_appReceiptModificationDate_Private_get_Nullable_1_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<double>(intPtr);
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00015A7C File Offset: 0x00013C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066007, XrefRangeEnd = 1066021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnProductsRetrieved(string json)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppleStoreImpl.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00015AE0 File Offset: 0x00013CE0
		[CallerCount(0)]
		public unsafe bool HasInAppPurchaseReceipts(AppleReceipt appleReceipt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(appleReceipt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_HasInAppPurchaseReceipts_Private_Boolean_AppleReceipt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00015B48 File Offset: 0x00013D48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066076, RefRangeEnd = 1066077, XrefRangeStart = 1066021, XrefRangeEnd = 1066076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ProductDescription> EnrichProductDescriptions(List<ProductDescription> productDescriptions, AppleReceipt appleReceipt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productDescriptions);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(appleReceipt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_EnrichProductDescriptions_Private_List_1_ProductDescription_List_1_ProductDescription_AppleReceipt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ProductDescription>>(intPtr3) : null;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00015BD0 File Offset: 0x00013DD0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1066115, RefRangeEnd = 1066119, XrefRangeStart = 1066077, XrefRangeEnd = 1066115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppleInAppPurchaseReceipt FindMostRecentReceipt(AppleReceipt appleReceipt, string productId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(appleReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_FindMostRecentReceipt_Private_Static_AppleInAppPurchaseReceipt_AppleReceipt_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppleInAppPurchaseReceipt>(intPtr3) : null;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00015C48 File Offset: 0x00013E48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066119, XrefRangeEnd = 1066125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppleInAppPurchaseReceipt FirstNonCancelledReceipt(Il2CppReferenceArray<AppleInAppPurchaseReceipt> foundReceipts)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(foundReceipts);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_FirstNonCancelledReceipt_Private_Static_AppleInAppPurchaseReceipt_Il2CppReferenceArray_1_AppleInAppPurchaseReceipt_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppleInAppPurchaseReceipt>(intPtr3) : null;
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00015CA8 File Offset: 0x00013EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066125, XrefRangeEnd = 1066129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00015D0C File Offset: 0x00013F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066129, XrefRangeEnd = 1066133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_2_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00015D70 File Offset: 0x00013F70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066133, XrefRangeEnd = 1066134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Dictionary<string, string> GetIntroductoryPriceDictionary()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Virtual_Final_New_Dictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00015DC8 File Offset: 0x00013FC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066134, XrefRangeEnd = 1066138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseDeferred(string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnPurchaseDeferred_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00015E24 File Offset: 0x00014024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066138, XrefRangeEnd = 1066142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPromotionalPurchaseAttempted(string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnPromotionalPurchaseAttempted_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00015E80 File Offset: 0x00014080
		[CallerCount(0)]
		public unsafe void OnTransactionsRestoredSuccess()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnTransactionsRestoredSuccess_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00015EC4 File Offset: 0x000140C4
		[CallerCount(0)]
		public unsafe void OnTransactionsRestoredFail(string error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnTransactionsRestoredFail_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00015F20 File Offset: 0x00014120
		[CallerCount(0)]
		public unsafe void OnAppReceiptRetrieved(string receipt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(receipt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnAppReceiptRetrieved_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00015F7C File Offset: 0x0001417C
		[CallerCount(0)]
		public unsafe void OnAppReceiptRefreshedFailed(string error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnAppReceiptRefreshedFailed_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00015FD8 File Offset: 0x000141D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066173, RefRangeEnd = 1066174, XrefRangeStart = 1066142, XrefRangeEnd = 1066173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEntitlementsRevoked(string productIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnEntitlementsRevoked_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016034 File Offset: 0x00014234
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066181, RefRangeEnd = 1066182, XrefRangeStart = 1066174, XrefRangeEnd = 1066181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RevokeEntitlement(AppleReceipt appleReceipt, string productId, List<Product> revokedProducts, Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(appleReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(revokedProducts);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(product);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_RevokeEntitlement_Private_Void_AppleReceipt_String_List_1_Product_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000160D8 File Offset: 0x000142D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066182, XrefRangeEnd = 1066184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RestoreActiveEntitlement(AppleReceipt appleReceipt, string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(appleReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_RestoreActiveEntitlement_Private_Boolean_AppleReceipt_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016158 File Offset: 0x00014358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066215, RefRangeEnd = 1066216, XrefRangeStart = 1066184, XrefRangeEnd = 1066215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFetchStorePromotionOrderSucceeded(string productIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionOrderSucceeded_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x000161B4 File Offset: 0x000143B4
		[CallerCount(0)]
		public unsafe void OnFetchStorePromotionOrderFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionOrderFailed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x000161F8 File Offset: 0x000143F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066266, RefRangeEnd = 1066267, XrefRangeStart = 1066216, XrefRangeEnd = 1066266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFetchStorePromotionVisibilitySucceeded(string result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionVisibilitySucceeded_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016254 File Offset: 0x00014454
		[CallerCount(0)]
		public unsafe void OnFetchStorePromotionVisibilityFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionVisibilityFailed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016298 File Offset: 0x00014498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066267, XrefRangeEnd = 1066287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void MessageCallback(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(payload);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalTransactionId);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRestored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_MessageCallback_Private_Static_Void_String_String_String_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00016358 File Offset: 0x00014558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066381, RefRangeEnd = 1066382, XrefRangeStart = 1066287, XrefRangeEnd = 1066381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessMessage(string subject, string payload, string receipt, string transactionId, string originalTransactionId, bool isRestored)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(subject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(payload);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalTransactionId);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRestored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_ProcessMessage_Private_Void_String_String_String_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00016424 File Offset: 0x00014624
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066410, RefRangeEnd = 1066411, XrefRangeStart = 1066382, XrefRangeEnd = 1066410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseSucceeded(string id, string receipt, string transactionId, string originalTransactionId, bool isRestored)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalTransactionId);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRestored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Void_String_String_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000164D8 File Offset: 0x000146D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1066425, RefRangeEnd = 1066428, XrefRangeStart = 1066411, XrefRangeEnd = 1066425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppleReceipt GetAppleReceiptFromBase64String(string receipt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(receipt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_GetAppleReceiptFromBase64String_Private_AppleReceipt_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppleReceipt>(intPtr3) : null;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016548 File Offset: 0x00014748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066428, XrefRangeEnd = 1066446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidPurchaseState(AppleInAppPurchaseReceipt mostRecentReceipt, string productId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mostRecentReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_IsValidPurchaseState_Private_Static_Boolean_AppleInAppPurchaseReceipt_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000165B8 File Offset: 0x000147B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1066472, RefRangeEnd = 1066473, XrefRangeStart = 1066446, XrefRangeEnd = 1066472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRestored(string productId, AppleInAppPurchaseReceipt productReceipt, string transactionId, string originalTransactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(productReceipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalTransactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_IsRestored_Private_Boolean_String_AppleInAppPurchaseReceipt_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00016668 File Offset: 0x00014868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066473, XrefRangeEnd = 1066491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSubscriptionRestored(AppleInAppPurchaseReceipt productReceipt, Product previousProduct)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productReceipt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previousProduct);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_IsSubscriptionRestored_Private_Static_Boolean_AppleInAppPurchaseReceipt_Product_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000166D8 File Offset: 0x000148D8
		[CallerCount(0)]
		public unsafe static bool IsNonSubscriptionRestored(string transactionId, string originalTransactionId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalTransactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_IsNonSubscriptionRestored_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x00016748 File Offset: 0x00014948
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1066496, RefRangeEnd = 1066499, XrefRangeStart = 1066491, XrefRangeEnd = 1066496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAppleProductFields(string id, string originalTransactionId, bool isRestored)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(originalTransactionId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRestored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.NativeMethodInfoPtr_UpdateAppleProductFields_Private_Void_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000167CC File Offset: 0x000149CC
		// Note: this type is marked as 'beforefieldinit'.
		static AppleStoreImpl()
		{
			Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "AppleStoreImpl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr);
			AppleStoreImpl.NativeFieldInfoPtr_m_DeferredCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_DeferredCallback");
			AppleStoreImpl.NativeFieldInfoPtr_m_RevokedCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_RevokedCallback");
			AppleStoreImpl.NativeFieldInfoPtr_m_RefreshReceiptError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_RefreshReceiptError");
			AppleStoreImpl.NativeFieldInfoPtr_m_RefreshReceiptSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_RefreshReceiptSuccess");
			AppleStoreImpl.NativeFieldInfoPtr_m_ObsoleteRestoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_ObsoleteRestoreCallback");
			AppleStoreImpl.NativeFieldInfoPtr_m_RestoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_RestoreCallback");
			AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionOrderError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_FetchStorePromotionOrderError");
			AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionOrderSuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_FetchStorePromotionOrderSuccess");
			AppleStoreImpl.NativeFieldInfoPtr_m_PromotionalPurchaseCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_PromotionalPurchaseCallback");
			AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionVisibilityError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_FetchStorePromotionVisibilityError");
			AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionVisibilitySuccess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_FetchStorePromotionVisibilitySuccess");
			AppleStoreImpl.NativeFieldInfoPtr_m_Native = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_Native");
			AppleStoreImpl.NativeFieldInfoPtr_m_TelemetryDiagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_TelemetryDiagnostics");
			AppleStoreImpl.NativeFieldInfoPtr_s_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "s_Util");
			AppleStoreImpl.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "s_Instance");
			AppleStoreImpl.NativeFieldInfoPtr_m_CachedAppReceipt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_CachedAppReceipt");
			AppleStoreImpl.NativeFieldInfoPtr_m_CachedAppReceiptModificationDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_CachedAppReceiptModificationDate");
			AppleStoreImpl.NativeFieldInfoPtr_m_ProductsJson = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "m_ProductsJson");
			AppleStoreImpl.NativeMethodInfoPtr__ctor_Protected_Void_IUtil_ITelemetryDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663704);
			AppleStoreImpl.NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeAppleStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663705);
			AppleStoreImpl.NativeMethodInfoPtr_get_appReceipt_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663706);
			AppleStoreImpl.NativeMethodInfoPtr_get_appReceiptModificationDate_Private_get_Nullable_1_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663707);
			AppleStoreImpl.NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663708);
			AppleStoreImpl.NativeMethodInfoPtr_HasInAppPurchaseReceipts_Private_Boolean_AppleReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663709);
			AppleStoreImpl.NativeMethodInfoPtr_EnrichProductDescriptions_Private_List_1_ProductDescription_List_1_ProductDescription_AppleReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663710);
			AppleStoreImpl.NativeMethodInfoPtr_FindMostRecentReceipt_Private_Static_AppleInAppPurchaseReceipt_AppleReceipt_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663711);
			AppleStoreImpl.NativeMethodInfoPtr_FirstNonCancelledReceipt_Private_Static_AppleInAppPurchaseReceipt_Il2CppReferenceArray_1_AppleInAppPurchaseReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663712);
			AppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663713);
			AppleStoreImpl.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663714);
			AppleStoreImpl.NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Virtual_Final_New_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663715);
			AppleStoreImpl.NativeMethodInfoPtr_OnPurchaseDeferred_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663716);
			AppleStoreImpl.NativeMethodInfoPtr_OnPromotionalPurchaseAttempted_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663717);
			AppleStoreImpl.NativeMethodInfoPtr_OnTransactionsRestoredSuccess_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663718);
			AppleStoreImpl.NativeMethodInfoPtr_OnTransactionsRestoredFail_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663719);
			AppleStoreImpl.NativeMethodInfoPtr_OnAppReceiptRetrieved_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663720);
			AppleStoreImpl.NativeMethodInfoPtr_OnAppReceiptRefreshedFailed_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663721);
			AppleStoreImpl.NativeMethodInfoPtr_OnEntitlementsRevoked_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663722);
			AppleStoreImpl.NativeMethodInfoPtr_RevokeEntitlement_Private_Void_AppleReceipt_String_List_1_Product_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663723);
			AppleStoreImpl.NativeMethodInfoPtr_RestoreActiveEntitlement_Private_Boolean_AppleReceipt_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663724);
			AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionOrderSucceeded_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663725);
			AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionOrderFailed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663726);
			AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionVisibilitySucceeded_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663727);
			AppleStoreImpl.NativeMethodInfoPtr_OnFetchStorePromotionVisibilityFailed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663728);
			AppleStoreImpl.NativeMethodInfoPtr_MessageCallback_Private_Static_Void_String_String_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663729);
			AppleStoreImpl.NativeMethodInfoPtr_ProcessMessage_Private_Void_String_String_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663730);
			AppleStoreImpl.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Void_String_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663731);
			AppleStoreImpl.NativeMethodInfoPtr_GetAppleReceiptFromBase64String_Private_AppleReceipt_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663732);
			AppleStoreImpl.NativeMethodInfoPtr_IsValidPurchaseState_Private_Static_Boolean_AppleInAppPurchaseReceipt_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663733);
			AppleStoreImpl.NativeMethodInfoPtr_IsRestored_Private_Boolean_String_AppleInAppPurchaseReceipt_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663734);
			AppleStoreImpl.NativeMethodInfoPtr_IsSubscriptionRestored_Private_Static_Boolean_AppleInAppPurchaseReceipt_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663735);
			AppleStoreImpl.NativeMethodInfoPtr_IsNonSubscriptionRestored_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663736);
			AppleStoreImpl.NativeMethodInfoPtr_UpdateAppleProductFields_Private_Void_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, 100663737);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00014310 File Offset: 0x00012510
		public AppleStoreImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x00016C0C File Offset: 0x00014E0C
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00016C40 File Offset: 0x00014E40
		public unsafe Action<Product> m_DeferredCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_DeferredCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_DeferredCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x00016C68 File Offset: 0x00014E68
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00016C9C File Offset: 0x00014E9C
		public unsafe Action<List<Product>> m_RevokedCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RevokedCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<Product>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RevokedCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00016CC4 File Offset: 0x00014EC4
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00016CF8 File Offset: 0x00014EF8
		public unsafe Action<string> m_RefreshReceiptError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RefreshReceiptError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RefreshReceiptError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00016D20 File Offset: 0x00014F20
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00016D54 File Offset: 0x00014F54
		public unsafe Action<string> m_RefreshReceiptSuccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RefreshReceiptSuccess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RefreshReceiptSuccess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00016D7C File Offset: 0x00014F7C
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00016DB0 File Offset: 0x00014FB0
		public unsafe Action<bool> m_ObsoleteRestoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_ObsoleteRestoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_ObsoleteRestoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00016DD8 File Offset: 0x00014FD8
		// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00016E0C File Offset: 0x0001500C
		public unsafe Action<bool, string> m_RestoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RestoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_RestoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00016E34 File Offset: 0x00015034
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00016E68 File Offset: 0x00015068
		public unsafe Action m_FetchStorePromotionOrderError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionOrderError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionOrderError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x00016E90 File Offset: 0x00015090
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x00016EC4 File Offset: 0x000150C4
		public unsafe Action<List<Product>> m_FetchStorePromotionOrderSuccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionOrderSuccess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<Product>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionOrderSuccess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x00016EEC File Offset: 0x000150EC
		// (set) Token: 0x060004A7 RID: 1191 RVA: 0x00016F20 File Offset: 0x00015120
		public unsafe Action<Product> m_PromotionalPurchaseCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_PromotionalPurchaseCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_PromotionalPurchaseCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00016F48 File Offset: 0x00015148
		// (set) Token: 0x060004A9 RID: 1193 RVA: 0x00016F7C File Offset: 0x0001517C
		public unsafe Action m_FetchStorePromotionVisibilityError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionVisibilityError);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionVisibilityError), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x00016FA4 File Offset: 0x000151A4
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x00016FD8 File Offset: 0x000151D8
		public unsafe Action<string, AppleStorePromotionVisibility> m_FetchStorePromotionVisibilitySuccess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionVisibilitySuccess);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string, AppleStorePromotionVisibility>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_FetchStorePromotionVisibilitySuccess), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x00017000 File Offset: 0x00015200
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x00017034 File Offset: 0x00015234
		public unsafe INativeAppleStore m_Native
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_Native);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<INativeAppleStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_Native), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x0001705C File Offset: 0x0001525C
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x00017090 File Offset: 0x00015290
		public unsafe ITelemetryDiagnostics m_TelemetryDiagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_TelemetryDiagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryDiagnostics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_TelemetryDiagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x000170B8 File Offset: 0x000152B8
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x000170E3 File Offset: 0x000152E3
		public unsafe static IUtil s_Util
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AppleStoreImpl.NativeFieldInfoPtr_s_Util, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppleStoreImpl.NativeFieldInfoPtr_s_Util, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x000170F8 File Offset: 0x000152F8
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00017123 File Offset: 0x00015323
		public unsafe static AppleStoreImpl s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AppleStoreImpl.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppleStoreImpl>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AppleStoreImpl.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00017138 File Offset: 0x00015338
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00017161 File Offset: 0x00015361
		public unsafe string m_CachedAppReceipt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_CachedAppReceipt);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_CachedAppReceipt), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00017188 File Offset: 0x00015388
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x000171BA File Offset: 0x000153BA
		public Nullable<double> m_CachedAppReceiptModificationDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_CachedAppReceiptModificationDate);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_CachedAppReceiptModificationDate), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x000171F0 File Offset: 0x000153F0
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00017219 File Offset: 0x00015419
		public unsafe string m_ProductsJson
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_ProductsJson);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.NativeFieldInfoPtr_m_ProductsJson), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredCallback;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeFieldInfoPtr_m_RevokedCallback;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeFieldInfoPtr_m_RefreshReceiptError;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeFieldInfoPtr_m_RefreshReceiptSuccess;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeFieldInfoPtr_m_ObsoleteRestoreCallback;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeFieldInfoPtr_m_RestoreCallback;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeFieldInfoPtr_m_FetchStorePromotionOrderError;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_m_FetchStorePromotionOrderSuccess;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_m_PromotionalPurchaseCallback;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_m_FetchStorePromotionVisibilityError;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeFieldInfoPtr_m_FetchStorePromotionVisibilitySuccess;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeFieldInfoPtr_m_Native;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryDiagnostics;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeFieldInfoPtr_s_Util;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedAppReceipt;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedAppReceiptModificationDate;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeFieldInfoPtr_m_ProductsJson;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_IUtil_ITelemetryDiagnostics_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeAppleStore_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_get_appReceipt_Public_Virtual_Final_New_get_String_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_get_appReceiptModificationDate_Private_get_Nullable_1_Double_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_OnProductsRetrieved_Public_Virtual_Void_String_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_HasInAppPurchaseReceipts_Private_Boolean_AppleReceipt_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_EnrichProductDescriptions_Private_List_1_ProductDescription_List_1_ProductDescription_AppleReceipt_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_FindMostRecentReceipt_Private_Static_AppleInAppPurchaseReceipt_AppleReceipt_String_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_FirstNonCancelledReceipt_Private_Static_AppleInAppPurchaseReceipt_Il2CppReferenceArray_1_AppleInAppPurchaseReceipt_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_1_Boolean_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_New_Void_Action_2_Boolean_String_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_GetIntroductoryPriceDictionary_Public_Virtual_Final_New_Dictionary_2_String_String_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseDeferred_Public_Void_String_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_OnPromotionalPurchaseAttempted_Public_Void_String_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_OnTransactionsRestoredSuccess_Public_Void_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_OnTransactionsRestoredFail_Public_Void_String_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_OnAppReceiptRetrieved_Public_Void_String_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_OnAppReceiptRefreshedFailed_Public_Void_String_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_OnEntitlementsRevoked_Private_Void_String_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_RevokeEntitlement_Private_Void_AppleReceipt_String_List_1_Product_Product_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_RestoreActiveEntitlement_Private_Boolean_AppleReceipt_String_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_OnFetchStorePromotionOrderSucceeded_Public_Void_String_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_OnFetchStorePromotionOrderFailed_Public_Void_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_OnFetchStorePromotionVisibilitySucceeded_Public_Void_String_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_OnFetchStorePromotionVisibilityFailed_Public_Void_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_MessageCallback_Private_Static_Void_String_String_String_String_String_Boolean_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMessage_Private_Void_String_String_String_String_String_Boolean_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Void_String_String_String_String_Boolean_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_GetAppleReceiptFromBase64String_Private_AppleReceipt_String_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_IsValidPurchaseState_Private_Static_Boolean_AppleInAppPurchaseReceipt_String_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_IsRestored_Private_Boolean_String_AppleInAppPurchaseReceipt_String_String_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_IsSubscriptionRestored_Private_Static_Boolean_AppleInAppPurchaseReceipt_Product_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_IsNonSubscriptionRestored_Private_Static_Boolean_String_String_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAppleProductFields_Private_Void_String_String_Boolean_0;

		// Token: 0x02000079 RID: 121
		[ObfuscatedName("UnityEngine.Purchasing.AppleStoreImpl/<>c__DisplayClass39_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStprUnique : Object
		{
			// Token: 0x060004BA RID: 1210 RVA: 0x00017240 File Offset: 0x00015440
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004BB RID: 1211 RVA: 0x0001728C File Offset: 0x0001548C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FindMostRecentReceipt_b__0(AppleInAppPurchaseReceipt r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeMethodInfoPtr__FindMostRecentReceipt_b__0_Internal_Boolean_AppleInAppPurchaseReceipt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060004BC RID: 1212 RVA: 0x000172F4 File Offset: 0x000154F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStprUnique()
			{
				Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "<>c__DisplayClass39_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique>.NativeClassPtr);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeFieldInfoPtr_productId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique>.NativeClassPtr, "productId");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique>.NativeClassPtr, 100663738);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeMethodInfoPtr__FindMostRecentReceipt_b__0_Internal_Boolean_AppleInAppPurchaseReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique>.NativeClassPtr, 100663739);
			}

			// Token: 0x060004BD RID: 1213 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedStprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x060004BE RID: 1214 RVA: 0x0001735C File Offset: 0x0001555C
			// (set) Token: 0x060004BF RID: 1215 RVA: 0x00017385 File Offset: 0x00015585
			public unsafe string productId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeFieldInfoPtr_productId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStprUnique.NativeFieldInfoPtr_productId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040002CB RID: 715
			private static readonly IntPtr NativeFieldInfoPtr_productId;

			// Token: 0x040002CC RID: 716
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002CD RID: 717
			private static readonly IntPtr NativeMethodInfoPtr__FindMostRecentReceipt_b__0_Internal_Boolean_AppleInAppPurchaseReceipt_0;
		}

		// Token: 0x0200007A RID: 122
		[ObfuscatedName("UnityEngine.Purchasing.AppleStoreImpl/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique : Object
		{
			// Token: 0x060004C0 RID: 1216 RVA: 0x000173AC File Offset: 0x000155AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004C1 RID: 1217 RVA: 0x000173F8 File Offset: 0x000155F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065933, XrefRangeEnd = 1065937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _FindMostRecentReceipt_b__39_1(AppleInAppPurchaseReceipt b, AppleInAppPurchaseReceipt a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__FindMostRecentReceipt_b__39_1_Internal_Int32_AppleInAppPurchaseReceipt_AppleInAppPurchaseReceipt_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060004C2 RID: 1218 RVA: 0x00017478 File Offset: 0x00015678
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065937, XrefRangeEnd = 1065938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _OnFetchStorePromotionVisibilitySucceeded_b__62_0(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(k);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__OnFetchStorePromotionVisibilitySucceeded_b__62_0_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060004C3 RID: 1219 RVA: 0x000174DC File Offset: 0x000156DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065938, XrefRangeEnd = 1065940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _OnFetchStorePromotionVisibilitySucceeded_b__62_1(KeyValuePair<string, Object> k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(k);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__OnFetchStorePromotionVisibilitySucceeded_b__62_1_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060004C4 RID: 1220 RVA: 0x00017540 File Offset: 0x00015740
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique()
			{
				Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, "<>9");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__39_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, "<>9__39_1");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__62_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, "<>9__62_0");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__62_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, "<>9__62_1");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, 100663741);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__FindMostRecentReceipt_b__39_1_Internal_Int32_AppleInAppPurchaseReceipt_AppleInAppPurchaseReceipt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, 100663742);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__OnFetchStorePromotionVisibilitySucceeded_b__62_0_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, 100663743);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeMethodInfoPtr__OnFetchStorePromotionVisibilitySucceeded_b__62_1_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>.NativeClassPtr, 100663744);
			}

			// Token: 0x060004C5 RID: 1221 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x060004C6 RID: 1222 RVA: 0x0001760C File Offset: 0x0001580C
			// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00017637 File Offset: 0x00015837
			public unsafe static AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001764C File Offset: 0x0001584C
			// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00017677 File Offset: 0x00015877
			public unsafe static Comparison<AppleInAppPurchaseReceipt> __9__39_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__39_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<AppleInAppPurchaseReceipt>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__39_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x060004CA RID: 1226 RVA: 0x0001768C File Offset: 0x0001588C
			// (set) Token: 0x060004CB RID: 1227 RVA: 0x000176B7 File Offset: 0x000158B7
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__62_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__62_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__62_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x060004CC RID: 1228 RVA: 0x000176CC File Offset: 0x000158CC
			// (set) Token: 0x060004CD RID: 1229 RVA: 0x000176F7 File Offset: 0x000158F7
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__62_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__62_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedObCo1ApFu2KeSt2ObUnique.NativeFieldInfoPtr___9__62_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002CE RID: 718
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002CF RID: 719
			private static readonly IntPtr NativeFieldInfoPtr___9__39_1;

			// Token: 0x040002D0 RID: 720
			private static readonly IntPtr NativeFieldInfoPtr___9__62_0;

			// Token: 0x040002D1 RID: 721
			private static readonly IntPtr NativeFieldInfoPtr___9__62_1;

			// Token: 0x040002D2 RID: 722
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002D3 RID: 723
			private static readonly IntPtr NativeMethodInfoPtr__FindMostRecentReceipt_b__39_1_Internal_Int32_AppleInAppPurchaseReceipt_AppleInAppPurchaseReceipt_0;

			// Token: 0x040002D4 RID: 724
			private static readonly IntPtr NativeMethodInfoPtr__OnFetchStorePromotionVisibilitySucceeded_b__62_0_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x040002D5 RID: 725
			private static readonly IntPtr NativeMethodInfoPtr__OnFetchStorePromotionVisibilitySucceeded_b__62_1_Internal_String_KeyValuePair_2_String_Object_0;
		}

		// Token: 0x0200007B RID: 123
		[ObfuscatedName("UnityEngine.Purchasing.AppleStoreImpl/<>c__DisplayClass64_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique : Object
		{
			// Token: 0x060004CE RID: 1230 RVA: 0x0001770C File Offset: 0x0001590C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004CF RID: 1231 RVA: 0x00017758 File Offset: 0x00015958
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065940, XrefRangeEnd = 1065943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _MessageCallback_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeMethodInfoPtr__MessageCallback_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004D0 RID: 1232 RVA: 0x0001779C File Offset: 0x0001599C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique()
			{
				Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppleStoreImpl>.NativeClassPtr, "<>c__DisplayClass64_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_subject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, "subject");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_payload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, "payload");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_receipt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, "receipt");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_transactionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, "transactionId");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_originalTransactionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, "originalTransactionId");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_isRestored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, "isRestored");
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, 100663745);
				AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeMethodInfoPtr__MessageCallback_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique>.NativeClassPtr, 100663746);
			}

			// Token: 0x060004D1 RID: 1233 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00017868 File Offset: 0x00015A68
			// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00017891 File Offset: 0x00015A91
			public unsafe string subject
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_subject);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_subject), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x060004D4 RID: 1236 RVA: 0x000178B8 File Offset: 0x00015AB8
			// (set) Token: 0x060004D5 RID: 1237 RVA: 0x000178E1 File Offset: 0x00015AE1
			public unsafe string payload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_payload);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_payload), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00017908 File Offset: 0x00015B08
			// (set) Token: 0x060004D7 RID: 1239 RVA: 0x00017931 File Offset: 0x00015B31
			public unsafe string receipt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_receipt);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_receipt), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000121 RID: 289
			// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00017958 File Offset: 0x00015B58
			// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00017981 File Offset: 0x00015B81
			public unsafe string transactionId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_transactionId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_transactionId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000122 RID: 290
			// (get) Token: 0x060004DA RID: 1242 RVA: 0x000179A8 File Offset: 0x00015BA8
			// (set) Token: 0x060004DB RID: 1243 RVA: 0x000179D1 File Offset: 0x00015BD1
			public unsafe string originalTransactionId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_originalTransactionId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_originalTransactionId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000123 RID: 291
			// (get) Token: 0x060004DC RID: 1244 RVA: 0x000179F8 File Offset: 0x00015BF8
			// (set) Token: 0x060004DD RID: 1245 RVA: 0x00017A20 File Offset: 0x00015C20
			public unsafe bool isRestored
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_isRestored);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleStoreImpl.ObjectCompilerGeneratedNPrivateSealedStsupaStretrorStBoisUnique.NativeFieldInfoPtr_isRestored)) = value;
				}
			}

			// Token: 0x040002D6 RID: 726
			private static readonly IntPtr NativeFieldInfoPtr_subject;

			// Token: 0x040002D7 RID: 727
			private static readonly IntPtr NativeFieldInfoPtr_payload;

			// Token: 0x040002D8 RID: 728
			private static readonly IntPtr NativeFieldInfoPtr_receipt;

			// Token: 0x040002D9 RID: 729
			private static readonly IntPtr NativeFieldInfoPtr_transactionId;

			// Token: 0x040002DA RID: 730
			private static readonly IntPtr NativeFieldInfoPtr_originalTransactionId;

			// Token: 0x040002DB RID: 731
			private static readonly IntPtr NativeFieldInfoPtr_isRestored;

			// Token: 0x040002DC RID: 732
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002DD RID: 733
			private static readonly IntPtr NativeMethodInfoPtr__MessageCallback_b__0_Internal_Void_0;
		}
	}
}
