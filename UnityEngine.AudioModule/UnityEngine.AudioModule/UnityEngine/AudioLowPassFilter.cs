using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x02000042 RID: 66
	public sealed class AudioLowPassFilter : Behaviour
	{
		// Token: 0x0600012F RID: 303 RVA: 0x000057E8 File Offset: 0x000039E8
		// Note: this type is marked as 'beforefieldinit'.
		static AudioLowPassFilter()
		{
			Il2CppClassPointerStore<AudioLowPassFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioLowPassFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioLowPassFilter>.NativeClassPtr);
			AudioLowPassFilter.GetCustomLowpassLevelCurveCopyDelegateField = IL2CPP.ResolveICall<AudioLowPassFilter.GetCustomLowpassLevelCurveCopyDelegate>("UnityEngine.AudioLowPassFilter::GetCustomLowpassLevelCurveCopy");
			AudioLowPassFilter.SetCustomLowpassLevelCurveHelperDelegateField = IL2CPP.ResolveICall<AudioLowPassFilter.SetCustomLowpassLevelCurveHelperDelegate>("UnityEngine.AudioLowPassFilter::SetCustomLowpassLevelCurveHelper");
			AudioLowPassFilter.get_cutoffFrequencyDelegateField = IL2CPP.ResolveICall<AudioLowPassFilter.get_cutoffFrequencyDelegate>("UnityEngine.AudioLowPassFilter::get_cutoffFrequency");
			AudioLowPassFilter.set_cutoffFrequencyDelegateField = IL2CPP.ResolveICall<AudioLowPassFilter.set_cutoffFrequencyDelegate>("UnityEngine.AudioLowPassFilter::set_cutoffFrequency");
			AudioLowPassFilter.get_lowpassResonanceQDelegateField = IL2CPP.ResolveICall<AudioLowPassFilter.get_lowpassResonanceQDelegate>("UnityEngine.AudioLowPassFilter::get_lowpassResonanceQ");
			AudioLowPassFilter.set_lowpassResonanceQDelegateField = IL2CPP.ResolveICall<AudioLowPassFilter.set_lowpassResonanceQDelegate>("UnityEngine.AudioLowPassFilter::set_lowpassResonanceQ");
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00003ADE File Offset: 0x00001CDE
		public AudioLowPassFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005874 File Offset: 0x00003A74
		public AnimationCurve GetCustomLowpassLevelCurveCopy()
		{
			IntPtr intPtr = AudioLowPassFilter.GetCustomLowpassLevelCurveCopyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000058A9 File Offset: 0x00003AA9
		public static void SetCustomLowpassLevelCurveHelper(AudioLowPassFilter source, AnimationCurve curve)
		{
			AudioLowPassFilter.SetCustomLowpassLevelCurveHelperDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), IL2CPP.Il2CppObjectBaseToPtr(curve));
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000133 RID: 307 RVA: 0x000058C8 File Offset: 0x00003AC8
		// (set) Token: 0x06000134 RID: 308 RVA: 0x000058E0 File Offset: 0x00003AE0
		public AnimationCurve customCutoffCurve
		{
			get
			{
				return this.GetCustomLowpassLevelCurveCopy();
			}
			set
			{
				AudioLowPassFilter.SetCustomLowpassLevelCurveHelper(this, value);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000135 RID: 309 RVA: 0x000058EB File Offset: 0x00003AEB
		// (set) Token: 0x06000136 RID: 310 RVA: 0x000058FD File Offset: 0x00003AFD
		public float cutoffFrequency
		{
			get
			{
				return AudioLowPassFilter.get_cutoffFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioLowPassFilter.set_cutoffFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00005913 File Offset: 0x00003B13
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00005925 File Offset: 0x00003B25
		public float lowpassResonanceQ
		{
			get
			{
				return AudioLowPassFilter.get_lowpassResonanceQDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioLowPassFilter.set_lowpassResonanceQDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040000D5 RID: 213
		private static readonly AudioLowPassFilter.GetCustomLowpassLevelCurveCopyDelegate GetCustomLowpassLevelCurveCopyDelegateField;

		// Token: 0x040000D6 RID: 214
		private static readonly AudioLowPassFilter.SetCustomLowpassLevelCurveHelperDelegate SetCustomLowpassLevelCurveHelperDelegateField;

		// Token: 0x040000D7 RID: 215
		private static readonly AudioLowPassFilter.get_cutoffFrequencyDelegate get_cutoffFrequencyDelegateField;

		// Token: 0x040000D8 RID: 216
		private static readonly AudioLowPassFilter.set_cutoffFrequencyDelegate set_cutoffFrequencyDelegateField;

		// Token: 0x040000D9 RID: 217
		private static readonly AudioLowPassFilter.get_lowpassResonanceQDelegate get_lowpassResonanceQDelegateField;

		// Token: 0x040000DA RID: 218
		private static readonly AudioLowPassFilter.set_lowpassResonanceQDelegate set_lowpassResonanceQDelegateField;

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x0600013A RID: 314
		private delegate IntPtr GetCustomLowpassLevelCurveCopyDelegate(IntPtr @this);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x0600013C RID: 316
		private delegate void SetCustomLowpassLevelCurveHelperDelegate(IntPtr source, IntPtr curve);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x0600013E RID: 318
		private delegate float get_cutoffFrequencyDelegate(IntPtr @this);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000140 RID: 320
		private delegate void set_cutoffFrequencyDelegate(IntPtr @this, float value);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x06000142 RID: 322
		private delegate float get_lowpassResonanceQDelegate(IntPtr @this);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000144 RID: 324
		private delegate void set_lowpassResonanceQDelegate(IntPtr @this, float value);
	}
}
