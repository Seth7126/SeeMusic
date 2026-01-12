using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Security;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000B0 RID: 176
	public class SubscriptionInfo : Object
	{
		// Token: 0x060006E0 RID: 1760 RVA: 0x0002087C File Offset: 0x0001EA7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1068781, RefRangeEnd = 1068784, XrefRangeStart = 1068618, XrefRangeEnd = 1068781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo(AppleInAppPurchaseReceipt r, string intro_json)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(intro_json);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr__ctor_Public_Void_AppleInAppPurchaseReceipt_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000208F8 File Offset: 0x0001EAF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068940, RefRangeEnd = 1068941, XrefRangeStart = 1068784, XrefRangeEnd = 1068940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo(string skuDetails, bool isAutoRenewing, DateTime purchaseDate, bool isFreeTrial, bool hasIntroductoryPriceTrial, bool purchaseHistorySupported, string updateMetadata)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(skuDetails);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAutoRenewing;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref purchaseDate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFreeTrial;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasIntroductoryPriceTrial;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref purchaseHistorySupported;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(updateMetadata);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_DateTime_Boolean_Boolean_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000209D4 File Offset: 0x0001EBD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068941, XrefRangeEnd = 1068949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SubscriptionInfo(string productId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00020A38 File Offset: 0x0001EC38
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime getPurchaseDate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_getPurchaseDate_Public_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00020A88 File Offset: 0x0001EC88
		[CallerCount(0)]
		public unsafe Result isExpired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_isExpired_Public_Result_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00020AD8 File Offset: 0x0001ECD8
		[CallerCount(0)]
		public unsafe Result isCancelled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_isCancelled_Public_Result_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00020B28 File Offset: 0x0001ED28
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime getExpireDate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_getExpireDate_Public_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00020B78 File Offset: 0x0001ED78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1068951, RefRangeEnd = 1068953, XrefRangeStart = 1068949, XrefRangeEnd = 1068951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime nextBillingDate(DateTime billing_begin_date, TimeSpanUnits units)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref billing_begin_date;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(units);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_nextBillingDate_Private_DateTime_DateTime_TimeSpanUnits_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00020BF4 File Offset: 0x0001EDF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1068953, XrefRangeEnd = 1068968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan accumulateIntroductoryDuration(TimeSpanUnits units, long cycles)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(units);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cycles;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_accumulateIntroductoryDuration_Private_TimeSpan_TimeSpanUnits_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00020C70 File Offset: 0x0001EE70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1068976, RefRangeEnd = 1068977, XrefRangeStart = 1068968, XrefRangeEnd = 1068976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan computePeriodTimeSpan(TimeSpanUnits units)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(units);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_computePeriodTimeSpan_Private_TimeSpan_TimeSpanUnits_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00020CD8 File Offset: 0x0001EED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1069011, RefRangeEnd = 1069012, XrefRangeStart = 1068977, XrefRangeEnd = 1069011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double computeExtraTime(string metadata, double new_sku_period_in_seconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(metadata);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref new_sku_period_in_seconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_computeExtraTime_Private_Double_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00020D54 File Offset: 0x0001EF54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1069020, RefRangeEnd = 1069023, XrefRangeStart = 1069012, XrefRangeEnd = 1069020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan parseTimeSpan(string period_string)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(period_string);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_parseTimeSpan_Private_TimeSpan_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00020DBC File Offset: 0x0001EFBC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1069035, RefRangeEnd = 1069039, XrefRangeStart = 1069023, XrefRangeEnd = 1069035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpanUnits parsePeriodTimeSpanUnits(string time_span)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(time_span);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubscriptionInfo.NativeMethodInfoPtr_parsePeriodTimeSpanUnits_Private_TimeSpanUnits_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeSpanUnits>(intPtr3) : null;
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00020E2C File Offset: 0x0001F02C
		// Note: this type is marked as 'beforefieldinit'.
		static SubscriptionInfo()
		{
			Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "SubscriptionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr);
			SubscriptionInfo.NativeFieldInfoPtr_is_subscribed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "is_subscribed");
			SubscriptionInfo.NativeFieldInfoPtr_is_expired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "is_expired");
			SubscriptionInfo.NativeFieldInfoPtr_is_cancelled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "is_cancelled");
			SubscriptionInfo.NativeFieldInfoPtr_is_free_trial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "is_free_trial");
			SubscriptionInfo.NativeFieldInfoPtr_is_auto_renewing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "is_auto_renewing");
			SubscriptionInfo.NativeFieldInfoPtr_is_introductory_price_period = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "is_introductory_price_period");
			SubscriptionInfo.NativeFieldInfoPtr_productId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "productId");
			SubscriptionInfo.NativeFieldInfoPtr_purchaseDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "purchaseDate");
			SubscriptionInfo.NativeFieldInfoPtr_subscriptionExpireDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "subscriptionExpireDate");
			SubscriptionInfo.NativeFieldInfoPtr_subscriptionCancelDate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "subscriptionCancelDate");
			SubscriptionInfo.NativeFieldInfoPtr_remainedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "remainedTime");
			SubscriptionInfo.NativeFieldInfoPtr_introductory_price = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "introductory_price");
			SubscriptionInfo.NativeFieldInfoPtr_introductory_price_period = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "introductory_price_period");
			SubscriptionInfo.NativeFieldInfoPtr_introductory_price_cycles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "introductory_price_cycles");
			SubscriptionInfo.NativeFieldInfoPtr_freeTrialPeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "freeTrialPeriod");
			SubscriptionInfo.NativeFieldInfoPtr_subscriptionPeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "subscriptionPeriod");
			SubscriptionInfo.NativeFieldInfoPtr_free_trial_period_string = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "free_trial_period_string");
			SubscriptionInfo.NativeFieldInfoPtr_sku_details = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, "sku_details");
			SubscriptionInfo.NativeMethodInfoPtr__ctor_Public_Void_AppleInAppPurchaseReceipt_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663946);
			SubscriptionInfo.NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_DateTime_Boolean_Boolean_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663947);
			SubscriptionInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663948);
			SubscriptionInfo.NativeMethodInfoPtr_getPurchaseDate_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663949);
			SubscriptionInfo.NativeMethodInfoPtr_isExpired_Public_Result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663950);
			SubscriptionInfo.NativeMethodInfoPtr_isCancelled_Public_Result_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663951);
			SubscriptionInfo.NativeMethodInfoPtr_getExpireDate_Public_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663952);
			SubscriptionInfo.NativeMethodInfoPtr_nextBillingDate_Private_DateTime_DateTime_TimeSpanUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663953);
			SubscriptionInfo.NativeMethodInfoPtr_accumulateIntroductoryDuration_Private_TimeSpan_TimeSpanUnits_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663954);
			SubscriptionInfo.NativeMethodInfoPtr_computePeriodTimeSpan_Private_TimeSpan_TimeSpanUnits_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663955);
			SubscriptionInfo.NativeMethodInfoPtr_computeExtraTime_Private_Double_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663956);
			SubscriptionInfo.NativeMethodInfoPtr_parseTimeSpan_Private_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663957);
			SubscriptionInfo.NativeMethodInfoPtr_parsePeriodTimeSpanUnits_Private_TimeSpanUnits_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubscriptionInfo>.NativeClassPtr, 100663958);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00002510 File Offset: 0x00000710
		public SubscriptionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x000210C8 File Offset: 0x0001F2C8
		// (set) Token: 0x060006F0 RID: 1776 RVA: 0x000210F0 File Offset: 0x0001F2F0
		public unsafe Result is_subscribed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_subscribed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_subscribed)) = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060006F1 RID: 1777 RVA: 0x00021114 File Offset: 0x0001F314
		// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0002113C File Offset: 0x0001F33C
		public unsafe Result is_expired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_expired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_expired)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060006F3 RID: 1779 RVA: 0x00021160 File Offset: 0x0001F360
		// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00021188 File Offset: 0x0001F388
		public unsafe Result is_cancelled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_cancelled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_cancelled)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060006F5 RID: 1781 RVA: 0x000211AC File Offset: 0x0001F3AC
		// (set) Token: 0x060006F6 RID: 1782 RVA: 0x000211D4 File Offset: 0x0001F3D4
		public unsafe Result is_free_trial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_free_trial);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_free_trial)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x000211F8 File Offset: 0x0001F3F8
		// (set) Token: 0x060006F8 RID: 1784 RVA: 0x00021220 File Offset: 0x0001F420
		public unsafe Result is_auto_renewing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_auto_renewing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_auto_renewing)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x00021244 File Offset: 0x0001F444
		// (set) Token: 0x060006FA RID: 1786 RVA: 0x0002126C File Offset: 0x0001F46C
		public unsafe Result is_introductory_price_period
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_introductory_price_period);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_is_introductory_price_period)) = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x00021290 File Offset: 0x0001F490
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x000212B9 File Offset: 0x0001F4B9
		public unsafe string productId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_productId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_productId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x000212E0 File Offset: 0x0001F4E0
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x00021308 File Offset: 0x0001F508
		public unsafe DateTime purchaseDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_purchaseDate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_purchaseDate)) = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0002132C File Offset: 0x0001F52C
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x00021354 File Offset: 0x0001F554
		public unsafe DateTime subscriptionExpireDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_subscriptionExpireDate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_subscriptionExpireDate)) = value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00021378 File Offset: 0x0001F578
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x000213A0 File Offset: 0x0001F5A0
		public unsafe DateTime subscriptionCancelDate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_subscriptionCancelDate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_subscriptionCancelDate)) = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x000213C4 File Offset: 0x0001F5C4
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x000213EC File Offset: 0x0001F5EC
		public unsafe TimeSpan remainedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_remainedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_remainedTime)) = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00021410 File Offset: 0x0001F610
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x00021439 File Offset: 0x0001F639
		public unsafe string introductory_price
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_introductory_price);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_introductory_price), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00021460 File Offset: 0x0001F660
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x00021488 File Offset: 0x0001F688
		public unsafe TimeSpan introductory_price_period
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_introductory_price_period);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_introductory_price_period)) = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x000214AC File Offset: 0x0001F6AC
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x000214D4 File Offset: 0x0001F6D4
		public unsafe long introductory_price_cycles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_introductory_price_cycles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_introductory_price_cycles)) = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x000214F8 File Offset: 0x0001F6F8
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00021520 File Offset: 0x0001F720
		public unsafe TimeSpan freeTrialPeriod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_freeTrialPeriod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_freeTrialPeriod)) = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00021544 File Offset: 0x0001F744
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x0002156C File Offset: 0x0001F76C
		public unsafe TimeSpan subscriptionPeriod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_subscriptionPeriod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_subscriptionPeriod)) = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00021590 File Offset: 0x0001F790
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x000215B9 File Offset: 0x0001F7B9
		public unsafe string free_trial_period_string
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_free_trial_period_string);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_free_trial_period_string), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x000215E0 File Offset: 0x0001F7E0
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00021609 File Offset: 0x0001F809
		public unsafe string sku_details
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_sku_details);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SubscriptionInfo.NativeFieldInfoPtr_sku_details), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000473 RID: 1139
		private static readonly IntPtr NativeFieldInfoPtr_is_subscribed;

		// Token: 0x04000474 RID: 1140
		private static readonly IntPtr NativeFieldInfoPtr_is_expired;

		// Token: 0x04000475 RID: 1141
		private static readonly IntPtr NativeFieldInfoPtr_is_cancelled;

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeFieldInfoPtr_is_free_trial;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeFieldInfoPtr_is_auto_renewing;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeFieldInfoPtr_is_introductory_price_period;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeFieldInfoPtr_productId;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeFieldInfoPtr_purchaseDate;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeFieldInfoPtr_subscriptionExpireDate;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeFieldInfoPtr_subscriptionCancelDate;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeFieldInfoPtr_remainedTime;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeFieldInfoPtr_introductory_price;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeFieldInfoPtr_introductory_price_period;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeFieldInfoPtr_introductory_price_cycles;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeFieldInfoPtr_freeTrialPeriod;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeFieldInfoPtr_subscriptionPeriod;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeFieldInfoPtr_free_trial_period_string;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeFieldInfoPtr_sku_details;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AppleInAppPurchaseReceipt_String_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Boolean_DateTime_Boolean_Boolean_Boolean_String_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_getPurchaseDate_Public_DateTime_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_isExpired_Public_Result_0;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_isCancelled_Public_Result_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr_getExpireDate_Public_DateTime_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_nextBillingDate_Private_DateTime_DateTime_TimeSpanUnits_0;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_accumulateIntroductoryDuration_Private_TimeSpan_TimeSpanUnits_Int64_0;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeMethodInfoPtr_computePeriodTimeSpan_Private_TimeSpan_TimeSpanUnits_0;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeMethodInfoPtr_computeExtraTime_Private_Double_String_Double_0;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeMethodInfoPtr_parseTimeSpan_Private_TimeSpan_String_0;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_parsePeriodTimeSpanUnits_Private_TimeSpanUnits_String_0;
	}
}
