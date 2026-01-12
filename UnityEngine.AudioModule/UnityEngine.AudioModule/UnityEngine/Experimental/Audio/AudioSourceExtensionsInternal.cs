using System;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Audio
{
	// Token: 0x02000107 RID: 263
	public static class AudioSourceExtensionsInternal
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x00009236 File Offset: 0x00007436
		public static void RegisterSampleProvider(AudioSource source, AudioSampleProvider provider)
		{
			AudioSourceExtensionsInternal.Internal_RegisterSampleProviderWithAudioSource(source, provider.id);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00009246 File Offset: 0x00007446
		public static void UnregisterSampleProvider(AudioSource source, AudioSampleProvider provider)
		{
			AudioSourceExtensionsInternal.Internal_UnregisterSampleProviderFromAudioSource(source, provider.id);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00009256 File Offset: 0x00007456
		public static void Internal_RegisterSampleProviderWithAudioSource(AudioSource source, uint providerId)
		{
			AudioSourceExtensionsInternal.Internal_RegisterSampleProviderWithAudioSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), providerId);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000928F File Offset: 0x0000748F
		public static void Internal_UnregisterSampleProviderFromAudioSource(AudioSource source, uint providerId)
		{
			AudioSourceExtensionsInternal.Internal_UnregisterSampleProviderFromAudioSourceDelegateField(IL2CPP.Il2CppObjectBaseToPtr(source), providerId);
		}

		// Token: 0x040001D4 RID: 468
		private static readonly AudioSourceExtensionsInternal.Internal_RegisterSampleProviderWithAudioSourceDelegate Internal_RegisterSampleProviderWithAudioSourceDelegateField = IL2CPP.ResolveICall<AudioSourceExtensionsInternal.Internal_RegisterSampleProviderWithAudioSourceDelegate>("UnityEngine.Experimental.Audio.AudioSourceExtensionsInternal::Internal_RegisterSampleProviderWithAudioSource");

		// Token: 0x040001D5 RID: 469
		private static readonly AudioSourceExtensionsInternal.Internal_UnregisterSampleProviderFromAudioSourceDelegate Internal_UnregisterSampleProviderFromAudioSourceDelegateField = IL2CPP.ResolveICall<AudioSourceExtensionsInternal.Internal_UnregisterSampleProviderFromAudioSourceDelegate>("UnityEngine.Experimental.Audio.AudioSourceExtensionsInternal::Internal_UnregisterSampleProviderFromAudioSource");

		// Token: 0x02000108 RID: 264
		// (Invoke) Token: 0x060003DE RID: 990
		private delegate void Internal_RegisterSampleProviderWithAudioSourceDelegate(IntPtr source, uint providerId);

		// Token: 0x02000109 RID: 265
		// (Invoke) Token: 0x060003E0 RID: 992
		private delegate void Internal_UnregisterSampleProviderFromAudioSourceDelegate(IntPtr source, uint providerId);
	}
}
