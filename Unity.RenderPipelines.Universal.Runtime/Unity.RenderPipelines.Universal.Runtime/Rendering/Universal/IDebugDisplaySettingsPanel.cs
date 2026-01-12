using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000AC RID: 172
	public class IDebugDisplaySettingsPanel : Il2CppObjectBase
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0002F5F8 File Offset: 0x0002D7F8
		public unsafe virtual string PanelName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Abstract_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0002F650 File Offset: 0x0002D850
		public unsafe virtual Il2CppReferenceArray<DebugUI.Widget> Widgets
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IDebugDisplaySettingsPanel.NativeMethodInfoPtr_get_Widgets_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugUI.Widget>>(intPtr3) : null;
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002F6B4 File Offset: 0x0002D8B4
		// Note: this type is marked as 'beforefieldinit'.
		static IDebugDisplaySettingsPanel()
		{
			Il2CppClassPointerStore<IDebugDisplaySettingsPanel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "IDebugDisplaySettingsPanel");
			IDebugDisplaySettingsPanel.NativeMethodInfoPtr_get_PanelName_Public_Abstract_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsPanel>.NativeClassPtr, 100664347);
			IDebugDisplaySettingsPanel.NativeMethodInfoPtr_get_Widgets_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IDebugDisplaySettingsPanel>.NativeClassPtr, 100664348);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00011722 File Offset: 0x0000F922
		public IDebugDisplaySettingsPanel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeMethodInfoPtr_get_PanelName_Public_Abstract_Virtual_New_get_String_0;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr_get_Widgets_Public_Abstract_Virtual_New_get_Il2CppReferenceArray_1_Widget_0;
	}
}
