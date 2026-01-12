using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Playables;

namespace UnityEngine.Audio
{
	// Token: 0x02000086 RID: 134
	[StructLayout(2)]
	public struct AudioClipPlayable
	{
		// Token: 0x06000223 RID: 547 RVA: 0x000070AC File Offset: 0x000052AC
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 845293, RefRangeEnd = 845331, XrefRangeStart = 845293, XrefRangeEnd = 845331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayableHandle GetHandle()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000070F0 File Offset: 0x000052F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172035, XrefRangeEnd = 1172039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(AudioClipPlayable other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AudioClipPlayable_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00007144 File Offset: 0x00005344
		// Note: this type is marked as 'beforefieldinit'.
		static AudioClipPlayable()
		{
			Il2CppClassPointerStore<AudioClipPlayable>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Audio", "AudioClipPlayable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioClipPlayable>.NativeClassPtr);
			AudioClipPlayable.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipPlayable>.NativeClassPtr, "m_Handle");
			AudioClipPlayable.NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipPlayable>.NativeClassPtr, 100663423);
			AudioClipPlayable.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AudioClipPlayable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipPlayable>.NativeClassPtr, 100663424);
			AudioClipPlayable.GetClipInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetClipInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetClipInternal");
			AudioClipPlayable.SetClipInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetClipInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetClipInternal");
			AudioClipPlayable.GetLoopedInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetLoopedInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetLoopedInternal");
			AudioClipPlayable.SetLoopedInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetLoopedInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetLoopedInternal");
			AudioClipPlayable.GetVolumeInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetVolumeInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetVolumeInternal");
			AudioClipPlayable.SetVolumeInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetVolumeInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetVolumeInternal");
			AudioClipPlayable.GetStereoPanInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetStereoPanInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetStereoPanInternal");
			AudioClipPlayable.SetStereoPanInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetStereoPanInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetStereoPanInternal");
			AudioClipPlayable.GetSpatialBlendInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetSpatialBlendInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetSpatialBlendInternal");
			AudioClipPlayable.SetSpatialBlendInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetSpatialBlendInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetSpatialBlendInternal");
			AudioClipPlayable.GetIsChannelPlayingInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetIsChannelPlayingInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetIsChannelPlayingInternal");
			AudioClipPlayable.GetStartDelayInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetStartDelayInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetStartDelayInternal");
			AudioClipPlayable.SetStartDelayInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetStartDelayInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetStartDelayInternal");
			AudioClipPlayable.GetPauseDelayInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.GetPauseDelayInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::GetPauseDelayInternal");
			AudioClipPlayable.SetPauseDelayInternalDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.SetPauseDelayInternalDelegate>("UnityEngine.Audio.AudioClipPlayable::SetPauseDelayInternal");
			AudioClipPlayable.InternalCreateAudioClipPlayableDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.InternalCreateAudioClipPlayableDelegate>("UnityEngine.Audio.AudioClipPlayable::InternalCreateAudioClipPlayable");
			AudioClipPlayable.ValidateTypeDelegateField = IL2CPP.ResolveICall<AudioClipPlayable.ValidateTypeDelegate>("UnityEngine.Audio.AudioClipPlayable::ValidateType");
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000072AF File Offset: 0x000054AF
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AudioClipPlayable>.NativeClassPtr, ref this));
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00006B6F File Offset: 0x00004D6F
		public static AudioClipPlayable Create(PlayableGraph graph, AudioClip clip, bool looping)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000072C4 File Offset: 0x000054C4
		public static PlayableHandle CreateHandle(PlayableGraph graph, AudioClip clip, bool looping)
		{
			PlayableHandle @null = PlayableHandle.Null;
			bool flag = !AudioClipPlayable.InternalCreateAudioClipPlayable(ref graph, clip, looping, ref @null);
			PlayableHandle playableHandle;
			if (flag)
			{
				playableHandle = PlayableHandle.Null;
			}
			else
			{
				playableHandle = @null;
			}
			return playableHandle;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000072F8 File Offset: 0x000054F8
		public static implicit operator Playable(AudioClipPlayable playable)
		{
			return new Playable(playable.GetHandle());
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00007318 File Offset: 0x00005518
		public static explicit operator AudioClipPlayable(Playable playable)
		{
			return new AudioClipPlayable(playable.GetHandle());
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00007338 File Offset: 0x00005538
		public AudioClip GetClip()
		{
			return AudioClipPlayable.GetClipInternal(ref this.m_Handle);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00007355 File Offset: 0x00005555
		public void SetClip(AudioClip value)
		{
			AudioClipPlayable.SetClipInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00007368 File Offset: 0x00005568
		public bool GetLooped()
		{
			return AudioClipPlayable.GetLoopedInternal(ref this.m_Handle);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00007385 File Offset: 0x00005585
		public void SetLooped(bool value)
		{
			AudioClipPlayable.SetLoopedInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00007398 File Offset: 0x00005598
		public float GetVolume()
		{
			return AudioClipPlayable.GetVolumeInternal(ref this.m_Handle);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x000073B8 File Offset: 0x000055B8
		public void SetVolume(float value)
		{
			bool flag = value < 0f || value > 1f;
			if (flag)
			{
				throw new ArgumentException("Trying to set AudioClipPlayable volume outside of range (0.0 - 1.0): " + value.ToString());
			}
			AudioClipPlayable.SetVolumeInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00007404 File Offset: 0x00005604
		public float GetStereoPan()
		{
			return AudioClipPlayable.GetStereoPanInternal(ref this.m_Handle);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x00007424 File Offset: 0x00005624
		public void SetStereoPan(float value)
		{
			bool flag = value < -1f || value > 1f;
			if (flag)
			{
				throw new ArgumentException("Trying to set AudioClipPlayable stereo pan outside of range (-1.0 - 1.0): " + value.ToString());
			}
			AudioClipPlayable.SetStereoPanInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00007470 File Offset: 0x00005670
		public float GetSpatialBlend()
		{
			return AudioClipPlayable.GetSpatialBlendInternal(ref this.m_Handle);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00007490 File Offset: 0x00005690
		public void SetSpatialBlend(float value)
		{
			bool flag = value < 0f || value > 1f;
			if (flag)
			{
				throw new ArgumentException("Trying to set AudioClipPlayable spatial blend outside of range (0.0 - 1.0): " + value.ToString());
			}
			AudioClipPlayable.SetSpatialBlendInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x000074DC File Offset: 0x000056DC
		public bool IsPlaying()
		{
			return this.IsChannelPlaying();
		}

		// Token: 0x06000236 RID: 566 RVA: 0x000074F4 File Offset: 0x000056F4
		public bool IsChannelPlaying()
		{
			return AudioClipPlayable.GetIsChannelPlayingInternal(ref this.m_Handle);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00007514 File Offset: 0x00005714
		public double GetStartDelay()
		{
			return AudioClipPlayable.GetStartDelayInternal(ref this.m_Handle);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00007531 File Offset: 0x00005731
		public void SetStartDelay(double value)
		{
			AudioClipPlayable.SetStartDelayInternal(ref this.m_Handle, value);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x00007544 File Offset: 0x00005744
		public double GetPauseDelay()
		{
			return AudioClipPlayable.GetPauseDelayInternal(ref this.m_Handle);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00007564 File Offset: 0x00005764
		public void GetPauseDelay(double value)
		{
			double pauseDelayInternal = AudioClipPlayable.GetPauseDelayInternal(ref this.m_Handle);
			bool flag = this.m_Handle.GetPlayState() == PlayState.Playing && (value < 0.05 || (pauseDelayInternal != 0.0 && pauseDelayInternal < 0.05));
			if (flag)
			{
				throw new ArgumentException("AudioClipPlayable.pauseDelay: Setting new delay when existing delay is too small or 0.0 (" + pauseDelayInternal.ToString() + "), audio system will not be able to change in time");
			}
			AudioClipPlayable.SetPauseDelayInternal(ref this.m_Handle, value);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x000075E6 File Offset: 0x000057E6
		public void Seek(double startTime, double startDelay)
		{
			this.Seek(startTime, startDelay, 0.0);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x000075FC File Offset: 0x000057FC
		public void Seek(double startTime, double startDelay, double duration)
		{
			AudioClipPlayable.SetStartDelayInternal(ref this.m_Handle, startDelay);
			bool flag = duration > 0.0;
			if (flag)
			{
				double num = startDelay + duration;
				bool flag2 = num >= this.m_Handle.GetDuration();
				if (flag2)
				{
					this.m_Handle.SetDone(true);
				}
				this.m_Handle.SetDuration(duration + startTime);
				AudioClipPlayable.SetPauseDelayInternal(ref this.m_Handle, startDelay + duration);
			}
			else
			{
				this.m_Handle.SetDone(true);
				this.m_Handle.SetDuration(double.MaxValue);
				AudioClipPlayable.SetPauseDelayInternal(ref this.m_Handle, 0.0);
			}
			this.m_Handle.SetTime(startTime);
			this.m_Handle.Play();
		}

		// Token: 0x0600023D RID: 573 RVA: 0x000076C4 File Offset: 0x000058C4
		public static AudioClip GetClipInternal(ref PlayableHandle hdl)
		{
			IntPtr intPtr = AudioClipPlayable.GetClipInternalDelegateField(ref hdl);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000076F7 File Offset: 0x000058F7
		public static void SetClipInternal(ref PlayableHandle hdl, AudioClip clip)
		{
			AudioClipPlayable.SetClipInternalDelegateField(ref hdl, IL2CPP.Il2CppObjectBaseToPtr(clip));
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00007710 File Offset: 0x00005910
		public static bool GetLoopedInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetLoopedInternalDelegateField(ref hdl);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00007720 File Offset: 0x00005920
		public static void SetLoopedInternal(ref PlayableHandle hdl, bool looped)
		{
			AudioClipPlayable.SetLoopedInternalDelegateField(ref hdl, looped);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00007734 File Offset: 0x00005934
		public static float GetVolumeInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetVolumeInternalDelegateField(ref hdl);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00007744 File Offset: 0x00005944
		public static void SetVolumeInternal(ref PlayableHandle hdl, float volume)
		{
			AudioClipPlayable.SetVolumeInternalDelegateField(ref hdl, volume);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00007758 File Offset: 0x00005958
		public static float GetStereoPanInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetStereoPanInternalDelegateField(ref hdl);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00007768 File Offset: 0x00005968
		public static void SetStereoPanInternal(ref PlayableHandle hdl, float stereoPan)
		{
			AudioClipPlayable.SetStereoPanInternalDelegateField(ref hdl, stereoPan);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000777C File Offset: 0x0000597C
		public static float GetSpatialBlendInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetSpatialBlendInternalDelegateField(ref hdl);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000778C File Offset: 0x0000598C
		public static void SetSpatialBlendInternal(ref PlayableHandle hdl, float spatialBlend)
		{
			AudioClipPlayable.SetSpatialBlendInternalDelegateField(ref hdl, spatialBlend);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x000077A0 File Offset: 0x000059A0
		public static bool GetIsChannelPlayingInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetIsChannelPlayingInternalDelegateField(ref hdl);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x000077B0 File Offset: 0x000059B0
		public static double GetStartDelayInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetStartDelayInternalDelegateField(ref hdl);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x000077C0 File Offset: 0x000059C0
		public static void SetStartDelayInternal(ref PlayableHandle hdl, double delay)
		{
			AudioClipPlayable.SetStartDelayInternalDelegateField(ref hdl, delay);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x000077D4 File Offset: 0x000059D4
		public static double GetPauseDelayInternal(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.GetPauseDelayInternalDelegateField(ref hdl);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x000077E4 File Offset: 0x000059E4
		public static void SetPauseDelayInternal(ref PlayableHandle hdl, double delay)
		{
			AudioClipPlayable.SetPauseDelayInternalDelegateField(ref hdl, delay);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x000077F8 File Offset: 0x000059F8
		public static bool InternalCreateAudioClipPlayable(ref PlayableGraph graph, AudioClip clip, bool looping, ref PlayableHandle handle)
		{
			return AudioClipPlayable.InternalCreateAudioClipPlayableDelegateField(ref graph, IL2CPP.Il2CppObjectBaseToPtr(clip), looping, ref handle);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00007819 File Offset: 0x00005A19
		public static bool ValidateType(ref PlayableHandle hdl)
		{
			return AudioClipPlayable.ValidateTypeDelegateField(ref hdl);
		}

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_GetHandle_Public_Virtual_Final_New_PlayableHandle_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AudioClipPlayable_0;

		// Token: 0x04000136 RID: 310
		[FieldOffset(0)]
		public PlayableHandle m_Handle;

		// Token: 0x04000137 RID: 311
		private static readonly AudioClipPlayable.GetClipInternalDelegate GetClipInternalDelegateField;

		// Token: 0x04000138 RID: 312
		private static readonly AudioClipPlayable.SetClipInternalDelegate SetClipInternalDelegateField;

		// Token: 0x04000139 RID: 313
		private static readonly AudioClipPlayable.GetLoopedInternalDelegate GetLoopedInternalDelegateField;

		// Token: 0x0400013A RID: 314
		private static readonly AudioClipPlayable.SetLoopedInternalDelegate SetLoopedInternalDelegateField;

		// Token: 0x0400013B RID: 315
		private static readonly AudioClipPlayable.GetVolumeInternalDelegate GetVolumeInternalDelegateField;

		// Token: 0x0400013C RID: 316
		private static readonly AudioClipPlayable.SetVolumeInternalDelegate SetVolumeInternalDelegateField;

		// Token: 0x0400013D RID: 317
		private static readonly AudioClipPlayable.GetStereoPanInternalDelegate GetStereoPanInternalDelegateField;

		// Token: 0x0400013E RID: 318
		private static readonly AudioClipPlayable.SetStereoPanInternalDelegate SetStereoPanInternalDelegateField;

		// Token: 0x0400013F RID: 319
		private static readonly AudioClipPlayable.GetSpatialBlendInternalDelegate GetSpatialBlendInternalDelegateField;

		// Token: 0x04000140 RID: 320
		private static readonly AudioClipPlayable.SetSpatialBlendInternalDelegate SetSpatialBlendInternalDelegateField;

		// Token: 0x04000141 RID: 321
		private static readonly AudioClipPlayable.GetIsChannelPlayingInternalDelegate GetIsChannelPlayingInternalDelegateField;

		// Token: 0x04000142 RID: 322
		private static readonly AudioClipPlayable.GetStartDelayInternalDelegate GetStartDelayInternalDelegateField;

		// Token: 0x04000143 RID: 323
		private static readonly AudioClipPlayable.SetStartDelayInternalDelegate SetStartDelayInternalDelegateField;

		// Token: 0x04000144 RID: 324
		private static readonly AudioClipPlayable.GetPauseDelayInternalDelegate GetPauseDelayInternalDelegateField;

		// Token: 0x04000145 RID: 325
		private static readonly AudioClipPlayable.SetPauseDelayInternalDelegate SetPauseDelayInternalDelegateField;

		// Token: 0x04000146 RID: 326
		private static readonly AudioClipPlayable.InternalCreateAudioClipPlayableDelegate InternalCreateAudioClipPlayableDelegateField;

		// Token: 0x04000147 RID: 327
		private static readonly AudioClipPlayable.ValidateTypeDelegate ValidateTypeDelegateField;

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x0600024F RID: 591
		private delegate IntPtr GetClipInternalDelegate(IntPtr hdl);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x06000251 RID: 593
		private delegate void SetClipInternalDelegate(IntPtr hdl, IntPtr clip);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x06000253 RID: 595
		private delegate bool GetLoopedInternalDelegate(IntPtr hdl);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x06000255 RID: 597
		private delegate void SetLoopedInternalDelegate(IntPtr hdl, bool looped);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x06000257 RID: 599
		private delegate float GetVolumeInternalDelegate(IntPtr hdl);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x06000259 RID: 601
		private delegate void SetVolumeInternalDelegate(IntPtr hdl, float volume);

		// Token: 0x0200008D RID: 141
		// (Invoke) Token: 0x0600025B RID: 603
		private delegate float GetStereoPanInternalDelegate(IntPtr hdl);

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x0600025D RID: 605
		private delegate void SetStereoPanInternalDelegate(IntPtr hdl, float stereoPan);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x0600025F RID: 607
		private delegate float GetSpatialBlendInternalDelegate(IntPtr hdl);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x06000261 RID: 609
		private delegate void SetSpatialBlendInternalDelegate(IntPtr hdl, float spatialBlend);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x06000263 RID: 611
		private delegate bool GetIsChannelPlayingInternalDelegate(IntPtr hdl);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x06000265 RID: 613
		private delegate double GetStartDelayInternalDelegate(IntPtr hdl);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x06000267 RID: 615
		private delegate void SetStartDelayInternalDelegate(IntPtr hdl, double delay);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x06000269 RID: 617
		private delegate double GetPauseDelayInternalDelegate(IntPtr hdl);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x0600026B RID: 619
		private delegate void SetPauseDelayInternalDelegate(IntPtr hdl, double delay);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x0600026D RID: 621
		private delegate bool InternalCreateAudioClipPlayableDelegate(IntPtr graph, IntPtr clip, bool looping, IntPtr handle);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x0600026F RID: 623
		private delegate bool ValidateTypeDelegate(IntPtr hdl);
	}
}
