using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x0200030E RID: 782
	[OriginalName("mscorlib.dll", "System.Threading.Tasks", "TaskCreationOptions")]
	[Flags]
	public enum TaskCreationOptions
	{
		// Token: 0x04002262 RID: 8802
		None = 0,
		// Token: 0x04002263 RID: 8803
		PreferFairness = 1,
		// Token: 0x04002264 RID: 8804
		LongRunning = 2,
		// Token: 0x04002265 RID: 8805
		AttachedToParent = 4,
		// Token: 0x04002266 RID: 8806
		DenyChildAttach = 8,
		// Token: 0x04002267 RID: 8807
		HideScheduler = 16,
		// Token: 0x04002268 RID: 8808
		RunContinuationsAsynchronously = 64
	}
}
