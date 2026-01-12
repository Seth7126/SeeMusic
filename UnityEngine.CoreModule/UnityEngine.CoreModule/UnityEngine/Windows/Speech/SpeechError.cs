using System;

namespace UnityEngine.Windows.Speech
{
	// Token: 0x020006F5 RID: 1781
	public enum SpeechError
	{
		// Token: 0x0400168F RID: 5775
		NoError,
		// Token: 0x04001690 RID: 5776
		TopicLanguageNotSupported,
		// Token: 0x04001691 RID: 5777
		GrammarLanguageMismatch,
		// Token: 0x04001692 RID: 5778
		GrammarCompilationFailure,
		// Token: 0x04001693 RID: 5779
		AudioQualityFailure,
		// Token: 0x04001694 RID: 5780
		PauseLimitExceeded,
		// Token: 0x04001695 RID: 5781
		TimeoutExceeded,
		// Token: 0x04001696 RID: 5782
		NetworkFailure,
		// Token: 0x04001697 RID: 5783
		MicrophoneUnavailable,
		// Token: 0x04001698 RID: 5784
		UnknownError
	}
}
