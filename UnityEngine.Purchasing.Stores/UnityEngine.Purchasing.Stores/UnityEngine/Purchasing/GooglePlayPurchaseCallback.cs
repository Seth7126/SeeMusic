using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Uniject;
using UnityEngine.Purchasing.Extension;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200003C RID: 60
	public class GooglePlayPurchaseCallback : Object
	{
		// Token: 0x06000263 RID: 611 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 608822, RefRangeEnd = 608823, XrefRangeStart = 608822, XrefRangeEnd = 608823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePlayPurchaseCallback(IUtil util)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(util);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr__ctor_Public_Void_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C914 File Offset: 0x0000AB14
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetStoreCallback(IStoreCallback storeCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storeCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000C970 File Offset: 0x0000AB70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetStoreConfiguration(IGooglePlayConfigurationInternal configuration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(configuration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr_SetStoreConfiguration_Public_Virtual_Final_New_Void_IGooglePlayConfigurationInternal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000C9CC File Offset: 0x0000ABCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063721, XrefRangeEnd = 1063729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseSuccessful(IGooglePurchase purchase, string receipt, string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr_OnPurchaseSuccessful_Public_Virtual_Final_New_Void_IGooglePurchase_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CA58 File Offset: 0x0000AC58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063729, XrefRangeEnd = 1063732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(PurchaseFailureDescription purchaseFailureDescription)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchaseFailureDescription);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063732, XrefRangeEnd = 1063750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void NotifyDeferredPurchase(IGooglePurchase purchase, string receipt, string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(receipt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Virtual_Final_New_Void_IGooglePurchase_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CB40 File Offset: 0x0000AD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063750, XrefRangeEnd = 1063766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void NotifyDeferredProrationUpgradeDowngradeSubscription(string sku)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePlayPurchaseCallback()
		{
			Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GooglePlayPurchaseCallback");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr);
			GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_StoreCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, "m_StoreCallback");
			GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_GooglePlayConfigurationInternal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, "m_GooglePlayConfigurationInternal");
			GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, "m_Util");
			GooglePlayPurchaseCallback.NativeMethodInfoPtr__ctor_Public_Void_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663501);
			GooglePlayPurchaseCallback.NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663502);
			GooglePlayPurchaseCallback.NativeMethodInfoPtr_SetStoreConfiguration_Public_Virtual_Final_New_Void_IGooglePlayConfigurationInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663503);
			GooglePlayPurchaseCallback.NativeMethodInfoPtr_OnPurchaseSuccessful_Public_Virtual_Final_New_Void_IGooglePurchase_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663504);
			GooglePlayPurchaseCallback.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663505);
			GooglePlayPurchaseCallback.NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Virtual_Final_New_Void_IGooglePurchase_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663506);
			GooglePlayPurchaseCallback.NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, 100663507);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePlayPurchaseCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000CC94 File Offset: 0x0000AE94
		// (set) Token: 0x0600026D RID: 621 RVA: 0x0000CCC8 File Offset: 0x0000AEC8
		public unsafe IStoreCallback m_StoreCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_StoreCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_StoreCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000CD24 File Offset: 0x0000AF24
		public unsafe IGooglePlayConfigurationInternal m_GooglePlayConfigurationInternal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_GooglePlayConfigurationInternal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePlayConfigurationInternal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_GooglePlayConfigurationInternal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000CD80 File Offset: 0x0000AF80
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeFieldInfoPtr_m_StoreCallback;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeFieldInfoPtr_m_GooglePlayConfigurationInternal;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IUtil_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreCallback_Public_Virtual_Final_New_Void_IStoreCallback_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_SetStoreConfiguration_Public_Virtual_Final_New_Void_IGooglePlayConfigurationInternal_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSuccessful_Public_Virtual_Final_New_Void_IGooglePurchase_String_String_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_PurchaseFailureDescription_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredPurchase_Public_Virtual_Final_New_Void_IGooglePurchase_String_String_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_NotifyDeferredProrationUpgradeDowngradeSubscription_Public_Virtual_Final_New_Void_String_0;

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayPurchaseCallback/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique : Object
		{
			// Token: 0x06000272 RID: 626 RVA: 0x0000CDA8 File Offset: 0x0000AFA8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000273 RID: 627 RVA: 0x0000CDF4 File Offset: 0x0000AFF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063715, XrefRangeEnd = 1063718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _NotifyDeferredPurchase_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeMethodInfoPtr__NotifyDeferredPurchase_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000274 RID: 628 RVA: 0x0000CE38 File Offset: 0x0000B038
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique()
			{
				Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr);
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr, "<>4__this");
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_purchase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr, "purchase");
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_receipt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr, "receipt");
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_purchaseToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr, "purchaseToken");
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr, 100663508);
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeMethodInfoPtr__NotifyDeferredPurchase_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique>.NativeClassPtr, 100663509);
			}

			// Token: 0x06000275 RID: 629 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x06000276 RID: 630 RVA: 0x0000CEDC File Offset: 0x0000B0DC
			// (set) Token: 0x06000277 RID: 631 RVA: 0x0000CF10 File Offset: 0x0000B110
			public unsafe GooglePlayPurchaseCallback field_Public_GooglePlayPurchaseCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePlayPurchaseCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000278 RID: 632 RVA: 0x0000CF38 File Offset: 0x0000B138
			// (set) Token: 0x06000279 RID: 633 RVA: 0x0000CF6C File Offset: 0x0000B16C
			public unsafe IGooglePurchase purchase
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_purchase);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_purchase), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600027A RID: 634 RVA: 0x0000CF94 File Offset: 0x0000B194
			// (set) Token: 0x0600027B RID: 635 RVA: 0x0000CFBD File Offset: 0x0000B1BD
			public unsafe string receipt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_receipt);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_receipt), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600027C RID: 636 RVA: 0x0000CFE4 File Offset: 0x0000B1E4
			// (set) Token: 0x0600027D RID: 637 RVA: 0x0000D00D File Offset: 0x0000B20D
			public unsafe string purchaseToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_purchaseToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoIGpuStreStpuUnique.NativeFieldInfoPtr_purchaseToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeFieldInfoPtr_purchase;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeFieldInfoPtr_receipt;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeFieldInfoPtr_purchaseToken;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeMethodInfoPtr__NotifyDeferredPurchase_b__0_Internal_Void_0;
		}

		// Token: 0x0200003E RID: 62
		[ObfuscatedName("UnityEngine.Purchasing.GooglePlayPurchaseCallback/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGoStskUnique : Object
		{
			// Token: 0x0600027E RID: 638 RVA: 0x0000D034 File Offset: 0x0000B234
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGoStskUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600027F RID: 639 RVA: 0x0000D080 File Offset: 0x0000B280
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063718, XrefRangeEnd = 1063721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _NotifyDeferredProrationUpgradeDowngradeSubscription_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeMethodInfoPtr__NotifyDeferredProrationUpgradeDowngradeSubscription_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000280 RID: 640 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGoStskUnique()
			{
				Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePlayPurchaseCallback>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr);
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr, "<>4__this");
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeFieldInfoPtr_sku = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr, "sku");
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr, 100663510);
				GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeMethodInfoPtr__NotifyDeferredProrationUpgradeDowngradeSubscription_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique>.NativeClassPtr, 100663511);
			}

			// Token: 0x06000281 RID: 641 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedGoStskUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x06000282 RID: 642 RVA: 0x0000D140 File Offset: 0x0000B340
			// (set) Token: 0x06000283 RID: 643 RVA: 0x0000D174 File Offset: 0x0000B374
			public unsafe GooglePlayPurchaseCallback field_Public_GooglePlayPurchaseCallback_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GooglePlayPurchaseCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000284 RID: 644 RVA: 0x0000D19C File Offset: 0x0000B39C
			// (set) Token: 0x06000285 RID: 645 RVA: 0x0000D1C5 File Offset: 0x0000B3C5
			public unsafe string sku
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeFieldInfoPtr_sku);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePlayPurchaseCallback.ObjectCompilerGeneratedNPrivateSealedGoStskUnique.NativeFieldInfoPtr_sku), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GooglePlayPurchaseCallback_0;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr_sku;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeMethodInfoPtr__NotifyDeferredProrationUpgradeDowngradeSubscription_b__0_Internal_Void_0;
		}
	}
}
