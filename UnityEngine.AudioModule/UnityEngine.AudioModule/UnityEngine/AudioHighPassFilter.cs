using System;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020000EB RID: 235
	public sealed class AudioHighPassFilter : Behaviour
	{
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00008E9A File Offset: 0x0000709A
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00008EEA File Offset: 0x000070EA
		public float cutoffFrequency
		{
			get
			{
				return AudioHighPassFilter.get_cutoffFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioHighPassFilter.set_cutoffFrequencyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00008F00 File Offset: 0x00007100
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00008F12 File Offset: 0x00007112
		public float highpassResonanceQ
		{
			get
			{
				return AudioHighPassFilter.get_highpassResonanceQDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				AudioHighPassFilter.set_highpassResonanceQDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x040001B8 RID: 440
		private static readonly AudioHighPassFilter.get_cutoffFrequencyDelegate get_cutoffFrequencyDelegateField = IL2CPP.ResolveICall<AudioHighPassFilter.get_cutoffFrequencyDelegate>("UnityEngine.AudioHighPassFilter::get_cutoffFrequency");

		// Token: 0x040001B9 RID: 441
		private static readonly AudioHighPassFilter.set_cutoffFrequencyDelegate set_cutoffFrequencyDelegateField = IL2CPP.ResolveICall<AudioHighPassFilter.set_cutoffFrequencyDelegate>("UnityEngine.AudioHighPassFilter::set_cutoffFrequency");

		// Token: 0x040001BA RID: 442
		private static readonly AudioHighPassFilter.get_highpassResonanceQDelegate get_highpassResonanceQDelegateField = IL2CPP.ResolveICall<AudioHighPassFilter.get_highpassResonanceQDelegate>("UnityEngine.AudioHighPassFilter::get_highpassResonanceQ");

		// Token: 0x040001BB RID: 443
		private static readonly AudioHighPassFilter.set_highpassResonanceQDelegate set_highpassResonanceQDelegateField = IL2CPP.ResolveICall<AudioHighPassFilter.set_highpassResonanceQDelegate>("UnityEngine.AudioHighPassFilter::set_highpassResonanceQ");

		// Token: 0x020000EC RID: 236
		// (Invoke) Token: 0x06000398 RID: 920
		private delegate float get_cutoffFrequencyDelegate(IntPtr @this);

		// Token: 0x020000ED RID: 237
		// (Invoke) Token: 0x0600039A RID: 922
		private delegate void set_cutoffFrequencyDelegate(IntPtr @this, float value);

		// Token: 0x020000EE RID: 238
		// (Invoke) Token: 0x0600039C RID: 924
		private delegate float get_highpassResonanceQDelegate(IntPtr @this);

		// Token: 0x020000EF RID: 239
		// (Invoke) Token: 0x0600039E RID: 926
		private delegate void set_highpassResonanceQDelegate(IntPtr @this, float value);
	}
}
