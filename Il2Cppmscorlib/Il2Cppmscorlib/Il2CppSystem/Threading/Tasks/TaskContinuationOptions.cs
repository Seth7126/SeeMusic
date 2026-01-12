using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x02000310 RID: 784
	[OriginalName("mscorlib.dll", "System.Threading.Tasks", "TaskContinuationOptions")]
	[Flags]
	public enum TaskContinuationOptions
	{
		// Token: 0x04002272 RID: 8818
		None = 0,
		// Token: 0x04002273 RID: 8819
		PreferFairness = 1,
		// Token: 0x04002274 RID: 8820
		LongRunning = 2,
		// Token: 0x04002275 RID: 8821
		AttachedToParent = 4,
		// Token: 0x04002276 RID: 8822
		DenyChildAttach = 8,
		// Token: 0x04002277 RID: 8823
		HideScheduler = 16,
		// Token: 0x04002278 RID: 8824
		LazyCancellation = 32,
		// Token: 0x04002279 RID: 8825
		RunContinuationsAsynchronously = 64,
		// Token: 0x0400227A RID: 8826
		NotOnRanToCompletion = 65536,
		// Token: 0x0400227B RID: 8827
		NotOnFaulted = 131072,
		// Token: 0x0400227C RID: 8828
		NotOnCanceled = 262144,
		// Token: 0x0400227D RID: 8829
		OnlyOnRanToCompletion = 393216,
		// Token: 0x0400227E RID: 8830
		OnlyOnFaulted = 327680,
		// Token: 0x0400227F RID: 8831
		OnlyOnCanceled = 196608,
		// Token: 0x04002280 RID: 8832
		ExecuteSynchronously = 524288
	}
}
