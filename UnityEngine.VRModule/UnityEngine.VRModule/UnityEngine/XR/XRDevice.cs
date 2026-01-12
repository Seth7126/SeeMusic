using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x02000010 RID: 16
	public static class XRDevice : Object
	{
		// Token: 0x06000036 RID: 54 RVA: 0x000026C0 File Offset: 0x000008C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183801, XrefRangeEnd = 1183803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeDeviceLoaded(string loadedDeviceName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(loadedDeviceName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRDevice.NativeMethodInfoPtr_InvokeDeviceLoaded_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000270C File Offset: 0x0000090C
		// Note: this type is marked as 'beforefieldinit'.
		static XRDevice()
		{
			Il2CppClassPointerStore<XRDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VRModule.dll", "UnityEngine.XR", "XRDevice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRDevice>.NativeClassPtr);
			XRDevice.NativeFieldInfoPtr_deviceLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRDevice>.NativeClassPtr, "deviceLoaded");
			XRDevice.NativeMethodInfoPtr_InvokeDeviceLoaded_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRDevice>.NativeClassPtr, 100663310);
			XRDevice.get_refreshRateDelegateField = IL2CPP.ResolveICall<XRDevice.get_refreshRateDelegate>("UnityEngine.XR.XRDevice::get_refreshRate");
			XRDevice.GetNativePtrDelegateField = IL2CPP.ResolveICall<XRDevice.GetNativePtrDelegate>("UnityEngine.XR.XRDevice::GetNativePtr");
			XRDevice.GetTrackingSpaceTypeDelegateField = IL2CPP.ResolveICall<XRDevice.GetTrackingSpaceTypeDelegate>("UnityEngine.XR.XRDevice::GetTrackingSpaceType");
			XRDevice.SetTrackingSpaceTypeDelegateField = IL2CPP.ResolveICall<XRDevice.SetTrackingSpaceTypeDelegate>("UnityEngine.XR.XRDevice::SetTrackingSpaceType");
			XRDevice.DisableAutoXRCameraTrackingDelegateField = IL2CPP.ResolveICall<XRDevice.DisableAutoXRCameraTrackingDelegate>("UnityEngine.XR.XRDevice::DisableAutoXRCameraTracking");
			XRDevice.UpdateEyeTextureMSAASettingDelegateField = IL2CPP.ResolveICall<XRDevice.UpdateEyeTextureMSAASettingDelegate>("UnityEngine.XR.XRDevice::UpdateEyeTextureMSAASetting");
			XRDevice.get_fovZoomFactorDelegateField = IL2CPP.ResolveICall<XRDevice.get_fovZoomFactorDelegate>("UnityEngine.XR.XRDevice::get_fovZoomFactor");
			XRDevice.set_fovZoomFactorDelegateField = IL2CPP.ResolveICall<XRDevice.set_fovZoomFactorDelegate>("UnityEngine.XR.XRDevice::set_fovZoomFactor");
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000025B0 File Offset: 0x000007B0
		public XRDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000027DC File Offset: 0x000009DC
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002807 File Offset: 0x00000A07
		public unsafe static Action<string> deviceLoaded
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XRDevice.NativeFieldInfoPtr_deviceLoaded, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XRDevice.NativeFieldInfoPtr_deviceLoaded, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000281C File Offset: 0x00000A1C
		public static bool isPresent
		{
			get
			{
				throw new NotSupportedException("XRDevice is Obsolete. Instead, find the active XRDisplaySubsystem and check to see if it is running.");
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002829 File Offset: 0x00000A29
		public static float refreshRate
		{
			get
			{
				return XRDevice.get_refreshRateDelegateField();
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002835 File Offset: 0x00000A35
		public static IntPtr GetNativePtr()
		{
			return XRDevice.GetNativePtrDelegateField();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002841 File Offset: 0x00000A41
		public static TrackingSpaceType GetTrackingSpaceType()
		{
			return XRDevice.GetTrackingSpaceTypeDelegateField();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000284D File Offset: 0x00000A4D
		public static bool SetTrackingSpaceType(TrackingSpaceType trackingSpaceType)
		{
			return XRDevice.SetTrackingSpaceTypeDelegateField(trackingSpaceType);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000285D File Offset: 0x00000A5D
		public static void DisableAutoXRCameraTracking(Camera camera, bool disabled)
		{
			XRDevice.DisableAutoXRCameraTrackingDelegateField(IL2CPP.Il2CppObjectBaseToPtr(camera), disabled);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002876 File Offset: 0x00000A76
		public static void UpdateEyeTextureMSAASetting()
		{
			XRDevice.UpdateEyeTextureMSAASettingDelegateField();
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002882 File Offset: 0x00000A82
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000288E File Offset: 0x00000A8E
		public static float fovZoomFactor
		{
			get
			{
				return XRDevice.get_fovZoomFactorDelegateField();
			}
			set
			{
				XRDevice.set_fovZoomFactorDelegateField(value);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000289E File Offset: 0x00000A9E
		public static void add_deviceLoaded(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000045 RID: 69 RVA: 0x0000289E File Offset: 0x00000A9E
		public static void remove_deviceLoaded(Action<string> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeFieldInfoPtr_deviceLoaded;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_InvokeDeviceLoaded_Private_Static_Void_String_0;

		// Token: 0x04000021 RID: 33
		private static readonly XRDevice.get_refreshRateDelegate get_refreshRateDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly XRDevice.GetNativePtrDelegate GetNativePtrDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly XRDevice.GetTrackingSpaceTypeDelegate GetTrackingSpaceTypeDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly XRDevice.SetTrackingSpaceTypeDelegate SetTrackingSpaceTypeDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly XRDevice.DisableAutoXRCameraTrackingDelegate DisableAutoXRCameraTrackingDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly XRDevice.UpdateEyeTextureMSAASettingDelegate UpdateEyeTextureMSAASettingDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly XRDevice.get_fovZoomFactorDelegate get_fovZoomFactorDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly XRDevice.set_fovZoomFactorDelegate set_fovZoomFactorDelegateField;

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000047 RID: 71
		private delegate float get_refreshRateDelegate();

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000049 RID: 73
		private delegate IntPtr GetNativePtrDelegate();

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600004B RID: 75
		private delegate TrackingSpaceType GetTrackingSpaceTypeDelegate();

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600004D RID: 77
		private delegate bool SetTrackingSpaceTypeDelegate(TrackingSpaceType trackingSpaceType);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600004F RID: 79
		private delegate void DisableAutoXRCameraTrackingDelegate(IntPtr camera, bool disabled);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000051 RID: 81
		private delegate void UpdateEyeTextureMSAASettingDelegate();

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000053 RID: 83
		private delegate float get_fovZoomFactorDelegate();

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x06000055 RID: 85
		private delegate void set_fovZoomFactorDelegate(float value);
	}
}
