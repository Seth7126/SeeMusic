using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000176 RID: 374
	public sealed class ShadowData : ValueType
	{
		// Token: 0x060015C6 RID: 5574 RVA: 0x00060C3C File Offset: 0x0005EE3C
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowData()
		{
			Il2CppClassPointerStore<ShadowData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowData>.NativeClassPtr);
			ShadowData.NativeFieldInfoPtr_supportsMainLightShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "supportsMainLightShadows");
			ShadowData.NativeFieldInfoPtr_requiresScreenSpaceShadowResolve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "requiresScreenSpaceShadowResolve");
			ShadowData.NativeFieldInfoPtr_mainLightShadowmapWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "mainLightShadowmapWidth");
			ShadowData.NativeFieldInfoPtr_mainLightShadowmapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "mainLightShadowmapHeight");
			ShadowData.NativeFieldInfoPtr_mainLightShadowCascadesCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "mainLightShadowCascadesCount");
			ShadowData.NativeFieldInfoPtr_mainLightShadowCascadesSplit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "mainLightShadowCascadesSplit");
			ShadowData.NativeFieldInfoPtr_mainLightShadowCascadeBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "mainLightShadowCascadeBorder");
			ShadowData.NativeFieldInfoPtr_supportsAdditionalLightShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "supportsAdditionalLightShadows");
			ShadowData.NativeFieldInfoPtr_additionalLightsShadowmapWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "additionalLightsShadowmapWidth");
			ShadowData.NativeFieldInfoPtr_additionalLightsShadowmapHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "additionalLightsShadowmapHeight");
			ShadowData.NativeFieldInfoPtr_supportsSoftShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "supportsSoftShadows");
			ShadowData.NativeFieldInfoPtr_shadowmapDepthBufferBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "shadowmapDepthBufferBits");
			ShadowData.NativeFieldInfoPtr_bias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "bias");
			ShadowData.NativeFieldInfoPtr_resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "resolution");
			ShadowData.NativeFieldInfoPtr_isKeywordAdditionalLightShadowsEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "isKeywordAdditionalLightShadowsEnabled");
			ShadowData.NativeFieldInfoPtr_isKeywordSoftShadowsEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowData>.NativeClassPtr, "isKeywordSoftShadowsEnabled");
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x0001105C File Offset: 0x0000F25C
		public ShadowData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x00060DAC File Offset: 0x0005EFAC
		public ShadowData()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowData>.NativeClassPtr))
		{
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x00060DC0 File Offset: 0x0005EFC0
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x00060DE8 File Offset: 0x0005EFE8
		public unsafe bool supportsMainLightShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_supportsMainLightShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_supportsMainLightShadows)) = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x00060E0C File Offset: 0x0005F00C
		// (set) Token: 0x060015CC RID: 5580 RVA: 0x00060E34 File Offset: 0x0005F034
		public unsafe bool requiresScreenSpaceShadowResolve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_requiresScreenSpaceShadowResolve);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_requiresScreenSpaceShadowResolve)) = value;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x00060E58 File Offset: 0x0005F058
		// (set) Token: 0x060015CE RID: 5582 RVA: 0x00060E80 File Offset: 0x0005F080
		public unsafe int mainLightShadowmapWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowmapWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowmapWidth)) = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x00060EA4 File Offset: 0x0005F0A4
		// (set) Token: 0x060015D0 RID: 5584 RVA: 0x00060ECC File Offset: 0x0005F0CC
		public unsafe int mainLightShadowmapHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowmapHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowmapHeight)) = value;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x00060EF0 File Offset: 0x0005F0F0
		// (set) Token: 0x060015D2 RID: 5586 RVA: 0x00060F18 File Offset: 0x0005F118
		public unsafe int mainLightShadowCascadesCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowCascadesCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowCascadesCount)) = value;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x00060F3C File Offset: 0x0005F13C
		// (set) Token: 0x060015D4 RID: 5588 RVA: 0x00060F64 File Offset: 0x0005F164
		public unsafe Vector3 mainLightShadowCascadesSplit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowCascadesSplit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowCascadesSplit)) = value;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x00060F88 File Offset: 0x0005F188
		// (set) Token: 0x060015D6 RID: 5590 RVA: 0x00060FB0 File Offset: 0x0005F1B0
		public unsafe float mainLightShadowCascadeBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowCascadeBorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_mainLightShadowCascadeBorder)) = value;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x00060FD4 File Offset: 0x0005F1D4
		// (set) Token: 0x060015D8 RID: 5592 RVA: 0x00060FFC File Offset: 0x0005F1FC
		public unsafe bool supportsAdditionalLightShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_supportsAdditionalLightShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_supportsAdditionalLightShadows)) = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x00061020 File Offset: 0x0005F220
		// (set) Token: 0x060015DA RID: 5594 RVA: 0x00061048 File Offset: 0x0005F248
		public unsafe int additionalLightsShadowmapWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_additionalLightsShadowmapWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_additionalLightsShadowmapWidth)) = value;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x0006106C File Offset: 0x0005F26C
		// (set) Token: 0x060015DC RID: 5596 RVA: 0x00061094 File Offset: 0x0005F294
		public unsafe int additionalLightsShadowmapHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_additionalLightsShadowmapHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_additionalLightsShadowmapHeight)) = value;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x000610B8 File Offset: 0x0005F2B8
		// (set) Token: 0x060015DE RID: 5598 RVA: 0x000610E0 File Offset: 0x0005F2E0
		public unsafe bool supportsSoftShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_supportsSoftShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_supportsSoftShadows)) = value;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x00061104 File Offset: 0x0005F304
		// (set) Token: 0x060015E0 RID: 5600 RVA: 0x0006112C File Offset: 0x0005F32C
		public unsafe int shadowmapDepthBufferBits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_shadowmapDepthBufferBits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_shadowmapDepthBufferBits)) = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x00061150 File Offset: 0x0005F350
		// (set) Token: 0x060015E2 RID: 5602 RVA: 0x00061184 File Offset: 0x0005F384
		public unsafe List<Vector4> bias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_bias);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_bias), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x000611AC File Offset: 0x0005F3AC
		// (set) Token: 0x060015E4 RID: 5604 RVA: 0x000611E0 File Offset: 0x0005F3E0
		public unsafe List<int> resolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_resolution);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_resolution), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00061208 File Offset: 0x0005F408
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x00061230 File Offset: 0x0005F430
		public unsafe bool isKeywordAdditionalLightShadowsEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_isKeywordAdditionalLightShadowsEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_isKeywordAdditionalLightShadowsEnabled)) = value;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x00061254 File Offset: 0x0005F454
		// (set) Token: 0x060015E8 RID: 5608 RVA: 0x0006127C File Offset: 0x0005F47C
		public unsafe bool isKeywordSoftShadowsEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_isKeywordSoftShadowsEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowData.NativeFieldInfoPtr_isKeywordSoftShadowsEnabled)) = value;
			}
		}

		// Token: 0x04000F96 RID: 3990
		private static readonly IntPtr NativeFieldInfoPtr_supportsMainLightShadows;

		// Token: 0x04000F97 RID: 3991
		private static readonly IntPtr NativeFieldInfoPtr_requiresScreenSpaceShadowResolve;

		// Token: 0x04000F98 RID: 3992
		private static readonly IntPtr NativeFieldInfoPtr_mainLightShadowmapWidth;

		// Token: 0x04000F99 RID: 3993
		private static readonly IntPtr NativeFieldInfoPtr_mainLightShadowmapHeight;

		// Token: 0x04000F9A RID: 3994
		private static readonly IntPtr NativeFieldInfoPtr_mainLightShadowCascadesCount;

		// Token: 0x04000F9B RID: 3995
		private static readonly IntPtr NativeFieldInfoPtr_mainLightShadowCascadesSplit;

		// Token: 0x04000F9C RID: 3996
		private static readonly IntPtr NativeFieldInfoPtr_mainLightShadowCascadeBorder;

		// Token: 0x04000F9D RID: 3997
		private static readonly IntPtr NativeFieldInfoPtr_supportsAdditionalLightShadows;

		// Token: 0x04000F9E RID: 3998
		private static readonly IntPtr NativeFieldInfoPtr_additionalLightsShadowmapWidth;

		// Token: 0x04000F9F RID: 3999
		private static readonly IntPtr NativeFieldInfoPtr_additionalLightsShadowmapHeight;

		// Token: 0x04000FA0 RID: 4000
		private static readonly IntPtr NativeFieldInfoPtr_supportsSoftShadows;

		// Token: 0x04000FA1 RID: 4001
		private static readonly IntPtr NativeFieldInfoPtr_shadowmapDepthBufferBits;

		// Token: 0x04000FA2 RID: 4002
		private static readonly IntPtr NativeFieldInfoPtr_bias;

		// Token: 0x04000FA3 RID: 4003
		private static readonly IntPtr NativeFieldInfoPtr_resolution;

		// Token: 0x04000FA4 RID: 4004
		private static readonly IntPtr NativeFieldInfoPtr_isKeywordAdditionalLightShadowsEnabled;

		// Token: 0x04000FA5 RID: 4005
		private static readonly IntPtr NativeFieldInfoPtr_isKeywordSoftShadowsEnabled;
	}
}
