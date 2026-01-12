using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000052 RID: 82
	public static class WindowsUWP : Object
	{
		// Token: 0x0600060E RID: 1550 RVA: 0x0001FDBD File Offset: 0x0001DFBD
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsUWP()
		{
			Il2CppClassPointerStore<WindowsUWP>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "WindowsUWP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsUWP>.NativeClassPtr);
		}

		// Token: 0x0600060F RID: 1551 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public WindowsUWP(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x02000053 RID: 83
		public enum VideoApi
		{
			// Token: 0x04000562 RID: 1378
			MediaFoundation,
			// Token: 0x04000563 RID: 1379
			WinRT
		}

		// Token: 0x02000054 RID: 84
		public enum AudioOutput
		{
			// Token: 0x04000565 RID: 1381
			System,
			// Token: 0x04000566 RID: 1382
			Unity,
			// Token: 0x04000567 RID: 1383
			FacebookAudio360,
			// Token: 0x04000568 RID: 1384
			None
		}
	}
}
