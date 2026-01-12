using System;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x0200000E RID: 14
	public enum ChannelCommand
	{
		// Token: 0x0400006F RID: 111
		NoteOff = 128,
		// Token: 0x04000070 RID: 112
		NoteOn = 144,
		// Token: 0x04000071 RID: 113
		PolyPressure = 160,
		// Token: 0x04000072 RID: 114
		Controller = 176,
		// Token: 0x04000073 RID: 115
		ProgramChange = 192,
		// Token: 0x04000074 RID: 116
		ChannelPressure = 208,
		// Token: 0x04000075 RID: 117
		PitchWheel = 224
	}
}
