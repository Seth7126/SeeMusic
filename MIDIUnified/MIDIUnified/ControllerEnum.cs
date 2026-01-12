using System;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000098 RID: 152
	public enum ControllerEnum
	{
		// Token: 0x040009AA RID: 2474
		None = 2147483647,
		// Token: 0x040009AB RID: 2475
		BankSelect = 0,
		// Token: 0x040009AC RID: 2476
		Modulation,
		// Token: 0x040009AD RID: 2477
		BreathController,
		// Token: 0x040009AE RID: 2478
		FootController = 4,
		// Token: 0x040009AF RID: 2479
		PortamentoTime,
		// Token: 0x040009B0 RID: 2480
		DataEntry,
		// Token: 0x040009B1 RID: 2481
		MainVolume,
		// Token: 0x040009B2 RID: 2482
		Balance,
		// Token: 0x040009B3 RID: 2483
		Pan = 10,
		// Token: 0x040009B4 RID: 2484
		ExpressionController,
		// Token: 0x040009B5 RID: 2485
		EffectControl1,
		// Token: 0x040009B6 RID: 2486
		EffectControl2,
		// Token: 0x040009B7 RID: 2487
		GeneralPurposeController1 = 16,
		// Token: 0x040009B8 RID: 2488
		GeneralPurposeController2,
		// Token: 0x040009B9 RID: 2489
		GeneralPurposeController3,
		// Token: 0x040009BA RID: 2490
		GeneralPurposeController4,
		// Token: 0x040009BB RID: 2491
		BankSelectLSB = 32,
		// Token: 0x040009BC RID: 2492
		ModulationLSB,
		// Token: 0x040009BD RID: 2493
		BreathControllerLSB,
		// Token: 0x040009BE RID: 2494
		FootControllerLSB = 36,
		// Token: 0x040009BF RID: 2495
		PortamentoTimeLSB,
		// Token: 0x040009C0 RID: 2496
		DataEntryLSB,
		// Token: 0x040009C1 RID: 2497
		MainVolumeLSB,
		// Token: 0x040009C2 RID: 2498
		BalanceLSB,
		// Token: 0x040009C3 RID: 2499
		PanLSB = 42,
		// Token: 0x040009C4 RID: 2500
		ExpressionControllerLSB,
		// Token: 0x040009C5 RID: 2501
		EffectControl1LSB,
		// Token: 0x040009C6 RID: 2502
		EffectControl2LSB,
		// Token: 0x040009C7 RID: 2503
		DamperPedal = 64,
		// Token: 0x040009C8 RID: 2504
		Portamento,
		// Token: 0x040009C9 RID: 2505
		Sostenuto,
		// Token: 0x040009CA RID: 2506
		SoftPedal,
		// Token: 0x040009CB RID: 2507
		LegatoFootswitch,
		// Token: 0x040009CC RID: 2508
		Hold2,
		// Token: 0x040009CD RID: 2509
		SoundController1,
		// Token: 0x040009CE RID: 2510
		SoundController2,
		// Token: 0x040009CF RID: 2511
		SoundController3,
		// Token: 0x040009D0 RID: 2512
		SoundController4,
		// Token: 0x040009D1 RID: 2513
		SoundController5,
		// Token: 0x040009D2 RID: 2514
		SoundController6,
		// Token: 0x040009D3 RID: 2515
		SoundController7,
		// Token: 0x040009D4 RID: 2516
		SoundController8,
		// Token: 0x040009D5 RID: 2517
		SoundController9,
		// Token: 0x040009D6 RID: 2518
		SoundController10,
		// Token: 0x040009D7 RID: 2519
		GeneralPurposeController5,
		// Token: 0x040009D8 RID: 2520
		GeneralPurposeController6,
		// Token: 0x040009D9 RID: 2521
		GeneralPurposeController7,
		// Token: 0x040009DA RID: 2522
		GeneralPurposeController8,
		// Token: 0x040009DB RID: 2523
		PortamentoControl,
		// Token: 0x040009DC RID: 2524
		Effects1Depth = 91,
		// Token: 0x040009DD RID: 2525
		Effects2Depth,
		// Token: 0x040009DE RID: 2526
		Effects3Depth,
		// Token: 0x040009DF RID: 2527
		Effects4Depth,
		// Token: 0x040009E0 RID: 2528
		Effects5Depth,
		// Token: 0x040009E1 RID: 2529
		DataIncrement,
		// Token: 0x040009E2 RID: 2530
		DataDecrement,
		// Token: 0x040009E3 RID: 2531
		NonRegisteredParameteLSB,
		// Token: 0x040009E4 RID: 2532
		NonRegisteredParameteMSB,
		// Token: 0x040009E5 RID: 2533
		RegisteredParameterLSB,
		// Token: 0x040009E6 RID: 2534
		RegisteredParameterMSB,
		// Token: 0x040009E7 RID: 2535
		AllSoundOff = 120,
		// Token: 0x040009E8 RID: 2536
		ResetControllers,
		// Token: 0x040009E9 RID: 2537
		AllNotesOff = 123,
		// Token: 0x040009EA RID: 2538
		OmniModeOff,
		// Token: 0x040009EB RID: 2539
		OmniModeOn,
		// Token: 0x040009EC RID: 2540
		Unknown = 2147483646
	}
}
