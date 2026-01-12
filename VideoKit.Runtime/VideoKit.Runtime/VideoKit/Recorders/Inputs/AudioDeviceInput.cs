using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using VideoKit.Devices;
using VideoKit.Recorders.Clocks;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200006C RID: 108
	public sealed class AudioDeviceInput : Object
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00018D58 File Offset: 0x00016F58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1112514, RefRangeEnd = 1112516, XrefRangeStart = 1112502, XrefRangeEnd = 1112514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioDeviceInput(MediaRecorder recorder, IClock clock, VideoKitAudioManager audioManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioManager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitAudioManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00018DEC File Offset: 0x00016FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112516, XrefRangeEnd = 1112517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioDeviceInput(MediaRecorder recorder, VideoKitAudioManager audioManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioManager);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitAudioManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00018E68 File Offset: 0x00017068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112517, XrefRangeEnd = 1112525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDeviceInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00018EAC File Offset: 0x000170AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112525, XrefRangeEnd = 1112533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAudioBuffer(AudioBuffer audioBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(audioBuffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDeviceInput.NativeMethodInfoPtr_OnAudioBuffer_Private_Void_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00018F0C File Offset: 0x0001710C
		// Note: this type is marked as 'beforefieldinit'.
		static AudioDeviceInput()
		{
			Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "AudioDeviceInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr);
			AudioDeviceInput.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, "recorder");
			AudioDeviceInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, "clock");
			AudioDeviceInput.NativeFieldInfoPtr_audioManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, "audioManager");
			AudioDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitAudioManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, 100663802);
			AudioDeviceInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitAudioManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, 100663803);
			AudioDeviceInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, 100663804);
			AudioDeviceInput.NativeMethodInfoPtr_OnAudioBuffer_Private_Void_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDeviceInput>.NativeClassPtr, 100663805);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000030C0 File Offset: 0x000012C0
		public AudioDeviceInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00018FC8 File Offset: 0x000171C8
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00018FFC File Offset: 0x000171FC
		public unsafe MediaRecorder recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDeviceInput.NativeFieldInfoPtr_recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDeviceInput.NativeFieldInfoPtr_recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00019024 File Offset: 0x00017224
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x00019058 File Offset: 0x00017258
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDeviceInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDeviceInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00019080 File Offset: 0x00017280
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x000190B4 File Offset: 0x000172B4
		public unsafe VideoKitAudioManager audioManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDeviceInput.NativeFieldInfoPtr_audioManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitAudioManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDeviceInput.NativeFieldInfoPtr_audioManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeFieldInfoPtr_audioManager;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_VideoKitAudioManager_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_VideoKitAudioManager_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioBuffer_Private_Void_AudioBuffer_0;
	}
}
