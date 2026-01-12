using System;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000100 RID: 256
	public enum MetaEventType : byte
	{
		// Token: 0x04000D94 RID: 3476
		TrackSequenceNumber,
		// Token: 0x04000D95 RID: 3477
		TextEvent,
		// Token: 0x04000D96 RID: 3478
		Copyright,
		// Token: 0x04000D97 RID: 3479
		SequenceTrackName,
		// Token: 0x04000D98 RID: 3480
		TrackInstrumentName,
		// Token: 0x04000D99 RID: 3481
		Lyric,
		// Token: 0x04000D9A RID: 3482
		Marker,
		// Token: 0x04000D9B RID: 3483
		CuePoint,
		// Token: 0x04000D9C RID: 3484
		ProgramName,
		// Token: 0x04000D9D RID: 3485
		DeviceName,
		// Token: 0x04000D9E RID: 3486
		MidiChannel = 32,
		// Token: 0x04000D9F RID: 3487
		MidiPort,
		// Token: 0x04000DA0 RID: 3488
		EndTrack = 47,
		// Token: 0x04000DA1 RID: 3489
		SetTempo = 81,
		// Token: 0x04000DA2 RID: 3490
		SmpteOffset = 84,
		// Token: 0x04000DA3 RID: 3491
		TimeSignature = 88,
		// Token: 0x04000DA4 RID: 3492
		KeySignature,
		// Token: 0x04000DA5 RID: 3493
		SequencerSpecific = 127
	}
}
