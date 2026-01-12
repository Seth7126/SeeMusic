using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000055 RID: 85
	public static class Android : Object
	{
		// Token: 0x06000610 RID: 1552 RVA: 0x0001FDE4 File Offset: 0x0001DFE4
		// Note: this type is marked as 'beforefieldinit'.
		static Android()
		{
			Il2CppClassPointerStore<Android>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "Android");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Android>.NativeClassPtr);
			Android.NativeFieldInfoPtr_Default_MinBufferTimeMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Android>.NativeClassPtr, "Default_MinBufferTimeMs");
			Android.NativeFieldInfoPtr_Default_MaxBufferTimeMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Android>.NativeClassPtr, "Default_MaxBufferTimeMs");
			Android.NativeFieldInfoPtr_Default_BufferForPlaybackMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Android>.NativeClassPtr, "Default_BufferForPlaybackMs");
			Android.NativeFieldInfoPtr_Default_BufferForPlaybackAfterRebufferMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Android>.NativeClassPtr, "Default_BufferForPlaybackAfterRebufferMs");
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public Android(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0001FE64 File Offset: 0x0001E064
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x0001FE82 File Offset: 0x0001E082
		public unsafe static int Default_MinBufferTimeMs
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Android.NativeFieldInfoPtr_Default_MinBufferTimeMs, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Android.NativeFieldInfoPtr_Default_MinBufferTimeMs, (void*)(&value));
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0001FE94 File Offset: 0x0001E094
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0001FEB2 File Offset: 0x0001E0B2
		public unsafe static int Default_MaxBufferTimeMs
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Android.NativeFieldInfoPtr_Default_MaxBufferTimeMs, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Android.NativeFieldInfoPtr_Default_MaxBufferTimeMs, (void*)(&value));
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0001FEC4 File Offset: 0x0001E0C4
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0001FEE2 File Offset: 0x0001E0E2
		public unsafe static int Default_BufferForPlaybackMs
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Android.NativeFieldInfoPtr_Default_BufferForPlaybackMs, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Android.NativeFieldInfoPtr_Default_BufferForPlaybackMs, (void*)(&value));
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001FEF4 File Offset: 0x0001E0F4
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0001FF12 File Offset: 0x0001E112
		public unsafe static int Default_BufferForPlaybackAfterRebufferMs
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Android.NativeFieldInfoPtr_Default_BufferForPlaybackAfterRebufferMs, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Android.NativeFieldInfoPtr_Default_BufferForPlaybackAfterRebufferMs, (void*)(&value));
			}
		}

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeFieldInfoPtr_Default_MinBufferTimeMs;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeFieldInfoPtr_Default_MaxBufferTimeMs;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeFieldInfoPtr_Default_BufferForPlaybackMs;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeFieldInfoPtr_Default_BufferForPlaybackAfterRebufferMs;

		// Token: 0x02000056 RID: 86
		public enum VideoApi
		{
			// Token: 0x0400056E RID: 1390
			MediaPlayer = 1,
			// Token: 0x0400056F RID: 1391
			ExoPlayer
		}

		// Token: 0x02000057 RID: 87
		public enum AudioOutput
		{
			// Token: 0x04000571 RID: 1393
			System,
			// Token: 0x04000572 RID: 1394
			Unity,
			// Token: 0x04000573 RID: 1395
			FacebookAudio360
		}

		// Token: 0x02000058 RID: 88
		public enum TextureFiltering
		{
			// Token: 0x04000575 RID: 1397
			Point,
			// Token: 0x04000576 RID: 1398
			Bilinear,
			// Token: 0x04000577 RID: 1399
			Trilinear
		}
	}
}
