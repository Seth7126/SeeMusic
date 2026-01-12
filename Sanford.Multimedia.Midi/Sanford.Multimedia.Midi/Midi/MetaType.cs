using System;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x02000013 RID: 19
	public enum MetaType
	{
		// Token: 0x04000089 RID: 137
		SequenceNumber,
		// Token: 0x0400008A RID: 138
		Text,
		// Token: 0x0400008B RID: 139
		Copyright,
		// Token: 0x0400008C RID: 140
		TrackName,
		// Token: 0x0400008D RID: 141
		InstrumentName,
		// Token: 0x0400008E RID: 142
		Lyric,
		// Token: 0x0400008F RID: 143
		Marker,
		// Token: 0x04000090 RID: 144
		CuePoint,
		// Token: 0x04000091 RID: 145
		ProgramName,
		// Token: 0x04000092 RID: 146
		DeviceName,
		// Token: 0x04000093 RID: 147
		EndOfTrack = 47,
		// Token: 0x04000094 RID: 148
		Tempo = 81,
		// Token: 0x04000095 RID: 149
		SmpteOffset = 84,
		// Token: 0x04000096 RID: 150
		TimeSignature = 88,
		// Token: 0x04000097 RID: 151
		KeySignature,
		// Token: 0x04000098 RID: 152
		ProprietaryEvent = 127
	}
}
