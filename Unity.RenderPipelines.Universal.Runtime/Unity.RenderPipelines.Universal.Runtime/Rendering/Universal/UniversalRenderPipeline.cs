using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;
using UnityEngine.Experimental.GlobalIllumination;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000169 RID: 361
	public sealed class UniversalRenderPipeline : RenderPipeline
	{
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x060014AF RID: 5295 RVA: 0x0005CAA4 File Offset: 0x0005ACA4
		public unsafe static float maxShadowBias
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 737621, RefRangeEnd = 737624, XrefRangeStart = 737621, XrefRangeEnd = 737621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_maxShadowBias_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x060014B0 RID: 5296 RVA: 0x0005CAE8 File Offset: 0x0005ACE8
		public unsafe static float minRenderScale
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 737624, RefRangeEnd = 737626, XrefRangeStart = 737624, XrefRangeEnd = 737624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_minRenderScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x060014B1 RID: 5297 RVA: 0x0005CB2C File Offset: 0x0005AD2C
		public unsafe static float maxRenderScale
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 737626, RefRangeEnd = 737628, XrefRangeStart = 737626, XrefRangeEnd = 737626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_maxRenderScale_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0005CB70 File Offset: 0x0005AD70
		public unsafe static int maxPerObjectLights
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 737629, RefRangeEnd = 737631, XrefRangeStart = 737628, XrefRangeEnd = 737629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_maxPerObjectLights_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x060014B3 RID: 5299 RVA: 0x0005CBB4 File Offset: 0x0005ADB4
		public unsafe static int maxVisibleAdditionalLights
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 737638, RefRangeEnd = 737649, XrefRangeStart = 737631, XrefRangeEnd = 737638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_maxVisibleAdditionalLights_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x0005CBF8 File Offset: 0x0005ADF8
		public unsafe static int lightsPerTile
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 737653, RefRangeEnd = 737654, XrefRangeStart = 737649, XrefRangeEnd = 737653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_lightsPerTile_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x060014B5 RID: 5301 RVA: 0x0005CC3C File Offset: 0x0005AE3C
		public unsafe static int maxZBins
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 737654, RefRangeEnd = 737659, XrefRangeStart = 737654, XrefRangeEnd = 737654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_maxZBins_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x0005CC80 File Offset: 0x0005AE80
		public unsafe static int maxTileVec4s
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 737654, RefRangeEnd = 737659, XrefRangeStart = 737654, XrefRangeEnd = 737659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_maxTileVec4s_Internal_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060014B7 RID: 5303 RVA: 0x0005CCC4 File Offset: 0x0005AEC4
		public unsafe override RenderPipelineGlobalSettings defaultSettings
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_defaultSettings_Public_Virtual_get_RenderPipelineGlobalSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderPipelineGlobalSettings>(intPtr3) : null;
			}
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0005CD1C File Offset: 0x0005AF1C
		[CallerCount(0)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x0005CD68 File Offset: 0x0005AF68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 737760, RefRangeEnd = 737761, XrefRangeStart = 737659, XrefRangeEnd = 737760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalRenderPipeline(UniversalRenderPipelineAsset asset)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr__ctor_Public_Void_UniversalRenderPipelineAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0005CDCC File Offset: 0x0005AFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737761, XrefRangeEnd = 737798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0005CE20 File Offset: 0x0005B020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737798, XrefRangeEnd = 737805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Render(ScriptableRenderContext renderContext, Il2CppReferenceArray<Camera> cameras)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderContext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_Render_Protected_Virtual_Void_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0005CE8C File Offset: 0x0005B08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737805, XrefRangeEnd = 737883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Render(ScriptableRenderContext renderContext, List<Camera> cameras)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderContext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_Render_Protected_Virtual_Void_ScriptableRenderContext_List_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0005CEF8 File Offset: 0x0005B0F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 737907, RefRangeEnd = 737908, XrefRangeStart = 737883, XrefRangeEnd = 737907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderSingleCamera(ScriptableRenderContext context, Camera camera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_RenderSingleCamera_Public_Static_Void_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0005CF58 File Offset: 0x0005B158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 737912, RefRangeEnd = 737913, XrefRangeStart = 737908, XrefRangeEnd = 737912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetCullingParameters(CameraData cameraData, out ScriptableCullingParameters cullingParams)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullingParams;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_TryGetCullingParameters_Private_Static_Boolean_CameraData_byref_ScriptableCullingParameters_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x0005CFCC File Offset: 0x0005B1CC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 738030, RefRangeEnd = 738033, XrefRangeStart = 737913, XrefRangeEnd = 738030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderSingleCamera(ScriptableRenderContext context, CameraData cameraData, bool anyPostProcessingEnabled)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anyPostProcessingEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_RenderSingleCamera_Private_Static_Void_ScriptableRenderContext_CameraData_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0005D044 File Offset: 0x0005B244
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738318, RefRangeEnd = 738319, XrefRangeStart = 738033, XrefRangeEnd = 738318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderCameraStack(ScriptableRenderContext context, Camera baseCamera)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseCamera);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_RenderCameraStack_Private_Static_Void_ScriptableRenderContext_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C1 RID: 5313 RVA: 0x0005D0A4 File Offset: 0x0005B2A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 738355, RefRangeEnd = 738358, XrefRangeStart = 738319, XrefRangeEnd = 738355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateVolumeFramework(Camera camera, UniversalAdditionalCameraData additionalCameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(additionalCameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_UpdateVolumeFramework_Private_Static_Void_Camera_UniversalAdditionalCameraData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C2 RID: 5314 RVA: 0x0005D108 File Offset: 0x0005B308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738358, XrefRangeEnd = 738370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckPostProcessForDepth([In] ref CameraData cameraData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_CheckPostProcessForDepth_Private_Static_Boolean_byref_CameraData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014C3 RID: 5315 RVA: 0x0005D164 File Offset: 0x0005B364
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSupportedRenderingFeatures()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_SetSupportedRenderingFeatures_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C4 RID: 5316 RVA: 0x0005D198 File Offset: 0x0005B398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 738420, RefRangeEnd = 738422, XrefRangeStart = 738370, XrefRangeEnd = 738420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, bool resolveFinalTarget, out CameraData cameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(additionalCameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveFinalTarget;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_Boolean_byref_CameraData_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			cameraData = ((intPtr4 == 0) ? null : new CameraData(intPtr4));
		}

		// Token: 0x060014C5 RID: 5317 RVA: 0x0005D23C File Offset: 0x0005B43C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738515, RefRangeEnd = 738516, XrefRangeStart = 738422, XrefRangeEnd = 738515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeStackedCameraData(Camera baseCamera, UniversalAdditionalCameraData baseAdditionalCameraData, ref CameraData cameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(baseCamera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(baseAdditionalCameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeStackedCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_byref_CameraData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C6 RID: 5318 RVA: 0x0005D2B8 File Offset: 0x0005B4B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 738581, RefRangeEnd = 738583, XrefRangeStart = 738516, XrefRangeEnd = 738581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeAdditionalCameraData(Camera camera, UniversalAdditionalCameraData additionalCameraData, bool resolveFinalTarget, ref CameraData cameraData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(additionalCameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resolveFinalTarget;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeAdditionalCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_Boolean_byref_CameraData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014C7 RID: 5319 RVA: 0x0005D348 File Offset: 0x0005B548
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738639, RefRangeEnd = 738640, XrefRangeStart = 738583, XrefRangeEnd = 738639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeRenderingData(UniversalRenderPipelineAsset settings, ref CameraData cameraData, ref CullingResults cullResults, bool anyPostProcessingEnabled, out RenderingData renderingData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(cameraData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cullResults;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anyPostProcessingEnabled;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeRenderingData_Private_Static_Void_UniversalRenderPipelineAsset_byref_CameraData_byref_CullingResults_Boolean_byref_RenderingData_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			renderingData = ((intPtr4 == 0) ? null : new RenderingData(intPtr4));
		}

		// Token: 0x060014C8 RID: 5320 RVA: 0x0005D404 File Offset: 0x0005B604
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738735, RefRangeEnd = 738736, XrefRangeStart = 738640, XrefRangeEnd = 738735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeShadowData(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, bool mainLightCastShadows, bool additionalLightsCastShadows, out ShadowData shadowData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainLightCastShadows;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref additionalLightsCastShadows;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeShadowData_Private_Static_Void_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_Boolean_Boolean_byref_ShadowData_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			shadowData = ((intPtr4 == 0) ? null : new ShadowData(intPtr4));
		}

		// Token: 0x060014C9 RID: 5321 RVA: 0x0005D4C0 File Offset: 0x0005B6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738736, XrefRangeEnd = 738737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializePostProcessingData(UniversalRenderPipelineAsset settings, out PostProcessingData postProcessingData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &postProcessingData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializePostProcessingData_Private_Static_Void_UniversalRenderPipelineAsset_byref_PostProcessingData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x0005D520 File Offset: 0x0005B720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738764, RefRangeEnd = 738765, XrefRangeStart = 738737, XrefRangeEnd = 738764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeLightData(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights, int mainLightIndex, out LightData lightData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mainLightIndex;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeLightData_Private_Static_Void_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_Int32_byref_LightData_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			lightData = ((intPtr4 == 0) ? null : new LightData(intPtr4));
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x0005D5CC File Offset: 0x0005B7CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738765, XrefRangeEnd = 738768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CleanupLightData(ref LightData lightData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_CleanupLightData_Private_Static_Void_byref_LightData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014CC RID: 5324 RVA: 0x0005D618 File Offset: 0x0005B818
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 738778, RefRangeEnd = 738780, XrefRangeStart = 738768, XrefRangeEnd = 738778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateCameraStereoMatrices(Camera camera, XRPass xr)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_UpdateCameraStereoMatrices_Private_Static_Void_Camera_XRPass_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014CD RID: 5325 RVA: 0x0005D67C File Offset: 0x0005B87C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738792, RefRangeEnd = 738793, XrefRangeStart = 738780, XrefRangeEnd = 738792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PerObjectData GetPerObjectLightFlags(int additionalLightsCount)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref additionalLightsCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_GetPerObjectLightFlags_Private_Static_PerObjectData_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014CE RID: 5326 RVA: 0x0005D6D0 File Offset: 0x0005B8D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738818, RefRangeEnd = 738819, XrefRangeStart = 738793, XrefRangeEnd = 738818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMainLightIndex(UniversalRenderPipelineAsset settings, NativeArray<VisibleLight> visibleLights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(settings);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(visibleLights));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_GetMainLightIndex_Private_Static_Int32_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014CF RID: 5327 RVA: 0x0005D748 File Offset: 0x0005B948
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738865, RefRangeEnd = 738866, XrefRangeStart = 738819, XrefRangeEnd = 738865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupPerFrameShaderConstants()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_SetupPerFrameShaderConstants_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x0005D77C File Offset: 0x0005B97C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738866, XrefRangeEnd = 738882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CheckAndApplyDebugSettings(ref RenderingData renderingData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(renderingData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_CheckAndApplyDebugSettings_Private_Static_Void_byref_RenderingData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x0005D7C8 File Offset: 0x0005B9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738882, XrefRangeEnd = 738890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ImageUpscalingFilter ResolveUpscalingFilterSelection(Vector2 imageSize, float renderScale, UpscalingFilterSelection selection)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref imageSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderScale;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_ResolveUpscalingFilterSelection_Private_Static_ImageUpscalingFilter_Vector2_Single_UpscalingFilterSelection_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x0005D844 File Offset: 0x0005BA44
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 738895, RefRangeEnd = 738898, XrefRangeStart = 738890, XrefRangeEnd = 738895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGameCamera(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_IsGameCamera_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014D3 RID: 5331 RVA: 0x0005D89C File Offset: 0x0005BA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738898, XrefRangeEnd = 738906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsStereoEnabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_IsStereoEnabled_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x0005D8F4 File Offset: 0x0005BAF4
		public unsafe static UniversalRenderPipelineAsset asset
		{
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 738908, RefRangeEnd = 738942, XrefRangeStart = 738906, XrefRangeEnd = 738908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_get_asset_Public_Static_get_UniversalRenderPipelineAsset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineAsset>(intPtr3) : null;
			}
		}

		// Token: 0x060014D5 RID: 5333 RVA: 0x0005D93C File Offset: 0x0005BB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738942, XrefRangeEnd = 738946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMultiPassStereoEnabled(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_IsMultiPassStereoEnabled_Private_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060014D6 RID: 5334 RVA: 0x0005D994 File Offset: 0x0005BB94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 738946, XrefRangeEnd = 738950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortCameras(List<Camera> cameras)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cameras);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_SortCameras_Private_Void_List_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014D7 RID: 5335 RVA: 0x0005D9F0 File Offset: 0x0005BBF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738955, RefRangeEnd = 738956, XrefRangeStart = 738950, XrefRangeEnd = 738955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat MakeRenderTextureGraphicsFormat(bool isHdrEnabled, bool needsAlpha)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isHdrEnabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsAlpha;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_MakeRenderTextureGraphicsFormat_Private_Static_GraphicsFormat_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014D8 RID: 5336 RVA: 0x0005DA58 File Offset: 0x0005BC58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738960, RefRangeEnd = 738961, XrefRangeStart = 738956, XrefRangeEnd = 738960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GraphicsFormat MakeUnormRenderTextureGraphicsFormat()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_MakeUnormRenderTextureGraphicsFormat_Internal_Static_GraphicsFormat_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014D9 RID: 5337 RVA: 0x0005DA9C File Offset: 0x0005BC9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 738993, RefRangeEnd = 738994, XrefRangeStart = 738961, XrefRangeEnd = 738993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTextureDescriptor CreateRenderTextureDescriptor(Camera camera, float renderScale, bool isHdrEnabled, int msaaSamples, bool needsAlpha, bool requiresOpaqueTexture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderScale;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHdrEnabled;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref msaaSamples;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref needsAlpha;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiresOpaqueTexture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_CreateRenderTextureDescriptor_Private_Static_RenderTextureDescriptor_Camera_Single_Boolean_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060014DA RID: 5338 RVA: 0x0005DB54 File Offset: 0x0005BD54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 739015, RefRangeEnd = 739016, XrefRangeStart = 738994, XrefRangeEnd = 739015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetLightAttenuationAndSpotDirection(LightType lightType, float lightRange, Matrix4x4 lightLocalToWorldMatrix, float spotAngle, Nullable<float> innerSpotAngle, out Vector4 lightAttenuation, out Vector4 lightSpotDir)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lightType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightRange;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightLocalToWorldMatrix;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spotAngle;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(innerSpotAngle);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightAttenuation;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightSpotDir;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_GetLightAttenuationAndSpotDirection_Public_Static_Void_LightType_Single_Matrix4x4_Single_Nullable_1_Single_byref_Vector4_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014DB RID: 5339 RVA: 0x0005DC14 File Offset: 0x0005BE14
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 739053, RefRangeEnd = 739061, XrefRangeStart = 739016, XrefRangeEnd = 739053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeLightConstants_Common(NativeArray<VisibleLight> lights, int lightIndex, out Vector4 lightPos, out Vector4 lightColor, out Vector4 lightAttenuation, out Vector4 lightSpotDir, out Vector4 lightOcclusionProbeChannel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lights));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightColor;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightAttenuation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightSpotDir;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lightOcclusionProbeChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.NativeMethodInfoPtr_InitializeLightConstants_Common_Public_Static_Void_NativeArray_1_VisibleLight_Int32_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014DC RID: 5340 RVA: 0x0005DCDC File Offset: 0x0005BEDC
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalRenderPipeline()
		{
			Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalRenderPipeline");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr);
			UniversalRenderPipeline.NativeFieldInfoPtr_k_ShaderTagName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_ShaderTagName");
			UniversalRenderPipeline.NativeFieldInfoPtr_m_XRSystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "m_XRSystem");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobileShaderLevelLessThan45 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_MaxVisibleAdditionalLightsMobileShaderLevelLessThan45");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_MaxVisibleAdditionalLightsMobile");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsNonMobile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_MaxVisibleAdditionalLightsNonMobile");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultRenderingLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_DefaultRenderingLayerMask");
			UniversalRenderPipeline.NativeFieldInfoPtr_m_DebugDisplaySettingsUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "m_DebugDisplaySettingsUI");
			UniversalRenderPipeline.NativeFieldInfoPtr_m_GlobalSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "m_GlobalSettings");
			UniversalRenderPipeline.NativeFieldInfoPtr_pipelineAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "pipelineAsset");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_DefaultLightPosition");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_DefaultLightColor");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightAttenuation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_DefaultLightAttenuation");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightSpotDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_DefaultLightSpotDirection");
			UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightsProbeChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "k_DefaultLightsProbeChannel");
			UniversalRenderPipeline.NativeFieldInfoPtr_m_ShadowBiasData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "m_ShadowBiasData");
			UniversalRenderPipeline.NativeFieldInfoPtr_m_ShadowResolutionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "m_ShadowResolutionData");
			UniversalRenderPipeline.NativeFieldInfoPtr_cameraComparison = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "cameraComparison");
			UniversalRenderPipeline.NativeFieldInfoPtr_lightsDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "lightsDelegate");
			UniversalRenderPipeline.NativeMethodInfoPtr_get_maxShadowBias_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665222);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_minRenderScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665223);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_maxRenderScale_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665224);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_maxPerObjectLights_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665225);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_maxVisibleAdditionalLights_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665226);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_lightsPerTile_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665227);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_maxZBins_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665228);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_maxTileVec4s_Internal_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665229);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_defaultSettings_Public_Virtual_get_RenderPipelineGlobalSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665230);
			UniversalRenderPipeline.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665231);
			UniversalRenderPipeline.NativeMethodInfoPtr__ctor_Public_Void_UniversalRenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665232);
			UniversalRenderPipeline.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665233);
			UniversalRenderPipeline.NativeMethodInfoPtr_Render_Protected_Virtual_Void_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665234);
			UniversalRenderPipeline.NativeMethodInfoPtr_Render_Protected_Virtual_Void_ScriptableRenderContext_List_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665235);
			UniversalRenderPipeline.NativeMethodInfoPtr_RenderSingleCamera_Public_Static_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665236);
			UniversalRenderPipeline.NativeMethodInfoPtr_TryGetCullingParameters_Private_Static_Boolean_CameraData_byref_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665237);
			UniversalRenderPipeline.NativeMethodInfoPtr_RenderSingleCamera_Private_Static_Void_ScriptableRenderContext_CameraData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665238);
			UniversalRenderPipeline.NativeMethodInfoPtr_RenderCameraStack_Private_Static_Void_ScriptableRenderContext_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665239);
			UniversalRenderPipeline.NativeMethodInfoPtr_UpdateVolumeFramework_Private_Static_Void_Camera_UniversalAdditionalCameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665240);
			UniversalRenderPipeline.NativeMethodInfoPtr_CheckPostProcessForDepth_Private_Static_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665241);
			UniversalRenderPipeline.NativeMethodInfoPtr_SetSupportedRenderingFeatures_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665242);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665243);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeStackedCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665244);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeAdditionalCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_Boolean_byref_CameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665245);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeRenderingData_Private_Static_Void_UniversalRenderPipelineAsset_byref_CameraData_byref_CullingResults_Boolean_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665246);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeShadowData_Private_Static_Void_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_Boolean_Boolean_byref_ShadowData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665247);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializePostProcessingData_Private_Static_Void_UniversalRenderPipelineAsset_byref_PostProcessingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665248);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeLightData_Private_Static_Void_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_Int32_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665249);
			UniversalRenderPipeline.NativeMethodInfoPtr_CleanupLightData_Private_Static_Void_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665250);
			UniversalRenderPipeline.NativeMethodInfoPtr_UpdateCameraStereoMatrices_Private_Static_Void_Camera_XRPass_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665251);
			UniversalRenderPipeline.NativeMethodInfoPtr_GetPerObjectLightFlags_Private_Static_PerObjectData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665252);
			UniversalRenderPipeline.NativeMethodInfoPtr_GetMainLightIndex_Private_Static_Int32_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665253);
			UniversalRenderPipeline.NativeMethodInfoPtr_SetupPerFrameShaderConstants_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665254);
			UniversalRenderPipeline.NativeMethodInfoPtr_CheckAndApplyDebugSettings_Private_Static_Void_byref_RenderingData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665255);
			UniversalRenderPipeline.NativeMethodInfoPtr_ResolveUpscalingFilterSelection_Private_Static_ImageUpscalingFilter_Vector2_Single_UpscalingFilterSelection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665256);
			UniversalRenderPipeline.NativeMethodInfoPtr_IsGameCamera_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665257);
			UniversalRenderPipeline.NativeMethodInfoPtr_IsStereoEnabled_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665258);
			UniversalRenderPipeline.NativeMethodInfoPtr_get_asset_Public_Static_get_UniversalRenderPipelineAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665259);
			UniversalRenderPipeline.NativeMethodInfoPtr_IsMultiPassStereoEnabled_Private_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665260);
			UniversalRenderPipeline.NativeMethodInfoPtr_SortCameras_Private_Void_List_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665261);
			UniversalRenderPipeline.NativeMethodInfoPtr_MakeRenderTextureGraphicsFormat_Private_Static_GraphicsFormat_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665262);
			UniversalRenderPipeline.NativeMethodInfoPtr_MakeUnormRenderTextureGraphicsFormat_Internal_Static_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665263);
			UniversalRenderPipeline.NativeMethodInfoPtr_CreateRenderTextureDescriptor_Private_Static_RenderTextureDescriptor_Camera_Single_Boolean_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665264);
			UniversalRenderPipeline.NativeMethodInfoPtr_GetLightAttenuationAndSpotDirection_Public_Static_Void_LightType_Single_Matrix4x4_Single_Nullable_1_Single_byref_Vector4_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665265);
			UniversalRenderPipeline.NativeMethodInfoPtr_InitializeLightConstants_Common_Public_Static_Void_NativeArray_1_VisibleLight_Int32_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, 100665266);
		}

		// Token: 0x060014DD RID: 5341 RVA: 0x0005E1F8 File Offset: 0x0005C3F8
		public UniversalRenderPipeline(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x0005E204 File Offset: 0x0005C404
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x0005E224 File Offset: 0x0005C424
		public unsafe static string k_ShaderTagName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_ShaderTagName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_ShaderTagName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x0005E23C File Offset: 0x0005C43C
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x0005E267 File Offset: 0x0005C467
		public unsafe static XRSystem m_XRSystem
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_m_XRSystem, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRSystem>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_m_XRSystem, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x0005E27C File Offset: 0x0005C47C
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x0005E29A File Offset: 0x0005C49A
		public unsafe static int k_MaxVisibleAdditionalLightsMobileShaderLevelLessThan45
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobileShaderLevelLessThan45, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobileShaderLevelLessThan45, (void*)(&value));
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x0005E2AC File Offset: 0x0005C4AC
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x0005E2CA File Offset: 0x0005C4CA
		public unsafe static int k_MaxVisibleAdditionalLightsMobile
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobile, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobile, (void*)(&value));
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x0005E2DC File Offset: 0x0005C4DC
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x0005E2FA File Offset: 0x0005C4FA
		public unsafe static int k_MaxVisibleAdditionalLightsNonMobile
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsNonMobile, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsNonMobile, (void*)(&value));
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x060014E8 RID: 5352 RVA: 0x0005E30C File Offset: 0x0005C50C
		// (set) Token: 0x060014E9 RID: 5353 RVA: 0x0005E32A File Offset: 0x0005C52A
		public unsafe static int k_DefaultRenderingLayerMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultRenderingLayerMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultRenderingLayerMask, (void*)(&value));
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x060014EA RID: 5354 RVA: 0x0005E33C File Offset: 0x0005C53C
		// (set) Token: 0x060014EB RID: 5355 RVA: 0x0005E370 File Offset: 0x0005C570
		public unsafe DebugDisplaySettingsUI m_DebugDisplaySettingsUI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_m_DebugDisplaySettingsUI);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugDisplaySettingsUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_m_DebugDisplaySettingsUI), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x060014EC RID: 5356 RVA: 0x0005E398 File Offset: 0x0005C598
		// (set) Token: 0x060014ED RID: 5357 RVA: 0x0005E3CC File Offset: 0x0005C5CC
		public unsafe UniversalRenderPipelineGlobalSettings m_GlobalSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_m_GlobalSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineGlobalSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_m_GlobalSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060014EE RID: 5358 RVA: 0x0005E3F4 File Offset: 0x0005C5F4
		// (set) Token: 0x060014EF RID: 5359 RVA: 0x0005E428 File Offset: 0x0005C628
		public unsafe UniversalRenderPipelineAsset pipelineAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_pipelineAsset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipelineAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_pipelineAsset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x0005E450 File Offset: 0x0005C650
		// (set) Token: 0x060014F1 RID: 5361 RVA: 0x0005E46E File Offset: 0x0005C66E
		public unsafe static Vector4 k_DefaultLightPosition
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightPosition, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightPosition, (void*)(&value));
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x0005E480 File Offset: 0x0005C680
		// (set) Token: 0x060014F3 RID: 5363 RVA: 0x0005E49E File Offset: 0x0005C69E
		public unsafe static Vector4 k_DefaultLightColor
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightColor, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightColor, (void*)(&value));
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x0005E4B0 File Offset: 0x0005C6B0
		// (set) Token: 0x060014F5 RID: 5365 RVA: 0x0005E4CE File Offset: 0x0005C6CE
		public unsafe static Vector4 k_DefaultLightAttenuation
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightAttenuation, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightAttenuation, (void*)(&value));
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x0005E4E0 File Offset: 0x0005C6E0
		// (set) Token: 0x060014F7 RID: 5367 RVA: 0x0005E4FE File Offset: 0x0005C6FE
		public unsafe static Vector4 k_DefaultLightSpotDirection
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightSpotDirection, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightSpotDirection, (void*)(&value));
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x0005E510 File Offset: 0x0005C710
		// (set) Token: 0x060014F9 RID: 5369 RVA: 0x0005E52E File Offset: 0x0005C72E
		public unsafe static Vector4 k_DefaultLightsProbeChannel
		{
			get
			{
				Vector4 vector;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightsProbeChannel, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_k_DefaultLightsProbeChannel, (void*)(&value));
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x0005E540 File Offset: 0x0005C740
		// (set) Token: 0x060014FB RID: 5371 RVA: 0x0005E56B File Offset: 0x0005C76B
		public unsafe static List<Vector4> m_ShadowBiasData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_m_ShadowBiasData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_m_ShadowBiasData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x060014FC RID: 5372 RVA: 0x0005E580 File Offset: 0x0005C780
		// (set) Token: 0x060014FD RID: 5373 RVA: 0x0005E5AB File Offset: 0x0005C7AB
		public unsafe static List<int> m_ShadowResolutionData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_m_ShadowResolutionData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_m_ShadowResolutionData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x0005E5C0 File Offset: 0x0005C7C0
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x0005E5F4 File Offset: 0x0005C7F4
		public unsafe Comparison<Camera> cameraComparison
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_cameraComparison);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalRenderPipeline.NativeFieldInfoPtr_cameraComparison), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x0005E61C File Offset: 0x0005C81C
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x0005E647 File Offset: 0x0005C847
		public unsafe static Lightmapping.RequestLightsDelegate lightsDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.NativeFieldInfoPtr_lightsDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lightmapping.RequestLightsDelegate>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.NativeFieldInfoPtr_lightsDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000EED RID: 3821
		private static readonly IntPtr NativeFieldInfoPtr_k_ShaderTagName;

		// Token: 0x04000EEE RID: 3822
		private static readonly IntPtr NativeFieldInfoPtr_m_XRSystem;

		// Token: 0x04000EEF RID: 3823
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobileShaderLevelLessThan45;

		// Token: 0x04000EF0 RID: 3824
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsMobile;

		// Token: 0x04000EF1 RID: 3825
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxVisibleAdditionalLightsNonMobile;

		// Token: 0x04000EF2 RID: 3826
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultRenderingLayerMask;

		// Token: 0x04000EF3 RID: 3827
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugDisplaySettingsUI;

		// Token: 0x04000EF4 RID: 3828
		private static readonly IntPtr NativeFieldInfoPtr_m_GlobalSettings;

		// Token: 0x04000EF5 RID: 3829
		private static readonly IntPtr NativeFieldInfoPtr_pipelineAsset;

		// Token: 0x04000EF6 RID: 3830
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultLightPosition;

		// Token: 0x04000EF7 RID: 3831
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultLightColor;

		// Token: 0x04000EF8 RID: 3832
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultLightAttenuation;

		// Token: 0x04000EF9 RID: 3833
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultLightSpotDirection;

		// Token: 0x04000EFA RID: 3834
		private static readonly IntPtr NativeFieldInfoPtr_k_DefaultLightsProbeChannel;

		// Token: 0x04000EFB RID: 3835
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowBiasData;

		// Token: 0x04000EFC RID: 3836
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowResolutionData;

		// Token: 0x04000EFD RID: 3837
		private static readonly IntPtr NativeFieldInfoPtr_cameraComparison;

		// Token: 0x04000EFE RID: 3838
		private static readonly IntPtr NativeFieldInfoPtr_lightsDelegate;

		// Token: 0x04000EFF RID: 3839
		private static readonly IntPtr NativeMethodInfoPtr_get_maxShadowBias_Public_Static_get_Single_0;

		// Token: 0x04000F00 RID: 3840
		private static readonly IntPtr NativeMethodInfoPtr_get_minRenderScale_Public_Static_get_Single_0;

		// Token: 0x04000F01 RID: 3841
		private static readonly IntPtr NativeMethodInfoPtr_get_maxRenderScale_Public_Static_get_Single_0;

		// Token: 0x04000F02 RID: 3842
		private static readonly IntPtr NativeMethodInfoPtr_get_maxPerObjectLights_Public_Static_get_Int32_0;

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeMethodInfoPtr_get_maxVisibleAdditionalLights_Public_Static_get_Int32_0;

		// Token: 0x04000F04 RID: 3844
		private static readonly IntPtr NativeMethodInfoPtr_get_lightsPerTile_Internal_Static_get_Int32_0;

		// Token: 0x04000F05 RID: 3845
		private static readonly IntPtr NativeMethodInfoPtr_get_maxZBins_Internal_Static_get_Int32_0;

		// Token: 0x04000F06 RID: 3846
		private static readonly IntPtr NativeMethodInfoPtr_get_maxTileVec4s_Internal_Static_get_Int32_0;

		// Token: 0x04000F07 RID: 3847
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultSettings_Public_Virtual_get_RenderPipelineGlobalSettings_0;

		// Token: 0x04000F08 RID: 3848
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000F09 RID: 3849
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UniversalRenderPipelineAsset_0;

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeMethodInfoPtr_Render_Protected_Virtual_Void_ScriptableRenderContext_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeMethodInfoPtr_Render_Protected_Virtual_Void_ScriptableRenderContext_List_1_Camera_0;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeMethodInfoPtr_RenderSingleCamera_Public_Static_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeMethodInfoPtr_TryGetCullingParameters_Private_Static_Boolean_CameraData_byref_ScriptableCullingParameters_0;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeMethodInfoPtr_RenderSingleCamera_Private_Static_Void_ScriptableRenderContext_CameraData_Boolean_0;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeMethodInfoPtr_RenderCameraStack_Private_Static_Void_ScriptableRenderContext_Camera_0;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVolumeFramework_Private_Static_Void_Camera_UniversalAdditionalCameraData_0;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeMethodInfoPtr_CheckPostProcessForDepth_Private_Static_Boolean_byref_CameraData_0;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeMethodInfoPtr_SetSupportedRenderingFeatures_Private_Static_Void_0;

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeMethodInfoPtr_InitializeCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_Boolean_byref_CameraData_0;

		// Token: 0x04000F15 RID: 3861
		private static readonly IntPtr NativeMethodInfoPtr_InitializeStackedCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_byref_CameraData_0;

		// Token: 0x04000F16 RID: 3862
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAdditionalCameraData_Private_Static_Void_Camera_UniversalAdditionalCameraData_Boolean_byref_CameraData_0;

		// Token: 0x04000F17 RID: 3863
		private static readonly IntPtr NativeMethodInfoPtr_InitializeRenderingData_Private_Static_Void_UniversalRenderPipelineAsset_byref_CameraData_byref_CullingResults_Boolean_byref_RenderingData_0;

		// Token: 0x04000F18 RID: 3864
		private static readonly IntPtr NativeMethodInfoPtr_InitializeShadowData_Private_Static_Void_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_Boolean_Boolean_byref_ShadowData_0;

		// Token: 0x04000F19 RID: 3865
		private static readonly IntPtr NativeMethodInfoPtr_InitializePostProcessingData_Private_Static_Void_UniversalRenderPipelineAsset_byref_PostProcessingData_0;

		// Token: 0x04000F1A RID: 3866
		private static readonly IntPtr NativeMethodInfoPtr_InitializeLightData_Private_Static_Void_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_Int32_byref_LightData_0;

		// Token: 0x04000F1B RID: 3867
		private static readonly IntPtr NativeMethodInfoPtr_CleanupLightData_Private_Static_Void_byref_LightData_0;

		// Token: 0x04000F1C RID: 3868
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraStereoMatrices_Private_Static_Void_Camera_XRPass_0;

		// Token: 0x04000F1D RID: 3869
		private static readonly IntPtr NativeMethodInfoPtr_GetPerObjectLightFlags_Private_Static_PerObjectData_Int32_0;

		// Token: 0x04000F1E RID: 3870
		private static readonly IntPtr NativeMethodInfoPtr_GetMainLightIndex_Private_Static_Int32_UniversalRenderPipelineAsset_NativeArray_1_VisibleLight_0;

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeMethodInfoPtr_SetupPerFrameShaderConstants_Private_Static_Void_0;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeMethodInfoPtr_CheckAndApplyDebugSettings_Private_Static_Void_byref_RenderingData_0;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeMethodInfoPtr_ResolveUpscalingFilterSelection_Private_Static_ImageUpscalingFilter_Vector2_Single_UpscalingFilterSelection_0;

		// Token: 0x04000F22 RID: 3874
		private static readonly IntPtr NativeMethodInfoPtr_IsGameCamera_Public_Static_Boolean_Camera_0;

		// Token: 0x04000F23 RID: 3875
		private static readonly IntPtr NativeMethodInfoPtr_IsStereoEnabled_Public_Static_Boolean_Camera_0;

		// Token: 0x04000F24 RID: 3876
		private static readonly IntPtr NativeMethodInfoPtr_get_asset_Public_Static_get_UniversalRenderPipelineAsset_0;

		// Token: 0x04000F25 RID: 3877
		private static readonly IntPtr NativeMethodInfoPtr_IsMultiPassStereoEnabled_Private_Static_Boolean_Camera_0;

		// Token: 0x04000F26 RID: 3878
		private static readonly IntPtr NativeMethodInfoPtr_SortCameras_Private_Void_List_1_Camera_0;

		// Token: 0x04000F27 RID: 3879
		private static readonly IntPtr NativeMethodInfoPtr_MakeRenderTextureGraphicsFormat_Private_Static_GraphicsFormat_Boolean_Boolean_0;

		// Token: 0x04000F28 RID: 3880
		private static readonly IntPtr NativeMethodInfoPtr_MakeUnormRenderTextureGraphicsFormat_Internal_Static_GraphicsFormat_0;

		// Token: 0x04000F29 RID: 3881
		private static readonly IntPtr NativeMethodInfoPtr_CreateRenderTextureDescriptor_Private_Static_RenderTextureDescriptor_Camera_Single_Boolean_Int32_Boolean_Boolean_0;

		// Token: 0x04000F2A RID: 3882
		private static readonly IntPtr NativeMethodInfoPtr_GetLightAttenuationAndSpotDirection_Public_Static_Void_LightType_Single_Matrix4x4_Single_Nullable_1_Single_byref_Vector4_byref_Vector4_0;

		// Token: 0x04000F2B RID: 3883
		private static readonly IntPtr NativeMethodInfoPtr_InitializeLightConstants_Common_Public_Static_Void_NativeArray_1_VisibleLight_Int32_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_byref_Vector4_0;

		// Token: 0x0200016A RID: 362
		public static class Profiling : Object
		{
			// Token: 0x06001502 RID: 5378 RVA: 0x0005E65C File Offset: 0x0005C85C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737574, XrefRangeEnd = 737595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static ProfilingSampler TryGetOrAddCameraSampler(Camera camera)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.Profiling.NativeMethodInfoPtr_TryGetOrAddCameraSampler_Public_Static_ProfilingSampler_Camera_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr3) : null;
				}
			}

			// Token: 0x06001503 RID: 5379 RVA: 0x0005E6BC File Offset: 0x0005C8BC
			// Note: this type is marked as 'beforefieldinit'.
			static Profiling()
			{
				Il2CppClassPointerStore<UniversalRenderPipeline.Profiling>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "Profiling");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling>.NativeClassPtr);
				UniversalRenderPipeline.Profiling.NativeFieldInfoPtr_s_HashSamplerCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling>.NativeClassPtr, "s_HashSamplerCache");
				UniversalRenderPipeline.Profiling.NativeFieldInfoPtr_unknownSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling>.NativeClassPtr, "unknownSampler");
				UniversalRenderPipeline.Profiling.NativeMethodInfoPtr_TryGetOrAddCameraSampler_Public_Static_ProfilingSampler_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling>.NativeClassPtr, 100665268);
			}

			// Token: 0x06001504 RID: 5380 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public Profiling(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700075E RID: 1886
			// (get) Token: 0x06001505 RID: 5381 RVA: 0x0005E724 File Offset: 0x0005C924
			// (set) Token: 0x06001506 RID: 5382 RVA: 0x0005E74F File Offset: 0x0005C94F
			public unsafe static Dictionary<int, ProfilingSampler> s_HashSamplerCache
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.NativeFieldInfoPtr_s_HashSamplerCache, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ProfilingSampler>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.NativeFieldInfoPtr_s_HashSamplerCache, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700075F RID: 1887
			// (get) Token: 0x06001507 RID: 5383 RVA: 0x0005E764 File Offset: 0x0005C964
			// (set) Token: 0x06001508 RID: 5384 RVA: 0x0005E78F File Offset: 0x0005C98F
			public unsafe static ProfilingSampler unknownSampler
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.NativeFieldInfoPtr_unknownSampler, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.NativeFieldInfoPtr_unknownSampler, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F2C RID: 3884
			private static readonly IntPtr NativeFieldInfoPtr_s_HashSamplerCache;

			// Token: 0x04000F2D RID: 3885
			private static readonly IntPtr NativeFieldInfoPtr_unknownSampler;

			// Token: 0x04000F2E RID: 3886
			private static readonly IntPtr NativeMethodInfoPtr_TryGetOrAddCameraSampler_Public_Static_ProfilingSampler_Camera_0;

			// Token: 0x0200016B RID: 363
			public static class Pipeline : Object
			{
				// Token: 0x06001509 RID: 5385 RVA: 0x0005E7A4 File Offset: 0x0005C9A4
				// Note: this type is marked as 'beforefieldinit'.
				static Pipeline()
				{
					Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling>.NativeClassPtr, "Pipeline");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr);
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_beginContextRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "beginContextRendering");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_endContextRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "endContextRendering");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_beginCameraRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "beginCameraRendering");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_endCameraRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "endCameraRendering");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "k_Name");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeCameraData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "initializeCameraData");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeStackedCameraData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "initializeStackedCameraData");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeAdditionalCameraData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "initializeAdditionalCameraData");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeRenderingData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "initializeRenderingData");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeShadowData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "initializeShadowData");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeLightData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "initializeLightData");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_getPerObjectLightFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "getPerObjectLightFlags");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_getMainLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "getMainLightIndex");
					UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_setupPerFrameShaderConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "setupPerFrameShaderConstants");
				}

				// Token: 0x0600150A RID: 5386 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public Pipeline(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000760 RID: 1888
				// (get) Token: 0x0600150B RID: 5387 RVA: 0x0005E8E8 File Offset: 0x0005CAE8
				// (set) Token: 0x0600150C RID: 5388 RVA: 0x0005E913 File Offset: 0x0005CB13
				public unsafe static ProfilingSampler beginContextRendering
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_beginContextRendering, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_beginContextRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000761 RID: 1889
				// (get) Token: 0x0600150D RID: 5389 RVA: 0x0005E928 File Offset: 0x0005CB28
				// (set) Token: 0x0600150E RID: 5390 RVA: 0x0005E953 File Offset: 0x0005CB53
				public unsafe static ProfilingSampler endContextRendering
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_endContextRendering, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_endContextRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000762 RID: 1890
				// (get) Token: 0x0600150F RID: 5391 RVA: 0x0005E968 File Offset: 0x0005CB68
				// (set) Token: 0x06001510 RID: 5392 RVA: 0x0005E993 File Offset: 0x0005CB93
				public unsafe static ProfilingSampler beginCameraRendering
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_beginCameraRendering, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_beginCameraRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000763 RID: 1891
				// (get) Token: 0x06001511 RID: 5393 RVA: 0x0005E9A8 File Offset: 0x0005CBA8
				// (set) Token: 0x06001512 RID: 5394 RVA: 0x0005E9D3 File Offset: 0x0005CBD3
				public unsafe static ProfilingSampler endCameraRendering
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_endCameraRendering, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_endCameraRendering, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000764 RID: 1892
				// (get) Token: 0x06001513 RID: 5395 RVA: 0x0005E9E8 File Offset: 0x0005CBE8
				// (set) Token: 0x06001514 RID: 5396 RVA: 0x0005EA08 File Offset: 0x0005CC08
				public unsafe static string k_Name
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
						return IL2CPP.Il2CppStringToManaged(intPtr);
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x17000765 RID: 1893
				// (get) Token: 0x06001515 RID: 5397 RVA: 0x0005EA20 File Offset: 0x0005CC20
				// (set) Token: 0x06001516 RID: 5398 RVA: 0x0005EA4B File Offset: 0x0005CC4B
				public unsafe static ProfilingSampler initializeCameraData
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeCameraData, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeCameraData, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000766 RID: 1894
				// (get) Token: 0x06001517 RID: 5399 RVA: 0x0005EA60 File Offset: 0x0005CC60
				// (set) Token: 0x06001518 RID: 5400 RVA: 0x0005EA8B File Offset: 0x0005CC8B
				public unsafe static ProfilingSampler initializeStackedCameraData
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeStackedCameraData, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeStackedCameraData, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000767 RID: 1895
				// (get) Token: 0x06001519 RID: 5401 RVA: 0x0005EAA0 File Offset: 0x0005CCA0
				// (set) Token: 0x0600151A RID: 5402 RVA: 0x0005EACB File Offset: 0x0005CCCB
				public unsafe static ProfilingSampler initializeAdditionalCameraData
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeAdditionalCameraData, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeAdditionalCameraData, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000768 RID: 1896
				// (get) Token: 0x0600151B RID: 5403 RVA: 0x0005EAE0 File Offset: 0x0005CCE0
				// (set) Token: 0x0600151C RID: 5404 RVA: 0x0005EB0B File Offset: 0x0005CD0B
				public unsafe static ProfilingSampler initializeRenderingData
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeRenderingData, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeRenderingData, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x17000769 RID: 1897
				// (get) Token: 0x0600151D RID: 5405 RVA: 0x0005EB20 File Offset: 0x0005CD20
				// (set) Token: 0x0600151E RID: 5406 RVA: 0x0005EB4B File Offset: 0x0005CD4B
				public unsafe static ProfilingSampler initializeShadowData
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeShadowData, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeShadowData, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700076A RID: 1898
				// (get) Token: 0x0600151F RID: 5407 RVA: 0x0005EB60 File Offset: 0x0005CD60
				// (set) Token: 0x06001520 RID: 5408 RVA: 0x0005EB8B File Offset: 0x0005CD8B
				public unsafe static ProfilingSampler initializeLightData
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeLightData, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_initializeLightData, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700076B RID: 1899
				// (get) Token: 0x06001521 RID: 5409 RVA: 0x0005EBA0 File Offset: 0x0005CDA0
				// (set) Token: 0x06001522 RID: 5410 RVA: 0x0005EBCB File Offset: 0x0005CDCB
				public unsafe static ProfilingSampler getPerObjectLightFlags
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_getPerObjectLightFlags, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_getPerObjectLightFlags, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700076C RID: 1900
				// (get) Token: 0x06001523 RID: 5411 RVA: 0x0005EBE0 File Offset: 0x0005CDE0
				// (set) Token: 0x06001524 RID: 5412 RVA: 0x0005EC0B File Offset: 0x0005CE0B
				public unsafe static ProfilingSampler getMainLightIndex
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_getMainLightIndex, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_getMainLightIndex, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x1700076D RID: 1901
				// (get) Token: 0x06001525 RID: 5413 RVA: 0x0005EC20 File Offset: 0x0005CE20
				// (set) Token: 0x06001526 RID: 5414 RVA: 0x0005EC4B File Offset: 0x0005CE4B
				public unsafe static ProfilingSampler setupPerFrameShaderConstants
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_setupPerFrameShaderConstants, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.NativeFieldInfoPtr_setupPerFrameShaderConstants, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000F2F RID: 3887
				private static readonly IntPtr NativeFieldInfoPtr_beginContextRendering;

				// Token: 0x04000F30 RID: 3888
				private static readonly IntPtr NativeFieldInfoPtr_endContextRendering;

				// Token: 0x04000F31 RID: 3889
				private static readonly IntPtr NativeFieldInfoPtr_beginCameraRendering;

				// Token: 0x04000F32 RID: 3890
				private static readonly IntPtr NativeFieldInfoPtr_endCameraRendering;

				// Token: 0x04000F33 RID: 3891
				private static readonly IntPtr NativeFieldInfoPtr_k_Name;

				// Token: 0x04000F34 RID: 3892
				private static readonly IntPtr NativeFieldInfoPtr_initializeCameraData;

				// Token: 0x04000F35 RID: 3893
				private static readonly IntPtr NativeFieldInfoPtr_initializeStackedCameraData;

				// Token: 0x04000F36 RID: 3894
				private static readonly IntPtr NativeFieldInfoPtr_initializeAdditionalCameraData;

				// Token: 0x04000F37 RID: 3895
				private static readonly IntPtr NativeFieldInfoPtr_initializeRenderingData;

				// Token: 0x04000F38 RID: 3896
				private static readonly IntPtr NativeFieldInfoPtr_initializeShadowData;

				// Token: 0x04000F39 RID: 3897
				private static readonly IntPtr NativeFieldInfoPtr_initializeLightData;

				// Token: 0x04000F3A RID: 3898
				private static readonly IntPtr NativeFieldInfoPtr_getPerObjectLightFlags;

				// Token: 0x04000F3B RID: 3899
				private static readonly IntPtr NativeFieldInfoPtr_getMainLightIndex;

				// Token: 0x04000F3C RID: 3900
				private static readonly IntPtr NativeFieldInfoPtr_setupPerFrameShaderConstants;

				// Token: 0x0200016C RID: 364
				public static class Renderer : Object
				{
					// Token: 0x06001527 RID: 5415 RVA: 0x0005EC60 File Offset: 0x0005CE60
					// Note: this type is marked as 'beforefieldinit'.
					static Renderer()
					{
						Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Renderer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "Renderer");
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Renderer>.NativeClassPtr);
						UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Renderer>.NativeClassPtr, "k_Name");
						UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_setupCullingParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Renderer>.NativeClassPtr, "setupCullingParameters");
						UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_setup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Renderer>.NativeClassPtr, "setup");
					}

					// Token: 0x06001528 RID: 5416 RVA: 0x00003CC3 File Offset: 0x00001EC3
					public Renderer(IntPtr pointer)
						: base(pointer)
					{
					}

					// Token: 0x1700076E RID: 1902
					// (get) Token: 0x06001529 RID: 5417 RVA: 0x0005ECC8 File Offset: 0x0005CEC8
					// (set) Token: 0x0600152A RID: 5418 RVA: 0x0005ECE8 File Offset: 0x0005CEE8
					public unsafe static string k_Name
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
							return IL2CPP.Il2CppStringToManaged(intPtr);
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
						}
					}

					// Token: 0x1700076F RID: 1903
					// (get) Token: 0x0600152B RID: 5419 RVA: 0x0005ED00 File Offset: 0x0005CF00
					// (set) Token: 0x0600152C RID: 5420 RVA: 0x0005ED2B File Offset: 0x0005CF2B
					public unsafe static ProfilingSampler setupCullingParameters
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_setupCullingParameters, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_setupCullingParameters, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x17000770 RID: 1904
					// (get) Token: 0x0600152D RID: 5421 RVA: 0x0005ED40 File Offset: 0x0005CF40
					// (set) Token: 0x0600152E RID: 5422 RVA: 0x0005ED6B File Offset: 0x0005CF6B
					public unsafe static ProfilingSampler setup
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_setup, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.Renderer.NativeFieldInfoPtr_setup, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x04000F3D RID: 3901
					private static readonly IntPtr NativeFieldInfoPtr_k_Name;

					// Token: 0x04000F3E RID: 3902
					private static readonly IntPtr NativeFieldInfoPtr_setupCullingParameters;

					// Token: 0x04000F3F RID: 3903
					private static readonly IntPtr NativeFieldInfoPtr_setup;
				}

				// Token: 0x0200016D RID: 365
				public static class Context : Object
				{
					// Token: 0x0600152F RID: 5423 RVA: 0x0005ED80 File Offset: 0x0005CF80
					// Note: this type is marked as 'beforefieldinit'.
					static Context()
					{
						Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Context>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "Context");
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Context>.NativeClassPtr);
						UniversalRenderPipeline.Profiling.Pipeline.Context.NativeFieldInfoPtr_k_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Context>.NativeClassPtr, "k_Name");
						UniversalRenderPipeline.Profiling.Pipeline.Context.NativeFieldInfoPtr_submit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.Context>.NativeClassPtr, "submit");
					}

					// Token: 0x06001530 RID: 5424 RVA: 0x00003CC3 File Offset: 0x00001EC3
					public Context(IntPtr pointer)
						: base(pointer)
					{
					}

					// Token: 0x17000771 RID: 1905
					// (get) Token: 0x06001531 RID: 5425 RVA: 0x0005EDD4 File Offset: 0x0005CFD4
					// (set) Token: 0x06001532 RID: 5426 RVA: 0x0005EDF4 File Offset: 0x0005CFF4
					public unsafe static string k_Name
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.Context.NativeFieldInfoPtr_k_Name, (void*)(&intPtr));
							return IL2CPP.Il2CppStringToManaged(intPtr);
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.Context.NativeFieldInfoPtr_k_Name, IL2CPP.ManagedStringToIl2Cpp(value));
						}
					}

					// Token: 0x17000772 RID: 1906
					// (get) Token: 0x06001533 RID: 5427 RVA: 0x0005EE0C File Offset: 0x0005D00C
					// (set) Token: 0x06001534 RID: 5428 RVA: 0x0005EE37 File Offset: 0x0005D037
					public unsafe static ProfilingSampler submit
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.Context.NativeFieldInfoPtr_submit, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.Context.NativeFieldInfoPtr_submit, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x04000F40 RID: 3904
					private static readonly IntPtr NativeFieldInfoPtr_k_Name;

					// Token: 0x04000F41 RID: 3905
					private static readonly IntPtr NativeFieldInfoPtr_submit;
				}

				// Token: 0x0200016E RID: 366
				public static class XR : Object
				{
					// Token: 0x06001535 RID: 5429 RVA: 0x0005EE4C File Offset: 0x0005D04C
					// Note: this type is marked as 'beforefieldinit'.
					static XR()
					{
						Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.XR>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline>.NativeClassPtr, "XR");
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.XR>.NativeClassPtr);
						UniversalRenderPipeline.Profiling.Pipeline.XR.NativeFieldInfoPtr_mirrorView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.Profiling.Pipeline.XR>.NativeClassPtr, "mirrorView");
					}

					// Token: 0x06001536 RID: 5430 RVA: 0x00003CC3 File Offset: 0x00001EC3
					public XR(IntPtr pointer)
						: base(pointer)
					{
					}

					// Token: 0x17000773 RID: 1907
					// (get) Token: 0x06001537 RID: 5431 RVA: 0x0005EE80 File Offset: 0x0005D080
					// (set) Token: 0x06001538 RID: 5432 RVA: 0x0005EEAB File Offset: 0x0005D0AB
					public unsafe static ProfilingSampler mirrorView
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.Profiling.Pipeline.XR.NativeFieldInfoPtr_mirrorView, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.Profiling.Pipeline.XR.NativeFieldInfoPtr_mirrorView, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x04000F42 RID: 3906
					private static readonly IntPtr NativeFieldInfoPtr_mirrorView;
				}
			}
		}

		// Token: 0x0200016F RID: 367
		[ObfuscatedName("UnityEngine.Rendering.Universal.UniversalRenderPipeline/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique : Object
		{
			// Token: 0x06001539 RID: 5433 RVA: 0x0005EEC0 File Offset: 0x0005D0C0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600153A RID: 5434 RVA: 0x0005EF0C File Offset: 0x0005D10C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737595, XrefRangeEnd = 737597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int __ctor_b__29_0(Camera camera1, Camera camera2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr___ctor_b__29_0_Internal_Int32_Camera_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600153B RID: 5435 RVA: 0x0005EF8C File Offset: 0x0005D18C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 737597, XrefRangeEnd = 737621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__74_0(Il2CppReferenceArray<Light> requests, NativeArray<LightDataGI> lightsOutput)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(requests);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lightsOutput));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr___cctor_b__74_0_Internal_Void_Il2CppReferenceArray_1_Light_NativeArray_1_LightDataGI_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600153C RID: 5436 RVA: 0x0005F004 File Offset: 0x0005D204
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique()
			{
				Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalRenderPipeline>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr);
				UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, "<>9");
				UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, "<>9__29_0");
				UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100665275);
				UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr___ctor_b__29_0_Internal_Int32_Camera_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100665276);
				UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr___cctor_b__74_0_Internal_Void_Il2CppReferenceArray_1_Light_NativeArray_1_LightDataGI_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100665277);
			}

			// Token: 0x0600153D RID: 5437 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000774 RID: 1908
			// (get) Token: 0x0600153E RID: 5438 RVA: 0x0005F094 File Offset: 0x0005D294
			// (set) Token: 0x0600153F RID: 5439 RVA: 0x0005F0BF File Offset: 0x0005D2BF
			public unsafe static UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000775 RID: 1909
			// (get) Token: 0x06001540 RID: 5440 RVA: 0x0005F0D4 File Offset: 0x0005D2D4
			// (set) Token: 0x06001541 RID: 5441 RVA: 0x0005F0FF File Offset: 0x0005D2FF
			public unsafe static Comparison<Camera> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Camera>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalRenderPipeline.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F43 RID: 3907
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000F44 RID: 3908
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x04000F45 RID: 3909
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000F46 RID: 3910
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__29_0_Internal_Int32_Camera_Camera_0;

			// Token: 0x04000F47 RID: 3911
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__74_0_Internal_Void_Il2CppReferenceArray_1_Light_NativeArray_1_LightDataGI_0;
		}
	}
}
