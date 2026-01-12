using System;

namespace MidiPlayerTK
{
	// Token: 0x020003C5 RID: 965
	public enum MPTKCommand : byte
	{
		// Token: 0x04008AA6 RID: 35494
		NoteOff = 128,
		// Token: 0x04008AA7 RID: 35495
		NoteOn = 144,
		// Token: 0x04008AA8 RID: 35496
		KeyAfterTouch = 160,
		// Token: 0x04008AA9 RID: 35497
		ControlChange = 176,
		// Token: 0x04008AAA RID: 35498
		PatchChange = 192,
		// Token: 0x04008AAB RID: 35499
		ChannelAfterTouch = 208,
		// Token: 0x04008AAC RID: 35500
		PitchWheelChange = 224,
		// Token: 0x04008AAD RID: 35501
		Sysex = 240,
		// Token: 0x04008AAE RID: 35502
		Eox = 247,
		// Token: 0x04008AAF RID: 35503
		TimingClock,
		// Token: 0x04008AB0 RID: 35504
		StartSequence = 250,
		// Token: 0x04008AB1 RID: 35505
		ContinueSequence,
		// Token: 0x04008AB2 RID: 35506
		StopSequence,
		// Token: 0x04008AB3 RID: 35507
		AutoSensing = 254,
		// Token: 0x04008AB4 RID: 35508
		MetaEvent
	}
}
