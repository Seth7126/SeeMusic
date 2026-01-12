using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Audio
{
	// Token: 0x020000A6 RID: 166
	[StructLayout(2)]
	public struct AudioMixerPlayable
	{
		// Token: 0x0600029A RID: 666 RVA: 0x00007C00 File Offset: 0x00005E00
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00007C44 File Offset: 0x00005E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172043, XrefRangeEnd = 1172047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AudioMixerPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AudioMixerPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00007C98 File Offset: 0x00005E98
		// Note: this type is marked as 'beforefieldinit'.
		static AudioMixerPlayable()
		{
			Il2CppClassPointerStore<AudioMixerPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Audio", "AudioMixerPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioMixerPlayable>.NativeClassPtr);
			AudioMixerPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerPlayable>.NativeClassPtr, "m_Handle");
			AudioMixerPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerPlayable>.NativeClassPtr, 100663426);
			AudioMixerPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AudioMixerPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerPlayable>.NativeClassPtr, 100663427);
			AudioMixerPlayable.CreateAudioMixerPlayableInternalDelegateField = IL2CPP.ResolveICall<AudioMixerPlayable.CreateAudioMixerPlayableInternalDelegate>("UnityEngine.Audio.AudioMixerPlayable::CreateAudioMixerPlayableInternal");
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00007D13 File Offset: 0x00005F13
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AudioMixerPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00007D28 File Offset: 0x00005F28
		public static AudioMixerPlayable Create(PlayableGraph graph, [Optional] int inputCount, [Optional] bool normalizeInputVolumes)
		{
			PlayableHandle playableHandle = AudioMixerPlayable.CreateHandle(graph, inputCount, normalizeInputVolumes);
			return new AudioMixerPlayable(playableHandle);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00007D4C File Offset: 0x00005F4C
		public static PlayableHandle CreateHandle(PlayableGraph graph, int inputCount, bool normalizeInputVolumes)
		{
			PlayableHandle @null = PlayableHandle.Null;
			bool flag = !AudioMixerPlayable.CreateAudioMixerPlayableInternal(ref graph, normalizeInputVolumes, ref @null);
			PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = PlayableHandle.Null;
			}
			else
			{
				@null.SetInputCount(inputCount);
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00007D88 File Offset: 0x00005F88
		public static implicit operator Playable(AudioMixerPlayable playable)
		{
			return new Playable(playable.GetHandle());
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00007DA8 File Offset: 0x00005FA8
		public static explicit operator AudioMixerPlayable(Playable playable)
		{
			return new AudioMixerPlayable(playable.GetHandle());
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00007DC6 File Offset: 0x00005FC6
		public static bool CreateAudioMixerPlayableInternal(ref PlayableGraph graph, bool normalizeInputVolumes, ref PlayableHandle handle)
		{
			return AudioMixerPlayable.CreateAudioMixerPlayableInternalDelegateField(ref graph, normalizeInputVolumes, ref handle);
		}

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AudioMixerPlayable_0;

		// Token: 0x04000158 RID: 344
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x04000159 RID: 345
		private static readonly AudioMixerPlayable.CreateAudioMixerPlayableInternalDelegate CreateAudioMixerPlayableInternalDelegateField;

		// Token: 0x020000A7 RID: 167
		// (Invoke) Token: 0x060002A4 RID: 676
		private delegate bool CreateAudioMixerPlayableInternalDelegate(IntPtr graph, bool normalizeInputVolumes, IntPtr handle);
	}
}
