using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000041 RID: 65
	public static class TelemetryMetricDefinitions : Object
	{
		// Token: 0x060001FA RID: 506 RVA: 0x0000B510 File Offset: 0x00009710
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryMetricDefinitions()
		{
			Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryMetricDefinitions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr);
			TelemetryMetricDefinitions.NativeFieldInfoPtr_confirmSubscriptionPriceChangeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "confirmSubscriptionPriceChangeName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_continuePromotionalPurchasesName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "continuePromotionalPurchasesName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_dequeueQueryProductsTimeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "dequeueQueryProductsTimeName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_dequeueQueryPurchasesTimeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "dequeueQueryPurchasesTimeName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_fetchStorePromotionOrderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "fetchStorePromotionOrderName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_fetchStorePromotionVisibilityName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "fetchStorePromotionVisibilityName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_initPurchaseName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "initPurchaseName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_packageInitTimeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "packageInitTimeName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_presentCodeRedemptionSheetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "presentCodeRedemptionSheetName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_refreshAppReceiptName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "refreshAppReceiptName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_restoreTransactionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "restoreTransactionName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_retrieveProductsName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "retrieveProductsName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_setStorePromotionOrderName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "setStorePromotionOrderName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_setStorePromotionVisibilityName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "setStorePromotionVisibilityName");
			TelemetryMetricDefinitions.NativeFieldInfoPtr_upgradeDowngradeSubscriptionName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinitions>.NativeClassPtr, "upgradeDowngradeSubscriptionName");
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryMetricDefinitions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000B66C File Offset: 0x0000986C
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000B6AF File Offset: 0x000098AF
		public unsafe static TelemetryMetricDefinition confirmSubscriptionPriceChangeName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_confirmSubscriptionPriceChangeName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_confirmSubscriptionPriceChangeName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000B6CC File Offset: 0x000098CC
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000B70F File Offset: 0x0000990F
		public unsafe static TelemetryMetricDefinition continuePromotionalPurchasesName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_continuePromotionalPurchasesName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_continuePromotionalPurchasesName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000B72C File Offset: 0x0000992C
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000B76F File Offset: 0x0000996F
		public unsafe static TelemetryMetricDefinition dequeueQueryProductsTimeName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_dequeueQueryProductsTimeName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_dequeueQueryProductsTimeName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000B78C File Offset: 0x0000998C
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000B7CF File Offset: 0x000099CF
		public unsafe static TelemetryMetricDefinition dequeueQueryPurchasesTimeName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_dequeueQueryPurchasesTimeName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_dequeueQueryPurchasesTimeName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000B7EC File Offset: 0x000099EC
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000B82F File Offset: 0x00009A2F
		public unsafe static TelemetryMetricDefinition fetchStorePromotionOrderName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_fetchStorePromotionOrderName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_fetchStorePromotionOrderName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000B84C File Offset: 0x00009A4C
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000B88F File Offset: 0x00009A8F
		public unsafe static TelemetryMetricDefinition fetchStorePromotionVisibilityName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_fetchStorePromotionVisibilityName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_fetchStorePromotionVisibilityName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000B8AC File Offset: 0x00009AAC
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000B8EF File Offset: 0x00009AEF
		public unsafe static TelemetryMetricDefinition initPurchaseName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_initPurchaseName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_initPurchaseName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000B90C File Offset: 0x00009B0C
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000B94F File Offset: 0x00009B4F
		public unsafe static TelemetryMetricDefinition packageInitTimeName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_packageInitTimeName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_packageInitTimeName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600020C RID: 524 RVA: 0x0000B96C File Offset: 0x00009B6C
		// (set) Token: 0x0600020D RID: 525 RVA: 0x0000B9AF File Offset: 0x00009BAF
		public unsafe static TelemetryMetricDefinition presentCodeRedemptionSheetName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_presentCodeRedemptionSheetName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_presentCodeRedemptionSheetName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600020E RID: 526 RVA: 0x0000B9CC File Offset: 0x00009BCC
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0000BA0F File Offset: 0x00009C0F
		public unsafe static TelemetryMetricDefinition refreshAppReceiptName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_refreshAppReceiptName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_refreshAppReceiptName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000BA2C File Offset: 0x00009C2C
		// (set) Token: 0x06000211 RID: 529 RVA: 0x0000BA6F File Offset: 0x00009C6F
		public unsafe static TelemetryMetricDefinition restoreTransactionName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_restoreTransactionName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_restoreTransactionName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0000BA8C File Offset: 0x00009C8C
		// (set) Token: 0x06000213 RID: 531 RVA: 0x0000BACF File Offset: 0x00009CCF
		public unsafe static TelemetryMetricDefinition retrieveProductsName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_retrieveProductsName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_retrieveProductsName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000214 RID: 532 RVA: 0x0000BAEC File Offset: 0x00009CEC
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000BB2F File Offset: 0x00009D2F
		public unsafe static TelemetryMetricDefinition setStorePromotionOrderName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_setStorePromotionOrderName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_setStorePromotionOrderName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000216 RID: 534 RVA: 0x0000BB4C File Offset: 0x00009D4C
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000BB8F File Offset: 0x00009D8F
		public unsafe static TelemetryMetricDefinition setStorePromotionVisibilityName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_setStorePromotionVisibilityName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_setStorePromotionVisibilityName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000BBAC File Offset: 0x00009DAC
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000BBEF File Offset: 0x00009DEF
		public unsafe static TelemetryMetricDefinition upgradeDowngradeSubscriptionName
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_upgradeDowngradeSubscriptionName, intPtr);
				return new TelemetryMetricDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TelemetryMetricDefinitions.NativeFieldInfoPtr_upgradeDowngradeSubscriptionName, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeFieldInfoPtr_confirmSubscriptionPriceChangeName;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeFieldInfoPtr_continuePromotionalPurchasesName;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeFieldInfoPtr_dequeueQueryProductsTimeName;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeFieldInfoPtr_dequeueQueryPurchasesTimeName;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeFieldInfoPtr_fetchStorePromotionOrderName;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_fetchStorePromotionVisibilityName;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_initPurchaseName;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr_packageInitTimeName;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeFieldInfoPtr_presentCodeRedemptionSheetName;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeFieldInfoPtr_refreshAppReceiptName;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeFieldInfoPtr_restoreTransactionName;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeFieldInfoPtr_retrieveProductsName;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeFieldInfoPtr_setStorePromotionOrderName;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeFieldInfoPtr_setStorePromotionVisibilityName;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeFieldInfoPtr_upgradeDowngradeSubscriptionName;
	}
}
