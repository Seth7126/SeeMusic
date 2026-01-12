using System;

namespace MidiPlayerTK
{
	// Token: 0x020002CC RID: 716
	public enum MPTKMeta : byte
	{
		// Token: 0x040067F9 RID: 26617
		TrackSequenceNumber,
		// Token: 0x040067FA RID: 26618
		TextEvent,
		// Token: 0x040067FB RID: 26619
		Copyright,
		// Token: 0x040067FC RID: 26620
		SequenceTrackName,
		// Token: 0x040067FD RID: 26621
		TrackInstrumentName,
		// Token: 0x040067FE RID: 26622
		Lyric,
		// Token: 0x040067FF RID: 26623
		Marker,
		// Token: 0x04006800 RID: 26624
		CuePoint,
		// Token: 0x04006801 RID: 26625
		ProgramName,
		// Token: 0x04006802 RID: 26626
		DeviceName,
		// Token: 0x04006803 RID: 26627
		MidiChannel = 32,
		// Token: 0x04006804 RID: 26628
		MidiPort,
		// Token: 0x04006805 RID: 26629
		EndTrack = 47,
		// Token: 0x04006806 RID: 26630
		SetTempo = 81,
		// Token: 0x04006807 RID: 26631
		SmpteOffset = 84,
		// Token: 0x04006808 RID: 26632
		TimeSignmature = 88,
		// Token: 0x04006809 RID: 26633
		TimeSignature = 88,
		// Token: 0x0400680A RID: 26634
		KeySignature,
		// Token: 0x0400680B RID: 26635
		SequencerSpecific = 127
	}
}
