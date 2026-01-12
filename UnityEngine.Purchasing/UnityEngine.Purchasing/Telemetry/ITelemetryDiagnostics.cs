using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000036 RID: 54
	public class ITelemetryDiagnostics : Il2CppObjectBase
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x0000A368 File Offset: 0x00008568
		[CallerCount(0)]
		public unsafe virtual void SendDiagnostic(string diagnosticName, Exception e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(diagnosticName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(e);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITelemetryDiagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_Exception_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000A3E4 File Offset: 0x000085E4
		// Note: this type is marked as 'beforefieldinit'.
		static ITelemetryDiagnostics()
		{
			Il2CppClassPointerStore<ITelemetryDiagnostics>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "ITelemetryDiagnostics");
			ITelemetryDiagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITelemetryDiagnostics>.NativeClassPtr, 100663490);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x000025C6 File Offset: 0x000007C6
		public ITelemetryDiagnostics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_Exception_0;
	}
}
