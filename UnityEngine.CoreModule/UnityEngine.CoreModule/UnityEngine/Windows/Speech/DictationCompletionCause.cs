using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020006F6 RID: 1782
	public enum DictationCompletionCause
	{
		// Token: 0x0400169A RID: 5786
		Complete,
		// Token: 0x0400169B RID: 5787
		AudioQualityFailure,
		// Token: 0x0400169C RID: 5788
		Canceled,
		// Token: 0x0400169D RID: 5789
		TimeoutExceeded,
		// Token: 0x0400169E RID: 5790
		PauseLimitExceeded,
		// Token: 0x0400169F RID: 5791
		NetworkFailure,
		// Token: 0x040016A0 RID: 5792
		MicrophoneUnavailable,
		// Token: 0x040016A1 RID: 5793
		UnknownError
	}
}
