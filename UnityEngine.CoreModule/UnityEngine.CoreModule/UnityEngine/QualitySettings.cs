using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x0200022F RID: 559
	public sealed class QualitySettings : Object
	{
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00024B55 File Offset: 0x00022D55
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x00024288 File Offset: 0x00022488
		public unsafe static ShadowQuality shadows
		{
			get
			{
				return QualitySettings.get_shadowsDelegateField();
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 762980, RefRangeEnd = 762981, XrefRangeStart = 762978, XrefRangeEnd = 762980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_set_shadows_Public_Static_set_Void_ShadowQuality_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x000242D0 File Offset: 0x000224D0
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x00024BD1 File Offset: 0x00022DD1
		public unsafe static ShadowmaskMode shadowmaskMode
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 762983, RefRangeEnd = 762985, XrefRangeStart = 762981, XrefRangeEnd = 762983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_shadowmaskMode_Public_Static_get_ShadowmaskMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				QualitySettings.set_shadowmaskModeDelegateField(value);
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x00024314 File Offset: 0x00022514
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x00024358 File Offset: 0x00022558
		public unsafe static int vSyncCount
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 762987, RefRangeEnd = 762992, XrefRangeStart = 762985, XrefRangeEnd = 762987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_vSyncCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 762994, RefRangeEnd = 763003, XrefRangeStart = 762992, XrefRangeEnd = 762994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_set_vSyncCount_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x000243A0 File Offset: 0x000225A0
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x000243E4 File Offset: 0x000225E4
		public unsafe static int antiAliasing
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 763005, RefRangeEnd = 763009, XrefRangeStart = 763003, XrefRangeEnd = 763005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_antiAliasing_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 763011, RefRangeEnd = 763012, XrefRangeStart = 763009, XrefRangeEnd = 763011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_set_antiAliasing_Public_Static_set_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0002442C File Offset: 0x0002262C
		// (set) Token: 0x06000BAF RID: 2991 RVA: 0x00024DA2 File Offset: 0x00022FA2
		public unsafe static bool billboardsFaceCameraPosition
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 763014, RefRangeEnd = 763016, XrefRangeStart = 763012, XrefRangeEnd = 763014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_billboardsFaceCameraPosition_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				QualitySettings.set_billboardsFaceCameraPositionDelegateField(value);
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x00024470 File Offset: 0x00022670
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00024FA6 File Offset: 0x000231A6
		public unsafe static int maxQueuedFrames
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 763018, RefRangeEnd = 763019, XrefRangeStart = 763016, XrefRangeEnd = 763018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_maxQueuedFrames_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				QualitySettings.set_maxQueuedFramesDelegateField(value);
			}
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000244B4 File Offset: 0x000226B4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 763021, RefRangeEnd = 763037, XrefRangeStart = 763019, XrefRangeEnd = 763021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetQualityLevel()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_GetQualityLevel_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x000244F8 File Offset: 0x000226F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 763039, RefRangeEnd = 763040, XrefRangeStart = 763037, XrefRangeEnd = 763039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetQualityLevel(int index, bool applyExpensiveChanges)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref applyExpensiveChanges;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_SetQualityLevel_Public_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00024550 File Offset: 0x00022750
		public unsafe static Il2CppStringArray names
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 763042, RefRangeEnd = 763058, XrefRangeStart = 763040, XrefRangeEnd = 763042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_names_Public_Static_get_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x00024598 File Offset: 0x00022798
		public unsafe static ColorSpace activeColorSpace
		{
			[CallerCount(107)]
			[CachedScanResults(RefRangeStart = 763060, RefRangeEnd = 763167, XrefRangeStart = 763058, XrefRangeEnd = 763060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QualitySettings.NativeMethodInfoPtr_get_activeColorSpace_Public_Static_get_ColorSpace_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x000245DC File Offset: 0x000227DC
		// Note: this type is marked as 'beforefieldinit'.
		static QualitySettings()
		{
			Il2CppClassPointerStore<QualitySettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "QualitySettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr);
			QualitySettings.NativeMethodInfoPtr_set_shadows_Public_Static_set_Void_ShadowQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664060);
			QualitySettings.NativeMethodInfoPtr_get_shadowmaskMode_Public_Static_get_ShadowmaskMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664061);
			QualitySettings.NativeMethodInfoPtr_get_vSyncCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664062);
			QualitySettings.NativeMethodInfoPtr_set_vSyncCount_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664063);
			QualitySettings.NativeMethodInfoPtr_get_antiAliasing_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664064);
			QualitySettings.NativeMethodInfoPtr_set_antiAliasing_Public_Static_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664065);
			QualitySettings.NativeMethodInfoPtr_get_billboardsFaceCameraPosition_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664066);
			QualitySettings.NativeMethodInfoPtr_get_maxQueuedFrames_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664067);
			QualitySettings.NativeMethodInfoPtr_GetQualityLevel_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664068);
			QualitySettings.NativeMethodInfoPtr_SetQualityLevel_Public_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664069);
			QualitySettings.NativeMethodInfoPtr_get_names_Public_Static_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664070);
			QualitySettings.NativeMethodInfoPtr_get_activeColorSpace_Public_Static_get_ColorSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QualitySettings>.NativeClassPtr, 100664071);
			QualitySettings.get_pixelLightCountDelegateField = IL2CPP.ResolveICall<QualitySettings.get_pixelLightCountDelegate>("UnityEngine.QualitySettings::get_pixelLightCount");
			QualitySettings.set_pixelLightCountDelegateField = IL2CPP.ResolveICall<QualitySettings.set_pixelLightCountDelegate>("UnityEngine.QualitySettings::set_pixelLightCount");
			QualitySettings.get_shadowsDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowsDelegate>("UnityEngine.QualitySettings::get_shadows");
			QualitySettings.get_shadowProjectionDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowProjectionDelegate>("UnityEngine.QualitySettings::get_shadowProjection");
			QualitySettings.set_shadowProjectionDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowProjectionDelegate>("UnityEngine.QualitySettings::set_shadowProjection");
			QualitySettings.get_shadowCascadesDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowCascadesDelegate>("UnityEngine.QualitySettings::get_shadowCascades");
			QualitySettings.set_shadowCascadesDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowCascadesDelegate>("UnityEngine.QualitySettings::set_shadowCascades");
			QualitySettings.get_shadowDistanceDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowDistanceDelegate>("UnityEngine.QualitySettings::get_shadowDistance");
			QualitySettings.set_shadowDistanceDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowDistanceDelegate>("UnityEngine.QualitySettings::set_shadowDistance");
			QualitySettings.get_shadowResolutionDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowResolutionDelegate>("UnityEngine.QualitySettings::get_shadowResolution");
			QualitySettings.set_shadowResolutionDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowResolutionDelegate>("UnityEngine.QualitySettings::set_shadowResolution");
			QualitySettings.set_shadowmaskModeDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowmaskModeDelegate>("UnityEngine.QualitySettings::set_shadowmaskMode");
			QualitySettings.get_shadowNearPlaneOffsetDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowNearPlaneOffsetDelegate>("UnityEngine.QualitySettings::get_shadowNearPlaneOffset");
			QualitySettings.set_shadowNearPlaneOffsetDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowNearPlaneOffsetDelegate>("UnityEngine.QualitySettings::set_shadowNearPlaneOffset");
			QualitySettings.get_shadowCascade2SplitDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowCascade2SplitDelegate>("UnityEngine.QualitySettings::get_shadowCascade2Split");
			QualitySettings.set_shadowCascade2SplitDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowCascade2SplitDelegate>("UnityEngine.QualitySettings::set_shadowCascade2Split");
			QualitySettings.get_lodBiasDelegateField = IL2CPP.ResolveICall<QualitySettings.get_lodBiasDelegate>("UnityEngine.QualitySettings::get_lodBias");
			QualitySettings.set_lodBiasDelegateField = IL2CPP.ResolveICall<QualitySettings.set_lodBiasDelegate>("UnityEngine.QualitySettings::set_lodBias");
			QualitySettings.get_anisotropicFilteringDelegateField = IL2CPP.ResolveICall<QualitySettings.get_anisotropicFilteringDelegate>("UnityEngine.QualitySettings::get_anisotropicFiltering");
			QualitySettings.set_anisotropicFilteringDelegateField = IL2CPP.ResolveICall<QualitySettings.set_anisotropicFilteringDelegate>("UnityEngine.QualitySettings::set_anisotropicFiltering");
			QualitySettings.get_masterTextureLimitDelegateField = IL2CPP.ResolveICall<QualitySettings.get_masterTextureLimitDelegate>("UnityEngine.QualitySettings::get_masterTextureLimit");
			QualitySettings.set_masterTextureLimitDelegateField = IL2CPP.ResolveICall<QualitySettings.set_masterTextureLimitDelegate>("UnityEngine.QualitySettings::set_masterTextureLimit");
			QualitySettings.get_maximumLODLevelDelegateField = IL2CPP.ResolveICall<QualitySettings.get_maximumLODLevelDelegate>("UnityEngine.QualitySettings::get_maximumLODLevel");
			QualitySettings.set_maximumLODLevelDelegateField = IL2CPP.ResolveICall<QualitySettings.set_maximumLODLevelDelegate>("UnityEngine.QualitySettings::set_maximumLODLevel");
			QualitySettings.get_particleRaycastBudgetDelegateField = IL2CPP.ResolveICall<QualitySettings.get_particleRaycastBudgetDelegate>("UnityEngine.QualitySettings::get_particleRaycastBudget");
			QualitySettings.set_particleRaycastBudgetDelegateField = IL2CPP.ResolveICall<QualitySettings.set_particleRaycastBudgetDelegate>("UnityEngine.QualitySettings::set_particleRaycastBudget");
			QualitySettings.get_softParticlesDelegateField = IL2CPP.ResolveICall<QualitySettings.get_softParticlesDelegate>("UnityEngine.QualitySettings::get_softParticles");
			QualitySettings.set_softParticlesDelegateField = IL2CPP.ResolveICall<QualitySettings.set_softParticlesDelegate>("UnityEngine.QualitySettings::set_softParticles");
			QualitySettings.get_softVegetationDelegateField = IL2CPP.ResolveICall<QualitySettings.get_softVegetationDelegate>("UnityEngine.QualitySettings::get_softVegetation");
			QualitySettings.set_softVegetationDelegateField = IL2CPP.ResolveICall<QualitySettings.set_softVegetationDelegate>("UnityEngine.QualitySettings::set_softVegetation");
			QualitySettings.get_realtimeGICPUUsageDelegateField = IL2CPP.ResolveICall<QualitySettings.get_realtimeGICPUUsageDelegate>("UnityEngine.QualitySettings::get_realtimeGICPUUsage");
			QualitySettings.set_realtimeGICPUUsageDelegateField = IL2CPP.ResolveICall<QualitySettings.set_realtimeGICPUUsageDelegate>("UnityEngine.QualitySettings::set_realtimeGICPUUsage");
			QualitySettings.get_asyncUploadTimeSliceDelegateField = IL2CPP.ResolveICall<QualitySettings.get_asyncUploadTimeSliceDelegate>("UnityEngine.QualitySettings::get_asyncUploadTimeSlice");
			QualitySettings.set_asyncUploadTimeSliceDelegateField = IL2CPP.ResolveICall<QualitySettings.set_asyncUploadTimeSliceDelegate>("UnityEngine.QualitySettings::set_asyncUploadTimeSlice");
			QualitySettings.get_asyncUploadBufferSizeDelegateField = IL2CPP.ResolveICall<QualitySettings.get_asyncUploadBufferSizeDelegate>("UnityEngine.QualitySettings::get_asyncUploadBufferSize");
			QualitySettings.set_asyncUploadBufferSizeDelegateField = IL2CPP.ResolveICall<QualitySettings.set_asyncUploadBufferSizeDelegate>("UnityEngine.QualitySettings::set_asyncUploadBufferSize");
			QualitySettings.get_asyncUploadPersistentBufferDelegateField = IL2CPP.ResolveICall<QualitySettings.get_asyncUploadPersistentBufferDelegate>("UnityEngine.QualitySettings::get_asyncUploadPersistentBuffer");
			QualitySettings.set_asyncUploadPersistentBufferDelegateField = IL2CPP.ResolveICall<QualitySettings.set_asyncUploadPersistentBufferDelegate>("UnityEngine.QualitySettings::set_asyncUploadPersistentBuffer");
			QualitySettings.SetLODSettingsDelegateField = IL2CPP.ResolveICall<QualitySettings.SetLODSettingsDelegate>("UnityEngine.QualitySettings::SetLODSettings");
			QualitySettings.get_realtimeReflectionProbesDelegateField = IL2CPP.ResolveICall<QualitySettings.get_realtimeReflectionProbesDelegate>("UnityEngine.QualitySettings::get_realtimeReflectionProbes");
			QualitySettings.set_realtimeReflectionProbesDelegateField = IL2CPP.ResolveICall<QualitySettings.set_realtimeReflectionProbesDelegate>("UnityEngine.QualitySettings::set_realtimeReflectionProbes");
			QualitySettings.set_billboardsFaceCameraPositionDelegateField = IL2CPP.ResolveICall<QualitySettings.set_billboardsFaceCameraPositionDelegate>("UnityEngine.QualitySettings::set_billboardsFaceCameraPosition");
			QualitySettings.get_resolutionScalingFixedDPIFactorDelegateField = IL2CPP.ResolveICall<QualitySettings.get_resolutionScalingFixedDPIFactorDelegate>("UnityEngine.QualitySettings::get_resolutionScalingFixedDPIFactor");
			QualitySettings.set_resolutionScalingFixedDPIFactorDelegateField = IL2CPP.ResolveICall<QualitySettings.set_resolutionScalingFixedDPIFactorDelegate>("UnityEngine.QualitySettings::set_resolutionScalingFixedDPIFactor");
			QualitySettings.get_INTERNAL_renderPipelineDelegateField = IL2CPP.ResolveICall<QualitySettings.get_INTERNAL_renderPipelineDelegate>("UnityEngine.QualitySettings::get_INTERNAL_renderPipeline");
			QualitySettings.set_INTERNAL_renderPipelineDelegateField = IL2CPP.ResolveICall<QualitySettings.set_INTERNAL_renderPipelineDelegate>("UnityEngine.QualitySettings::set_INTERNAL_renderPipeline");
			QualitySettings.InternalGetRenderPipelineAssetAtDelegateField = IL2CPP.ResolveICall<QualitySettings.InternalGetRenderPipelineAssetAtDelegate>("UnityEngine.QualitySettings::InternalGetRenderPipelineAssetAt");
			QualitySettings.get_blendWeightsDelegateField = IL2CPP.ResolveICall<QualitySettings.get_blendWeightsDelegate>("UnityEngine.QualitySettings::get_blendWeights");
			QualitySettings.set_blendWeightsDelegateField = IL2CPP.ResolveICall<QualitySettings.set_blendWeightsDelegate>("UnityEngine.QualitySettings::set_blendWeights");
			QualitySettings.get_skinWeightsDelegateField = IL2CPP.ResolveICall<QualitySettings.get_skinWeightsDelegate>("UnityEngine.QualitySettings::get_skinWeights");
			QualitySettings.set_skinWeightsDelegateField = IL2CPP.ResolveICall<QualitySettings.set_skinWeightsDelegate>("UnityEngine.QualitySettings::set_skinWeights");
			QualitySettings.get_streamingMipmapsActiveDelegateField = IL2CPP.ResolveICall<QualitySettings.get_streamingMipmapsActiveDelegate>("UnityEngine.QualitySettings::get_streamingMipmapsActive");
			QualitySettings.set_streamingMipmapsActiveDelegateField = IL2CPP.ResolveICall<QualitySettings.set_streamingMipmapsActiveDelegate>("UnityEngine.QualitySettings::set_streamingMipmapsActive");
			QualitySettings.get_streamingMipmapsMemoryBudgetDelegateField = IL2CPP.ResolveICall<QualitySettings.get_streamingMipmapsMemoryBudgetDelegate>("UnityEngine.QualitySettings::get_streamingMipmapsMemoryBudget");
			QualitySettings.set_streamingMipmapsMemoryBudgetDelegateField = IL2CPP.ResolveICall<QualitySettings.set_streamingMipmapsMemoryBudgetDelegate>("UnityEngine.QualitySettings::set_streamingMipmapsMemoryBudget");
			QualitySettings.get_streamingMipmapsRenderersPerFrameDelegateField = IL2CPP.ResolveICall<QualitySettings.get_streamingMipmapsRenderersPerFrameDelegate>("UnityEngine.QualitySettings::get_streamingMipmapsRenderersPerFrame");
			QualitySettings.set_streamingMipmapsRenderersPerFrameDelegateField = IL2CPP.ResolveICall<QualitySettings.set_streamingMipmapsRenderersPerFrameDelegate>("UnityEngine.QualitySettings::set_streamingMipmapsRenderersPerFrame");
			QualitySettings.get_streamingMipmapsMaxLevelReductionDelegateField = IL2CPP.ResolveICall<QualitySettings.get_streamingMipmapsMaxLevelReductionDelegate>("UnityEngine.QualitySettings::get_streamingMipmapsMaxLevelReduction");
			QualitySettings.set_streamingMipmapsMaxLevelReductionDelegateField = IL2CPP.ResolveICall<QualitySettings.set_streamingMipmapsMaxLevelReductionDelegate>("UnityEngine.QualitySettings::set_streamingMipmapsMaxLevelReduction");
			QualitySettings.get_streamingMipmapsAddAllCamerasDelegateField = IL2CPP.ResolveICall<QualitySettings.get_streamingMipmapsAddAllCamerasDelegate>("UnityEngine.QualitySettings::get_streamingMipmapsAddAllCameras");
			QualitySettings.set_streamingMipmapsAddAllCamerasDelegateField = IL2CPP.ResolveICall<QualitySettings.set_streamingMipmapsAddAllCamerasDelegate>("UnityEngine.QualitySettings::set_streamingMipmapsAddAllCameras");
			QualitySettings.get_streamingMipmapsMaxFileIORequestsDelegateField = IL2CPP.ResolveICall<QualitySettings.get_streamingMipmapsMaxFileIORequestsDelegate>("UnityEngine.QualitySettings::get_streamingMipmapsMaxFileIORequests");
			QualitySettings.set_streamingMipmapsMaxFileIORequestsDelegateField = IL2CPP.ResolveICall<QualitySettings.set_streamingMipmapsMaxFileIORequestsDelegate>("UnityEngine.QualitySettings::set_streamingMipmapsMaxFileIORequests");
			QualitySettings.set_maxQueuedFramesDelegateField = IL2CPP.ResolveICall<QualitySettings.set_maxQueuedFramesDelegate>("UnityEngine.QualitySettings::set_maxQueuedFrames");
			QualitySettings.GetQualitySettingsDelegateField = IL2CPP.ResolveICall<QualitySettings.GetQualitySettingsDelegate>("UnityEngine.QualitySettings::GetQualitySettings");
			QualitySettings.get_desiredColorSpaceDelegateField = IL2CPP.ResolveICall<QualitySettings.get_desiredColorSpaceDelegate>("UnityEngine.QualitySettings::get_desiredColorSpace");
			QualitySettings.get_shadowCascade4Split_InjectedDelegateField = IL2CPP.ResolveICall<QualitySettings.get_shadowCascade4Split_InjectedDelegate>("UnityEngine.QualitySettings::get_shadowCascade4Split_Injected");
			QualitySettings.set_shadowCascade4Split_InjectedDelegateField = IL2CPP.ResolveICall<QualitySettings.set_shadowCascade4Split_InjectedDelegate>("UnityEngine.QualitySettings::set_shadowCascade4Split_Injected");
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0001B9E9 File Offset: 0x00019BE9
		public QualitySettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00024AF8 File Offset: 0x00022CF8
		public static void IncreaseLevel(bool applyExpensiveChanges)
		{
			QualitySettings.SetQualityLevel(QualitySettings.GetQualityLevel() + 1, applyExpensiveChanges);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00024B09 File Offset: 0x00022D09
		public static void DecreaseLevel(bool applyExpensiveChanges)
		{
			QualitySettings.SetQualityLevel(QualitySettings.GetQualityLevel() - 1, applyExpensiveChanges);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00024B1A File Offset: 0x00022D1A
		public static void SetQualityLevel(int index)
		{
			QualitySettings.SetQualityLevel(index, true);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x00024B25 File Offset: 0x00022D25
		public static void IncreaseLevel()
		{
			QualitySettings.IncreaseLevel(false);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x00024B2F File Offset: 0x00022D2F
		public static void DecreaseLevel()
		{
			QualitySettings.DecreaseLevel(false);
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00024B39 File Offset: 0x00022D39
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00024B45 File Offset: 0x00022D45
		public static int pixelLightCount
		{
			get
			{
				return QualitySettings.get_pixelLightCountDelegateField();
			}
			set
			{
				QualitySettings.set_pixelLightCountDelegateField(value);
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00024B61 File Offset: 0x00022D61
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00024B6D File Offset: 0x00022D6D
		public static ShadowProjection shadowProjection
		{
			get
			{
				return QualitySettings.get_shadowProjectionDelegateField();
			}
			set
			{
				QualitySettings.set_shadowProjectionDelegateField(value);
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00024B7D File Offset: 0x00022D7D
		// (set) Token: 0x06000B8A RID: 2954 RVA: 0x00024B89 File Offset: 0x00022D89
		public static int shadowCascades
		{
			get
			{
				return QualitySettings.get_shadowCascadesDelegateField();
			}
			set
			{
				QualitySettings.set_shadowCascadesDelegateField(value);
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00024B99 File Offset: 0x00022D99
		// (set) Token: 0x06000B8C RID: 2956 RVA: 0x00024BA5 File Offset: 0x00022DA5
		public static float shadowDistance
		{
			get
			{
				return QualitySettings.get_shadowDistanceDelegateField();
			}
			set
			{
				QualitySettings.set_shadowDistanceDelegateField(value);
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00024BB5 File Offset: 0x00022DB5
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x00024BC1 File Offset: 0x00022DC1
		public static ShadowResolution shadowResolution
		{
			get
			{
				return QualitySettings.get_shadowResolutionDelegateField();
			}
			set
			{
				QualitySettings.set_shadowResolutionDelegateField(value);
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00024BE1 File Offset: 0x00022DE1
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x00024BED File Offset: 0x00022DED
		public static float shadowNearPlaneOffset
		{
			get
			{
				return QualitySettings.get_shadowNearPlaneOffsetDelegateField();
			}
			set
			{
				QualitySettings.set_shadowNearPlaneOffsetDelegateField(value);
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00024BFD File Offset: 0x00022DFD
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00024C09 File Offset: 0x00022E09
		public static float shadowCascade2Split
		{
			get
			{
				return QualitySettings.get_shadowCascade2SplitDelegateField();
			}
			set
			{
				QualitySettings.set_shadowCascade2SplitDelegateField(value);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x00024C1C File Offset: 0x00022E1C
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x00024C31 File Offset: 0x00022E31
		public static Vector3 shadowCascade4Split
		{
			get
			{
				Vector3 vector;
				QualitySettings.get_shadowCascade4Split_Injected(out vector);
				return vector;
			}
			set
			{
				QualitySettings.set_shadowCascade4Split_Injected(ref value);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00024C3A File Offset: 0x00022E3A
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x00024C46 File Offset: 0x00022E46
		public static float lodBias
		{
			get
			{
				return QualitySettings.get_lodBiasDelegateField();
			}
			set
			{
				QualitySettings.set_lodBiasDelegateField(value);
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x00024C56 File Offset: 0x00022E56
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x00024C62 File Offset: 0x00022E62
		public static AnisotropicFiltering anisotropicFiltering
		{
			get
			{
				return QualitySettings.get_anisotropicFilteringDelegateField();
			}
			set
			{
				QualitySettings.set_anisotropicFilteringDelegateField(value);
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00024C72 File Offset: 0x00022E72
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00024C7E File Offset: 0x00022E7E
		public static int masterTextureLimit
		{
			get
			{
				return QualitySettings.get_masterTextureLimitDelegateField();
			}
			set
			{
				QualitySettings.set_masterTextureLimitDelegateField(value);
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00024C8E File Offset: 0x00022E8E
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x00024C9A File Offset: 0x00022E9A
		public static int maximumLODLevel
		{
			get
			{
				return QualitySettings.get_maximumLODLevelDelegateField();
			}
			set
			{
				QualitySettings.set_maximumLODLevelDelegateField(value);
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00024CAA File Offset: 0x00022EAA
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x00024CB6 File Offset: 0x00022EB6
		public static int particleRaycastBudget
		{
			get
			{
				return QualitySettings.get_particleRaycastBudgetDelegateField();
			}
			set
			{
				QualitySettings.set_particleRaycastBudgetDelegateField(value);
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00024CC6 File Offset: 0x00022EC6
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x00024CD2 File Offset: 0x00022ED2
		public static bool softParticles
		{
			get
			{
				return QualitySettings.get_softParticlesDelegateField();
			}
			set
			{
				QualitySettings.set_softParticlesDelegateField(value);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00024CE2 File Offset: 0x00022EE2
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x00024CEE File Offset: 0x00022EEE
		public static bool softVegetation
		{
			get
			{
				return QualitySettings.get_softVegetationDelegateField();
			}
			set
			{
				QualitySettings.set_softVegetationDelegateField(value);
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00024CFE File Offset: 0x00022EFE
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x00024D0A File Offset: 0x00022F0A
		public static int realtimeGICPUUsage
		{
			get
			{
				return QualitySettings.get_realtimeGICPUUsageDelegateField();
			}
			set
			{
				QualitySettings.set_realtimeGICPUUsageDelegateField(value);
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00024D1A File Offset: 0x00022F1A
		// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x00024D26 File Offset: 0x00022F26
		public static int asyncUploadTimeSlice
		{
			get
			{
				return QualitySettings.get_asyncUploadTimeSliceDelegateField();
			}
			set
			{
				QualitySettings.set_asyncUploadTimeSliceDelegateField(value);
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00024D36 File Offset: 0x00022F36
		// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x00024D42 File Offset: 0x00022F42
		public static int asyncUploadBufferSize
		{
			get
			{
				return QualitySettings.get_asyncUploadBufferSizeDelegateField();
			}
			set
			{
				QualitySettings.set_asyncUploadBufferSizeDelegateField(value);
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00024D52 File Offset: 0x00022F52
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x00024D5E File Offset: 0x00022F5E
		public static bool asyncUploadPersistentBuffer
		{
			get
			{
				return QualitySettings.get_asyncUploadPersistentBufferDelegateField();
			}
			set
			{
				QualitySettings.set_asyncUploadPersistentBufferDelegateField(value);
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00024D6E File Offset: 0x00022F6E
		public static void SetLODSettings(float lodBias, int maximumLODLevel, [Optional] bool setDirty)
		{
			QualitySettings.SetLODSettingsDelegateField(lodBias, maximumLODLevel, setDirty);
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00024D86 File Offset: 0x00022F86
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x00024D92 File Offset: 0x00022F92
		public static bool realtimeReflectionProbes
		{
			get
			{
				return QualitySettings.get_realtimeReflectionProbesDelegateField();
			}
			set
			{
				QualitySettings.set_realtimeReflectionProbesDelegateField(value);
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00024DB2 File Offset: 0x00022FB2
		// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x00024DBE File Offset: 0x00022FBE
		public static float resolutionScalingFixedDPIFactor
		{
			get
			{
				return QualitySettings.get_resolutionScalingFixedDPIFactorDelegateField();
			}
			set
			{
				QualitySettings.set_resolutionScalingFixedDPIFactorDelegateField(value);
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x00024DD0 File Offset: 0x00022FD0
		// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x00024DFF File Offset: 0x00022FFF
		public static ScriptableObject INTERNAL_renderPipeline
		{
			get
			{
				IntPtr intPtr = QualitySettings.get_INTERNAL_renderPipelineDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
			}
			set
			{
				QualitySettings.set_INTERNAL_renderPipelineDelegateField(IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x00024E14 File Offset: 0x00023014
		// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x00024E30 File Offset: 0x00023030
		public static UnityEngine.Rendering.RenderPipelineAsset renderPipeline
		{
			get
			{
				return QualitySettings.INTERNAL_renderPipeline.TryCast<UnityEngine.Rendering.RenderPipelineAsset>();
			}
			set
			{
				QualitySettings.INTERNAL_renderPipeline = value;
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00024E3C File Offset: 0x0002303C
		public static ScriptableObject InternalGetRenderPipelineAssetAt(int index)
		{
			IntPtr intPtr = QualitySettings.InternalGetRenderPipelineAssetAtDelegateField(index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr2) : null;
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00024E70 File Offset: 0x00023070
		public static UnityEngine.Rendering.RenderPipelineAsset GetRenderPipelineAssetAt(int index)
		{
			bool flag = index < 0 || index >= QualitySettings.names.Length;
			if (flag)
			{
				throw new IndexOutOfRangeException(string.Format("{0} is out of range [0..{1}[", "index", QualitySettings.names.Length));
			}
			return QualitySettings.InternalGetRenderPipelineAssetAt(index).TryCast<UnityEngine.Rendering.RenderPipelineAsset>();
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x00024EC6 File Offset: 0x000230C6
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x00024ED2 File Offset: 0x000230D2
		public static BlendWeights blendWeights
		{
			get
			{
				return QualitySettings.get_blendWeightsDelegateField();
			}
			set
			{
				QualitySettings.set_blendWeightsDelegateField(value);
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x00024EE2 File Offset: 0x000230E2
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x00024EEE File Offset: 0x000230EE
		public static SkinWeights skinWeights
		{
			get
			{
				return QualitySettings.get_skinWeightsDelegateField();
			}
			set
			{
				QualitySettings.set_skinWeightsDelegateField(value);
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00024EFE File Offset: 0x000230FE
		// (set) Token: 0x06000BBD RID: 3005 RVA: 0x00024F0A File Offset: 0x0002310A
		public static bool streamingMipmapsActive
		{
			get
			{
				return QualitySettings.get_streamingMipmapsActiveDelegateField();
			}
			set
			{
				QualitySettings.set_streamingMipmapsActiveDelegateField(value);
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00024F1A File Offset: 0x0002311A
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x00024F26 File Offset: 0x00023126
		public static float streamingMipmapsMemoryBudget
		{
			get
			{
				return QualitySettings.get_streamingMipmapsMemoryBudgetDelegateField();
			}
			set
			{
				QualitySettings.set_streamingMipmapsMemoryBudgetDelegateField(value);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x00024F36 File Offset: 0x00023136
		// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x00024F42 File Offset: 0x00023142
		public static int streamingMipmapsRenderersPerFrame
		{
			get
			{
				return QualitySettings.get_streamingMipmapsRenderersPerFrameDelegateField();
			}
			set
			{
				QualitySettings.set_streamingMipmapsRenderersPerFrameDelegateField(value);
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x00024F52 File Offset: 0x00023152
		// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x00024F5E File Offset: 0x0002315E
		public static int streamingMipmapsMaxLevelReduction
		{
			get
			{
				return QualitySettings.get_streamingMipmapsMaxLevelReductionDelegateField();
			}
			set
			{
				QualitySettings.set_streamingMipmapsMaxLevelReductionDelegateField(value);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00024F6E File Offset: 0x0002316E
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x00024F7A File Offset: 0x0002317A
		public static bool streamingMipmapsAddAllCameras
		{
			get
			{
				return QualitySettings.get_streamingMipmapsAddAllCamerasDelegateField();
			}
			set
			{
				QualitySettings.set_streamingMipmapsAddAllCamerasDelegateField(value);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00024F8A File Offset: 0x0002318A
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x00024F96 File Offset: 0x00023196
		public static int streamingMipmapsMaxFileIORequests
		{
			get
			{
				return QualitySettings.get_streamingMipmapsMaxFileIORequestsDelegateField();
			}
			set
			{
				QualitySettings.set_streamingMipmapsMaxFileIORequestsDelegateField(value);
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00024FB8 File Offset: 0x000231B8
		public static Object GetQualitySettings()
		{
			IntPtr intPtr = QualitySettings.GetQualitySettingsDelegateField();
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00024FE7 File Offset: 0x000231E7
		public static ColorSpace desiredColorSpace
		{
			get
			{
				return QualitySettings.get_desiredColorSpaceDelegateField();
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x00024FF4 File Offset: 0x000231F4
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x00024B1A File Offset: 0x00022D1A
		public static QualityLevel currentLevel
		{
			get
			{
				return (QualityLevel)QualitySettings.GetQualityLevel();
			}
			set
			{
				QualitySettings.SetQualityLevel((int)value, true);
			}
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0002500B File Offset: 0x0002320B
		public static void get_shadowCascade4Split_Injected(out Vector3 ret)
		{
			QualitySettings.get_shadowCascade4Split_InjectedDelegateField(out ret);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0002501B File Offset: 0x0002321B
		public static void set_shadowCascade4Split_Injected(ref Vector3 value)
		{
			QualitySettings.set_shadowCascade4Split_InjectedDelegateField(ref value);
		}

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_set_shadows_Public_Static_set_Void_ShadowQuality_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowmaskMode_Public_Static_get_ShadowmaskMode_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_get_vSyncCount_Public_Static_get_Int32_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_set_vSyncCount_Public_Static_set_Void_Int32_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_get_antiAliasing_Public_Static_get_Int32_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr_set_antiAliasing_Public_Static_set_Void_Int32_0;

		// Token: 0x040006B6 RID: 1718
		private static readonly IntPtr NativeMethodInfoPtr_get_billboardsFaceCameraPosition_Public_Static_get_Boolean_0;

		// Token: 0x040006B7 RID: 1719
		private static readonly IntPtr NativeMethodInfoPtr_get_maxQueuedFrames_Public_Static_get_Int32_0;

		// Token: 0x040006B8 RID: 1720
		private static readonly IntPtr NativeMethodInfoPtr_GetQualityLevel_Public_Static_Int32_0;

		// Token: 0x040006B9 RID: 1721
		private static readonly IntPtr NativeMethodInfoPtr_SetQualityLevel_Public_Static_Void_Int32_Boolean_0;

		// Token: 0x040006BA RID: 1722
		private static readonly IntPtr NativeMethodInfoPtr_get_names_Public_Static_get_Il2CppStringArray_0;

		// Token: 0x040006BB RID: 1723
		private static readonly IntPtr NativeMethodInfoPtr_get_activeColorSpace_Public_Static_get_ColorSpace_0;

		// Token: 0x040006BC RID: 1724
		private static readonly QualitySettings.get_pixelLightCountDelegate get_pixelLightCountDelegateField;

		// Token: 0x040006BD RID: 1725
		private static readonly QualitySettings.set_pixelLightCountDelegate set_pixelLightCountDelegateField;

		// Token: 0x040006BE RID: 1726
		private static readonly QualitySettings.get_shadowsDelegate get_shadowsDelegateField;

		// Token: 0x040006BF RID: 1727
		private static readonly QualitySettings.get_shadowProjectionDelegate get_shadowProjectionDelegateField;

		// Token: 0x040006C0 RID: 1728
		private static readonly QualitySettings.set_shadowProjectionDelegate set_shadowProjectionDelegateField;

		// Token: 0x040006C1 RID: 1729
		private static readonly QualitySettings.get_shadowCascadesDelegate get_shadowCascadesDelegateField;

		// Token: 0x040006C2 RID: 1730
		private static readonly QualitySettings.set_shadowCascadesDelegate set_shadowCascadesDelegateField;

		// Token: 0x040006C3 RID: 1731
		private static readonly QualitySettings.get_shadowDistanceDelegate get_shadowDistanceDelegateField;

		// Token: 0x040006C4 RID: 1732
		private static readonly QualitySettings.set_shadowDistanceDelegate set_shadowDistanceDelegateField;

		// Token: 0x040006C5 RID: 1733
		private static readonly QualitySettings.get_shadowResolutionDelegate get_shadowResolutionDelegateField;

		// Token: 0x040006C6 RID: 1734
		private static readonly QualitySettings.set_shadowResolutionDelegate set_shadowResolutionDelegateField;

		// Token: 0x040006C7 RID: 1735
		private static readonly QualitySettings.set_shadowmaskModeDelegate set_shadowmaskModeDelegateField;

		// Token: 0x040006C8 RID: 1736
		private static readonly QualitySettings.get_shadowNearPlaneOffsetDelegate get_shadowNearPlaneOffsetDelegateField;

		// Token: 0x040006C9 RID: 1737
		private static readonly QualitySettings.set_shadowNearPlaneOffsetDelegate set_shadowNearPlaneOffsetDelegateField;

		// Token: 0x040006CA RID: 1738
		private static readonly QualitySettings.get_shadowCascade2SplitDelegate get_shadowCascade2SplitDelegateField;

		// Token: 0x040006CB RID: 1739
		private static readonly QualitySettings.set_shadowCascade2SplitDelegate set_shadowCascade2SplitDelegateField;

		// Token: 0x040006CC RID: 1740
		private static readonly QualitySettings.get_lodBiasDelegate get_lodBiasDelegateField;

		// Token: 0x040006CD RID: 1741
		private static readonly QualitySettings.set_lodBiasDelegate set_lodBiasDelegateField;

		// Token: 0x040006CE RID: 1742
		private static readonly QualitySettings.get_anisotropicFilteringDelegate get_anisotropicFilteringDelegateField;

		// Token: 0x040006CF RID: 1743
		private static readonly QualitySettings.set_anisotropicFilteringDelegate set_anisotropicFilteringDelegateField;

		// Token: 0x040006D0 RID: 1744
		private static readonly QualitySettings.get_masterTextureLimitDelegate get_masterTextureLimitDelegateField;

		// Token: 0x040006D1 RID: 1745
		private static readonly QualitySettings.set_masterTextureLimitDelegate set_masterTextureLimitDelegateField;

		// Token: 0x040006D2 RID: 1746
		private static readonly QualitySettings.get_maximumLODLevelDelegate get_maximumLODLevelDelegateField;

		// Token: 0x040006D3 RID: 1747
		private static readonly QualitySettings.set_maximumLODLevelDelegate set_maximumLODLevelDelegateField;

		// Token: 0x040006D4 RID: 1748
		private static readonly QualitySettings.get_particleRaycastBudgetDelegate get_particleRaycastBudgetDelegateField;

		// Token: 0x040006D5 RID: 1749
		private static readonly QualitySettings.set_particleRaycastBudgetDelegate set_particleRaycastBudgetDelegateField;

		// Token: 0x040006D6 RID: 1750
		private static readonly QualitySettings.get_softParticlesDelegate get_softParticlesDelegateField;

		// Token: 0x040006D7 RID: 1751
		private static readonly QualitySettings.set_softParticlesDelegate set_softParticlesDelegateField;

		// Token: 0x040006D8 RID: 1752
		private static readonly QualitySettings.get_softVegetationDelegate get_softVegetationDelegateField;

		// Token: 0x040006D9 RID: 1753
		private static readonly QualitySettings.set_softVegetationDelegate set_softVegetationDelegateField;

		// Token: 0x040006DA RID: 1754
		private static readonly QualitySettings.get_realtimeGICPUUsageDelegate get_realtimeGICPUUsageDelegateField;

		// Token: 0x040006DB RID: 1755
		private static readonly QualitySettings.set_realtimeGICPUUsageDelegate set_realtimeGICPUUsageDelegateField;

		// Token: 0x040006DC RID: 1756
		private static readonly QualitySettings.get_asyncUploadTimeSliceDelegate get_asyncUploadTimeSliceDelegateField;

		// Token: 0x040006DD RID: 1757
		private static readonly QualitySettings.set_asyncUploadTimeSliceDelegate set_asyncUploadTimeSliceDelegateField;

		// Token: 0x040006DE RID: 1758
		private static readonly QualitySettings.get_asyncUploadBufferSizeDelegate get_asyncUploadBufferSizeDelegateField;

		// Token: 0x040006DF RID: 1759
		private static readonly QualitySettings.set_asyncUploadBufferSizeDelegate set_asyncUploadBufferSizeDelegateField;

		// Token: 0x040006E0 RID: 1760
		private static readonly QualitySettings.get_asyncUploadPersistentBufferDelegate get_asyncUploadPersistentBufferDelegateField;

		// Token: 0x040006E1 RID: 1761
		private static readonly QualitySettings.set_asyncUploadPersistentBufferDelegate set_asyncUploadPersistentBufferDelegateField;

		// Token: 0x040006E2 RID: 1762
		private static readonly QualitySettings.SetLODSettingsDelegate SetLODSettingsDelegateField;

		// Token: 0x040006E3 RID: 1763
		private static readonly QualitySettings.get_realtimeReflectionProbesDelegate get_realtimeReflectionProbesDelegateField;

		// Token: 0x040006E4 RID: 1764
		private static readonly QualitySettings.set_realtimeReflectionProbesDelegate set_realtimeReflectionProbesDelegateField;

		// Token: 0x040006E5 RID: 1765
		private static readonly QualitySettings.set_billboardsFaceCameraPositionDelegate set_billboardsFaceCameraPositionDelegateField;

		// Token: 0x040006E6 RID: 1766
		private static readonly QualitySettings.get_resolutionScalingFixedDPIFactorDelegate get_resolutionScalingFixedDPIFactorDelegateField;

		// Token: 0x040006E7 RID: 1767
		private static readonly QualitySettings.set_resolutionScalingFixedDPIFactorDelegate set_resolutionScalingFixedDPIFactorDelegateField;

		// Token: 0x040006E8 RID: 1768
		private static readonly QualitySettings.get_INTERNAL_renderPipelineDelegate get_INTERNAL_renderPipelineDelegateField;

		// Token: 0x040006E9 RID: 1769
		private static readonly QualitySettings.set_INTERNAL_renderPipelineDelegate set_INTERNAL_renderPipelineDelegateField;

		// Token: 0x040006EA RID: 1770
		private static readonly QualitySettings.InternalGetRenderPipelineAssetAtDelegate InternalGetRenderPipelineAssetAtDelegateField;

		// Token: 0x040006EB RID: 1771
		private static readonly QualitySettings.get_blendWeightsDelegate get_blendWeightsDelegateField;

		// Token: 0x040006EC RID: 1772
		private static readonly QualitySettings.set_blendWeightsDelegate set_blendWeightsDelegateField;

		// Token: 0x040006ED RID: 1773
		private static readonly QualitySettings.get_skinWeightsDelegate get_skinWeightsDelegateField;

		// Token: 0x040006EE RID: 1774
		private static readonly QualitySettings.set_skinWeightsDelegate set_skinWeightsDelegateField;

		// Token: 0x040006EF RID: 1775
		private static readonly QualitySettings.get_streamingMipmapsActiveDelegate get_streamingMipmapsActiveDelegateField;

		// Token: 0x040006F0 RID: 1776
		private static readonly QualitySettings.set_streamingMipmapsActiveDelegate set_streamingMipmapsActiveDelegateField;

		// Token: 0x040006F1 RID: 1777
		private static readonly QualitySettings.get_streamingMipmapsMemoryBudgetDelegate get_streamingMipmapsMemoryBudgetDelegateField;

		// Token: 0x040006F2 RID: 1778
		private static readonly QualitySettings.set_streamingMipmapsMemoryBudgetDelegate set_streamingMipmapsMemoryBudgetDelegateField;

		// Token: 0x040006F3 RID: 1779
		private static readonly QualitySettings.get_streamingMipmapsRenderersPerFrameDelegate get_streamingMipmapsRenderersPerFrameDelegateField;

		// Token: 0x040006F4 RID: 1780
		private static readonly QualitySettings.set_streamingMipmapsRenderersPerFrameDelegate set_streamingMipmapsRenderersPerFrameDelegateField;

		// Token: 0x040006F5 RID: 1781
		private static readonly QualitySettings.get_streamingMipmapsMaxLevelReductionDelegate get_streamingMipmapsMaxLevelReductionDelegateField;

		// Token: 0x040006F6 RID: 1782
		private static readonly QualitySettings.set_streamingMipmapsMaxLevelReductionDelegate set_streamingMipmapsMaxLevelReductionDelegateField;

		// Token: 0x040006F7 RID: 1783
		private static readonly QualitySettings.get_streamingMipmapsAddAllCamerasDelegate get_streamingMipmapsAddAllCamerasDelegateField;

		// Token: 0x040006F8 RID: 1784
		private static readonly QualitySettings.set_streamingMipmapsAddAllCamerasDelegate set_streamingMipmapsAddAllCamerasDelegateField;

		// Token: 0x040006F9 RID: 1785
		private static readonly QualitySettings.get_streamingMipmapsMaxFileIORequestsDelegate get_streamingMipmapsMaxFileIORequestsDelegateField;

		// Token: 0x040006FA RID: 1786
		private static readonly QualitySettings.set_streamingMipmapsMaxFileIORequestsDelegate set_streamingMipmapsMaxFileIORequestsDelegateField;

		// Token: 0x040006FB RID: 1787
		private static readonly QualitySettings.set_maxQueuedFramesDelegate set_maxQueuedFramesDelegateField;

		// Token: 0x040006FC RID: 1788
		private static readonly QualitySettings.GetQualitySettingsDelegate GetQualitySettingsDelegateField;

		// Token: 0x040006FD RID: 1789
		private static readonly QualitySettings.get_desiredColorSpaceDelegate get_desiredColorSpaceDelegateField;

		// Token: 0x040006FE RID: 1790
		private static readonly QualitySettings.get_shadowCascade4Split_InjectedDelegate get_shadowCascade4Split_InjectedDelegateField;

		// Token: 0x040006FF RID: 1791
		private static readonly QualitySettings.set_shadowCascade4Split_InjectedDelegate set_shadowCascade4Split_InjectedDelegateField;

		// Token: 0x02000230 RID: 560
		// (Invoke) Token: 0x06000BD0 RID: 3024
		private delegate int get_pixelLightCountDelegate();

		// Token: 0x02000231 RID: 561
		// (Invoke) Token: 0x06000BD2 RID: 3026
		private delegate void set_pixelLightCountDelegate(int value);

		// Token: 0x02000232 RID: 562
		// (Invoke) Token: 0x06000BD4 RID: 3028
		private delegate ShadowQuality get_shadowsDelegate();

		// Token: 0x02000233 RID: 563
		// (Invoke) Token: 0x06000BD6 RID: 3030
		private delegate ShadowProjection get_shadowProjectionDelegate();

		// Token: 0x02000234 RID: 564
		// (Invoke) Token: 0x06000BD8 RID: 3032
		private delegate void set_shadowProjectionDelegate(ShadowProjection value);

		// Token: 0x02000235 RID: 565
		// (Invoke) Token: 0x06000BDA RID: 3034
		private delegate int get_shadowCascadesDelegate();

		// Token: 0x02000236 RID: 566
		// (Invoke) Token: 0x06000BDC RID: 3036
		private delegate void set_shadowCascadesDelegate(int value);

		// Token: 0x02000237 RID: 567
		// (Invoke) Token: 0x06000BDE RID: 3038
		private delegate float get_shadowDistanceDelegate();

		// Token: 0x02000238 RID: 568
		// (Invoke) Token: 0x06000BE0 RID: 3040
		private delegate void set_shadowDistanceDelegate(float value);

		// Token: 0x02000239 RID: 569
		// (Invoke) Token: 0x06000BE2 RID: 3042
		private delegate ShadowResolution get_shadowResolutionDelegate();

		// Token: 0x0200023A RID: 570
		// (Invoke) Token: 0x06000BE4 RID: 3044
		private delegate void set_shadowResolutionDelegate(ShadowResolution value);

		// Token: 0x0200023B RID: 571
		// (Invoke) Token: 0x06000BE6 RID: 3046
		private delegate void set_shadowmaskModeDelegate(ShadowmaskMode value);

		// Token: 0x0200023C RID: 572
		// (Invoke) Token: 0x06000BE8 RID: 3048
		private delegate float get_shadowNearPlaneOffsetDelegate();

		// Token: 0x0200023D RID: 573
		// (Invoke) Token: 0x06000BEA RID: 3050
		private delegate void set_shadowNearPlaneOffsetDelegate(float value);

		// Token: 0x0200023E RID: 574
		// (Invoke) Token: 0x06000BEC RID: 3052
		private delegate float get_shadowCascade2SplitDelegate();

		// Token: 0x0200023F RID: 575
		// (Invoke) Token: 0x06000BEE RID: 3054
		private delegate void set_shadowCascade2SplitDelegate(float value);

		// Token: 0x02000240 RID: 576
		// (Invoke) Token: 0x06000BF0 RID: 3056
		private delegate float get_lodBiasDelegate();

		// Token: 0x02000241 RID: 577
		// (Invoke) Token: 0x06000BF2 RID: 3058
		private delegate void set_lodBiasDelegate(float value);

		// Token: 0x02000242 RID: 578
		// (Invoke) Token: 0x06000BF4 RID: 3060
		private delegate AnisotropicFiltering get_anisotropicFilteringDelegate();

		// Token: 0x02000243 RID: 579
		// (Invoke) Token: 0x06000BF6 RID: 3062
		private delegate void set_anisotropicFilteringDelegate(AnisotropicFiltering value);

		// Token: 0x02000244 RID: 580
		// (Invoke) Token: 0x06000BF8 RID: 3064
		private delegate int get_masterTextureLimitDelegate();

		// Token: 0x02000245 RID: 581
		// (Invoke) Token: 0x06000BFA RID: 3066
		private delegate void set_masterTextureLimitDelegate(int value);

		// Token: 0x02000246 RID: 582
		// (Invoke) Token: 0x06000BFC RID: 3068
		private delegate int get_maximumLODLevelDelegate();

		// Token: 0x02000247 RID: 583
		// (Invoke) Token: 0x06000BFE RID: 3070
		private delegate void set_maximumLODLevelDelegate(int value);

		// Token: 0x02000248 RID: 584
		// (Invoke) Token: 0x06000C00 RID: 3072
		private delegate int get_particleRaycastBudgetDelegate();

		// Token: 0x02000249 RID: 585
		// (Invoke) Token: 0x06000C02 RID: 3074
		private delegate void set_particleRaycastBudgetDelegate(int value);

		// Token: 0x0200024A RID: 586
		// (Invoke) Token: 0x06000C04 RID: 3076
		private delegate bool get_softParticlesDelegate();

		// Token: 0x0200024B RID: 587
		// (Invoke) Token: 0x06000C06 RID: 3078
		private delegate void set_softParticlesDelegate(bool value);

		// Token: 0x0200024C RID: 588
		// (Invoke) Token: 0x06000C08 RID: 3080
		private delegate bool get_softVegetationDelegate();

		// Token: 0x0200024D RID: 589
		// (Invoke) Token: 0x06000C0A RID: 3082
		private delegate void set_softVegetationDelegate(bool value);

		// Token: 0x0200024E RID: 590
		// (Invoke) Token: 0x06000C0C RID: 3084
		private delegate int get_realtimeGICPUUsageDelegate();

		// Token: 0x0200024F RID: 591
		// (Invoke) Token: 0x06000C0E RID: 3086
		private delegate void set_realtimeGICPUUsageDelegate(int value);

		// Token: 0x02000250 RID: 592
		// (Invoke) Token: 0x06000C10 RID: 3088
		private delegate int get_asyncUploadTimeSliceDelegate();

		// Token: 0x02000251 RID: 593
		// (Invoke) Token: 0x06000C12 RID: 3090
		private delegate void set_asyncUploadTimeSliceDelegate(int value);

		// Token: 0x02000252 RID: 594
		// (Invoke) Token: 0x06000C14 RID: 3092
		private delegate int get_asyncUploadBufferSizeDelegate();

		// Token: 0x02000253 RID: 595
		// (Invoke) Token: 0x06000C16 RID: 3094
		private delegate void set_asyncUploadBufferSizeDelegate(int value);

		// Token: 0x02000254 RID: 596
		// (Invoke) Token: 0x06000C18 RID: 3096
		private delegate bool get_asyncUploadPersistentBufferDelegate();

		// Token: 0x02000255 RID: 597
		// (Invoke) Token: 0x06000C1A RID: 3098
		private delegate void set_asyncUploadPersistentBufferDelegate(bool value);

		// Token: 0x02000256 RID: 598
		// (Invoke) Token: 0x06000C1C RID: 3100
		private delegate void SetLODSettingsDelegate(float lodBias, int maximumLODLevel, bool setDirty);

		// Token: 0x02000257 RID: 599
		// (Invoke) Token: 0x06000C1E RID: 3102
		private delegate bool get_realtimeReflectionProbesDelegate();

		// Token: 0x02000258 RID: 600
		// (Invoke) Token: 0x06000C20 RID: 3104
		private delegate void set_realtimeReflectionProbesDelegate(bool value);

		// Token: 0x02000259 RID: 601
		// (Invoke) Token: 0x06000C22 RID: 3106
		private delegate void set_billboardsFaceCameraPositionDelegate(bool value);

		// Token: 0x0200025A RID: 602
		// (Invoke) Token: 0x06000C24 RID: 3108
		private delegate float get_resolutionScalingFixedDPIFactorDelegate();

		// Token: 0x0200025B RID: 603
		// (Invoke) Token: 0x06000C26 RID: 3110
		private delegate void set_resolutionScalingFixedDPIFactorDelegate(float value);

		// Token: 0x0200025C RID: 604
		// (Invoke) Token: 0x06000C28 RID: 3112
		private delegate IntPtr get_INTERNAL_renderPipelineDelegate();

		// Token: 0x0200025D RID: 605
		// (Invoke) Token: 0x06000C2A RID: 3114
		private delegate void set_INTERNAL_renderPipelineDelegate(IntPtr value);

		// Token: 0x0200025E RID: 606
		// (Invoke) Token: 0x06000C2C RID: 3116
		private delegate IntPtr InternalGetRenderPipelineAssetAtDelegate(int index);

		// Token: 0x0200025F RID: 607
		// (Invoke) Token: 0x06000C2E RID: 3118
		private delegate BlendWeights get_blendWeightsDelegate();

		// Token: 0x02000260 RID: 608
		// (Invoke) Token: 0x06000C30 RID: 3120
		private delegate void set_blendWeightsDelegate(BlendWeights value);

		// Token: 0x02000261 RID: 609
		// (Invoke) Token: 0x06000C32 RID: 3122
		private delegate SkinWeights get_skinWeightsDelegate();

		// Token: 0x02000262 RID: 610
		// (Invoke) Token: 0x06000C34 RID: 3124
		private delegate void set_skinWeightsDelegate(SkinWeights value);

		// Token: 0x02000263 RID: 611
		// (Invoke) Token: 0x06000C36 RID: 3126
		private delegate bool get_streamingMipmapsActiveDelegate();

		// Token: 0x02000264 RID: 612
		// (Invoke) Token: 0x06000C38 RID: 3128
		private delegate void set_streamingMipmapsActiveDelegate(bool value);

		// Token: 0x02000265 RID: 613
		// (Invoke) Token: 0x06000C3A RID: 3130
		private delegate float get_streamingMipmapsMemoryBudgetDelegate();

		// Token: 0x02000266 RID: 614
		// (Invoke) Token: 0x06000C3C RID: 3132
		private delegate void set_streamingMipmapsMemoryBudgetDelegate(float value);

		// Token: 0x02000267 RID: 615
		// (Invoke) Token: 0x06000C3E RID: 3134
		private delegate int get_streamingMipmapsRenderersPerFrameDelegate();

		// Token: 0x02000268 RID: 616
		// (Invoke) Token: 0x06000C40 RID: 3136
		private delegate void set_streamingMipmapsRenderersPerFrameDelegate(int value);

		// Token: 0x02000269 RID: 617
		// (Invoke) Token: 0x06000C42 RID: 3138
		private delegate int get_streamingMipmapsMaxLevelReductionDelegate();

		// Token: 0x0200026A RID: 618
		// (Invoke) Token: 0x06000C44 RID: 3140
		private delegate void set_streamingMipmapsMaxLevelReductionDelegate(int value);

		// Token: 0x0200026B RID: 619
		// (Invoke) Token: 0x06000C46 RID: 3142
		private delegate bool get_streamingMipmapsAddAllCamerasDelegate();

		// Token: 0x0200026C RID: 620
		// (Invoke) Token: 0x06000C48 RID: 3144
		private delegate void set_streamingMipmapsAddAllCamerasDelegate(bool value);

		// Token: 0x0200026D RID: 621
		// (Invoke) Token: 0x06000C4A RID: 3146
		private delegate int get_streamingMipmapsMaxFileIORequestsDelegate();

		// Token: 0x0200026E RID: 622
		// (Invoke) Token: 0x06000C4C RID: 3148
		private delegate void set_streamingMipmapsMaxFileIORequestsDelegate(int value);

		// Token: 0x0200026F RID: 623
		// (Invoke) Token: 0x06000C4E RID: 3150
		private delegate void set_maxQueuedFramesDelegate(int value);

		// Token: 0x02000270 RID: 624
		// (Invoke) Token: 0x06000C50 RID: 3152
		private delegate IntPtr GetQualitySettingsDelegate();

		// Token: 0x02000271 RID: 625
		// (Invoke) Token: 0x06000C52 RID: 3154
		private delegate ColorSpace get_desiredColorSpaceDelegate();

		// Token: 0x02000272 RID: 626
		// (Invoke) Token: 0x06000C54 RID: 3156
		private delegate void get_shadowCascade4Split_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000273 RID: 627
		// (Invoke) Token: 0x06000C56 RID: 3158
		private delegate void set_shadowCascade4Split_InjectedDelegate(IntPtr value);
	}
}
