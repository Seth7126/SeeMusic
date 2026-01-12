using System;

namespace UnityEngine.Timeline
{
	// Token: 0x02000022 RID: 34
	[Flags]
	public enum ClipCaps
	{
		// Token: 0x0400022C RID: 556
		None = 0,
		// Token: 0x0400022D RID: 557
		Looping = 1,
		// Token: 0x0400022E RID: 558
		Extrapolation = 2,
		// Token: 0x0400022F RID: 559
		ClipIn = 4,
		// Token: 0x04000230 RID: 560
		SpeedMultiplier = 8,
		// Token: 0x04000231 RID: 561
		Blending = 16,
		// Token: 0x04000232 RID: 562
		AutoScale = 40,
		// Token: 0x04000233 RID: 563
		All = -1
	}
}
