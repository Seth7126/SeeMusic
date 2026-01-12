using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000A1 RID: 161
	[Serializable]
	public class ProductCatalogPayout : Object
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0001D418 File Offset: 0x0001B618
		public unsafe string typeString
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogPayout.NativeMethodInfoPtr_get_typeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001D464 File Offset: 0x0001B664
		public unsafe string subtype
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogPayout.NativeMethodInfoPtr_get_subtype_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0001D4B0 File Offset: 0x0001B6B0
		public unsafe double quantity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogPayout.NativeMethodInfoPtr_get_quantity_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001D500 File Offset: 0x0001B700
		public unsafe string data
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogPayout.NativeMethodInfoPtr_get_data_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001D54C File Offset: 0x0001B74C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067657, XrefRangeEnd = 1067667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProductCatalogPayout()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalogPayout.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001D598 File Offset: 0x0001B798
		// Note: this type is marked as 'beforefieldinit'.
		static ProductCatalogPayout()
		{
			Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ProductCatalogPayout");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr);
			ProductCatalogPayout.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, "t");
			ProductCatalogPayout.NativeFieldInfoPtr_st = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, "st");
			ProductCatalogPayout.NativeFieldInfoPtr_q = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, "q");
			ProductCatalogPayout.NativeFieldInfoPtr_d = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, "d");
			ProductCatalogPayout.NativeMethodInfoPtr_get_typeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, 100663870);
			ProductCatalogPayout.NativeMethodInfoPtr_get_subtype_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, 100663871);
			ProductCatalogPayout.NativeMethodInfoPtr_get_quantity_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, 100663872);
			ProductCatalogPayout.NativeMethodInfoPtr_get_data_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, 100663873);
			ProductCatalogPayout.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalogPayout>.NativeClassPtr, 100663874);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x00002510 File Offset: 0x00000710
		public ProductCatalogPayout(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001D67C File Offset: 0x0001B87C
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0001D6A5 File Offset: 0x0001B8A5
		public unsafe string t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_t);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_t), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001D6CC File Offset: 0x0001B8CC
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0001D6F5 File Offset: 0x0001B8F5
		public unsafe string st
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_st);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_st), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0001D71C File Offset: 0x0001B91C
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0001D744 File Offset: 0x0001B944
		public unsafe double q
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_q);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_q)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001D768 File Offset: 0x0001B968
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x0001D791 File Offset: 0x0001B991
		public unsafe string d
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_d);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalogPayout.NativeFieldInfoPtr_d), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeFieldInfoPtr_t;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeFieldInfoPtr_st;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeFieldInfoPtr_q;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeFieldInfoPtr_d;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_get_typeString_Public_get_String_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_get_subtype_Public_get_String_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_get_quantity_Public_get_Double_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_get_data_Public_get_String_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000A2 RID: 162
		public enum ProductCatalogPayoutType
		{
			// Token: 0x040003DF RID: 991
			Other,
			// Token: 0x040003E0 RID: 992
			Currency,
			// Token: 0x040003E1 RID: 993
			Item,
			// Token: 0x040003E2 RID: 994
			Resource
		}
	}
}
