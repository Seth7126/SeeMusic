using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.XR
{
	// Token: 0x02000002 RID: 2
	public static class XRSettings : Object
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000025B9 File Offset: 0x000007B9
		public unsafe static bool enabled
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1183761, RefRangeEnd = 1183773, XrefRangeStart = 1183759, XrefRangeEnd = 1183761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				XRSettings.set_enabledDelegateField(value);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
		public unsafe static bool isDeviceActive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183773, XrefRangeEnd = 1183775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_isDeviceActive_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000003 RID: 3 RVA: 0x000020D8 File Offset: 0x000002D8
		// (set) Token: 0x06000004 RID: 4 RVA: 0x0000211C File Offset: 0x0000031C
		public unsafe static float eyeTextureResolutionScale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183775, XrefRangeEnd = 1183777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_eyeTextureResolutionScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1183779, RefRangeEnd = 1183780, XrefRangeStart = 1183777, XrefRangeEnd = 1183779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_set_eyeTextureResolutionScale_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002164 File Offset: 0x00000364
		public unsafe static int eyeTextureWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183780, XrefRangeEnd = 1183782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_eyeTextureWidth_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021A8 File Offset: 0x000003A8
		public unsafe static int eyeTextureHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183782, XrefRangeEnd = 1183784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_eyeTextureHeight_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000021EC File Offset: 0x000003EC
		public unsafe static RenderTextureDescriptor eyeTextureDesc
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183784, XrefRangeEnd = 1183786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_eyeTextureDesc_Public_Static_get_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002230 File Offset: 0x00000430
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002610 File Offset: 0x00000810
		public unsafe static float renderViewportScale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183786, XrefRangeEnd = 1183788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_renderViewportScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = value < 0f || value > 1f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("value", "Render viewport scale should be between 0 and 1.");
				}
				XRSettings.renderViewportScaleInternal = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002274 File Offset: 0x00000474
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000264C File Offset: 0x0000084C
		public unsafe static float renderViewportScaleInternal
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_renderViewportScaleInternal_Internal_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				XRSettings.set_renderViewportScaleInternalDelegateField(value);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022B8 File Offset: 0x000004B8
		public unsafe static string loadedDeviceName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1183790, RefRangeEnd = 1183791, XrefRangeStart = 1183788, XrefRangeEnd = 1183790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_loadedDeviceName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000022F4 File Offset: 0x000004F4
		public unsafe static Il2CppStringArray supportedDevices
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1183793, RefRangeEnd = 1183795, XrefRangeStart = 1183791, XrefRangeEnd = 1183793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_supportedDevices_Public_Static_get_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000233C File Offset: 0x0000053C
		public unsafe static XRSettings.StereoRenderingMode stereoRenderingMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1183797, RefRangeEnd = 1183799, XrefRangeStart = 1183795, XrefRangeEnd = 1183797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_stereoRenderingMode_Public_Static_get_StereoRenderingMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002380 File Offset: 0x00000580
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183799, XrefRangeEnd = 1183801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_eyeTextureDesc_Injected(out RenderTextureDescriptor ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRSettings.NativeMethodInfoPtr_get_eyeTextureDesc_Injected_Private_Static_Void_byref_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023C8 File Offset: 0x000005C8
		// Note: this type is marked as 'beforefieldinit'.
		static XRSettings()
		{
			Il2CppClassPointerStore<XRSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.VRModule.dll", "UnityEngine.XR", "XRSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRSettings>.NativeClassPtr);
			XRSettings.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663297);
			XRSettings.NativeMethodInfoPtr_get_isDeviceActive_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663298);
			XRSettings.NativeMethodInfoPtr_get_eyeTextureResolutionScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663299);
			XRSettings.NativeMethodInfoPtr_set_eyeTextureResolutionScale_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663300);
			XRSettings.NativeMethodInfoPtr_get_eyeTextureWidth_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663301);
			XRSettings.NativeMethodInfoPtr_get_eyeTextureHeight_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663302);
			XRSettings.NativeMethodInfoPtr_get_eyeTextureDesc_Public_Static_get_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663303);
			XRSettings.NativeMethodInfoPtr_get_renderViewportScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663304);
			XRSettings.NativeMethodInfoPtr_get_renderViewportScaleInternal_Internal_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663305);
			XRSettings.NativeMethodInfoPtr_get_loadedDeviceName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663306);
			XRSettings.NativeMethodInfoPtr_get_supportedDevices_Public_Static_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663307);
			XRSettings.NativeMethodInfoPtr_get_stereoRenderingMode_Public_Static_get_StereoRenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663308);
			XRSettings.NativeMethodInfoPtr_get_eyeTextureDesc_Injected_Private_Static_Void_byref_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRSettings>.NativeClassPtr, 100663309);
			XRSettings.set_enabledDelegateField = IL2CPP.ResolveICall<XRSettings.set_enabledDelegate>("UnityEngine.XR.XRSettings::set_enabled");
			XRSettings.get_gameViewRenderModeDelegateField = IL2CPP.ResolveICall<XRSettings.get_gameViewRenderModeDelegate>("UnityEngine.XR.XRSettings::get_gameViewRenderMode");
			XRSettings.set_gameViewRenderModeDelegateField = IL2CPP.ResolveICall<XRSettings.set_gameViewRenderModeDelegate>("UnityEngine.XR.XRSettings::set_gameViewRenderMode");
			XRSettings.get_showDeviceViewDelegateField = IL2CPP.ResolveICall<XRSettings.get_showDeviceViewDelegate>("UnityEngine.XR.XRSettings::get_showDeviceView");
			XRSettings.set_showDeviceViewDelegateField = IL2CPP.ResolveICall<XRSettings.set_showDeviceViewDelegate>("UnityEngine.XR.XRSettings::set_showDeviceView");
			XRSettings.get_deviceEyeTextureDimensionDelegateField = IL2CPP.ResolveICall<XRSettings.get_deviceEyeTextureDimensionDelegate>("UnityEngine.XR.XRSettings::get_deviceEyeTextureDimension");
			XRSettings.set_renderViewportScaleInternalDelegateField = IL2CPP.ResolveICall<XRSettings.set_renderViewportScaleInternalDelegate>("UnityEngine.XR.XRSettings::set_renderViewportScaleInternal");
			XRSettings.get_occlusionMaskScaleDelegateField = IL2CPP.ResolveICall<XRSettings.get_occlusionMaskScaleDelegate>("UnityEngine.XR.XRSettings::get_occlusionMaskScale");
			XRSettings.set_occlusionMaskScaleDelegateField = IL2CPP.ResolveICall<XRSettings.set_occlusionMaskScaleDelegate>("UnityEngine.XR.XRSettings::set_occlusionMaskScale");
			XRSettings.get_useOcclusionMeshDelegateField = IL2CPP.ResolveICall<XRSettings.get_useOcclusionMeshDelegate>("UnityEngine.XR.XRSettings::get_useOcclusionMesh");
			XRSettings.set_useOcclusionMeshDelegateField = IL2CPP.ResolveICall<XRSettings.set_useOcclusionMeshDelegate>("UnityEngine.XR.XRSettings::set_useOcclusionMesh");
			XRSettings.LoadDeviceByNameDelegateField = IL2CPP.ResolveICall<XRSettings.LoadDeviceByNameDelegate>("UnityEngine.XR.XRSettings::LoadDeviceByName");
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000025B0 File Offset: 0x000007B0
		public XRSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000025C9 File Offset: 0x000007C9
		// (set) Token: 0x06000012 RID: 18 RVA: 0x000025D5 File Offset: 0x000007D5
		public static GameViewRenderMode gameViewRenderMode
		{
			get
			{
				return XRSettings.get_gameViewRenderModeDelegateField();
			}
			set
			{
				XRSettings.set_gameViewRenderModeDelegateField(value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000025E5 File Offset: 0x000007E5
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000025F1 File Offset: 0x000007F1
		public static bool showDeviceView
		{
			get
			{
				return XRSettings.get_showDeviceViewDelegateField();
			}
			set
			{
				XRSettings.set_showDeviceViewDelegateField(value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002601 File Offset: 0x00000801
		public static TextureDimension deviceEyeTextureDimension
		{
			get
			{
				return XRSettings.get_deviceEyeTextureDimensionDelegateField();
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000265C File Offset: 0x0000085C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002668 File Offset: 0x00000868
		public static float occlusionMaskScale
		{
			get
			{
				return XRSettings.get_occlusionMaskScaleDelegateField();
			}
			set
			{
				XRSettings.set_occlusionMaskScaleDelegateField(value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002678 File Offset: 0x00000878
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002684 File Offset: 0x00000884
		public static bool useOcclusionMesh
		{
			get
			{
				return XRSettings.get_useOcclusionMeshDelegateField();
			}
			set
			{
				XRSettings.set_useOcclusionMeshDelegateField(value);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002694 File Offset: 0x00000894
		public static void LoadDeviceByName(string deviceName)
		{
			Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(1L);
			il2CppReferenceArray[0] = deviceName;
			XRSettings.LoadDeviceByName(il2CppReferenceArray);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000026A8 File Offset: 0x000008A8
		public static void LoadDeviceByName(Il2CppStringArray prioritizedDeviceNameList)
		{
			XRSettings.LoadDeviceByNameDelegateField(IL2CPP.Il2CppObjectBaseToPtr(prioritizedDeviceNameList));
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeMethodInfoPtr_get_isDeviceActive_Public_Static_get_Boolean_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureResolutionScale_Public_Static_get_Single_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_set_eyeTextureResolutionScale_Public_Static_set_Void_Single_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureWidth_Public_Static_get_Int32_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureHeight_Public_Static_get_Int32_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureDesc_Public_Static_get_RenderTextureDescriptor_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_get_renderViewportScale_Public_Static_get_Single_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeMethodInfoPtr_get_renderViewportScaleInternal_Internal_Static_get_Single_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeMethodInfoPtr_get_loadedDeviceName_Public_Static_get_String_0;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeMethodInfoPtr_get_supportedDevices_Public_Static_get_Il2CppStringArray_0;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_get_stereoRenderingMode_Public_Static_get_StereoRenderingMode_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureDesc_Injected_Private_Static_Void_byref_RenderTextureDescriptor_0;

		// Token: 0x0400000E RID: 14
		private static readonly XRSettings.set_enabledDelegate set_enabledDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly XRSettings.get_gameViewRenderModeDelegate get_gameViewRenderModeDelegateField;

		// Token: 0x04000010 RID: 16
		private static readonly XRSettings.set_gameViewRenderModeDelegate set_gameViewRenderModeDelegateField;

		// Token: 0x04000011 RID: 17
		private static readonly XRSettings.get_showDeviceViewDelegate get_showDeviceViewDelegateField;

		// Token: 0x04000012 RID: 18
		private static readonly XRSettings.set_showDeviceViewDelegate set_showDeviceViewDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly XRSettings.get_deviceEyeTextureDimensionDelegate get_deviceEyeTextureDimensionDelegateField;

		// Token: 0x04000014 RID: 20
		private static readonly XRSettings.set_renderViewportScaleInternalDelegate set_renderViewportScaleInternalDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly XRSettings.get_occlusionMaskScaleDelegate get_occlusionMaskScaleDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly XRSettings.set_occlusionMaskScaleDelegate set_occlusionMaskScaleDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly XRSettings.get_useOcclusionMeshDelegate get_useOcclusionMeshDelegateField;

		// Token: 0x04000018 RID: 24
		private static readonly XRSettings.set_useOcclusionMeshDelegate set_useOcclusionMeshDelegateField;

		// Token: 0x04000019 RID: 25
		private static readonly XRSettings.LoadDeviceByNameDelegate LoadDeviceByNameDelegateField;

		// Token: 0x02000003 RID: 3
		public enum StereoRenderingMode
		{
			// Token: 0x0400001B RID: 27
			MultiPass,
			// Token: 0x0400001C RID: 28
			SinglePass,
			// Token: 0x0400001D RID: 29
			SinglePassInstanced,
			// Token: 0x0400001E RID: 30
			SinglePassMultiview
		}

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x0600001F RID: 31
		private delegate void set_enabledDelegate(bool value);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x06000021 RID: 33
		private delegate GameViewRenderMode get_gameViewRenderModeDelegate();

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x06000023 RID: 35
		private delegate void set_gameViewRenderModeDelegate(GameViewRenderMode value);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000025 RID: 37
		private delegate bool get_showDeviceViewDelegate();

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000027 RID: 39
		private delegate void set_showDeviceViewDelegate(bool value);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000029 RID: 41
		private delegate TextureDimension get_deviceEyeTextureDimensionDelegate();

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x0600002B RID: 43
		private delegate void set_renderViewportScaleInternalDelegate(float value);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600002D RID: 45
		private delegate float get_occlusionMaskScaleDelegate();

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600002F RID: 47
		private delegate void set_occlusionMaskScaleDelegate(float value);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000031 RID: 49
		private delegate bool get_useOcclusionMeshDelegate();

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000033 RID: 51
		private delegate void set_useOcclusionMeshDelegate(bool value);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000035 RID: 53
		private delegate void LoadDeviceByNameDelegate(IntPtr prioritizedDeviceNameList);
	}
}
