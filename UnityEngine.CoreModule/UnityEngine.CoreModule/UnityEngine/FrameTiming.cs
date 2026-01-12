using System;

namespace UnityEngine
{
	// Token: 0x02000B91 RID: 2961
	public struct FrameTiming
	{
		// Token: 0x040025A5 RID: 9637
		public ulong cpuTimePresentCalled;

		// Token: 0x040025A6 RID: 9638
		public double cpuFrameTime;

		// Token: 0x040025A7 RID: 9639
		public ulong cpuTimeFrameComplete;

		// Token: 0x040025A8 RID: 9640
		public double gpuFrameTime;

		// Token: 0x040025A9 RID: 9641
		public float heightScale;

		// Token: 0x040025AA RID: 9642
		public float widthScale;

		// Token: 0x040025AB RID: 9643
		public uint syncInterval;
	}
}
