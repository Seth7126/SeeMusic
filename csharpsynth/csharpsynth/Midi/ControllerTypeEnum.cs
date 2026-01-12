using System;

namespace AudioSynthesis.Midi
{
	// Token: 0x02000038 RID: 56
	public enum ControllerTypeEnum
	{
		// Token: 0x040001E5 RID: 485
		BankSelectCoarse,
		// Token: 0x040001E6 RID: 486
		ModulationCoarse,
		// Token: 0x040001E7 RID: 487
		BreathControllerCoarse,
		// Token: 0x040001E8 RID: 488
		FootControllerCoarse = 4,
		// Token: 0x040001E9 RID: 489
		PortamentoTimeCoarse,
		// Token: 0x040001EA RID: 490
		DataEntryCoarse,
		// Token: 0x040001EB RID: 491
		VolumeCoarse,
		// Token: 0x040001EC RID: 492
		BalanceCoarse,
		// Token: 0x040001ED RID: 493
		PanCoarse = 10,
		// Token: 0x040001EE RID: 494
		ExpressionControllerCoarse,
		// Token: 0x040001EF RID: 495
		EffectControl1Coarse,
		// Token: 0x040001F0 RID: 496
		EffectControl2Coarse,
		// Token: 0x040001F1 RID: 497
		GeneralPurposeSlider1 = 16,
		// Token: 0x040001F2 RID: 498
		GeneralPurposeSlider2,
		// Token: 0x040001F3 RID: 499
		GeneralPurposeSlider3,
		// Token: 0x040001F4 RID: 500
		GeneralPurposeSlider4,
		// Token: 0x040001F5 RID: 501
		BankSelectFine = 32,
		// Token: 0x040001F6 RID: 502
		ModulationFine,
		// Token: 0x040001F7 RID: 503
		BreathControllerFine,
		// Token: 0x040001F8 RID: 504
		FootControllerFine = 36,
		// Token: 0x040001F9 RID: 505
		PortamentoTimeFine,
		// Token: 0x040001FA RID: 506
		DataEntryFine,
		// Token: 0x040001FB RID: 507
		VolumeFine,
		// Token: 0x040001FC RID: 508
		BalanceFine,
		// Token: 0x040001FD RID: 509
		PanFine = 42,
		// Token: 0x040001FE RID: 510
		ExpressionControllerFine,
		// Token: 0x040001FF RID: 511
		EffectControl1Fine,
		// Token: 0x04000200 RID: 512
		EffectControl2Fine,
		// Token: 0x04000201 RID: 513
		HoldPedal = 64,
		// Token: 0x04000202 RID: 514
		Portamento,
		// Token: 0x04000203 RID: 515
		SostenutoPedal,
		// Token: 0x04000204 RID: 516
		SoftPedal,
		// Token: 0x04000205 RID: 517
		LegatoPedal,
		// Token: 0x04000206 RID: 518
		Hold2Pedal,
		// Token: 0x04000207 RID: 519
		SoundVariation,
		// Token: 0x04000208 RID: 520
		SoundTimbre,
		// Token: 0x04000209 RID: 521
		SoundReleaseTime,
		// Token: 0x0400020A RID: 522
		SoundAttackTime,
		// Token: 0x0400020B RID: 523
		SoundBrightness,
		// Token: 0x0400020C RID: 524
		SoundControl6,
		// Token: 0x0400020D RID: 525
		SoundControl7,
		// Token: 0x0400020E RID: 526
		SoundControl8,
		// Token: 0x0400020F RID: 527
		SoundControl9,
		// Token: 0x04000210 RID: 528
		SoundControl10,
		// Token: 0x04000211 RID: 529
		GeneralPurposeButton1,
		// Token: 0x04000212 RID: 530
		GeneralPurposeButton2,
		// Token: 0x04000213 RID: 531
		GeneralPurposeButton3,
		// Token: 0x04000214 RID: 532
		GeneralPurposeButton4,
		// Token: 0x04000215 RID: 533
		EffectsLevel = 91,
		// Token: 0x04000216 RID: 534
		TremuloLevel,
		// Token: 0x04000217 RID: 535
		ChorusLevel,
		// Token: 0x04000218 RID: 536
		CelesteLevel,
		// Token: 0x04000219 RID: 537
		PhaseLevel,
		// Token: 0x0400021A RID: 538
		DataButtonIncrement,
		// Token: 0x0400021B RID: 539
		DataButtonDecrement,
		// Token: 0x0400021C RID: 540
		NonRegisteredParameterFine,
		// Token: 0x0400021D RID: 541
		NonRegisteredParameterCourse,
		// Token: 0x0400021E RID: 542
		RegisteredParameterFine,
		// Token: 0x0400021F RID: 543
		RegisteredParameterCourse,
		// Token: 0x04000220 RID: 544
		AllSoundOff = 120,
		// Token: 0x04000221 RID: 545
		ResetControllers,
		// Token: 0x04000222 RID: 546
		LocalKeyboard,
		// Token: 0x04000223 RID: 547
		AllNotesOff,
		// Token: 0x04000224 RID: 548
		OmniModeOff,
		// Token: 0x04000225 RID: 549
		OmniModeOn,
		// Token: 0x04000226 RID: 550
		MonoMode,
		// Token: 0x04000227 RID: 551
		PolyMode
	}
}
