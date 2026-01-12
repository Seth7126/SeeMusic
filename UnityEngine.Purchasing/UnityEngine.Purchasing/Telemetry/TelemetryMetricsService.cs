using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000046 RID: 70
	public class TelemetryMetricsService : Object
	{
		// Token: 0x06000249 RID: 585 RVA: 0x0000C7F0 File Offset: 0x0000A9F0
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryMetricsService(ITelemetryMetricsInstanceWrapper telemetryMetricsInstanceWrapper)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryMetricsInstanceWrapper);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsService.NativeMethodInfoPtr__ctor_Public_Void_ITelemetryMetricsInstanceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000C854 File Offset: 0x0000AA54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159347, XrefRangeEnd = 1159362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ExecuteTimedAction(Action timedAction, TelemetryMetricDefinition metricDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timedAction);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metricDefinition));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsService.NativeMethodInfoPtr_ExecuteTimedAction_Public_Virtual_Final_New_Void_Action_TelemetryMetricDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000C8CC File Offset: 0x0000AACC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159387, RefRangeEnd = 1159388, XrefRangeStart = 1159362, XrefRangeEnd = 1159387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual ITelemetryMetricEvent CreateAndStartMetricEvent(TelemetryMetricDefinition metricDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metricDefinition));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricsService.NativeMethodInfoPtr_CreateAndStartMetricEvent_Public_Virtual_Final_New_ITelemetryMetricEvent_TelemetryMetricDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricEvent>(intPtr3) : null;
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000C940 File Offset: 0x0000AB40
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryMetricsService()
		{
			Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryMetricsService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr);
			TelemetryMetricsService.NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr, "m_TelemetryMetricsInstanceWrapper");
			TelemetryMetricsService.NativeMethodInfoPtr__ctor_Public_Void_ITelemetryMetricsInstanceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr, 100663526);
			TelemetryMetricsService.NativeMethodInfoPtr_ExecuteTimedAction_Public_Virtual_Final_New_Void_Action_TelemetryMetricDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr, 100663527);
			TelemetryMetricsService.NativeMethodInfoPtr_CreateAndStartMetricEvent_Public_Virtual_Final_New_ITelemetryMetricEvent_TelemetryMetricDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricsService>.NativeClassPtr, 100663528);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x000027B0 File Offset: 0x000009B0
		public TelemetryMetricsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000C9F4 File Offset: 0x0000ABF4
		public unsafe ITelemetryMetricsInstanceWrapper m_TelemetryMetricsInstanceWrapper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsService.NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITelemetryMetricsInstanceWrapper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricsService.NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeFieldInfoPtr_m_TelemetryMetricsInstanceWrapper;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ITelemetryMetricsInstanceWrapper_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteTimedAction_Public_Virtual_Final_New_Void_Action_TelemetryMetricDefinition_0;

		// Token: 0x04000179 RID: 377
		private static readonly IntPtr NativeMethodInfoPtr_CreateAndStartMetricEvent_Public_Virtual_Final_New_ITelemetryMetricEvent_TelemetryMetricDefinition_0;
	}
}
