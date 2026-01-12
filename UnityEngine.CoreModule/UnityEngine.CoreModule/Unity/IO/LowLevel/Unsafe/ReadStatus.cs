using System;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000A45 RID: 2629
	public enum ReadStatus
	{
		// Token: 0x04002408 RID: 9224
		Complete,
		// Token: 0x04002409 RID: 9225
		InProgress,
		// Token: 0x0400240A RID: 9226
		Failed,
		// Token: 0x0400240B RID: 9227
		Truncated = 4,
		// Token: 0x0400240C RID: 9228
		Canceled
	}
}
