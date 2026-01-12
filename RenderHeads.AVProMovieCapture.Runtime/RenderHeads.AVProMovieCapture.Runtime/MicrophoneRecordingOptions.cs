using System;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000038 RID: 56
	[Flags]
	public enum MicrophoneRecordingOptions
	{
		// Token: 0x04000309 RID: 777
		Defaults = 0,
		// Token: 0x0400030A RID: 778
		MixWithOthers = 1,
		// Token: 0x0400030B RID: 779
		DefaultToSpeaker = 2,
		// Token: 0x0400030C RID: 780
		AllowBluetoothMicrophone = 4
	}
}
