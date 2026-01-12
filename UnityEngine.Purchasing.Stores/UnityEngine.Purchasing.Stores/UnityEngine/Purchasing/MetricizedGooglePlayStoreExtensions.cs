using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Telemetry;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200004B RID: 75
	public class MetricizedGooglePlayStoreExtensions : GooglePlayStoreExtensions
	{
		// Token: 0x060002E3 RID: 739 RVA: 0x0000ED90 File Offset: 0x0000CF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063949, XrefRangeEnd = 1063955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetricizedGooglePlayStoreExtensions(IGooglePlayStoreService googlePlayStoreService, IGooglePlayStoreFinishTransactionService googlePlayStoreFinishTransactionService, ILogger logger, ITelemetryDiagnostics telemetryDiagnostics, ITelemetryMetricsService telemetryMetricsService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googlePlayStoreFinishTransactionService);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryDiagnostics);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsService);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGooglePlayStoreFinishTransactionService_ILogger_ITelemetryDiagnostics_ITelemetryMetricsService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000EE54 File Offset: 0x0000D054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063955, XrefRangeEnd = 1063974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreTransactions(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000EEB8 File Offset: 0x0000D0B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063974, XrefRangeEnd = 1063993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RestoreTransactions(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_2_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000EF1C File Offset: 0x0000D11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__1(Action<bool> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr___n__1_Private_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000EF78 File Offset: 0x0000D178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__2(Action<bool, string> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr___n__2_Private_Void_Action_2_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		// Note: this type is marked as 'beforefieldinit'.
		static MetricizedGooglePlayStoreExtensions()
		{
			Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "MetricizedGooglePlayStoreExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr);
			MetricizedGooglePlayStoreExtensions.NativeFieldInfoPtr_m_TelemetryMetricsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, "m_TelemetryMetricsService");
			MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGooglePlayStoreFinishTransactionService_ILogger_ITelemetryDiagnostics_ITelemetryMetricsService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, 100663551);
			MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, 100663552);
			MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, 100663553);
			MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr___n__1_Private_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, 100663554);
			MetricizedGooglePlayStoreExtensions.NativeMethodInfoPtr___n__2_Private_Void_Action_2_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, 100663555);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000F07C File Offset: 0x0000D27C
		public MetricizedGooglePlayStoreExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000F088 File Offset: 0x0000D288
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0000F0BC File Offset: 0x0000D2BC
		public unsafe ITelemetryMetricsService m_TelemetryMetricsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.NativeFieldInfoPtr_m_TelemetryMetricsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.NativeFieldInfoPtr_m_TelemetryMetricsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryMetricsService;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGooglePlayStoreService_IGooglePlayStoreFinishTransactionService_ILogger_ITelemetryDiagnostics_ITelemetryMetricsService_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_1_Boolean_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Void_Action_2_Boolean_String_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr___n__1_Private_Void_Action_1_Boolean_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr___n__2_Private_Void_Action_2_Boolean_String_0;

		// Token: 0x0200004C RID: 76
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedGooglePlayStoreExtensions/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique : Object
		{
			// Token: 0x060002EC RID: 748 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002ED RID: 749 RVA: 0x0000F130 File Offset: 0x0000D330
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063913, XrefRangeEnd = 1063931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RestoreTransactions_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002EE RID: 750 RVA: 0x0000F174 File Offset: 0x0000D374
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique()
			{
				Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr);
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, "<>4__this");
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, "callback");
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, 100663556);
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique>.NativeClassPtr, 100663557);
			}

			// Token: 0x060002EF RID: 751 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000F1F0 File Offset: 0x0000D3F0
			// (set) Token: 0x060002F1 RID: 753 RVA: 0x0000F224 File Offset: 0x0000D424
			public unsafe MetricizedGooglePlayStoreExtensions field_Public_MetricizedGooglePlayStoreExtensions_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedGooglePlayStoreExtensions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000F24C File Offset: 0x0000D44C
			// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000F280 File Offset: 0x0000D480
			public unsafe Action<bool> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc1BocaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0;

			// Token: 0x040001B8 RID: 440
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001BA RID: 442
			private static readonly IntPtr NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0;
		}

		// Token: 0x0200004D RID: 77
		[ObfuscatedName("UnityEngine.Purchasing.MetricizedGooglePlayStoreExtensions/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique : Object
		{
			// Token: 0x060002F4 RID: 756 RVA: 0x0000F2A8 File Offset: 0x0000D4A8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F5 RID: 757 RVA: 0x0000F2F4 File Offset: 0x0000D4F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1063931, XrefRangeEnd = 1063949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RestoreTransactions_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x0000F338 File Offset: 0x0000D538
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique()
			{
				Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr);
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, "<>4__this");
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, "callback");
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, 100663558);
				MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique>.NativeClassPtr, 100663559);
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000F3B4 File Offset: 0x0000D5B4
			// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000F3E8 File Offset: 0x0000D5E8
			public unsafe MetricizedGooglePlayStoreExtensions field_Public_MetricizedGooglePlayStoreExtensions_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricizedGooglePlayStoreExtensions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060002FA RID: 762 RVA: 0x0000F410 File Offset: 0x0000D610
			// (set) Token: 0x060002FB RID: 763 RVA: 0x0000F444 File Offset: 0x0000D644
			public unsafe Action<bool, string> callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricizedGooglePlayStoreExtensions.ObjectCompilerGeneratedNPrivateSealedMeAc2BoStcaUnique.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001BB RID: 443
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MetricizedGooglePlayStoreExtensions_0;

			// Token: 0x040001BC RID: 444
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x040001BD RID: 445
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001BE RID: 446
			private static readonly IntPtr NativeMethodInfoPtr__RestoreTransactions_b__0_Internal_Void_0;
		}
	}
}
