using System;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000101 RID: 257
	public enum MidiCommandCode : byte
	{
		// Token: 0x04000DA7 RID: 3495
		NoteOff = 128,
		// Token: 0x04000DA8 RID: 3496
		NoteOn = 144,
		// Token: 0x04000DA9 RID: 3497
		KeyAfterTouch = 160,
		// Token: 0x04000DAA RID: 3498
		ControlChange = 176,
		// Token: 0x04000DAB RID: 3499
		PatchChange = 192,
		// Token: 0x04000DAC RID: 3500
		ChannelAfterTouch = 208,
		// Token: 0x04000DAD RID: 3501
		PitchWheelChange = 224,
		// Token: 0x04000DAE RID: 3502
		Sysex = 240,
		// Token: 0x04000DAF RID: 3503
		Eox = 247,
		// Token: 0x04000DB0 RID: 3504
		TimingClock,
		// Token: 0x04000DB1 RID: 3505
		StartSequence = 250,
		// Token: 0x04000DB2 RID: 3506
		ContinueSequence,
		// Token: 0x04000DB3 RID: 3507
		StopSequence,
		// Token: 0x04000DB4 RID: 3508
		AutoSensing = 254,
		// Token: 0x04000DB5 RID: 3509
		MetaEvent
	}
}
