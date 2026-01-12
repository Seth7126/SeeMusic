using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Diagnostics;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000042 RID: 66
	public class TelemetryMetricEvent : Object
	{
		// Token: 0x0600021A RID: 538 RVA: 0x0000BC0C File Offset: 0x00009E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159247, XrefRangeEnd = 1159256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryMetricEvent(ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper, TelemetryMetricTypes metricType, string metricName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsInstanceWrapper);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metricType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(metricName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricEvent.NativeMethodInfoPtr__ctor_Internal_Void_ITelemetryMetricsInstanceWrapper_TelemetryMetricTypes_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000BC9C File Offset: 0x00009E9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159256, XrefRangeEnd = 1159271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StartMetric()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricEvent.NativeMethodInfoPtr_StartMetric_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000BCE0 File Offset: 0x00009EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159271, XrefRangeEnd = 1159280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void StopAndSendMetric()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricEvent.NativeMethodInfoPtr_StopAndSendMetric_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x0000BD24 File Offset: 0x00009F24
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryMetricEvent()
		{
			Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryMetricEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr);
			TelemetryMetricEvent.NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, "m_TelemetryMetricsInstanceWrapper");
			TelemetryMetricEvent.NativeFieldInfoPtr_m_MetricType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, "m_MetricType");
			TelemetryMetricEvent.NativeFieldInfoPtr_m_MetricName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, "m_MetricName");
			TelemetryMetricEvent.NativeFieldInfoPtr_m_Stopwatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, "m_Stopwatch");
			TelemetryMetricEvent.NativeMethodInfoPtr__ctor_Internal_Void_ITelemetryMetricsInstanceWrapper_TelemetryMetricTypes_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, 100663514);
			TelemetryMetricEvent.NativeMethodInfoPtr_StartMetric_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, 100663515);
			TelemetryMetricEvent.NativeMethodInfoPtr_StopAndSendMetric_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricEvent>.NativeClassPtr, 100663516);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryMetricEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600021F RID: 543 RVA: 0x0000BDE0 File Offset: 0x00009FE0
		// (set) Token: 0x06000220 RID: 544 RVA: 0x0000BE14 File Offset: 0x0000A014
		public unsafe ITelemetryMetricsInstanceWrapper m_TelemetryMetricsInstanceWrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsInstanceWrapper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000BE3C File Offset: 0x0000A03C
		// (set) Token: 0x06000222 RID: 546 RVA: 0x0000BE64 File Offset: 0x0000A064
		public unsafe TelemetryMetricTypes m_MetricType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_MetricType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_MetricType)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000223 RID: 547 RVA: 0x0000BE88 File Offset: 0x0000A088
		// (set) Token: 0x06000224 RID: 548 RVA: 0x0000BEB1 File Offset: 0x0000A0B1
		public unsafe string m_MetricName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_MetricName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_MetricName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000BED8 File Offset: 0x0000A0D8
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000BF0C File Offset: 0x0000A10C
		public unsafe Stopwatch m_Stopwatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_Stopwatch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricEvent.NativeFieldInfoPtr_m_Stopwatch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeFieldInfoPtr_m_MetricType;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeFieldInfoPtr_m_MetricName;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeFieldInfoPtr_m_Stopwatch;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ITelemetryMetricsInstanceWrapper_TelemetryMetricTypes_String_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_StartMetric_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_StopAndSendMetric_Public_Virtual_Final_New_Void_0;
	}
}
