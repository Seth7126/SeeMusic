using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000105 RID: 261
	public sealed class LensFlareComponentSRP : MonoBehaviour
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0003AC98 File Offset: 0x00038E98
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x0003ACF0 File Offset: 0x00038EF0
		public unsafe LensFlareDataSRP lensFlareData
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr_get_lensFlareData_Public_get_LensFlareDataSRP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LensFlareDataSRP>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932003, XrefRangeEnd = 932019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr_set_lensFlareData_Public_set_Void_LensFlareDataSRP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000C3F RID: 3135 RVA: 0x0003AD4C File Offset: 0x00038F4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 932028, RefRangeEnd = 932030, XrefRangeStart = 932019, XrefRangeEnd = 932028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float celestialProjectedOcclusionRadius(Camera mainCam)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mainCam);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr_celestialProjectedOcclusionRadius_Public_Single_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0003ADB4 File Offset: 0x00038FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932030, XrefRangeEnd = 932043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0003ADF8 File Offset: 0x00038FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932043, XrefRangeEnd = 932049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C42 RID: 3138 RVA: 0x0003AE3C File Offset: 0x0003903C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932049, XrefRangeEnd = 932066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0003AE80 File Offset: 0x00039080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932066, XrefRangeEnd = 932093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LensFlareComponentSRP()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareComponentSRP.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x0003AECC File Offset: 0x000390CC
		// Note: this type is marked as 'beforefieldinit'.
		static LensFlareComponentSRP()
		{
			Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "LensFlareComponentSRP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr);
			LensFlareComponentSRP.NativeFieldInfoPtr_m_LensFlareData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "m_LensFlareData");
			LensFlareComponentSRP.NativeFieldInfoPtr_intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "intensity");
			LensFlareComponentSRP.NativeFieldInfoPtr_maxAttenuationDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "maxAttenuationDistance");
			LensFlareComponentSRP.NativeFieldInfoPtr_maxAttenuationScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "maxAttenuationScale");
			LensFlareComponentSRP.NativeFieldInfoPtr_distanceAttenuationCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "distanceAttenuationCurve");
			LensFlareComponentSRP.NativeFieldInfoPtr_scaleByDistanceCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "scaleByDistanceCurve");
			LensFlareComponentSRP.NativeFieldInfoPtr_attenuationByLightShape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "attenuationByLightShape");
			LensFlareComponentSRP.NativeFieldInfoPtr_radialScreenAttenuationCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "radialScreenAttenuationCurve");
			LensFlareComponentSRP.NativeFieldInfoPtr_useOcclusion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "useOcclusion");
			LensFlareComponentSRP.NativeFieldInfoPtr_occlusionRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "occlusionRadius");
			LensFlareComponentSRP.NativeFieldInfoPtr_sampleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "sampleCount");
			LensFlareComponentSRP.NativeFieldInfoPtr_occlusionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "occlusionOffset");
			LensFlareComponentSRP.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "scale");
			LensFlareComponentSRP.NativeFieldInfoPtr_allowOffScreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "allowOffScreen");
			LensFlareComponentSRP.NativeFieldInfoPtr_sCelestialAngularRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, "sCelestialAngularRadius");
			LensFlareComponentSRP.NativeMethodInfoPtr_get_lensFlareData_Public_get_LensFlareDataSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664569);
			LensFlareComponentSRP.NativeMethodInfoPtr_set_lensFlareData_Public_set_Void_LensFlareDataSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664570);
			LensFlareComponentSRP.NativeMethodInfoPtr_celestialProjectedOcclusionRadius_Public_Single_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664571);
			LensFlareComponentSRP.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664572);
			LensFlareComponentSRP.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664573);
			LensFlareComponentSRP.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664574);
			LensFlareComponentSRP.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareComponentSRP>.NativeClassPtr, 100664575);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000022B8 File Offset: 0x000004B8
		public LensFlareComponentSRP(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000C46 RID: 3142 RVA: 0x0003B0B4 File Offset: 0x000392B4
		// (set) Token: 0x06000C47 RID: 3143 RVA: 0x0003B0E8 File Offset: 0x000392E8
		public unsafe LensFlareDataSRP m_LensFlareData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_m_LensFlareData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LensFlareDataSRP>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_m_LensFlareData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000C48 RID: 3144 RVA: 0x0003B110 File Offset: 0x00039310
		// (set) Token: 0x06000C49 RID: 3145 RVA: 0x0003B138 File Offset: 0x00039338
		public unsafe float intensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_intensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_intensity)) = value;
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000C4A RID: 3146 RVA: 0x0003B15C File Offset: 0x0003935C
		// (set) Token: 0x06000C4B RID: 3147 RVA: 0x0003B184 File Offset: 0x00039384
		public unsafe float maxAttenuationDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_maxAttenuationDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_maxAttenuationDistance)) = value;
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0003B1A8 File Offset: 0x000393A8
		// (set) Token: 0x06000C4D RID: 3149 RVA: 0x0003B1D0 File Offset: 0x000393D0
		public unsafe float maxAttenuationScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_maxAttenuationScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_maxAttenuationScale)) = value;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0003B1F4 File Offset: 0x000393F4
		// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0003B228 File Offset: 0x00039428
		public unsafe AnimationCurve distanceAttenuationCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_distanceAttenuationCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_distanceAttenuationCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0003B250 File Offset: 0x00039450
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x0003B284 File Offset: 0x00039484
		public unsafe AnimationCurve scaleByDistanceCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_scaleByDistanceCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_scaleByDistanceCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0003B2AC File Offset: 0x000394AC
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0003B2D4 File Offset: 0x000394D4
		public unsafe bool attenuationByLightShape
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_attenuationByLightShape);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_attenuationByLightShape)) = value;
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0003B2F8 File Offset: 0x000394F8
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x0003B32C File Offset: 0x0003952C
		public unsafe AnimationCurve radialScreenAttenuationCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_radialScreenAttenuationCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_radialScreenAttenuationCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x0003B354 File Offset: 0x00039554
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x0003B37C File Offset: 0x0003957C
		public unsafe bool useOcclusion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_useOcclusion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_useOcclusion)) = value;
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000C58 RID: 3160 RVA: 0x0003B3A0 File Offset: 0x000395A0
		// (set) Token: 0x06000C59 RID: 3161 RVA: 0x0003B3C8 File Offset: 0x000395C8
		public unsafe float occlusionRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_occlusionRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_occlusionRadius)) = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0003B3EC File Offset: 0x000395EC
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x0003B414 File Offset: 0x00039614
		public unsafe uint sampleCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_sampleCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_sampleCount)) = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0003B438 File Offset: 0x00039638
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0003B460 File Offset: 0x00039660
		public unsafe float occlusionOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_occlusionOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_occlusionOffset)) = value;
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0003B484 File Offset: 0x00039684
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0003B4AC File Offset: 0x000396AC
		public unsafe float scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_scale)) = value;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0003B4D0 File Offset: 0x000396D0
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x0003B4F8 File Offset: 0x000396F8
		public unsafe bool allowOffScreen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_allowOffScreen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareComponentSRP.NativeFieldInfoPtr_allowOffScreen)) = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0003B51C File Offset: 0x0003971C
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x0003B53A File Offset: 0x0003973A
		public unsafe static float sCelestialAngularRadius
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(LensFlareComponentSRP.NativeFieldInfoPtr_sCelestialAngularRadius, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareComponentSRP.NativeFieldInfoPtr_sCelestialAngularRadius, (void*)(&value));
			}
		}

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeFieldInfoPtr_m_LensFlareData;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeFieldInfoPtr_intensity;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeFieldInfoPtr_maxAttenuationDistance;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeFieldInfoPtr_maxAttenuationScale;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeFieldInfoPtr_distanceAttenuationCurve;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeFieldInfoPtr_scaleByDistanceCurve;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeFieldInfoPtr_attenuationByLightShape;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeFieldInfoPtr_radialScreenAttenuationCurve;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeFieldInfoPtr_useOcclusion;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeFieldInfoPtr_occlusionRadius;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeFieldInfoPtr_sampleCount;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeFieldInfoPtr_occlusionOffset;

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeFieldInfoPtr_scale;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeFieldInfoPtr_allowOffScreen;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeFieldInfoPtr_sCelestialAngularRadius;

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeMethodInfoPtr_get_lensFlareData_Public_get_LensFlareDataSRP_0;

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeMethodInfoPtr_set_lensFlareData_Public_set_Void_LensFlareDataSRP_0;

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeMethodInfoPtr_celestialProjectedOcclusionRadius_Public_Single_Camera_0;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
