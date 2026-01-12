using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine.Experimental.Audio
{
	// Token: 0x02000103 RID: 259
	public static class AudioClipExtensionsInternal
	{
		// Token: 0x060003CF RID: 975 RVA: 0x000091BD File Offset: 0x000073BD
		public static uint Internal_CreateAudioClipSampleProvider(AudioClip audioClip, ulong start, long end, bool loop, bool allowDrop, [Optional] bool loopPointIsStart)
		{
			return AudioClipExtensionsInternal.Internal_CreateAudioClipSampleProviderDelegateField(IL2CPP.Il2CppObjectBaseToPtr(audioClip), start, end, loop, allowDrop, loopPointIsStart);
		}

		// Token: 0x040001D2 RID: 466
		private static readonly AudioClipExtensionsInternal.Internal_CreateAudioClipSampleProviderDelegate Internal_CreateAudioClipSampleProviderDelegateField = IL2CPP.ResolveICall<AudioClipExtensionsInternal.Internal_CreateAudioClipSampleProviderDelegate>("UnityEngine.Experimental.Audio.AudioClipExtensionsInternal::Internal_CreateAudioClipSampleProvider");

		// Token: 0x02000104 RID: 260
		// (Invoke) Token: 0x060003D2 RID: 978
		private delegate uint Internal_CreateAudioClipSampleProviderDelegate(IntPtr audioClip, ulong start, long end, bool loop, bool allowDrop, bool loopPointIsStart);
	}
}
