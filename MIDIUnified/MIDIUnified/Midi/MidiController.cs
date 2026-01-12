using System;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000102 RID: 258
	public enum MidiController : byte
	{
		// Token: 0x04000DB7 RID: 3511
		BankSelect,
		// Token: 0x04000DB8 RID: 3512
		Modulation,
		// Token: 0x04000DB9 RID: 3513
		BreathController,
		// Token: 0x04000DBA RID: 3514
		FootController = 4,
		// Token: 0x04000DBB RID: 3515
		MainVolume = 7,
		// Token: 0x04000DBC RID: 3516
		Pan = 10,
		// Token: 0x04000DBD RID: 3517
		Expression,
		// Token: 0x04000DBE RID: 3518
		BankSelectLsb = 32,
		// Token: 0x04000DBF RID: 3519
		Sustain = 64,
		// Token: 0x04000DC0 RID: 3520
		Portamento,
		// Token: 0x04000DC1 RID: 3521
		Sostenuto,
		// Token: 0x04000DC2 RID: 3522
		SoftPedal,
		// Token: 0x04000DC3 RID: 3523
		LegatoFootswitch,
		// Token: 0x04000DC4 RID: 3524
		ResetAllControllers = 121,
		// Token: 0x04000DC5 RID: 3525
		AllNotesOff = 123
	}
}
