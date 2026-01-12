using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using VideoKit.Devices;

namespace VideoKit
{
	// Token: 0x0200000B RID: 11
	public sealed class VideoKitAudioManager : VideoKitDeviceManager<AudioDevice>
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003900 File Offset: 0x00001B00
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003958 File Offset: 0x00001B58
		public unsafe override AudioDevice device
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_get_device_Public_Virtual_get_AudioDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioDevice>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109209, XrefRangeEnd = 1109212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_set_device_Public_Virtual_set_Void_AudioDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000039B4 File Offset: 0x00001BB4
		public unsafe override bool running
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_get_running_Public_Virtual_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003A04 File Offset: 0x00001C04
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1109217, RefRangeEnd = 1109219, XrefRangeStart = 1109212, XrefRangeEnd = 1109217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnAudioBuffer(Action<AudioBuffer> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_add_OnAudioBuffer_Public_add_Void_Action_1_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003A60 File Offset: 0x00001C60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1109224, RefRangeEnd = 1109226, XrefRangeStart = 1109219, XrefRangeEnd = 1109224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnAudioBuffer(Action<AudioBuffer> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_remove_OnAudioBuffer_Public_rem_Void_Action_1_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003ABC File Offset: 0x00001CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109226, XrefRangeEnd = 1109236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task StartRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_StartRunning_Public_Virtual_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003B14 File Offset: 0x00001D14
		[CallerCount(0)]
		public unsafe override void StopRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003B58 File Offset: 0x00001D58
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 328383, RefRangeEnd = 328387, XrefRangeStart = 328383, XrefRangeEnd = 328387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003B9C File Offset: 0x00001D9C
		[CallerCount(0)]
		public unsafe void OnSampleBuffer(AudioBuffer audioBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(audioBuffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_OnSampleBuffer_Private_Void_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003BFC File Offset: 0x00001DFC
		[CallerCount(0)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003C40 File Offset: 0x00001E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109236, XrefRangeEnd = 1109239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitAudioManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003C8C File Offset: 0x00001E8C
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitAudioManager()
		{
			Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit", "VideoKitAudioManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr);
			VideoKitAudioManager.NativeFieldInfoPtr_configureOnAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "configureOnAwake");
			VideoKitAudioManager.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "sampleRate");
			VideoKitAudioManager.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "channelCount");
			VideoKitAudioManager.NativeFieldInfoPtr_echoCancellation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "echoCancellation");
			VideoKitAudioManager.NativeFieldInfoPtr_OnAudioBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "OnAudioBuffer");
			VideoKitAudioManager.NativeFieldInfoPtr__device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "_device");
			VideoKitAudioManager.NativeMethodInfoPtr_get_device_Public_Virtual_get_AudioDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663325);
			VideoKitAudioManager.NativeMethodInfoPtr_set_device_Public_Virtual_set_Void_AudioDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663326);
			VideoKitAudioManager.NativeMethodInfoPtr_get_running_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663327);
			VideoKitAudioManager.NativeMethodInfoPtr_add_OnAudioBuffer_Public_add_Void_Action_1_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663328);
			VideoKitAudioManager.NativeMethodInfoPtr_remove_OnAudioBuffer_Public_rem_Void_Action_1_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663329);
			VideoKitAudioManager.NativeMethodInfoPtr_StartRunning_Public_Virtual_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663330);
			VideoKitAudioManager.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663331);
			VideoKitAudioManager.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663332);
			VideoKitAudioManager.NativeMethodInfoPtr_OnSampleBuffer_Private_Void_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663333);
			VideoKitAudioManager.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663334);
			VideoKitAudioManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, 100663335);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003E10 File Offset: 0x00002010
		public VideoKitAudioManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003E1C File Offset: 0x0000201C
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003E44 File Offset: 0x00002044
		public unsafe bool configureOnAwake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_configureOnAwake);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_configureOnAwake)) = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003E68 File Offset: 0x00002068
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003E90 File Offset: 0x00002090
		public unsafe VideoKitAudioManager.SampleRate sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003EB4 File Offset: 0x000020B4
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003EDC File Offset: 0x000020DC
		public unsafe VideoKitAudioManager.ChannelCount channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003F00 File Offset: 0x00002100
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003F28 File Offset: 0x00002128
		public unsafe bool echoCancellation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_echoCancellation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_echoCancellation)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003F4C File Offset: 0x0000214C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003F80 File Offset: 0x00002180
		public unsafe Action<AudioBuffer> OnAudioBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_OnAudioBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AudioBuffer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr_OnAudioBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003FA8 File Offset: 0x000021A8
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003FDC File Offset: 0x000021DC
		public unsafe AudioDevice _device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr__device);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager.NativeFieldInfoPtr__device), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_configureOnAwake;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_echoCancellation;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_OnAudioBuffer;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeFieldInfoPtr__device;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_get_device_Public_Virtual_get_AudioDevice_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_set_device_Public_Virtual_set_Void_AudioDevice_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_get_running_Public_Virtual_get_Boolean_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_add_OnAudioBuffer_Public_add_Void_Action_1_AudioBuffer_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnAudioBuffer_Public_rem_Void_Action_1_AudioBuffer_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_StartRunning_Public_Virtual_Task_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_OnSampleBuffer_Private_Void_AudioBuffer_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000C RID: 12
		public enum SampleRate
		{
			// Token: 0x0400004B RID: 75
			MatchUnity,
			// Token: 0x0400004C RID: 76
			_8000 = 8000,
			// Token: 0x0400004D RID: 77
			_16000 = 16000,
			// Token: 0x0400004E RID: 78
			_22050 = 22050,
			// Token: 0x0400004F RID: 79
			_24000 = 24000,
			// Token: 0x04000050 RID: 80
			_44100 = 44100,
			// Token: 0x04000051 RID: 81
			_48000 = 48000
		}

		// Token: 0x0200000D RID: 13
		public enum ChannelCount
		{
			// Token: 0x04000053 RID: 83
			MatchUnity,
			// Token: 0x04000054 RID: 84
			Mono,
			// Token: 0x04000055 RID: 85
			Stereo
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("VideoKit.VideoKitAudioManager/<StartRunning>d__14")]
		public sealed class _StartRunning_d__14 : ValueType
		{
			// Token: 0x0600006C RID: 108 RVA: 0x00004004 File Offset: 0x00002204
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109132, XrefRangeEnd = 1109205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager._StartRunning_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006D RID: 109 RVA: 0x0000404C File Offset: 0x0000224C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109205, XrefRangeEnd = 1109209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitAudioManager._StartRunning_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600006E RID: 110 RVA: 0x000040AC File Offset: 0x000022AC
			// Note: this type is marked as 'beforefieldinit'.
			static _StartRunning_d__14()
			{
				Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitAudioManager>.NativeClassPtr, "<StartRunning>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr);
				VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, "<>1__state");
				VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, "<>t__builder");
				VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr_field_Public_VideoKitAudioManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, "<>4__this");
				VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, "<>u__1");
				VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, "<>u__2");
				VideoKitAudioManager._StartRunning_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, 100663336);
				VideoKitAudioManager._StartRunning_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr, 100663337);
			}

			// Token: 0x0600006F RID: 111 RVA: 0x000033EF File Offset: 0x000015EF
			public _StartRunning_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000070 RID: 112 RVA: 0x00004163 File Offset: 0x00002363
			public _StartRunning_d__14()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitAudioManager._StartRunning_d__14>.NativeClassPtr))
			{
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000071 RID: 113 RVA: 0x00004178 File Offset: 0x00002378
			// (set) Token: 0x06000072 RID: 114 RVA: 0x000041A0 File Offset: 0x000023A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000073 RID: 115 RVA: 0x000041C4 File Offset: 0x000023C4
			// (set) Token: 0x06000074 RID: 116 RVA: 0x000041F6 File Offset: 0x000023F6
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000075 RID: 117 RVA: 0x0000422C File Offset: 0x0000242C
			// (set) Token: 0x06000076 RID: 118 RVA: 0x00004260 File Offset: 0x00002460
			public unsafe VideoKitAudioManager field_Public_VideoKitAudioManager_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr_field_Public_VideoKitAudioManager_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitAudioManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr_field_Public_VideoKitAudioManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000077 RID: 119 RVA: 0x00004288 File Offset: 0x00002488
			// (set) Token: 0x06000078 RID: 120 RVA: 0x000042BC File Offset: 0x000024BC
			public unsafe TaskAwaiter<MediaDevice.PermissionStatus> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MediaDevice.PermissionStatus>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000079 RID: 121 RVA: 0x000042E4 File Offset: 0x000024E4
			// (set) Token: 0x0600007A RID: 122 RVA: 0x00004318 File Offset: 0x00002518
			public unsafe TaskAwaiter<Il2CppReferenceArray<AudioDevice>> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<AudioDevice>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitAudioManager._StartRunning_d__14.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitAudioManager_0;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
