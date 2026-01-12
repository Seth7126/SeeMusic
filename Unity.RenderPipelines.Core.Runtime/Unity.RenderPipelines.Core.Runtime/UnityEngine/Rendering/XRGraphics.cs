using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000C3 RID: 195
	[Serializable]
	public class XRGraphics : Object
	{
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x0002C724 File Offset: 0x0002A924
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x0002C768 File Offset: 0x0002A968
		public unsafe static float eyeTextureResolutionScale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929151, XrefRangeEnd = 929152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_eyeTextureResolutionScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929152, XrefRangeEnd = 929157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_set_eyeTextureResolutionScale_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x0002C7B0 File Offset: 0x0002A9B0
		public unsafe static float renderViewportScale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929157, XrefRangeEnd = 929158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_renderViewportScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0002C7F4 File Offset: 0x0002A9F4
		public unsafe static bool enabled
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 929159, RefRangeEnd = 929160, XrefRangeStart = 929158, XrefRangeEnd = 929159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x0002C838 File Offset: 0x0002AA38
		public unsafe static bool isDeviceActive
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929160, XrefRangeEnd = 929161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_isDeviceActive_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x0002C87C File Offset: 0x0002AA7C
		public unsafe static string loadedDeviceName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929161, XrefRangeEnd = 929164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_loadedDeviceName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x0002C8B8 File Offset: 0x0002AAB8
		public unsafe static Il2CppStringArray supportedDevices
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929164, XrefRangeEnd = 929169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_supportedDevices_Public_Static_get_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0002C900 File Offset: 0x0002AB00
		public unsafe static XRGraphics.StereoRenderingMode stereoRenderingMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929169, XrefRangeEnd = 929170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_stereoRenderingMode_Public_Static_get_StereoRenderingMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x0002C944 File Offset: 0x0002AB44
		public unsafe static RenderTextureDescriptor eyeTextureDesc
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929170, XrefRangeEnd = 929172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_eyeTextureDesc_Public_Static_get_RenderTextureDescriptor_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x0002C988 File Offset: 0x0002AB88
		public unsafe static int eyeTextureWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929172, XrefRangeEnd = 929173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_eyeTextureWidth_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x0002C9CC File Offset: 0x0002ABCC
		public unsafe static int eyeTextureHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929173, XrefRangeEnd = 929174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr_get_eyeTextureHeight_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002CA10 File Offset: 0x0002AC10
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XRGraphics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XRGraphics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0002CA5C File Offset: 0x0002AC5C
		// Note: this type is marked as 'beforefieldinit'.
		static XRGraphics()
		{
			Il2CppClassPointerStore<XRGraphics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "XRGraphics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr);
			XRGraphics.NativeMethodInfoPtr_get_eyeTextureResolutionScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664212);
			XRGraphics.NativeMethodInfoPtr_set_eyeTextureResolutionScale_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664213);
			XRGraphics.NativeMethodInfoPtr_get_renderViewportScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664214);
			XRGraphics.NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664215);
			XRGraphics.NativeMethodInfoPtr_get_isDeviceActive_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664216);
			XRGraphics.NativeMethodInfoPtr_get_loadedDeviceName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664217);
			XRGraphics.NativeMethodInfoPtr_get_supportedDevices_Public_Static_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664218);
			XRGraphics.NativeMethodInfoPtr_get_stereoRenderingMode_Public_Static_get_StereoRenderingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664219);
			XRGraphics.NativeMethodInfoPtr_get_eyeTextureDesc_Public_Static_get_RenderTextureDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664220);
			XRGraphics.NativeMethodInfoPtr_get_eyeTextureWidth_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664221);
			XRGraphics.NativeMethodInfoPtr_get_eyeTextureHeight_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664222);
			XRGraphics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XRGraphics>.NativeClassPtr, 100664223);
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public XRGraphics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureResolutionScale_Public_Static_get_Single_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_set_eyeTextureResolutionScale_Public_Static_set_Void_Single_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_get_renderViewportScale_Public_Static_get_Single_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_get_enabled_Public_Static_get_Boolean_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_get_isDeviceActive_Public_Static_get_Boolean_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_get_loadedDeviceName_Public_Static_get_String_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_get_supportedDevices_Public_Static_get_Il2CppStringArray_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_get_stereoRenderingMode_Public_Static_get_StereoRenderingMode_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureDesc_Public_Static_get_RenderTextureDescriptor_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureWidth_Public_Static_get_Int32_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_get_eyeTextureHeight_Public_Static_get_Int32_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000C4 RID: 196
		public enum StereoRenderingMode
		{
			// Token: 0x040006B5 RID: 1717
			MultiPass,
			// Token: 0x040006B6 RID: 1718
			SinglePass,
			// Token: 0x040006B7 RID: 1719
			SinglePassInstanced,
			// Token: 0x040006B8 RID: 1720
			SinglePassMultiView
		}
	}
}
