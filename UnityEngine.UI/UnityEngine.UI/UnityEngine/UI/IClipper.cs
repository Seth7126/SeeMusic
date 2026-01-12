using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UI
{
	// Token: 0x0200000C RID: 12
	public class IClipper : Il2CppObjectBase
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00004B24 File Offset: 0x00002D24
		[CallerCount(0)]
		public unsafe virtual void PerformClipping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IClipper.NativeMethodInfoPtr_PerformClipping_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004B71 File Offset: 0x00002D71
		// Note: this type is marked as 'beforefieldinit'.
		static IClipper()
		{
			Il2CppClassPointerStore<IClipper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "IClipper");
			IClipper.NativeMethodInfoPtr_PerformClipping_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IClipper>.NativeClassPtr, 100663376);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00003366 File Offset: 0x00001566
		public IClipper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_PerformClipping_Public_Abstract_Virtual_New_Void_0;
	}
}
