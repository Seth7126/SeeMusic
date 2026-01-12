using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x020002E5 RID: 741
	public class IComponent : Il2CppObjectBase
	{
		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06002A77 RID: 10871 RVA: 0x000D4C9C File Offset: 0x000D2E9C
		public unsafe virtual ISite Site
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IComponent.NativeMethodInfoPtr_get_Site_Public_Abstract_Virtual_New_get_ISite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISite>(intPtr3) : null;
			}
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x000D4CFD File Offset: 0x000D2EFD
		// Note: this type is marked as 'beforefieldinit'.
		static IComponent()
		{
			Il2CppClassPointerStore<IComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "IComponent");
			IComponent.NativeMethodInfoPtr_get_Site_Public_Abstract_Virtual_New_get_ISite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IComponent>.NativeClassPtr, 100668402);
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x00014B1A File Offset: 0x00012D1A
		public IComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400215D RID: 8541
		private static readonly IntPtr NativeMethodInfoPtr_get_Site_Public_Abstract_Virtual_New_get_ISite_0;
	}
}
