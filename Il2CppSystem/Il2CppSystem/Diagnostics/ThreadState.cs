using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000132 RID: 306
	[OriginalName("System.dll", "System.Diagnostics", "ThreadState")]
	public enum ThreadState
	{
		// Token: 0x04000E4F RID: 3663
		Initialized,
		// Token: 0x04000E50 RID: 3664
		Ready,
		// Token: 0x04000E51 RID: 3665
		Running,
		// Token: 0x04000E52 RID: 3666
		Standby,
		// Token: 0x04000E53 RID: 3667
		Terminated,
		// Token: 0x04000E54 RID: 3668
		Transition = 6,
		// Token: 0x04000E55 RID: 3669
		Unknown,
		// Token: 0x04000E56 RID: 3670
		Wait = 5
	}
}
