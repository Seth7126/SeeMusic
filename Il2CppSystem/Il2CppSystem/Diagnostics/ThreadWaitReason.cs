using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000133 RID: 307
	[OriginalName("System.dll", "System.Diagnostics", "ThreadWaitReason")]
	public enum ThreadWaitReason
	{
		// Token: 0x04000E58 RID: 3672
		EventPairHigh = 7,
		// Token: 0x04000E59 RID: 3673
		EventPairLow,
		// Token: 0x04000E5A RID: 3674
		ExecutionDelay = 4,
		// Token: 0x04000E5B RID: 3675
		Executive = 0,
		// Token: 0x04000E5C RID: 3676
		FreePage,
		// Token: 0x04000E5D RID: 3677
		LpcReceive = 9,
		// Token: 0x04000E5E RID: 3678
		LpcReply,
		// Token: 0x04000E5F RID: 3679
		PageIn = 2,
		// Token: 0x04000E60 RID: 3680
		PageOut = 12,
		// Token: 0x04000E61 RID: 3681
		Suspended = 5,
		// Token: 0x04000E62 RID: 3682
		SystemAllocation = 3,
		// Token: 0x04000E63 RID: 3683
		Unknown = 13,
		// Token: 0x04000E64 RID: 3684
		UserRequest = 6,
		// Token: 0x04000E65 RID: 3685
		VirtualMemory = 11
	}
}
