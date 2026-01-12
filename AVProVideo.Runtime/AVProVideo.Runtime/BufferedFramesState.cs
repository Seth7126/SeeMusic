using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200005E RID: 94
	[StructLayout(2)]
	public struct BufferedFramesState
	{
		// Token: 0x0600061C RID: 1564 RVA: 0x0001FF48 File Offset: 0x0001E148
		// Note: this type is marked as 'beforefieldinit'.
		static BufferedFramesState()
		{
			Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "BufferedFramesState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr);
			BufferedFramesState.NativeFieldInfoPtr_freeFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr, "freeFrameCount");
			BufferedFramesState.NativeFieldInfoPtr_bufferedFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr, "bufferedFrameCount");
			BufferedFramesState.NativeFieldInfoPtr_minTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr, "minTimeStamp");
			BufferedFramesState.NativeFieldInfoPtr_maxTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr, "maxTimeStamp");
			BufferedFramesState.NativeFieldInfoPtr_prerolledCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr, "prerolledCount");
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x0001FFDC File Offset: 0x0001E1DC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BufferedFramesState>.NativeClassPtr, ref this));
		}

		// Token: 0x040005B5 RID: 1461
		private static readonly IntPtr NativeFieldInfoPtr_freeFrameCount;

		// Token: 0x040005B6 RID: 1462
		private static readonly IntPtr NativeFieldInfoPtr_bufferedFrameCount;

		// Token: 0x040005B7 RID: 1463
		private static readonly IntPtr NativeFieldInfoPtr_minTimeStamp;

		// Token: 0x040005B8 RID: 1464
		private static readonly IntPtr NativeFieldInfoPtr_maxTimeStamp;

		// Token: 0x040005B9 RID: 1465
		private static readonly IntPtr NativeFieldInfoPtr_prerolledCount;

		// Token: 0x040005BA RID: 1466
		[FieldOffset(0)]
		public int freeFrameCount;

		// Token: 0x040005BB RID: 1467
		[FieldOffset(4)]
		public int bufferedFrameCount;

		// Token: 0x040005BC RID: 1468
		[FieldOffset(8)]
		public long minTimeStamp;

		// Token: 0x040005BD RID: 1469
		[FieldOffset(16)]
		public long maxTimeStamp;

		// Token: 0x040005BE RID: 1470
		[FieldOffset(24)]
		public int prerolledCount;
	}
}
