using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace Unity.Profiling
{
	// Token: 0x0200001A RID: 26
	public sealed class ProfilerRecorderDebugView : Object
	{
		// Token: 0x06000095 RID: 149 RVA: 0x000039CD File Offset: 0x00001BCD
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilerRecorderDebugView()
		{
			Il2CppClassPointerStore<ProfilerRecorderDebugView>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Profiling", "ProfilerRecorderDebugView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilerRecorderDebugView>.NativeClassPtr);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000039F2 File Offset: 0x00001BF2
		public ProfilerRecorderDebugView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0000386C File Offset: 0x00001A6C
		public Il2CppStructArray<ProfilerRecorderSample> Items
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}
	}
}
