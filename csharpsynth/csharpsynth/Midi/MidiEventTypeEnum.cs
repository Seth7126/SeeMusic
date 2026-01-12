using System;

namespace AudioSynthesis.Midi
{
	// Token: 0x02000037 RID: 55
	public enum MidiEventTypeEnum
	{
		// Token: 0x040001DD RID: 477
		NoteOff = 128,
		// Token: 0x040001DE RID: 478
		NoteOn = 144,
		// Token: 0x040001DF RID: 479
		NoteAftertouch = 160,
		// Token: 0x040001E0 RID: 480
		Controller = 176,
		// Token: 0x040001E1 RID: 481
		ProgramChange = 192,
		// Token: 0x040001E2 RID: 482
		ChannelAftertouch = 208,
		// Token: 0x040001E3 RID: 483
		PitchBend = 224
	}
}
