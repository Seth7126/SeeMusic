using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000051 RID: 81
	public sealed class AudioReverbFilter : Behaviour
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000060B2 File Offset: 0x000042B2
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00005D5C File Offset: 0x00003F5C
		public unsafe AudioReverbPreset reverbPreset
		{
			get
			{
				return AudioReverbFilter.get_reverbPresetDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171941, RefRangeEnd = 1171943, XrefRangeStart = 1171939, XrefRangeEnd = 1171941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioReverbFilter.NativeMethodInfoPtr_set_reverbPreset_Public_set_Void_AudioReverbPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000060C4 File Offset: 0x000042C4
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00005DB0 File Offset: 0x00003FB0
		public unsafe float dryLevel
		{
			get
			{
				return AudioReverbFilter.get_dryLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171945, RefRangeEnd = 1171947, XrefRangeStart = 1171943, XrefRangeEnd = 1171945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioReverbFilter.NativeMethodInfoPtr_set_dryLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00006158 File Offset: 0x00004358
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00005E04 File Offset: 0x00004004
		public unsafe float decayTime
		{
			get
			{
				return AudioReverbFilter.get_decayTimeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171949, RefRangeEnd = 1171951, XrefRangeStart = 1171947, XrefRangeEnd = 1171949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioReverbFilter.NativeMethodInfoPtr_set_decayTime_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000061E2 File Offset: 0x000043E2
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00005E58 File Offset: 0x00004058
		public unsafe float reverbLevel
		{
			get
			{
				return AudioReverbFilter.get_reverbLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171953, RefRangeEnd = 1171955, XrefRangeStart = 1171951, XrefRangeEnd = 1171953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioReverbFilter.NativeMethodInfoPtr_set_reverbLevel_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005EAC File Offset: 0x000040AC
		// Note: this type is marked as 'beforefieldinit'.
		static AudioReverbFilter()
		{
			Il2CppClassPointerStore<AudioReverbFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioReverbFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioReverbFilter>.NativeClassPtr);
			AudioReverbFilter.NativeMethodInfoPtr_set_reverbPreset_Public_set_Void_AudioReverbPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioReverbFilter>.NativeClassPtr, 100663398);
			AudioReverbFilter.NativeMethodInfoPtr_set_dryLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioReverbFilter>.NativeClassPtr, 100663399);
			AudioReverbFilter.NativeMethodInfoPtr_set_decayTime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioReverbFilter>.NativeClassPtr, 100663400);
			AudioReverbFilter.NativeMethodInfoPtr_set_reverbLevel_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioReverbFilter>.NativeClassPtr, 100663401);
			AudioReverbFilter.get_reverbPresetDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_reverbPresetDelegate>("UnityEngine.AudioReverbFilter::get_reverbPreset");
			AudioReverbFilter.get_dryLevelDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_dryLevelDelegate>("UnityEngine.AudioReverbFilter::get_dryLevel");
			AudioReverbFilter.get_roomDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_roomDelegate>("UnityEngine.AudioReverbFilter::get_room");
			AudioReverbFilter.set_roomDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_roomDelegate>("UnityEngine.AudioReverbFilter::set_room");
			AudioReverbFilter.get_roomHFDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_roomHFDelegate>("UnityEngine.AudioReverbFilter::get_roomHF");
			AudioReverbFilter.set_roomHFDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_roomHFDelegate>("UnityEngine.AudioReverbFilter::set_roomHF");
			AudioReverbFilter.get_decayTimeDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_decayTimeDelegate>("UnityEngine.AudioReverbFilter::get_decayTime");
			AudioReverbFilter.get_decayHFRatioDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_decayHFRatioDelegate>("UnityEngine.AudioReverbFilter::get_decayHFRatio");
			AudioReverbFilter.set_decayHFRatioDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_decayHFRatioDelegate>("UnityEngine.AudioReverbFilter::set_decayHFRatio");
			AudioReverbFilter.get_reflectionsLevelDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_reflectionsLevelDelegate>("UnityEngine.AudioReverbFilter::get_reflectionsLevel");
			AudioReverbFilter.set_reflectionsLevelDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_reflectionsLevelDelegate>("UnityEngine.AudioReverbFilter::set_reflectionsLevel");
			AudioReverbFilter.get_reflectionsDelayDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_reflectionsDelayDelegate>("UnityEngine.AudioReverbFilter::get_reflectionsDelay");
			AudioReverbFilter.set_reflectionsDelayDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_reflectionsDelayDelegate>("UnityEngine.AudioReverbFilter::set_reflectionsDelay");
			AudioReverbFilter.get_reverbLevelDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_reverbLevelDelegate>("UnityEngine.AudioReverbFilter::get_reverbLevel");
			AudioReverbFilter.get_reverbDelayDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_reverbDelayDelegate>("UnityEngine.AudioReverbFilter::get_reverbDelay");
			AudioReverbFilter.set_reverbDelayDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_reverbDelayDelegate>("UnityEngine.AudioReverbFilter::set_reverbDelay");
			AudioReverbFilter.get_diffusionDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_diffusionDelegate>("UnityEngine.AudioReverbFilter::get_diffusion");
			AudioReverbFilter.set_diffusionDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_diffusionDelegate>("UnityEngine.AudioReverbFilter::set_diffusion");
			AudioReverbFilter.get_densityDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_densityDelegate>("UnityEngine.AudioReverbFilter::get_density");
			AudioReverbFilter.set_densityDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_densityDelegate>("UnityEngine.AudioReverbFilter::set_density");
			AudioReverbFilter.get_hfReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_hfReferenceDelegate>("UnityEngine.AudioReverbFilter::get_hfReference");
			AudioReverbFilter.set_hfReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_hfReferenceDelegate>("UnityEngine.AudioReverbFilter::set_hfReference");
			AudioReverbFilter.get_roomLFDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_roomLFDelegate>("UnityEngine.AudioReverbFilter::get_roomLF");
			AudioReverbFilter.set_roomLFDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_roomLFDelegate>("UnityEngine.AudioReverbFilter::set_roomLF");
			AudioReverbFilter.get_lfReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.get_lfReferenceDelegate>("UnityEngine.AudioReverbFilter::get_lfReference");
			AudioReverbFilter.set_lfReferenceDelegateField = IL2CPP.ResolveICall<AudioReverbFilter.set_lfReferenceDelegate>("UnityEngine.AudioReverbFilter::set_lfReference");
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00003ADE File Offset: 0x00001CDE
		public AudioReverbFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600016D RID: 365 RVA: 0x000060D6 File Offset: 0x000042D6
		// (set) Token: 0x0600016E RID: 366 RVA: 0x000060E8 File Offset: 0x000042E8
		public float room
		{
			get
			{
				return AudioReverbFilter.get_roomDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_roomDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600016F RID: 367 RVA: 0x000060FE File Offset: 0x000042FE
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00006110 File Offset: 0x00004310
		public float roomHF
		{
			get
			{
				return AudioReverbFilter.get_roomHFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_roomHFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00006128 File Offset: 0x00004328
		// (set) Token: 0x06000172 RID: 370 RVA: 0x0000614A File Offset: 0x0000434A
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000616A File Offset: 0x0000436A
		// (set) Token: 0x06000175 RID: 373 RVA: 0x0000617C File Offset: 0x0000437C
		public float decayHFRatio
		{
			get
			{
				return AudioReverbFilter.get_decayHFRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_decayHFRatioDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00006192 File Offset: 0x00004392
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000061A4 File Offset: 0x000043A4
		public float reflectionsLevel
		{
			get
			{
				return AudioReverbFilter.get_reflectionsLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_reflectionsLevelDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000178 RID: 376 RVA: 0x000061BA File Offset: 0x000043BA
		// (set) Token: 0x06000179 RID: 377 RVA: 0x000061CC File Offset: 0x000043CC
		public float reflectionsDelay
		{
			get
			{
				return AudioReverbFilter.get_reflectionsDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_reflectionsDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600017B RID: 379 RVA: 0x000061F4 File Offset: 0x000043F4
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00006206 File Offset: 0x00004406
		public float reverbDelay
		{
			get
			{
				return AudioReverbFilter.get_reverbDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_reverbDelayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000621C File Offset: 0x0000441C
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000622E File Offset: 0x0000442E
		public float diffusion
		{
			get
			{
				return AudioReverbFilter.get_diffusionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_diffusionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00006244 File Offset: 0x00004444
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00006256 File Offset: 0x00004456
		public float density
		{
			get
			{
				return AudioReverbFilter.get_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_densityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000626C File Offset: 0x0000446C
		// (set) Token: 0x06000182 RID: 386 RVA: 0x0000627E File Offset: 0x0000447E
		public float hfReference
		{
			get
			{
				return AudioReverbFilter.get_hfReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_hfReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00006294 File Offset: 0x00004494
		// (set) Token: 0x06000184 RID: 388 RVA: 0x000062A6 File Offset: 0x000044A6
		public float roomLF
		{
			get
			{
				return AudioReverbFilter.get_roomLFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_roomLFDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000062BC File Offset: 0x000044BC
		// (set) Token: 0x06000186 RID: 390 RVA: 0x000062CE File Offset: 0x000044CE
		public float lfReference
		{
			get
			{
				return AudioReverbFilter.get_lfReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioReverbFilter.set_lfReferenceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_set_reverbPreset_Public_set_Void_AudioReverbPreset_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_set_dryLevel_Public_set_Void_Single_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_set_decayTime_Public_set_Void_Single_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_set_reverbLevel_Public_set_Void_Single_0;

		// Token: 0x040000ED RID: 237
		private static readonly AudioReverbFilter.get_reverbPresetDelegate get_reverbPresetDelegateField;

		// Token: 0x040000EE RID: 238
		private static readonly AudioReverbFilter.get_dryLevelDelegate get_dryLevelDelegateField;

		// Token: 0x040000EF RID: 239
		private static readonly AudioReverbFilter.get_roomDelegate get_roomDelegateField;

		// Token: 0x040000F0 RID: 240
		private static readonly AudioReverbFilter.set_roomDelegate set_roomDelegateField;

		// Token: 0x040000F1 RID: 241
		private static readonly AudioReverbFilter.get_roomHFDelegate get_roomHFDelegateField;

		// Token: 0x040000F2 RID: 242
		private static readonly AudioReverbFilter.set_roomHFDelegate set_roomHFDelegateField;

		// Token: 0x040000F3 RID: 243
		private static readonly AudioReverbFilter.get_decayTimeDelegate get_decayTimeDelegateField;

		// Token: 0x040000F4 RID: 244
		private static readonly AudioReverbFilter.get_decayHFRatioDelegate get_decayHFRatioDelegateField;

		// Token: 0x040000F5 RID: 245
		private static readonly AudioReverbFilter.set_decayHFRatioDelegate set_decayHFRatioDelegateField;

		// Token: 0x040000F6 RID: 246
		private static readonly AudioReverbFilter.get_reflectionsLevelDelegate get_reflectionsLevelDelegateField;

		// Token: 0x040000F7 RID: 247
		private static readonly AudioReverbFilter.set_reflectionsLevelDelegate set_reflectionsLevelDelegateField;

		// Token: 0x040000F8 RID: 248
		private static readonly AudioReverbFilter.get_reflectionsDelayDelegate get_reflectionsDelayDelegateField;

		// Token: 0x040000F9 RID: 249
		private static readonly AudioReverbFilter.set_reflectionsDelayDelegate set_reflectionsDelayDelegateField;

		// Token: 0x040000FA RID: 250
		private static readonly AudioReverbFilter.get_reverbLevelDelegate get_reverbLevelDelegateField;

		// Token: 0x040000FB RID: 251
		private static readonly AudioReverbFilter.get_reverbDelayDelegate get_reverbDelayDelegateField;

		// Token: 0x040000FC RID: 252
		private static readonly AudioReverbFilter.set_reverbDelayDelegate set_reverbDelayDelegateField;

		// Token: 0x040000FD RID: 253
		private static readonly AudioReverbFilter.get_diffusionDelegate get_diffusionDelegateField;

		// Token: 0x040000FE RID: 254
		private static readonly AudioReverbFilter.set_diffusionDelegate set_diffusionDelegateField;

		// Token: 0x040000FF RID: 255
		private static readonly AudioReverbFilter.get_densityDelegate get_densityDelegateField;

		// Token: 0x04000100 RID: 256
		private static readonly AudioReverbFilter.set_densityDelegate set_densityDelegateField;

		// Token: 0x04000101 RID: 257
		private static readonly AudioReverbFilter.get_hfReferenceDelegate get_hfReferenceDelegateField;

		// Token: 0x04000102 RID: 258
		private static readonly AudioReverbFilter.set_hfReferenceDelegate set_hfReferenceDelegateField;

		// Token: 0x04000103 RID: 259
		private static readonly AudioReverbFilter.get_roomLFDelegate get_roomLFDelegateField;

		// Token: 0x04000104 RID: 260
		private static readonly AudioReverbFilter.set_roomLFDelegate set_roomLFDelegateField;

		// Token: 0x04000105 RID: 261
		private static readonly AudioReverbFilter.get_lfReferenceDelegate get_lfReferenceDelegateField;

		// Token: 0x04000106 RID: 262
		private static readonly AudioReverbFilter.set_lfReferenceDelegate set_lfReferenceDelegateField;

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x06000188 RID: 392
		private delegate AudioReverbPreset get_reverbPresetDelegate(IntPtr @this);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x0600018A RID: 394
		private delegate float get_dryLevelDelegate(IntPtr @this);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x0600018C RID: 396
		private delegate float get_roomDelegate(IntPtr @this);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x0600018E RID: 398
		private delegate void set_roomDelegate(IntPtr @this, float value);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000190 RID: 400
		private delegate float get_roomHFDelegate(IntPtr @this);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000192 RID: 402
		private delegate void set_roomHFDelegate(IntPtr @this, float value);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x06000194 RID: 404
		private delegate float get_decayTimeDelegate(IntPtr @this);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x06000196 RID: 406
		private delegate float get_decayHFRatioDelegate(IntPtr @this);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x06000198 RID: 408
		private delegate void set_decayHFRatioDelegate(IntPtr @this, float value);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x0600019A RID: 410
		private delegate float get_reflectionsLevelDelegate(IntPtr @this);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x0600019C RID: 412
		private delegate void set_reflectionsLevelDelegate(IntPtr @this, float value);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x0600019E RID: 414
		private delegate float get_reflectionsDelayDelegate(IntPtr @this);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x060001A0 RID: 416
		private delegate void set_reflectionsDelayDelegate(IntPtr @this, float value);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x060001A2 RID: 418
		private delegate float get_reverbLevelDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x060001A4 RID: 420
		private delegate float get_reverbDelayDelegate(IntPtr @this);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x060001A6 RID: 422
		private delegate void set_reverbDelayDelegate(IntPtr @this, float value);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x060001A8 RID: 424
		private delegate float get_diffusionDelegate(IntPtr @this);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x060001AA RID: 426
		private delegate void set_diffusionDelegate(IntPtr @this, float value);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x060001AC RID: 428
		private delegate float get_densityDelegate(IntPtr @this);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x060001AE RID: 430
		private delegate void set_densityDelegate(IntPtr @this, float value);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x060001B0 RID: 432
		private delegate float get_hfReferenceDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x060001B2 RID: 434
		private delegate void set_hfReferenceDelegate(IntPtr @this, float value);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x060001B4 RID: 436
		private delegate float get_roomLFDelegate(IntPtr @this);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x060001B6 RID: 438
		private delegate void set_roomLFDelegate(IntPtr @this, float value);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x060001B8 RID: 440
		private delegate float get_lfReferenceDelegate(IntPtr @this);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x060001BA RID: 442
		private delegate void set_lfReferenceDelegate(IntPtr @this, float value);
	}
}
