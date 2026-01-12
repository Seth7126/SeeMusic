using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace UnityEngine.Windows.WebCam
{
	// Token: 0x0200070E RID: 1806
	public class VideoCapture : Object
	{
		// Token: 0x060025BB RID: 9659 RVA: 0x00077288 File Offset: 0x00075488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837154, XrefRangeEnd = 837156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VideoCapture.VideoCaptureResult MakeCaptureResult(long hResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hResult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_MakeCaptureResult_Private_Static_VideoCaptureResult_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060025BC RID: 9660 RVA: 0x000772DC File Offset: 0x000754DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837156, XrefRangeEnd = 837163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnCreatedVideoCaptureResourceDelegate(VideoCapture.OnVideoCaptureResourceCreatedCallback callback, IntPtr nativePtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativePtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_InvokeOnCreatedVideoCaptureResourceDelegate_Private_Static_Void_OnVideoCaptureResourceCreatedCallback_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025BD RID: 9661 RVA: 0x0007733C File Offset: 0x0007553C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837163, XrefRangeEnd = 837165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnVideoModeStartedDelegate(VideoCapture.OnVideoModeStartedCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_InvokeOnVideoModeStartedDelegate_Private_Static_Void_OnVideoModeStartedCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025BE RID: 9662 RVA: 0x0007739C File Offset: 0x0007559C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnVideoModeStoppedDelegate(VideoCapture.OnVideoModeStoppedCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_InvokeOnVideoModeStoppedDelegate_Private_Static_Void_OnVideoModeStoppedCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025BF RID: 9663 RVA: 0x000773FC File Offset: 0x000755FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnStartedRecordingVideoToDiskDelegate(VideoCapture.OnStartedRecordingVideoCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_InvokeOnStartedRecordingVideoToDiskDelegate_Private_Static_Void_OnStartedRecordingVideoCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C0 RID: 9664 RVA: 0x0007745C File Offset: 0x0007565C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnStoppedRecordingVideoToDiskDelegate(VideoCapture.OnStoppedRecordingVideoCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_InvokeOnStoppedRecordingVideoToDiskDelegate_Private_Static_Void_OnStoppedRecordingVideoCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C1 RID: 9665 RVA: 0x000774BC File Offset: 0x000756BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837165, XrefRangeEnd = 837175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C2 RID: 9666 RVA: 0x00077500 File Offset: 0x00075700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837175, XrefRangeEnd = 837177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose_Internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_Dispose_Internal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C3 RID: 9667 RVA: 0x00077544 File Offset: 0x00075744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837177, XrefRangeEnd = 837186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VideoCapture.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C4 RID: 9668 RVA: 0x00077594 File Offset: 0x00075794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837186, XrefRangeEnd = 837188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeThreaded_Internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.NativeMethodInfoPtr_DisposeThreaded_Internal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060025C5 RID: 9669 RVA: 0x000775D8 File Offset: 0x000757D8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoCapture()
		{
			Il2CppClassPointerStore<VideoCapture>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Windows.WebCam", "VideoCapture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr);
			VideoCapture.NativeFieldInfoPtr_m_NativePtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "m_NativePtr");
			VideoCapture.NativeFieldInfoPtr_HR_SUCCESS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "HR_SUCCESS");
			VideoCapture.NativeMethodInfoPtr_MakeCaptureResult_Private_Static_VideoCaptureResult_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666076);
			VideoCapture.NativeMethodInfoPtr_InvokeOnCreatedVideoCaptureResourceDelegate_Private_Static_Void_OnVideoCaptureResourceCreatedCallback_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666077);
			VideoCapture.NativeMethodInfoPtr_InvokeOnVideoModeStartedDelegate_Private_Static_Void_OnVideoModeStartedCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666079);
			VideoCapture.NativeMethodInfoPtr_InvokeOnVideoModeStoppedDelegate_Private_Static_Void_OnVideoModeStoppedCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666080);
			VideoCapture.NativeMethodInfoPtr_InvokeOnStartedRecordingVideoToDiskDelegate_Private_Static_Void_OnStartedRecordingVideoCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666081);
			VideoCapture.NativeMethodInfoPtr_InvokeOnStoppedRecordingVideoToDiskDelegate_Private_Static_Void_OnStoppedRecordingVideoCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666082);
			VideoCapture.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666083);
			VideoCapture.NativeMethodInfoPtr_Dispose_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666084);
			VideoCapture.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666085);
			VideoCapture.NativeMethodInfoPtr_DisposeThreaded_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, 100666086);
			VideoCapture.GetSupportedResolutions_InternalDelegateField = IL2CPP.ResolveICall<VideoCapture.GetSupportedResolutions_InternalDelegate>("UnityEngine.Windows.WebCam.VideoCapture::GetSupportedResolutions_Internal");
			VideoCapture.GetSupportedFrameRatesForResolution_InternalDelegateField = IL2CPP.ResolveICall<VideoCapture.GetSupportedFrameRatesForResolution_InternalDelegate>("UnityEngine.Windows.WebCam.VideoCapture::GetSupportedFrameRatesForResolution_Internal");
			VideoCapture.get_IsRecordingDelegateField = IL2CPP.ResolveICall<VideoCapture.get_IsRecordingDelegate>("UnityEngine.Windows.WebCam.VideoCapture::get_IsRecording");
			VideoCapture.Instantiate_InternalDelegateField = IL2CPP.ResolveICall<VideoCapture.Instantiate_InternalDelegate>("UnityEngine.Windows.WebCam.VideoCapture::Instantiate_Internal");
			VideoCapture.StopVideoModeAsyncDelegateField = IL2CPP.ResolveICall<VideoCapture.StopVideoModeAsyncDelegate>("UnityEngine.Windows.WebCam.VideoCapture::StopVideoModeAsync");
			VideoCapture.StartRecordingVideoToDisk_InternalDelegateField = IL2CPP.ResolveICall<VideoCapture.StartRecordingVideoToDisk_InternalDelegate>("UnityEngine.Windows.WebCam.VideoCapture::StartRecordingVideoToDisk_Internal");
			VideoCapture.StopRecordingAsyncDelegateField = IL2CPP.ResolveICall<VideoCapture.StopRecordingAsyncDelegate>("UnityEngine.Windows.WebCam.VideoCapture::StopRecordingAsync");
			VideoCapture.GetUnsafePointerToVideoDeviceControllerDelegateField = IL2CPP.ResolveICall<VideoCapture.GetUnsafePointerToVideoDeviceControllerDelegate>("UnityEngine.Windows.WebCam.VideoCapture::GetUnsafePointerToVideoDeviceController");
			VideoCapture.StartVideoMode_Internal_InjectedDelegateField = IL2CPP.ResolveICall<VideoCapture.StartVideoMode_Internal_InjectedDelegate>("UnityEngine.Windows.WebCam.VideoCapture::StartVideoMode_Internal_Injected");
		}

		// Token: 0x060025C6 RID: 9670 RVA: 0x000039F2 File Offset: 0x00001BF2
		public VideoCapture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x060025C7 RID: 9671 RVA: 0x00077780 File Offset: 0x00075980
		// (set) Token: 0x060025C8 RID: 9672 RVA: 0x000777A8 File Offset: 0x000759A8
		public unsafe IntPtr m_NativePtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoCapture.NativeFieldInfoPtr_m_NativePtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoCapture.NativeFieldInfoPtr_m_NativePtr)) = value;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x060025C9 RID: 9673 RVA: 0x000777CC File Offset: 0x000759CC
		// (set) Token: 0x060025CA RID: 9674 RVA: 0x000777EA File Offset: 0x000759EA
		public unsafe static long HR_SUCCESS
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(VideoCapture.NativeFieldInfoPtr_HR_SUCCESS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoCapture.NativeFieldInfoPtr_HR_SUCCESS, (void*)(&value));
			}
		}

		// Token: 0x060025CB RID: 9675 RVA: 0x000777FC File Offset: 0x000759FC
		public static VideoCapture.VideoCaptureResult MakeCaptureResult(VideoCapture.CaptureResultType resultType, long hResult)
		{
			return new VideoCapture.VideoCaptureResult
			{
				resultType = resultType,
				hResult = hResult
			};
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x060025CC RID: 9676 RVA: 0x0000386C File Offset: 0x00001A6C
		public static IEnumerable<Resolution> SupportedResolutions
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060025CD RID: 9677 RVA: 0x00077828 File Offset: 0x00075A28
		public static Il2CppStructArray<Resolution> GetSupportedResolutions_Internal()
		{
			IntPtr intPtr = VideoCapture.GetSupportedResolutions_InternalDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Resolution>>(intPtr2) : null;
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x00077858 File Offset: 0x00075A58
		public static IEnumerable<float> GetSupportedFrameRatesForResolution(Resolution resolution)
		{
			return new float[0];
		}

		// Token: 0x060025CF RID: 9679 RVA: 0x00077874 File Offset: 0x00075A74
		public static Il2CppStructArray<float> GetSupportedFrameRatesForResolution_Internal(int resolutionWidth, int resolutionHeight)
		{
			IntPtr intPtr = VideoCapture.GetSupportedFrameRatesForResolution_InternalDelegateField(resolutionWidth, resolutionHeight);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x060025D0 RID: 9680 RVA: 0x000778AB File Offset: 0x00075AAB
		public bool IsRecording
		{
			get
			{
				return VideoCapture.get_IsRecordingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x060025D1 RID: 9681 RVA: 0x000778C0 File Offset: 0x00075AC0
		public static void CreateAsync(bool showHolograms, VideoCapture.OnVideoCaptureResourceCreatedCallback onCreatedCallback)
		{
			bool flag = onCreatedCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onCreatedCallback");
			}
			VideoCapture.Instantiate_Internal(showHolograms, onCreatedCallback);
		}

		// Token: 0x060025D2 RID: 9682 RVA: 0x000778EC File Offset: 0x00075AEC
		public static void CreateAsync(VideoCapture.OnVideoCaptureResourceCreatedCallback onCreatedCallback)
		{
			bool flag = onCreatedCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onCreatedCallback");
			}
			VideoCapture.Instantiate_Internal(false, onCreatedCallback);
		}

		// Token: 0x060025D3 RID: 9683 RVA: 0x00077916 File Offset: 0x00075B16
		public static void Instantiate_Internal(bool showHolograms, VideoCapture.OnVideoCaptureResourceCreatedCallback onCreatedCallback)
		{
			VideoCapture.Instantiate_InternalDelegateField(showHolograms, IL2CPP.Il2CppObjectBaseToPtr(onCreatedCallback));
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x00077930 File Offset: 0x00075B30
		public void StartVideoModeAsync(CameraParameters setupParams, VideoCapture.AudioState audioState, VideoCapture.OnVideoModeStartedCallback onVideoModeStartedCallback)
		{
			bool flag = onVideoModeStartedCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onVideoModeStartedCallback");
			}
			bool flag2 = setupParams.cameraResolutionWidth == 0 || setupParams.cameraResolutionHeight == 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("setupParams", "The camera resolution must be set to a supported resolution.");
			}
			bool flag3 = setupParams.frameRate == 0f;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("setupParams", "The camera frame rate must be set to a supported recording frame rate.");
			}
			this.StartVideoMode_Internal(setupParams, audioState, onVideoModeStartedCallback);
		}

		// Token: 0x060025D5 RID: 9685 RVA: 0x000779AA File Offset: 0x00075BAA
		public void StartVideoMode_Internal(CameraParameters cameraParameters, VideoCapture.AudioState audioState, VideoCapture.OnVideoModeStartedCallback onVideoModeStartedCallback)
		{
			this.StartVideoMode_Internal_Injected(ref cameraParameters, audioState, onVideoModeStartedCallback);
		}

		// Token: 0x060025D6 RID: 9686 RVA: 0x000779B6 File Offset: 0x00075BB6
		public void StopVideoModeAsync(VideoCapture.OnVideoModeStoppedCallback onVideoModeStoppedCallback)
		{
			VideoCapture.StopVideoModeAsyncDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(onVideoModeStoppedCallback));
		}

		// Token: 0x060025D7 RID: 9687 RVA: 0x000779D4 File Offset: 0x00075BD4
		public void StartRecordingAsync(string filename, VideoCapture.OnStartedRecordingVideoCallback onStartedRecordingVideoCallback)
		{
			bool flag = onStartedRecordingVideoCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onStartedRecordingVideoCallback");
			}
			bool flag2 = string.IsNullOrEmpty(filename);
			if (flag2)
			{
				throw new ArgumentNullException("filename");
			}
			string directoryName = Path.GetDirectoryName(filename);
			bool flag3 = !string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName);
			if (flag3)
			{
				throw new ArgumentException("The specified directory does not exist.", "filename");
			}
			FileInfo fileInfo = new FileInfo(filename);
			bool flag4 = fileInfo.Exists && fileInfo.IsReadOnly;
			if (flag4)
			{
				throw new ArgumentException("Cannot write to the file because it is read-only.", "filename");
			}
			this.StartRecordingVideoToDisk_Internal(fileInfo.FullName, onStartedRecordingVideoCallback);
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x00077A7B File Offset: 0x00075C7B
		public void StartRecordingVideoToDisk_Internal(string filename, VideoCapture.OnStartedRecordingVideoCallback onStartedRecordingVideoCallback)
		{
			VideoCapture.StartRecordingVideoToDisk_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(filename), IL2CPP.Il2CppObjectBaseToPtr(onStartedRecordingVideoCallback));
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x00077A9F File Offset: 0x00075C9F
		public void StopRecordingAsync(VideoCapture.OnStoppedRecordingVideoCallback onStoppedRecordingVideoCallback)
		{
			VideoCapture.StopRecordingAsyncDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(onStoppedRecordingVideoCallback));
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00077ABA File Offset: 0x00075CBA
		public IntPtr GetUnsafePointerToVideoDeviceController()
		{
			return VideoCapture.GetUnsafePointerToVideoDeviceControllerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x00077ACC File Offset: 0x00075CCC
		public void StartVideoMode_Internal_Injected(ref CameraParameters cameraParameters, VideoCapture.AudioState audioState, VideoCapture.OnVideoModeStartedCallback onVideoModeStartedCallback)
		{
			VideoCapture.StartVideoMode_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref cameraParameters, audioState, IL2CPP.Il2CppObjectBaseToPtr(onVideoModeStartedCallback));
		}

		// Token: 0x040016E2 RID: 5858
		private static readonly IntPtr NativeFieldInfoPtr_m_NativePtr;

		// Token: 0x040016E3 RID: 5859
		private static readonly IntPtr NativeFieldInfoPtr_HR_SUCCESS;

		// Token: 0x040016E4 RID: 5860
		private static readonly IntPtr NativeMethodInfoPtr_MakeCaptureResult_Private_Static_VideoCaptureResult_Int64_0;

		// Token: 0x040016E5 RID: 5861
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnCreatedVideoCaptureResourceDelegate_Private_Static_Void_OnVideoCaptureResourceCreatedCallback_IntPtr_0;

		// Token: 0x040016E6 RID: 5862
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnVideoModeStartedDelegate_Private_Static_Void_OnVideoModeStartedCallback_Int64_0;

		// Token: 0x040016E7 RID: 5863
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnVideoModeStoppedDelegate_Private_Static_Void_OnVideoModeStoppedCallback_Int64_0;

		// Token: 0x040016E8 RID: 5864
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnStartedRecordingVideoToDiskDelegate_Private_Static_Void_OnStartedRecordingVideoCallback_Int64_0;

		// Token: 0x040016E9 RID: 5865
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnStoppedRecordingVideoToDiskDelegate_Private_Static_Void_OnStoppedRecordingVideoCallback_Int64_0;

		// Token: 0x040016EA RID: 5866
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040016EB RID: 5867
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Internal_Private_Void_0;

		// Token: 0x040016EC RID: 5868
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040016ED RID: 5869
		private static readonly IntPtr NativeMethodInfoPtr_DisposeThreaded_Internal_Private_Void_0;

		// Token: 0x040016EE RID: 5870
		private static readonly VideoCapture.GetSupportedResolutions_InternalDelegate GetSupportedResolutions_InternalDelegateField;

		// Token: 0x040016EF RID: 5871
		private static readonly VideoCapture.GetSupportedFrameRatesForResolution_InternalDelegate GetSupportedFrameRatesForResolution_InternalDelegateField;

		// Token: 0x040016F0 RID: 5872
		private static readonly VideoCapture.get_IsRecordingDelegate get_IsRecordingDelegateField;

		// Token: 0x040016F1 RID: 5873
		private static readonly VideoCapture.Instantiate_InternalDelegate Instantiate_InternalDelegateField;

		// Token: 0x040016F2 RID: 5874
		private static readonly VideoCapture.StopVideoModeAsyncDelegate StopVideoModeAsyncDelegateField;

		// Token: 0x040016F3 RID: 5875
		private static readonly VideoCapture.StartRecordingVideoToDisk_InternalDelegate StartRecordingVideoToDisk_InternalDelegateField;

		// Token: 0x040016F4 RID: 5876
		private static readonly VideoCapture.StopRecordingAsyncDelegate StopRecordingAsyncDelegateField;

		// Token: 0x040016F5 RID: 5877
		private static readonly VideoCapture.GetUnsafePointerToVideoDeviceControllerDelegate GetUnsafePointerToVideoDeviceControllerDelegateField;

		// Token: 0x040016F6 RID: 5878
		private static readonly VideoCapture.StartVideoMode_Internal_InjectedDelegate StartVideoMode_Internal_InjectedDelegateField;

		// Token: 0x0200070F RID: 1807
		public enum CaptureResultType
		{
			// Token: 0x040016F8 RID: 5880
			Success,
			// Token: 0x040016F9 RID: 5881
			UnknownError
		}

		// Token: 0x02000710 RID: 1808
		[StructLayout(2)]
		public struct VideoCaptureResult
		{
			// Token: 0x060025DC RID: 9692 RVA: 0x00077AF0 File Offset: 0x00075CF0
			// Note: this type is marked as 'beforefieldinit'.
			static VideoCaptureResult()
			{
				Il2CppClassPointerStore<VideoCapture.VideoCaptureResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "VideoCaptureResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoCapture.VideoCaptureResult>.NativeClassPtr);
				VideoCapture.VideoCaptureResult.NativeFieldInfoPtr_resultType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoCapture.VideoCaptureResult>.NativeClassPtr, "resultType");
				VideoCapture.VideoCaptureResult.NativeFieldInfoPtr_hResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoCapture.VideoCaptureResult>.NativeClassPtr, "hResult");
			}

			// Token: 0x060025DD RID: 9693 RVA: 0x00077B43 File Offset: 0x00075D43
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VideoCapture.VideoCaptureResult>.NativeClassPtr, ref this));
			}

			// Token: 0x040016FA RID: 5882
			private static readonly IntPtr NativeFieldInfoPtr_resultType;

			// Token: 0x040016FB RID: 5883
			private static readonly IntPtr NativeFieldInfoPtr_hResult;

			// Token: 0x040016FC RID: 5884
			[FieldOffset(0)]
			public VideoCapture.CaptureResultType resultType;

			// Token: 0x040016FD RID: 5885
			[FieldOffset(8)]
			public long hResult;
		}

		// Token: 0x02000711 RID: 1809
		public sealed class OnVideoCaptureResourceCreatedCallback : MulticastDelegate
		{
			// Token: 0x060025DE RID: 9694 RVA: 0x00077B58 File Offset: 0x00075D58
			[CallerCount(211)]
			[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnVideoCaptureResourceCreatedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoCapture.OnVideoCaptureResourceCreatedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnVideoCaptureResourceCreatedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060025DF RID: 9695 RVA: 0x00077BD0 File Offset: 0x00075DD0
			[CallerCount(0)]
			public unsafe void Invoke(VideoCapture captureObject)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(captureObject);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnVideoCaptureResourceCreatedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCapture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060025E0 RID: 9696 RVA: 0x00077C29 File Offset: 0x00075E29
			// Note: this type is marked as 'beforefieldinit'.
			static OnVideoCaptureResourceCreatedCallback()
			{
				Il2CppClassPointerStore<VideoCapture.OnVideoCaptureResourceCreatedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "OnVideoCaptureResourceCreatedCallback");
				VideoCapture.OnVideoCaptureResourceCreatedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnVideoCaptureResourceCreatedCallback>.NativeClassPtr, 100666087);
				VideoCapture.OnVideoCaptureResourceCreatedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCapture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnVideoCaptureResourceCreatedCallback>.NativeClassPtr, 100666088);
			}

			// Token: 0x060025E1 RID: 9697 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnVideoCaptureResourceCreatedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060025E2 RID: 9698 RVA: 0x00077C67 File Offset: 0x00075E67
			public static implicit operator VideoCapture.OnVideoCaptureResourceCreatedCallback(Action<VideoCapture> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoCapture.OnVideoCaptureResourceCreatedCallback>(A_0);
			}

			// Token: 0x060025E3 RID: 9699 RVA: 0x00077C6F File Offset: 0x00075E6F
			public static VideoCapture.OnVideoCaptureResourceCreatedCallback operator +(VideoCapture.OnVideoCaptureResourceCreatedCallback A_0, VideoCapture.OnVideoCaptureResourceCreatedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoCapture.OnVideoCaptureResourceCreatedCallback>();
			}

			// Token: 0x060025E4 RID: 9700 RVA: 0x00077C7D File Offset: 0x00075E7D
			public static VideoCapture.OnVideoCaptureResourceCreatedCallback operator -(VideoCapture.OnVideoCaptureResourceCreatedCallback A_0, VideoCapture.OnVideoCaptureResourceCreatedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoCapture.OnVideoCaptureResourceCreatedCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016FE RID: 5886
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016FF RID: 5887
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCapture_0;
		}

		// Token: 0x02000712 RID: 1810
		public sealed class OnVideoModeStartedCallback : MulticastDelegate
		{
			// Token: 0x060025E5 RID: 9701 RVA: 0x00077C90 File Offset: 0x00075E90
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnVideoModeStartedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoCapture.OnVideoModeStartedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnVideoModeStartedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060025E6 RID: 9702 RVA: 0x00077D08 File Offset: 0x00075F08
			[CallerCount(0)]
			public unsafe void Invoke(VideoCapture.VideoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnVideoModeStartedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060025E7 RID: 9703 RVA: 0x00077D5C File Offset: 0x00075F5C
			// Note: this type is marked as 'beforefieldinit'.
			static OnVideoModeStartedCallback()
			{
				Il2CppClassPointerStore<VideoCapture.OnVideoModeStartedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "OnVideoModeStartedCallback");
				VideoCapture.OnVideoModeStartedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnVideoModeStartedCallback>.NativeClassPtr, 100666089);
				VideoCapture.OnVideoModeStartedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnVideoModeStartedCallback>.NativeClassPtr, 100666090);
			}

			// Token: 0x060025E8 RID: 9704 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnVideoModeStartedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060025E9 RID: 9705 RVA: 0x00077D9A File Offset: 0x00075F9A
			public static implicit operator VideoCapture.OnVideoModeStartedCallback(Action<VideoCapture.VideoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoCapture.OnVideoModeStartedCallback>(A_0);
			}

			// Token: 0x060025EA RID: 9706 RVA: 0x00077DA2 File Offset: 0x00075FA2
			public static VideoCapture.OnVideoModeStartedCallback operator +(VideoCapture.OnVideoModeStartedCallback A_0, VideoCapture.OnVideoModeStartedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoCapture.OnVideoModeStartedCallback>();
			}

			// Token: 0x060025EB RID: 9707 RVA: 0x00077DB0 File Offset: 0x00075FB0
			public static VideoCapture.OnVideoModeStartedCallback operator -(VideoCapture.OnVideoModeStartedCallback A_0, VideoCapture.OnVideoModeStartedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoCapture.OnVideoModeStartedCallback>();
				}
				return delegate2;
			}

			// Token: 0x04001700 RID: 5888
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001701 RID: 5889
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0;
		}

		// Token: 0x02000713 RID: 1811
		public sealed class OnVideoModeStoppedCallback : MulticastDelegate
		{
			// Token: 0x060025EC RID: 9708 RVA: 0x00077DC4 File Offset: 0x00075FC4
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnVideoModeStoppedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoCapture.OnVideoModeStoppedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnVideoModeStoppedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060025ED RID: 9709 RVA: 0x00077E3C File Offset: 0x0007603C
			[CallerCount(0)]
			public unsafe void Invoke(VideoCapture.VideoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnVideoModeStoppedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060025EE RID: 9710 RVA: 0x00077E90 File Offset: 0x00076090
			// Note: this type is marked as 'beforefieldinit'.
			static OnVideoModeStoppedCallback()
			{
				Il2CppClassPointerStore<VideoCapture.OnVideoModeStoppedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "OnVideoModeStoppedCallback");
				VideoCapture.OnVideoModeStoppedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnVideoModeStoppedCallback>.NativeClassPtr, 100666091);
				VideoCapture.OnVideoModeStoppedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnVideoModeStoppedCallback>.NativeClassPtr, 100666092);
			}

			// Token: 0x060025EF RID: 9711 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnVideoModeStoppedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060025F0 RID: 9712 RVA: 0x00077ECE File Offset: 0x000760CE
			public static implicit operator VideoCapture.OnVideoModeStoppedCallback(Action<VideoCapture.VideoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoCapture.OnVideoModeStoppedCallback>(A_0);
			}

			// Token: 0x060025F1 RID: 9713 RVA: 0x00077ED6 File Offset: 0x000760D6
			public static VideoCapture.OnVideoModeStoppedCallback operator +(VideoCapture.OnVideoModeStoppedCallback A_0, VideoCapture.OnVideoModeStoppedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoCapture.OnVideoModeStoppedCallback>();
			}

			// Token: 0x060025F2 RID: 9714 RVA: 0x00077EE4 File Offset: 0x000760E4
			public static VideoCapture.OnVideoModeStoppedCallback operator -(VideoCapture.OnVideoModeStoppedCallback A_0, VideoCapture.OnVideoModeStoppedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoCapture.OnVideoModeStoppedCallback>();
				}
				return delegate2;
			}

			// Token: 0x04001702 RID: 5890
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001703 RID: 5891
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0;
		}

		// Token: 0x02000714 RID: 1812
		public sealed class OnStartedRecordingVideoCallback : MulticastDelegate
		{
			// Token: 0x060025F3 RID: 9715 RVA: 0x00077EF8 File Offset: 0x000760F8
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnStartedRecordingVideoCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoCapture.OnStartedRecordingVideoCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnStartedRecordingVideoCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060025F4 RID: 9716 RVA: 0x00077F70 File Offset: 0x00076170
			[CallerCount(0)]
			public unsafe void Invoke(VideoCapture.VideoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnStartedRecordingVideoCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060025F5 RID: 9717 RVA: 0x00077FC4 File Offset: 0x000761C4
			// Note: this type is marked as 'beforefieldinit'.
			static OnStartedRecordingVideoCallback()
			{
				Il2CppClassPointerStore<VideoCapture.OnStartedRecordingVideoCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "OnStartedRecordingVideoCallback");
				VideoCapture.OnStartedRecordingVideoCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnStartedRecordingVideoCallback>.NativeClassPtr, 100666093);
				VideoCapture.OnStartedRecordingVideoCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnStartedRecordingVideoCallback>.NativeClassPtr, 100666094);
			}

			// Token: 0x060025F6 RID: 9718 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnStartedRecordingVideoCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060025F7 RID: 9719 RVA: 0x00078002 File Offset: 0x00076202
			public static implicit operator VideoCapture.OnStartedRecordingVideoCallback(Action<VideoCapture.VideoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoCapture.OnStartedRecordingVideoCallback>(A_0);
			}

			// Token: 0x060025F8 RID: 9720 RVA: 0x0007800A File Offset: 0x0007620A
			public static VideoCapture.OnStartedRecordingVideoCallback operator +(VideoCapture.OnStartedRecordingVideoCallback A_0, VideoCapture.OnStartedRecordingVideoCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoCapture.OnStartedRecordingVideoCallback>();
			}

			// Token: 0x060025F9 RID: 9721 RVA: 0x00078018 File Offset: 0x00076218
			public static VideoCapture.OnStartedRecordingVideoCallback operator -(VideoCapture.OnStartedRecordingVideoCallback A_0, VideoCapture.OnStartedRecordingVideoCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoCapture.OnStartedRecordingVideoCallback>();
				}
				return delegate2;
			}

			// Token: 0x04001704 RID: 5892
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001705 RID: 5893
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0;
		}

		// Token: 0x02000715 RID: 1813
		public sealed class OnStoppedRecordingVideoCallback : MulticastDelegate
		{
			// Token: 0x060025FA RID: 9722 RVA: 0x0007802C File Offset: 0x0007622C
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnStoppedRecordingVideoCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoCapture.OnStoppedRecordingVideoCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnStoppedRecordingVideoCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060025FB RID: 9723 RVA: 0x000780A4 File Offset: 0x000762A4
			[CallerCount(0)]
			public unsafe void Invoke(VideoCapture.VideoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoCapture.OnStoppedRecordingVideoCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060025FC RID: 9724 RVA: 0x000780F8 File Offset: 0x000762F8
			// Note: this type is marked as 'beforefieldinit'.
			static OnStoppedRecordingVideoCallback()
			{
				Il2CppClassPointerStore<VideoCapture.OnStoppedRecordingVideoCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoCapture>.NativeClassPtr, "OnStoppedRecordingVideoCallback");
				VideoCapture.OnStoppedRecordingVideoCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnStoppedRecordingVideoCallback>.NativeClassPtr, 100666095);
				VideoCapture.OnStoppedRecordingVideoCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoCapture.OnStoppedRecordingVideoCallback>.NativeClassPtr, 100666096);
			}

			// Token: 0x060025FD RID: 9725 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnStoppedRecordingVideoCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060025FE RID: 9726 RVA: 0x00078136 File Offset: 0x00076336
			public static implicit operator VideoCapture.OnStoppedRecordingVideoCallback(Action<VideoCapture.VideoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<VideoCapture.OnStoppedRecordingVideoCallback>(A_0);
			}

			// Token: 0x060025FF RID: 9727 RVA: 0x0007813E File Offset: 0x0007633E
			public static VideoCapture.OnStoppedRecordingVideoCallback operator +(VideoCapture.OnStoppedRecordingVideoCallback A_0, VideoCapture.OnStoppedRecordingVideoCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<VideoCapture.OnStoppedRecordingVideoCallback>();
			}

			// Token: 0x06002600 RID: 9728 RVA: 0x0007814C File Offset: 0x0007634C
			public static VideoCapture.OnStoppedRecordingVideoCallback operator -(VideoCapture.OnStoppedRecordingVideoCallback A_0, VideoCapture.OnStoppedRecordingVideoCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<VideoCapture.OnStoppedRecordingVideoCallback>();
				}
				return delegate2;
			}

			// Token: 0x04001706 RID: 5894
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04001707 RID: 5895
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_VideoCaptureResult_0;
		}

		// Token: 0x02000716 RID: 1814
		public enum AudioState
		{
			// Token: 0x04001709 RID: 5897
			MicAudio,
			// Token: 0x0400170A RID: 5898
			ApplicationAudio,
			// Token: 0x0400170B RID: 5899
			ApplicationAndMicAudio,
			// Token: 0x0400170C RID: 5900
			None
		}

		// Token: 0x02000717 RID: 1815
		// (Invoke) Token: 0x06002602 RID: 9730
		private delegate IntPtr GetSupportedResolutions_InternalDelegate();

		// Token: 0x02000718 RID: 1816
		// (Invoke) Token: 0x06002604 RID: 9732
		private delegate IntPtr GetSupportedFrameRatesForResolution_InternalDelegate(int resolutionWidth, int resolutionHeight);

		// Token: 0x02000719 RID: 1817
		// (Invoke) Token: 0x06002606 RID: 9734
		private delegate bool get_IsRecordingDelegate(IntPtr @this);

		// Token: 0x0200071A RID: 1818
		// (Invoke) Token: 0x06002608 RID: 9736
		private delegate void Instantiate_InternalDelegate(bool showHolograms, IntPtr onCreatedCallback);

		// Token: 0x0200071B RID: 1819
		// (Invoke) Token: 0x0600260A RID: 9738
		private delegate void StopVideoModeAsyncDelegate(IntPtr @this, IntPtr onVideoModeStoppedCallback);

		// Token: 0x0200071C RID: 1820
		// (Invoke) Token: 0x0600260C RID: 9740
		private delegate void StartRecordingVideoToDisk_InternalDelegate(IntPtr @this, IntPtr filename, IntPtr onStartedRecordingVideoCallback);

		// Token: 0x0200071D RID: 1821
		// (Invoke) Token: 0x0600260E RID: 9742
		private delegate void StopRecordingAsyncDelegate(IntPtr @this, IntPtr onStoppedRecordingVideoCallback);

		// Token: 0x0200071E RID: 1822
		// (Invoke) Token: 0x06002610 RID: 9744
		private delegate IntPtr GetUnsafePointerToVideoDeviceControllerDelegate(IntPtr @this);

		// Token: 0x0200071F RID: 1823
		// (Invoke) Token: 0x06002612 RID: 9746
		private delegate void StartVideoMode_Internal_InjectedDelegate(IntPtr @this, IntPtr cameraParameters, VideoCapture.AudioState audioState, IntPtr onVideoModeStartedCallback);
	}
}
