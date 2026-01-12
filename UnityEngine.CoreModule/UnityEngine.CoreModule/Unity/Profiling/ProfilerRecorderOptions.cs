using System;

namespace Unity.Profiling
{
	// Token: 0x0200000D RID: 13
	[Flags]
	public enum ProfilerRecorderOptions
	{
		// Token: 0x04000028 RID: 40
		None = 0,
		// Token: 0x04000029 RID: 41
		StartImmediately = 1,
		// Token: 0x0400002A RID: 42
		KeepAliveDuringDomainReload = 2,
		// Token: 0x0400002B RID: 43
		CollectOnlyOnCurrentThread = 4,
		// Token: 0x0400002C RID: 44
		WrapAroundWhenCapacityReached = 8,
		// Token: 0x0400002D RID: 45
		SumAllSamplesInFrame = 16,
		// Token: 0x0400002E RID: 46
		GpuRecorder = 64,
		// Token: 0x0400002F RID: 47
		Default = 24
	}
}
