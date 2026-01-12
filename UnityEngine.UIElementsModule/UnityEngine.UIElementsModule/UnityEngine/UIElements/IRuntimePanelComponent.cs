using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UIElements
{
	// Token: 0x02000061 RID: 97
	public class IRuntimePanelComponent : Il2CppObjectBase
	{
		// Token: 0x17000165 RID: 357
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00017844 File Offset: 0x00015A44
		public unsafe virtual IPanel panel
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRuntimePanelComponent.NativeMethodInfoPtr_set_panel_Public_Abstract_Virtual_New_set_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x000178A8 File Offset: 0x00015AA8
		// Note: this type is marked as 'beforefieldinit'.
		static IRuntimePanelComponent()
		{
			Il2CppClassPointerStore<IRuntimePanelComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IRuntimePanelComponent");
			IRuntimePanelComponent.NativeMethodInfoPtr_set_panel_Public_Abstract_Virtual_New_set_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRuntimePanelComponent>.NativeClassPtr, 100663832);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000069D2 File Offset: 0x00004BD2
		public IRuntimePanelComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_set_panel_Public_Abstract_Virtual_New_set_Void_IPanel_0;
	}
}
