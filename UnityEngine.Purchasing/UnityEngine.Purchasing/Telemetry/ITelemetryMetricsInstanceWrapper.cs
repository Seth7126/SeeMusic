using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Unity.Services.Core.Telemetry.Internal;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x0200003E RID: 62
	public class ITelemetryMetricsInstanceWrapper : Il2CppObjectBase
	{
		// Token: 0x060001E8 RID: 488 RVA: 0x0000B050 File Offset: 0x00009250
		[CallerCount(0)]
		public unsafe virtual void SetMetricsInstance(IMetrics metricsInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metricsInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SetMetricsInstance_Public_Abstract_Virtual_New_Void_IMetrics_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000B0B4 File Offset: 0x000092B4
		[CallerCount(0)]
		public unsafe virtual void SendMetric(TelemetryMetricTypes telemetryMetricTypes, string metricName, double metricTimeSeconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref telemetryMetricTypes;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(metricName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metricTimeSeconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetric_Public_Abstract_Virtual_New_Void_TelemetryMetricTypes_String_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000B140 File Offset: 0x00009340
		// Note: this type is marked as 'beforefieldinit'.
		static ITelemetryMetricsInstanceWrapper()
		{
			Il2CppClassPointerStore<ITelemetryMetricsInstanceWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "ITelemetryMetricsInstanceWrapper");
			ITelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SetMetricsInstance_Public_Abstract_Virtual_New_Void_IMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663506);
			ITelemetryMetricsInstanceWrapper.NativeMethodInfoPtr_SendMetric_Public_Abstract_Virtual_New_Void_TelemetryMetricTypes_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryMetricsInstanceWrapper>.NativeClassPtr, 100663507);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000025C6 File Offset: 0x000007C6
		public ITelemetryMetricsInstanceWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_SetMetricsInstance_Public_Abstract_Virtual_New_Void_IMetrics_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_SendMetric_Public_Abstract_Virtual_New_Void_TelemetryMetricTypes_String_Double_0;
	}
}
