using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200004F RID: 79
	public static class Windows : Object
	{
		// Token: 0x06000608 RID: 1544 RVA: 0x0001FCF8 File Offset: 0x0001DEF8
		// Note: this type is marked as 'beforefieldinit'.
		static Windows()
		{
			Il2CppClassPointerStore<Windows>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "Windows");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Windows>.NativeClassPtr);
			Windows.NativeFieldInfoPtr_AudioDeviceOutputName_Vive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Windows>.NativeClassPtr, "AudioDeviceOutputName_Vive");
			Windows.NativeFieldInfoPtr_AudioDeviceOutputName_Rift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Windows>.NativeClassPtr, "AudioDeviceOutputName_Rift");
		}

		// Token: 0x06000609 RID: 1545 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public Windows(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0001FD50 File Offset: 0x0001DF50
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0001FD70 File Offset: 0x0001DF70
		public unsafe static string AudioDeviceOutputName_Vive
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Windows.NativeFieldInfoPtr_AudioDeviceOutputName_Vive, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Windows.NativeFieldInfoPtr_AudioDeviceOutputName_Vive, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0001FD88 File Offset: 0x0001DF88
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0001FDA8 File Offset: 0x0001DFA8
		public unsafe static string AudioDeviceOutputName_Rift
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Windows.NativeFieldInfoPtr_AudioDeviceOutputName_Rift, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Windows.NativeFieldInfoPtr_AudioDeviceOutputName_Rift, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeFieldInfoPtr_AudioDeviceOutputName_Vive;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeFieldInfoPtr_AudioDeviceOutputName_Rift;

		// Token: 0x02000050 RID: 80
		public enum VideoApi
		{
			// Token: 0x04000559 RID: 1369
			MediaFoundation,
			// Token: 0x0400055A RID: 1370
			DirectShow,
			// Token: 0x0400055B RID: 1371
			WinRT
		}

		// Token: 0x02000051 RID: 81
		public enum AudioOutput
		{
			// Token: 0x0400055D RID: 1373
			System,
			// Token: 0x0400055E RID: 1374
			Unity,
			// Token: 0x0400055F RID: 1375
			FacebookAudio360,
			// Token: 0x04000560 RID: 1376
			None
		}
	}
}
