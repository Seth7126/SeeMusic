using System;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000069 RID: 105
	public enum PlaybackState
	{
		// Token: 0x04000729 RID: 1833
		None,
		// Token: 0x0400072A RID: 1834
		Opening,
		// Token: 0x0400072B RID: 1835
		Buffering,
		// Token: 0x0400072C RID: 1836
		Playing,
		// Token: 0x0400072D RID: 1837
		Paused,
		// Token: 0x0400072E RID: 1838
		StateMask = 7,
		// Token: 0x0400072F RID: 1839
		Seeking = 32
	}
}
