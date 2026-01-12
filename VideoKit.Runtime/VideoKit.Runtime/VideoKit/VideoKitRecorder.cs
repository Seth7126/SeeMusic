using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using VideoKit.Assets;
using VideoKit.Recorders.Clocks;
using VideoKit.Recorders.Inputs;

namespace VideoKit
{
	// Token: 0x0200001B RID: 27
	public sealed class VideoKitRecorder : MonoBehaviour
	{
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00006000 File Offset: 0x00004200
		public unsafe VideoKitRecorder.Status status
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1109821, RefRangeEnd = 1109827, XrefRangeStart = 1109816, XrefRangeEnd = 1109821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_get_status_Public_get_Status_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00006050 File Offset: 0x00004250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1109837, RefRangeEnd = 1109838, XrefRangeStart = 1109827, XrefRangeEnd = 1109837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task StartRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_StartRecording_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000060A8 File Offset: 0x000042A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109838, XrefRangeEnd = 1109858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PauseRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_PauseRecording_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000060EC File Offset: 0x000042EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109858, XrefRangeEnd = 1109864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResumeRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_ResumeRecording_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006130 File Offset: 0x00004330
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1109874, RefRangeEnd = 1109877, XrefRangeStart = 1109864, XrefRangeEnd = 1109874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task StopRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_StopRecording_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00006188 File Offset: 0x00004388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109877, XrefRangeEnd = 1109890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000061CC File Offset: 0x000043CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109890, XrefRangeEnd = 1109896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00006210 File Offset: 0x00004410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109896, XrefRangeEnd = 1109902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00006254 File Offset: 0x00004454
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1109922, RefRangeEnd = 1109923, XrefRangeStart = 1109902, XrefRangeEnd = 1109922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<int, int> CreateVideoFormat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_CreateVideoFormat_Private_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<int, int>(intPtr);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000062A0 File Offset: 0x000044A0
		[CallerCount(0)]
		public unsafe int GetVideoWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_GetVideoWidth_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000062F0 File Offset: 0x000044F0
		[CallerCount(0)]
		public unsafe float GetVideoAspect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_GetVideoAspect_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00006340 File Offset: 0x00004540
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1109944, RefRangeEnd = 1109945, XrefRangeStart = 1109923, XrefRangeEnd = 1109944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTuple<int, int> CreateAudioFormat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_CreateAudioFormat_Private_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTuple<int, int>(intPtr);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000638C File Offset: 0x0000458C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1109961, RefRangeEnd = 1109965, XrefRangeStart = 1109945, XrefRangeEnd = 1109961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RecorderTextureInput CreateTextureInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_CreateTextureInput_Private_RecorderTextureInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RecorderTextureInput>(intPtr3) : null;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000063E4 File Offset: 0x000045E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1109998, RefRangeEnd = 1110000, XrefRangeStart = 1109965, XrefRangeEnd = 1109998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDisposable CreateVideoInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_CreateVideoInput_Private_IDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr3) : null;
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000643C File Offset: 0x0000463C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1110035, RefRangeEnd = 1110037, XrefRangeStart = 1110000, XrefRangeEnd = 1110035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IDisposable CreateAudioInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_CreateAudioInput_Private_IDisposable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr3) : null;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006494 File Offset: 0x00004694
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1110060, RefRangeEnd = 1110061, XrefRangeStart = 1110037, XrefRangeEnd = 1110060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RectInt CreateWatermarkRect(MediaRecorder recorder, VideoKitRecorder.WatermarkMode mode, RectInt customRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref customRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_CreateWatermarkRect_Private_Static_RectInt_MediaRecorder_WatermarkMode_RectInt_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006514 File Offset: 0x00004714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110061, XrefRangeEnd = 1110070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task PrepareEncoder()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr_PrepareEncoder_Private_Static_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000655C File Offset: 0x0000475C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110070, XrefRangeEnd = 1110075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitRecorder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000065A8 File Offset: 0x000047A8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitRecorder()
		{
			Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit", "VideoKitRecorder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr);
			VideoKitRecorder.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "format");
			VideoKitRecorder.NativeFieldInfoPtr_prepareOnAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "prepareOnAwake");
			VideoKitRecorder.NativeFieldInfoPtr_videoMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "videoMode");
			VideoKitRecorder.NativeFieldInfoPtr_resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "resolution");
			VideoKitRecorder.NativeFieldInfoPtr_customResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "customResolution");
			VideoKitRecorder.NativeFieldInfoPtr_cameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "cameras");
			VideoKitRecorder.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "texture");
			VideoKitRecorder.NativeFieldInfoPtr_cameraManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "cameraManager");
			VideoKitRecorder.NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "frameRate");
			VideoKitRecorder.NativeFieldInfoPtr_frameSkip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "frameSkip");
			VideoKitRecorder.NativeFieldInfoPtr_watermarkMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "watermarkMode");
			VideoKitRecorder.NativeFieldInfoPtr_watermark = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "watermark");
			VideoKitRecorder.NativeFieldInfoPtr_watermarkRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "watermarkRect");
			VideoKitRecorder.NativeFieldInfoPtr_audioMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "audioMode");
			VideoKitRecorder.NativeFieldInfoPtr_audioManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "audioManager");
			VideoKitRecorder.NativeFieldInfoPtr_configureAudioManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "configureAudioManager");
			VideoKitRecorder.NativeFieldInfoPtr_audioDeviceGain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "audioDeviceGain");
			VideoKitRecorder.NativeFieldInfoPtr_recordingAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "recordingAction");
			VideoKitRecorder.NativeFieldInfoPtr_OnRecordingCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "OnRecordingCompleted");
			VideoKitRecorder.NativeFieldInfoPtr_mediaPathPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "mediaPathPrefix");
			VideoKitRecorder.NativeFieldInfoPtr_videoBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "videoBitRate");
			VideoKitRecorder.NativeFieldInfoPtr_keyframeInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "keyframeInterval");
			VideoKitRecorder.NativeFieldInfoPtr_audioBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "audioBitRate");
			VideoKitRecorder.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "recorder");
			VideoKitRecorder.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "clock");
			VideoKitRecorder.NativeFieldInfoPtr_videoInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "videoInput");
			VideoKitRecorder.NativeFieldInfoPtr_audioInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "audioInput");
			VideoKitRecorder.NativeMethodInfoPtr_get_status_Public_get_Status_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663376);
			VideoKitRecorder.NativeMethodInfoPtr_StartRecording_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663377);
			VideoKitRecorder.NativeMethodInfoPtr_PauseRecording_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663378);
			VideoKitRecorder.NativeMethodInfoPtr_ResumeRecording_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663379);
			VideoKitRecorder.NativeMethodInfoPtr_StopRecording_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663380);
			VideoKitRecorder.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663381);
			VideoKitRecorder.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663382);
			VideoKitRecorder.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663383);
			VideoKitRecorder.NativeMethodInfoPtr_CreateVideoFormat_Private_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663384);
			VideoKitRecorder.NativeMethodInfoPtr_GetVideoWidth_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663385);
			VideoKitRecorder.NativeMethodInfoPtr_GetVideoAspect_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663386);
			VideoKitRecorder.NativeMethodInfoPtr_CreateAudioFormat_Private_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663387);
			VideoKitRecorder.NativeMethodInfoPtr_CreateTextureInput_Private_RecorderTextureInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663388);
			VideoKitRecorder.NativeMethodInfoPtr_CreateVideoInput_Private_IDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663389);
			VideoKitRecorder.NativeMethodInfoPtr_CreateAudioInput_Private_IDisposable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663390);
			VideoKitRecorder.NativeMethodInfoPtr_CreateWatermarkRect_Private_Static_RectInt_MediaRecorder_WatermarkMode_RectInt_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663391);
			VideoKitRecorder.NativeMethodInfoPtr_PrepareEncoder_Private_Static_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663392);
			VideoKitRecorder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, 100663393);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00005DA7 File Offset: 0x00003FA7
		public VideoKitRecorder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000695C File Offset: 0x00004B5C
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00006984 File Offset: 0x00004B84
		public unsafe MediaFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000069A8 File Offset: 0x00004BA8
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000069D0 File Offset: 0x00004BD0
		public unsafe bool prepareOnAwake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_prepareOnAwake);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_prepareOnAwake)) = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000069F4 File Offset: 0x00004BF4
		// (set) Token: 0x06000100 RID: 256 RVA: 0x00006A1C File Offset: 0x00004C1C
		public unsafe VideoKitRecorder.VideoMode videoMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_videoMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_videoMode)) = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00006A40 File Offset: 0x00004C40
		// (set) Token: 0x06000102 RID: 258 RVA: 0x00006A68 File Offset: 0x00004C68
		public unsafe VideoKitRecorder.Resolution resolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_resolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_resolution)) = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006A8C File Offset: 0x00004C8C
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public unsafe Vector2Int customResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_customResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_customResolution)) = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006AD8 File Offset: 0x00004CD8
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00006B0C File Offset: 0x00004D0C
		public unsafe Il2CppReferenceArray<Camera> cameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_cameras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_cameras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00006B34 File Offset: 0x00004D34
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00006B68 File Offset: 0x00004D68
		public unsafe Texture texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00006B90 File Offset: 0x00004D90
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00006BC4 File Offset: 0x00004DC4
		public unsafe VideoKitCameraManager cameraManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_cameraManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_cameraManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006BEC File Offset: 0x00004DEC
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00006C14 File Offset: 0x00004E14
		public unsafe float frameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_frameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_frameRate)) = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00006C38 File Offset: 0x00004E38
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00006C60 File Offset: 0x00004E60
		public unsafe int frameSkip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_frameSkip);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_frameSkip)) = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00006C84 File Offset: 0x00004E84
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00006CAC File Offset: 0x00004EAC
		public unsafe VideoKitRecorder.WatermarkMode watermarkMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_watermarkMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_watermarkMode)) = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006CD0 File Offset: 0x00004ED0
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00006D04 File Offset: 0x00004F04
		public unsafe Texture watermark
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_watermark);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_watermark), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006D2C File Offset: 0x00004F2C
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00006D54 File Offset: 0x00004F54
		public unsafe RectInt watermarkRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_watermarkRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_watermarkRect)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00006D78 File Offset: 0x00004F78
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00006DA0 File Offset: 0x00004FA0
		public unsafe VideoKitRecorder.AudioMode audioMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioMode)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00006DC4 File Offset: 0x00004FC4
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00006DF8 File Offset: 0x00004FF8
		public unsafe VideoKitAudioManager audioManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitAudioManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00006E20 File Offset: 0x00005020
		// (set) Token: 0x0600011A RID: 282 RVA: 0x00006E48 File Offset: 0x00005048
		public unsafe bool configureAudioManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_configureAudioManager);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_configureAudioManager)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00006E6C File Offset: 0x0000506C
		// (set) Token: 0x0600011C RID: 284 RVA: 0x00006E94 File Offset: 0x00005094
		public unsafe float audioDeviceGain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioDeviceGain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioDeviceGain)) = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00006EB8 File Offset: 0x000050B8
		// (set) Token: 0x0600011E RID: 286 RVA: 0x00006EE0 File Offset: 0x000050E0
		public unsafe VideoKitRecorder.RecordingAction recordingAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_recordingAction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_recordingAction)) = value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006F04 File Offset: 0x00005104
		// (set) Token: 0x06000120 RID: 288 RVA: 0x00006F38 File Offset: 0x00005138
		public unsafe UnityEvent<MediaAsset> OnRecordingCompleted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_OnRecordingCompleted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent<MediaAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_OnRecordingCompleted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00006F60 File Offset: 0x00005160
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00006F89 File Offset: 0x00005189
		public unsafe string mediaPathPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_mediaPathPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_mediaPathPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00006FB0 File Offset: 0x000051B0
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00006FD8 File Offset: 0x000051D8
		public unsafe int videoBitRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_videoBitRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_videoBitRate)) = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00006FFC File Offset: 0x000051FC
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00007024 File Offset: 0x00005224
		public unsafe int keyframeInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_keyframeInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_keyframeInterval)) = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00007048 File Offset: 0x00005248
		// (set) Token: 0x06000128 RID: 296 RVA: 0x00007070 File Offset: 0x00005270
		public unsafe int audioBitRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioBitRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioBitRate)) = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00007094 File Offset: 0x00005294
		// (set) Token: 0x0600012A RID: 298 RVA: 0x000070C8 File Offset: 0x000052C8
		public unsafe MediaRecorder recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600012B RID: 299 RVA: 0x000070F0 File Offset: 0x000052F0
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00007124 File Offset: 0x00005324
		public unsafe RealtimeClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RealtimeClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000714C File Offset: 0x0000534C
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00007180 File Offset: 0x00005380
		public unsafe IDisposable videoInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_videoInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_videoInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000071A8 File Offset: 0x000053A8
		// (set) Token: 0x06000130 RID: 304 RVA: 0x000071DC File Offset: 0x000053DC
		public unsafe IDisposable audioInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder.NativeFieldInfoPtr_audioInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_prepareOnAwake;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr_videoMode;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr_resolution;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr_customResolution;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr_cameras;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr_cameraManager;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr_frameRate;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr_frameSkip;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_watermarkMode;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_watermark;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_watermarkRect;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_audioMode;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_audioManager;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr_configureAudioManager;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr_audioDeviceGain;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_recordingAction;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_OnRecordingCompleted;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr_mediaPathPrefix;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_videoBitRate;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_keyframeInterval;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_audioBitRate;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr_videoInput;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr_audioInput;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_get_status_Public_get_Status_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Public_Task_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_PauseRecording_Public_Void_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_ResumeRecording_Public_Void_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Public_Task_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_CreateVideoFormat_Private_ValueTuple_2_Int32_Int32_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoWidth_Private_Int32_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoAspect_Private_Single_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_CreateAudioFormat_Private_ValueTuple_2_Int32_Int32_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_CreateTextureInput_Private_RecorderTextureInput_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_CreateVideoInput_Private_IDisposable_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_CreateAudioInput_Private_IDisposable_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_CreateWatermarkRect_Private_Static_RectInt_MediaRecorder_WatermarkMode_RectInt_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_PrepareEncoder_Private_Static_Task_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200001C RID: 28
		public enum VideoMode
		{
			// Token: 0x040000E9 RID: 233
			None,
			// Token: 0x040000EA RID: 234
			Camera,
			// Token: 0x040000EB RID: 235
			Screen,
			// Token: 0x040000EC RID: 236
			Texture,
			// Token: 0x040000ED RID: 237
			CameraDevice
		}

		// Token: 0x0200001D RID: 29
		[Flags]
		public enum AudioMode
		{
			// Token: 0x040000EF RID: 239
			None = 0,
			// Token: 0x040000F0 RID: 240
			AudioListener = 1,
			// Token: 0x040000F1 RID: 241
			AudioDevice = 2
		}

		// Token: 0x0200001E RID: 30
		public enum Resolution
		{
			// Token: 0x040000F3 RID: 243
			_240xAuto = 11,
			// Token: 0x040000F4 RID: 244
			_320xAuto = 5,
			// Token: 0x040000F5 RID: 245
			_480xAuto,
			// Token: 0x040000F6 RID: 246
			_640xAuto = 0,
			// Token: 0x040000F7 RID: 247
			_720xAuto = 7,
			// Token: 0x040000F8 RID: 248
			_1080xAuto = 12,
			// Token: 0x040000F9 RID: 249
			_1280xAuto = 1,
			// Token: 0x040000FA RID: 250
			_1920xAuto,
			// Token: 0x040000FB RID: 251
			_2560xAuto,
			// Token: 0x040000FC RID: 252
			_3840xAuto,
			// Token: 0x040000FD RID: 253
			Screen = 9,
			// Token: 0x040000FE RID: 254
			HalfScreen,
			// Token: 0x040000FF RID: 255
			Custom = 8
		}

		// Token: 0x0200001F RID: 31
		public enum Status
		{
			// Token: 0x04000101 RID: 257
			Idle,
			// Token: 0x04000102 RID: 258
			Recording,
			// Token: 0x04000103 RID: 259
			Paused
		}

		// Token: 0x02000020 RID: 32
		public enum WatermarkMode
		{
			// Token: 0x04000105 RID: 261
			None,
			// Token: 0x04000106 RID: 262
			BottomLeft,
			// Token: 0x04000107 RID: 263
			BottomRight,
			// Token: 0x04000108 RID: 264
			UpperLeft,
			// Token: 0x04000109 RID: 265
			UpperRight,
			// Token: 0x0400010A RID: 266
			Custom
		}

		// Token: 0x02000021 RID: 33
		[Flags]
		public enum RecordingAction
		{
			// Token: 0x0400010C RID: 268
			None = 0,
			// Token: 0x0400010D RID: 269
			CameraRoll = 2,
			// Token: 0x0400010E RID: 270
			Share = 4,
			// Token: 0x0400010F RID: 271
			Playback = 8,
			// Token: 0x04000110 RID: 272
			Delete = 16,
			// Token: 0x04000111 RID: 273
			Custom = 32
		}

		// Token: 0x02000022 RID: 34
		[ObfuscatedName("VideoKit.VideoKitRecorder/<StartRecording>d__31")]
		public sealed class _StartRecording_d__31 : ValueType
		{
			// Token: 0x06000131 RID: 305 RVA: 0x00007204 File Offset: 0x00005404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109525, XrefRangeEnd = 1109591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._StartRecording_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000132 RID: 306 RVA: 0x0000724C File Offset: 0x0000544C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109591, XrefRangeEnd = 1109595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._StartRecording_d__31.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000133 RID: 307 RVA: 0x000072AC File Offset: 0x000054AC
			// Note: this type is marked as 'beforefieldinit'.
			static _StartRecording_d__31()
			{
				Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "<StartRecording>d__31");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr);
				VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, "<>1__state");
				VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, "<>t__builder");
				VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, "<>4__this");
				VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, "<>u__1");
				VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, "<>u__2");
				VideoKitRecorder._StartRecording_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, 100663394);
				VideoKitRecorder._StartRecording_d__31.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr, 100663395);
			}

			// Token: 0x06000134 RID: 308 RVA: 0x000033EF File Offset: 0x000015EF
			public _StartRecording_d__31(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000135 RID: 309 RVA: 0x00007363 File Offset: 0x00005563
			public _StartRecording_d__31()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder._StartRecording_d__31>.NativeClassPtr))
			{
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000136 RID: 310 RVA: 0x00007378 File Offset: 0x00005578
			// (set) Token: 0x06000137 RID: 311 RVA: 0x000073A0 File Offset: 0x000055A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000066 RID: 102
			// (get) Token: 0x06000138 RID: 312 RVA: 0x000073C4 File Offset: 0x000055C4
			// (set) Token: 0x06000139 RID: 313 RVA: 0x000073F6 File Offset: 0x000055F6
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000067 RID: 103
			// (get) Token: 0x0600013A RID: 314 RVA: 0x0000742C File Offset: 0x0000562C
			// (set) Token: 0x0600013B RID: 315 RVA: 0x00007460 File Offset: 0x00005660
			public unsafe VideoKitRecorder field_Public_VideoKitRecorder_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecorder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000068 RID: 104
			// (get) Token: 0x0600013C RID: 316 RVA: 0x00007488 File Offset: 0x00005688
			// (set) Token: 0x0600013D RID: 317 RVA: 0x000074BA File Offset: 0x000056BA
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000069 RID: 105
			// (get) Token: 0x0600013E RID: 318 RVA: 0x000074F0 File Offset: 0x000056F0
			// (set) Token: 0x0600013F RID: 319 RVA: 0x00007524 File Offset: 0x00005724
			public unsafe TaskAwaiter<MediaRecorder> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MediaRecorder>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StartRecording_d__31.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000112 RID: 274
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000113 RID: 275
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000114 RID: 276
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecorder_0;

			// Token: 0x04000115 RID: 277
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000116 RID: 278
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000118 RID: 280
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000023 RID: 35
		[ObfuscatedName("VideoKit.VideoKitRecorder/<ResumeRecording>d__33")]
		public sealed class _ResumeRecording_d__33 : ValueType
		{
			// Token: 0x06000140 RID: 320 RVA: 0x0000754C File Offset: 0x0000574C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109595, XrefRangeEnd = 1109630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._ResumeRecording_d__33.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00007594 File Offset: 0x00005794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._ResumeRecording_d__33.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000142 RID: 322 RVA: 0x000075F4 File Offset: 0x000057F4
			// Note: this type is marked as 'beforefieldinit'.
			static _ResumeRecording_d__33()
			{
				Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "<ResumeRecording>d__33");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr);
				VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr, "<>1__state");
				VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr, "<>t__builder");
				VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr, "<>4__this");
				VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr, "<>u__1");
				VideoKitRecorder._ResumeRecording_d__33.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr, 100663396);
				VideoKitRecorder._ResumeRecording_d__33.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr, 100663397);
			}

			// Token: 0x06000143 RID: 323 RVA: 0x000033EF File Offset: 0x000015EF
			public _ResumeRecording_d__33(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000144 RID: 324 RVA: 0x00007697 File Offset: 0x00005897
			public _ResumeRecording_d__33()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder._ResumeRecording_d__33>.NativeClassPtr))
			{
			}

			// Token: 0x1700006A RID: 106
			// (get) Token: 0x06000145 RID: 325 RVA: 0x000076AC File Offset: 0x000058AC
			// (set) Token: 0x06000146 RID: 326 RVA: 0x000076D4 File Offset: 0x000058D4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700006B RID: 107
			// (get) Token: 0x06000147 RID: 327 RVA: 0x000076F8 File Offset: 0x000058F8
			// (set) Token: 0x06000148 RID: 328 RVA: 0x0000772A File Offset: 0x0000592A
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700006C RID: 108
			// (get) Token: 0x06000149 RID: 329 RVA: 0x00007760 File Offset: 0x00005960
			// (set) Token: 0x0600014A RID: 330 RVA: 0x00007794 File Offset: 0x00005994
			public unsafe VideoKitRecorder field_Public_VideoKitRecorder_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecorder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700006D RID: 109
			// (get) Token: 0x0600014B RID: 331 RVA: 0x000077BC File Offset: 0x000059BC
			// (set) Token: 0x0600014C RID: 332 RVA: 0x000077EE File Offset: 0x000059EE
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._ResumeRecording_d__33.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000119 RID: 281
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400011A RID: 282
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400011B RID: 283
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecorder_0;

			// Token: 0x0400011C RID: 284
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400011D RID: 285
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400011E RID: 286
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000024 RID: 36
		[ObfuscatedName("VideoKit.VideoKitRecorder/<StopRecording>d__34")]
		public sealed class _StopRecording_d__34 : ValueType
		{
			// Token: 0x0600014D RID: 333 RVA: 0x00007824 File Offset: 0x00005A24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109630, XrefRangeEnd = 1109725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._StopRecording_d__34.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014E RID: 334 RVA: 0x0000786C File Offset: 0x00005A6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109725, XrefRangeEnd = 1109729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._StopRecording_d__34.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600014F RID: 335 RVA: 0x000078CC File Offset: 0x00005ACC
			// Note: this type is marked as 'beforefieldinit'.
			static _StopRecording_d__34()
			{
				Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "<StopRecording>d__34");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr);
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<>1__state");
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<>t__builder");
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<>4__this");
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr__mediaAsset_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<mediaAsset>5__2");
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<>u__1");
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<>u__2");
				VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, "<>u__3");
				VideoKitRecorder._StopRecording_d__34.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, 100663398);
				VideoKitRecorder._StopRecording_d__34.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr, 100663399);
			}

			// Token: 0x06000150 RID: 336 RVA: 0x000033EF File Offset: 0x000015EF
			public _StopRecording_d__34(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000151 RID: 337 RVA: 0x000079AB File Offset: 0x00005BAB
			public _StopRecording_d__34()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder._StopRecording_d__34>.NativeClassPtr))
			{
			}

			// Token: 0x1700006E RID: 110
			// (get) Token: 0x06000152 RID: 338 RVA: 0x000079C0 File Offset: 0x00005BC0
			// (set) Token: 0x06000153 RID: 339 RVA: 0x000079E8 File Offset: 0x00005BE8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700006F RID: 111
			// (get) Token: 0x06000154 RID: 340 RVA: 0x00007A0C File Offset: 0x00005C0C
			// (set) Token: 0x06000155 RID: 341 RVA: 0x00007A3E File Offset: 0x00005C3E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000070 RID: 112
			// (get) Token: 0x06000156 RID: 342 RVA: 0x00007A74 File Offset: 0x00005C74
			// (set) Token: 0x06000157 RID: 343 RVA: 0x00007AA8 File Offset: 0x00005CA8
			public unsafe VideoKitRecorder field_Public_VideoKitRecorder_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecorder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000071 RID: 113
			// (get) Token: 0x06000158 RID: 344 RVA: 0x00007AD0 File Offset: 0x00005CD0
			// (set) Token: 0x06000159 RID: 345 RVA: 0x00007B04 File Offset: 0x00005D04
			public unsafe MediaAsset _mediaAsset_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr__mediaAsset_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaAsset>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr__mediaAsset_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000072 RID: 114
			// (get) Token: 0x0600015A RID: 346 RVA: 0x00007B2C File Offset: 0x00005D2C
			// (set) Token: 0x0600015B RID: 347 RVA: 0x00007B60 File Offset: 0x00005D60
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x0600015C RID: 348 RVA: 0x00007B88 File Offset: 0x00005D88
			// (set) Token: 0x0600015D RID: 349 RVA: 0x00007BBC File Offset: 0x00005DBC
			public unsafe TaskAwaiter<MediaAsset> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MediaAsset>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x0600015E RID: 350 RVA: 0x00007BE4 File Offset: 0x00005DE4
			// (set) Token: 0x0600015F RID: 351 RVA: 0x00007C18 File Offset: 0x00005E18
			public unsafe TaskAwaiter<bool> __u__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._StopRecording_d__34.NativeFieldInfoPtr___u__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400011F RID: 287
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000120 RID: 288
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000121 RID: 289
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecorder_0;

			// Token: 0x04000122 RID: 290
			private static readonly IntPtr NativeFieldInfoPtr__mediaAsset_5__2;

			// Token: 0x04000123 RID: 291
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000124 RID: 292
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000125 RID: 293
			private static readonly IntPtr NativeFieldInfoPtr___u__3;

			// Token: 0x04000126 RID: 294
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000127 RID: 295
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000025 RID: 37
		[ObfuscatedName("VideoKit.VideoKitRecorder/<Awake>d__40")]
		public sealed class _Awake_d__40 : ValueType
		{
			// Token: 0x06000160 RID: 352 RVA: 0x00007C40 File Offset: 0x00005E40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109729, XrefRangeEnd = 1109744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._Awake_d__40.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000161 RID: 353 RVA: 0x00007C88 File Offset: 0x00005E88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._Awake_d__40.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000162 RID: 354 RVA: 0x00007CE8 File Offset: 0x00005EE8
			// Note: this type is marked as 'beforefieldinit'.
			static _Awake_d__40()
			{
				Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "<Awake>d__40");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr);
				VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr, "<>1__state");
				VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr, "<>t__builder");
				VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr, "<>4__this");
				VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr, "<>u__1");
				VideoKitRecorder._Awake_d__40.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr, 100663400);
				VideoKitRecorder._Awake_d__40.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr, 100663401);
			}

			// Token: 0x06000163 RID: 355 RVA: 0x000033EF File Offset: 0x000015EF
			public _Awake_d__40(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000164 RID: 356 RVA: 0x00007D8B File Offset: 0x00005F8B
			public _Awake_d__40()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder._Awake_d__40>.NativeClassPtr))
			{
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000165 RID: 357 RVA: 0x00007DA0 File Offset: 0x00005FA0
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00007DC8 File Offset: 0x00005FC8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000167 RID: 359 RVA: 0x00007DEC File Offset: 0x00005FEC
			// (set) Token: 0x06000168 RID: 360 RVA: 0x00007E1E File Offset: 0x0000601E
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000169 RID: 361 RVA: 0x00007E54 File Offset: 0x00006054
			// (set) Token: 0x0600016A RID: 362 RVA: 0x00007E88 File Offset: 0x00006088
			public unsafe VideoKitRecorder field_Public_VideoKitRecorder_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecorder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600016B RID: 363 RVA: 0x00007EB0 File Offset: 0x000060B0
			// (set) Token: 0x0600016C RID: 364 RVA: 0x00007EE2 File Offset: 0x000060E2
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._Awake_d__40.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000128 RID: 296
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000129 RID: 297
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400012A RID: 298
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecorder_0;

			// Token: 0x0400012B RID: 299
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400012C RID: 300
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400012D RID: 301
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000026 RID: 38
		[ObfuscatedName("VideoKit.VideoKitRecorder/<OnDestroy>d__41")]
		public sealed class _OnDestroy_d__41 : ValueType
		{
			// Token: 0x0600016D RID: 365 RVA: 0x00007F18 File Offset: 0x00006118
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109744, XrefRangeEnd = 1109752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._OnDestroy_d__41.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600016E RID: 366 RVA: 0x00007F60 File Offset: 0x00006160
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._OnDestroy_d__41.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600016F RID: 367 RVA: 0x00007FC0 File Offset: 0x000061C0
			// Note: this type is marked as 'beforefieldinit'.
			static _OnDestroy_d__41()
			{
				Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "<OnDestroy>d__41");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr);
				VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr, "<>1__state");
				VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr, "<>t__builder");
				VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr, "<>4__this");
				VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr, "<>u__1");
				VideoKitRecorder._OnDestroy_d__41.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr, 100663402);
				VideoKitRecorder._OnDestroy_d__41.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr, 100663403);
			}

			// Token: 0x06000170 RID: 368 RVA: 0x000033EF File Offset: 0x000015EF
			public _OnDestroy_d__41(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000171 RID: 369 RVA: 0x00008063 File Offset: 0x00006263
			public _OnDestroy_d__41()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder._OnDestroy_d__41>.NativeClassPtr))
			{
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x06000172 RID: 370 RVA: 0x00008078 File Offset: 0x00006278
			// (set) Token: 0x06000173 RID: 371 RVA: 0x000080A0 File Offset: 0x000062A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x06000174 RID: 372 RVA: 0x000080C4 File Offset: 0x000062C4
			// (set) Token: 0x06000175 RID: 373 RVA: 0x000080F6 File Offset: 0x000062F6
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000176 RID: 374 RVA: 0x0000812C File Offset: 0x0000632C
			// (set) Token: 0x06000177 RID: 375 RVA: 0x00008160 File Offset: 0x00006360
			public unsafe VideoKitRecorder field_Public_VideoKitRecorder_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecorder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr_field_Public_VideoKitRecorder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000178 RID: 376 RVA: 0x00008188 File Offset: 0x00006388
			// (set) Token: 0x06000179 RID: 377 RVA: 0x000081BA File Offset: 0x000063BA
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._OnDestroy_d__41.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400012E RID: 302
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400012F RID: 303
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000130 RID: 304
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecorder_0;

			// Token: 0x04000131 RID: 305
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000132 RID: 306
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000133 RID: 307
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000027 RID: 39
		[ObfuscatedName("VideoKit.VideoKitRecorder/<PrepareEncoder>d__50")]
		public sealed class _PrepareEncoder_d__50 : ValueType
		{
			// Token: 0x0600017A RID: 378 RVA: 0x000081F0 File Offset: 0x000063F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109752, XrefRangeEnd = 1109812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._PrepareEncoder_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00008238 File Offset: 0x00006438
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109812, XrefRangeEnd = 1109816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecorder._PrepareEncoder_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600017C RID: 380 RVA: 0x00008298 File Offset: 0x00006498
			// Note: this type is marked as 'beforefieldinit'.
			static _PrepareEncoder_d__50()
			{
				Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecorder>.NativeClassPtr, "<PrepareEncoder>d__50");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr);
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<>1__state");
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<>t__builder");
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__width_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<width>5__2");
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__height_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<height>5__3");
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__clock_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<clock>5__4");
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<>u__1");
				VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, "<>u__2");
				VideoKitRecorder._PrepareEncoder_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, 100663404);
				VideoKitRecorder._PrepareEncoder_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr, 100663405);
			}

			// Token: 0x0600017D RID: 381 RVA: 0x000033EF File Offset: 0x000015EF
			public _PrepareEncoder_d__50(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600017E RID: 382 RVA: 0x00008377 File Offset: 0x00006577
			public _PrepareEncoder_d__50()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecorder._PrepareEncoder_d__50>.NativeClassPtr))
			{
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x0600017F RID: 383 RVA: 0x0000838C File Offset: 0x0000658C
			// (set) Token: 0x06000180 RID: 384 RVA: 0x000083B4 File Offset: 0x000065B4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x06000181 RID: 385 RVA: 0x000083D8 File Offset: 0x000065D8
			// (set) Token: 0x06000182 RID: 386 RVA: 0x0000840A File Offset: 0x0000660A
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x06000183 RID: 387 RVA: 0x00008440 File Offset: 0x00006640
			// (set) Token: 0x06000184 RID: 388 RVA: 0x00008468 File Offset: 0x00006668
			public unsafe int _width_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__width_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__width_5__2)) = value;
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000185 RID: 389 RVA: 0x0000848C File Offset: 0x0000668C
			// (set) Token: 0x06000186 RID: 390 RVA: 0x000084B4 File Offset: 0x000066B4
			public unsafe int _height_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__height_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__height_5__3)) = value;
				}
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000187 RID: 391 RVA: 0x000084D8 File Offset: 0x000066D8
			// (set) Token: 0x06000188 RID: 392 RVA: 0x0000850C File Offset: 0x0000670C
			public unsafe FixedIntervalClock _clock_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__clock_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FixedIntervalClock>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr__clock_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x06000189 RID: 393 RVA: 0x00008534 File Offset: 0x00006734
			// (set) Token: 0x0600018A RID: 394 RVA: 0x00008568 File Offset: 0x00006768
			public unsafe TaskAwaiter<MediaRecorder> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<MediaRecorder>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x0600018B RID: 395 RVA: 0x00008590 File Offset: 0x00006790
			// (set) Token: 0x0600018C RID: 396 RVA: 0x000085C4 File Offset: 0x000067C4
			public unsafe TaskAwaiter<string> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecorder._PrepareEncoder_d__50.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000134 RID: 308
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr__width_5__2;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeFieldInfoPtr__height_5__3;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeFieldInfoPtr__clock_5__4;

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
