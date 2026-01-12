using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000175 RID: 373
	public sealed class CameraData : ValueType
	{
		// Token: 0x0600156E RID: 5486 RVA: 0x0005F948 File Offset: 0x0005DB48
		[CallerCount(0)]
		public unsafe void SetViewAndProjectionMatrix(Matrix4x4 viewMatrix, Matrix4x4 projectionMatrix)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewMatrix;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref projectionMatrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_SetViewAndProjectionMatrix_Internal_Void_Matrix4x4_Matrix4x4_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0005F9B4 File Offset: 0x0005DBB4
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 739062, RefRangeEnd = 739077, XrefRangeStart = 739061, XrefRangeEnd = 739062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Matrix4x4 GetViewMatrix(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_GetViewMatrix_Public_Matrix4x4_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0005FA1C File Offset: 0x0005DC1C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 739078, RefRangeEnd = 739088, XrefRangeStart = 739077, XrefRangeEnd = 739078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Matrix4x4 GetProjectionMatrix(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_GetProjectionMatrix_Public_Matrix4x4_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0005FA84 File Offset: 0x0005DC84
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 739091, RefRangeEnd = 739094, XrefRangeStart = 739088, XrefRangeEnd = 739091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Matrix4x4 GetGPUProjectionMatrix(int viewIndex = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref viewIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_GetGPUProjectionMatrix_Public_Matrix4x4_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x0005FAEC File Offset: 0x0005DCEC
		public unsafe bool requireSrgbConversion
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 739104, RefRangeEnd = 739109, XrefRangeStart = 739094, XrefRangeEnd = 739104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_get_requireSrgbConversion_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001573 RID: 5491 RVA: 0x0005FB44 File Offset: 0x0005DD44
		public unsafe bool isSceneViewCamera
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 739109, RefRangeEnd = 739113, XrefRangeStart = 739109, XrefRangeEnd = 739109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_get_isSceneViewCamera_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001574 RID: 5492 RVA: 0x0005FB9C File Offset: 0x0005DD9C
		public unsafe bool isPreviewCamera
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 739113, RefRangeEnd = 739116, XrefRangeStart = 739113, XrefRangeEnd = 739113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_get_isPreviewCamera_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001575 RID: 5493 RVA: 0x0005FBF4 File Offset: 0x0005DDF4
		public unsafe bool isRenderPassSupportedCamera
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 739116, RefRangeEnd = 739119, XrefRangeStart = 739116, XrefRangeEnd = 739116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_get_isRenderPassSupportedCamera_Internal_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0005FC4C File Offset: 0x0005DE4C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 739124, RefRangeEnd = 739129, XrefRangeStart = 739119, XrefRangeEnd = 739124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCameraProjectionMatrixFlipped()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraData.NativeMethodInfoPtr_IsCameraProjectionMatrixFlipped_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001577 RID: 5495 RVA: 0x0005FCA4 File Offset: 0x0005DEA4
		// Note: this type is marked as 'beforefieldinit'.
		static CameraData()
		{
			Il2CppClassPointerStore<CameraData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "CameraData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraData>.NativeClassPtr);
			CameraData.NativeFieldInfoPtr_m_ViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "m_ViewMatrix");
			CameraData.NativeFieldInfoPtr_m_ProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "m_ProjectionMatrix");
			CameraData.NativeFieldInfoPtr_camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "camera");
			CameraData.NativeFieldInfoPtr_renderType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "renderType");
			CameraData.NativeFieldInfoPtr_targetTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "targetTexture");
			CameraData.NativeFieldInfoPtr_cameraTargetDescriptor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "cameraTargetDescriptor");
			CameraData.NativeFieldInfoPtr_pixelRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "pixelRect");
			CameraData.NativeFieldInfoPtr_pixelWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "pixelWidth");
			CameraData.NativeFieldInfoPtr_pixelHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "pixelHeight");
			CameraData.NativeFieldInfoPtr_aspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "aspectRatio");
			CameraData.NativeFieldInfoPtr_renderScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "renderScale");
			CameraData.NativeFieldInfoPtr_imageScalingMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "imageScalingMode");
			CameraData.NativeFieldInfoPtr_upscalingFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "upscalingFilter");
			CameraData.NativeFieldInfoPtr_fsrOverrideSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "fsrOverrideSharpness");
			CameraData.NativeFieldInfoPtr_fsrSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "fsrSharpness");
			CameraData.NativeFieldInfoPtr_clearDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "clearDepth");
			CameraData.NativeFieldInfoPtr_cameraType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "cameraType");
			CameraData.NativeFieldInfoPtr_isDefaultViewport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "isDefaultViewport");
			CameraData.NativeFieldInfoPtr_isHdrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "isHdrEnabled");
			CameraData.NativeFieldInfoPtr_requiresDepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "requiresDepthTexture");
			CameraData.NativeFieldInfoPtr_requiresOpaqueTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "requiresOpaqueTexture");
			CameraData.NativeFieldInfoPtr_postProcessingRequiresDepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "postProcessingRequiresDepthTexture");
			CameraData.NativeFieldInfoPtr_xrRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "xrRendering");
			CameraData.NativeFieldInfoPtr_defaultOpaqueSortFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "defaultOpaqueSortFlags");
			CameraData.NativeFieldInfoPtr_xr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "xr");
			CameraData.NativeFieldInfoPtr_isStereoEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "isStereoEnabled");
			CameraData.NativeFieldInfoPtr_maxShadowDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "maxShadowDistance");
			CameraData.NativeFieldInfoPtr_postProcessEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "postProcessEnabled");
			CameraData.NativeFieldInfoPtr_captureActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "captureActions");
			CameraData.NativeFieldInfoPtr_volumeLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "volumeLayerMask");
			CameraData.NativeFieldInfoPtr_volumeTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "volumeTrigger");
			CameraData.NativeFieldInfoPtr_isStopNaNEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "isStopNaNEnabled");
			CameraData.NativeFieldInfoPtr_isDitheringEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "isDitheringEnabled");
			CameraData.NativeFieldInfoPtr_antialiasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "antialiasing");
			CameraData.NativeFieldInfoPtr_antialiasingQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "antialiasingQuality");
			CameraData.NativeFieldInfoPtr_renderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "renderer");
			CameraData.NativeFieldInfoPtr_resolveFinalTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "resolveFinalTarget");
			CameraData.NativeFieldInfoPtr_worldSpaceCameraPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraData>.NativeClassPtr, "worldSpaceCameraPos");
			CameraData.NativeMethodInfoPtr_SetViewAndProjectionMatrix_Internal_Void_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665278);
			CameraData.NativeMethodInfoPtr_GetViewMatrix_Public_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665279);
			CameraData.NativeMethodInfoPtr_GetProjectionMatrix_Public_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665280);
			CameraData.NativeMethodInfoPtr_GetGPUProjectionMatrix_Public_Matrix4x4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665281);
			CameraData.NativeMethodInfoPtr_get_requireSrgbConversion_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665282);
			CameraData.NativeMethodInfoPtr_get_isSceneViewCamera_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665283);
			CameraData.NativeMethodInfoPtr_get_isPreviewCamera_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665284);
			CameraData.NativeMethodInfoPtr_get_isRenderPassSupportedCamera_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665285);
			CameraData.NativeMethodInfoPtr_IsCameraProjectionMatrixFlipped_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraData>.NativeClassPtr, 100665286);
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0001105C File Offset: 0x0000F25C
		public CameraData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001579 RID: 5497 RVA: 0x00060080 File Offset: 0x0005E280
		public CameraData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraData>.NativeClassPtr))
		{
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x0600157A RID: 5498 RVA: 0x00060094 File Offset: 0x0005E294
		// (set) Token: 0x0600157B RID: 5499 RVA: 0x000600BC File Offset: 0x0005E2BC
		public unsafe Matrix4x4 m_ViewMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_m_ViewMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_m_ViewMatrix)) = value;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x0600157C RID: 5500 RVA: 0x000600E0 File Offset: 0x0005E2E0
		// (set) Token: 0x0600157D RID: 5501 RVA: 0x00060108 File Offset: 0x0005E308
		public unsafe Matrix4x4 m_ProjectionMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_m_ProjectionMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_m_ProjectionMatrix)) = value;
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x0600157E RID: 5502 RVA: 0x0006012C File Offset: 0x0005E32C
		// (set) Token: 0x0600157F RID: 5503 RVA: 0x00060160 File Offset: 0x0005E360
		public unsafe Camera camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06001580 RID: 5504 RVA: 0x00060188 File Offset: 0x0005E388
		// (set) Token: 0x06001581 RID: 5505 RVA: 0x000601B0 File Offset: 0x0005E3B0
		public unsafe CameraRenderType renderType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_renderType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_renderType)) = value;
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06001582 RID: 5506 RVA: 0x000601D4 File Offset: 0x0005E3D4
		// (set) Token: 0x06001583 RID: 5507 RVA: 0x00060208 File Offset: 0x0005E408
		public unsafe RenderTexture targetTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_targetTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_targetTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06001584 RID: 5508 RVA: 0x00060230 File Offset: 0x0005E430
		// (set) Token: 0x06001585 RID: 5509 RVA: 0x00060258 File Offset: 0x0005E458
		public unsafe RenderTextureDescriptor cameraTargetDescriptor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_cameraTargetDescriptor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_cameraTargetDescriptor)) = value;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06001586 RID: 5510 RVA: 0x0006027C File Offset: 0x0005E47C
		// (set) Token: 0x06001587 RID: 5511 RVA: 0x000602A4 File Offset: 0x0005E4A4
		public unsafe Rect pixelRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_pixelRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_pixelRect)) = value;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06001588 RID: 5512 RVA: 0x000602C8 File Offset: 0x0005E4C8
		// (set) Token: 0x06001589 RID: 5513 RVA: 0x000602F0 File Offset: 0x0005E4F0
		public unsafe int pixelWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_pixelWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_pixelWidth)) = value;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x0600158A RID: 5514 RVA: 0x00060314 File Offset: 0x0005E514
		// (set) Token: 0x0600158B RID: 5515 RVA: 0x0006033C File Offset: 0x0005E53C
		public unsafe int pixelHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_pixelHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_pixelHeight)) = value;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x00060360 File Offset: 0x0005E560
		// (set) Token: 0x0600158D RID: 5517 RVA: 0x00060388 File Offset: 0x0005E588
		public unsafe float aspectRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_aspectRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_aspectRatio)) = value;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600158E RID: 5518 RVA: 0x000603AC File Offset: 0x0005E5AC
		// (set) Token: 0x0600158F RID: 5519 RVA: 0x000603D4 File Offset: 0x0005E5D4
		public unsafe float renderScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_renderScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_renderScale)) = value;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001590 RID: 5520 RVA: 0x000603F8 File Offset: 0x0005E5F8
		// (set) Token: 0x06001591 RID: 5521 RVA: 0x00060420 File Offset: 0x0005E620
		public unsafe ImageScalingMode imageScalingMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_imageScalingMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_imageScalingMode)) = value;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x00060444 File Offset: 0x0005E644
		// (set) Token: 0x06001593 RID: 5523 RVA: 0x0006046C File Offset: 0x0005E66C
		public unsafe ImageUpscalingFilter upscalingFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_upscalingFilter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_upscalingFilter)) = value;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001594 RID: 5524 RVA: 0x00060490 File Offset: 0x0005E690
		// (set) Token: 0x06001595 RID: 5525 RVA: 0x000604B8 File Offset: 0x0005E6B8
		public unsafe bool fsrOverrideSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_fsrOverrideSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_fsrOverrideSharpness)) = value;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06001596 RID: 5526 RVA: 0x000604DC File Offset: 0x0005E6DC
		// (set) Token: 0x06001597 RID: 5527 RVA: 0x00060504 File Offset: 0x0005E704
		public unsafe float fsrSharpness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_fsrSharpness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_fsrSharpness)) = value;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x00060528 File Offset: 0x0005E728
		// (set) Token: 0x06001599 RID: 5529 RVA: 0x00060550 File Offset: 0x0005E750
		public unsafe bool clearDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_clearDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_clearDepth)) = value;
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x00060574 File Offset: 0x0005E774
		// (set) Token: 0x0600159B RID: 5531 RVA: 0x0006059C File Offset: 0x0005E79C
		public unsafe CameraType cameraType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_cameraType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_cameraType)) = value;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x0600159C RID: 5532 RVA: 0x000605C0 File Offset: 0x0005E7C0
		// (set) Token: 0x0600159D RID: 5533 RVA: 0x000605E8 File Offset: 0x0005E7E8
		public unsafe bool isDefaultViewport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isDefaultViewport);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isDefaultViewport)) = value;
			}
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x0600159E RID: 5534 RVA: 0x0006060C File Offset: 0x0005E80C
		// (set) Token: 0x0600159F RID: 5535 RVA: 0x00060634 File Offset: 0x0005E834
		public unsafe bool isHdrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isHdrEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isHdrEnabled)) = value;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x060015A0 RID: 5536 RVA: 0x00060658 File Offset: 0x0005E858
		// (set) Token: 0x060015A1 RID: 5537 RVA: 0x00060680 File Offset: 0x0005E880
		public unsafe bool requiresDepthTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_requiresDepthTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_requiresDepthTexture)) = value;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x060015A2 RID: 5538 RVA: 0x000606A4 File Offset: 0x0005E8A4
		// (set) Token: 0x060015A3 RID: 5539 RVA: 0x000606CC File Offset: 0x0005E8CC
		public unsafe bool requiresOpaqueTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_requiresOpaqueTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_requiresOpaqueTexture)) = value;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x000606F0 File Offset: 0x0005E8F0
		// (set) Token: 0x060015A5 RID: 5541 RVA: 0x00060718 File Offset: 0x0005E918
		public unsafe bool postProcessingRequiresDepthTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_postProcessingRequiresDepthTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_postProcessingRequiresDepthTexture)) = value;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0006073C File Offset: 0x0005E93C
		// (set) Token: 0x060015A7 RID: 5543 RVA: 0x00060764 File Offset: 0x0005E964
		public unsafe bool xrRendering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_xrRendering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_xrRendering)) = value;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x00060788 File Offset: 0x0005E988
		// (set) Token: 0x060015A9 RID: 5545 RVA: 0x000607B0 File Offset: 0x0005E9B0
		public unsafe SortingCriteria defaultOpaqueSortFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_defaultOpaqueSortFlags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_defaultOpaqueSortFlags)) = value;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x000607D4 File Offset: 0x0005E9D4
		// (set) Token: 0x060015AB RID: 5547 RVA: 0x00060808 File Offset: 0x0005EA08
		public unsafe XRPass xr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_xr);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRPass>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_xr), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060015AC RID: 5548 RVA: 0x00060830 File Offset: 0x0005EA30
		// (set) Token: 0x060015AD RID: 5549 RVA: 0x00060858 File Offset: 0x0005EA58
		public unsafe bool isStereoEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isStereoEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isStereoEnabled)) = value;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x0006087C File Offset: 0x0005EA7C
		// (set) Token: 0x060015AF RID: 5551 RVA: 0x000608A4 File Offset: 0x0005EAA4
		public unsafe float maxShadowDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_maxShadowDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_maxShadowDistance)) = value;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x000608C8 File Offset: 0x0005EAC8
		// (set) Token: 0x060015B1 RID: 5553 RVA: 0x000608F0 File Offset: 0x0005EAF0
		public unsafe bool postProcessEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_postProcessEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_postProcessEnabled)) = value;
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00060914 File Offset: 0x0005EB14
		// (set) Token: 0x060015B3 RID: 5555 RVA: 0x00060948 File Offset: 0x0005EB48
		public unsafe IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>> captureActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_captureActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<Action<RenderTargetIdentifier, CommandBuffer>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_captureActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00060970 File Offset: 0x0005EB70
		// (set) Token: 0x060015B5 RID: 5557 RVA: 0x00060998 File Offset: 0x0005EB98
		public unsafe LayerMask volumeLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_volumeLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_volumeLayerMask)) = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x000609BC File Offset: 0x0005EBBC
		// (set) Token: 0x060015B7 RID: 5559 RVA: 0x000609F0 File Offset: 0x0005EBF0
		public unsafe Transform volumeTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_volumeTrigger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_volumeTrigger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x00060A18 File Offset: 0x0005EC18
		// (set) Token: 0x060015B9 RID: 5561 RVA: 0x00060A40 File Offset: 0x0005EC40
		public unsafe bool isStopNaNEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isStopNaNEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isStopNaNEnabled)) = value;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x00060A64 File Offset: 0x0005EC64
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x00060A8C File Offset: 0x0005EC8C
		public unsafe bool isDitheringEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isDitheringEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_isDitheringEnabled)) = value;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x00060AB0 File Offset: 0x0005ECB0
		// (set) Token: 0x060015BD RID: 5565 RVA: 0x00060AD8 File Offset: 0x0005ECD8
		public unsafe AntialiasingMode antialiasing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_antialiasing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_antialiasing)) = value;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x00060AFC File Offset: 0x0005ECFC
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x00060B24 File Offset: 0x0005ED24
		public unsafe AntialiasingQuality antialiasingQuality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_antialiasingQuality);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_antialiasingQuality)) = value;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x00060B48 File Offset: 0x0005ED48
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x00060B7C File Offset: 0x0005ED7C
		public unsafe ScriptableRenderer renderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_renderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_renderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x00060BA4 File Offset: 0x0005EDA4
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x00060BCC File Offset: 0x0005EDCC
		public unsafe bool resolveFinalTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_resolveFinalTarget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_resolveFinalTarget)) = value;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x00060BF0 File Offset: 0x0005EDF0
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x00060C18 File Offset: 0x0005EE18
		public unsafe Vector3 worldSpaceCameraPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_worldSpaceCameraPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraData.NativeFieldInfoPtr_worldSpaceCameraPos)) = value;
			}
		}

		// Token: 0x04000F67 RID: 3943
		private static readonly IntPtr NativeFieldInfoPtr_m_ViewMatrix;

		// Token: 0x04000F68 RID: 3944
		private static readonly IntPtr NativeFieldInfoPtr_m_ProjectionMatrix;

		// Token: 0x04000F69 RID: 3945
		private static readonly IntPtr NativeFieldInfoPtr_camera;

		// Token: 0x04000F6A RID: 3946
		private static readonly IntPtr NativeFieldInfoPtr_renderType;

		// Token: 0x04000F6B RID: 3947
		private static readonly IntPtr NativeFieldInfoPtr_targetTexture;

		// Token: 0x04000F6C RID: 3948
		private static readonly IntPtr NativeFieldInfoPtr_cameraTargetDescriptor;

		// Token: 0x04000F6D RID: 3949
		private static readonly IntPtr NativeFieldInfoPtr_pixelRect;

		// Token: 0x04000F6E RID: 3950
		private static readonly IntPtr NativeFieldInfoPtr_pixelWidth;

		// Token: 0x04000F6F RID: 3951
		private static readonly IntPtr NativeFieldInfoPtr_pixelHeight;

		// Token: 0x04000F70 RID: 3952
		private static readonly IntPtr NativeFieldInfoPtr_aspectRatio;

		// Token: 0x04000F71 RID: 3953
		private static readonly IntPtr NativeFieldInfoPtr_renderScale;

		// Token: 0x04000F72 RID: 3954
		private static readonly IntPtr NativeFieldInfoPtr_imageScalingMode;

		// Token: 0x04000F73 RID: 3955
		private static readonly IntPtr NativeFieldInfoPtr_upscalingFilter;

		// Token: 0x04000F74 RID: 3956
		private static readonly IntPtr NativeFieldInfoPtr_fsrOverrideSharpness;

		// Token: 0x04000F75 RID: 3957
		private static readonly IntPtr NativeFieldInfoPtr_fsrSharpness;

		// Token: 0x04000F76 RID: 3958
		private static readonly IntPtr NativeFieldInfoPtr_clearDepth;

		// Token: 0x04000F77 RID: 3959
		private static readonly IntPtr NativeFieldInfoPtr_cameraType;

		// Token: 0x04000F78 RID: 3960
		private static readonly IntPtr NativeFieldInfoPtr_isDefaultViewport;

		// Token: 0x04000F79 RID: 3961
		private static readonly IntPtr NativeFieldInfoPtr_isHdrEnabled;

		// Token: 0x04000F7A RID: 3962
		private static readonly IntPtr NativeFieldInfoPtr_requiresDepthTexture;

		// Token: 0x04000F7B RID: 3963
		private static readonly IntPtr NativeFieldInfoPtr_requiresOpaqueTexture;

		// Token: 0x04000F7C RID: 3964
		private static readonly IntPtr NativeFieldInfoPtr_postProcessingRequiresDepthTexture;

		// Token: 0x04000F7D RID: 3965
		private static readonly IntPtr NativeFieldInfoPtr_xrRendering;

		// Token: 0x04000F7E RID: 3966
		private static readonly IntPtr NativeFieldInfoPtr_defaultOpaqueSortFlags;

		// Token: 0x04000F7F RID: 3967
		private static readonly IntPtr NativeFieldInfoPtr_xr;

		// Token: 0x04000F80 RID: 3968
		private static readonly IntPtr NativeFieldInfoPtr_isStereoEnabled;

		// Token: 0x04000F81 RID: 3969
		private static readonly IntPtr NativeFieldInfoPtr_maxShadowDistance;

		// Token: 0x04000F82 RID: 3970
		private static readonly IntPtr NativeFieldInfoPtr_postProcessEnabled;

		// Token: 0x04000F83 RID: 3971
		private static readonly IntPtr NativeFieldInfoPtr_captureActions;

		// Token: 0x04000F84 RID: 3972
		private static readonly IntPtr NativeFieldInfoPtr_volumeLayerMask;

		// Token: 0x04000F85 RID: 3973
		private static readonly IntPtr NativeFieldInfoPtr_volumeTrigger;

		// Token: 0x04000F86 RID: 3974
		private static readonly IntPtr NativeFieldInfoPtr_isStopNaNEnabled;

		// Token: 0x04000F87 RID: 3975
		private static readonly IntPtr NativeFieldInfoPtr_isDitheringEnabled;

		// Token: 0x04000F88 RID: 3976
		private static readonly IntPtr NativeFieldInfoPtr_antialiasing;

		// Token: 0x04000F89 RID: 3977
		private static readonly IntPtr NativeFieldInfoPtr_antialiasingQuality;

		// Token: 0x04000F8A RID: 3978
		private static readonly IntPtr NativeFieldInfoPtr_renderer;

		// Token: 0x04000F8B RID: 3979
		private static readonly IntPtr NativeFieldInfoPtr_resolveFinalTarget;

		// Token: 0x04000F8C RID: 3980
		private static readonly IntPtr NativeFieldInfoPtr_worldSpaceCameraPos;

		// Token: 0x04000F8D RID: 3981
		private static readonly IntPtr NativeMethodInfoPtr_SetViewAndProjectionMatrix_Internal_Void_Matrix4x4_Matrix4x4_0;

		// Token: 0x04000F8E RID: 3982
		private static readonly IntPtr NativeMethodInfoPtr_GetViewMatrix_Public_Matrix4x4_Int32_0;

		// Token: 0x04000F8F RID: 3983
		private static readonly IntPtr NativeMethodInfoPtr_GetProjectionMatrix_Public_Matrix4x4_Int32_0;

		// Token: 0x04000F90 RID: 3984
		private static readonly IntPtr NativeMethodInfoPtr_GetGPUProjectionMatrix_Public_Matrix4x4_Int32_0;

		// Token: 0x04000F91 RID: 3985
		private static readonly IntPtr NativeMethodInfoPtr_get_requireSrgbConversion_Internal_get_Boolean_0;

		// Token: 0x04000F92 RID: 3986
		private static readonly IntPtr NativeMethodInfoPtr_get_isSceneViewCamera_Public_get_Boolean_0;

		// Token: 0x04000F93 RID: 3987
		private static readonly IntPtr NativeMethodInfoPtr_get_isPreviewCamera_Public_get_Boolean_0;

		// Token: 0x04000F94 RID: 3988
		private static readonly IntPtr NativeMethodInfoPtr_get_isRenderPassSupportedCamera_Internal_get_Boolean_0;

		// Token: 0x04000F95 RID: 3989
		private static readonly IntPtr NativeMethodInfoPtr_IsCameraProjectionMatrixFlipped_Public_Boolean_0;
	}
}
