using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000019 RID: 25
	public class GooglePurchaseService : Object
	{
		// Token: 0x060000E3 RID: 227 RVA: 0x00005BDC File Offset: 0x00003DDC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602317, XrefRangeEnd = 602327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePurchaseService(IGoogleBillingClient billingClient, IGooglePurchaseCallback googlePurchaseCallback, IQuerySkuDetailsService querySkuDetailsService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePurchaseCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(querySkuDetailsService);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGooglePurchaseCallback_IQuerySkuDetailsService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005C70 File Offset: 0x00003E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062329, XrefRangeEnd = 1062347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005D00 File Offset: 0x00003F00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062347, XrefRangeEnd = 1062352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnQuerySkuDetailsResponse(List<AndroidJavaObject> skus, ProductDefinition productToBuy, Product oldProduct, Nullable<GooglePlayProrationMode> desiredProrationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(productToBuy);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldProduct);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(desiredProrationMode));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_OnQuerySkuDetailsResponse_Private_Void_List_1_AndroidJavaObject_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005DA8 File Offset: 0x00003FA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062386, RefRangeEnd = 1062388, XrefRangeStart = 1062352, XrefRangeEnd = 1062386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateQuerySkuDetailsResponseParams(List<AndroidJavaObject> skus, ProductDefinition productToBuy, Product oldProduct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(productToBuy);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldProduct);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_ValidateQuerySkuDetailsResponseParams_Private_Boolean_List_1_AndroidJavaObject_ProductDefinition_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005E40 File Offset: 0x00004040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062388, XrefRangeEnd = 1062406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateSkus(List<AndroidJavaObject> skus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_ValidateSkus_Private_Boolean_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005EA8 File Offset: 0x000040A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062406, XrefRangeEnd = 1062423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void VerifyAndWarnIfMoreThanOneSku(List<AndroidJavaObject> skus)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_VerifyAndWarnIfMoreThanOneSku_Private_Static_Void_List_1_AndroidJavaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00005EF4 File Offset: 0x000040F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062423, XrefRangeEnd = 1062433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PurchaseFailedSkuNotFound(ProductDefinition productToBuy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productToBuy);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_PurchaseFailedSkuNotFound_Private_Void_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005F50 File Offset: 0x00004150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062433, XrefRangeEnd = 1062437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ValidateOldProduct(Product oldProduct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldProduct);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_ValidateOldProduct_Private_Boolean_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00005FB8 File Offset: 0x000041B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062437, XrefRangeEnd = 1062449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PurchaseFailedInvalidOldProduct(ProductDefinition productToBuy, Product oldProduct)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productToBuy);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldProduct);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_PurchaseFailedInvalidOldProduct_Private_Void_ProductDefinition_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000602C File Offset: 0x0000422C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1062477, RefRangeEnd = 1062479, XrefRangeStart = 1062449, XrefRangeEnd = 1062477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LaunchGoogleBillingFlow(AndroidJavaObject productToPurchase, Product oldProduct, Nullable<GooglePlayProrationMode> desiredProrationMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productToPurchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldProduct);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(desiredProrationMode));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_LaunchGoogleBillingFlow_Private_Void_AndroidJavaObject_Product_Nullable_1_GooglePlayProrationMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000060BC File Offset: 0x000042BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062479, XrefRangeEnd = 1062499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleBillingFlowResult(IGoogleBillingResult billingResult, AndroidJavaObject sku)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sku);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.NativeMethodInfoPtr_HandleBillingFlowResult_Private_Void_IGoogleBillingResult_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006130 File Offset: 0x00004330
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchaseService()
		{
			Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePurchaseService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr);
			GooglePurchaseService.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, "m_BillingClient");
			GooglePurchaseService.NativeFieldInfoPtr_m_GooglePurchaseCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, "m_GooglePurchaseCallback");
			GooglePurchaseService.NativeFieldInfoPtr_m_QuerySkuDetailsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, "m_QuerySkuDetailsService");
			GooglePurchaseService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGooglePurchaseCallback_IQuerySkuDetailsService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663368);
			GooglePurchaseService.NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663369);
			GooglePurchaseService.NativeMethodInfoPtr_OnQuerySkuDetailsResponse_Private_Void_List_1_AndroidJavaObject_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663370);
			GooglePurchaseService.NativeMethodInfoPtr_ValidateQuerySkuDetailsResponseParams_Private_Boolean_List_1_AndroidJavaObject_ProductDefinition_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663371);
			GooglePurchaseService.NativeMethodInfoPtr_ValidateSkus_Private_Boolean_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663372);
			GooglePurchaseService.NativeMethodInfoPtr_VerifyAndWarnIfMoreThanOneSku_Private_Static_Void_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663373);
			GooglePurchaseService.NativeMethodInfoPtr_PurchaseFailedSkuNotFound_Private_Void_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663374);
			GooglePurchaseService.NativeMethodInfoPtr_ValidateOldProduct_Private_Boolean_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663375);
			GooglePurchaseService.NativeMethodInfoPtr_PurchaseFailedInvalidOldProduct_Private_Void_ProductDefinition_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663376);
			GooglePurchaseService.NativeMethodInfoPtr_LaunchGoogleBillingFlow_Private_Void_AndroidJavaObject_Product_Nullable_1_GooglePlayProrationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663377);
			GooglePurchaseService.NativeMethodInfoPtr_HandleBillingFlowResult_Private_Void_IGoogleBillingResult_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, 100663378);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePurchaseService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00006278 File Offset: 0x00004478
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x000062AC File Offset: 0x000044AC
		public unsafe IGoogleBillingClient m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000062D4 File Offset: 0x000044D4
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00006308 File Offset: 0x00004508
		public unsafe IGooglePurchaseCallback m_GooglePurchaseCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.NativeFieldInfoPtr_m_GooglePurchaseCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchaseCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.NativeFieldInfoPtr_m_GooglePurchaseCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006330 File Offset: 0x00004530
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00006364 File Offset: 0x00004564
		public unsafe IQuerySkuDetailsService m_QuerySkuDetailsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.NativeFieldInfoPtr_m_QuerySkuDetailsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IQuerySkuDetailsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.NativeFieldInfoPtr_m_QuerySkuDetailsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePurchaseCallback;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_m_QuerySkuDetailsService;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGooglePurchaseCallback_IQuerySkuDetailsService_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Final_New_Void_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_OnQuerySkuDetailsResponse_Private_Void_List_1_AndroidJavaObject_ProductDefinition_Product_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_ValidateQuerySkuDetailsResponseParams_Private_Boolean_List_1_AndroidJavaObject_ProductDefinition_Product_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_ValidateSkus_Private_Boolean_List_1_AndroidJavaObject_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_VerifyAndWarnIfMoreThanOneSku_Private_Static_Void_List_1_AndroidJavaObject_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_PurchaseFailedSkuNotFound_Private_Void_ProductDefinition_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_ValidateOldProduct_Private_Boolean_Product_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_PurchaseFailedInvalidOldProduct_Private_Void_ProductDefinition_Product_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_LaunchGoogleBillingFlow_Private_Void_AndroidJavaObject_Product_Nullable_1_GooglePlayProrationMode_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_HandleBillingFlowResult_Private_Void_IGoogleBillingResult_AndroidJavaObject_0;

		// Token: 0x0200001A RID: 26
		[ObfuscatedName("UnityEngine.Purchasing.GooglePurchaseService/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique : Object
		{
			// Token: 0x060000F6 RID: 246 RVA: 0x0000638C File Offset: 0x0000458C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000F7 RID: 247 RVA: 0x000063D8 File Offset: 0x000045D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062324, XrefRangeEnd = 1062329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Purchase_b__0(List<AndroidJavaObject> skus)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_List_1_AndroidJavaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000F8 RID: 248 RVA: 0x00006434 File Offset: 0x00004634
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique()
			{
				Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePurchaseService>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr);
				GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_field_Public_GooglePurchaseService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr, "<>4__this");
				GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr, "product");
				GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_oldProduct = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr, "oldProduct");
				GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_desiredProrationMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr, "desiredProrationMode");
				GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr, 100663379);
				GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_List_1_AndroidJavaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique>.NativeClassPtr, 100663380);
			}

			// Token: 0x060000F9 RID: 249 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000FA RID: 250 RVA: 0x000064D8 File Offset: 0x000046D8
			// (set) Token: 0x060000FB RID: 251 RVA: 0x0000650C File Offset: 0x0000470C
			public unsafe GooglePurchaseService field_Public_GooglePurchaseService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_field_Public_GooglePurchaseService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePurchaseService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_field_Public_GooglePurchaseService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000FC RID: 252 RVA: 0x00006534 File Offset: 0x00004734
			// (set) Token: 0x060000FD RID: 253 RVA: 0x00006568 File Offset: 0x00004768
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000FE RID: 254 RVA: 0x00006590 File Offset: 0x00004790
			// (set) Token: 0x060000FF RID: 255 RVA: 0x000065C4 File Offset: 0x000047C4
			public unsafe Product oldProduct
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_oldProduct);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Product>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_oldProduct), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003F RID: 63
			// (get) Token: 0x06000100 RID: 256 RVA: 0x000065EC File Offset: 0x000047EC
			// (set) Token: 0x06000101 RID: 257 RVA: 0x0000661E File Offset: 0x0000481E
			public Nullable<GooglePlayProrationMode> desiredProrationMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_desiredProrationMode);
					return new Nullable<GooglePlayProrationMode>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<GooglePlayProrationMode>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseService.ObjectCompilerGeneratedNPrivateSealedGoPrprolPrNu1deGoUnique.NativeFieldInfoPtr_desiredProrationMode), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<GooglePlayProrationMode>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePurchaseService_0;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeFieldInfoPtr_oldProduct;

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeFieldInfoPtr_desiredProrationMode;

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400008F RID: 143
			private static readonly IntPtr NativeMethodInfoPtr__Purchase_b__0_Internal_Void_List_1_AndroidJavaObject_0;
		}
	}
}
