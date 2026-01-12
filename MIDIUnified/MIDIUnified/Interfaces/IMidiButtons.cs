using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000117 RID: 279
	public class IMidiButtons : Il2CppObjectBase
	{
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x000540A8 File Offset: 0x000522A8
		public unsafe virtual SortedDictionary<int, IMidiButton> Buttons
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiButtons.NativeMethodInfoPtr_get_Buttons_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiButton_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiButton>>(intPtr3) : null;
			}
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00054109 File Offset: 0x00052309
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiButtons()
		{
			Il2CppClassPointerStore<IMidiButtons>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiButtons");
			IMidiButtons.NativeMethodInfoPtr_get_Buttons_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiButtons>.NativeClassPtr, 100665270);
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiButtons(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000EAA RID: 3754
		private static readonly IntPtr NativeMethodInfoPtr_get_Buttons_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiButton_0;
	}
}
