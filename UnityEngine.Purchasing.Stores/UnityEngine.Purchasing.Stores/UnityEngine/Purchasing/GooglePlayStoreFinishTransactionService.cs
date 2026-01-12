using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000054 RID: 84
	public class GooglePlayStoreFinishTransactionService : Object
	{
		// Token: 0x0600034A RID: 842 RVA: 0x00010A68 File Offset: 0x0000EC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064275, XrefRangeEnd = 1064285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePlayStoreFinishTransactionService(IGooglePlayStoreService googlePlayStoreService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00010ACC File Offset: 0x0000ECCC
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00010B28 File Offset: 0x0000ED28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064285, XrefRangeEnd = 1064300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FinishTransaction(ProductDefinition product, string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00010B9C File Offset: 0x0000ED9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1064339, RefRangeEnd = 1064340, XrefRangeStart = 1064300, XrefRangeEnd = 1064339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleFinishTransaction(ProductDefinition product, IGoogleBillingResult billingResult, IGooglePurchase purchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_HandleFinishTransaction_Private_Void_ProductDefinition_IGoogleBillingResult_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00010C28 File Offset: 0x0000EE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064340, XrefRangeEnd = 1064352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CallPurchaseSucceededUpdateReceipt(IGooglePurchase googlePurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_CallPurchaseSucceededUpdateReceipt_Private_Void_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00010C84 File Offset: 0x0000EE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064352, XrefRangeEnd = 1064359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsResponseCodeInRecoverableState(IGoogleBillingResult billingResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_IsResponseCodeInRecoverableState_Private_Static_Boolean_IGoogleBillingResult_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00010CDC File Offset: 0x0000EEDC
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePlayStoreFinishTransactionService()
		{
			Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePlayStoreFinishTransactionService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr);
			GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_ProcessedPurchaseToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, "m_ProcessedPurchaseToken");
			GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_GooglePlayStoreService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, "m_GooglePlayStoreService");
			GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_StoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, "m_StoreCallback");
			GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_RetryCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, "m_RetryCount");
			GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, 100663591);
			GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, 100663592);
			GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, 100663593);
			GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_HandleFinishTransaction_Private_Void_ProductDefinition_IGoogleBillingResult_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, 100663594);
			GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_CallPurchaseSucceededUpdateReceipt_Private_Void_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, 100663595);
			GooglePlayStoreFinishTransactionService.NativeMethodInfoPtr_IsResponseCodeInRecoverableState_Private_Static_Boolean_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, 100663596);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePlayStoreFinishTransactionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00010DD4 File Offset: 0x0000EFD4
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00010E08 File Offset: 0x0000F008
		public unsafe HashSet<string> m_ProcessedPurchaseToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_ProcessedPurchaseToken);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_ProcessedPurchaseToken), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00010E30 File Offset: 0x0000F030
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00010E64 File Offset: 0x0000F064
		public unsafe IGooglePlayStoreService m_GooglePlayStoreService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_GooglePlayStoreService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_GooglePlayStoreService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00010E8C File Offset: 0x0000F08C
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00010EC0 File Offset: 0x0000F0C0
		public unsafe IStoreCallback m_StoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_StoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_StoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00010F10 File Offset: 0x0000F110
		public unsafe int m_RetryCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_RetryCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.NativeFieldInfoPtr_m_RetryCount)) = value;
			}
		}

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeFieldInfoPtr_m_ProcessedPurchaseToken;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreService;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreCallback;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeFieldInfoPtr_m_RetryCount;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_0;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_HandleFinishTransaction_Private_Void_ProductDefinition_IGoogleBillingResult_IGooglePurchase_0;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr_CallPurchaseSucceededUpdateReceipt_Private_Void_IGooglePurchase_0;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr_IsResponseCodeInRecoverableState_Private_Static_Boolean_IGoogleBillingResult_0;

		// Token: 0x02000055 RID: 85
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayStoreFinishTransactionService/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoPrprUnique : Object
		{
			// Token: 0x0600035A RID: 858 RVA: 0x00010F34 File Offset: 0x0000F134
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoPrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600035B RID: 859 RVA: 0x00010F80 File Offset: 0x0000F180
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1064274, XrefRangeEnd = 1064275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FinishTransaction_b__0(IGoogleBillingResult billingResult, IGooglePurchase googlePurchase)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingResult);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePurchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeMethodInfoPtr__FinishTransaction_b__0_Internal_Void_IGoogleBillingResult_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600035C RID: 860 RVA: 0x00010FF4 File Offset: 0x0000F1F4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoPrprUnique()
			{
				Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr);
				GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeFieldInfoPtr_field_Public_GooglePlayStoreFinishTransactionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr, "<>4__this");
				GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr, "product");
				GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr, 100663597);
				GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeMethodInfoPtr__FinishTransaction_b__0_Internal_Void_IGoogleBillingResult_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique>.NativeClassPtr, 100663598);
			}

			// Token: 0x0600035D RID: 861 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoPrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x0600035E RID: 862 RVA: 0x00011070 File Offset: 0x0000F270
			// (set) Token: 0x0600035F RID: 863 RVA: 0x000110A4 File Offset: 0x0000F2A4
			public unsafe GooglePlayStoreFinishTransactionService field_Public_GooglePlayStoreFinishTransactionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeFieldInfoPtr_field_Public_GooglePlayStoreFinishTransactionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePlayStoreFinishTransactionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeFieldInfoPtr_field_Public_GooglePlayStoreFinishTransactionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000360 RID: 864 RVA: 0x000110CC File Offset: 0x0000F2CC
			// (set) Token: 0x06000361 RID: 865 RVA: 0x00011100 File Offset: 0x0000F300
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayStoreFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedGoPrprUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001F9 RID: 505
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePlayStoreFinishTransactionService_0;

			// Token: 0x040001FA RID: 506
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x040001FB RID: 507
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001FC RID: 508
			private static readonly IntPtr NativeMethodInfoPtr__FinishTransaction_b__0_Internal_Void_IGoogleBillingResult_IGooglePurchase_0;
		}
	}
}
