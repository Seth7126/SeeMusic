using System;

namespace MidiPlayerTK
{
	// Token: 0x02000066 RID: 102
	public enum MPTKRangeName
	{
		// Token: 0x04000EED RID: 3821
		MajorMelodic,
		// Token: 0x04000EEE RID: 3822
		MajorHarmonic,
		// Token: 0x04000EEF RID: 3823
		MinorNatural,
		// Token: 0x04000EF0 RID: 3824
		MinorMelodic,
		// Token: 0x04000EF1 RID: 3825
		MinorHarmonic,
		// Token: 0x04000EF2 RID: 3826
		PentatonicMajor,
		// Token: 0x04000EF3 RID: 3827
		PentatonicMinor,
		// Token: 0x04000EF4 RID: 3828
		Chromatic,
		// Token: 0x04000EF5 RID: 3829
		Blues,
		// Token: 0x04000EF6 RID: 3830
		Enigmatic1,
		// Token: 0x04000EF7 RID: 3831
		Enigmatic2,
		// Token: 0x04000EF8 RID: 3832
		Gitane,
		// Token: 0x04000EF9 RID: 3833
		Oriental1,
		// Token: 0x04000EFA RID: 3834
		BebopMajor,
		// Token: 0x04000EFB RID: 3835
		AeolienB5,
		// Token: 0x04000EFC RID: 3836
		Arabic,
		// Token: 0x04000EFD RID: 3837
		Augmented,
		// Token: 0x04000EFE RID: 3838
		Bahar,
		// Token: 0x04000EFF RID: 3839
		Balinaise,
		// Token: 0x04000F00 RID: 3840
		Bartock,
		// Token: 0x04000F01 RID: 3841
		BebopDominante,
		// Token: 0x04000F02 RID: 3842
		Aeolien,
		// Token: 0x04000F03 RID: 3843
		BebopMinor,
		// Token: 0x04000F04 RID: 3844
		BitonalMajorChromatic,
		// Token: 0x04000F05 RID: 3845
		BitonalMinorChromatic,
		// Token: 0x04000F06 RID: 3846
		BluesDecreased1,
		// Token: 0x04000F07 RID: 3847
		BluesDecreased2,
		// Token: 0x04000F08 RID: 3848
		MajorBlues1,
		// Token: 0x04000F09 RID: 3849
		MinorBlues1,
		// Token: 0x04000F0A RID: 3850
		MajorBlues2,
		// Token: 0x04000F0B RID: 3851
		MinorBlues2,
		// Token: 0x04000F0C RID: 3852
		Chinese1,
		// Token: 0x04000F0D RID: 3853
		Chinese2,
		// Token: 0x04000F0E RID: 3854
		DemiDecreased,
		// Token: 0x04000F0F RID: 3855
		DemiTonNoSixte,
		// Token: 0x04000F10 RID: 3856
		Diminish,
		// Token: 0x04000F11 RID: 3857
		Dorien,
		// Token: 0x04000F12 RID: 3858
		Spanish1,
		// Token: 0x04000F13 RID: 3859
		Spanish2,
		// Token: 0x04000F14 RID: 3860
		Spanish8,
		// Token: 0x04000F15 RID: 3861
		Gypsy,
		// Token: 0x04000F16 RID: 3862
		Hexalydien,
		// Token: 0x04000F17 RID: 3863
		HexaMelodic,
		// Token: 0x04000F18 RID: 3864
		HexaPhrygien,
		// Token: 0x04000F19 RID: 3865
		HexaTritoniqueBinary,
		// Token: 0x04000F1A RID: 3866
		HexaTritoniqueDecreased1,
		// Token: 0x04000F1B RID: 3867
		HexaTritoniqueDecreased2,
		// Token: 0x04000F1C RID: 3868
		HexaTritoniqueDecreased3,
		// Token: 0x04000F1D RID: 3869
		Hindou,
		// Token: 0x04000F1E RID: 3870
		Hirajoshi,
		// Token: 0x04000F1F RID: 3871
		HongroiseGitane,
		// Token: 0x04000F20 RID: 3872
		HongroiseMajor,
		// Token: 0x04000F21 RID: 3873
		HongroiseMinor,
		// Token: 0x04000F22 RID: 3874
		Indoustane,
		// Token: 0x04000F23 RID: 3875
		Ionien,
		// Token: 0x04000F24 RID: 3876
		Ionien5,
		// Token: 0x04000F25 RID: 3877
		Iwato,
		// Token: 0x04000F26 RID: 3878
		Javanais,
		// Token: 0x04000F27 RID: 3879
		KokinJoshi,
		// Token: 0x04000F28 RID: 3880
		Kumoi,
		// Token: 0x04000F29 RID: 3881
		Locrien,
		// Token: 0x04000F2A RID: 3882
		Locrien6,
		// Token: 0x04000F2B RID: 3883
		Lydien1,
		// Token: 0x04000F2C RID: 3884
		Lydien2,
		// Token: 0x04000F2D RID: 3885
		Lydien3,
		// Token: 0x04000F2E RID: 3886
		Mixolydien,
		// Token: 0x04000F2F RID: 3887
		NapolitanMajor,
		// Token: 0x04000F30 RID: 3888
		NapolitanMinor,
		// Token: 0x04000F31 RID: 3889
		Oriental2,
		// Token: 0x04000F32 RID: 3890
		Oriental3,
		// Token: 0x04000F33 RID: 3891
		PentatonicHarmonic,
		// Token: 0x04000F34 RID: 3892
		PentatonicDominante,
		// Token: 0x04000F35 RID: 3893
		PentatonicEgyptian,
		// Token: 0x04000F36 RID: 3894
		PentatonicJapanese,
		// Token: 0x04000F37 RID: 3895
		PentatonicLocrien1,
		// Token: 0x04000F38 RID: 3896
		PentatonicLocrien2,
		// Token: 0x04000F39 RID: 3897
		PentatonicMauritanian,
		// Token: 0x04000F3A RID: 3898
		PentatonicPelog,
		// Token: 0x04000F3B RID: 3899
		Persane1,
		// Token: 0x04000F3C RID: 3900
		Persane2,
		// Token: 0x04000F3D RID: 3901
		Phrygien,
		// Token: 0x04000F3E RID: 3902
		Promethee,
		// Token: 0x04000F3F RID: 3903
		RoumanMinor,
		// Token: 0x04000F40 RID: 3904
		SuperlocrienBB7,
		// Token: 0x04000F41 RID: 3905
		SuperlocrienAltered,
		// Token: 0x04000F42 RID: 3906
		TonByTon
	}
}
