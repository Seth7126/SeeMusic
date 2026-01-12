using System;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000063 RID: 99
	public enum ProcessingState
	{
		// Token: 0x04000124 RID: 292
		Unknown,
		// Token: 0x04000125 RID: 293
		InQueue,
		// Token: 0x04000126 RID: 294
		Reading,
		// Token: 0x04000127 RID: 295
		Completed,
		// Token: 0x04000128 RID: 296
		Failed,
		// Token: 0x04000129 RID: 297
		Canceled
	}
}
