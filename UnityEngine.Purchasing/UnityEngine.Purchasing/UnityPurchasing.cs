using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000030 RID: 48
	public class UnityPurchasing : Object
	{
		// Token: 0x06000194 RID: 404 RVA: 0x000099E4 File Offset: 0x00007BE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159020, RefRangeEnd = 1159021, XrefRangeStart = 1158977, XrefRangeEnd = 1159020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(IDetailedStoreListener listener, ConfigurationBuilder builder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.NativeMethodInfoPtr_Initialize_Public_Static_Void_IDetailedStoreListener_ConfigurationBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00009A48 File Offset: 0x00007C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159021, XrefRangeEnd = 1159025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IAnalyticsAdapter GenerateUnityAnalytics(ILogger logger)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.NativeMethodInfoPtr_GenerateUnityAnalytics_Private_Static_IAnalyticsAdapter_ILogger_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr3) : null;
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00009AA8 File Offset: 0x00007CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159025, XrefRangeEnd = 1159029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IAnalyticsAdapter GenerateLegacyUnityAnalytics()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.NativeMethodInfoPtr_GenerateLegacyUnityAnalytics_Private_Static_IAnalyticsAdapter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAnalyticsAdapter>(intPtr3) : null;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00009AF0 File Offset: 0x00007CF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159104, RefRangeEnd = 1159105, XrefRangeStart = 1159029, XrefRangeEnd = 1159104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(IStoreListener listener, ConfigurationBuilder builder, ILogger logger, string persistentDatapath, IAnalyticsAdapter ugsAnalytics, IAnalyticsAdapter legacyAnalytics, ICatalogProvider catalog, IUnityServicesInitializationChecker unityServicesInitializationChecker)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(builder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(persistentDatapath);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ugsAnalytics);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(legacyAnalytics);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(catalog);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unityServicesInitializationChecker);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.NativeMethodInfoPtr_Initialize_Internal_Static_Void_IStoreListener_ConfigurationBuilder_ILogger_String_IAnalyticsAdapter_IAnalyticsAdapter_ICatalogProvider_IUnityServicesInitializationChecker_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00009BE4 File Offset: 0x00007DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159105, XrefRangeEnd = 1159120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FetchAndMergeProducts(bool useCatalog, HashSet<ProductDefinition> localProductSet, ICatalogProvider catalog, Action<HashSet<ProductDefinition>> callback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref useCatalog;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localProductSet);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(catalog);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.NativeMethodInfoPtr_FetchAndMergeProducts_Internal_Static_Void_Boolean_HashSet_1_ProductDefinition_ICatalogProvider_Action_1_HashSet_1_ProductDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00009C74 File Offset: 0x00007E74
		// Note: this type is marked as 'beforefieldinit'.
		static UnityPurchasing()
		{
			Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "UnityPurchasing");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr);
			UnityPurchasing.NativeMethodInfoPtr_Initialize_Public_Static_Void_IDetailedStoreListener_ConfigurationBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, 100663477);
			UnityPurchasing.NativeMethodInfoPtr_GenerateUnityAnalytics_Private_Static_IAnalyticsAdapter_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, 100663478);
			UnityPurchasing.NativeMethodInfoPtr_GenerateLegacyUnityAnalytics_Private_Static_IAnalyticsAdapter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, 100663479);
			UnityPurchasing.NativeMethodInfoPtr_Initialize_Internal_Static_Void_IStoreListener_ConfigurationBuilder_ILogger_String_IAnalyticsAdapter_IAnalyticsAdapter_ICatalogProvider_IUnityServicesInitializationChecker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, 100663480);
			UnityPurchasing.NativeMethodInfoPtr_FetchAndMergeProducts_Internal_Static_Void_Boolean_HashSet_1_ProductDefinition_ICatalogProvider_Action_1_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, 100663481);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000027B0 File Offset: 0x000009B0
		public UnityPurchasing(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_IDetailedStoreListener_ConfigurationBuilder_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_GenerateUnityAnalytics_Private_Static_IAnalyticsAdapter_ILogger_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_GenerateLegacyUnityAnalytics_Private_Static_IAnalyticsAdapter_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Static_Void_IStoreListener_ConfigurationBuilder_ILogger_String_IAnalyticsAdapter_IAnalyticsAdapter_ICatalogProvider_IUnityServicesInitializationChecker_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_FetchAndMergeProducts_Internal_Static_Void_Boolean_HashSet_1_ProductDefinition_ICatalogProvider_Action_1_HashSet_1_ProductDefinition_0;

		// Token: 0x02000031 RID: 49
		[ObfuscatedName("UnityEngine.Purchasing.UnityPurchasing/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPumaStprUnique : Object
		{
			// Token: 0x0600019B RID: 411 RVA: 0x00009D08 File Offset: 0x00007F08
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPumaStprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600019C RID: 412 RVA: 0x00009D54 File Offset: 0x00007F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158949, XrefRangeEnd = 1158951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Initialize_b__0(HashSet<ProductDefinition> response)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(response);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeMethodInfoPtr__Initialize_b__0_Internal_Void_HashSet_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600019D RID: 413 RVA: 0x00009DB0 File Offset: 0x00007FB0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPumaStprUnique()
			{
				Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr);
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeFieldInfoPtr_manager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr, "manager");
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeFieldInfoPtr_proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr, "proxy");
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr, 100663482);
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeMethodInfoPtr__Initialize_b__0_Internal_Void_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique>.NativeClassPtr, 100663483);
			}

			// Token: 0x0600019E RID: 414 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedPumaStprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x0600019F RID: 415 RVA: 0x00009E2C File Offset: 0x0000802C
			// (set) Token: 0x060001A0 RID: 416 RVA: 0x00009E60 File Offset: 0x00008060
			public unsafe PurchasingManager manager
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeFieldInfoPtr_manager);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PurchasingManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeFieldInfoPtr_manager), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x060001A1 RID: 417 RVA: 0x00009E88 File Offset: 0x00008088
			// (set) Token: 0x060001A2 RID: 418 RVA: 0x00009EBC File Offset: 0x000080BC
			public unsafe StoreListenerProxy proxy
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeFieldInfoPtr_proxy);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StoreListenerProxy>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedPumaStprUnique.NativeFieldInfoPtr_proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeFieldInfoPtr_manager;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeFieldInfoPtr_proxy;

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeMethodInfoPtr__Initialize_b__0_Internal_Void_HashSet_1_ProductDefinition_0;
		}

		// Token: 0x02000032 RID: 50
		[ObfuscatedName("UnityEngine.Purchasing.UnityPurchasing/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique : Object
		{
			// Token: 0x060001A3 RID: 419 RVA: 0x00009EE4 File Offset: 0x000080E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001A4 RID: 420 RVA: 0x00009F30 File Offset: 0x00008130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158951, XrefRangeEnd = 1158977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FetchAndMergeProducts_b__0(HashSet<ProductDefinition> cloudProducts)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudProducts);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeMethodInfoPtr__FetchAndMergeProducts_b__0_Internal_Void_HashSet_1_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001A5 RID: 421 RVA: 0x00009F8C File Offset: 0x0000818C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique()
			{
				Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityPurchasing>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr);
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeFieldInfoPtr_localProductSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr, "localProductSet");
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr, "callback");
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr, 100663484);
				UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeMethodInfoPtr__FetchAndMergeProducts_b__0_Internal_Void_HashSet_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique>.NativeClassPtr, 100663485);
			}

			// Token: 0x060001A6 RID: 422 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000A008 File Offset: 0x00008208
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000A03C File Offset: 0x0000823C
			public unsafe HashSet<ProductDefinition> localProductSet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeFieldInfoPtr_localProductSet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeFieldInfoPtr_localProductSet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000A064 File Offset: 0x00008264
			// (set) Token: 0x060001AA RID: 426 RVA: 0x0000A098 File Offset: 0x00008298
			public unsafe Action<HashSet<ProductDefinition>> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<HashSet<ProductDefinition>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityPurchasing.ObjectCompilerGeneratedNPrivateSealedHa1PrloAcca1HaPr1Unique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr_localProductSet;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeMethodInfoPtr__FetchAndMergeProducts_b__0_Internal_Void_HashSet_1_ProductDefinition_0;
		}
	}
}
