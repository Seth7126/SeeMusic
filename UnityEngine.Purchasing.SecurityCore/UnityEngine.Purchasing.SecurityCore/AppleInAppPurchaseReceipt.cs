using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Security
{
	// Token: 0x02000003 RID: 3
	public class AppleInAppPurchaseReceipt : Object
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020F0 File Offset: 0x000002F0
		public unsafe virtual string productID
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_productID_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000213C File Offset: 0x0000033C
		public unsafe virtual string transactionID
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_transactionID_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002188 File Offset: 0x00000388
		public unsafe string originalTransactionIdentifier
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_originalTransactionIdentifier_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000021D4 File Offset: 0x000003D4
		public unsafe virtual DateTime purchaseDate
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_purchaseDate_Public_Virtual_Final_New_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002224 File Offset: 0x00000424
		public unsafe DateTime subscriptionExpirationDate
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_subscriptionExpirationDate_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002274 File Offset: 0x00000474
		public unsafe DateTime cancellationDate
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_cancellationDate_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000022C4 File Offset: 0x000004C4
		public unsafe int isFreeTrial
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_isFreeTrial_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002314 File Offset: 0x00000514
		public unsafe int productType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_productType_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002364 File Offset: 0x00000564
		public unsafe int isIntroductoryPricePeriod
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_isIntroductoryPricePeriod_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023B4 File Offset: 0x000005B4
		// Note: this type is marked as 'beforefieldinit'.
		static AppleInAppPurchaseReceipt()
		{
			Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.SecurityCore.dll", "UnityEngine.Purchasing.Security", "AppleInAppPurchaseReceipt");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr);
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<productID>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<transactionID>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<originalTransactionIdentifier>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<purchaseDate>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<subscriptionExpirationDate>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<cancellationDate>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<isFreeTrial>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<productType>k__BackingField");
			AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, "<isIntroductoryPricePeriod>k__BackingField");
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_productID_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663297);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_transactionID_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663298);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_originalTransactionIdentifier_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663299);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_purchaseDate_Public_Virtual_Final_New_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663300);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_subscriptionExpirationDate_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663301);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_cancellationDate_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663302);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_isFreeTrial_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663303);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_productType_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663304);
			AppleInAppPurchaseReceipt.NativeMethodInfoPtr_get_isIntroductoryPricePeriod_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppleInAppPurchaseReceipt>.NativeClassPtr, 100663305);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002089 File Offset: 0x00000289
		public AppleInAppPurchaseReceipt(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000010 RID: 16 RVA: 0x0000254C File Offset: 0x0000074C
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00002575 File Offset: 0x00000775
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000012 RID: 18 RVA: 0x0000259C File Offset: 0x0000079C
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000025C5 File Offset: 0x000007C5
		public unsafe string field_Private_String_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_1);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000025EC File Offset: 0x000007EC
		// (set) Token: 0x06000015 RID: 21 RVA: 0x00002615 File Offset: 0x00000815
		public unsafe string field_Private_String_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000016 RID: 22 RVA: 0x0000263C File Offset: 0x0000083C
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002664 File Offset: 0x00000864
		public unsafe DateTime field_Private_DateTime_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_0)) = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002688 File Offset: 0x00000888
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000026B0 File Offset: 0x000008B0
		public unsafe DateTime field_Private_DateTime_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_1)) = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000026D4 File Offset: 0x000008D4
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000026FC File Offset: 0x000008FC
		public unsafe DateTime field_Private_DateTime_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_DateTime_2)) = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002720 File Offset: 0x00000920
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002748 File Offset: 0x00000948
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000276C File Offset: 0x0000096C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002794 File Offset: 0x00000994
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000027B8 File Offset: 0x000009B8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000027E0 File Offset: 0x000009E0
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppleInAppPurchaseReceipt.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DateTime_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DateTime_1;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DateTime_2;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_get_productID_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_get_transactionID_Public_Virtual_Final_New_get_String_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_get_originalTransactionIdentifier_Public_get_String_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_get_purchaseDate_Public_Virtual_Final_New_get_DateTime_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_get_subscriptionExpirationDate_Public_get_DateTime_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_get_cancellationDate_Public_get_DateTime_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_get_isFreeTrial_Public_get_Int32_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_productType_Public_get_Int32_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_isIntroductoryPricePeriod_Public_get_Int32_0;
	}
}
