using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000A3 RID: 163
	[Serializable]
	public class ProductCatalogItem : Object
	{
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
		public unsafe IList<ProductCatalogPayout> Payouts
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogItem.NativeMethodInfoPtr_get_Payouts_Public_get_IList_1_ProductCatalogPayout_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<ProductCatalogPayout>>(intPtr3) : null;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0001D810 File Offset: 0x0001BA10
		public unsafe ICollection<StoreID> allStoreIDs
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogItem.NativeMethodInfoPtr_get_allStoreIDs_Public_get_ICollection_1_StoreID_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<StoreID>>(intPtr3) : null;
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001D868 File Offset: 0x0001BA68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067667, XrefRangeEnd = 1067704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProductCatalogItem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001D8B4 File Offset: 0x0001BAB4
		// Note: this type is marked as 'beforefieldinit'.
		static ProductCatalogItem()
		{
			Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ProductCatalogItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr);
			ProductCatalogItem.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "id");
			ProductCatalogItem.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "type");
			ProductCatalogItem.NativeFieldInfoPtr_storeIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "storeIDs");
			ProductCatalogItem.NativeFieldInfoPtr_defaultDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "defaultDescription");
			ProductCatalogItem.NativeFieldInfoPtr_googlePrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "googlePrice");
			ProductCatalogItem.NativeFieldInfoPtr_descriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "descriptions");
			ProductCatalogItem.NativeFieldInfoPtr_udpPrice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "udpPrice");
			ProductCatalogItem.NativeFieldInfoPtr_payouts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, "payouts");
			ProductCatalogItem.NativeMethodInfoPtr_get_Payouts_Public_get_IList_1_ProductCatalogPayout_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, 100663875);
			ProductCatalogItem.NativeMethodInfoPtr_get_allStoreIDs_Public_get_ICollection_1_StoreID_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, 100663876);
			ProductCatalogItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogItem>.NativeClassPtr, 100663877);
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00002510 File Offset: 0x00000710
		public ProductCatalogItem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0001D9C0 File Offset: 0x0001BBC0
		// (set) Token: 0x06000638 RID: 1592 RVA: 0x0001D9E9 File Offset: 0x0001BBE9
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001DA10 File Offset: 0x0001BC10
		// (set) Token: 0x0600063A RID: 1594 RVA: 0x0001DA38 File Offset: 0x0001BC38
		public unsafe ProductType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001DA5C File Offset: 0x0001BC5C
		// (set) Token: 0x0600063C RID: 1596 RVA: 0x0001DA90 File Offset: 0x0001BC90
		public unsafe List<StoreID> storeIDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_storeIDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StoreID>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_storeIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001DAB8 File Offset: 0x0001BCB8
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0001DAEC File Offset: 0x0001BCEC
		public unsafe LocalizedProductDescription defaultDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_defaultDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedProductDescription>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_defaultDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0001DB14 File Offset: 0x0001BD14
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0001DB48 File Offset: 0x0001BD48
		public unsafe Price googlePrice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_googlePrice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Price>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_googlePrice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0001DB70 File Offset: 0x0001BD70
		// (set) Token: 0x06000642 RID: 1602 RVA: 0x0001DBA4 File Offset: 0x0001BDA4
		public unsafe List<LocalizedProductDescription> descriptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_descriptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LocalizedProductDescription>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_descriptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001DBCC File Offset: 0x0001BDCC
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x0001DC00 File Offset: 0x0001BE00
		public unsafe Price udpPrice
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_udpPrice);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Price>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_udpPrice), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0001DC28 File Offset: 0x0001BE28
		// (set) Token: 0x06000646 RID: 1606 RVA: 0x0001DC5C File Offset: 0x0001BE5C
		public unsafe List<ProductCatalogPayout> payouts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_payouts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProductCatalogPayout>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogItem.NativeFieldInfoPtr_payouts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeFieldInfoPtr_storeIDs;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeFieldInfoPtr_defaultDescription;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeFieldInfoPtr_googlePrice;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeFieldInfoPtr_descriptions;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_udpPrice;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeFieldInfoPtr_payouts;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_get_Payouts_Public_get_IList_1_ProductCatalogPayout_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_get_allStoreIDs_Public_get_ICollection_1_StoreID_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
