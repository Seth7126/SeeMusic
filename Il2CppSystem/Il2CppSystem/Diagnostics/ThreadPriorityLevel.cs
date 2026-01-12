using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000131 RID: 305
	[OriginalName("System.dll", "System.Diagnostics", "ThreadPriorityLevel")]
	public enum ThreadPriorityLevel
	{
		// Token: 0x04000E47 RID: 3655
		AboveNormal = 1,
		// Token: 0x04000E48 RID: 3656
		BelowNormal = -1,
		// Token: 0x04000E49 RID: 3657
		Highest = 2,
		// Token: 0x04000E4A RID: 3658
		Idle = -15,
		// Token: 0x04000E4B RID: 3659
		Lowest = -2,
		// Token: 0x04000E4C RID: 3660
		Normal = 0,
		// Token: 0x04000E4D RID: 3661
		TimeCritical = 15
	}
}
