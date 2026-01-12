using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UI
{
	// Token: 0x0200002C RID: 44
	public class IMaskable : Il2CppObjectBase
	{
		// Token: 0x060002E5 RID: 741 RVA: 0x00010028 File Offset: 0x0000E228
		[CallerCount(0)]
		public unsafe virtual void RecalculateMasking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMaskable.NativeMethodInfoPtr_RecalculateMasking_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00010075 File Offset: 0x0000E275
		// Note: this type is marked as 'beforefieldinit'.
		static IMaskable()
		{
			Il2CppClassPointerStore<IMaskable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "IMaskable");
			IMaskable.NativeMethodInfoPtr_RecalculateMasking_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMaskable>.NativeClassPtr, 100663686);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00003366 File Offset: 0x00001566
		public IMaskable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeMethodInfoPtr_RecalculateMasking_Public_Abstract_Virtual_New_Void_0;
	}
}
