using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x0200003F RID: 63
	public class ITelemetryMetricsService : Il2CppObjectBase
	{
		// Token: 0x060001EC RID: 492 RVA: 0x0000B190 File Offset: 0x00009390
		[CallerCount(0)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryMetricsService.NativeMethodInfoPtr_ExecuteTimedAction_Public_Abstract_Virtual_New_Void_Action_TelemetryMetricDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000B211 File Offset: 0x00009411
		// Note: this type is marked as 'beforefieldinit'.
		static ITelemetryMetricsService()
		{
			Il2CppClassPointerStore<ITelemetryMetricsService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "ITelemetryMetricsService");
			ITelemetryMetricsService.NativeMethodInfoPtr_ExecuteTimedAction_Public_Abstract_Virtual_New_Void_Action_TelemetryMetricDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryMetricsService>.NativeClassPtr, 100663508);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x000025C6 File Offset: 0x000007C6
		public ITelemetryMetricsService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteTimedAction_Public_Abstract_Virtual_New_Void_Action_TelemetryMetricDefinition_0;
	}
}
