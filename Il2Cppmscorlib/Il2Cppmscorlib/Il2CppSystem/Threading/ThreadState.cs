using System;
using Il2CppInterop.Common.Attributes;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000257 RID: 599
	[OriginalName("mscorlib.dll", "System.Threading", "ThreadState")]
	[Flags]
	public enum ThreadState
	{
		// Token: 0x04001CA4 RID: 7332
		Running = 0,
		// Token: 0x04001CA5 RID: 7333
		StopRequested = 1,
		// Token: 0x04001CA6 RID: 7334
		SuspendRequested = 2,
		// Token: 0x04001CA7 RID: 7335
		Background = 4,
		// Token: 0x04001CA8 RID: 7336
		Unstarted = 8,
		// Token: 0x04001CA9 RID: 7337
		Stopped = 16,
		// Token: 0x04001CAA RID: 7338
		WaitSleepJoin = 32,
		// Token: 0x04001CAB RID: 7339
		Suspended = 64,
		// Token: 0x04001CAC RID: 7340
		AbortRequested = 128,
		// Token: 0x04001CAD RID: 7341
		Aborted = 256
	}
}
