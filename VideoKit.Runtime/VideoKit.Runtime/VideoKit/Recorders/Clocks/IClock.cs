using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;

namespace VideoKit.Recorders.Clocks
{
	// Token: 0x02000085 RID: 133
	public class IClock : Il2CppObjectBase
	{
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0001E834 File Offset: 0x0001CA34
		public unsafe virtual long timestamp
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IClock.NativeMethodInfoPtr_get_timestamp_Public_Abstract_Virtual_New_get_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0001E88F File Offset: 0x0001CA8F
		// Note: this type is marked as 'beforefieldinit'.
		static IClock()
		{
			Il2CppClassPointerStore<IClock>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Clocks", "IClock");
			IClock.NativeMethodInfoPtr_get_timestamp_Public_Abstract_Virtual_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IClock>.NativeClassPtr, 100663916);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0001D1A7 File Offset: 0x0001B3A7
		public IClock(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_get_timestamp_Public_Abstract_Virtual_New_get_Int64_0;
	}
}
