using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000003 RID: 3
	public class IDiagnostics : Il2CppObjectBase
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002074 File Offset: 0x00000274
		[CallerCount(0)]
		public unsafe virtual void SendDiagnostic(string name, string message, IDictionary<string, string> tags = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_String_IDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002108 File Offset: 0x00000308
		// Note: this type is marked as 'beforefieldinit'.
		static IDiagnostics()
		{
			Il2CppClassPointerStore<IDiagnostics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Telemetry.Internal", "IDiagnostics");
			IDiagnostics.NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_String_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiagnostics>.NativeClassPtr, 100663297);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000206B File Offset: 0x0000026B
		public IDiagnostics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_SendDiagnostic_Public_Abstract_Virtual_New_Void_String_String_IDictionary_2_String_String_0;
	}
}
