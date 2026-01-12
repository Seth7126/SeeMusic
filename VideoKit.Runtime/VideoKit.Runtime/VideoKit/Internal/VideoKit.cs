using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;
using VideoKit.Devices;

namespace VideoKit.Internal
{
	// Token: 0x02000032 RID: 50
	public static class VideoKit : Object
	{
		// Token: 0x06000228 RID: 552 RVA: 0x0000B058 File Offset: 0x00009258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110438, XrefRangeEnd = 1110442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status BundleIdentifier(StringBuilder dest)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dest);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_BundleIdentifier_Public_Static_Status_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000B0B0 File Offset: 0x000092B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110442, XrefRangeEnd = 1110444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status SessionStatus()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SessionStatus_Public_Static_Status_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000B0F4 File Offset: 0x000092F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1110447, RefRangeEnd = 1110449, XrefRangeStart = 1110444, XrefRangeEnd = 1110447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status SetSessionToken(string token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetSessionToken_Public_Static_Status_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000B14C File Offset: 0x0000934C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1110453, RefRangeEnd = 1110454, XrefRangeStart = 1110449, XrefRangeEnd = 1110453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status LoadAsset(string path, VideoKit.AssetLoadHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_LoadAsset_Public_Static_Status_String_AssetLoadHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000B1D0 File Offset: 0x000093D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1110456, RefRangeEnd = 1110457, XrefRangeStart = 1110454, XrefRangeEnd = 1110456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status LoadAssetFromCameraRoll(VideoKit.AssetType type, VideoKit.AssetLoadHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_LoadAssetFromCameraRoll_Public_Static_Status_AssetType_AssetLoadHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000B250 File Offset: 0x00009450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1110463, RefRangeEnd = 1110464, XrefRangeStart = 1110457, XrefRangeEnd = 1110463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status ShareAsset(string path, string message, VideoKit.AssetShareHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ShareAsset_Public_Static_Status_String_String_AssetShareHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000B2EC File Offset: 0x000094EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1110470, RefRangeEnd = 1110471, XrefRangeStart = 1110464, XrefRangeEnd = 1110470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status SaveAssetToCameraRoll(string path, string album, VideoKit.AssetShareHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SaveAssetToCameraRoll_Public_Static_Status_String_String_AssetShareHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000B388 File Offset: 0x00009588
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1110473, RefRangeEnd = 1110477, XrefRangeStart = 1110471, XrefRangeEnd = 1110473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status GetHighResolutionTimestamp(out long timestamp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timestamp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_GetHighResolutionTimestamp_Public_Static_Status_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000B3DC File Offset: 0x000095DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110477, XrefRangeEnd = 1110479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status FrameSize(this IntPtr recorder, out int width, out int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recorder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_FrameSize_Public_Static_Status_IntPtr_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000B458 File Offset: 0x00009658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110479, XrefRangeEnd = 1110481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CommitFrame(this IntPtr recorder, void* pixelBuffer, long timestamp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recorder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CommitFrame_Public_Static_Status_IntPtr_ptr_Void_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000B4D8 File Offset: 0x000096D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110481, XrefRangeEnd = 1110483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CommitSamples(this IntPtr recorder, float* sampleBuffer, int sampleCount, long timestamp)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recorder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CommitSamples_Public_Static_Status_IntPtr_ptr_Single_Int32_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000B56C File Offset: 0x0000976C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110483, XrefRangeEnd = 1110485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status FinishWriting(this IntPtr recorder, VideoKit.RecordingHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recorder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_FinishWriting_Public_Static_Status_IntPtr_RecordingHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000B5EC File Offset: 0x000097EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110485, XrefRangeEnd = 1110488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CreateMP4Recorder(string path, int width, int height, float frameRate, int sampleRate, int channelCount, int videoBitrate, int keyframeInterval, int audioBitRate, out IntPtr recorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitrate;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &recorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CreateMP4Recorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000B6F4 File Offset: 0x000098F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110488, XrefRangeEnd = 1110491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CreateHEVCRecorder(string path, int width, int height, float frameRate, int sampleRate, int channelCount, int videoBitRate, int keyframeInterval, int audioBitRate, out IntPtr recorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitRate;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &recorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CreateHEVCRecorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000B7FC File Offset: 0x000099FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110491, XrefRangeEnd = 1110494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CreateGIFRecorder(string path, int width, int height, float delay, out IntPtr recorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delay;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &recorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CreateGIFRecorder_Public_Static_Status_String_Int32_Int32_Single_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000B8A4 File Offset: 0x00009AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110494, XrefRangeEnd = 1110497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CreateWAVRecorder(string path, int sampleRate, int channelCount, out IntPtr recorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &recorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CreateWAVRecorder_Public_Static_Status_String_Int32_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000B938 File Offset: 0x00009B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110497, XrefRangeEnd = 1110500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CreateWEBMRecorder(string path, int width, int height, float frameRate, int sampleRate, int channelCount, int videoBitRate, int keyframeInterval, int audioBitRate, out IntPtr recorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitRate;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &recorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CreateWEBMRecorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000BA40 File Offset: 0x00009C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110500, XrefRangeEnd = 1110503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CreateJPEGRecorder(string path, int width, int height, float quality, out IntPtr recorder)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quality;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &recorder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CreateJPEGRecorder_Public_Static_Status_String_Int32_Int32_Single_byref_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000BAE8 File Offset: 0x00009CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110503, XrefRangeEnd = 1110505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status ReleaseDevice(this IntPtr device)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ReleaseDevice_Public_Static_Status_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000BB3C File Offset: 0x00009D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110505, XrefRangeEnd = 1110509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status UniqueID(this IntPtr device, StringBuilder dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_UniqueID_Public_Static_Status_IntPtr_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110509, XrefRangeEnd = 1110513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status Name(this IntPtr device, StringBuilder dest)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dest);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_Name_Public_Static_Status_IntPtr_StringBuilder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000BC14 File Offset: 0x00009E14
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 1110515, RefRangeEnd = 1110533, XrefRangeStart = 1110513, XrefRangeEnd = 1110515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.DeviceFlags Flags(this IntPtr device)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_Flags_Public_Static_DeviceFlags_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000BC68 File Offset: 0x00009E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110533, XrefRangeEnd = 1110535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Running(this IntPtr device)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_Running_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000BCBC File Offset: 0x00009EBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1110537, RefRangeEnd = 1110539, XrefRangeStart = 1110535, XrefRangeEnd = 1110537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status StartRunning(this IntPtr device, VideoKit.SampleBufferHandler callback, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_StartRunning_Public_Static_Status_IntPtr_SampleBufferHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000BD3C File Offset: 0x00009F3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1110541, RefRangeEnd = 1110543, XrefRangeStart = 1110539, XrefRangeEnd = 1110541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status StopRunning(this IntPtr device)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_StopRunning_Public_Static_Status_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000BD90 File Offset: 0x00009F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110543, XrefRangeEnd = 1110545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status SetDisconnectHandler(this IntPtr device, VideoKit.DeviceDisconnectHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetDisconnectHandler_Public_Static_Status_IntPtr_DeviceDisconnectHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000BE10 File Offset: 0x0000A010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110545, XrefRangeEnd = 1110547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status CheckPermissions(VideoKit.PermissionType type, bool request, VideoKit.PermissionResultHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref request;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CheckPermissions_Public_Static_Status_PermissionType_Boolean_PermissionResultHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110547, XrefRangeEnd = 1110549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status DiscoverMicrophones(VideoKit.DeviceDiscoveryHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_DiscoverMicrophones_Public_Static_Status_DeviceDiscoveryHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000BF10 File Offset: 0x0000A110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110549, XrefRangeEnd = 1110551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool EchoCancellation(this IntPtr microphone)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microphone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_EchoCancellation_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000BF64 File Offset: 0x0000A164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110551, XrefRangeEnd = 1110553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetEchoCancellation(this IntPtr microphone, bool mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microphone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetEchoCancellation_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000BFBC File Offset: 0x0000A1BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110553, XrefRangeEnd = 1110555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SampleRate(this IntPtr microphone)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microphone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SampleRate_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000C010 File Offset: 0x0000A210
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110555, XrefRangeEnd = 1110557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSampleRate(this IntPtr microphone, int sampleRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microphone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetSampleRate_Public_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000C068 File Offset: 0x0000A268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110557, XrefRangeEnd = 1110559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ChannelCount(this IntPtr microphone)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microphone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ChannelCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110559, XrefRangeEnd = 1110561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetChannelCount(this IntPtr microphone, int sampleRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microphone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetChannelCount_Public_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000C114 File Offset: 0x0000A314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110561, XrefRangeEnd = 1110563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float* AudioBufferData(this IntPtr audioBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref audioBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_AudioBufferData_Public_Static_ptr_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<float*>(intPtr3) : null;
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000C170 File Offset: 0x0000A370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110563, XrefRangeEnd = 1110565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AudioBufferSampleCount(this IntPtr audioBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref audioBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_AudioBufferSampleCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000C1C4 File Offset: 0x0000A3C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110565, XrefRangeEnd = 1110567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AudioBufferSampleRate(this IntPtr audioBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref audioBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_AudioBufferSampleRate_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000C218 File Offset: 0x0000A418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110567, XrefRangeEnd = 1110569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AudioBufferChannelCount(this IntPtr audioBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref audioBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_AudioBufferChannelCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000C26C File Offset: 0x0000A46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110569, XrefRangeEnd = 1110571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long AudioBufferTimestamp(this IntPtr audioBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref audioBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_AudioBufferTimestamp_Public_Static_Int64_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000C2C0 File Offset: 0x0000A4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110571, XrefRangeEnd = 1110573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoKit.Status DiscoverCameras(VideoKit.DeviceDiscoveryHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_DiscoverCameras_Public_Static_Status_DeviceDiscoveryHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000C32C File Offset: 0x0000A52C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110573, XrefRangeEnd = 1110575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FieldOfView(this IntPtr camera, out float x, out float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_FieldOfView_Public_Static_Void_IntPtr_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000C39C File Offset: 0x0000A59C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110575, XrefRangeEnd = 1110577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExposureBiasRange(this IntPtr camera, out float min, out float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ExposureBiasRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000C40C File Offset: 0x0000A60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110577, XrefRangeEnd = 1110579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExposureDurationRange(this IntPtr camera, out float min, out float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ExposureDurationRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000C47C File Offset: 0x0000A67C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110579, XrefRangeEnd = 1110581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ISORange(this IntPtr device, out float min, out float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref device;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ISORange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000C4EC File Offset: 0x0000A6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110581, XrefRangeEnd = 1110583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ZoomRange(this IntPtr camera, out float min, out float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ZoomRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000C55C File Offset: 0x0000A75C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110583, XrefRangeEnd = 1110585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PreviewResolution(this IntPtr camera, out int width, out int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_PreviewResolution_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000C5CC File Offset: 0x0000A7CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110585, XrefRangeEnd = 1110587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPreviewResolution(this IntPtr camera, int width, int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetPreviewResolution_Public_Static_Void_IntPtr_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000C638 File Offset: 0x0000A838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110587, XrefRangeEnd = 1110589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PhotoResolution(this IntPtr camera, out int width, out int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_PhotoResolution_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000C6A8 File Offset: 0x0000A8A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110589, XrefRangeEnd = 1110591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetPhotoResolution(this IntPtr camera, int width, int height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetPhotoResolution_Public_Static_Void_IntPtr_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000C714 File Offset: 0x0000A914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110591, XrefRangeEnd = 1110593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FrameRate(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_FrameRate_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000C768 File Offset: 0x0000A968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110593, XrefRangeEnd = 1110595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetFrameRate(this IntPtr camera, int framerate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref framerate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetFrameRate_Public_Static_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000C7C0 File Offset: 0x0000A9C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110595, XrefRangeEnd = 1110597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraDevice.ExposureMode ExposureMode(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ExposureMode_Public_Static_ExposureMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000C814 File Offset: 0x0000AA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110597, XrefRangeEnd = 1110599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExposureMode(this IntPtr camera, CameraDevice.ExposureMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetExposureMode_Public_Static_Void_IntPtr_ExposureMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000C86C File Offset: 0x0000AA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110599, XrefRangeEnd = 1110601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ExposureBias(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ExposureBias_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000C8C0 File Offset: 0x0000AAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110601, XrefRangeEnd = 1110603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExposureBias(this IntPtr camera, float bias)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetExposureBias_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000C918 File Offset: 0x0000AB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110603, XrefRangeEnd = 1110605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ExposureDuration(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ExposureDuration_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000C96C File Offset: 0x0000AB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110605, XrefRangeEnd = 1110607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Method_Public_Static_Single_IntPtr_PDM_0(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_Method_Public_Static_Single_IntPtr_PDM_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000C9C0 File Offset: 0x0000ABC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110607, XrefRangeEnd = 1110609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExposureDuration(this IntPtr camera, float duration, float param_2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref param_2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetExposureDuration_Public_Static_Void_IntPtr_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000CA2C File Offset: 0x0000AC2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110609, XrefRangeEnd = 1110611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetExposurePoint(this IntPtr camera, float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetExposurePoint_Public_Static_Void_IntPtr_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000CA98 File Offset: 0x0000AC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110611, XrefRangeEnd = 1110613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraDevice.FlashMode FlashMode(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_FlashMode_Public_Static_FlashMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000CAEC File Offset: 0x0000ACEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110613, XrefRangeEnd = 1110615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetFlashMode(this IntPtr camera, CameraDevice.FlashMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetFlashMode_Public_Static_Void_IntPtr_FlashMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000CB44 File Offset: 0x0000AD44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110615, XrefRangeEnd = 1110617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraDevice.FocusMode FocusMode(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_FocusMode_Public_Static_FocusMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000CB98 File Offset: 0x0000AD98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110617, XrefRangeEnd = 1110619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetFocusMode(this IntPtr camera, CameraDevice.FocusMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetFocusMode_Public_Static_Void_IntPtr_FocusMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000CBF0 File Offset: 0x0000ADF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110619, XrefRangeEnd = 1110621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetFocusPoint(this IntPtr camera, float x, float y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetFocusPoint_Public_Static_Void_IntPtr_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000CC5C File Offset: 0x0000AE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110621, XrefRangeEnd = 1110623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraDevice.TorchMode TorchMode(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_TorchMode_Public_Static_TorchMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110623, XrefRangeEnd = 1110625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTorchMode(this IntPtr camera, CameraDevice.TorchMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetTorchMode_Public_Static_Void_IntPtr_TorchMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000CD08 File Offset: 0x0000AF08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110625, XrefRangeEnd = 1110627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraDevice.WhiteBalanceMode WhiteBalanceMode(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_WhiteBalanceMode_Public_Static_WhiteBalanceMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000CD5C File Offset: 0x0000AF5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110627, XrefRangeEnd = 1110629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetWhiteBalanceMode(this IntPtr camera, CameraDevice.WhiteBalanceMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetWhiteBalanceMode_Public_Static_Void_IntPtr_WhiteBalanceMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000CDB4 File Offset: 0x0000AFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110629, XrefRangeEnd = 1110631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraDevice.VideoStabilizationMode VideoStabilizationMode(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_VideoStabilizationMode_Public_Static_VideoStabilizationMode_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000CE08 File Offset: 0x0000B008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110631, XrefRangeEnd = 1110633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetVideoStabilizationMode(this IntPtr camera, CameraDevice.VideoStabilizationMode mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetVideoStabilizationMode_Public_Static_Void_IntPtr_VideoStabilizationMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000CE60 File Offset: 0x0000B060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110633, XrefRangeEnd = 1110635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ZoomRatio(this IntPtr camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ZoomRatio_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000CEB4 File Offset: 0x0000B0B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110635, XrefRangeEnd = 1110637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetZoomRatio(this IntPtr camera, float ratio)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ratio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_SetZoomRatio_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000CF0C File Offset: 0x0000B10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110637, XrefRangeEnd = 1110639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CapturePhoto(this IntPtr camera, VideoKit.SampleBufferHandler handler, IntPtr context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref camera;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CapturePhoto_Public_Static_Void_IntPtr_SampleBufferHandler_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000CF7C File Offset: 0x0000B17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110639, XrefRangeEnd = 1110641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* CameraImageData(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageData_Public_Static_ptr_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000CFD8 File Offset: 0x0000B1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110641, XrefRangeEnd = 1110643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImageDataSize(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageDataSize_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000D02C File Offset: 0x0000B22C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110643, XrefRangeEnd = 1110645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CameraImage.Format CameraImageFormat(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageFormat_Public_Static_Format_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000D080 File Offset: 0x0000B280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110645, XrefRangeEnd = 1110647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImageWidth(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageWidth_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000D0D4 File Offset: 0x0000B2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110647, XrefRangeEnd = 1110649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImageHeight(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageHeight_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000D128 File Offset: 0x0000B328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110649, XrefRangeEnd = 1110651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImageRowStride(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageRowStride_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000D17C File Offset: 0x0000B37C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110651, XrefRangeEnd = 1110653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long CameraImageTimestamp(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageTimestamp_Public_Static_Int64_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000D1D0 File Offset: 0x0000B3D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110653, XrefRangeEnd = 1110655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CameraImageVerticallyMirrored(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageVerticallyMirrored_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000D224 File Offset: 0x0000B424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110655, XrefRangeEnd = 1110657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImagePlaneCount(this IntPtr image)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlaneCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000D278 File Offset: 0x0000B478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110657, XrefRangeEnd = 1110659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void* CameraImagePlaneData(this IntPtr image, int planeIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref planeIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlaneData_Public_Static_ptr_Void_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<void*>(intPtr3) : null;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000D2E4 File Offset: 0x0000B4E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110659, XrefRangeEnd = 1110661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImagePlaneDataSize(this IntPtr image, int planeIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref planeIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlaneDataSize_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000D34C File Offset: 0x0000B54C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110661, XrefRangeEnd = 1110663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImagePlaneWidth(this IntPtr image, int planeIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref planeIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlaneWidth_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110663, XrefRangeEnd = 1110665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImagePlaneHeight(this IntPtr image, int planeIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref planeIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlaneHeight_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000D41C File Offset: 0x0000B61C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110665, XrefRangeEnd = 1110667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImagePlanePixelStride(this IntPtr image, int planeIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref planeIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlanePixelStride_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000D484 File Offset: 0x0000B684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110667, XrefRangeEnd = 1110669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CameraImagePlaneRowStride(this IntPtr image, int planeIdx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref planeIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImagePlaneRowStride_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000D4EC File Offset: 0x0000B6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110669, XrefRangeEnd = 1110671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CameraImageMetadata(this IntPtr image, VideoKit.Metadata key, float* value, int count = 1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CameraImageMetadata_Public_Static_Boolean_IntPtr_Metadata_ptr_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000D580 File Offset: 0x0000B780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110671, XrefRangeEnd = 1110673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConvertToRGBA8888(this IntPtr image, int orientation, bool mirror, void* tempBuffer, void* dstBuffer, out int dstWidth, out int dstHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref image;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orientation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mirror;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tempBuffer);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dstBuffer);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstWidth;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_ConvertToRGBA8888_Public_Static_Void_IntPtr_Int32_Boolean_ptr_Void_ptr_Void_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000D644 File Offset: 0x0000B844
		public unsafe static bool IsAppDomainLoaded
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_get_IsAppDomainLoaded_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000D688 File Offset: 0x0000B888
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1110679, RefRangeEnd = 1110707, XrefRangeStart = 1110673, XrefRangeEnd = 1110679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckStatus(this VideoKit.Status status)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref status;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.NativeMethodInfoPtr_CheckStatus_Public_Static_Void_Status_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000D6D0 File Offset: 0x0000B8D0
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKit()
		{
			Il2CppClassPointerStore<VideoKit>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Internal", "VideoKit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKit>.NativeClassPtr);
			VideoKit.NativeFieldInfoPtr_Assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "Assembly");
			VideoKit.NativeMethodInfoPtr_BundleIdentifier_Public_Static_Status_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663467);
			VideoKit.NativeMethodInfoPtr_SessionStatus_Public_Static_Status_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663468);
			VideoKit.NativeMethodInfoPtr_SetSessionToken_Public_Static_Status_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663469);
			VideoKit.NativeMethodInfoPtr_LoadAsset_Public_Static_Status_String_AssetLoadHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663470);
			VideoKit.NativeMethodInfoPtr_LoadAssetFromCameraRoll_Public_Static_Status_AssetType_AssetLoadHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663471);
			VideoKit.NativeMethodInfoPtr_ShareAsset_Public_Static_Status_String_String_AssetShareHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663472);
			VideoKit.NativeMethodInfoPtr_SaveAssetToCameraRoll_Public_Static_Status_String_String_AssetShareHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663473);
			VideoKit.NativeMethodInfoPtr_GetHighResolutionTimestamp_Public_Static_Status_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663474);
			VideoKit.NativeMethodInfoPtr_FrameSize_Public_Static_Status_IntPtr_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663475);
			VideoKit.NativeMethodInfoPtr_CommitFrame_Public_Static_Status_IntPtr_ptr_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663476);
			VideoKit.NativeMethodInfoPtr_CommitSamples_Public_Static_Status_IntPtr_ptr_Single_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663477);
			VideoKit.NativeMethodInfoPtr_FinishWriting_Public_Static_Status_IntPtr_RecordingHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663478);
			VideoKit.NativeMethodInfoPtr_CreateMP4Recorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663479);
			VideoKit.NativeMethodInfoPtr_CreateHEVCRecorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663480);
			VideoKit.NativeMethodInfoPtr_CreateGIFRecorder_Public_Static_Status_String_Int32_Int32_Single_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663481);
			VideoKit.NativeMethodInfoPtr_CreateWAVRecorder_Public_Static_Status_String_Int32_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663482);
			VideoKit.NativeMethodInfoPtr_CreateWEBMRecorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663483);
			VideoKit.NativeMethodInfoPtr_CreateJPEGRecorder_Public_Static_Status_String_Int32_Int32_Single_byref_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663484);
			VideoKit.NativeMethodInfoPtr_ReleaseDevice_Public_Static_Status_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663485);
			VideoKit.NativeMethodInfoPtr_UniqueID_Public_Static_Status_IntPtr_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663486);
			VideoKit.NativeMethodInfoPtr_Name_Public_Static_Status_IntPtr_StringBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663487);
			VideoKit.NativeMethodInfoPtr_Flags_Public_Static_DeviceFlags_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663488);
			VideoKit.NativeMethodInfoPtr_Running_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663489);
			VideoKit.NativeMethodInfoPtr_StartRunning_Public_Static_Status_IntPtr_SampleBufferHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663490);
			VideoKit.NativeMethodInfoPtr_StopRunning_Public_Static_Status_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663491);
			VideoKit.NativeMethodInfoPtr_SetDisconnectHandler_Public_Static_Status_IntPtr_DeviceDisconnectHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663492);
			VideoKit.NativeMethodInfoPtr_CheckPermissions_Public_Static_Status_PermissionType_Boolean_PermissionResultHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663493);
			VideoKit.NativeMethodInfoPtr_DiscoverMicrophones_Public_Static_Status_DeviceDiscoveryHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663494);
			VideoKit.NativeMethodInfoPtr_EchoCancellation_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663495);
			VideoKit.NativeMethodInfoPtr_SetEchoCancellation_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663496);
			VideoKit.NativeMethodInfoPtr_SampleRate_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663497);
			VideoKit.NativeMethodInfoPtr_SetSampleRate_Public_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663498);
			VideoKit.NativeMethodInfoPtr_ChannelCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663499);
			VideoKit.NativeMethodInfoPtr_SetChannelCount_Public_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663500);
			VideoKit.NativeMethodInfoPtr_AudioBufferData_Public_Static_ptr_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663501);
			VideoKit.NativeMethodInfoPtr_AudioBufferSampleCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663502);
			VideoKit.NativeMethodInfoPtr_AudioBufferSampleRate_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663503);
			VideoKit.NativeMethodInfoPtr_AudioBufferChannelCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663504);
			VideoKit.NativeMethodInfoPtr_AudioBufferTimestamp_Public_Static_Int64_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663505);
			VideoKit.NativeMethodInfoPtr_DiscoverCameras_Public_Static_Status_DeviceDiscoveryHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663506);
			VideoKit.NativeMethodInfoPtr_FieldOfView_Public_Static_Void_IntPtr_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663507);
			VideoKit.NativeMethodInfoPtr_ExposureBiasRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663508);
			VideoKit.NativeMethodInfoPtr_ExposureDurationRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663509);
			VideoKit.NativeMethodInfoPtr_ISORange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663510);
			VideoKit.NativeMethodInfoPtr_ZoomRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663511);
			VideoKit.NativeMethodInfoPtr_PreviewResolution_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663512);
			VideoKit.NativeMethodInfoPtr_SetPreviewResolution_Public_Static_Void_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663513);
			VideoKit.NativeMethodInfoPtr_PhotoResolution_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663514);
			VideoKit.NativeMethodInfoPtr_SetPhotoResolution_Public_Static_Void_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663515);
			VideoKit.NativeMethodInfoPtr_FrameRate_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663516);
			VideoKit.NativeMethodInfoPtr_SetFrameRate_Public_Static_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663517);
			VideoKit.NativeMethodInfoPtr_ExposureMode_Public_Static_ExposureMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663518);
			VideoKit.NativeMethodInfoPtr_SetExposureMode_Public_Static_Void_IntPtr_ExposureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663519);
			VideoKit.NativeMethodInfoPtr_ExposureBias_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663520);
			VideoKit.NativeMethodInfoPtr_SetExposureBias_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663521);
			VideoKit.NativeMethodInfoPtr_ExposureDuration_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663522);
			VideoKit.NativeMethodInfoPtr_Method_Public_Static_Single_IntPtr_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663523);
			VideoKit.NativeMethodInfoPtr_SetExposureDuration_Public_Static_Void_IntPtr_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663524);
			VideoKit.NativeMethodInfoPtr_SetExposurePoint_Public_Static_Void_IntPtr_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663525);
			VideoKit.NativeMethodInfoPtr_FlashMode_Public_Static_FlashMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663526);
			VideoKit.NativeMethodInfoPtr_SetFlashMode_Public_Static_Void_IntPtr_FlashMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663527);
			VideoKit.NativeMethodInfoPtr_FocusMode_Public_Static_FocusMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663528);
			VideoKit.NativeMethodInfoPtr_SetFocusMode_Public_Static_Void_IntPtr_FocusMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663529);
			VideoKit.NativeMethodInfoPtr_SetFocusPoint_Public_Static_Void_IntPtr_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663530);
			VideoKit.NativeMethodInfoPtr_TorchMode_Public_Static_TorchMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663531);
			VideoKit.NativeMethodInfoPtr_SetTorchMode_Public_Static_Void_IntPtr_TorchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663532);
			VideoKit.NativeMethodInfoPtr_WhiteBalanceMode_Public_Static_WhiteBalanceMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663533);
			VideoKit.NativeMethodInfoPtr_SetWhiteBalanceMode_Public_Static_Void_IntPtr_WhiteBalanceMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663534);
			VideoKit.NativeMethodInfoPtr_VideoStabilizationMode_Public_Static_VideoStabilizationMode_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663535);
			VideoKit.NativeMethodInfoPtr_SetVideoStabilizationMode_Public_Static_Void_IntPtr_VideoStabilizationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663536);
			VideoKit.NativeMethodInfoPtr_ZoomRatio_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663537);
			VideoKit.NativeMethodInfoPtr_SetZoomRatio_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663538);
			VideoKit.NativeMethodInfoPtr_CapturePhoto_Public_Static_Void_IntPtr_SampleBufferHandler_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663539);
			VideoKit.NativeMethodInfoPtr_CameraImageData_Public_Static_ptr_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663540);
			VideoKit.NativeMethodInfoPtr_CameraImageDataSize_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663541);
			VideoKit.NativeMethodInfoPtr_CameraImageFormat_Public_Static_Format_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663542);
			VideoKit.NativeMethodInfoPtr_CameraImageWidth_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663543);
			VideoKit.NativeMethodInfoPtr_CameraImageHeight_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663544);
			VideoKit.NativeMethodInfoPtr_CameraImageRowStride_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663545);
			VideoKit.NativeMethodInfoPtr_CameraImageTimestamp_Public_Static_Int64_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663546);
			VideoKit.NativeMethodInfoPtr_CameraImageVerticallyMirrored_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663547);
			VideoKit.NativeMethodInfoPtr_CameraImagePlaneCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663548);
			VideoKit.NativeMethodInfoPtr_CameraImagePlaneData_Public_Static_ptr_Void_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663549);
			VideoKit.NativeMethodInfoPtr_CameraImagePlaneDataSize_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663550);
			VideoKit.NativeMethodInfoPtr_CameraImagePlaneWidth_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663551);
			VideoKit.NativeMethodInfoPtr_CameraImagePlaneHeight_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663552);
			VideoKit.NativeMethodInfoPtr_CameraImagePlanePixelStride_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663553);
			VideoKit.NativeMethodInfoPtr_CameraImagePlaneRowStride_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663554);
			VideoKit.NativeMethodInfoPtr_CameraImageMetadata_Public_Static_Boolean_IntPtr_Metadata_ptr_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663555);
			VideoKit.NativeMethodInfoPtr_ConvertToRGBA8888_Public_Static_Void_IntPtr_Int32_Boolean_ptr_Void_ptr_Void_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663556);
			VideoKit.NativeMethodInfoPtr_get_IsAppDomainLoaded_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663557);
			VideoKit.NativeMethodInfoPtr_CheckStatus_Public_Static_Void_Status_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, 100663558);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x000030C0 File Offset: 0x000012C0
		public VideoKit(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000DE44 File Offset: 0x0000C044
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000DE64 File Offset: 0x0000C064
		public unsafe static string Assembly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoKit.NativeFieldInfoPtr_Assembly, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoKit.NativeFieldInfoPtr_Assembly, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeFieldInfoPtr_Assembly;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_BundleIdentifier_Public_Static_Status_StringBuilder_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_SessionStatus_Public_Static_Status_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_SetSessionToken_Public_Static_Status_String_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_LoadAsset_Public_Static_Status_String_AssetLoadHandler_IntPtr_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_LoadAssetFromCameraRoll_Public_Static_Status_AssetType_AssetLoadHandler_IntPtr_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_ShareAsset_Public_Static_Status_String_String_AssetShareHandler_IntPtr_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_SaveAssetToCameraRoll_Public_Static_Status_String_String_AssetShareHandler_IntPtr_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_GetHighResolutionTimestamp_Public_Static_Status_byref_Int64_0;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeMethodInfoPtr_FrameSize_Public_Static_Status_IntPtr_byref_Int32_byref_Int32_0;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Static_Status_IntPtr_ptr_Void_Int64_0;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_CommitSamples_Public_Static_Status_IntPtr_ptr_Single_Int32_Int64_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_FinishWriting_Public_Static_Status_IntPtr_RecordingHandler_IntPtr_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_CreateMP4Recorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_CreateHEVCRecorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_CreateGIFRecorder_Public_Static_Status_String_Int32_Int32_Single_byref_IntPtr_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_CreateWAVRecorder_Public_Static_Status_String_Int32_Int32_byref_IntPtr_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_CreateWEBMRecorder_Public_Static_Status_String_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_byref_IntPtr_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_CreateJPEGRecorder_Public_Static_Status_String_Int32_Int32_Single_byref_IntPtr_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseDevice_Public_Static_Status_IntPtr_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_UniqueID_Public_Static_Status_IntPtr_StringBuilder_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_Name_Public_Static_Status_IntPtr_StringBuilder_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_Flags_Public_Static_DeviceFlags_IntPtr_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_Running_Public_Static_Boolean_IntPtr_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr_StartRunning_Public_Static_Status_IntPtr_SampleBufferHandler_IntPtr_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr_StopRunning_Public_Static_Status_IntPtr_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_SetDisconnectHandler_Public_Static_Status_IntPtr_DeviceDisconnectHandler_IntPtr_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_CheckPermissions_Public_Static_Status_PermissionType_Boolean_PermissionResultHandler_IntPtr_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_DiscoverMicrophones_Public_Static_Status_DeviceDiscoveryHandler_IntPtr_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_EchoCancellation_Public_Static_Boolean_IntPtr_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_SetEchoCancellation_Public_Static_Void_IntPtr_Boolean_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_SampleRate_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_SetSampleRate_Public_Static_Void_IntPtr_Int32_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_ChannelCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_SetChannelCount_Public_Static_Void_IntPtr_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_AudioBufferData_Public_Static_ptr_Single_IntPtr_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_AudioBufferSampleCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_AudioBufferSampleRate_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_AudioBufferChannelCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_AudioBufferTimestamp_Public_Static_Int64_IntPtr_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_DiscoverCameras_Public_Static_Status_DeviceDiscoveryHandler_IntPtr_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_FieldOfView_Public_Static_Void_IntPtr_byref_Single_byref_Single_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_ExposureBiasRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_ExposureDurationRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_ISORange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_ZoomRange_Public_Static_Void_IntPtr_byref_Single_byref_Single_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_PreviewResolution_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_SetPreviewResolution_Public_Static_Void_IntPtr_Int32_Int32_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_PhotoResolution_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_SetPhotoResolution_Public_Static_Void_IntPtr_Int32_Int32_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr_FrameRate_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001DB RID: 475
		private static readonly IntPtr NativeMethodInfoPtr_SetFrameRate_Public_Static_Void_IntPtr_Int32_0;

		// Token: 0x040001DC RID: 476
		private static readonly IntPtr NativeMethodInfoPtr_ExposureMode_Public_Static_ExposureMode_IntPtr_0;

		// Token: 0x040001DD RID: 477
		private static readonly IntPtr NativeMethodInfoPtr_SetExposureMode_Public_Static_Void_IntPtr_ExposureMode_0;

		// Token: 0x040001DE RID: 478
		private static readonly IntPtr NativeMethodInfoPtr_ExposureBias_Public_Static_Single_IntPtr_0;

		// Token: 0x040001DF RID: 479
		private static readonly IntPtr NativeMethodInfoPtr_SetExposureBias_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeMethodInfoPtr_ExposureDuration_Public_Static_Single_IntPtr_0;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeMethodInfoPtr_Method_Public_Static_Single_IntPtr_PDM_0;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_SetExposureDuration_Public_Static_Void_IntPtr_Single_Single_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_SetExposurePoint_Public_Static_Void_IntPtr_Single_Single_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_FlashMode_Public_Static_FlashMode_IntPtr_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_SetFlashMode_Public_Static_Void_IntPtr_FlashMode_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_FocusMode_Public_Static_FocusMode_IntPtr_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_SetFocusMode_Public_Static_Void_IntPtr_FocusMode_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_SetFocusPoint_Public_Static_Void_IntPtr_Single_Single_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_TorchMode_Public_Static_TorchMode_IntPtr_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_SetTorchMode_Public_Static_Void_IntPtr_TorchMode_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_WhiteBalanceMode_Public_Static_WhiteBalanceMode_IntPtr_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_SetWhiteBalanceMode_Public_Static_Void_IntPtr_WhiteBalanceMode_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr_VideoStabilizationMode_Public_Static_VideoStabilizationMode_IntPtr_0;

		// Token: 0x040001EE RID: 494
		private static readonly IntPtr NativeMethodInfoPtr_SetVideoStabilizationMode_Public_Static_Void_IntPtr_VideoStabilizationMode_0;

		// Token: 0x040001EF RID: 495
		private static readonly IntPtr NativeMethodInfoPtr_ZoomRatio_Public_Static_Single_IntPtr_0;

		// Token: 0x040001F0 RID: 496
		private static readonly IntPtr NativeMethodInfoPtr_SetZoomRatio_Public_Static_Void_IntPtr_Single_0;

		// Token: 0x040001F1 RID: 497
		private static readonly IntPtr NativeMethodInfoPtr_CapturePhoto_Public_Static_Void_IntPtr_SampleBufferHandler_IntPtr_0;

		// Token: 0x040001F2 RID: 498
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageData_Public_Static_ptr_Void_IntPtr_0;

		// Token: 0x040001F3 RID: 499
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageDataSize_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001F4 RID: 500
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageFormat_Public_Static_Format_IntPtr_0;

		// Token: 0x040001F5 RID: 501
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageWidth_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001F6 RID: 502
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageHeight_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001F7 RID: 503
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageRowStride_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001F8 RID: 504
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageTimestamp_Public_Static_Int64_IntPtr_0;

		// Token: 0x040001F9 RID: 505
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageVerticallyMirrored_Public_Static_Boolean_IntPtr_0;

		// Token: 0x040001FA RID: 506
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlaneCount_Public_Static_Int32_IntPtr_0;

		// Token: 0x040001FB RID: 507
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlaneData_Public_Static_ptr_Void_IntPtr_Int32_0;

		// Token: 0x040001FC RID: 508
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlaneDataSize_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x040001FD RID: 509
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlaneWidth_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x040001FE RID: 510
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlaneHeight_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlanePixelStride_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeMethodInfoPtr_CameraImagePlaneRowStride_Public_Static_Int32_IntPtr_Int32_0;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeMethodInfoPtr_CameraImageMetadata_Public_Static_Boolean_IntPtr_Metadata_ptr_Single_Int32_0;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToRGBA8888_Public_Static_Void_IntPtr_Int32_Boolean_ptr_Void_ptr_Void_byref_Int32_byref_Int32_0;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAppDomainLoaded_Public_Static_get_Boolean_0;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeMethodInfoPtr_CheckStatus_Public_Static_Void_Status_0;

		// Token: 0x02000033 RID: 51
		public enum AssetType
		{
			// Token: 0x04000206 RID: 518
			Unknown,
			// Token: 0x04000207 RID: 519
			Image,
			// Token: 0x04000208 RID: 520
			Audio,
			// Token: 0x04000209 RID: 521
			Video
		}

		// Token: 0x02000034 RID: 52
		[Flags]
		public enum DeviceFlags
		{
			// Token: 0x0400020B RID: 523
			Internal = 1,
			// Token: 0x0400020C RID: 524
			External = 2,
			// Token: 0x0400020D RID: 525
			Default = 8,
			// Token: 0x0400020E RID: 526
			EchoCancellation = 4,
			// Token: 0x0400020F RID: 527
			FrontFacing = 64,
			// Token: 0x04000210 RID: 528
			Flash = 128,
			// Token: 0x04000211 RID: 529
			Torch = 256,
			// Token: 0x04000212 RID: 530
			Depth = 32768,
			// Token: 0x04000213 RID: 531
			ExposureContinuous = 65536,
			// Token: 0x04000214 RID: 532
			ExposureLock = 2048,
			// Token: 0x04000215 RID: 533
			ExposureManual = 16384,
			// Token: 0x04000216 RID: 534
			ExposurePoint = 512,
			// Token: 0x04000217 RID: 535
			FocusContinuous = 131072,
			// Token: 0x04000218 RID: 536
			FocusLock = 4096,
			// Token: 0x04000219 RID: 537
			FocusPoint = 1024,
			// Token: 0x0400021A RID: 538
			WhiteBalanceContinuous = 262144,
			// Token: 0x0400021B RID: 539
			WhiteBalanceLock = 8192,
			// Token: 0x0400021C RID: 540
			VideoStabilization = 524288
		}

		// Token: 0x02000035 RID: 53
		public enum Metadata
		{
			// Token: 0x0400021E RID: 542
			IntrinsicMatrix = 1,
			// Token: 0x0400021F RID: 543
			ExposureBias,
			// Token: 0x04000220 RID: 544
			ExposureDuration,
			// Token: 0x04000221 RID: 545
			FocalLength,
			// Token: 0x04000222 RID: 546
			FNumber,
			// Token: 0x04000223 RID: 547
			Brightness,
			// Token: 0x04000224 RID: 548
			EnumValue7
		}

		// Token: 0x02000036 RID: 54
		public enum PermissionType
		{
			// Token: 0x04000226 RID: 550
			Microphone = 1,
			// Token: 0x04000227 RID: 551
			Camera
		}

		// Token: 0x02000037 RID: 55
		public enum Status
		{
			// Token: 0x04000229 RID: 553
			Ok,
			// Token: 0x0400022A RID: 554
			InvalidArgument,
			// Token: 0x0400022B RID: 555
			InvalidOperation,
			// Token: 0x0400022C RID: 556
			NotImplemented,
			// Token: 0x0400022D RID: 557
			InvalidSession = 101,
			// Token: 0x0400022E RID: 558
			InvalidPlan = 104,
			// Token: 0x0400022F RID: 559
			LimitedPlan
		}

		// Token: 0x02000038 RID: 56
		public sealed class RecordingHandler : MulticastDelegate
		{
			// Token: 0x06000288 RID: 648 RVA: 0x0000DE7C File Offset: 0x0000C07C
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1110355, RefRangeEnd = 1110361, XrefRangeStart = 1110349, XrefRangeEnd = 1110355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RecordingHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.RecordingHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.RecordingHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000289 RID: 649 RVA: 0x0000DEF4 File Offset: 0x0000C0F4
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr path)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref path;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.RecordingHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600028A RID: 650 RVA: 0x0000DF5C File Offset: 0x0000C15C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110361, XrefRangeEnd = 1110367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr path, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref path;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.RecordingHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600028B RID: 651 RVA: 0x0000E008 File Offset: 0x0000C208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.RecordingHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600028C RID: 652 RVA: 0x0000E064 File Offset: 0x0000C264
			// Note: this type is marked as 'beforefieldinit'.
			static RecordingHandler()
			{
				Il2CppClassPointerStore<VideoKit.RecordingHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "RecordingHandler");
				VideoKit.RecordingHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.RecordingHandler>.NativeClassPtr, 100663559);
				VideoKit.RecordingHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.RecordingHandler>.NativeClassPtr, 100663560);
				VideoKit.RecordingHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.RecordingHandler>.NativeClassPtr, 100663561);
				VideoKit.RecordingHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.RecordingHandler>.NativeClassPtr, 100663562);
			}

			// Token: 0x0600028D RID: 653 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public RecordingHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600028E RID: 654 RVA: 0x0000E0DE File Offset: 0x0000C2DE
			public static implicit operator VideoKit.RecordingHandler(Action<IntPtr, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKit.RecordingHandler>(A_0);
			}

			// Token: 0x0600028F RID: 655 RVA: 0x0000E0E6 File Offset: 0x0000C2E6
			public static VideoKit.RecordingHandler operator +(VideoKit.RecordingHandler A_0, VideoKit.RecordingHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKit.RecordingHandler>();
			}

			// Token: 0x06000290 RID: 656 RVA: 0x0000E0F4 File Offset: 0x0000C2F4
			public static VideoKit.RecordingHandler operator -(VideoKit.RecordingHandler A_0, VideoKit.RecordingHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKit.RecordingHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0;

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000039 RID: 57
		public sealed class DeviceDiscoveryHandler : MulticastDelegate
		{
			// Token: 0x06000291 RID: 657 RVA: 0x0000E108 File Offset: 0x0000C308
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1110373, RefRangeEnd = 1110375, XrefRangeStart = 1110367, XrefRangeEnd = 1110373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DeviceDiscoveryHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.DeviceDiscoveryHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000292 RID: 658 RVA: 0x0000E180 File Offset: 0x0000C380
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr devices, int count)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref devices;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000293 RID: 659 RVA: 0x0000E1FC File Offset: 0x0000C3FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110375, XrefRangeEnd = 1110384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr devices, int count, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref devices;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000294 RID: 660 RVA: 0x0000E2BC File Offset: 0x0000C4BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000295 RID: 661 RVA: 0x0000E318 File Offset: 0x0000C518
			// Note: this type is marked as 'beforefieldinit'.
			static DeviceDiscoveryHandler()
			{
				Il2CppClassPointerStore<VideoKit.DeviceDiscoveryHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "DeviceDiscoveryHandler");
				VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDiscoveryHandler>.NativeClassPtr, 100663563);
				VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDiscoveryHandler>.NativeClassPtr, 100663564);
				VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDiscoveryHandler>.NativeClassPtr, 100663565);
				VideoKit.DeviceDiscoveryHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDiscoveryHandler>.NativeClassPtr, 100663566);
			}

			// Token: 0x06000296 RID: 662 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public DeviceDiscoveryHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000297 RID: 663 RVA: 0x0000E389 File Offset: 0x0000C589
			public static implicit operator VideoKit.DeviceDiscoveryHandler(Action<IntPtr, IntPtr, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKit.DeviceDiscoveryHandler>(A_0);
			}

			// Token: 0x06000298 RID: 664 RVA: 0x0000E391 File Offset: 0x0000C591
			public static VideoKit.DeviceDiscoveryHandler operator +(VideoKit.DeviceDiscoveryHandler A_0, VideoKit.DeviceDiscoveryHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKit.DeviceDiscoveryHandler>();
			}

			// Token: 0x06000299 RID: 665 RVA: 0x0000E39F File Offset: 0x0000C59F
			public static VideoKit.DeviceDiscoveryHandler operator -(VideoKit.DeviceDiscoveryHandler A_0, VideoKit.DeviceDiscoveryHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKit.DeviceDiscoveryHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000235 RID: 565
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_Int32_0;

			// Token: 0x04000236 RID: 566
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_Int32_AsyncCallback_Object_0;

			// Token: 0x04000237 RID: 567
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003A RID: 58
		public sealed class SampleBufferHandler : MulticastDelegate
		{
			// Token: 0x0600029A RID: 666 RVA: 0x0000E3B0 File Offset: 0x0000C5B0
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1110355, RefRangeEnd = 1110361, XrefRangeStart = 1110355, XrefRangeEnd = 1110361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SampleBufferHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.SampleBufferHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.SampleBufferHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600029B RID: 667 RVA: 0x0000E428 File Offset: 0x0000C628
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr sampleBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.SampleBufferHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600029C RID: 668 RVA: 0x0000E490 File Offset: 0x0000C690
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110384, XrefRangeEnd = 1110390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr sampleBuffer, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleBuffer;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.SampleBufferHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600029D RID: 669 RVA: 0x0000E53C File Offset: 0x0000C73C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.SampleBufferHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600029E RID: 670 RVA: 0x0000E598 File Offset: 0x0000C798
			// Note: this type is marked as 'beforefieldinit'.
			static SampleBufferHandler()
			{
				Il2CppClassPointerStore<VideoKit.SampleBufferHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "SampleBufferHandler");
				VideoKit.SampleBufferHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.SampleBufferHandler>.NativeClassPtr, 100663567);
				VideoKit.SampleBufferHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.SampleBufferHandler>.NativeClassPtr, 100663568);
				VideoKit.SampleBufferHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.SampleBufferHandler>.NativeClassPtr, 100663569);
				VideoKit.SampleBufferHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.SampleBufferHandler>.NativeClassPtr, 100663570);
			}

			// Token: 0x0600029F RID: 671 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public SampleBufferHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002A0 RID: 672 RVA: 0x0000E609 File Offset: 0x0000C809
			public static implicit operator VideoKit.SampleBufferHandler(Action<IntPtr, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKit.SampleBufferHandler>(A_0);
			}

			// Token: 0x060002A1 RID: 673 RVA: 0x0000E611 File Offset: 0x0000C811
			public static VideoKit.SampleBufferHandler operator +(VideoKit.SampleBufferHandler A_0, VideoKit.SampleBufferHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKit.SampleBufferHandler>();
			}

			// Token: 0x060002A2 RID: 674 RVA: 0x0000E61F File Offset: 0x0000C81F
			public static VideoKit.SampleBufferHandler operator -(VideoKit.SampleBufferHandler A_0, VideoKit.SampleBufferHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKit.SampleBufferHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000238 RID: 568
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000239 RID: 569
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0;

			// Token: 0x0400023A RID: 570
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x0400023B RID: 571
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003B RID: 59
		public sealed class DeviceDisconnectHandler : MulticastDelegate
		{
			// Token: 0x060002A3 RID: 675 RVA: 0x0000E630 File Offset: 0x0000C830
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 379571, RefRangeEnd = 379575, XrefRangeStart = 379571, XrefRangeEnd = 379575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DeviceDisconnectHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.DeviceDisconnectHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002A4 RID: 676 RVA: 0x0000E6A8 File Offset: 0x0000C8A8
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002A5 RID: 677 RVA: 0x0000E6FC File Offset: 0x0000C8FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110390, XrefRangeEnd = 1110394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060002A6 RID: 678 RVA: 0x0000E794 File Offset: 0x0000C994
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002A7 RID: 679 RVA: 0x0000E7F0 File Offset: 0x0000C9F0
			// Note: this type is marked as 'beforefieldinit'.
			static DeviceDisconnectHandler()
			{
				Il2CppClassPointerStore<VideoKit.DeviceDisconnectHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "DeviceDisconnectHandler");
				VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDisconnectHandler>.NativeClassPtr, 100663571);
				VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDisconnectHandler>.NativeClassPtr, 100663572);
				VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDisconnectHandler>.NativeClassPtr, 100663573);
				VideoKit.DeviceDisconnectHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.DeviceDisconnectHandler>.NativeClassPtr, 100663574);
			}

			// Token: 0x060002A8 RID: 680 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public DeviceDisconnectHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002A9 RID: 681 RVA: 0x0000E861 File Offset: 0x0000CA61
			public static implicit operator VideoKit.DeviceDisconnectHandler(Action<IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKit.DeviceDisconnectHandler>(A_0);
			}

			// Token: 0x060002AA RID: 682 RVA: 0x0000E869 File Offset: 0x0000CA69
			public static VideoKit.DeviceDisconnectHandler operator +(VideoKit.DeviceDisconnectHandler A_0, VideoKit.DeviceDisconnectHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKit.DeviceDisconnectHandler>();
			}

			// Token: 0x060002AB RID: 683 RVA: 0x0000E877 File Offset: 0x0000CA77
			public static VideoKit.DeviceDisconnectHandler operator -(VideoKit.DeviceDisconnectHandler A_0, VideoKit.DeviceDisconnectHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKit.DeviceDisconnectHandler>();
				}
				return delegate2;
			}

			// Token: 0x0400023C RID: 572
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400023D RID: 573
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_0;

			// Token: 0x0400023E RID: 574
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_AsyncCallback_Object_0;

			// Token: 0x0400023F RID: 575
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003C RID: 60
		public sealed class PermissionResultHandler : MulticastDelegate
		{
			// Token: 0x060002AC RID: 684 RVA: 0x0000E888 File Offset: 0x0000CA88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PermissionResultHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.PermissionResultHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.PermissionResultHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002AD RID: 685 RVA: 0x0000E900 File Offset: 0x0000CB00
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, MediaDevice.PermissionStatus result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.PermissionResultHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_PermissionStatus_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002AE RID: 686 RVA: 0x0000E968 File Offset: 0x0000CB68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110394, XrefRangeEnd = 1110401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, MediaDevice.PermissionStatus result, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref result;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.PermissionResultHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_PermissionStatus_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060002AF RID: 687 RVA: 0x0000EA14 File Offset: 0x0000CC14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.PermissionResultHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002B0 RID: 688 RVA: 0x0000EA70 File Offset: 0x0000CC70
			// Note: this type is marked as 'beforefieldinit'.
			static PermissionResultHandler()
			{
				Il2CppClassPointerStore<VideoKit.PermissionResultHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "PermissionResultHandler");
				VideoKit.PermissionResultHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.PermissionResultHandler>.NativeClassPtr, 100663575);
				VideoKit.PermissionResultHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_PermissionStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.PermissionResultHandler>.NativeClassPtr, 100663576);
				VideoKit.PermissionResultHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_PermissionStatus_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.PermissionResultHandler>.NativeClassPtr, 100663577);
				VideoKit.PermissionResultHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.PermissionResultHandler>.NativeClassPtr, 100663578);
			}

			// Token: 0x060002B1 RID: 689 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public PermissionResultHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002B2 RID: 690 RVA: 0x0000EAE1 File Offset: 0x0000CCE1
			public static implicit operator VideoKit.PermissionResultHandler(Action<IntPtr, MediaDevice.PermissionStatus> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKit.PermissionResultHandler>(A_0);
			}

			// Token: 0x060002B3 RID: 691 RVA: 0x0000EAE9 File Offset: 0x0000CCE9
			public static VideoKit.PermissionResultHandler operator +(VideoKit.PermissionResultHandler A_0, VideoKit.PermissionResultHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKit.PermissionResultHandler>();
			}

			// Token: 0x060002B4 RID: 692 RVA: 0x0000EAF7 File Offset: 0x0000CCF7
			public static VideoKit.PermissionResultHandler operator -(VideoKit.PermissionResultHandler A_0, VideoKit.PermissionResultHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKit.PermissionResultHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000240 RID: 576
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000241 RID: 577
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_PermissionStatus_0;

			// Token: 0x04000242 RID: 578
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_PermissionStatus_AsyncCallback_Object_0;

			// Token: 0x04000243 RID: 579
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003D RID: 61
		public sealed class AssetLoadHandler : MulticastDelegate
		{
			// Token: 0x060002B5 RID: 693 RVA: 0x0000EB08 File Offset: 0x0000CD08
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1110407, RefRangeEnd = 1110409, XrefRangeStart = 1110401, XrefRangeEnd = 1110407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AssetLoadHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.AssetLoadHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetLoadHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B6 RID: 694 RVA: 0x0000EB80 File Offset: 0x0000CD80
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr path, VideoKit.AssetType type, int width, int height, float frameRate, int sampleRate, int channelCount, float duration)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref path;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetLoadHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002B7 RID: 695 RVA: 0x0000EC70 File Offset: 0x0000CE70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110409, XrefRangeEnd = 1110432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr path, VideoKit.AssetType type, int width, int height, float frameRate, int sampleRate, int channelCount, float duration, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref path;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
				ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetLoadHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060002B8 RID: 696 RVA: 0x0000EDA4 File Offset: 0x0000CFA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetLoadHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002B9 RID: 697 RVA: 0x0000EE00 File Offset: 0x0000D000
			// Note: this type is marked as 'beforefieldinit'.
			static AssetLoadHandler()
			{
				Il2CppClassPointerStore<VideoKit.AssetLoadHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "AssetLoadHandler");
				VideoKit.AssetLoadHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetLoadHandler>.NativeClassPtr, 100663579);
				VideoKit.AssetLoadHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetLoadHandler>.NativeClassPtr, 100663580);
				VideoKit.AssetLoadHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetLoadHandler>.NativeClassPtr, 100663581);
				VideoKit.AssetLoadHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetLoadHandler>.NativeClassPtr, 100663582);
			}

			// Token: 0x060002BA RID: 698 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public AssetLoadHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000244 RID: 580
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000245 RID: 581
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_0;

			// Token: 0x04000246 RID: 582
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AssetType_Int32_Int32_Single_Int32_Int32_Single_AsyncCallback_Object_0;

			// Token: 0x04000247 RID: 583
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003E RID: 62
		public sealed class AssetShareHandler : MulticastDelegate
		{
			// Token: 0x060002BB RID: 699 RVA: 0x0000EE74 File Offset: 0x0000D074
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1110355, RefRangeEnd = 1110361, XrefRangeStart = 1110355, XrefRangeEnd = 1110361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AssetShareHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKit.AssetShareHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetShareHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002BC RID: 700 RVA: 0x0000EEEC File Offset: 0x0000D0EC
			[CallerCount(0)]
			public unsafe void Invoke(IntPtr context, IntPtr receiver)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiver;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetShareHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002BD RID: 701 RVA: 0x0000EF54 File Offset: 0x0000D154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110432, XrefRangeEnd = 1110438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(IntPtr context, IntPtr receiver, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref context;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref receiver;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetShareHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060002BE RID: 702 RVA: 0x0000F000 File Offset: 0x0000D200
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKit.AssetShareHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002BF RID: 703 RVA: 0x0000F05C File Offset: 0x0000D25C
			// Note: this type is marked as 'beforefieldinit'.
			static AssetShareHandler()
			{
				Il2CppClassPointerStore<VideoKit.AssetShareHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKit>.NativeClassPtr, "AssetShareHandler");
				VideoKit.AssetShareHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetShareHandler>.NativeClassPtr, 100663583);
				VideoKit.AssetShareHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetShareHandler>.NativeClassPtr, 100663584);
				VideoKit.AssetShareHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetShareHandler>.NativeClassPtr, 100663585);
				VideoKit.AssetShareHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKit.AssetShareHandler>.NativeClassPtr, 100663586);
			}

			// Token: 0x060002C0 RID: 704 RVA: 0x0000E0D5 File Offset: 0x0000C2D5
			public AssetShareHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060002C1 RID: 705 RVA: 0x0000F0CD File Offset: 0x0000D2CD
			public static implicit operator VideoKit.AssetShareHandler(Action<IntPtr, IntPtr> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoKit.AssetShareHandler>(A_0);
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x0000F0D5 File Offset: 0x0000D2D5
			public static VideoKit.AssetShareHandler operator +(VideoKit.AssetShareHandler A_0, VideoKit.AssetShareHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoKit.AssetShareHandler>();
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x0000F0E3 File Offset: 0x0000D2E3
			public static VideoKit.AssetShareHandler operator -(VideoKit.AssetShareHandler A_0, VideoKit.AssetShareHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoKit.AssetShareHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000248 RID: 584
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000249 RID: 585
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_IntPtr_IntPtr_0;

			// Token: 0x0400024A RID: 586
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_IntPtr_IntPtr_AsyncCallback_Object_0;

			// Token: 0x0400024B RID: 587
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
