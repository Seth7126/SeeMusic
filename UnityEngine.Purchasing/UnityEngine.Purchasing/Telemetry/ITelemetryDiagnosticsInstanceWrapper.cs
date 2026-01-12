using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Unity.Services.Core.Telemetry.Internal;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000037 RID: 55
	public class ITelemetryDiagnosticsInstanceWrapper : Il2CppObjectBase
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x0000A414 File Offset: 0x00008614
		[CallerCount(0)]
		public unsafe virtual void SetDiagnosticsInstance(IDiagnostics diagnosticsInstance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(diagnosticsInstance);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SetDiagnosticsInstance_Public_Abstract_Virtual_New_Void_IDiagnostics_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000A478 File Offset: 0x00008678
		[CallerCount(0)]
		public unsafe virtual void SendDiagnostic(string diagnosticName, string diagnosticException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(diagnosticName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(diagnosticException);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000A4F4 File Offset: 0x000086F4
		// Note: this type is marked as 'beforefieldinit'.
		static ITelemetryDiagnosticsInstanceWrapper()
		{
			Il2CppClassPointerStore<ITelemetryDiagnosticsInstanceWrapper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "ITelemetryDiagnosticsInstanceWrapper");
			ITelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SetDiagnosticsInstance_Public_Abstract_Virtual_New_Void_IDiagnostics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663491);
			ITelemetryDiagnosticsInstanceWrapper.NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryDiagnosticsInstanceWrapper>.NativeClassPtr, 100663492);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000025C6 File Offset: 0x000007C6
		public ITelemetryDiagnosticsInstanceWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_SetDiagnosticsInstance_Public_Abstract_Virtual_New_Void_IDiagnostics_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_String_0;
	}
}
