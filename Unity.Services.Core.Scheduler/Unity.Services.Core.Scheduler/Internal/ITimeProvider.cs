using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;

namespace Unity.Services.Core.Scheduler.Internal
{
	// Token: 0x02000008 RID: 8
	public class ITimeProvider : Il2CppObjectBase
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000036F0 File Offset: 0x000018F0
		public unsafe virtual DateTime Now
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ITimeProvider.NativeMethodInfoPtr_get_Now_Public_Abstract_Virtual_New_get_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000374B File Offset: 0x0000194B
		// Note: this type is marked as 'beforefieldinit'.
		static ITimeProvider()
		{
			Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Scheduler.dll", "Unity.Services.Core.Scheduler.Internal", "ITimeProvider");
			ITimeProvider.NativeMethodInfoPtr_get_Now_Public_Abstract_Virtual_New_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ITimeProvider>.NativeClassPtr, 100663326);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000377A File Offset: 0x0000197A
		public ITimeProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_get_Now_Public_Abstract_Virtual_New_get_DateTime_0;
	}
}
