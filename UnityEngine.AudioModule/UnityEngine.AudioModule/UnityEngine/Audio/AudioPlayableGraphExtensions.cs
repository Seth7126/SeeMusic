using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using UnityEngine.Playables;

namespace UnityEngine.Audio
{
	// Token: 0x02000101 RID: 257
	public static class AudioPlayableGraphExtensions
	{
		// Token: 0x060003CB RID: 971 RVA: 0x0000918F File Offset: 0x0000738F
		public static bool InternalCreateAudioOutput(ref PlayableGraph graph, string name, out PlayableOutputHandle handle)
		{
			return AudioPlayableGraphExtensions.InternalCreateAudioOutputDelegateField(ref graph, IL2CPP.ManagedStringToIl2Cpp(name), out handle);
		}

		// Token: 0x040001D1 RID: 465
		private static readonly AudioPlayableGraphExtensions.InternalCreateAudioOutputDelegate InternalCreateAudioOutputDelegateField = IL2CPP.ResolveICall<AudioPlayableGraphExtensions.InternalCreateAudioOutputDelegate>("UnityEngine.Audio.AudioPlayableGraphExtensions::InternalCreateAudioOutput");

		// Token: 0x02000102 RID: 258
		// (Invoke) Token: 0x060003CE RID: 974
		private delegate bool InternalCreateAudioOutputDelegate(IntPtr graph, IntPtr name, [Out] IntPtr handle);
	}
}
