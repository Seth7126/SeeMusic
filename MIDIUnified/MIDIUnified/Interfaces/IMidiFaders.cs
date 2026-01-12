using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x0200011F RID: 287
	public class IMidiFaders : Il2CppObjectBase
	{
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x00054EFC File Offset: 0x000530FC
		public unsafe virtual SortedDictionary<int, IMidiFader> Faders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiFaders.NativeMethodInfoPtr_get_Faders_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiFader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiFader>>(intPtr3) : null;
			}
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00054F5D File Offset: 0x0005315D
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiFaders()
		{
			Il2CppClassPointerStore<IMidiFaders>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiFaders");
			IMidiFaders.NativeMethodInfoPtr_get_Faders_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiFader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiFaders>.NativeClassPtr, 100665297);
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiFaders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000ED3 RID: 3795
		private static readonly IntPtr NativeMethodInfoPtr_get_Faders_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiFader_0;
	}
}
