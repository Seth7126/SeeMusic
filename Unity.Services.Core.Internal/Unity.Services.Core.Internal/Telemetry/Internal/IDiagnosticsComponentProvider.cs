using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000004 RID: 4
	public class IDiagnosticsComponentProvider : Il2CppObjectBase
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002138 File Offset: 0x00000338
		[CallerCount(0)]
		public unsafe virtual Task<IDiagnosticsFactory> CreateDiagnosticsComponents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiagnosticsComponentProvider.NativeMethodInfoPtr_CreateDiagnosticsComponents_Public_Abstract_Virtual_New_Task_1_IDiagnosticsFactory_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IDiagnosticsFactory>>(intPtr3) : null;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000219C File Offset: 0x0000039C
		[CallerCount(0)]
		public unsafe virtual Task<string> GetSerializedProjectConfigurationAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDiagnosticsComponentProvider.NativeMethodInfoPtr_GetSerializedProjectConfigurationAsync_Public_Abstract_Virtual_New_Task_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002200 File Offset: 0x00000400
		// Note: this type is marked as 'beforefieldinit'.
		static IDiagnosticsComponentProvider()
		{
			Il2CppClassPointerStore<IDiagnosticsComponentProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Telemetry.Internal", "IDiagnosticsComponentProvider");
			IDiagnosticsComponentProvider.NativeMethodInfoPtr_CreateDiagnosticsComponents_Public_Abstract_Virtual_New_Task_1_IDiagnosticsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiagnosticsComponentProvider>.NativeClassPtr, 100663298);
			IDiagnosticsComponentProvider.NativeMethodInfoPtr_GetSerializedProjectConfigurationAsync_Public_Abstract_Virtual_New_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDiagnosticsComponentProvider>.NativeClassPtr, 100663299);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000206B File Offset: 0x0000026B
		public IDiagnosticsComponentProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_CreateDiagnosticsComponents_Public_Abstract_Virtual_New_Task_1_IDiagnosticsFactory_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedProjectConfigurationAsync_Public_Abstract_Virtual_New_Task_1_String_0;
	}
}
