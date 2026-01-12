using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000CA RID: 202
	public sealed class AudioReverbZone : Behaviour
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00008A09 File Offset: 0x00006C09
		// (set) Token: 0x06000331 RID: 817 RVA: 0x00008C09 File Offset: 0x00006E09
		public float minDistance
		{
			get
			{
				return AudioReverbZone.get_minDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_minDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00008C1F File Offset: 0x00006E1F
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00008C31 File Offset: 0x00006E31
		public float maxDistance
		{
			get
			{
				return AudioReverbZone.get_maxDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_maxDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000334 RID: 820 RVA: 0x00008C47 File Offset: 0x00006E47
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00008C59 File Offset: 0x00006E59
		public AudioReverbPreset reverbPreset
		{
			get
			{
				return AudioReverbZone.get_reverbPresetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_reverbPresetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00008C6F File Offset: 0x00006E6F
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00008C81 File Offset: 0x00006E81
		public int room
		{
			get
			{
				return AudioReverbZone.get_roomDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_roomDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00008C97 File Offset: 0x00006E97
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00008CA9 File Offset: 0x00006EA9
		public int roomHF
		{
			get
			{
				return AudioReverbZone.get_roomHFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_roomHFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00008CBF File Offset: 0x00006EBF
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00008CD1 File Offset: 0x00006ED1
		public int roomLF
		{
			get
			{
				return AudioReverbZone.get_roomLFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_roomLFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00008CE7 File Offset: 0x00006EE7
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00008CF9 File Offset: 0x00006EF9
		public float decayTime
		{
			get
			{
				return AudioReverbZone.get_decayTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_decayTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00008D0F File Offset: 0x00006F0F
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00008D21 File Offset: 0x00006F21
		public float decayHFRatio
		{
			get
			{
				return AudioReverbZone.get_decayHFRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_decayHFRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00008D37 File Offset: 0x00006F37
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00008D49 File Offset: 0x00006F49
		public int reflections
		{
			get
			{
				return AudioReverbZone.get_reflectionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_reflectionsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00008D5F File Offset: 0x00006F5F
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00008D71 File Offset: 0x00006F71
		public float reflectionsDelay
		{
			get
			{
				return AudioReverbZone.get_reflectionsDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_reflectionsDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00008D87 File Offset: 0x00006F87
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00008D99 File Offset: 0x00006F99
		public int reverb
		{
			get
			{
				return AudioReverbZone.get_reverbDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_reverbDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00008DAF File Offset: 0x00006FAF
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00008DC1 File Offset: 0x00006FC1
		public float reverbDelay
		{
			get
			{
				return AudioReverbZone.get_reverbDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_reverbDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00008DD7 File Offset: 0x00006FD7
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00008DE9 File Offset: 0x00006FE9
		public float HFReference
		{
			get
			{
				return AudioReverbZone.get_HFReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_HFReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00008DFF File Offset: 0x00006FFF
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00008E11 File Offset: 0x00007011
		public float LFReference
		{
			get
			{
				return AudioReverbZone.get_LFReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_LFReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00008E28 File Offset: 0x00007028
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000614A File Offset: 0x0000434A
		public float roomRolloffFactor
		{
			get
			{
				Debug.LogWarning("Warning! roomRolloffFactor is no longer supported.");
				return 10f;
			}
			set
			{
				Debug.LogWarning("Warning! roomRolloffFactor is no longer supported.");
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00008E4A File Offset: 0x0000704A
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00008E5C File Offset: 0x0000705C
		public float diffusion
		{
			get
			{
				return AudioReverbZone.get_diffusionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_diffusionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00008E72 File Offset: 0x00007072
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00008E84 File Offset: 0x00007084
		public float density
		{
			get
			{
				return AudioReverbZone.get_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbZone.set_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x04000198 RID: 408
		private static readonly AudioReverbZone.get_minDistanceDelegate get_minDistanceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_minDistanceDelegate>("UnityEngine.AudioReverbZone::get_minDistance");

		// Token: 0x04000199 RID: 409
		private static readonly AudioReverbZone.set_minDistanceDelegate set_minDistanceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_minDistanceDelegate>("UnityEngine.AudioReverbZone::set_minDistance");

		// Token: 0x0400019A RID: 410
		private static readonly AudioReverbZone.get_maxDistanceDelegate get_maxDistanceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_maxDistanceDelegate>("UnityEngine.AudioReverbZone::get_maxDistance");

		// Token: 0x0400019B RID: 411
		private static readonly AudioReverbZone.set_maxDistanceDelegate set_maxDistanceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_maxDistanceDelegate>("UnityEngine.AudioReverbZone::set_maxDistance");

		// Token: 0x0400019C RID: 412
		private static readonly AudioReverbZone.get_reverbPresetDelegate get_reverbPresetDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_reverbPresetDelegate>("UnityEngine.AudioReverbZone::get_reverbPreset");

		// Token: 0x0400019D RID: 413
		private static readonly AudioReverbZone.set_reverbPresetDelegate set_reverbPresetDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_reverbPresetDelegate>("UnityEngine.AudioReverbZone::set_reverbPreset");

		// Token: 0x0400019E RID: 414
		private static readonly AudioReverbZone.get_roomDelegate get_roomDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_roomDelegate>("UnityEngine.AudioReverbZone::get_room");

		// Token: 0x0400019F RID: 415
		private static readonly AudioReverbZone.set_roomDelegate set_roomDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_roomDelegate>("UnityEngine.AudioReverbZone::set_room");

		// Token: 0x040001A0 RID: 416
		private static readonly AudioReverbZone.get_roomHFDelegate get_roomHFDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_roomHFDelegate>("UnityEngine.AudioReverbZone::get_roomHF");

		// Token: 0x040001A1 RID: 417
		private static readonly AudioReverbZone.set_roomHFDelegate set_roomHFDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_roomHFDelegate>("UnityEngine.AudioReverbZone::set_roomHF");

		// Token: 0x040001A2 RID: 418
		private static readonly AudioReverbZone.get_roomLFDelegate get_roomLFDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_roomLFDelegate>("UnityEngine.AudioReverbZone::get_roomLF");

		// Token: 0x040001A3 RID: 419
		private static readonly AudioReverbZone.set_roomLFDelegate set_roomLFDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_roomLFDelegate>("UnityEngine.AudioReverbZone::set_roomLF");

		// Token: 0x040001A4 RID: 420
		private static readonly AudioReverbZone.get_decayTimeDelegate get_decayTimeDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_decayTimeDelegate>("UnityEngine.AudioReverbZone::get_decayTime");

		// Token: 0x040001A5 RID: 421
		private static readonly AudioReverbZone.set_decayTimeDelegate set_decayTimeDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_decayTimeDelegate>("UnityEngine.AudioReverbZone::set_decayTime");

		// Token: 0x040001A6 RID: 422
		private static readonly AudioReverbZone.get_decayHFRatioDelegate get_decayHFRatioDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_decayHFRatioDelegate>("UnityEngine.AudioReverbZone::get_decayHFRatio");

		// Token: 0x040001A7 RID: 423
		private static readonly AudioReverbZone.set_decayHFRatioDelegate set_decayHFRatioDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_decayHFRatioDelegate>("UnityEngine.AudioReverbZone::set_decayHFRatio");

		// Token: 0x040001A8 RID: 424
		private static readonly AudioReverbZone.get_reflectionsDelegate get_reflectionsDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_reflectionsDelegate>("UnityEngine.AudioReverbZone::get_reflections");

		// Token: 0x040001A9 RID: 425
		private static readonly AudioReverbZone.set_reflectionsDelegate set_reflectionsDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_reflectionsDelegate>("UnityEngine.AudioReverbZone::set_reflections");

		// Token: 0x040001AA RID: 426
		private static readonly AudioReverbZone.get_reflectionsDelayDelegate get_reflectionsDelayDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_reflectionsDelayDelegate>("UnityEngine.AudioReverbZone::get_reflectionsDelay");

		// Token: 0x040001AB RID: 427
		private static readonly AudioReverbZone.set_reflectionsDelayDelegate set_reflectionsDelayDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_reflectionsDelayDelegate>("UnityEngine.AudioReverbZone::set_reflectionsDelay");

		// Token: 0x040001AC RID: 428
		private static readonly AudioReverbZone.get_reverbDelegate get_reverbDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_reverbDelegate>("UnityEngine.AudioReverbZone::get_reverb");

		// Token: 0x040001AD RID: 429
		private static readonly AudioReverbZone.set_reverbDelegate set_reverbDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_reverbDelegate>("UnityEngine.AudioReverbZone::set_reverb");

		// Token: 0x040001AE RID: 430
		private static readonly AudioReverbZone.get_reverbDelayDelegate get_reverbDelayDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_reverbDelayDelegate>("UnityEngine.AudioReverbZone::get_reverbDelay");

		// Token: 0x040001AF RID: 431
		private static readonly AudioReverbZone.set_reverbDelayDelegate set_reverbDelayDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_reverbDelayDelegate>("UnityEngine.AudioReverbZone::set_reverbDelay");

		// Token: 0x040001B0 RID: 432
		private static readonly AudioReverbZone.get_HFReferenceDelegate get_HFReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_HFReferenceDelegate>("UnityEngine.AudioReverbZone::get_HFReference");

		// Token: 0x040001B1 RID: 433
		private static readonly AudioReverbZone.set_HFReferenceDelegate set_HFReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_HFReferenceDelegate>("UnityEngine.AudioReverbZone::set_HFReference");

		// Token: 0x040001B2 RID: 434
		private static readonly AudioReverbZone.get_LFReferenceDelegate get_LFReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_LFReferenceDelegate>("UnityEngine.AudioReverbZone::get_LFReference");

		// Token: 0x040001B3 RID: 435
		private static readonly AudioReverbZone.set_LFReferenceDelegate set_LFReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_LFReferenceDelegate>("UnityEngine.AudioReverbZone::set_LFReference");

		// Token: 0x040001B4 RID: 436
		private static readonly AudioReverbZone.get_diffusionDelegate get_diffusionDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_diffusionDelegate>("UnityEngine.AudioReverbZone::get_diffusion");

		// Token: 0x040001B5 RID: 437
		private static readonly AudioReverbZone.set_diffusionDelegate set_diffusionDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_diffusionDelegate>("UnityEngine.AudioReverbZone::set_diffusion");

		// Token: 0x040001B6 RID: 438
		private static readonly AudioReverbZone.get_densityDelegate get_densityDelegateField = IL2CPP.ResolveICall<AudioReverbZone.get_densityDelegate>("UnityEngine.AudioReverbZone::get_density");

		// Token: 0x040001B7 RID: 439
		private static readonly AudioReverbZone.set_densityDelegate set_densityDelegateField = IL2CPP.ResolveICall<AudioReverbZone.set_densityDelegate>("UnityEngine.AudioReverbZone::set_density");

		// Token: 0x020000CB RID: 203
		// (Invoke) Token: 0x06000353 RID: 851
		private delegate float get_minDistanceDelegate(IntPtr @this);

		// Token: 0x020000CC RID: 204
		// (Invoke) Token: 0x06000355 RID: 853
		private delegate void set_minDistanceDelegate(IntPtr @this, float value);

		// Token: 0x020000CD RID: 205
		// (Invoke) Token: 0x06000357 RID: 855
		private delegate float get_maxDistanceDelegate(IntPtr @this);

		// Token: 0x020000CE RID: 206
		// (Invoke) Token: 0x06000359 RID: 857
		private delegate void set_maxDistanceDelegate(IntPtr @this, float value);

		// Token: 0x020000CF RID: 207
		// (Invoke) Token: 0x0600035B RID: 859
		private delegate AudioReverbPreset get_reverbPresetDelegate(IntPtr @this);

		// Token: 0x020000D0 RID: 208
		// (Invoke) Token: 0x0600035D RID: 861
		private delegate void set_reverbPresetDelegate(IntPtr @this, AudioReverbPreset value);

		// Token: 0x020000D1 RID: 209
		// (Invoke) Token: 0x0600035F RID: 863
		private delegate int get_roomDelegate(IntPtr @this);

		// Token: 0x020000D2 RID: 210
		// (Invoke) Token: 0x06000361 RID: 865
		private delegate void set_roomDelegate(IntPtr @this, int value);

		// Token: 0x020000D3 RID: 211
		// (Invoke) Token: 0x06000363 RID: 867
		private delegate int get_roomHFDelegate(IntPtr @this);

		// Token: 0x020000D4 RID: 212
		// (Invoke) Token: 0x06000365 RID: 869
		private delegate void set_roomHFDelegate(IntPtr @this, int value);

		// Token: 0x020000D5 RID: 213
		// (Invoke) Token: 0x06000367 RID: 871
		private delegate int get_roomLFDelegate(IntPtr @this);

		// Token: 0x020000D6 RID: 214
		// (Invoke) Token: 0x06000369 RID: 873
		private delegate void set_roomLFDelegate(IntPtr @this, int value);

		// Token: 0x020000D7 RID: 215
		// (Invoke) Token: 0x0600036B RID: 875
		private delegate float get_decayTimeDelegate(IntPtr @this);

		// Token: 0x020000D8 RID: 216
		// (Invoke) Token: 0x0600036D RID: 877
		private delegate void set_decayTimeDelegate(IntPtr @this, float value);

		// Token: 0x020000D9 RID: 217
		// (Invoke) Token: 0x0600036F RID: 879
		private delegate float get_decayHFRatioDelegate(IntPtr @this);

		// Token: 0x020000DA RID: 218
		// (Invoke) Token: 0x06000371 RID: 881
		private delegate void set_decayHFRatioDelegate(IntPtr @this, float value);

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x06000373 RID: 883
		private delegate int get_reflectionsDelegate(IntPtr @this);

		// Token: 0x020000DC RID: 220
		// (Invoke) Token: 0x06000375 RID: 885
		private delegate void set_reflectionsDelegate(IntPtr @this, int value);

		// Token: 0x020000DD RID: 221
		// (Invoke) Token: 0x06000377 RID: 887
		private delegate float get_reflectionsDelayDelegate(IntPtr @this);

		// Token: 0x020000DE RID: 222
		// (Invoke) Token: 0x06000379 RID: 889
		private delegate void set_reflectionsDelayDelegate(IntPtr @this, float value);

		// Token: 0x020000DF RID: 223
		// (Invoke) Token: 0x0600037B RID: 891
		private delegate int get_reverbDelegate(IntPtr @this);

		// Token: 0x020000E0 RID: 224
		// (Invoke) Token: 0x0600037D RID: 893
		private delegate void set_reverbDelegate(IntPtr @this, int value);

		// Token: 0x020000E1 RID: 225
		// (Invoke) Token: 0x0600037F RID: 895
		private delegate float get_reverbDelayDelegate(IntPtr @this);

		// Token: 0x020000E2 RID: 226
		// (Invoke) Token: 0x06000381 RID: 897
		private delegate void set_reverbDelayDelegate(IntPtr @this, float value);

		// Token: 0x020000E3 RID: 227
		// (Invoke) Token: 0x06000383 RID: 899
		private delegate float get_HFReferenceDelegate(IntPtr @this);

		// Token: 0x020000E4 RID: 228
		// (Invoke) Token: 0x06000385 RID: 901
		private delegate void set_HFReferenceDelegate(IntPtr @this, float value);

		// Token: 0x020000E5 RID: 229
		// (Invoke) Token: 0x06000387 RID: 903
		private delegate float get_LFReferenceDelegate(IntPtr @this);

		// Token: 0x020000E6 RID: 230
		// (Invoke) Token: 0x06000389 RID: 905
		private delegate void set_LFReferenceDelegate(IntPtr @this, float value);

		// Token: 0x020000E7 RID: 231
		// (Invoke) Token: 0x0600038B RID: 907
		private delegate float get_diffusionDelegate(IntPtr @this);

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x0600038D RID: 909
		private delegate void set_diffusionDelegate(IntPtr @this, float value);

		// Token: 0x020000E9 RID: 233
		// (Invoke) Token: 0x0600038F RID: 911
		private delegate float get_densityDelegate(IntPtr @this);

		// Token: 0x020000EA RID: 234
		// (Invoke) Token: 0x06000391 RID: 913
		private delegate void set_densityDelegate(IntPtr @this, float value);
	}
}
