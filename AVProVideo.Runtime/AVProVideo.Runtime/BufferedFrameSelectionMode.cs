using System;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000036 RID: 54
	public enum BufferedFrameSelectionMode
	{
		// Token: 0x04000469 RID: 1129
		None,
		// Token: 0x0400046A RID: 1130
		NewestFrame = 10,
		// Token: 0x0400046B RID: 1131
		OldestFrame,
		// Token: 0x0400046C RID: 1132
		MediaClock = 20,
		// Token: 0x0400046D RID: 1133
		ElapsedTime = 30,
		// Token: 0x0400046E RID: 1134
		ElapsedTimeVsynced = 40,
		// Token: 0x0400046F RID: 1135
		FromExternalTime = 50,
		// Token: 0x04000470 RID: 1136
		FromExternalTimeClosest
	}
}
