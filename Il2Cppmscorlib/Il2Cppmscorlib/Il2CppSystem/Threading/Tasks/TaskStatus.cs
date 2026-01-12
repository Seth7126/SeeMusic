using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002F4 RID: 756
	[OriginalName("mscorlib.dll", "System.Threading.Tasks", "TaskStatus")]
	public enum TaskStatus
	{
		// Token: 0x0400215B RID: 8539
		Created,
		// Token: 0x0400215C RID: 8540
		WaitingForActivation,
		// Token: 0x0400215D RID: 8541
		WaitingToRun,
		// Token: 0x0400215E RID: 8542
		Running,
		// Token: 0x0400215F RID: 8543
		WaitingForChildrenToComplete,
		// Token: 0x04002160 RID: 8544
		RanToCompletion,
		// Token: 0x04002161 RID: 8545
		Canceled,
		// Token: 0x04002162 RID: 8546
		Faulted
	}
}
