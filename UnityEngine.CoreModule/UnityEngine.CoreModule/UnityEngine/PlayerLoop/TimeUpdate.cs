using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.PlayerLoop
{
	// Token: 0x02000763 RID: 1891
	[StructLayout(2)]
	public struct TimeUpdate
	{
		// Token: 0x06002836 RID: 10294 RVA: 0x00080A33 File Offset: 0x0007EC33
		// Note: this type is marked as 'beforefieldinit'.
		static TimeUpdate()
		{
			Il2CppClassPointerStore<TimeUpdate>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.PlayerLoop", "TimeUpdate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeUpdate>.NativeClassPtr);
		}

		// Token: 0x06002837 RID: 10295 RVA: 0x00080A58 File Offset: 0x0007EC58
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeUpdate>.NativeClassPtr, ref this));
		}

		// Token: 0x02000764 RID: 1892
		[StructLayout(2)]
		public struct WaitForLastPresentationAndUpdateTime
		{
			// Token: 0x06002838 RID: 10296 RVA: 0x00080A6A File Offset: 0x0007EC6A
			// Note: this type is marked as 'beforefieldinit'.
			static WaitForLastPresentationAndUpdateTime()
			{
				Il2CppClassPointerStore<TimeUpdate.WaitForLastPresentationAndUpdateTime>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeUpdate>.NativeClassPtr, "WaitForLastPresentationAndUpdateTime");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeUpdate.WaitForLastPresentationAndUpdateTime>.NativeClassPtr);
			}

			// Token: 0x06002839 RID: 10297 RVA: 0x00080A8A File Offset: 0x0007EC8A
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeUpdate.WaitForLastPresentationAndUpdateTime>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000765 RID: 1893
		public struct ProfilerStartFrame
		{
		}
	}
}
