using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000006 RID: 6
	public class AnalyticsClient : Object
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000025D0 File Offset: 0x000007D0
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AnalyticsClient(IAnalyticsAdapter analytics, IAnalyticsAdapter legacyAnalytics)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(analytics);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(legacyAnalytics);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsClient.NativeMethodInfoPtr__ctor_Public_Void_IAnalyticsAdapter_IAnalyticsAdapter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000264C File Offset: 0x0000084C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157984, XrefRangeEnd = 1157989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseSucceeded(Product product)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsClient.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_Product_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000026A8 File Offset: 0x000008A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157989, XrefRangeEnd = 1157994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnPurchaseFailed(Product product, PurchaseFailureDescription description)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(description);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsClient.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000271C File Offset: 0x0000091C
		// Note: this type is marked as 'beforefieldinit'.
		static AnalyticsClient()
		{
			Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "AnalyticsClient");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr);
			AnalyticsClient.NativeFieldInfoPtr_m_Analytics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr, "m_Analytics");
			AnalyticsClient.NativeFieldInfoPtr_m_LegacyAnalytics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr, "m_LegacyAnalytics");
			AnalyticsClient.NativeMethodInfoPtr__ctor_Public_Void_IAnalyticsAdapter_IAnalyticsAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr, 100663305);
			AnalyticsClient.NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_Product_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr, 100663306);
			AnalyticsClient.NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsClient>.NativeClassPtr, 100663307);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000027B0 File Offset: 0x000009B0
		public AnalyticsClient(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000027BC File Offset: 0x000009BC
		// (set) Token: 0x0600001B RID: 27 RVA: 0x000027F0 File Offset: 0x000009F0
		public unsafe IAnalyticsAdapter m_Analytics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsClient.NativeFieldInfoPtr_m_Analytics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsClient.NativeFieldInfoPtr_m_Analytics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002818 File Offset: 0x00000A18
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000284C File Offset: 0x00000A4C
		public unsafe IAnalyticsAdapter m_LegacyAnalytics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsClient.NativeFieldInfoPtr_m_LegacyAnalytics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AnalyticsClient.NativeFieldInfoPtr_m_LegacyAnalytics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_m_Analytics;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_m_LegacyAnalytics;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IAnalyticsAdapter_IAnalyticsAdapter_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseSucceeded_Public_Virtual_Final_New_Void_Product_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseFailed_Public_Virtual_Final_New_Void_Product_PurchaseFailureDescription_0;
	}
}
