using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Audio
{
	// Token: 0x02000105 RID: 261
	public static class AudioSampleProviderExtensionsInternal
	{
		// Token: 0x060003D3 RID: 979 RVA: 0x000091F8 File Offset: 0x000073F8
		public static float GetSpeed(AudioSampleProvider provider)
		{
			return AudioSampleProviderExtensionsInternal.InternalGetAudioSampleProviderSpeed(provider.id);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00009215 File Offset: 0x00007415
		public static float InternalGetAudioSampleProviderSpeed(uint providerId)
		{
			return AudioSampleProviderExtensionsInternal.InternalGetAudioSampleProviderSpeedDelegateField(providerId);
		}

		// Token: 0x040001D3 RID: 467
		private static readonly AudioSampleProviderExtensionsInternal.InternalGetAudioSampleProviderSpeedDelegate InternalGetAudioSampleProviderSpeedDelegateField = IL2CPP.ResolveICall<AudioSampleProviderExtensionsInternal.InternalGetAudioSampleProviderSpeedDelegate>("UnityEngine.Experimental.Audio.AudioSampleProviderExtensionsInternal::InternalGetAudioSampleProviderSpeed");

		// Token: 0x02000106 RID: 262
		// (Invoke) Token: 0x060003D7 RID: 983
		private delegate float InternalGetAudioSampleProviderSpeedDelegate(uint providerId);
	}
}
