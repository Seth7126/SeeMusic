using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core.Configuration
{
	// Token: 0x02000007 RID: 7
	public class IConfigurationLoader : Il2CppObjectBase
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002860 File Offset: 0x00000A60
		[CallerCount(0)]
		public unsafe virtual Task<SerializableProjectConfiguration> GetConfigAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IConfigurationLoader.NativeMethodInfoPtr_GetConfigAsync_Public_Abstract_Virtual_New_Task_1_SerializableProjectConfiguration_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<SerializableProjectConfiguration>>(intPtr3) : null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000028C1 File Offset: 0x00000AC1
		// Note: this type is marked as 'beforefieldinit'.
		static IConfigurationLoader()
		{
			Il2CppClassPointerStore<IConfigurationLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Configuration.dll", "Unity.Services.Core.Configuration", "IConfigurationLoader");
			IConfigurationLoader.NativeMethodInfoPtr_GetConfigAsync_Public_Abstract_Virtual_New_Task_1_SerializableProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IConfigurationLoader>.NativeClassPtr, 100663312);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000028F0 File Offset: 0x00000AF0
		public IConfigurationLoader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_GetConfigAsync_Public_Abstract_Virtual_New_Task_1_SerializableProjectConfiguration_0;
	}
}
