using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Audio
{
	// Token: 0x020000A4 RID: 164
	public class AudioMixerGroup : Object
	{
		// Token: 0x06000294 RID: 660 RVA: 0x00007B28 File Offset: 0x00005D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172039, XrefRangeEnd = 1172043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioMixerGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioMixerGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerGroup.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00007B74 File Offset: 0x00005D74
		// Note: this type is marked as 'beforefieldinit'.
		static AudioMixerGroup()
		{
			Il2CppClassPointerStore<AudioMixerGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Audio", "AudioMixerGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioMixerGroup>.NativeClassPtr);
			AudioMixerGroup.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerGroup>.NativeClassPtr, 100663425);
			AudioMixerGroup.get_audioMixerDelegateField = IL2CPP.ResolveICall<AudioMixerGroup.get_audioMixerDelegate>("UnityEngine.Audio.AudioMixerGroup::get_audioMixer");
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000369A File Offset: 0x0000189A
		public AudioMixerGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00007BC8 File Offset: 0x00005DC8
		public AudioMixer audioMixer
		{
			get
			{
				IntPtr intPtr = AudioMixerGroup.get_audioMixerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixer>(intPtr2) : null;
			}
		}

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x04000154 RID: 340
		private static readonly AudioMixerGroup.get_audioMixerDelegate get_audioMixerDelegateField;

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x06000299 RID: 665
		private delegate IntPtr get_audioMixerDelegate(IntPtr @this);
	}
}
