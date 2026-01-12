using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000039 RID: 57
	public class GooglePlayConfiguration : Object
	{
		// Token: 0x06000245 RID: 581 RVA: 0x0000C078 File Offset: 0x0000A278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063680, XrefRangeEnd = 1063682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePlayConfiguration(IGooglePlayStoreService googlePlayStoreService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr__ctor_Public_Void_IGooglePlayStoreService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000C0DC File Offset: 0x0000A2DC
		[CallerCount(0)]
		public unsafe virtual void NotifyInitializationConnectionFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr_NotifyInitializationConnectionFailed_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000C120 File Offset: 0x0000A320
		[CallerCount(0)]
		public unsafe virtual void NotifyQueryProductDetailsFailed(int retryCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref retryCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Virtual_Final_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000C174 File Offset: 0x0000A374
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063682, XrefRangeEnd = 1063691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void NotifyDeferredProrationUpgradeDowngradeSubscription(IStoreCallback storeCallback, string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(productId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Virtual_Final_New_Void_IStoreCallback_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1063691, RefRangeEnd = 1063695, XrefRangeStart = 1063691, XrefRangeEnd = 1063691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsFetchPurchasesAtInitializeSkipped()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr_IsFetchPurchasesAtInitializeSkipped_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000C238 File Offset: 0x0000A438
		[CallerCount(0)]
		public unsafe virtual bool DoesRetrievePurchasesExcludeDeferred()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr_DoesRetrievePurchasesExcludeDeferred_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000C288 File Offset: 0x0000A488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063695, XrefRangeEnd = 1063712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void NotifyDeferredPurchase(IStoreCallback storeCallback, IGooglePurchase purchase, string receipt, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayConfiguration.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Virtual_Final_New_Void_IStoreCallback_IGooglePurchase_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000C32C File Offset: 0x0000A52C
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePlayConfiguration()
		{
			Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePlayConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr);
			GooglePlayConfiguration.NativeFieldInfoPtr_m_InitializationConnectionLister = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_InitializationConnectionLister");
			GooglePlayConfiguration.NativeFieldInfoPtr_m_GooglePlayStoreService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_GooglePlayStoreService");
			GooglePlayConfiguration.NativeFieldInfoPtr_m_DeferredPurchaseAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_DeferredPurchaseAction");
			GooglePlayConfiguration.NativeFieldInfoPtr_m_DeferredProrationUpgradeDowngradeSubscriptionAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_DeferredProrationUpgradeDowngradeSubscriptionAction");
			GooglePlayConfiguration.NativeFieldInfoPtr_m_QueryProductDetailsFailedListener = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_QueryProductDetailsFailedListener");
			GooglePlayConfiguration.NativeFieldInfoPtr_m_FetchPurchasesAtInitialize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_FetchPurchasesAtInitialize");
			GooglePlayConfiguration.NativeFieldInfoPtr_m_FetchPurchasesExcludeDeferred = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, "m_FetchPurchasesExcludeDeferred");
			GooglePlayConfiguration.NativeMethodInfoPtr__ctor_Public_Void_IGooglePlayStoreService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663491);
			GooglePlayConfiguration.NativeMethodInfoPtr_NotifyInitializationConnectionFailed_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663492);
			GooglePlayConfiguration.NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Virtual_Final_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663493);
			GooglePlayConfiguration.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Virtual_Final_New_Void_IStoreCallback_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663494);
			GooglePlayConfiguration.NativeMethodInfoPtr_IsFetchPurchasesAtInitializeSkipped_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663495);
			GooglePlayConfiguration.NativeMethodInfoPtr_DoesRetrievePurchasesExcludeDeferred_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663496);
			GooglePlayConfiguration.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Virtual_Final_New_Void_IStoreCallback_IGooglePurchase_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayConfiguration>.NativeClassPtr, 100663497);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePlayConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000C474 File Offset: 0x0000A674
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000C4A8 File Offset: 0x0000A6A8
		public unsafe Action m_InitializationConnectionLister
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_InitializationConnectionLister);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_InitializationConnectionLister), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000C4D0 File Offset: 0x0000A6D0
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000C504 File Offset: 0x0000A704
		public unsafe IGooglePlayStoreService m_GooglePlayStoreService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_GooglePlayStoreService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayStoreService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_GooglePlayStoreService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000C52C File Offset: 0x0000A72C
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000C560 File Offset: 0x0000A760
		public unsafe Action<Product> m_DeferredPurchaseAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_DeferredPurchaseAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_DeferredPurchaseAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000C588 File Offset: 0x0000A788
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0000C5BC File Offset: 0x0000A7BC
		public unsafe Action<Product> m_DeferredProrationUpgradeDowngradeSubscriptionAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_DeferredProrationUpgradeDowngradeSubscriptionAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_DeferredProrationUpgradeDowngradeSubscriptionAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0000C618 File Offset: 0x0000A818
		public unsafe Action<int> m_QueryProductDetailsFailedListener
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_QueryProductDetailsFailedListener);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_QueryProductDetailsFailedListener), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0000C640 File Offset: 0x0000A840
		// (set) Token: 0x06000259 RID: 601 RVA: 0x0000C668 File Offset: 0x0000A868
		public unsafe bool m_FetchPurchasesAtInitialize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_FetchPurchasesAtInitialize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_FetchPurchasesAtInitialize)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600025A RID: 602 RVA: 0x0000C68C File Offset: 0x0000A88C
		// (set) Token: 0x0600025B RID: 603 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		public unsafe bool m_FetchPurchasesExcludeDeferred
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_FetchPurchasesExcludeDeferred);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayConfiguration.NativeFieldInfoPtr_m_FetchPurchasesExcludeDeferred)) = value;
			}
		}

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeFieldInfoPtr_m_InitializationConnectionLister;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayStoreService;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredPurchaseAction;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredProrationUpgradeDowngradeSubscriptionAction;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_m_QueryProductDetailsFailedListener;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_m_FetchPurchasesAtInitialize;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_m_FetchPurchasesExcludeDeferred;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IGooglePlayStoreService_0;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_NotifyInitializationConnectionFailed_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_NotifyQueryProductDetailsFailed_Public_Virtual_Final_New_Void_Int32_0;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Virtual_Final_New_Void_IStoreCallback_String_0;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeMethodInfoPtr_IsFetchPurchasesAtInitializeSkipped_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr_DoesRetrievePurchasesExcludeDeferred_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Virtual_Final_New_Void_IStoreCallback_IGooglePurchase_String_String_0;
	}
}
