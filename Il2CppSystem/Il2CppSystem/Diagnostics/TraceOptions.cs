using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000113 RID: 275
	[OriginalName("System.dll", "System.Diagnostics", "TraceOptions")]
	[Flags]
	public enum TraceOptions
	{
		// Token: 0x04000BFA RID: 3066
		None = 0,
		// Token: 0x04000BFB RID: 3067
		LogicalOperationStack = 1,
		// Token: 0x04000BFC RID: 3068
		DateTime = 2,
		// Token: 0x04000BFD RID: 3069
		Timestamp = 4,
		// Token: 0x04000BFE RID: 3070
		ProcessId = 8,
		// Token: 0x04000BFF RID: 3071
		ThreadId = 16,
		// Token: 0x04000C00 RID: 3072
		Callstack = 32
	}
}
