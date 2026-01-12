using System;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200001E RID: 30
	public enum ControllerSourceEnum
	{
		// Token: 0x04000131 RID: 305
		NoController,
		// Token: 0x04000132 RID: 306
		NoteOnVelocity = 2,
		// Token: 0x04000133 RID: 307
		NoteOnKeyNumber,
		// Token: 0x04000134 RID: 308
		PolyPressure = 10,
		// Token: 0x04000135 RID: 309
		ChannelPressure = 13,
		// Token: 0x04000136 RID: 310
		PitchWheel,
		// Token: 0x04000137 RID: 311
		PitchWheelSensitivity = 16,
		// Token: 0x04000138 RID: 312
		Link = 127
	}
}
