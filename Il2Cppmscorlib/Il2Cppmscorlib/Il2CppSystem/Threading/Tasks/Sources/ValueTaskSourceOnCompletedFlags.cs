using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading.Tasks.Sources
{
	// Token: 0x0200033A RID: 826
	[OriginalName("mscorlib.dll", "System.Threading.Tasks.Sources", "ValueTaskSourceOnCompletedFlags")]
	[Flags]
	public enum ValueTaskSourceOnCompletedFlags
	{
		// Token: 0x04002348 RID: 9032
		None = 0,
		// Token: 0x04002349 RID: 9033
		UseSchedulingContext = 1,
		// Token: 0x0400234A RID: 9034
		FlowExecutionContext = 2
	}
}
