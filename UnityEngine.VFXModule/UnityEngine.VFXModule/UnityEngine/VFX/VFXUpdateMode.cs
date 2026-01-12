using System;

namespace UnityEngine.VFX
{
	// Token: 0x0200007B RID: 123
	public enum VFXUpdateMode
	{
		// Token: 0x040001C2 RID: 450
		FixedDeltaTime,
		// Token: 0x040001C3 RID: 451
		DeltaTime,
		// Token: 0x040001C4 RID: 452
		IgnoreTimeScale,
		// Token: 0x040001C5 RID: 453
		ExactFixedTimeStep = 4,
		// Token: 0x040001C6 RID: 454
		DeltaTimeAndIgnoreTimeScale = 3,
		// Token: 0x040001C7 RID: 455
		FixedDeltaAndExactTime,
		// Token: 0x040001C8 RID: 456
		FixedDeltaAndExactTimeAndIgnoreTimeScale = 6
	}
}
