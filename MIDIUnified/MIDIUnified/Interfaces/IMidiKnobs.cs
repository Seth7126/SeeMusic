using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000126 RID: 294
	public class IMidiKnobs : Il2CppObjectBase
	{
		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x00056E78 File Offset: 0x00055078
		public unsafe virtual SortedDictionary<int, IMidiKnob> Knobs
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiKnobs.NativeMethodInfoPtr_get_Knobs_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiKnob_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiKnob>>(intPtr3) : null;
			}
		}

		// Token: 0x060012EF RID: 4847 RVA: 0x00056ED9 File Offset: 0x000550D9
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiKnobs()
		{
			Il2CppClassPointerStore<IMidiKnobs>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiKnobs");
			IMidiKnobs.NativeMethodInfoPtr_get_Knobs_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiKnob_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiKnobs>.NativeClassPtr, 100665361);
		}

		// Token: 0x060012F0 RID: 4848 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiKnobs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F1B RID: 3867
		private static readonly IntPtr NativeMethodInfoPtr_get_Knobs_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiKnob_0;
	}
}
