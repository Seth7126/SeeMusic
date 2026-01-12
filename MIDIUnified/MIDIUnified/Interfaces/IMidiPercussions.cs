using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Interfaces
{
	// Token: 0x02000129 RID: 297
	public class IMidiPercussions : Il2CppObjectBase
	{
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x00057234 File Offset: 0x00055434
		public unsafe virtual SortedDictionary<int, IMidiPercussion> Perscussions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMidiPercussions.NativeMethodInfoPtr_get_Perscussions_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiPercussion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortedDictionary<int, IMidiPercussion>>(intPtr3) : null;
			}
		}

		// Token: 0x060012FF RID: 4863 RVA: 0x00057295 File Offset: 0x00055495
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiPercussions()
		{
			Il2CppClassPointerStore<IMidiPercussions>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Interfaces", "IMidiPercussions");
			IMidiPercussions.NativeMethodInfoPtr_get_Perscussions_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiPercussion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMidiPercussions>.NativeClassPtr, 100665367);
		}

		// Token: 0x06001300 RID: 4864 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiPercussions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F23 RID: 3875
		private static readonly IntPtr NativeMethodInfoPtr_get_Perscussions_Public_Abstract_Virtual_New_get_SortedDictionary_2_Int32_IMidiPercussion_0;
	}
}
