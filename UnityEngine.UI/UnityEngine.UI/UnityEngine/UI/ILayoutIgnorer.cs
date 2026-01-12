using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.UI
{
	// Token: 0x0200004B RID: 75
	public class ILayoutIgnorer : Il2CppObjectBase
	{
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0001A5EC File Offset: 0x000187EC
		public unsafe virtual bool ignoreLayout
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ILayoutIgnorer.NativeMethodInfoPtr_get_ignoreLayout_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001A647 File Offset: 0x00018847
		// Note: this type is marked as 'beforefieldinit'.
		static ILayoutIgnorer()
		{
			Il2CppClassPointerStore<ILayoutIgnorer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "ILayoutIgnorer");
			ILayoutIgnorer.NativeMethodInfoPtr_get_ignoreLayout_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ILayoutIgnorer>.NativeClassPtr, 100663988);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00003366 File Offset: 0x00001566
		public ILayoutIgnorer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_get_ignoreLayout_Public_Abstract_Virtual_New_get_Boolean_0;
	}
}
