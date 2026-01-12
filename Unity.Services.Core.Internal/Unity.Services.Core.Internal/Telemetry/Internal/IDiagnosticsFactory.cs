using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000005 RID: 5
	public class IDiagnosticsFactory : Il2CppObjectBase
	{
		// Token: 0x0600000A RID: 10 RVA: 0x00002250 File Offset: 0x00000450
		[CallerCount(0)]
		public unsafe virtual IDiagnostics Create(string packageName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiagnosticsFactory.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_IDiagnostics_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnostics>(intPtr3) : null;
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022C8 File Offset: 0x000004C8
		// Note: this type is marked as 'beforefieldinit'.
		static IDiagnosticsFactory()
		{
			Il2CppClassPointerStore<IDiagnosticsFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Telemetry.Internal", "IDiagnosticsFactory");
			IDiagnosticsFactory.NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_IDiagnostics_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiagnosticsFactory>.NativeClassPtr, 100663300);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000206B File Offset: 0x0000026B
		public IDiagnosticsFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Abstract_Virtual_New_IDiagnostics_String_0;
	}
}
