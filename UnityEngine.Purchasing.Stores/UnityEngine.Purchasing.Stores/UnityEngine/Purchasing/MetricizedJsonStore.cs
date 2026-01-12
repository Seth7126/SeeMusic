using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200008A RID: 138
	public class MetricizedJsonStore : JSONStore
	{
		// Token: 0x06000543 RID: 1347 RVA: 0x00019754 File Offset: 0x00017954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066742, XrefRangeEnd = 1066744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetricizedJsonStore(ITelemetryMetricsService telemetryMetricsService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsService);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.NativeMethodInfoPtr__ctor_Public_Void_ITelemetryMetricsService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000197B8 File Offset: 0x000179B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066744, XrefRangeEnd = 1066763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedJsonStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001981C File Offset: 0x00017A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1066763, XrefRangeEnd = 1066783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Purchase(ProductDefinition product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedJsonStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00019898 File Offset: 0x00017A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__0(ReadOnlyCollection<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.NativeMethodInfoPtr___n__0_Private_Void_ReadOnlyCollection_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000198F4 File Offset: 0x00017AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__1(ProductDefinition product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.NativeMethodInfoPtr___n__1_Private_Void_ProductDefinition_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00019968 File Offset: 0x00017B68
		// Note: this type is marked as 'beforefieldinit'.
		static MetricizedJsonStore()
		{
			Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "MetricizedJsonStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr);
			MetricizedJsonStore.NativeFieldInfoPtr_m_TelemetryMetricsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, "m_TelemetryMetricsService");
			MetricizedJsonStore.NativeMethodInfoPtr__ctor_Public_Void_ITelemetryMetricsService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, 100663790);
			MetricizedJsonStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, 100663791);
			MetricizedJsonStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, 100663792);
			MetricizedJsonStore.NativeMethodInfoPtr___n__0_Private_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, 100663793);
			MetricizedJsonStore.NativeMethodInfoPtr___n__1_Private_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, 100663794);
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00014310 File Offset: 0x00012510
		public MetricizedJsonStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00019A10 File Offset: 0x00017C10
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x00019A44 File Offset: 0x00017C44
		public unsafe ITelemetryMetricsService m_TelemetryMetricsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.NativeFieldInfoPtr_m_TelemetryMetricsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.NativeFieldInfoPtr_m_TelemetryMetricsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryMetricsService;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ITelemetryMetricsService_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr___n__1_Private_Void_ProductDefinition_String_0;

		// Token: 0x0200008B RID: 139
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedJsonStore/<>c__DisplayClass2_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique : Object
		{
			// Token: 0x0600054C RID: 1356 RVA: 0x00019A6C File Offset: 0x00017C6C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600054D RID: 1357 RVA: 0x00019AB8 File Offset: 0x00017CB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RetrieveProducts_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600054E RID: 1358 RVA: 0x00019AFC File Offset: 0x00017CFC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique()
			{
				Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr);
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, "<>4__this");
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, "products");
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, 100663795);
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique>.NativeClassPtr, 100663796);
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000136 RID: 310
			// (get) Token: 0x06000550 RID: 1360 RVA: 0x00019B78 File Offset: 0x00017D78
			// (set) Token: 0x06000551 RID: 1361 RVA: 0x00019BAC File Offset: 0x00017DAC
			public unsafe MetricizedJsonStore field_Public_MetricizedJsonStore_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedJsonStore>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000137 RID: 311
			// (get) Token: 0x06000552 RID: 1362 RVA: 0x00019BD4 File Offset: 0x00017DD4
			// (set) Token: 0x06000553 RID: 1363 RVA: 0x00019C08 File Offset: 0x00017E08
			public unsafe ReadOnlyCollection<ProductDefinition> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMeRe1PrprUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400032D RID: 813
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0;

			// Token: 0x0400032E RID: 814
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x0400032F RID: 815
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000330 RID: 816
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_b__0_Internal_Void_0;
		}

		// Token: 0x0200008C RID: 140
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedJsonStore/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique : Object
		{
			// Token: 0x06000554 RID: 1364 RVA: 0x00019C30 File Offset: 0x00017E30
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000555 RID: 1365 RVA: 0x00019C7C File Offset: 0x00017E7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Purchase_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x00019CC0 File Offset: 0x00017EC0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique()
			{
				Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedJsonStore>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr);
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, "<>4__this");
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, "product");
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_developerPayload = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, "developerPayload");
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, 100663797);
				MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique>.NativeClassPtr, 100663798);
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000138 RID: 312
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x00019D50 File Offset: 0x00017F50
			// (set) Token: 0x06000559 RID: 1369 RVA: 0x00019D84 File Offset: 0x00017F84
			public unsafe MetricizedJsonStore field_Public_MetricizedJsonStore_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedJsonStore>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000139 RID: 313
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x00019DAC File Offset: 0x00017FAC
			// (set) Token: 0x0600055B RID: 1371 RVA: 0x00019DE0 File Offset: 0x00017FE0
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700013A RID: 314
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x00019E08 File Offset: 0x00018008
			// (set) Token: 0x0600055D RID: 1373 RVA: 0x00019E31 File Offset: 0x00018031
			public unsafe string developerPayload
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_developerPayload);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedJsonStore.ObjectCompilerGeneratedNPrivateSealedMePrprStdeUnique.NativeFieldInfoPtr_developerPayload), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000331 RID: 817
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedJsonStore_0;

			// Token: 0x04000332 RID: 818
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x04000333 RID: 819
			private static readonly IntPtr NativeFieldInfoPtr_developerPayload;

			// Token: 0x04000334 RID: 820
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000335 RID: 821
			private static readonly IntPtr NativeMethodInfoPtr__Purchase_b__0_Internal_Void_0;
		}
	}
}
