using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000AB RID: 171
	public class IDebugDisplaySettingsData : Il2CppObjectBase
	{
		// Token: 0x06000A19 RID: 2585 RVA: 0x0002F568 File Offset: 0x0002D768
		[CallerCount(0)]
		public unsafe virtual IDebugDisplaySettingsPanelDisposable CreatePanel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsData.NativeMethodInfoPtr_CreatePanel_Public_Abstract_Virtual_New_IDebugDisplaySettingsPanelDisposable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDebugDisplaySettingsPanelDisposable>(intPtr3) : null;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0002F5C9 File Offset: 0x0002D7C9
		// Note: this type is marked as 'beforefieldinit'.
		static IDebugDisplaySettingsData()
		{
			Il2CppClassPointerStore<IDebugDisplaySettingsData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "IDebugDisplaySettingsData");
			IDebugDisplaySettingsData.NativeMethodInfoPtr_CreatePanel_Public_Abstract_Virtual_New_IDebugDisplaySettingsPanelDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsData>.NativeClassPtr, 100664346);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x00011722 File Offset: 0x0000F922
		public IDebugDisplaySettingsData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeMethodInfoPtr_CreatePanel_Public_Abstract_Virtual_New_IDebugDisplaySettingsPanelDisposable_0;
	}
}
