using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace UnityEngine.Timeline
{
	// Token: 0x0200002E RID: 46
	public class INotificationOptionProvider : Il2CppObjectBase
	{
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600032B RID: 811 RVA: 0x000122C8 File Offset: 0x000104C8
		public unsafe virtual NotificationFlags flags
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), INotificationOptionProvider.NativeMethodInfoPtr_get_flags_Public_Abstract_Virtual_New_get_NotificationFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00012323 File Offset: 0x00010523
		// Note: this type is marked as 'beforefieldinit'.
		static INotificationOptionProvider()
		{
			Il2CppClassPointerStore<INotificationOptionProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "INotificationOptionProvider");
			INotificationOptionProvider.NativeMethodInfoPtr_get_flags_Public_Abstract_Virtual_New_get_NotificationFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<INotificationOptionProvider>.NativeClassPtr, 100663753);
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000072E6 File Offset: 0x000054E6
		public INotificationOptionProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_get_flags_Public_Abstract_Virtual_New_get_NotificationFlags_0;
	}
}
