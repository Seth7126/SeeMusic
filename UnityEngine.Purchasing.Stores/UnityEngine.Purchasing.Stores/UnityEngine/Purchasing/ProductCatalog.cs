using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000A4 RID: 164
	[Serializable]
	public class ProductCatalog : Object
	{
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0001DC84 File Offset: 0x0001BE84
		public unsafe ICollection<ProductCatalogItem> allProducts
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_get_allProducts_Public_get_ICollection_1_ProductCatalogItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<ProductCatalogItem>>(intPtr3) : null;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0001DCDC File Offset: 0x0001BEDC
		public unsafe ICollection<ProductCatalogItem> allValidProducts
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1067727, RefRangeEnd = 1067728, XrefRangeStart = 1067705, XrefRangeEnd = 1067727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_get_allValidProducts_Public_get_ICollection_1_ProductCatalogItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICollection<ProductCatalogItem>>(intPtr3) : null;
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001DD34 File Offset: 0x0001BF34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067728, XrefRangeEnd = 1067738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_Initialize_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001DD68 File Offset: 0x0001BF68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067738, XrefRangeEnd = 1067742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(IProductCatalogImpl productCatalogImpl)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productCatalogImpl);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_Initialize_Public_Static_Void_IProductCatalogImpl_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001DDB4 File Offset: 0x0001BFB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1067753, RefRangeEnd = 1067754, XrefRangeStart = 1067742, XrefRangeEnd = 1067753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001DE04 File Offset: 0x0001C004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067754, XrefRangeEnd = 1067757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProductCatalog Deserialize(string catalogJSON)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(catalogJSON);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_Deserialize_Public_Static_ProductCatalog_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCatalog>(intPtr3) : null;
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001DE64 File Offset: 0x0001C064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067757, XrefRangeEnd = 1067762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProductCatalog FromTextAsset(TextAsset asset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_FromTextAsset_Public_Static_ProductCatalog_TextAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCatalog>(intPtr3) : null;
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001DEC4 File Offset: 0x0001C0C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1067779, RefRangeEnd = 1067783, XrefRangeStart = 1067762, XrefRangeEnd = 1067779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProductCatalog LoadDefaultCatalog()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr_LoadDefaultCatalog_Public_Static_ProductCatalog_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProductCatalog>(intPtr3) : null;
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001DF0C File Offset: 0x0001C10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067783, XrefRangeEnd = 1067792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProductCatalog()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001DF58 File Offset: 0x0001C158
		// Note: this type is marked as 'beforefieldinit'.
		static ProductCatalog()
		{
			Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "ProductCatalog");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr);
			ProductCatalog.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, "instance");
			ProductCatalog.NativeFieldInfoPtr_enableCodelessAutoInitialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, "enableCodelessAutoInitialization");
			ProductCatalog.NativeFieldInfoPtr_enableUnityGamingServicesAutoInitialization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, "enableUnityGamingServicesAutoInitialization");
			ProductCatalog.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, "products");
			ProductCatalog.NativeMethodInfoPtr_get_allProducts_Public_get_ICollection_1_ProductCatalogItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663878);
			ProductCatalog.NativeMethodInfoPtr_get_allValidProducts_Public_get_ICollection_1_ProductCatalogItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663879);
			ProductCatalog.NativeMethodInfoPtr_Initialize_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663880);
			ProductCatalog.NativeMethodInfoPtr_Initialize_Public_Static_Void_IProductCatalogImpl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663881);
			ProductCatalog.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663882);
			ProductCatalog.NativeMethodInfoPtr_Deserialize_Public_Static_ProductCatalog_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663883);
			ProductCatalog.NativeMethodInfoPtr_FromTextAsset_Public_Static_ProductCatalog_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663884);
			ProductCatalog.NativeMethodInfoPtr_LoadDefaultCatalog_Public_Static_ProductCatalog_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663885);
			ProductCatalog.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, 100663886);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x00002510 File Offset: 0x00000710
		public ProductCatalog(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0001E08C File Offset: 0x0001C28C
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x0001E0B7 File Offset: 0x0001C2B7
		public unsafe static IProductCatalogImpl instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ProductCatalog.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProductCatalogImpl>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProductCatalog.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0001E0CC File Offset: 0x0001C2CC
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x0001E0F4 File Offset: 0x0001C2F4
		public unsafe bool enableCodelessAutoInitialization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalog.NativeFieldInfoPtr_enableCodelessAutoInitialization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalog.NativeFieldInfoPtr_enableCodelessAutoInitialization)) = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0001E118 File Offset: 0x0001C318
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0001E140 File Offset: 0x0001C340
		public unsafe bool enableUnityGamingServicesAutoInitialization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalog.NativeFieldInfoPtr_enableUnityGamingServicesAutoInitialization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalog.NativeFieldInfoPtr_enableUnityGamingServicesAutoInitialization)) = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001E164 File Offset: 0x0001C364
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001E198 File Offset: 0x0001C398
		public unsafe List<ProductCatalogItem> products
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalog.NativeFieldInfoPtr_products);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProductCatalogItem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProductCatalog.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeFieldInfoPtr_enableCodelessAutoInitialization;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeFieldInfoPtr_enableUnityGamingServicesAutoInitialization;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeFieldInfoPtr_products;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_get_allProducts_Public_get_ICollection_1_ProductCatalogItem_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_get_allValidProducts_Public_get_ICollection_1_ProductCatalogItem_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Static_Void_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_IProductCatalogImpl_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Boolean_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_Deserialize_Public_Static_ProductCatalog_String_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_FromTextAsset_Public_Static_ProductCatalog_TextAsset_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_LoadDefaultCatalog_Public_Static_ProductCatalog_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000A5 RID: 165
		[ObfuscatedName("UnityEngine.Purchasing.ProductCatalog/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique : Object
		{
			// Token: 0x0600065A RID: 1626 RVA: 0x0001E1C0 File Offset: 0x0001C3C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065B RID: 1627 RVA: 0x0001E20C File Offset: 0x0001C40C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1067704, XrefRangeEnd = 1067705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_allValidProducts_b__9_0(ProductCatalogItem x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeMethodInfoPtr__get_allValidProducts_b__9_0_Internal_Boolean_ProductCatalogItem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600065C RID: 1628 RVA: 0x0001E274 File Offset: 0x0001C474
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique()
			{
				Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProductCatalog>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr);
				ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr, "<>9");
				ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr, "<>9__9_0");
				ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr, 100663888);
				ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeMethodInfoPtr__get_allValidProducts_b__9_0_Internal_Boolean_ProductCatalogItem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>.NativeClassPtr, 100663889);
			}

			// Token: 0x0600065D RID: 1629 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x0600065E RID: 1630 RVA: 0x0001E2F0 File Offset: 0x0001C4F0
			// (set) Token: 0x0600065F RID: 1631 RVA: 0x0001E31B File Offset: 0x0001C51B
			public unsafe static ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000660 RID: 1632 RVA: 0x0001E330 File Offset: 0x0001C530
			// (set) Token: 0x06000661 RID: 1633 RVA: 0x0001E35B File Offset: 0x0001C55B
			public unsafe static Func<ProductCatalogItem, bool> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductCatalogItem, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProductCatalog.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003FB RID: 1019
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040003FC RID: 1020
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x040003FD RID: 1021
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003FE RID: 1022
			private static readonly IntPtr NativeMethodInfoPtr__get_allValidProducts_b__9_0_Internal_Boolean_ProductCatalogItem_0;
		}
	}
}
