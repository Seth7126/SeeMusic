using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using VideoKit.Devices;
using VideoKit.Recorders.Clocks;
using VideoKit.Utilities;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200006F RID: 111
	public sealed class AudioMixerInput : global::Il2CppSystem.Object
	{
		// Token: 0x06000526 RID: 1318 RVA: 0x000197B8 File Offset: 0x000179B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1112658, RefRangeEnd = 1112660, XrefRangeStart = 1112578, XrefRangeEnd = 1112658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioMixerInput(MediaRecorder recorder, IClock clock, VideoKitAudioManager audioManager, AudioListener audioListener)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioManager);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioListener);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitAudioManager_AudioListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00019864 File Offset: 0x00017A64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112660, XrefRangeEnd = 1112661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioMixerInput(MediaRecorder recorder, VideoKitAudioManager audioManager, AudioListener audioListener)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioManager);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioListener);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitAudioManager_AudioListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000198F8 File Offset: 0x00017AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112661, XrefRangeEnd = 1112673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001993C File Offset: 0x00017B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112673, XrefRangeEnd = 1112685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr_ClearBuffers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00019980 File Offset: 0x00017B80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1112715, RefRangeEnd = 1112717, XrefRangeStart = 1112685, XrefRangeEnd = 1112715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MixBuffers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr_MixBuffers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000199C4 File Offset: 0x00017BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112717, XrefRangeEnd = 1112726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeviceSampleBuffer(AudioBuffer audioBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(audioBuffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr_OnDeviceSampleBuffer_Private_Void_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00019A24 File Offset: 0x00017C24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112726, XrefRangeEnd = 1112735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnUnitySampleBuffer(Il2CppStructArray<float> sampleBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr_OnUnitySampleBuffer_Private_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00019A80 File Offset: 0x00017C80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112735, XrefRangeEnd = 1112737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Mix(Il2CppStructArray<float> srcA, Il2CppStructArray<float> srcB, Il2CppStructArray<float> dst)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(srcA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(srcB);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dst);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr_Mix_Private_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00019B0C File Offset: 0x00017D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112737, XrefRangeEnd = 1112738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float _Mix_g__FTH_22_0(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.NativeMethodInfoPtr__Mix_g__FTH_22_0_Internal_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00019B60 File Offset: 0x00017D60
		// Note: this type is marked as 'beforefieldinit'.
		static AudioMixerInput()
		{
			Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "AudioMixerInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr);
			AudioMixerInput.NativeFieldInfoPtr_audioDeviceGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "audioDeviceGain");
			AudioMixerInput.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "recorder");
			AudioMixerInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "clock");
			AudioMixerInput.NativeFieldInfoPtr_audioManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "audioManager");
			AudioMixerInput.NativeFieldInfoPtr_attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "attachment");
			AudioMixerInput.NativeFieldInfoPtr_deviceRingBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "deviceRingBuffer");
			AudioMixerInput.NativeFieldInfoPtr_unityRingBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "unityRingBuffer");
			AudioMixerInput.NativeFieldInfoPtr_deviceSampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "deviceSampleBuffer");
			AudioMixerInput.NativeFieldInfoPtr_unitySampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "unitySampleBuffer");
			AudioMixerInput.NativeFieldInfoPtr_mixedBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "mixedBuffer");
			AudioMixerInput.NativeFieldInfoPtr_signal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "signal");
			AudioMixerInput.NativeFieldInfoPtr_deviceFence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "deviceFence");
			AudioMixerInput.NativeFieldInfoPtr_unityFence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "unityFence");
			AudioMixerInput.NativeFieldInfoPtr_RingBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "RingBufferSize");
			AudioMixerInput.NativeFieldInfoPtr_MixBufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "MixBufferSize");
			AudioMixerInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitAudioManager_AudioListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663815);
			AudioMixerInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitAudioManager_AudioListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663816);
			AudioMixerInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663817);
			AudioMixerInput.NativeMethodInfoPtr_ClearBuffers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663818);
			AudioMixerInput.NativeMethodInfoPtr_MixBuffers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663819);
			AudioMixerInput.NativeMethodInfoPtr_OnDeviceSampleBuffer_Private_Void_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663820);
			AudioMixerInput.NativeMethodInfoPtr_OnUnitySampleBuffer_Private_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663821);
			AudioMixerInput.NativeMethodInfoPtr_Mix_Private_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663822);
			AudioMixerInput.NativeMethodInfoPtr__Mix_g__FTH_22_0_Internal_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, 100663823);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000030C0 File Offset: 0x000012C0
		public AudioMixerInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00019D70 File Offset: 0x00017F70
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00019D98 File Offset: 0x00017F98
		public unsafe float audioDeviceGain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_audioDeviceGain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_audioDeviceGain)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x00019DBC File Offset: 0x00017FBC
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x00019DF0 File Offset: 0x00017FF0
		public unsafe MediaRecorder recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x00019E18 File Offset: 0x00018018
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x00019E4C File Offset: 0x0001804C
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x00019E74 File Offset: 0x00018074
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x00019EA8 File Offset: 0x000180A8
		public unsafe VideoKitAudioManager audioManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_audioManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitAudioManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_audioManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00019ED0 File Offset: 0x000180D0
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00019F04 File Offset: 0x00018104
		public unsafe AudioMixerInput.AudioMixerInputAttachment attachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_attachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioMixerInput.AudioMixerInputAttachment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00019F2C File Offset: 0x0001812C
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x00019F60 File Offset: 0x00018160
		public unsafe RingBuffer<float> deviceRingBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_deviceRingBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RingBuffer<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_deviceRingBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x00019F88 File Offset: 0x00018188
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x00019FBC File Offset: 0x000181BC
		public unsafe RingBuffer<float> unityRingBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_unityRingBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RingBuffer<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_unityRingBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x00019FE4 File Offset: 0x000181E4
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x0001A018 File Offset: 0x00018218
		public unsafe Il2CppStructArray<float> deviceSampleBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_deviceSampleBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_deviceSampleBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001A040 File Offset: 0x00018240
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x0001A074 File Offset: 0x00018274
		public unsafe Il2CppStructArray<float> unitySampleBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_unitySampleBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_unitySampleBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001A09C File Offset: 0x0001829C
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x0001A0D0 File Offset: 0x000182D0
		public unsafe Il2CppStructArray<float> mixedBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_mixedBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_mixedBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001A0F8 File Offset: 0x000182F8
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0001A12C File Offset: 0x0001832C
		public unsafe SharedSignal signal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_signal);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SharedSignal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_signal), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001A154 File Offset: 0x00018354
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001A188 File Offset: 0x00018388
		public unsafe global::Il2CppSystem.Object deviceFence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_deviceFence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_deviceFence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001A1B0 File Offset: 0x000183B0
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001A1E4 File Offset: 0x000183E4
		public unsafe global::Il2CppSystem.Object unityFence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_unityFence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.NativeFieldInfoPtr_unityFence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001A20C File Offset: 0x0001840C
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001A22A File Offset: 0x0001842A
		public unsafe static int RingBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AudioMixerInput.NativeFieldInfoPtr_RingBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioMixerInput.NativeFieldInfoPtr_RingBufferSize, (void*)(&value));
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001A23C File Offset: 0x0001843C
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0001A25A File Offset: 0x0001845A
		public unsafe static int MixBufferSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(AudioMixerInput.NativeFieldInfoPtr_MixBufferSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioMixerInput.NativeFieldInfoPtr_MixBufferSize, (void*)(&value));
			}
		}

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeFieldInfoPtr_audioDeviceGain;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeFieldInfoPtr_audioManager;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeFieldInfoPtr_attachment;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeFieldInfoPtr_deviceRingBuffer;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeFieldInfoPtr_unityRingBuffer;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeFieldInfoPtr_deviceSampleBuffer;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeFieldInfoPtr_unitySampleBuffer;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeFieldInfoPtr_mixedBuffer;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_signal;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeFieldInfoPtr_deviceFence;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeFieldInfoPtr_unityFence;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeFieldInfoPtr_RingBufferSize;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeFieldInfoPtr_MixBufferSize;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitAudioManager_AudioListener_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitAudioManager_AudioListener_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_ClearBuffers_Private_Void_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_MixBuffers_Private_Void_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_OnDeviceSampleBuffer_Private_Void_AudioBuffer_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_OnUnitySampleBuffer_Private_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_Mix_Private_Void_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_Il2CppStructArray_1_Single_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr__Mix_g__FTH_22_0_Internal_Static_Single_Single_0;

		// Token: 0x02000070 RID: 112
		public class AudioMixerInputAttachment : MonoBehaviour
		{
			// Token: 0x0600054F RID: 1359 RVA: 0x0001A26C File Offset: 0x0001846C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112568, XrefRangeEnd = 1112573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void add_OnSampleBuffer(Action<Il2CppStructArray<float>> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr_add_OnSampleBuffer_Public_add_Void_Action_1_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000550 RID: 1360 RVA: 0x0001A2C8 File Offset: 0x000184C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112573, XrefRangeEnd = 1112578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void remove_OnSampleBuffer(Action<Il2CppStructArray<float>> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr_remove_OnSampleBuffer_Public_rem_Void_Action_1_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x0001A324 File Offset: 0x00018524
			[CallerCount(0)]
			public unsafe void OnAudioFilterRead(Il2CppStructArray<float> data, int channels)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x0001A390 File Offset: 0x00018590
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AudioMixerInputAttachment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000553 RID: 1363 RVA: 0x0001A3DC File Offset: 0x000185DC
			// Note: this type is marked as 'beforefieldinit'.
			static AudioMixerInputAttachment()
			{
				Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioMixerInput>.NativeClassPtr, "AudioMixerInputAttachment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr);
				AudioMixerInput.AudioMixerInputAttachment.NativeFieldInfoPtr_OnSampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr, "OnSampleBuffer");
				AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr_add_OnSampleBuffer_Public_add_Void_Action_1_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr, 100663824);
				AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr_remove_OnSampleBuffer_Public_rem_Void_Action_1_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr, 100663825);
				AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr, 100663826);
				AudioMixerInput.AudioMixerInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioMixerInput.AudioMixerInputAttachment>.NativeClassPtr, 100663827);
			}

			// Token: 0x06000554 RID: 1364 RVA: 0x00005DA7 File Offset: 0x00003FA7
			public AudioMixerInputAttachment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000555 RID: 1365 RVA: 0x0001A46C File Offset: 0x0001866C
			// (set) Token: 0x06000556 RID: 1366 RVA: 0x0001A4A0 File Offset: 0x000186A0
			public unsafe Action<Il2CppStructArray<float>> OnSampleBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.AudioMixerInputAttachment.NativeFieldInfoPtr_OnSampleBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Il2CppStructArray<float>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioMixerInput.AudioMixerInputAttachment.NativeFieldInfoPtr_OnSampleBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003F7 RID: 1015
			private static readonly IntPtr NativeFieldInfoPtr_OnSampleBuffer;

			// Token: 0x040003F8 RID: 1016
			private static readonly IntPtr NativeMethodInfoPtr_add_OnSampleBuffer_Public_add_Void_Action_1_Il2CppStructArray_1_Single_0;

			// Token: 0x040003F9 RID: 1017
			private static readonly IntPtr NativeMethodInfoPtr_remove_OnSampleBuffer_Public_rem_Void_Action_1_Il2CppStructArray_1_Single_0;

			// Token: 0x040003FA RID: 1018
			private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

			// Token: 0x040003FB RID: 1019
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
