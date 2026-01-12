using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200015F RID: 351
	public class UniversalAdditionalLightData : MonoBehaviour
	{
		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x00058194 File Offset: 0x00056394
		public unsafe int version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_version_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x000581E4 File Offset: 0x000563E4
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x00058234 File Offset: 0x00056434
		public unsafe bool usePipelineSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_usePipelineSettings_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_set_usePipelineSettings_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06001390 RID: 5008 RVA: 0x00058288 File Offset: 0x00056488
		public unsafe int additionalLightsShadowResolutionTier
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTier_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x000582D8 File Offset: 0x000564D8
		// (set) Token: 0x06001392 RID: 5010 RVA: 0x00058328 File Offset: 0x00056528
		public unsafe LightLayerEnum lightLayerMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_lightLayerMask_Public_get_LightLayerEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_set_lightLayerMask_Public_set_Void_LightLayerEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x0005837C File Offset: 0x0005657C
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x000583CC File Offset: 0x000565CC
		public unsafe bool customShadowLayers
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_customShadowLayers_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_set_customShadowLayers_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x00058420 File Offset: 0x00056620
		// (set) Token: 0x06001396 RID: 5014 RVA: 0x00058470 File Offset: 0x00056670
		public unsafe LightLayerEnum shadowLayerMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_shadowLayerMask_Public_get_LightLayerEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_set_shadowLayerMask_Public_set_Void_LightLayerEnum_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x000584C4 File Offset: 0x000566C4
		// (set) Token: 0x06001398 RID: 5016 RVA: 0x00058514 File Offset: 0x00056714
		public unsafe Vector2 lightCookieSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_lightCookieSize_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_set_lightCookieSize_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x00058568 File Offset: 0x00056768
		// (set) Token: 0x0600139A RID: 5018 RVA: 0x000585B8 File Offset: 0x000567B8
		public unsafe Vector2 lightCookieOffset
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_get_lightCookieOffset_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr_set_lightCookieOffset_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0005860C File Offset: 0x0005680C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736931, XrefRangeEnd = 736940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalAdditionalLightData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalLightData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x00058658 File Offset: 0x00056858
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalAdditionalLightData()
		{
			Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalAdditionalLightData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr);
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_Version");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_UsePipelineSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_UsePipelineSettings");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierCustom = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowResolutionTierCustom");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierLow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowResolutionTierLow");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierMedium = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowResolutionTierMedium");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierHigh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowResolutionTierHigh");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowDefaultResolutionTier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowDefaultResolutionTier");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowDefaultCustomResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowDefaultCustomResolution");
			UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowMinimumResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "AdditionalLightsShadowMinimumResolution");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_AdditionalLightsShadowResolutionTier");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_LightLayerMask");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_CustomShadowLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_CustomShadowLayers");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_ShadowLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_ShadowLayerMask");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightCookieSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_LightCookieSize");
			UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightCookieOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, "m_LightCookieOffset");
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_version_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665142);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_usePipelineSettings_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665143);
			UniversalAdditionalLightData.NativeMethodInfoPtr_set_usePipelineSettings_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665144);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_additionalLightsShadowResolutionTier_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665145);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_lightLayerMask_Public_get_LightLayerEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665146);
			UniversalAdditionalLightData.NativeMethodInfoPtr_set_lightLayerMask_Public_set_Void_LightLayerEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665147);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_customShadowLayers_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665148);
			UniversalAdditionalLightData.NativeMethodInfoPtr_set_customShadowLayers_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665149);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_shadowLayerMask_Public_get_LightLayerEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665150);
			UniversalAdditionalLightData.NativeMethodInfoPtr_set_shadowLayerMask_Public_set_Void_LightLayerEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665151);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_lightCookieSize_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665152);
			UniversalAdditionalLightData.NativeMethodInfoPtr_set_lightCookieSize_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665153);
			UniversalAdditionalLightData.NativeMethodInfoPtr_get_lightCookieOffset_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665154);
			UniversalAdditionalLightData.NativeMethodInfoPtr_set_lightCookieOffset_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665155);
			UniversalAdditionalLightData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalLightData>.NativeClassPtr, 100665156);
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x00002FC4 File Offset: 0x000011C4
		public UniversalAdditionalLightData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x000588E0 File Offset: 0x00056AE0
		// (set) Token: 0x0600139F RID: 5023 RVA: 0x00058908 File Offset: 0x00056B08
		public unsafe int m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x0005892C File Offset: 0x00056B2C
		// (set) Token: 0x060013A1 RID: 5025 RVA: 0x00058954 File Offset: 0x00056B54
		public unsafe bool m_UsePipelineSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_UsePipelineSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_UsePipelineSettings)) = value;
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x00058978 File Offset: 0x00056B78
		// (set) Token: 0x060013A3 RID: 5027 RVA: 0x00058996 File Offset: 0x00056B96
		public unsafe static int AdditionalLightsShadowResolutionTierCustom
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierCustom, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierCustom, (void*)(&value));
			}
		}

		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x000589A8 File Offset: 0x00056BA8
		// (set) Token: 0x060013A5 RID: 5029 RVA: 0x000589C6 File Offset: 0x00056BC6
		public unsafe static int AdditionalLightsShadowResolutionTierLow
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierLow, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierLow, (void*)(&value));
			}
		}

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x000589D8 File Offset: 0x00056BD8
		// (set) Token: 0x060013A7 RID: 5031 RVA: 0x000589F6 File Offset: 0x00056BF6
		public unsafe static int AdditionalLightsShadowResolutionTierMedium
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierMedium, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierMedium, (void*)(&value));
			}
		}

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x060013A8 RID: 5032 RVA: 0x00058A08 File Offset: 0x00056C08
		// (set) Token: 0x060013A9 RID: 5033 RVA: 0x00058A26 File Offset: 0x00056C26
		public unsafe static int AdditionalLightsShadowResolutionTierHigh
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierHigh, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierHigh, (void*)(&value));
			}
		}

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x00058A38 File Offset: 0x00056C38
		// (set) Token: 0x060013AB RID: 5035 RVA: 0x00058A56 File Offset: 0x00056C56
		public unsafe static int AdditionalLightsShadowDefaultResolutionTier
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowDefaultResolutionTier, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowDefaultResolutionTier, (void*)(&value));
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060013AC RID: 5036 RVA: 0x00058A68 File Offset: 0x00056C68
		// (set) Token: 0x060013AD RID: 5037 RVA: 0x00058A86 File Offset: 0x00056C86
		public unsafe static int AdditionalLightsShadowDefaultCustomResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowDefaultCustomResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowDefaultCustomResolution, (void*)(&value));
			}
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060013AE RID: 5038 RVA: 0x00058A98 File Offset: 0x00056C98
		// (set) Token: 0x060013AF RID: 5039 RVA: 0x00058AB6 File Offset: 0x00056CB6
		public unsafe static int AdditionalLightsShadowMinimumResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowMinimumResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalLightData.NativeFieldInfoPtr_AdditionalLightsShadowMinimumResolution, (void*)(&value));
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060013B0 RID: 5040 RVA: 0x00058AC8 File Offset: 0x00056CC8
		// (set) Token: 0x060013B1 RID: 5041 RVA: 0x00058AF0 File Offset: 0x00056CF0
		public unsafe int m_AdditionalLightsShadowResolutionTier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTier)) = value;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x00058B14 File Offset: 0x00056D14
		// (set) Token: 0x060013B3 RID: 5043 RVA: 0x00058B3C File Offset: 0x00056D3C
		public unsafe LightLayerEnum m_LightLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightLayerMask)) = value;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00058B60 File Offset: 0x00056D60
		// (set) Token: 0x060013B5 RID: 5045 RVA: 0x00058B88 File Offset: 0x00056D88
		public unsafe bool m_CustomShadowLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_CustomShadowLayers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_CustomShadowLayers)) = value;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060013B6 RID: 5046 RVA: 0x00058BAC File Offset: 0x00056DAC
		// (set) Token: 0x060013B7 RID: 5047 RVA: 0x00058BD4 File Offset: 0x00056DD4
		public unsafe LightLayerEnum m_ShadowLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_ShadowLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_ShadowLayerMask)) = value;
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x00058BF8 File Offset: 0x00056DF8
		// (set) Token: 0x060013B9 RID: 5049 RVA: 0x00058C20 File Offset: 0x00056E20
		public unsafe Vector2 m_LightCookieSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightCookieSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightCookieSize)) = value;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x00058C44 File Offset: 0x00056E44
		// (set) Token: 0x060013BB RID: 5051 RVA: 0x00058C6C File Offset: 0x00056E6C
		public unsafe Vector2 m_LightCookieOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightCookieOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalLightData.NativeFieldInfoPtr_m_LightCookieOffset)) = value;
			}
		}

		// Token: 0x04000E23 RID: 3619
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000E24 RID: 3620
		private static readonly IntPtr NativeFieldInfoPtr_m_UsePipelineSettings;

		// Token: 0x04000E25 RID: 3621
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierCustom;

		// Token: 0x04000E26 RID: 3622
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierLow;

		// Token: 0x04000E27 RID: 3623
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierMedium;

		// Token: 0x04000E28 RID: 3624
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowResolutionTierHigh;

		// Token: 0x04000E29 RID: 3625
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowDefaultResolutionTier;

		// Token: 0x04000E2A RID: 3626
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowDefaultCustomResolution;

		// Token: 0x04000E2B RID: 3627
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalLightsShadowMinimumResolution;

		// Token: 0x04000E2C RID: 3628
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsShadowResolutionTier;

		// Token: 0x04000E2D RID: 3629
		private static readonly IntPtr NativeFieldInfoPtr_m_LightLayerMask;

		// Token: 0x04000E2E RID: 3630
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomShadowLayers;

		// Token: 0x04000E2F RID: 3631
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowLayerMask;

		// Token: 0x04000E30 RID: 3632
		private static readonly IntPtr NativeFieldInfoPtr_m_LightCookieSize;

		// Token: 0x04000E31 RID: 3633
		private static readonly IntPtr NativeFieldInfoPtr_m_LightCookieOffset;

		// Token: 0x04000E32 RID: 3634
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Internal_get_Int32_0;

		// Token: 0x04000E33 RID: 3635
		private static readonly IntPtr NativeMethodInfoPtr_get_usePipelineSettings_Public_get_Boolean_0;

		// Token: 0x04000E34 RID: 3636
		private static readonly IntPtr NativeMethodInfoPtr_set_usePipelineSettings_Public_set_Void_Boolean_0;

		// Token: 0x04000E35 RID: 3637
		private static readonly IntPtr NativeMethodInfoPtr_get_additionalLightsShadowResolutionTier_Public_get_Int32_0;

		// Token: 0x04000E36 RID: 3638
		private static readonly IntPtr NativeMethodInfoPtr_get_lightLayerMask_Public_get_LightLayerEnum_0;

		// Token: 0x04000E37 RID: 3639
		private static readonly IntPtr NativeMethodInfoPtr_set_lightLayerMask_Public_set_Void_LightLayerEnum_0;

		// Token: 0x04000E38 RID: 3640
		private static readonly IntPtr NativeMethodInfoPtr_get_customShadowLayers_Public_get_Boolean_0;

		// Token: 0x04000E39 RID: 3641
		private static readonly IntPtr NativeMethodInfoPtr_set_customShadowLayers_Public_set_Void_Boolean_0;

		// Token: 0x04000E3A RID: 3642
		private static readonly IntPtr NativeMethodInfoPtr_get_shadowLayerMask_Public_get_LightLayerEnum_0;

		// Token: 0x04000E3B RID: 3643
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowLayerMask_Public_set_Void_LightLayerEnum_0;

		// Token: 0x04000E3C RID: 3644
		private static readonly IntPtr NativeMethodInfoPtr_get_lightCookieSize_Public_get_Vector2_0;

		// Token: 0x04000E3D RID: 3645
		private static readonly IntPtr NativeMethodInfoPtr_set_lightCookieSize_Public_set_Void_Vector2_0;

		// Token: 0x04000E3E RID: 3646
		private static readonly IntPtr NativeMethodInfoPtr_get_lightCookieOffset_Public_get_Vector2_0;

		// Token: 0x04000E3F RID: 3647
		private static readonly IntPtr NativeMethodInfoPtr_set_lightCookieOffset_Public_set_Void_Vector2_0;

		// Token: 0x04000E40 RID: 3648
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
