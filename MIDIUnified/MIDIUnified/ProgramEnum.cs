using System;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x020000A4 RID: 164
	public enum ProgramEnum
	{
		// Token: 0x04000A6B RID: 2667
		None = 2147483647,
		// Token: 0x04000A6C RID: 2668
		AcousticGrandPiano = 0,
		// Token: 0x04000A6D RID: 2669
		BrightAcousticPiano,
		// Token: 0x04000A6E RID: 2670
		ElectricGrandPiano,
		// Token: 0x04000A6F RID: 2671
		HonkyTonkPiano,
		// Token: 0x04000A70 RID: 2672
		ElectricPiano1,
		// Token: 0x04000A71 RID: 2673
		ElectricPiano2,
		// Token: 0x04000A72 RID: 2674
		Harpsichord,
		// Token: 0x04000A73 RID: 2675
		Clavinet,
		// Token: 0x04000A74 RID: 2676
		Celesta,
		// Token: 0x04000A75 RID: 2677
		Glockenspiel,
		// Token: 0x04000A76 RID: 2678
		MusicBox,
		// Token: 0x04000A77 RID: 2679
		Vibraphone,
		// Token: 0x04000A78 RID: 2680
		Marimba,
		// Token: 0x04000A79 RID: 2681
		Xylophone,
		// Token: 0x04000A7A RID: 2682
		TubularBells,
		// Token: 0x04000A7B RID: 2683
		Dulcimer,
		// Token: 0x04000A7C RID: 2684
		DrawbarOrgan,
		// Token: 0x04000A7D RID: 2685
		PercussiveOrgan,
		// Token: 0x04000A7E RID: 2686
		RockOrgan,
		// Token: 0x04000A7F RID: 2687
		ChurchOrgan,
		// Token: 0x04000A80 RID: 2688
		ReedOrgan,
		// Token: 0x04000A81 RID: 2689
		Accordion,
		// Token: 0x04000A82 RID: 2690
		Harmonica,
		// Token: 0x04000A83 RID: 2691
		TangoAccordion,
		// Token: 0x04000A84 RID: 2692
		AcousticGuitarNylon,
		// Token: 0x04000A85 RID: 2693
		AcousticGuitarSteel,
		// Token: 0x04000A86 RID: 2694
		ElectricGuitarJazz,
		// Token: 0x04000A87 RID: 2695
		ElectricGuitarClean,
		// Token: 0x04000A88 RID: 2696
		ElectricGuitarMuted,
		// Token: 0x04000A89 RID: 2697
		OverdrivenGuitar,
		// Token: 0x04000A8A RID: 2698
		DistortionGuitar,
		// Token: 0x04000A8B RID: 2699
		GuitarHarmonics,
		// Token: 0x04000A8C RID: 2700
		AcousticBass,
		// Token: 0x04000A8D RID: 2701
		ElectricBassFinger,
		// Token: 0x04000A8E RID: 2702
		ElectricBassPick,
		// Token: 0x04000A8F RID: 2703
		FretlessBass,
		// Token: 0x04000A90 RID: 2704
		SlapBass1,
		// Token: 0x04000A91 RID: 2705
		SlapBass2,
		// Token: 0x04000A92 RID: 2706
		SynthBass1,
		// Token: 0x04000A93 RID: 2707
		SynthBass2,
		// Token: 0x04000A94 RID: 2708
		Violin,
		// Token: 0x04000A95 RID: 2709
		Viola,
		// Token: 0x04000A96 RID: 2710
		Cello,
		// Token: 0x04000A97 RID: 2711
		Contrabass,
		// Token: 0x04000A98 RID: 2712
		TremoloStrings,
		// Token: 0x04000A99 RID: 2713
		PizzicatoStrings,
		// Token: 0x04000A9A RID: 2714
		OrchestralHarp,
		// Token: 0x04000A9B RID: 2715
		Timpani,
		// Token: 0x04000A9C RID: 2716
		StringEnsemble1,
		// Token: 0x04000A9D RID: 2717
		StringEnsemble2,
		// Token: 0x04000A9E RID: 2718
		SynthStrings1,
		// Token: 0x04000A9F RID: 2719
		SynthStrings2,
		// Token: 0x04000AA0 RID: 2720
		ChoirAahs,
		// Token: 0x04000AA1 RID: 2721
		VoiceOohs,
		// Token: 0x04000AA2 RID: 2722
		SynthVoice,
		// Token: 0x04000AA3 RID: 2723
		OrchestraHit,
		// Token: 0x04000AA4 RID: 2724
		Trumpet,
		// Token: 0x04000AA5 RID: 2725
		Trombone,
		// Token: 0x04000AA6 RID: 2726
		Tuba,
		// Token: 0x04000AA7 RID: 2727
		MutedTrumpet,
		// Token: 0x04000AA8 RID: 2728
		FrenchHorn,
		// Token: 0x04000AA9 RID: 2729
		BrassSection,
		// Token: 0x04000AAA RID: 2730
		SynthBrass1,
		// Token: 0x04000AAB RID: 2731
		SynthBrass2,
		// Token: 0x04000AAC RID: 2732
		SopranoSax,
		// Token: 0x04000AAD RID: 2733
		AltoSax,
		// Token: 0x04000AAE RID: 2734
		TenorSax,
		// Token: 0x04000AAF RID: 2735
		BaritoneSax,
		// Token: 0x04000AB0 RID: 2736
		Oboe,
		// Token: 0x04000AB1 RID: 2737
		EnglishHorn,
		// Token: 0x04000AB2 RID: 2738
		Bassoon,
		// Token: 0x04000AB3 RID: 2739
		Clarinet,
		// Token: 0x04000AB4 RID: 2740
		Piccolo,
		// Token: 0x04000AB5 RID: 2741
		Flute,
		// Token: 0x04000AB6 RID: 2742
		Recorder,
		// Token: 0x04000AB7 RID: 2743
		PanFlute,
		// Token: 0x04000AB8 RID: 2744
		BlownBottle,
		// Token: 0x04000AB9 RID: 2745
		Shakuhachi,
		// Token: 0x04000ABA RID: 2746
		Whistle,
		// Token: 0x04000ABB RID: 2747
		Ocarina,
		// Token: 0x04000ABC RID: 2748
		Lead1Square,
		// Token: 0x04000ABD RID: 2749
		Lead2Sawtooth,
		// Token: 0x04000ABE RID: 2750
		Lead3Calliope,
		// Token: 0x04000ABF RID: 2751
		Lead4Chiff,
		// Token: 0x04000AC0 RID: 2752
		Lead5Charang,
		// Token: 0x04000AC1 RID: 2753
		Lead6Voice,
		// Token: 0x04000AC2 RID: 2754
		Lead7Fifths,
		// Token: 0x04000AC3 RID: 2755
		Lead8BassAndLead,
		// Token: 0x04000AC4 RID: 2756
		Pad1NewAge,
		// Token: 0x04000AC5 RID: 2757
		Pad2Warm,
		// Token: 0x04000AC6 RID: 2758
		Pad3Polysynth,
		// Token: 0x04000AC7 RID: 2759
		Pad4Choir,
		// Token: 0x04000AC8 RID: 2760
		Pad5Bowed,
		// Token: 0x04000AC9 RID: 2761
		Pad6Metallic,
		// Token: 0x04000ACA RID: 2762
		Pad7Halo,
		// Token: 0x04000ACB RID: 2763
		Pad8Sweep,
		// Token: 0x04000ACC RID: 2764
		Fx1Rain,
		// Token: 0x04000ACD RID: 2765
		Fx2Soundtrack,
		// Token: 0x04000ACE RID: 2766
		Fx3Crystal,
		// Token: 0x04000ACF RID: 2767
		Fx4Atmosphere,
		// Token: 0x04000AD0 RID: 2768
		Fx5Brightness,
		// Token: 0x04000AD1 RID: 2769
		Fx6Goblins,
		// Token: 0x04000AD2 RID: 2770
		Fx7Echoes,
		// Token: 0x04000AD3 RID: 2771
		Fx8SciFi,
		// Token: 0x04000AD4 RID: 2772
		Sitar,
		// Token: 0x04000AD5 RID: 2773
		Banjo,
		// Token: 0x04000AD6 RID: 2774
		Shamisen,
		// Token: 0x04000AD7 RID: 2775
		Koto,
		// Token: 0x04000AD8 RID: 2776
		Kalimba,
		// Token: 0x04000AD9 RID: 2777
		BagPipe,
		// Token: 0x04000ADA RID: 2778
		Fiddle,
		// Token: 0x04000ADB RID: 2779
		Shanai,
		// Token: 0x04000ADC RID: 2780
		TinkleBell,
		// Token: 0x04000ADD RID: 2781
		Agogo,
		// Token: 0x04000ADE RID: 2782
		SteelDrums,
		// Token: 0x04000ADF RID: 2783
		Woodblock,
		// Token: 0x04000AE0 RID: 2784
		TaikoDrum,
		// Token: 0x04000AE1 RID: 2785
		MelodicTom,
		// Token: 0x04000AE2 RID: 2786
		SynthDrum,
		// Token: 0x04000AE3 RID: 2787
		ReverseCymbal,
		// Token: 0x04000AE4 RID: 2788
		GuitarFretNoise,
		// Token: 0x04000AE5 RID: 2789
		BreathNoise,
		// Token: 0x04000AE6 RID: 2790
		Seashore,
		// Token: 0x04000AE7 RID: 2791
		BirdTweet,
		// Token: 0x04000AE8 RID: 2792
		TelephoneRing,
		// Token: 0x04000AE9 RID: 2793
		Helicopter,
		// Token: 0x04000AEA RID: 2794
		Applause,
		// Token: 0x04000AEB RID: 2795
		Gunshot
	}
}
