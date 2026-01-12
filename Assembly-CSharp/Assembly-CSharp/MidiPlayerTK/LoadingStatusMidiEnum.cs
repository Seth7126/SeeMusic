using System;

namespace MidiPlayerTK
{
	// Token: 0x02000167 RID: 359
	public enum LoadingStatusMidiEnum
	{
		// Token: 0x04003761 RID: 14177
		NotYetDefined = -1,
		// Token: 0x04003762 RID: 14178
		Success,
		// Token: 0x04003763 RID: 14179
		NotFound,
		// Token: 0x04003764 RID: 14180
		TooShortSize,
		// Token: 0x04003765 RID: 14181
		NoMThdSignature,
		// Token: 0x04003766 RID: 14182
		NetworkError,
		// Token: 0x04003767 RID: 14183
		MidiFileInvalid,
		// Token: 0x04003768 RID: 14184
		SoundFontNotLoaded,
		// Token: 0x04003769 RID: 14185
		AlreadyPlaying,
		// Token: 0x0400376A RID: 14186
		MidiNameInvalid,
		// Token: 0x0400376B RID: 14187
		MidiNameNotDefined
	}
}
