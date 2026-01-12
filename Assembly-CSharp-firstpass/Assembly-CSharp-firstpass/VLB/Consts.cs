using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200000C RID: 12
	public static class Consts : global::Il2CppSystem.Object
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005C28 File Offset: 0x00003E28
		public unsafe static HideFlags ProceduralObjectsHideFlags
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1030507, RefRangeEnd = 1030508, XrefRangeStart = 1030503, XrefRangeEnd = 1030507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Consts.NativeMethodInfoPtr_get_ProceduralObjectsHideFlags_Public_Static_get_HideFlags_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005C6C File Offset: 0x00003E6C
		// Note: this type is marked as 'beforefieldinit'.
		static Consts()
		{
			Il2CppClassPointerStore<Consts>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "Consts");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Consts>.NativeClassPtr);
			Consts.NativeFieldInfoPtr_HelpUrlBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "HelpUrlBase");
			Consts.NativeFieldInfoPtr_HelpUrlBeam = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "HelpUrlBeam");
			Consts.NativeFieldInfoPtr_HelpUrlDustParticles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "HelpUrlDustParticles");
			Consts.NativeFieldInfoPtr_HelpUrlDynamicOcclusion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "HelpUrlDynamicOcclusion");
			Consts.NativeFieldInfoPtr_HelpUrlTriggerZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "HelpUrlTriggerZone");
			Consts.NativeFieldInfoPtr_HelpUrlConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "HelpUrlConfig");
			Consts.NativeFieldInfoPtr_ProceduralObjectsVisibleInEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ProceduralObjectsVisibleInEditor");
			Consts.NativeFieldInfoPtr_FlatColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "FlatColor");
			Consts.NativeFieldInfoPtr_ColorModeDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ColorModeDefault");
			Consts.NativeFieldInfoPtr_IntensityDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "IntensityDefault");
			Consts.NativeFieldInfoPtr_IntensityMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "IntensityMin");
			Consts.NativeFieldInfoPtr_IntensityMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "IntensityMax");
			Consts.NativeFieldInfoPtr_SpotAngleDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "SpotAngleDefault");
			Consts.NativeFieldInfoPtr_SpotAngleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "SpotAngleMin");
			Consts.NativeFieldInfoPtr_SpotAngleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "SpotAngleMax");
			Consts.NativeFieldInfoPtr_ConeRadiusStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConeRadiusStart");
			Consts.NativeFieldInfoPtr_GeomMeshType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomMeshType");
			Consts.NativeFieldInfoPtr_GeomSidesDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomSidesDefault");
			Consts.NativeFieldInfoPtr_GeomSidesMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomSidesMin");
			Consts.NativeFieldInfoPtr_GeomSidesMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomSidesMax");
			Consts.NativeFieldInfoPtr_GeomSegmentsDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomSegmentsDefault");
			Consts.NativeFieldInfoPtr_GeomSegmentsMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomSegmentsMin");
			Consts.NativeFieldInfoPtr_GeomSegmentsMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomSegmentsMax");
			Consts.NativeFieldInfoPtr_GeomCap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GeomCap");
			Consts.NativeFieldInfoPtr_AttenuationEquationDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "AttenuationEquationDefault");
			Consts.NativeFieldInfoPtr_AttenuationCustomBlending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "AttenuationCustomBlending");
			Consts.NativeFieldInfoPtr_FallOffStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "FallOffStart");
			Consts.NativeFieldInfoPtr_FallOffEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "FallOffEnd");
			Consts.NativeFieldInfoPtr_FallOffDistancesMinThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "FallOffDistancesMinThreshold");
			Consts.NativeFieldInfoPtr_DepthBlendDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DepthBlendDistance");
			Consts.NativeFieldInfoPtr_CameraClippingDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "CameraClippingDistance");
			Consts.NativeFieldInfoPtr_FresnelPowMaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "FresnelPowMaxValue");
			Consts.NativeFieldInfoPtr_FresnelPow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "FresnelPow");
			Consts.NativeFieldInfoPtr_GlareFrontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GlareFrontal");
			Consts.NativeFieldInfoPtr_GlareBehind = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "GlareBehind");
			Consts.NativeFieldInfoPtr_NoiseModeDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseModeDefault");
			Consts.NativeFieldInfoPtr_NoiseIntensityMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseIntensityMin");
			Consts.NativeFieldInfoPtr_NoiseIntensityMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseIntensityMax");
			Consts.NativeFieldInfoPtr_NoiseIntensityDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseIntensityDefault");
			Consts.NativeFieldInfoPtr_NoiseScaleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseScaleMin");
			Consts.NativeFieldInfoPtr_NoiseScaleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseScaleMax");
			Consts.NativeFieldInfoPtr_NoiseScaleDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseScaleDefault");
			Consts.NativeFieldInfoPtr_NoiseVelocityDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "NoiseVelocityDefault");
			Consts.NativeFieldInfoPtr_BlendingModeDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "BlendingModeDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionDimensionsDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionDimensionsDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionLayerMaskDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionLayerMaskDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionConsiderTriggersDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionConsiderTriggersDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionMinOccluderAreaDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMinOccluderAreaDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionWaitFrameCountDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionWaitFrameCountDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMinSurfaceRatioDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMinSurfaceRatioMin");
			Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMinSurfaceRatioMax");
			Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceDotDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMaxSurfaceDotDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMaxSurfaceAngleMin");
			Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionMaxSurfaceAngleMax");
			Consts.NativeFieldInfoPtr_DynOcclusionPlaneAlignmentDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionPlaneAlignmentDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionPlaneOffsetDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionPlaneOffsetDefault");
			Consts.NativeFieldInfoPtr_DynOcclusionFadeDistanceToPlaneDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "DynOcclusionFadeDistanceToPlaneDefault");
			Consts.NativeFieldInfoPtr_ConfigGeometryOverrideLayerDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigGeometryOverrideLayerDefault");
			Consts.NativeFieldInfoPtr_ConfigGeometryLayerIDDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigGeometryLayerIDDefault");
			Consts.NativeFieldInfoPtr_ConfigGeometryTagDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigGeometryTagDefault");
			Consts.NativeFieldInfoPtr_ConfigFadeOutCameraTagDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigFadeOutCameraTagDefault");
			Consts.NativeFieldInfoPtr_ConfigGeometryRenderQueueDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigGeometryRenderQueueDefault");
			Consts.NativeFieldInfoPtr_ConfigGeometryRenderPipelineDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigGeometryRenderPipelineDefault");
			Consts.NativeFieldInfoPtr_ConfigGeometryRenderingModeDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigGeometryRenderingModeDefault");
			Consts.NativeFieldInfoPtr_ConfigNoise3DSizeDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigNoise3DSizeDefault");
			Consts.NativeFieldInfoPtr_ConfigSharedMeshSides = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigSharedMeshSides");
			Consts.NativeFieldInfoPtr_ConfigSharedMeshSegments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Consts>.NativeClassPtr, "ConfigSharedMeshSegments");
			Consts.NativeMethodInfoPtr_get_ProceduralObjectsHideFlags_Public_Static_get_HideFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Consts>.NativeClassPtr, 100663396);
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000027A0 File Offset: 0x000009A0
		public Consts(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00006200 File Offset: 0x00004400
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00006220 File Offset: 0x00004420
		public unsafe static string HelpUrlBase
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_HelpUrlBase, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_HelpUrlBase, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00006238 File Offset: 0x00004438
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00006258 File Offset: 0x00004458
		public unsafe static string HelpUrlBeam
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_HelpUrlBeam, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_HelpUrlBeam, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00006270 File Offset: 0x00004470
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00006290 File Offset: 0x00004490
		public unsafe static string HelpUrlDustParticles
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_HelpUrlDustParticles, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_HelpUrlDustParticles, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000062A8 File Offset: 0x000044A8
		// (set) Token: 0x060000DC RID: 220 RVA: 0x000062C8 File Offset: 0x000044C8
		public unsafe static string HelpUrlDynamicOcclusion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_HelpUrlDynamicOcclusion, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_HelpUrlDynamicOcclusion, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000062E0 File Offset: 0x000044E0
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006300 File Offset: 0x00004500
		public unsafe static string HelpUrlTriggerZone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_HelpUrlTriggerZone, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_HelpUrlTriggerZone, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00006318 File Offset: 0x00004518
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00006338 File Offset: 0x00004538
		public unsafe static string HelpUrlConfig
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_HelpUrlConfig, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_HelpUrlConfig, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00006350 File Offset: 0x00004550
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000636E File Offset: 0x0000456E
		public unsafe static bool ProceduralObjectsVisibleInEditor
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ProceduralObjectsVisibleInEditor, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ProceduralObjectsVisibleInEditor, (void*)(&value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00006380 File Offset: 0x00004580
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000639E File Offset: 0x0000459E
		public unsafe static Color FlatColor
		{
			get
			{
				Color color;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_FlatColor, (void*)(&color));
				return color;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_FlatColor, (void*)(&value));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000063B0 File Offset: 0x000045B0
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000063CE File Offset: 0x000045CE
		public unsafe static ColorMode ColorModeDefault
		{
			get
			{
				ColorMode colorMode;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ColorModeDefault, (void*)(&colorMode));
				return colorMode;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ColorModeDefault, (void*)(&value));
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000063E0 File Offset: 0x000045E0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000063FE File Offset: 0x000045FE
		public unsafe static float IntensityDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_IntensityDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_IntensityDefault, (void*)(&value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00006410 File Offset: 0x00004610
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000642E File Offset: 0x0000462E
		public unsafe static float IntensityMin
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_IntensityMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_IntensityMin, (void*)(&value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00006440 File Offset: 0x00004640
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000645E File Offset: 0x0000465E
		public unsafe static float IntensityMax
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_IntensityMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_IntensityMax, (void*)(&value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006470 File Offset: 0x00004670
		// (set) Token: 0x060000EE RID: 238 RVA: 0x0000648E File Offset: 0x0000468E
		public unsafe static float SpotAngleDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_SpotAngleDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_SpotAngleDefault, (void*)(&value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000064A0 File Offset: 0x000046A0
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000064BE File Offset: 0x000046BE
		public unsafe static float SpotAngleMin
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_SpotAngleMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_SpotAngleMin, (void*)(&value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000064D0 File Offset: 0x000046D0
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000064EE File Offset: 0x000046EE
		public unsafe static float SpotAngleMax
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_SpotAngleMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_SpotAngleMax, (void*)(&value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006500 File Offset: 0x00004700
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000651E File Offset: 0x0000471E
		public unsafe static float ConeRadiusStart
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConeRadiusStart, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConeRadiusStart, (void*)(&value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00006530 File Offset: 0x00004730
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000654E File Offset: 0x0000474E
		public unsafe static MeshType GeomMeshType
		{
			get
			{
				MeshType meshType;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomMeshType, (void*)(&meshType));
				return meshType;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomMeshType, (void*)(&value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00006560 File Offset: 0x00004760
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000657E File Offset: 0x0000477E
		public unsafe static int GeomSidesDefault
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomSidesDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomSidesDefault, (void*)(&value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006590 File Offset: 0x00004790
		// (set) Token: 0x060000FA RID: 250 RVA: 0x000065AE File Offset: 0x000047AE
		public unsafe static int GeomSidesMin
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomSidesMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomSidesMin, (void*)(&value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000065C0 File Offset: 0x000047C0
		// (set) Token: 0x060000FC RID: 252 RVA: 0x000065DE File Offset: 0x000047DE
		public unsafe static int GeomSidesMax
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomSidesMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomSidesMax, (void*)(&value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000065F0 File Offset: 0x000047F0
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000660E File Offset: 0x0000480E
		public unsafe static int GeomSegmentsDefault
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomSegmentsDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomSegmentsDefault, (void*)(&value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00006620 File Offset: 0x00004820
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000663E File Offset: 0x0000483E
		public unsafe static int GeomSegmentsMin
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomSegmentsMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomSegmentsMin, (void*)(&value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00006650 File Offset: 0x00004850
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000666E File Offset: 0x0000486E
		public unsafe static int GeomSegmentsMax
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomSegmentsMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomSegmentsMax, (void*)(&value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00006680 File Offset: 0x00004880
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000669E File Offset: 0x0000489E
		public unsafe static bool GeomCap
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GeomCap, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GeomCap, (void*)(&value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000105 RID: 261 RVA: 0x000066B0 File Offset: 0x000048B0
		// (set) Token: 0x06000106 RID: 262 RVA: 0x000066CE File Offset: 0x000048CE
		public unsafe static AttenuationEquation AttenuationEquationDefault
		{
			get
			{
				AttenuationEquation attenuationEquation;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_AttenuationEquationDefault, (void*)(&attenuationEquation));
				return attenuationEquation;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_AttenuationEquationDefault, (void*)(&value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000066E0 File Offset: 0x000048E0
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000066FE File Offset: 0x000048FE
		public unsafe static float AttenuationCustomBlending
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_AttenuationCustomBlending, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_AttenuationCustomBlending, (void*)(&value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00006710 File Offset: 0x00004910
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000672E File Offset: 0x0000492E
		public unsafe static float FallOffStart
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_FallOffStart, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_FallOffStart, (void*)(&value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006740 File Offset: 0x00004940
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000675E File Offset: 0x0000495E
		public unsafe static float FallOffEnd
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_FallOffEnd, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_FallOffEnd, (void*)(&value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00006770 File Offset: 0x00004970
		// (set) Token: 0x0600010E RID: 270 RVA: 0x0000678E File Offset: 0x0000498E
		public unsafe static float FallOffDistancesMinThreshold
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_FallOffDistancesMinThreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_FallOffDistancesMinThreshold, (void*)(&value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000067A0 File Offset: 0x000049A0
		// (set) Token: 0x06000110 RID: 272 RVA: 0x000067BE File Offset: 0x000049BE
		public unsafe static float DepthBlendDistance
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DepthBlendDistance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DepthBlendDistance, (void*)(&value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000067D0 File Offset: 0x000049D0
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000067EE File Offset: 0x000049EE
		public unsafe static float CameraClippingDistance
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_CameraClippingDistance, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_CameraClippingDistance, (void*)(&value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00006800 File Offset: 0x00004A00
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000681E File Offset: 0x00004A1E
		public unsafe static float FresnelPowMaxValue
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_FresnelPowMaxValue, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_FresnelPowMaxValue, (void*)(&value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00006830 File Offset: 0x00004A30
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000684E File Offset: 0x00004A4E
		public unsafe static float FresnelPow
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_FresnelPow, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_FresnelPow, (void*)(&value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00006860 File Offset: 0x00004A60
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000687E File Offset: 0x00004A7E
		public unsafe static float GlareFrontal
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GlareFrontal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GlareFrontal, (void*)(&value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00006890 File Offset: 0x00004A90
		// (set) Token: 0x0600011A RID: 282 RVA: 0x000068AE File Offset: 0x00004AAE
		public unsafe static float GlareBehind
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_GlareBehind, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_GlareBehind, (void*)(&value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000068C0 File Offset: 0x00004AC0
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000068DE File Offset: 0x00004ADE
		public unsafe static NoiseMode NoiseModeDefault
		{
			get
			{
				NoiseMode noiseMode;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseModeDefault, (void*)(&noiseMode));
				return noiseMode;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseModeDefault, (void*)(&value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000068F0 File Offset: 0x00004AF0
		// (set) Token: 0x0600011E RID: 286 RVA: 0x0000690E File Offset: 0x00004B0E
		public unsafe static float NoiseIntensityMin
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseIntensityMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseIntensityMin, (void*)(&value));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00006920 File Offset: 0x00004B20
		// (set) Token: 0x06000120 RID: 288 RVA: 0x0000693E File Offset: 0x00004B3E
		public unsafe static float NoiseIntensityMax
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseIntensityMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseIntensityMax, (void*)(&value));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00006950 File Offset: 0x00004B50
		// (set) Token: 0x06000122 RID: 290 RVA: 0x0000696E File Offset: 0x00004B6E
		public unsafe static float NoiseIntensityDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseIntensityDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseIntensityDefault, (void*)(&value));
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00006980 File Offset: 0x00004B80
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000699E File Offset: 0x00004B9E
		public unsafe static float NoiseScaleMin
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseScaleMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseScaleMin, (void*)(&value));
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000069B0 File Offset: 0x00004BB0
		// (set) Token: 0x06000126 RID: 294 RVA: 0x000069CE File Offset: 0x00004BCE
		public unsafe static float NoiseScaleMax
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseScaleMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseScaleMax, (void*)(&value));
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000127 RID: 295 RVA: 0x000069E0 File Offset: 0x00004BE0
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000069FE File Offset: 0x00004BFE
		public unsafe static float NoiseScaleDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseScaleDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseScaleDefault, (void*)(&value));
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00006A10 File Offset: 0x00004C10
		// (set) Token: 0x0600012A RID: 298 RVA: 0x00006A2E File Offset: 0x00004C2E
		public unsafe static Vector3 NoiseVelocityDefault
		{
			get
			{
				Vector3 vector;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_NoiseVelocityDefault, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_NoiseVelocityDefault, (void*)(&value));
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00006A40 File Offset: 0x00004C40
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00006A5E File Offset: 0x00004C5E
		public unsafe static BlendingMode BlendingModeDefault
		{
			get
			{
				BlendingMode blendingMode;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_BlendingModeDefault, (void*)(&blendingMode));
				return blendingMode;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_BlendingModeDefault, (void*)(&value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00006A70 File Offset: 0x00004C70
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00006A8E File Offset: 0x00004C8E
		public unsafe static OccluderDimensions DynOcclusionDimensionsDefault
		{
			get
			{
				OccluderDimensions occluderDimensions;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionDimensionsDefault, (void*)(&occluderDimensions));
				return occluderDimensions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionDimensionsDefault, (void*)(&value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00006AA0 File Offset: 0x00004CA0
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00006ABE File Offset: 0x00004CBE
		public unsafe static LayerMask DynOcclusionLayerMaskDefault
		{
			get
			{
				LayerMask layerMask;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionLayerMaskDefault, (void*)(&layerMask));
				return layerMask;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionLayerMaskDefault, (void*)(&value));
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00006AD0 File Offset: 0x00004CD0
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00006AEE File Offset: 0x00004CEE
		public unsafe static bool DynOcclusionConsiderTriggersDefault
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionConsiderTriggersDefault, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionConsiderTriggersDefault, (void*)(&value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00006B00 File Offset: 0x00004D00
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00006B1E File Offset: 0x00004D1E
		public unsafe static float DynOcclusionMinOccluderAreaDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMinOccluderAreaDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMinOccluderAreaDefault, (void*)(&value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00006B30 File Offset: 0x00004D30
		// (set) Token: 0x06000136 RID: 310 RVA: 0x00006B4E File Offset: 0x00004D4E
		public unsafe static int DynOcclusionWaitFrameCountDefault
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionWaitFrameCountDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionWaitFrameCountDefault, (void*)(&value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00006B60 File Offset: 0x00004D60
		// (set) Token: 0x06000138 RID: 312 RVA: 0x00006B7E File Offset: 0x00004D7E
		public unsafe static float DynOcclusionMinSurfaceRatioDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioDefault, (void*)(&value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00006B90 File Offset: 0x00004D90
		// (set) Token: 0x0600013A RID: 314 RVA: 0x00006BAE File Offset: 0x00004DAE
		public unsafe static float DynOcclusionMinSurfaceRatioMin
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMin, (void*)(&value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00006BC0 File Offset: 0x00004DC0
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00006BDE File Offset: 0x00004DDE
		public unsafe static float DynOcclusionMinSurfaceRatioMax
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMax, (void*)(&value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00006BF0 File Offset: 0x00004DF0
		// (set) Token: 0x0600013E RID: 318 RVA: 0x00006C0E File Offset: 0x00004E0E
		public unsafe static float DynOcclusionMaxSurfaceDotDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceDotDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceDotDefault, (void*)(&value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00006C20 File Offset: 0x00004E20
		// (set) Token: 0x06000140 RID: 320 RVA: 0x00006C3E File Offset: 0x00004E3E
		public unsafe static float DynOcclusionMaxSurfaceAngleMin
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMin, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMin, (void*)(&value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00006C50 File Offset: 0x00004E50
		// (set) Token: 0x06000142 RID: 322 RVA: 0x00006C6E File Offset: 0x00004E6E
		public unsafe static float DynOcclusionMaxSurfaceAngleMax
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMax, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMax, (void*)(&value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00006C80 File Offset: 0x00004E80
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00006C9E File Offset: 0x00004E9E
		public unsafe static PlaneAlignment DynOcclusionPlaneAlignmentDefault
		{
			get
			{
				PlaneAlignment planeAlignment;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionPlaneAlignmentDefault, (void*)(&planeAlignment));
				return planeAlignment;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionPlaneAlignmentDefault, (void*)(&value));
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00006CB0 File Offset: 0x00004EB0
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00006CCE File Offset: 0x00004ECE
		public unsafe static float DynOcclusionPlaneOffsetDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionPlaneOffsetDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionPlaneOffsetDefault, (void*)(&value));
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00006CE0 File Offset: 0x00004EE0
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00006CFE File Offset: 0x00004EFE
		public unsafe static float DynOcclusionFadeDistanceToPlaneDefault
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_DynOcclusionFadeDistanceToPlaneDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_DynOcclusionFadeDistanceToPlaneDefault, (void*)(&value));
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00006D10 File Offset: 0x00004F10
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00006D2E File Offset: 0x00004F2E
		public unsafe static bool ConfigGeometryOverrideLayerDefault
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigGeometryOverrideLayerDefault, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigGeometryOverrideLayerDefault, (void*)(&value));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00006D40 File Offset: 0x00004F40
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00006D5E File Offset: 0x00004F5E
		public unsafe static int ConfigGeometryLayerIDDefault
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigGeometryLayerIDDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigGeometryLayerIDDefault, (void*)(&value));
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00006D70 File Offset: 0x00004F70
		// (set) Token: 0x0600014E RID: 334 RVA: 0x00006D90 File Offset: 0x00004F90
		public unsafe static string ConfigGeometryTagDefault
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigGeometryTagDefault, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigGeometryTagDefault, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00006DA8 File Offset: 0x00004FA8
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00006DC8 File Offset: 0x00004FC8
		public unsafe static string ConfigFadeOutCameraTagDefault
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigFadeOutCameraTagDefault, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigFadeOutCameraTagDefault, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00006DE0 File Offset: 0x00004FE0
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00006DFE File Offset: 0x00004FFE
		public unsafe static RenderQueue ConfigGeometryRenderQueueDefault
		{
			get
			{
				RenderQueue renderQueue;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigGeometryRenderQueueDefault, (void*)(&renderQueue));
				return renderQueue;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigGeometryRenderQueueDefault, (void*)(&value));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00006E10 File Offset: 0x00005010
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00006E2E File Offset: 0x0000502E
		public unsafe static RenderPipeline ConfigGeometryRenderPipelineDefault
		{
			get
			{
				RenderPipeline renderPipeline;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigGeometryRenderPipelineDefault, (void*)(&renderPipeline));
				return renderPipeline;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigGeometryRenderPipelineDefault, (void*)(&value));
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00006E40 File Offset: 0x00005040
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00006E5E File Offset: 0x0000505E
		public unsafe static RenderingMode ConfigGeometryRenderingModeDefault
		{
			get
			{
				RenderingMode renderingMode;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigGeometryRenderingModeDefault, (void*)(&renderingMode));
				return renderingMode;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigGeometryRenderingModeDefault, (void*)(&value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00006E70 File Offset: 0x00005070
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00006E8E File Offset: 0x0000508E
		public unsafe static int ConfigNoise3DSizeDefault
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigNoise3DSizeDefault, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigNoise3DSizeDefault, (void*)(&value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00006EA0 File Offset: 0x000050A0
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00006EBE File Offset: 0x000050BE
		public unsafe static int ConfigSharedMeshSides
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigSharedMeshSides, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigSharedMeshSides, (void*)(&value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00006ED0 File Offset: 0x000050D0
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00006EEE File Offset: 0x000050EE
		public unsafe static int ConfigSharedMeshSegments
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Consts.NativeFieldInfoPtr_ConfigSharedMeshSegments, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Consts.NativeFieldInfoPtr_ConfigSharedMeshSegments, (void*)(&value));
			}
		}

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeFieldInfoPtr_HelpUrlBase;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeFieldInfoPtr_HelpUrlBeam;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeFieldInfoPtr_HelpUrlDustParticles;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeFieldInfoPtr_HelpUrlDynamicOcclusion;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeFieldInfoPtr_HelpUrlTriggerZone;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeFieldInfoPtr_HelpUrlConfig;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr_ProceduralObjectsVisibleInEditor;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeFieldInfoPtr_FlatColor;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeFieldInfoPtr_ColorModeDefault;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr_IntensityDefault;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr_IntensityMin;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr_IntensityMax;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr_SpotAngleDefault;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr_SpotAngleMin;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_SpotAngleMax;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr_ConeRadiusStart;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr_GeomMeshType;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr_GeomSidesDefault;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr_GeomSidesMin;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr_GeomSidesMax;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr_GeomSegmentsDefault;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_GeomSegmentsMin;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_GeomSegmentsMax;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_GeomCap;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_AttenuationEquationDefault;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_AttenuationCustomBlending;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr_FallOffStart;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr_FallOffEnd;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr_FallOffDistancesMinThreshold;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr_DepthBlendDistance;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr_CameraClippingDistance;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_FresnelPowMaxValue;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr_FresnelPow;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr_GlareFrontal;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr_GlareBehind;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr_NoiseModeDefault;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr_NoiseIntensityMin;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_NoiseIntensityMax;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr_NoiseIntensityDefault;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr_NoiseScaleMin;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr_NoiseScaleMax;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr_NoiseScaleDefault;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr_NoiseVelocityDefault;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_BlendingModeDefault;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionDimensionsDefault;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionLayerMaskDefault;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionConsiderTriggersDefault;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMinOccluderAreaDefault;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionWaitFrameCountDefault;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioDefault;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMin;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMinSurfaceRatioMax;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMaxSurfaceDotDefault;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMin;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionMaxSurfaceAngleMax;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionPlaneAlignmentDefault;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionPlaneOffsetDefault;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeFieldInfoPtr_DynOcclusionFadeDistanceToPlaneDefault;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeFieldInfoPtr_ConfigGeometryOverrideLayerDefault;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeFieldInfoPtr_ConfigGeometryLayerIDDefault;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeFieldInfoPtr_ConfigGeometryTagDefault;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeFieldInfoPtr_ConfigFadeOutCameraTagDefault;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeFieldInfoPtr_ConfigGeometryRenderQueueDefault;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeFieldInfoPtr_ConfigGeometryRenderPipelineDefault;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeFieldInfoPtr_ConfigGeometryRenderingModeDefault;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeFieldInfoPtr_ConfigNoise3DSizeDefault;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_ConfigSharedMeshSides;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_ConfigSharedMeshSegments;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_get_ProceduralObjectsHideFlags_Public_Static_get_HideFlags_0;
	}
}
