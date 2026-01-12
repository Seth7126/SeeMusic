using System;

namespace AudioSynthesis.Sf2
{
	// Token: 0x0200001B RID: 27
	public enum SFSampleLink
	{
		// Token: 0x040000E7 RID: 231
		MonoSample = 1,
		// Token: 0x040000E8 RID: 232
		RightSample,
		// Token: 0x040000E9 RID: 233
		LeftSample = 4,
		// Token: 0x040000EA RID: 234
		LinkedSample = 8,
		// Token: 0x040000EB RID: 235
		RomMonoSample = 32769,
		// Token: 0x040000EC RID: 236
		RomRightSample,
		// Token: 0x040000ED RID: 237
		RomLeftSample = 32772,
		// Token: 0x040000EE RID: 238
		RomLinkedSample = 32776
	}
}
