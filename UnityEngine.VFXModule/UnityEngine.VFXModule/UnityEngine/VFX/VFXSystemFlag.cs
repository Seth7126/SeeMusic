using System;

namespace UnityEngine.VFX
{
	// Token: 0x0200007A RID: 122
	public enum VFXSystemFlag
	{
		// Token: 0x040001B8 RID: 440
		SystemDefault,
		// Token: 0x040001B9 RID: 441
		SystemHasKill,
		// Token: 0x040001BA RID: 442
		SystemHasIndirectBuffer,
		// Token: 0x040001BB RID: 443
		SystemReceivedEventGPU = 4,
		// Token: 0x040001BC RID: 444
		SystemHasStrips = 8,
		// Token: 0x040001BD RID: 445
		SystemNeedsComputeBounds = 16,
		// Token: 0x040001BE RID: 446
		SystemAutomaticBounds = 32,
		// Token: 0x040001BF RID: 447
		SystemInWorldSpace = 64,
		// Token: 0x040001C0 RID: 448
		SystemHasDirectLink = 128
	}
}
