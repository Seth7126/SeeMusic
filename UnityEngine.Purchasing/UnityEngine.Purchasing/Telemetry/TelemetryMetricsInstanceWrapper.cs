using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Uniject;
using Unity.Services.Core.Telemetry.Internal;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000044 RID: 68
	public class TelemetryMetricsInstanceWrapper : Object
	{
		// Token: 0x06000231 RID: 561 RVA: 0x0000C140 File Offset: 0x0000A340
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159299, RefRangeEnd = 1159300, XrefRangeStart = 1159282, XrefRangeEnd = 1159299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryMetricsInstanceWrapper(ILogger logger, IUtil util)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr__ctor_Public_Void_ILogger_IUtil_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000C1BC File Offset: 0x0000A3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159300, XrefRangeEnd = 1159304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetMetricsInstance(IMetrics metricsInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metricsInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SetMetricsInstance_Public_Virtual_Final_New_Void_IMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000C218 File Offset: 0x0000A418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159304, XrefRangeEnd = 1159308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SendMetric(TelemetryMetricTypes metricType, string metricName, double metricTimeSeconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref metricType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(metricName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metricTimeSeconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetric_Public_Virtual_Final_New_Void_TelemetryMetricTypes_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000C298 File Offset: 0x0000A498
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159308, XrefRangeEnd = 1159324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendMetricOnMainThread(TelemetryMetricParams metricParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metricParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetricOnMainThread_Private_Void_TelemetryMetricParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000C2F8 File Offset: 0x0000A4F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159343, RefRangeEnd = 1159344, XrefRangeStart = 1159324, XrefRangeEnd = 1159343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendMetricByTypeAndCatchExceptions(TelemetryMetricParams metricParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metricParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetricByTypeAndCatchExceptions_Private_Void_TelemetryMetricParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C358 File Offset: 0x0000A558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159344, XrefRangeEnd = 1159347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendMetricByType(TelemetryMetricParams metricParams)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metricParams));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetricByType_Private_Void_TelemetryMetricParams_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryMetricsInstanceWrapper()
		{
			Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryMetricsInstanceWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr);
			TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, "m_Instance");
			TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, "m_Logger");
			TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, "m_Util");
			TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Queue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, "m_Queue");
			TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr__ctor_Public_Void_ILogger_IUtil_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663518);
			TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SetMetricsInstance_Public_Virtual_Final_New_Void_IMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663519);
			TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetric_Public_Virtual_Final_New_Void_TelemetryMetricTypes_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663520);
			TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetricOnMainThread_Private_Void_TelemetryMetricParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663521);
			TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetricByTypeAndCatchExceptions_Private_Void_TelemetryMetricParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663522);
			TelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetricByType_Private_Void_TelemetryMetricParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663523);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryMetricsInstanceWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000239 RID: 569 RVA: 0x0000C4B0 File Offset: 0x0000A6B0
		// (set) Token: 0x0600023A RID: 570 RVA: 0x0000C4E4 File Offset: 0x0000A6E4
		public unsafe IMetrics m_Instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Instance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMetrics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Instance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000C50C File Offset: 0x0000A70C
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000C540 File Offset: 0x0000A740
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000C568 File Offset: 0x0000A768
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000C59C File Offset: 0x0000A79C
		public unsafe IUtil m_Util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000C5F8 File Offset: 0x0000A7F8
		public unsafe TelemetryQueue<TelemetryMetricParams> m_Queue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Queue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetryQueue<TelemetryMetricParams>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.NativeFieldInfoPtr_m_Queue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeFieldInfoPtr_m_Instance;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeFieldInfoPtr_m_Util;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeFieldInfoPtr_m_Queue;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ILogger_IUtil_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_SetMetricsInstance_Public_Virtual_Final_New_Void_IMetrics_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_SendMetric_Public_Virtual_Final_New_Void_TelemetryMetricTypes_String_Double_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_SendMetricOnMainThread_Private_Void_TelemetryMetricParams_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_SendMetricByTypeAndCatchExceptions_Private_Void_TelemetryMetricParams_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_SendMetricByType_Private_Void_TelemetryMetricParams_0;

		// Token: 0x02000045 RID: 69
		[ObfuscatedName("UnityEngine.Purchasing.Telemetry.TelemetryMetricsInstanceWrapper/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTemeTeUnique : Object
		{
			// Token: 0x06000241 RID: 577 RVA: 0x0000C620 File Offset: 0x0000A820
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTemeTeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000242 RID: 578 RVA: 0x0000C66C File Offset: 0x0000A86C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159281, XrefRangeEnd = 1159282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SendMetricOnMainThread_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeMethodInfoPtr__SendMetricOnMainThread_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000243 RID: 579 RVA: 0x0000C6B0 File Offset: 0x0000A8B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTemeTeUnique()
			{
				Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr);
				TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeFieldInfoPtr_field_Public_TelemetryMetricsInstanceWrapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr, "<>4__this");
				TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeFieldInfoPtr_metricParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr, "metricParams");
				TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr, 100663524);
				TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeMethodInfoPtr__SendMetricOnMainThread_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique>.NativeClassPtr, 100663525);
			}

			// Token: 0x06000244 RID: 580 RVA: 0x000027B0 File Offset: 0x000009B0
			public ObjectCompilerGeneratedNPrivateSealedTemeTeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000245 RID: 581 RVA: 0x0000C72C File Offset: 0x0000A92C
			// (set) Token: 0x06000246 RID: 582 RVA: 0x0000C760 File Offset: 0x0000A960
			public unsafe TelemetryMetricsInstanceWrapper field_Public_TelemetryMetricsInstanceWrapper_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeFieldInfoPtr_field_Public_TelemetryMetricsInstanceWrapper_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TelemetryMetricsInstanceWrapper>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeFieldInfoPtr_field_Public_TelemetryMetricsInstanceWrapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000247 RID: 583 RVA: 0x0000C788 File Offset: 0x0000A988
			// (set) Token: 0x06000248 RID: 584 RVA: 0x0000C7BA File Offset: 0x0000A9BA
			public TelemetryMetricParams metricParams
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeFieldInfoPtr_metricParams);
					return new TelemetryMetricParams(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsInstanceWrapper.ObjectCompilerGeneratedNPrivateSealedTemeTeUnique.NativeFieldInfoPtr_metricParams), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TelemetryMetricsInstanceWrapper_0;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeFieldInfoPtr_metricParams;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr__SendMetricOnMainThread_b__0_Internal_Void_0;
		}
	}
}
