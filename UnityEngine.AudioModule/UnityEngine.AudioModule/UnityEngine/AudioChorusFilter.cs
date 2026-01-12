using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x02000049 RID: 73
	public sealed class AudioChorusFilter : Behaviour
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005CAD File Offset: 0x00003EAD
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0000593C File Offset: 0x00003B3C
		public unsafe float dryMix
		{
			get
			{
				return AudioChorusFilter.get_dryMixDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171913, RefRangeEnd = 1171915, XrefRangeStart = 1171911, XrefRangeEnd = 1171913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_dryMix_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00005CBF File Offset: 0x00003EBF
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00005990 File Offset: 0x00003B90
		public unsafe float wetMix1
		{
			get
			{
				return AudioChorusFilter.get_wetMix1DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171917, RefRangeEnd = 1171919, XrefRangeStart = 1171915, XrefRangeEnd = 1171917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_wetMix1_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00005CD1 File Offset: 0x00003ED1
		// (set) Token: 0x06000147 RID: 327 RVA: 0x000059E4 File Offset: 0x00003BE4
		public unsafe float wetMix2
		{
			get
			{
				return AudioChorusFilter.get_wetMix2DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171921, RefRangeEnd = 1171923, XrefRangeStart = 1171919, XrefRangeEnd = 1171921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_wetMix2_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00005CE3 File Offset: 0x00003EE3
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00005A38 File Offset: 0x00003C38
		public unsafe float wetMix3
		{
			get
			{
				return AudioChorusFilter.get_wetMix3DelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171925, RefRangeEnd = 1171927, XrefRangeStart = 1171923, XrefRangeEnd = 1171925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_wetMix3_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000152 RID: 338 RVA: 0x00005CF5 File Offset: 0x00003EF5
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00005A8C File Offset: 0x00003C8C
		public unsafe float delay
		{
			get
			{
				return AudioChorusFilter.get_delayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171929, RefRangeEnd = 1171931, XrefRangeStart = 1171927, XrefRangeEnd = 1171929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_delay_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00005D07 File Offset: 0x00003F07
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00005AE0 File Offset: 0x00003CE0
		public unsafe float rate
		{
			get
			{
				return AudioChorusFilter.get_rateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171933, RefRangeEnd = 1171935, XrefRangeStart = 1171931, XrefRangeEnd = 1171933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_rate_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00005D19 File Offset: 0x00003F19
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00005B34 File Offset: 0x00003D34
		public unsafe float depth
		{
			get
			{
				return AudioChorusFilter.get_depthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171937, RefRangeEnd = 1171939, XrefRangeStart = 1171935, XrefRangeEnd = 1171937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioChorusFilter.NativeMethodInfoPtr_set_depth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005B88 File Offset: 0x00003D88
		// Note: this type is marked as 'beforefieldinit'.
		static AudioChorusFilter()
		{
			Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioChorusFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr);
			AudioChorusFilter.NativeMethodInfoPtr_set_dryMix_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663391);
			AudioChorusFilter.NativeMethodInfoPtr_set_wetMix1_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663392);
			AudioChorusFilter.NativeMethodInfoPtr_set_wetMix2_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663393);
			AudioChorusFilter.NativeMethodInfoPtr_set_wetMix3_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663394);
			AudioChorusFilter.NativeMethodInfoPtr_set_delay_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663395);
			AudioChorusFilter.NativeMethodInfoPtr_set_rate_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663396);
			AudioChorusFilter.NativeMethodInfoPtr_set_depth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioChorusFilter>.NativeClassPtr, 100663397);
			AudioChorusFilter.get_dryMixDelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_dryMixDelegate>("UnityEngine.AudioChorusFilter::get_dryMix");
			AudioChorusFilter.get_wetMix1DelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_wetMix1Delegate>("UnityEngine.AudioChorusFilter::get_wetMix1");
			AudioChorusFilter.get_wetMix2DelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_wetMix2Delegate>("UnityEngine.AudioChorusFilter::get_wetMix2");
			AudioChorusFilter.get_wetMix3DelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_wetMix3Delegate>("UnityEngine.AudioChorusFilter::get_wetMix3");
			AudioChorusFilter.get_delayDelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_delayDelegate>("UnityEngine.AudioChorusFilter::get_delay");
			AudioChorusFilter.get_rateDelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_rateDelegate>("UnityEngine.AudioChorusFilter::get_rate");
			AudioChorusFilter.get_depthDelegateField = IL2CPP.ResolveICall<AudioChorusFilter.get_depthDelegate>("UnityEngine.AudioChorusFilter::get_depth");
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00003ADE File Offset: 0x00001CDE
		public AudioChorusFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00005D2C File Offset: 0x00003F2C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00005D4E File Offset: 0x00003F4E
		public float feedback
		{
			get
			{
				Debug.LogWarning("Warning! Feedback is deprecated. This property does nothing.");
				return 0f;
			}
			set
			{
				Debug.LogWarning("Warning! Feedback is deprecated. This property does nothing.");
			}
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_set_dryMix_Public_set_Void_Single_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_set_wetMix1_Public_set_Void_Single_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_set_wetMix2_Public_set_Void_Single_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_set_wetMix3_Public_set_Void_Single_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_set_delay_Public_set_Void_Single_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_set_rate_Public_set_Void_Single_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_set_depth_Public_set_Void_Single_0;

		// Token: 0x040000E2 RID: 226
		private static readonly AudioChorusFilter.get_dryMixDelegate get_dryMixDelegateField;

		// Token: 0x040000E3 RID: 227
		private static readonly AudioChorusFilter.get_wetMix1Delegate get_wetMix1DelegateField;

		// Token: 0x040000E4 RID: 228
		private static readonly AudioChorusFilter.get_wetMix2Delegate get_wetMix2DelegateField;

		// Token: 0x040000E5 RID: 229
		private static readonly AudioChorusFilter.get_wetMix3Delegate get_wetMix3DelegateField;

		// Token: 0x040000E6 RID: 230
		private static readonly AudioChorusFilter.get_delayDelegate get_delayDelegateField;

		// Token: 0x040000E7 RID: 231
		private static readonly AudioChorusFilter.get_rateDelegate get_rateDelegateField;

		// Token: 0x040000E8 RID: 232
		private static readonly AudioChorusFilter.get_depthDelegate get_depthDelegateField;

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000158 RID: 344
		private delegate float get_dryMixDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x0600015A RID: 346
		private delegate float get_wetMix1Delegate(IntPtr @this);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x0600015C RID: 348
		private delegate float get_wetMix2Delegate(IntPtr @this);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x0600015E RID: 350
		private delegate float get_wetMix3Delegate(IntPtr @this);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000160 RID: 352
		private delegate float get_delayDelegate(IntPtr @this);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x06000162 RID: 354
		private delegate float get_rateDelegate(IntPtr @this);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x06000164 RID: 356
		private delegate float get_depthDelegate(IntPtr @this);
	}
}
