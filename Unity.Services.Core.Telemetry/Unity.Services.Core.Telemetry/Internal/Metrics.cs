using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000012 RID: 18
	public class Metrics : Object
	{
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00004E08 File Offset: 0x00003008
		public unsafe MetricsHandler Handler
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr_get_Handler_Internal_get_MetricsHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MetricsHandler>(intPtr3) : null;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004E60 File Offset: 0x00003060
		public unsafe IDictionary<string, string> PackageTags
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr_get_PackageTags_Internal_get_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004EB8 File Offset: 0x000030B8
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Metrics(MetricsHandler handler, IDictionary<string, string> packageTags)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Metrics>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(packageTags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr__ctor_Public_Void_MetricsHandler_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004F34 File Offset: 0x00003134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168853, XrefRangeEnd = 1168858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Metric CreateMetric(string name, double value, MetricType type, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr_CreateMetric_Internal_Metric_String_Double_MetricType_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Metric(intPtr);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004FD4 File Offset: 0x000031D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168858, XrefRangeEnd = 1168866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric(string name, double value, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005058 File Offset: 0x00003258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168866, XrefRangeEnd = 1168874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric(string name, double time, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000050DC File Offset: 0x000032DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168874, XrefRangeEnd = 1168882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric(string name, double value, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Metrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00005160 File Offset: 0x00003360
		// Note: this type is marked as 'beforefieldinit'.
		static Metrics()
		{
			Il2CppClassPointerStore<Metrics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "Metrics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Metrics>.NativeClassPtr);
			Metrics.NativeFieldInfoPtr_field_Private_MetricsHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Metrics>.NativeClassPtr, "<Handler>k__BackingField");
			Metrics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Metrics>.NativeClassPtr, "<PackageTags>k__BackingField");
			Metrics.NativeMethodInfoPtr_get_Handler_Internal_get_MetricsHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663364);
			Metrics.NativeMethodInfoPtr_get_PackageTags_Internal_get_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663365);
			Metrics.NativeMethodInfoPtr__ctor_Public_Void_MetricsHandler_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663366);
			Metrics.NativeMethodInfoPtr_CreateMetric_Internal_Metric_String_Double_MetricType_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663367);
			Metrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663368);
			Metrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663369);
			Metrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Metrics>.NativeClassPtr, 100663370);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000022DB File Offset: 0x000004DB
		public Metrics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005244 File Offset: 0x00003444
		// (set) Token: 0x0600009D RID: 157 RVA: 0x00005278 File Offset: 0x00003478
		public unsafe MetricsHandler field_Private_MetricsHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metrics.NativeFieldInfoPtr_field_Private_MetricsHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricsHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metrics.NativeFieldInfoPtr_field_Private_MetricsHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600009E RID: 158 RVA: 0x000052A0 File Offset: 0x000034A0
		// (set) Token: 0x0600009F RID: 159 RVA: 0x000052D4 File Offset: 0x000034D4
		public unsafe IDictionary<string, string> field_Private_IDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metrics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Metrics.NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MetricsHandler_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_String_String_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_get_Handler_Internal_get_MetricsHandler_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_get_PackageTags_Internal_get_IDictionary_2_String_String_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MetricsHandler_IDictionary_2_String_String_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_CreateMetric_Internal_Metric_String_Double_MetricType_IDictionary_2_String_String_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0;
	}
}
