using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200030F RID: 783
	[OriginalName("mscorlib.dll", "System.Threading.Tasks", "InternalTaskOptions")]
	[Flags]
	public enum InternalTaskOptions
	{
		// Token: 0x0400226A RID: 8810
		None = 0,
		// Token: 0x0400226B RID: 8811
		InternalOptionsMask = 65280,
		// Token: 0x0400226C RID: 8812
		ContinuationTask = 512,
		// Token: 0x0400226D RID: 8813
		PromiseTask = 1024,
		// Token: 0x0400226E RID: 8814
		LazyCancellation = 4096,
		// Token: 0x0400226F RID: 8815
		QueuedByRuntime = 8192,
		// Token: 0x04002270 RID: 8816
		DoNotDispose = 16384
	}
}
