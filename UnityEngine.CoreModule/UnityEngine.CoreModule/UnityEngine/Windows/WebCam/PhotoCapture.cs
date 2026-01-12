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
	// Token: 0x020006F9 RID: 1785
	public class PhotoCapture : Object
	{
		// Token: 0x0600253C RID: 9532 RVA: 0x00075C14 File Offset: 0x00073E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837061, XrefRangeEnd = 837063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PhotoCapture.PhotoCaptureResult MakeCaptureResult(long hResult)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hResult;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_MakeCaptureResult_Private_Static_PhotoCaptureResult_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x00075C68 File Offset: 0x00073E68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837063, XrefRangeEnd = 837070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnCreatedResourceDelegate(PhotoCapture.OnCaptureResourceCreatedCallback callback, IntPtr nativePtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nativePtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_InvokeOnCreatedResourceDelegate_Private_Static_Void_OnCaptureResourceCreatedCallback_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x00075CC8 File Offset: 0x00073EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837070, XrefRangeEnd = 837072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnPhotoModeStartedDelegate(PhotoCapture.OnPhotoModeStartedCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_InvokeOnPhotoModeStartedDelegate_Private_Static_Void_OnPhotoModeStartedCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x00075D28 File Offset: 0x00073F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnPhotoModeStoppedDelegate(PhotoCapture.OnPhotoModeStoppedCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_InvokeOnPhotoModeStoppedDelegate_Private_Static_Void_OnPhotoModeStoppedCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x00075D88 File Offset: 0x00073F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnCapturedPhotoToDiskDelegate(PhotoCapture.OnCapturedToDiskCallback callback, long hResult)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_InvokeOnCapturedPhotoToDiskDelegate_Private_Static_Void_OnCapturedToDiskCallback_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x00075DE8 File Offset: 0x00073FE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837072, XrefRangeEnd = 837091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnCapturedPhotoToMemoryDelegate(PhotoCapture.OnCapturedToMemoryCallback callback, long hResult, IntPtr photoCaptureFramePtr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hResult;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref photoCaptureFramePtr;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_InvokeOnCapturedPhotoToMemoryDelegate_Private_Static_Void_OnCapturedToMemoryCallback_Int64_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x00075E58 File Offset: 0x00074058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837091, XrefRangeEnd = 837101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002543 RID: 9539 RVA: 0x00075E9C File Offset: 0x0007409C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837101, XrefRangeEnd = 837103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose_Internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_Dispose_Internal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002544 RID: 9540 RVA: 0x00075EE0 File Offset: 0x000740E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837103, XrefRangeEnd = 837112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PhotoCapture.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00075F30 File Offset: 0x00074130
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837112, XrefRangeEnd = 837114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeThreaded_Internal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.NativeMethodInfoPtr_DisposeThreaded_Internal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x00075F74 File Offset: 0x00074174
		// Note: this type is marked as 'beforefieldinit'.
		static PhotoCapture()
		{
			Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Windows.WebCam", "PhotoCapture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr);
			PhotoCapture.NativeFieldInfoPtr_m_NativePtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "m_NativePtr");
			PhotoCapture.NativeFieldInfoPtr_HR_SUCCESS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "HR_SUCCESS");
			PhotoCapture.NativeMethodInfoPtr_MakeCaptureResult_Private_Static_PhotoCaptureResult_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666043);
			PhotoCapture.NativeMethodInfoPtr_InvokeOnCreatedResourceDelegate_Private_Static_Void_OnCaptureResourceCreatedCallback_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666044);
			PhotoCapture.NativeMethodInfoPtr_InvokeOnPhotoModeStartedDelegate_Private_Static_Void_OnPhotoModeStartedCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666046);
			PhotoCapture.NativeMethodInfoPtr_InvokeOnPhotoModeStoppedDelegate_Private_Static_Void_OnPhotoModeStoppedCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666047);
			PhotoCapture.NativeMethodInfoPtr_InvokeOnCapturedPhotoToDiskDelegate_Private_Static_Void_OnCapturedToDiskCallback_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666048);
			PhotoCapture.NativeMethodInfoPtr_InvokeOnCapturedPhotoToMemoryDelegate_Private_Static_Void_OnCapturedToMemoryCallback_Int64_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666049);
			PhotoCapture.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666050);
			PhotoCapture.NativeMethodInfoPtr_Dispose_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666051);
			PhotoCapture.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666052);
			PhotoCapture.NativeMethodInfoPtr_DisposeThreaded_Internal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, 100666053);
			PhotoCapture.GetSupportedResolutions_InternalDelegateField = IL2CPP.ResolveICall<PhotoCapture.GetSupportedResolutions_InternalDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::GetSupportedResolutions_Internal");
			PhotoCapture.Instantiate_InternalDelegateField = IL2CPP.ResolveICall<PhotoCapture.Instantiate_InternalDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::Instantiate_Internal");
			PhotoCapture.StopPhotoModeAsyncDelegateField = IL2CPP.ResolveICall<PhotoCapture.StopPhotoModeAsyncDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::StopPhotoModeAsync");
			PhotoCapture.CapturePhotoToDisk_InternalDelegateField = IL2CPP.ResolveICall<PhotoCapture.CapturePhotoToDisk_InternalDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::CapturePhotoToDisk_Internal");
			PhotoCapture.CapturePhotoToMemory_InternalDelegateField = IL2CPP.ResolveICall<PhotoCapture.CapturePhotoToMemory_InternalDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::CapturePhotoToMemory_Internal");
			PhotoCapture.GetUnsafePointerToVideoDeviceControllerDelegateField = IL2CPP.ResolveICall<PhotoCapture.GetUnsafePointerToVideoDeviceControllerDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::GetUnsafePointerToVideoDeviceController");
			PhotoCapture.StartPhotoMode_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhotoCapture.StartPhotoMode_Internal_InjectedDelegate>("UnityEngine.Windows.WebCam.PhotoCapture::StartPhotoMode_Internal_Injected");
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PhotoCapture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06002548 RID: 9544 RVA: 0x00076100 File Offset: 0x00074300
		// (set) Token: 0x06002549 RID: 9545 RVA: 0x00076128 File Offset: 0x00074328
		public unsafe IntPtr m_NativePtr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCapture.NativeFieldInfoPtr_m_NativePtr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhotoCapture.NativeFieldInfoPtr_m_NativePtr)) = value;
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x0007614C File Offset: 0x0007434C
		// (set) Token: 0x0600254B RID: 9547 RVA: 0x0007616A File Offset: 0x0007436A
		public unsafe static long HR_SUCCESS
		{
			get
			{
				long num;
				IL2CPP.il2cpp_field_static_get_value(PhotoCapture.NativeFieldInfoPtr_HR_SUCCESS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PhotoCapture.NativeFieldInfoPtr_HR_SUCCESS, (void*)(&value));
			}
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x0007617C File Offset: 0x0007437C
		public static PhotoCapture.PhotoCaptureResult MakeCaptureResult(PhotoCapture.CaptureResultType resultType, long hResult)
		{
			return new PhotoCapture.PhotoCaptureResult
			{
				resultType = resultType,
				hResult = hResult
			};
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x0000386C File Offset: 0x00001A6C
		public static IEnumerable<Resolution> SupportedResolutions
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x000761A8 File Offset: 0x000743A8
		public static Il2CppStructArray<Resolution> GetSupportedResolutions_Internal()
		{
			IntPtr intPtr = PhotoCapture.GetSupportedResolutions_InternalDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Resolution>>(intPtr2) : null;
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x000761D8 File Offset: 0x000743D8
		public static void CreateAsync(bool showHolograms, PhotoCapture.OnCaptureResourceCreatedCallback onCreatedCallback)
		{
			bool flag = onCreatedCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onCreatedCallback");
			}
			PhotoCapture.Instantiate_Internal(showHolograms, onCreatedCallback);
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x00076204 File Offset: 0x00074404
		public static void CreateAsync(PhotoCapture.OnCaptureResourceCreatedCallback onCreatedCallback)
		{
			bool flag = onCreatedCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onCreatedCallback");
			}
			PhotoCapture.Instantiate_Internal(false, onCreatedCallback);
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x0007622E File Offset: 0x0007442E
		public static IntPtr Instantiate_Internal(bool showHolograms, PhotoCapture.OnCaptureResourceCreatedCallback onCreatedCallback)
		{
			return PhotoCapture.Instantiate_InternalDelegateField(showHolograms, IL2CPP.Il2CppObjectBaseToPtr(onCreatedCallback));
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x00076248 File Offset: 0x00074448
		public void StartPhotoModeAsync(CameraParameters setupParams, PhotoCapture.OnPhotoModeStartedCallback onPhotoModeStartedCallback)
		{
			bool flag = onPhotoModeStartedCallback == null;
			if (flag)
			{
				throw new ArgumentException("onPhotoModeStartedCallback");
			}
			bool flag2 = setupParams.cameraResolutionWidth == 0 || setupParams.cameraResolutionHeight == 0;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("setupParams", "The camera resolution must be set to a supported resolution.");
			}
			this.StartPhotoMode_Internal(setupParams, onPhotoModeStartedCallback);
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x0007629E File Offset: 0x0007449E
		public void StartPhotoMode_Internal(CameraParameters setupParams, PhotoCapture.OnPhotoModeStartedCallback onPhotoModeStartedCallback)
		{
			this.StartPhotoMode_Internal_Injected(ref setupParams, onPhotoModeStartedCallback);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x000762A9 File Offset: 0x000744A9
		public void StopPhotoModeAsync(PhotoCapture.OnPhotoModeStoppedCallback onPhotoModeStoppedCallback)
		{
			PhotoCapture.StopPhotoModeAsyncDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(onPhotoModeStoppedCallback));
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x000762C4 File Offset: 0x000744C4
		public void TakePhotoAsync(string filename, PhotoCaptureFileOutputFormat fileOutputFormat, PhotoCapture.OnCapturedToDiskCallback onCapturedPhotoToDiskCallback)
		{
			bool flag = onCapturedPhotoToDiskCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onCapturedPhotoToDiskCallback");
			}
			bool flag2 = string.IsNullOrEmpty(filename);
			if (flag2)
			{
				throw new ArgumentNullException("filename");
			}
			filename = filename.Replace("/", "\\");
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
			this.CapturePhotoToDisk_Internal(filename, fileOutputFormat, onCapturedPhotoToDiskCallback);
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x00076379 File Offset: 0x00074579
		public void CapturePhotoToDisk_Internal(string filename, PhotoCaptureFileOutputFormat fileOutputFormat, PhotoCapture.OnCapturedToDiskCallback onCapturedPhotoToDiskCallback)
		{
			PhotoCapture.CapturePhotoToDisk_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(filename), fileOutputFormat, IL2CPP.Il2CppObjectBaseToPtr(onCapturedPhotoToDiskCallback));
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x000763A4 File Offset: 0x000745A4
		public void TakePhotoAsync(PhotoCapture.OnCapturedToMemoryCallback onCapturedPhotoToMemoryCallback)
		{
			bool flag = onCapturedPhotoToMemoryCallback == null;
			if (flag)
			{
				throw new ArgumentNullException("onCapturedPhotoToMemoryCallback");
			}
			this.CapturePhotoToMemory_Internal(onCapturedPhotoToMemoryCallback);
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x000763CE File Offset: 0x000745CE
		public void CapturePhotoToMemory_Internal(PhotoCapture.OnCapturedToMemoryCallback onCapturedPhotoToMemoryCallback)
		{
			PhotoCapture.CapturePhotoToMemory_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(onCapturedPhotoToMemoryCallback));
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x000763E9 File Offset: 0x000745E9
		public IntPtr GetUnsafePointerToVideoDeviceController()
		{
			return PhotoCapture.GetUnsafePointerToVideoDeviceControllerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x000763FB File Offset: 0x000745FB
		public void StartPhotoMode_Internal_Injected(ref CameraParameters setupParams, PhotoCapture.OnPhotoModeStartedCallback onPhotoModeStartedCallback)
		{
			PhotoCapture.StartPhotoMode_Internal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref setupParams, IL2CPP.Il2CppObjectBaseToPtr(onPhotoModeStartedCallback));
		}

		// Token: 0x040016AA RID: 5802
		private static readonly IntPtr NativeFieldInfoPtr_m_NativePtr;

		// Token: 0x040016AB RID: 5803
		private static readonly IntPtr NativeFieldInfoPtr_HR_SUCCESS;

		// Token: 0x040016AC RID: 5804
		private static readonly IntPtr NativeMethodInfoPtr_MakeCaptureResult_Private_Static_PhotoCaptureResult_Int64_0;

		// Token: 0x040016AD RID: 5805
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnCreatedResourceDelegate_Private_Static_Void_OnCaptureResourceCreatedCallback_IntPtr_0;

		// Token: 0x040016AE RID: 5806
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnPhotoModeStartedDelegate_Private_Static_Void_OnPhotoModeStartedCallback_Int64_0;

		// Token: 0x040016AF RID: 5807
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnPhotoModeStoppedDelegate_Private_Static_Void_OnPhotoModeStoppedCallback_Int64_0;

		// Token: 0x040016B0 RID: 5808
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnCapturedPhotoToDiskDelegate_Private_Static_Void_OnCapturedToDiskCallback_Int64_0;

		// Token: 0x040016B1 RID: 5809
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnCapturedPhotoToMemoryDelegate_Private_Static_Void_OnCapturedToMemoryCallback_Int64_IntPtr_0;

		// Token: 0x040016B2 RID: 5810
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040016B3 RID: 5811
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Internal_Private_Void_0;

		// Token: 0x040016B4 RID: 5812
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040016B5 RID: 5813
		private static readonly IntPtr NativeMethodInfoPtr_DisposeThreaded_Internal_Private_Void_0;

		// Token: 0x040016B6 RID: 5814
		private static readonly PhotoCapture.GetSupportedResolutions_InternalDelegate GetSupportedResolutions_InternalDelegateField;

		// Token: 0x040016B7 RID: 5815
		private static readonly PhotoCapture.Instantiate_InternalDelegate Instantiate_InternalDelegateField;

		// Token: 0x040016B8 RID: 5816
		private static readonly PhotoCapture.StopPhotoModeAsyncDelegate StopPhotoModeAsyncDelegateField;

		// Token: 0x040016B9 RID: 5817
		private static readonly PhotoCapture.CapturePhotoToDisk_InternalDelegate CapturePhotoToDisk_InternalDelegateField;

		// Token: 0x040016BA RID: 5818
		private static readonly PhotoCapture.CapturePhotoToMemory_InternalDelegate CapturePhotoToMemory_InternalDelegateField;

		// Token: 0x040016BB RID: 5819
		private static readonly PhotoCapture.GetUnsafePointerToVideoDeviceControllerDelegate GetUnsafePointerToVideoDeviceControllerDelegateField;

		// Token: 0x040016BC RID: 5820
		private static readonly PhotoCapture.StartPhotoMode_Internal_InjectedDelegate StartPhotoMode_Internal_InjectedDelegateField;

		// Token: 0x020006FA RID: 1786
		public enum CaptureResultType
		{
			// Token: 0x040016BE RID: 5822
			Success,
			// Token: 0x040016BF RID: 5823
			UnknownError
		}

		// Token: 0x020006FB RID: 1787
		[StructLayout(2)]
		public struct PhotoCaptureResult
		{
			// Token: 0x0600255B RID: 9563 RVA: 0x0007641C File Offset: 0x0007461C
			// Note: this type is marked as 'beforefieldinit'.
			static PhotoCaptureResult()
			{
				Il2CppClassPointerStore<PhotoCapture.PhotoCaptureResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "PhotoCaptureResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhotoCapture.PhotoCaptureResult>.NativeClassPtr);
				PhotoCapture.PhotoCaptureResult.NativeFieldInfoPtr_resultType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCapture.PhotoCaptureResult>.NativeClassPtr, "resultType");
				PhotoCapture.PhotoCaptureResult.NativeFieldInfoPtr_hResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhotoCapture.PhotoCaptureResult>.NativeClassPtr, "hResult");
			}

			// Token: 0x0600255C RID: 9564 RVA: 0x0007646F File Offset: 0x0007466F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PhotoCapture.PhotoCaptureResult>.NativeClassPtr, ref this));
			}

			// Token: 0x040016C0 RID: 5824
			private static readonly IntPtr NativeFieldInfoPtr_resultType;

			// Token: 0x040016C1 RID: 5825
			private static readonly IntPtr NativeFieldInfoPtr_hResult;

			// Token: 0x040016C2 RID: 5826
			[FieldOffset(0)]
			public PhotoCapture.CaptureResultType resultType;

			// Token: 0x040016C3 RID: 5827
			[FieldOffset(8)]
			public long hResult;
		}

		// Token: 0x020006FC RID: 1788
		public sealed class OnCaptureResourceCreatedCallback : MulticastDelegate
		{
			// Token: 0x0600255D RID: 9565 RVA: 0x00076484 File Offset: 0x00074684
			[CallerCount(211)]
			[CachedScanResults(RefRangeStart = 517554, RefRangeEnd = 517765, XrefRangeStart = 517554, XrefRangeEnd = 517765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnCaptureResourceCreatedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhotoCapture.OnCaptureResourceCreatedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnCaptureResourceCreatedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600255E RID: 9566 RVA: 0x000764FC File Offset: 0x000746FC
			[CallerCount(0)]
			public unsafe void Invoke(PhotoCapture captureObject)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(captureObject);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnCaptureResourceCreatedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCapture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600255F RID: 9567 RVA: 0x00076555 File Offset: 0x00074755
			// Note: this type is marked as 'beforefieldinit'.
			static OnCaptureResourceCreatedCallback()
			{
				Il2CppClassPointerStore<PhotoCapture.OnCaptureResourceCreatedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "OnCaptureResourceCreatedCallback");
				PhotoCapture.OnCaptureResourceCreatedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnCaptureResourceCreatedCallback>.NativeClassPtr, 100666054);
				PhotoCapture.OnCaptureResourceCreatedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCapture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnCaptureResourceCreatedCallback>.NativeClassPtr, 100666055);
			}

			// Token: 0x06002560 RID: 9568 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnCaptureResourceCreatedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002561 RID: 9569 RVA: 0x00076593 File Offset: 0x00074793
			public static implicit operator PhotoCapture.OnCaptureResourceCreatedCallback(Action<PhotoCapture> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhotoCapture.OnCaptureResourceCreatedCallback>(A_0);
			}

			// Token: 0x06002562 RID: 9570 RVA: 0x0007659B File Offset: 0x0007479B
			public static PhotoCapture.OnCaptureResourceCreatedCallback operator +(PhotoCapture.OnCaptureResourceCreatedCallback A_0, PhotoCapture.OnCaptureResourceCreatedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhotoCapture.OnCaptureResourceCreatedCallback>();
			}

			// Token: 0x06002563 RID: 9571 RVA: 0x000765A9 File Offset: 0x000747A9
			public static PhotoCapture.OnCaptureResourceCreatedCallback operator -(PhotoCapture.OnCaptureResourceCreatedCallback A_0, PhotoCapture.OnCaptureResourceCreatedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhotoCapture.OnCaptureResourceCreatedCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016C4 RID: 5828
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016C5 RID: 5829
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCapture_0;
		}

		// Token: 0x020006FD RID: 1789
		public sealed class OnPhotoModeStartedCallback : MulticastDelegate
		{
			// Token: 0x06002564 RID: 9572 RVA: 0x000765BC File Offset: 0x000747BC
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPhotoModeStartedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStartedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnPhotoModeStartedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002565 RID: 9573 RVA: 0x00076634 File Offset: 0x00074834
			[CallerCount(0)]
			public unsafe void Invoke(PhotoCapture.PhotoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnPhotoModeStartedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002566 RID: 9574 RVA: 0x00076688 File Offset: 0x00074888
			// Note: this type is marked as 'beforefieldinit'.
			static OnPhotoModeStartedCallback()
			{
				Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStartedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "OnPhotoModeStartedCallback");
				PhotoCapture.OnPhotoModeStartedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStartedCallback>.NativeClassPtr, 100666056);
				PhotoCapture.OnPhotoModeStartedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStartedCallback>.NativeClassPtr, 100666057);
			}

			// Token: 0x06002567 RID: 9575 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnPhotoModeStartedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002568 RID: 9576 RVA: 0x000766C6 File Offset: 0x000748C6
			public static implicit operator PhotoCapture.OnPhotoModeStartedCallback(Action<PhotoCapture.PhotoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhotoCapture.OnPhotoModeStartedCallback>(A_0);
			}

			// Token: 0x06002569 RID: 9577 RVA: 0x000766CE File Offset: 0x000748CE
			public static PhotoCapture.OnPhotoModeStartedCallback operator +(PhotoCapture.OnPhotoModeStartedCallback A_0, PhotoCapture.OnPhotoModeStartedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhotoCapture.OnPhotoModeStartedCallback>();
			}

			// Token: 0x0600256A RID: 9578 RVA: 0x000766DC File Offset: 0x000748DC
			public static PhotoCapture.OnPhotoModeStartedCallback operator -(PhotoCapture.OnPhotoModeStartedCallback A_0, PhotoCapture.OnPhotoModeStartedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhotoCapture.OnPhotoModeStartedCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016C6 RID: 5830
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016C7 RID: 5831
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0;
		}

		// Token: 0x020006FE RID: 1790
		public sealed class OnPhotoModeStoppedCallback : MulticastDelegate
		{
			// Token: 0x0600256B RID: 9579 RVA: 0x000766F0 File Offset: 0x000748F0
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnPhotoModeStoppedCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStoppedCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnPhotoModeStoppedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600256C RID: 9580 RVA: 0x00076768 File Offset: 0x00074968
			[CallerCount(0)]
			public unsafe void Invoke(PhotoCapture.PhotoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnPhotoModeStoppedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600256D RID: 9581 RVA: 0x000767BC File Offset: 0x000749BC
			// Note: this type is marked as 'beforefieldinit'.
			static OnPhotoModeStoppedCallback()
			{
				Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStoppedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "OnPhotoModeStoppedCallback");
				PhotoCapture.OnPhotoModeStoppedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStoppedCallback>.NativeClassPtr, 100666058);
				PhotoCapture.OnPhotoModeStoppedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnPhotoModeStoppedCallback>.NativeClassPtr, 100666059);
			}

			// Token: 0x0600256E RID: 9582 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnPhotoModeStoppedCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600256F RID: 9583 RVA: 0x000767FA File Offset: 0x000749FA
			public static implicit operator PhotoCapture.OnPhotoModeStoppedCallback(Action<PhotoCapture.PhotoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhotoCapture.OnPhotoModeStoppedCallback>(A_0);
			}

			// Token: 0x06002570 RID: 9584 RVA: 0x00076802 File Offset: 0x00074A02
			public static PhotoCapture.OnPhotoModeStoppedCallback operator +(PhotoCapture.OnPhotoModeStoppedCallback A_0, PhotoCapture.OnPhotoModeStoppedCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhotoCapture.OnPhotoModeStoppedCallback>();
			}

			// Token: 0x06002571 RID: 9585 RVA: 0x00076810 File Offset: 0x00074A10
			public static PhotoCapture.OnPhotoModeStoppedCallback operator -(PhotoCapture.OnPhotoModeStoppedCallback A_0, PhotoCapture.OnPhotoModeStoppedCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhotoCapture.OnPhotoModeStoppedCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016C8 RID: 5832
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016C9 RID: 5833
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0;
		}

		// Token: 0x020006FF RID: 1791
		public sealed class OnCapturedToDiskCallback : MulticastDelegate
		{
			// Token: 0x06002572 RID: 9586 RVA: 0x00076824 File Offset: 0x00074A24
			[CallerCount(106)]
			[CachedScanResults(RefRangeStart = 319491, RefRangeEnd = 319597, XrefRangeStart = 319491, XrefRangeEnd = 319597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnCapturedToDiskCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhotoCapture.OnCapturedToDiskCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnCapturedToDiskCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002573 RID: 9587 RVA: 0x0007689C File Offset: 0x00074A9C
			[CallerCount(0)]
			public unsafe void Invoke(PhotoCapture.PhotoCaptureResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnCapturedToDiskCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002574 RID: 9588 RVA: 0x000768F0 File Offset: 0x00074AF0
			// Note: this type is marked as 'beforefieldinit'.
			static OnCapturedToDiskCallback()
			{
				Il2CppClassPointerStore<PhotoCapture.OnCapturedToDiskCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "OnCapturedToDiskCallback");
				PhotoCapture.OnCapturedToDiskCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnCapturedToDiskCallback>.NativeClassPtr, 100666060);
				PhotoCapture.OnCapturedToDiskCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnCapturedToDiskCallback>.NativeClassPtr, 100666061);
			}

			// Token: 0x06002575 RID: 9589 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnCapturedToDiskCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002576 RID: 9590 RVA: 0x0007692E File Offset: 0x00074B2E
			public static implicit operator PhotoCapture.OnCapturedToDiskCallback(Action<PhotoCapture.PhotoCaptureResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhotoCapture.OnCapturedToDiskCallback>(A_0);
			}

			// Token: 0x06002577 RID: 9591 RVA: 0x00076936 File Offset: 0x00074B36
			public static PhotoCapture.OnCapturedToDiskCallback operator +(PhotoCapture.OnCapturedToDiskCallback A_0, PhotoCapture.OnCapturedToDiskCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhotoCapture.OnCapturedToDiskCallback>();
			}

			// Token: 0x06002578 RID: 9592 RVA: 0x00076944 File Offset: 0x00074B44
			public static PhotoCapture.OnCapturedToDiskCallback operator -(PhotoCapture.OnCapturedToDiskCallback A_0, PhotoCapture.OnCapturedToDiskCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhotoCapture.OnCapturedToDiskCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016CA RID: 5834
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016CB RID: 5835
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_0;
		}

		// Token: 0x02000700 RID: 1792
		public sealed class OnCapturedToMemoryCallback : MulticastDelegate
		{
			// Token: 0x06002579 RID: 9593 RVA: 0x00076958 File Offset: 0x00074B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 837055, XrefRangeEnd = 837061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnCapturedToMemoryCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhotoCapture.OnCapturedToMemoryCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnCapturedToMemoryCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600257A RID: 9594 RVA: 0x000769D0 File Offset: 0x00074BD0
			[CallerCount(0)]
			public unsafe void Invoke(PhotoCapture.PhotoCaptureResult result, PhotoCaptureFrame photoCaptureFrame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(photoCaptureFrame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhotoCapture.OnCapturedToMemoryCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_PhotoCaptureFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600257B RID: 9595 RVA: 0x00076A3C File Offset: 0x00074C3C
			// Note: this type is marked as 'beforefieldinit'.
			static OnCapturedToMemoryCallback()
			{
				Il2CppClassPointerStore<PhotoCapture.OnCapturedToMemoryCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhotoCapture>.NativeClassPtr, "OnCapturedToMemoryCallback");
				PhotoCapture.OnCapturedToMemoryCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnCapturedToMemoryCallback>.NativeClassPtr, 100666062);
				PhotoCapture.OnCapturedToMemoryCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_PhotoCaptureFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhotoCapture.OnCapturedToMemoryCallback>.NativeClassPtr, 100666063);
			}

			// Token: 0x0600257C RID: 9596 RVA: 0x00004D24 File Offset: 0x00002F24
			public OnCapturedToMemoryCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600257D RID: 9597 RVA: 0x00076A7A File Offset: 0x00074C7A
			public static implicit operator PhotoCapture.OnCapturedToMemoryCallback(Action<PhotoCapture.PhotoCaptureResult, PhotoCaptureFrame> A_0)
			{
				return DelegateSupport.ConvertDelegate<PhotoCapture.OnCapturedToMemoryCallback>(A_0);
			}

			// Token: 0x0600257E RID: 9598 RVA: 0x00076A82 File Offset: 0x00074C82
			public static PhotoCapture.OnCapturedToMemoryCallback operator +(PhotoCapture.OnCapturedToMemoryCallback A_0, PhotoCapture.OnCapturedToMemoryCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<PhotoCapture.OnCapturedToMemoryCallback>();
			}

			// Token: 0x0600257F RID: 9599 RVA: 0x00076A90 File Offset: 0x00074C90
			public static PhotoCapture.OnCapturedToMemoryCallback operator -(PhotoCapture.OnCapturedToMemoryCallback A_0, PhotoCapture.OnCapturedToMemoryCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<PhotoCapture.OnCapturedToMemoryCallback>();
				}
				return delegate2;
			}

			// Token: 0x040016CC RID: 5836
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040016CD RID: 5837
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PhotoCaptureResult_PhotoCaptureFrame_0;
		}

		// Token: 0x02000701 RID: 1793
		// (Invoke) Token: 0x06002581 RID: 9601
		private delegate IntPtr GetSupportedResolutions_InternalDelegate();

		// Token: 0x02000702 RID: 1794
		// (Invoke) Token: 0x06002583 RID: 9603
		private delegate IntPtr Instantiate_InternalDelegate(bool showHolograms, IntPtr onCreatedCallback);

		// Token: 0x02000703 RID: 1795
		// (Invoke) Token: 0x06002585 RID: 9605
		private delegate void StopPhotoModeAsyncDelegate(IntPtr @this, IntPtr onPhotoModeStoppedCallback);

		// Token: 0x02000704 RID: 1796
		// (Invoke) Token: 0x06002587 RID: 9607
		private delegate void CapturePhotoToDisk_InternalDelegate(IntPtr @this, IntPtr filename, PhotoCaptureFileOutputFormat fileOutputFormat, IntPtr onCapturedPhotoToDiskCallback);

		// Token: 0x02000705 RID: 1797
		// (Invoke) Token: 0x06002589 RID: 9609
		private delegate void CapturePhotoToMemory_InternalDelegate(IntPtr @this, IntPtr onCapturedPhotoToMemoryCallback);

		// Token: 0x02000706 RID: 1798
		// (Invoke) Token: 0x0600258B RID: 9611
		private delegate IntPtr GetUnsafePointerToVideoDeviceControllerDelegate(IntPtr @this);

		// Token: 0x02000707 RID: 1799
		// (Invoke) Token: 0x0600258D RID: 9613
		private delegate void StartPhotoMode_Internal_InjectedDelegate(IntPtr @this, IntPtr setupParams, IntPtr onPhotoModeStartedCallback);
	}
}
