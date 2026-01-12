using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000109 RID: 265
	[Serializable]
	public sealed class LensFlareDataElementSRP : Object
	{
		// Token: 0x06000C64 RID: 3172 RVA: 0x0003B54C File Offset: 0x0003974C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932093, XrefRangeEnd = 932149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LensFlareDataElementSRP()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0003B598 File Offset: 0x00039798
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0003B5E8 File Offset: 0x000397E8
		public unsafe float localIntensity
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_localIntensity_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_localIntensity_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0003B63C File Offset: 0x0003983C
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x0003B68C File Offset: 0x0003988C
		public unsafe int count
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_count_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0003B6E0 File Offset: 0x000398E0
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x0003B730 File Offset: 0x00039930
		public unsafe float intensityVariation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_intensityVariation_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_intensityVariation_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0003B784 File Offset: 0x00039984
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0003B7D4 File Offset: 0x000399D4
		public unsafe float fallOff
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_fallOff_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_fallOff_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0003B828 File Offset: 0x00039A28
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x0003B878 File Offset: 0x00039A78
		public unsafe float edgeOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_edgeOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_edgeOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0003B8CC File Offset: 0x00039ACC
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x0003B91C File Offset: 0x00039B1C
		public unsafe int sideCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_sideCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_sideCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x0003B970 File Offset: 0x00039B70
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x0003B9C0 File Offset: 0x00039BC0
		public unsafe float sdfRoundness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_get_sdfRoundness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareDataElementSRP.NativeMethodInfoPtr_set_sdfRoundness_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0003BA14 File Offset: 0x00039C14
		// Note: this type is marked as 'beforefieldinit'.
		static LensFlareDataElementSRP()
		{
			Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "LensFlareDataElementSRP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr);
			LensFlareDataElementSRP.NativeFieldInfoPtr_visible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "visible");
			LensFlareDataElementSRP.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "position");
			LensFlareDataElementSRP.NativeFieldInfoPtr_positionOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "positionOffset");
			LensFlareDataElementSRP.NativeFieldInfoPtr_angularOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "angularOffset");
			LensFlareDataElementSRP.NativeFieldInfoPtr_translationScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "translationScale");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_LocalIntensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_LocalIntensity");
			LensFlareDataElementSRP.NativeFieldInfoPtr_lensFlareTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "lensFlareTexture");
			LensFlareDataElementSRP.NativeFieldInfoPtr_uniformScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "uniformScale");
			LensFlareDataElementSRP.NativeFieldInfoPtr_sizeXY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "sizeXY");
			LensFlareDataElementSRP.NativeFieldInfoPtr_allowMultipleElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "allowMultipleElement");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_Count");
			LensFlareDataElementSRP.NativeFieldInfoPtr_preserveAspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "preserveAspectRatio");
			LensFlareDataElementSRP.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "rotation");
			LensFlareDataElementSRP.NativeFieldInfoPtr_tint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "tint");
			LensFlareDataElementSRP.NativeFieldInfoPtr_blendMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "blendMode");
			LensFlareDataElementSRP.NativeFieldInfoPtr_autoRotate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "autoRotate");
			LensFlareDataElementSRP.NativeFieldInfoPtr_flareType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "flareType");
			LensFlareDataElementSRP.NativeFieldInfoPtr_modulateByLightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "modulateByLightColor");
			LensFlareDataElementSRP.NativeFieldInfoPtr_isFoldOpened = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "isFoldOpened");
			LensFlareDataElementSRP.NativeFieldInfoPtr_distribution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "distribution");
			LensFlareDataElementSRP.NativeFieldInfoPtr_lengthSpread = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "lengthSpread");
			LensFlareDataElementSRP.NativeFieldInfoPtr_positionCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "positionCurve");
			LensFlareDataElementSRP.NativeFieldInfoPtr_scaleCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "scaleCurve");
			LensFlareDataElementSRP.NativeFieldInfoPtr_seed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "seed");
			LensFlareDataElementSRP.NativeFieldInfoPtr_colorGradient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "colorGradient");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_IntensityVariation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_IntensityVariation");
			LensFlareDataElementSRP.NativeFieldInfoPtr_positionVariation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "positionVariation");
			LensFlareDataElementSRP.NativeFieldInfoPtr_scaleVariation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "scaleVariation");
			LensFlareDataElementSRP.NativeFieldInfoPtr_rotationVariation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "rotationVariation");
			LensFlareDataElementSRP.NativeFieldInfoPtr_enableRadialDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "enableRadialDistortion");
			LensFlareDataElementSRP.NativeFieldInfoPtr_targetSizeDistortion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "targetSizeDistortion");
			LensFlareDataElementSRP.NativeFieldInfoPtr_distortionCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "distortionCurve");
			LensFlareDataElementSRP.NativeFieldInfoPtr_distortionRelativeToCenter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "distortionRelativeToCenter");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_FallOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_FallOff");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_EdgeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_EdgeOffset");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_SideCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_SideCount");
			LensFlareDataElementSRP.NativeFieldInfoPtr_m_SdfRoundness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "m_SdfRoundness");
			LensFlareDataElementSRP.NativeFieldInfoPtr_inverseSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "inverseSDF");
			LensFlareDataElementSRP.NativeFieldInfoPtr_uniformAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "uniformAngle");
			LensFlareDataElementSRP.NativeFieldInfoPtr_uniformAngleCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, "uniformAngleCurve");
			LensFlareDataElementSRP.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664577);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_localIntensity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664578);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_localIntensity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664579);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664580);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_count_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664581);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_intensityVariation_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664582);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_intensityVariation_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664583);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_fallOff_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664584);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_fallOff_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664585);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_edgeOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664586);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_edgeOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664587);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_sideCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664588);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_sideCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664589);
			LensFlareDataElementSRP.NativeMethodInfoPtr_get_sdfRoundness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664590);
			LensFlareDataElementSRP.NativeMethodInfoPtr_set_sdfRoundness_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareDataElementSRP>.NativeClassPtr, 100664591);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public LensFlareDataElementSRP(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0003BE90 File Offset: 0x0003A090
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x0003BEB8 File Offset: 0x0003A0B8
		public unsafe bool visible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_visible);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_visible)) = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0003BEDC File Offset: 0x0003A0DC
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x0003BF04 File Offset: 0x0003A104
		public unsafe float position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_position)) = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0003BF28 File Offset: 0x0003A128
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0003BF50 File Offset: 0x0003A150
		public unsafe Vector2 positionOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_positionOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_positionOffset)) = value;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0003BF74 File Offset: 0x0003A174
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x0003BF9C File Offset: 0x0003A19C
		public unsafe float angularOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_angularOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_angularOffset)) = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0003BFC0 File Offset: 0x0003A1C0
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x0003BFE8 File Offset: 0x0003A1E8
		public unsafe Vector2 translationScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_translationScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_translationScale)) = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x0003C00C File Offset: 0x0003A20C
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0003C034 File Offset: 0x0003A234
		public unsafe float m_LocalIntensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_LocalIntensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_LocalIntensity)) = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x0003C058 File Offset: 0x0003A258
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x0003C08C File Offset: 0x0003A28C
		public unsafe Texture lensFlareTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_lensFlareTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_lensFlareTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x0003C0B4 File Offset: 0x0003A2B4
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x0003C0DC File Offset: 0x0003A2DC
		public unsafe float uniformScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_uniformScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_uniformScale)) = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0003C100 File Offset: 0x0003A300
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x0003C128 File Offset: 0x0003A328
		public unsafe Vector2 sizeXY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_sizeXY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_sizeXY)) = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x0003C14C File Offset: 0x0003A34C
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x0003C174 File Offset: 0x0003A374
		public unsafe bool allowMultipleElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_allowMultipleElement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_allowMultipleElement)) = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x0003C198 File Offset: 0x0003A398
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x0003C1C0 File Offset: 0x0003A3C0
		public unsafe int m_Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_Count)) = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x0003C1E4 File Offset: 0x0003A3E4
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x0003C20C File Offset: 0x0003A40C
		public unsafe bool preserveAspectRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_preserveAspectRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_preserveAspectRatio)) = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0003C230 File Offset: 0x0003A430
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x0003C258 File Offset: 0x0003A458
		public unsafe float rotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_rotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_rotation)) = value;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x0003C27C File Offset: 0x0003A47C
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x0003C2A4 File Offset: 0x0003A4A4
		public unsafe Color tint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_tint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_tint)) = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x0003C2C8 File Offset: 0x0003A4C8
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x0003C2F0 File Offset: 0x0003A4F0
		public unsafe SRPLensFlareBlendMode blendMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_blendMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_blendMode)) = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x0003C314 File Offset: 0x0003A514
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x0003C33C File Offset: 0x0003A53C
		public unsafe bool autoRotate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_autoRotate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_autoRotate)) = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000C95 RID: 3221 RVA: 0x0003C360 File Offset: 0x0003A560
		// (set) Token: 0x06000C96 RID: 3222 RVA: 0x0003C388 File Offset: 0x0003A588
		public unsafe SRPLensFlareType flareType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_flareType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_flareType)) = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000C97 RID: 3223 RVA: 0x0003C3AC File Offset: 0x0003A5AC
		// (set) Token: 0x06000C98 RID: 3224 RVA: 0x0003C3D4 File Offset: 0x0003A5D4
		public unsafe bool modulateByLightColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_modulateByLightColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_modulateByLightColor)) = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000C99 RID: 3225 RVA: 0x0003C3F8 File Offset: 0x0003A5F8
		// (set) Token: 0x06000C9A RID: 3226 RVA: 0x0003C420 File Offset: 0x0003A620
		public unsafe bool isFoldOpened
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_isFoldOpened);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_isFoldOpened)) = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000C9B RID: 3227 RVA: 0x0003C444 File Offset: 0x0003A644
		// (set) Token: 0x06000C9C RID: 3228 RVA: 0x0003C46C File Offset: 0x0003A66C
		public unsafe SRPLensFlareDistribution distribution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_distribution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_distribution)) = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x0003C490 File Offset: 0x0003A690
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x0003C4B8 File Offset: 0x0003A6B8
		public unsafe float lengthSpread
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_lengthSpread);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_lengthSpread)) = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x0003C4DC File Offset: 0x0003A6DC
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x0003C510 File Offset: 0x0003A710
		public unsafe AnimationCurve positionCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_positionCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_positionCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x0003C538 File Offset: 0x0003A738
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x0003C56C File Offset: 0x0003A76C
		public unsafe AnimationCurve scaleCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_scaleCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_scaleCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x0003C594 File Offset: 0x0003A794
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x0003C5BC File Offset: 0x0003A7BC
		public unsafe int seed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_seed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_seed)) = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x0003C5E0 File Offset: 0x0003A7E0
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x0003C614 File Offset: 0x0003A814
		public unsafe Gradient colorGradient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_colorGradient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gradient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_colorGradient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0003C63C File Offset: 0x0003A83C
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x0003C664 File Offset: 0x0003A864
		public unsafe float m_IntensityVariation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_IntensityVariation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_IntensityVariation)) = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x0003C688 File Offset: 0x0003A888
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x0003C6B0 File Offset: 0x0003A8B0
		public unsafe Vector2 positionVariation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_positionVariation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_positionVariation)) = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x0003C6D4 File Offset: 0x0003A8D4
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x0003C6FC File Offset: 0x0003A8FC
		public unsafe float scaleVariation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_scaleVariation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_scaleVariation)) = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x0003C720 File Offset: 0x0003A920
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x0003C748 File Offset: 0x0003A948
		public unsafe float rotationVariation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_rotationVariation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_rotationVariation)) = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x0003C76C File Offset: 0x0003A96C
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x0003C794 File Offset: 0x0003A994
		public unsafe bool enableRadialDistortion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_enableRadialDistortion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_enableRadialDistortion)) = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x0003C7B8 File Offset: 0x0003A9B8
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x0003C7E0 File Offset: 0x0003A9E0
		public unsafe Vector2 targetSizeDistortion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_targetSizeDistortion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_targetSizeDistortion)) = value;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x0003C804 File Offset: 0x0003AA04
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x0003C838 File Offset: 0x0003AA38
		public unsafe AnimationCurve distortionCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_distortionCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_distortionCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x0003C860 File Offset: 0x0003AA60
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x0003C888 File Offset: 0x0003AA88
		public unsafe bool distortionRelativeToCenter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_distortionRelativeToCenter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_distortionRelativeToCenter)) = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0003C8AC File Offset: 0x0003AAAC
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x0003C8D4 File Offset: 0x0003AAD4
		public unsafe float m_FallOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_FallOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_FallOff)) = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0003C8F8 File Offset: 0x0003AAF8
		// (set) Token: 0x06000CBA RID: 3258 RVA: 0x0003C920 File Offset: 0x0003AB20
		public unsafe float m_EdgeOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_EdgeOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_EdgeOffset)) = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0003C944 File Offset: 0x0003AB44
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0003C96C File Offset: 0x0003AB6C
		public unsafe int m_SideCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_SideCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_SideCount)) = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0003C990 File Offset: 0x0003AB90
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x0003C9B8 File Offset: 0x0003ABB8
		public unsafe float m_SdfRoundness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_SdfRoundness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_m_SdfRoundness)) = value;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000CBF RID: 3263 RVA: 0x0003C9DC File Offset: 0x0003ABDC
		// (set) Token: 0x06000CC0 RID: 3264 RVA: 0x0003CA04 File Offset: 0x0003AC04
		public unsafe bool inverseSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_inverseSDF);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_inverseSDF)) = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x0003CA28 File Offset: 0x0003AC28
		// (set) Token: 0x06000CC2 RID: 3266 RVA: 0x0003CA50 File Offset: 0x0003AC50
		public unsafe float uniformAngle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_uniformAngle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_uniformAngle)) = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0003CA74 File Offset: 0x0003AC74
		// (set) Token: 0x06000CC4 RID: 3268 RVA: 0x0003CAA8 File Offset: 0x0003ACA8
		public unsafe AnimationCurve uniformAngleCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_uniformAngleCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareDataElementSRP.NativeFieldInfoPtr_uniformAngleCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeFieldInfoPtr_visible;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeFieldInfoPtr_positionOffset;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeFieldInfoPtr_angularOffset;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeFieldInfoPtr_translationScale;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalIntensity;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeFieldInfoPtr_lensFlareTexture;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeFieldInfoPtr_uniformScale;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeFieldInfoPtr_sizeXY;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeFieldInfoPtr_allowMultipleElement;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeFieldInfoPtr_m_Count;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeFieldInfoPtr_preserveAspectRatio;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeFieldInfoPtr_rotation;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeFieldInfoPtr_tint;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeFieldInfoPtr_blendMode;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeFieldInfoPtr_autoRotate;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeFieldInfoPtr_flareType;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeFieldInfoPtr_modulateByLightColor;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeFieldInfoPtr_isFoldOpened;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeFieldInfoPtr_distribution;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeFieldInfoPtr_lengthSpread;

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeFieldInfoPtr_positionCurve;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeFieldInfoPtr_scaleCurve;

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeFieldInfoPtr_seed;

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeFieldInfoPtr_colorGradient;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeFieldInfoPtr_m_IntensityVariation;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeFieldInfoPtr_positionVariation;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeFieldInfoPtr_scaleVariation;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeFieldInfoPtr_rotationVariation;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeFieldInfoPtr_enableRadialDistortion;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeFieldInfoPtr_targetSizeDistortion;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeFieldInfoPtr_distortionCurve;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeFieldInfoPtr_distortionRelativeToCenter;

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeFieldInfoPtr_m_FallOff;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeFieldInfoPtr_m_EdgeOffset;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeFieldInfoPtr_m_SideCount;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeFieldInfoPtr_m_SdfRoundness;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeFieldInfoPtr_inverseSDF;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeFieldInfoPtr_uniformAngle;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeFieldInfoPtr_uniformAngleCurve;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeMethodInfoPtr_get_localIntensity_Public_get_Single_0;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeMethodInfoPtr_set_localIntensity_Public_set_Void_Single_0;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_get_Int32_0;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeMethodInfoPtr_set_count_Public_set_Void_Int32_0;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeMethodInfoPtr_get_intensityVariation_Public_get_Single_0;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeMethodInfoPtr_set_intensityVariation_Public_set_Void_Single_0;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeMethodInfoPtr_get_fallOff_Public_get_Single_0;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr_set_fallOff_Public_set_Void_Single_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_get_edgeOffset_Public_get_Single_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_set_edgeOffset_Public_set_Void_Single_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_get_sideCount_Public_get_Int32_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_set_sideCount_Public_set_Void_Int32_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_get_sdfRoundness_Public_get_Single_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_set_sdfRoundness_Public_set_Void_Single_0;
	}
}
