using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Audio
{
	// Token: 0x020000A8 RID: 168
	public class AudioMixerSnapshot : Object
	{
		// Token: 0x060002A5 RID: 677 RVA: 0x00007DDE File Offset: 0x00005FDE
		// Note: this type is marked as 'beforefieldinit'.
		static AudioMixerSnapshot()
		{
			Il2CppClassPointerStore<AudioMixerSnapshot>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Audio", "AudioMixerSnapshot");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioMixerSnapshot>.NativeClassPtr);
			AudioMixerSnapshot.get_audioMixerDelegateField = IL2CPP.ResolveICall<AudioMixerSnapshot.get_audioMixerDelegate>("UnityEngine.Audio.AudioMixerSnapshot::get_audioMixer");
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000369A File Offset: 0x0000189A
		public AudioMixerSnapshot(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00007E14 File Offset: 0x00006014
		public AudioMixer audioMixer
		{
			get
			{
				IntPtr intPtr = AudioMixerSnapshot.get_audioMixerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixer>(intPtr2) : null;
			}
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00007E49 File Offset: 0x00006049
		public void TransitionTo(float timeToReach)
		{
			this.audioMixer.TransitionToSnapshot(this, timeToReach);
		}

		// Token: 0x0400015A RID: 346
		private static readonly AudioMixerSnapshot.get_audioMixerDelegate get_audioMixerDelegateField;

		// Token: 0x020000A9 RID: 169
		// (Invoke) Token: 0x060002AA RID: 682
		private delegate IntPtr get_audioMixerDelegate(IntPtr @this);
	}
}
