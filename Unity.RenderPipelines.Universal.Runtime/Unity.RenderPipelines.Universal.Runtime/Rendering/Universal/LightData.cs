using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000174 RID: 372
	public sealed class LightData : ValueType
	{
		// Token: 0x06001555 RID: 5461 RVA: 0x0005F4AC File Offset: 0x0005D6AC
		// Note: this type is marked as 'beforefieldinit'.
		static LightData()
		{
			Il2CppClassPointerStore<LightData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightData>.NativeClassPtr);
			LightData.NativeFieldInfoPtr_mainLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "mainLightIndex");
			LightData.NativeFieldInfoPtr_additionalLightsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "additionalLightsCount");
			LightData.NativeFieldInfoPtr_maxPerObjectAdditionalLightsCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "maxPerObjectAdditionalLightsCount");
			LightData.NativeFieldInfoPtr_visibleLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "visibleLights");
			LightData.NativeFieldInfoPtr_originalIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "originalIndices");
			LightData.NativeFieldInfoPtr_shadeAdditionalLightsPerVertex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "shadeAdditionalLightsPerVertex");
			LightData.NativeFieldInfoPtr_supportsMixedLighting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "supportsMixedLighting");
			LightData.NativeFieldInfoPtr_reflectionProbeBoxProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "reflectionProbeBoxProjection");
			LightData.NativeFieldInfoPtr_reflectionProbeBlending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "reflectionProbeBlending");
			LightData.NativeFieldInfoPtr_supportsLightLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "supportsLightLayers");
			LightData.NativeFieldInfoPtr_supportsAdditionalLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightData>.NativeClassPtr, "supportsAdditionalLights");
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0001105C File Offset: 0x0000F25C
		public LightData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0005F5B8 File Offset: 0x0005D7B8
		public LightData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightData>.NativeClassPtr))
		{
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x0005F5CC File Offset: 0x0005D7CC
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x0005F5F4 File Offset: 0x0005D7F4
		public unsafe int mainLightIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_mainLightIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_mainLightIndex)) = value;
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x0005F618 File Offset: 0x0005D818
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x0005F640 File Offset: 0x0005D840
		public unsafe int additionalLightsCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_additionalLightsCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_additionalLightsCount)) = value;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x0005F664 File Offset: 0x0005D864
		// (set) Token: 0x0600155D RID: 5469 RVA: 0x0005F68C File Offset: 0x0005D88C
		public unsafe int maxPerObjectAdditionalLightsCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_maxPerObjectAdditionalLightsCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_maxPerObjectAdditionalLightsCount)) = value;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x0005F6B0 File Offset: 0x0005D8B0
		// (set) Token: 0x0600155F RID: 5471 RVA: 0x0005F6E2 File Offset: 0x0005D8E2
		public NativeArray<VisibleLight> visibleLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_visibleLights);
				return new NativeArray<VisibleLight>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<VisibleLight>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_visibleLights), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<VisibleLight>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x0005F718 File Offset: 0x0005D918
		// (set) Token: 0x06001561 RID: 5473 RVA: 0x0005F74A File Offset: 0x0005D94A
		public NativeArray<int> originalIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_originalIndices);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_originalIndices), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x0005F780 File Offset: 0x0005D980
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x0005F7A8 File Offset: 0x0005D9A8
		public unsafe bool shadeAdditionalLightsPerVertex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_shadeAdditionalLightsPerVertex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_shadeAdditionalLightsPerVertex)) = value;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x0005F7CC File Offset: 0x0005D9CC
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x0005F7F4 File Offset: 0x0005D9F4
		public unsafe bool supportsMixedLighting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_supportsMixedLighting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_supportsMixedLighting)) = value;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x0005F818 File Offset: 0x0005DA18
		// (set) Token: 0x06001567 RID: 5479 RVA: 0x0005F840 File Offset: 0x0005DA40
		public unsafe bool reflectionProbeBoxProjection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_reflectionProbeBoxProjection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_reflectionProbeBoxProjection)) = value;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x0005F864 File Offset: 0x0005DA64
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x0005F88C File Offset: 0x0005DA8C
		public unsafe bool reflectionProbeBlending
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_reflectionProbeBlending);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_reflectionProbeBlending)) = value;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x0005F8B0 File Offset: 0x0005DAB0
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x0005F8D8 File Offset: 0x0005DAD8
		public unsafe bool supportsLightLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_supportsLightLayers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_supportsLightLayers)) = value;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x0005F8FC File Offset: 0x0005DAFC
		// (set) Token: 0x0600156D RID: 5485 RVA: 0x0005F924 File Offset: 0x0005DB24
		public unsafe bool supportsAdditionalLights
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_supportsAdditionalLights);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightData.NativeFieldInfoPtr_supportsAdditionalLights)) = value;
			}
		}

		// Token: 0x04000F5C RID: 3932
		private static readonly IntPtr NativeFieldInfoPtr_mainLightIndex;

		// Token: 0x04000F5D RID: 3933
		private static readonly IntPtr NativeFieldInfoPtr_additionalLightsCount;

		// Token: 0x04000F5E RID: 3934
		private static readonly IntPtr NativeFieldInfoPtr_maxPerObjectAdditionalLightsCount;

		// Token: 0x04000F5F RID: 3935
		private static readonly IntPtr NativeFieldInfoPtr_visibleLights;

		// Token: 0x04000F60 RID: 3936
		private static readonly IntPtr NativeFieldInfoPtr_originalIndices;

		// Token: 0x04000F61 RID: 3937
		private static readonly IntPtr NativeFieldInfoPtr_shadeAdditionalLightsPerVertex;

		// Token: 0x04000F62 RID: 3938
		private static readonly IntPtr NativeFieldInfoPtr_supportsMixedLighting;

		// Token: 0x04000F63 RID: 3939
		private static readonly IntPtr NativeFieldInfoPtr_reflectionProbeBoxProjection;

		// Token: 0x04000F64 RID: 3940
		private static readonly IntPtr NativeFieldInfoPtr_reflectionProbeBlending;

		// Token: 0x04000F65 RID: 3941
		private static readonly IntPtr NativeFieldInfoPtr_supportsLightLayers;

		// Token: 0x04000F66 RID: 3942
		private static readonly IntPtr NativeFieldInfoPtr_supportsAdditionalLights;
	}
}
