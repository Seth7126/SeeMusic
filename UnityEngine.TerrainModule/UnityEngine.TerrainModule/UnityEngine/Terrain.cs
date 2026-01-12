using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	public sealed class Terrain : Behaviour
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002994 File Offset: 0x00000B94
		public unsafe TerrainData terrainData
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1177870, RefRangeEnd = 1177873, XrefRangeStart = 1177868, XrefRangeEnd = 1177870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Terrain.NativeMethodInfoPtr_get_terrainData_Public_get_TerrainData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TerrainData>(intPtr3) : null;
			}
			set
			{
				Terrain.set_terrainDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000021BC File Offset: 0x000003BC
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public unsafe bool allowAutoConnect
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177873, XrefRangeEnd = 1177875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Terrain.NativeMethodInfoPtr_get_allowAutoConnect_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Terrain.set_allowAutoConnectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000009 RID: 9 RVA: 0x0000220C File Offset: 0x0000040C
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00002D06 File Offset: 0x00000F06
		public unsafe int groupingID
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177875, XrefRangeEnd = 1177877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Terrain.NativeMethodInfoPtr_get_groupingID_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Terrain.set_groupingIDDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x0000225C File Offset: 0x0000045C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1177879, RefRangeEnd = 1177880, XrefRangeStart = 1177877, XrefRangeEnd = 1177879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNeighbors(Terrain left, Terrain top, Terrain right, Terrain bottom)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(top);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bottom);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Terrain.NativeMethodInfoPtr_SetNeighbors_Public_Void_Terrain_Terrain_Terrain_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002300 File Offset: 0x00000500
		public unsafe static Il2CppReferenceArray<Terrain> activeTerrains
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177880, XrefRangeEnd = 1177882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Terrain.NativeMethodInfoPtr_get_activeTerrains_Public_Static_get_Il2CppReferenceArray_1_Terrain_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Terrain>>(intPtr3) : null;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002348 File Offset: 0x00000548
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Terrain()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Terrain>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Terrain.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002394 File Offset: 0x00000594
		// Note: this type is marked as 'beforefieldinit'.
		static Terrain()
		{
			Il2CppClassPointerStore<Terrain>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TerrainModule.dll", "UnityEngine", "Terrain");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Terrain>.NativeClassPtr);
			Terrain.NativeMethodInfoPtr_get_terrainData_Public_get_TerrainData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Terrain>.NativeClassPtr, 100663299);
			Terrain.NativeMethodInfoPtr_get_allowAutoConnect_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Terrain>.NativeClassPtr, 100663300);
			Terrain.NativeMethodInfoPtr_get_groupingID_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Terrain>.NativeClassPtr, 100663301);
			Terrain.NativeMethodInfoPtr_SetNeighbors_Public_Void_Terrain_Terrain_Terrain_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Terrain>.NativeClassPtr, 100663302);
			Terrain.NativeMethodInfoPtr_get_activeTerrains_Public_Static_get_Il2CppReferenceArray_1_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Terrain>.NativeClassPtr, 100663303);
			Terrain.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Terrain>.NativeClassPtr, 100663304);
			Terrain.set_terrainDataDelegateField = IL2CPP.ResolveICall<Terrain.set_terrainDataDelegate>("UnityEngine.Terrain::set_terrainData");
			Terrain.get_treeDistanceDelegateField = IL2CPP.ResolveICall<Terrain.get_treeDistanceDelegate>("UnityEngine.Terrain::get_treeDistance");
			Terrain.set_treeDistanceDelegateField = IL2CPP.ResolveICall<Terrain.set_treeDistanceDelegate>("UnityEngine.Terrain::set_treeDistance");
			Terrain.get_treeBillboardDistanceDelegateField = IL2CPP.ResolveICall<Terrain.get_treeBillboardDistanceDelegate>("UnityEngine.Terrain::get_treeBillboardDistance");
			Terrain.set_treeBillboardDistanceDelegateField = IL2CPP.ResolveICall<Terrain.set_treeBillboardDistanceDelegate>("UnityEngine.Terrain::set_treeBillboardDistance");
			Terrain.get_treeCrossFadeLengthDelegateField = IL2CPP.ResolveICall<Terrain.get_treeCrossFadeLengthDelegate>("UnityEngine.Terrain::get_treeCrossFadeLength");
			Terrain.set_treeCrossFadeLengthDelegateField = IL2CPP.ResolveICall<Terrain.set_treeCrossFadeLengthDelegate>("UnityEngine.Terrain::set_treeCrossFadeLength");
			Terrain.get_treeMaximumFullLODCountDelegateField = IL2CPP.ResolveICall<Terrain.get_treeMaximumFullLODCountDelegate>("UnityEngine.Terrain::get_treeMaximumFullLODCount");
			Terrain.set_treeMaximumFullLODCountDelegateField = IL2CPP.ResolveICall<Terrain.set_treeMaximumFullLODCountDelegate>("UnityEngine.Terrain::set_treeMaximumFullLODCount");
			Terrain.get_detailObjectDistanceDelegateField = IL2CPP.ResolveICall<Terrain.get_detailObjectDistanceDelegate>("UnityEngine.Terrain::get_detailObjectDistance");
			Terrain.set_detailObjectDistanceDelegateField = IL2CPP.ResolveICall<Terrain.set_detailObjectDistanceDelegate>("UnityEngine.Terrain::set_detailObjectDistance");
			Terrain.get_detailObjectDensityDelegateField = IL2CPP.ResolveICall<Terrain.get_detailObjectDensityDelegate>("UnityEngine.Terrain::get_detailObjectDensity");
			Terrain.set_detailObjectDensityDelegateField = IL2CPP.ResolveICall<Terrain.set_detailObjectDensityDelegate>("UnityEngine.Terrain::set_detailObjectDensity");
			Terrain.get_heightmapPixelErrorDelegateField = IL2CPP.ResolveICall<Terrain.get_heightmapPixelErrorDelegate>("UnityEngine.Terrain::get_heightmapPixelError");
			Terrain.set_heightmapPixelErrorDelegateField = IL2CPP.ResolveICall<Terrain.set_heightmapPixelErrorDelegate>("UnityEngine.Terrain::set_heightmapPixelError");
			Terrain.get_heightmapMaximumLODDelegateField = IL2CPP.ResolveICall<Terrain.get_heightmapMaximumLODDelegate>("UnityEngine.Terrain::get_heightmapMaximumLOD");
			Terrain.set_heightmapMaximumLODDelegateField = IL2CPP.ResolveICall<Terrain.set_heightmapMaximumLODDelegate>("UnityEngine.Terrain::set_heightmapMaximumLOD");
			Terrain.get_basemapDistanceDelegateField = IL2CPP.ResolveICall<Terrain.get_basemapDistanceDelegate>("UnityEngine.Terrain::get_basemapDistance");
			Terrain.set_basemapDistanceDelegateField = IL2CPP.ResolveICall<Terrain.set_basemapDistanceDelegate>("UnityEngine.Terrain::set_basemapDistance");
			Terrain.get_lightmapIndexDelegateField = IL2CPP.ResolveICall<Terrain.get_lightmapIndexDelegate>("UnityEngine.Terrain::get_lightmapIndex");
			Terrain.set_lightmapIndexDelegateField = IL2CPP.ResolveICall<Terrain.set_lightmapIndexDelegate>("UnityEngine.Terrain::set_lightmapIndex");
			Terrain.get_realtimeLightmapIndexDelegateField = IL2CPP.ResolveICall<Terrain.get_realtimeLightmapIndexDelegate>("UnityEngine.Terrain::get_realtimeLightmapIndex");
			Terrain.set_realtimeLightmapIndexDelegateField = IL2CPP.ResolveICall<Terrain.set_realtimeLightmapIndexDelegate>("UnityEngine.Terrain::set_realtimeLightmapIndex");
			Terrain.get_freeUnusedRenderingResourcesDelegateField = IL2CPP.ResolveICall<Terrain.get_freeUnusedRenderingResourcesDelegate>("UnityEngine.Terrain::get_freeUnusedRenderingResources");
			Terrain.set_freeUnusedRenderingResourcesDelegateField = IL2CPP.ResolveICall<Terrain.set_freeUnusedRenderingResourcesDelegate>("UnityEngine.Terrain::set_freeUnusedRenderingResources");
			Terrain.get_keepUnusedRenderingResourcesDelegateField = IL2CPP.ResolveICall<Terrain.get_keepUnusedRenderingResourcesDelegate>("UnityEngine.Terrain::get_keepUnusedRenderingResources");
			Terrain.set_keepUnusedRenderingResourcesDelegateField = IL2CPP.ResolveICall<Terrain.set_keepUnusedRenderingResourcesDelegate>("UnityEngine.Terrain::set_keepUnusedRenderingResources");
			Terrain.GetKeepUnusedCameraRenderingResourcesDelegateField = IL2CPP.ResolveICall<Terrain.GetKeepUnusedCameraRenderingResourcesDelegate>("UnityEngine.Terrain::GetKeepUnusedCameraRenderingResources");
			Terrain.SetKeepUnusedCameraRenderingResourcesDelegateField = IL2CPP.ResolveICall<Terrain.SetKeepUnusedCameraRenderingResourcesDelegate>("UnityEngine.Terrain::SetKeepUnusedCameraRenderingResources");
			Terrain.get_shadowCastingModeDelegateField = IL2CPP.ResolveICall<Terrain.get_shadowCastingModeDelegate>("UnityEngine.Terrain::get_shadowCastingMode");
			Terrain.set_shadowCastingModeDelegateField = IL2CPP.ResolveICall<Terrain.set_shadowCastingModeDelegate>("UnityEngine.Terrain::set_shadowCastingMode");
			Terrain.get_reflectionProbeUsageDelegateField = IL2CPP.ResolveICall<Terrain.get_reflectionProbeUsageDelegate>("UnityEngine.Terrain::get_reflectionProbeUsage");
			Terrain.set_reflectionProbeUsageDelegateField = IL2CPP.ResolveICall<Terrain.set_reflectionProbeUsageDelegate>("UnityEngine.Terrain::set_reflectionProbeUsage");
			Terrain.get_materialTemplateDelegateField = IL2CPP.ResolveICall<Terrain.get_materialTemplateDelegate>("UnityEngine.Terrain::get_materialTemplate");
			Terrain.set_materialTemplateDelegateField = IL2CPP.ResolveICall<Terrain.set_materialTemplateDelegate>("UnityEngine.Terrain::set_materialTemplate");
			Terrain.get_drawHeightmapDelegateField = IL2CPP.ResolveICall<Terrain.get_drawHeightmapDelegate>("UnityEngine.Terrain::get_drawHeightmap");
			Terrain.set_drawHeightmapDelegateField = IL2CPP.ResolveICall<Terrain.set_drawHeightmapDelegate>("UnityEngine.Terrain::set_drawHeightmap");
			Terrain.set_allowAutoConnectDelegateField = IL2CPP.ResolveICall<Terrain.set_allowAutoConnectDelegate>("UnityEngine.Terrain::set_allowAutoConnect");
			Terrain.set_groupingIDDelegateField = IL2CPP.ResolveICall<Terrain.set_groupingIDDelegate>("UnityEngine.Terrain::set_groupingID");
			Terrain.get_drawInstancedDelegateField = IL2CPP.ResolveICall<Terrain.get_drawInstancedDelegate>("UnityEngine.Terrain::get_drawInstanced");
			Terrain.set_drawInstancedDelegateField = IL2CPP.ResolveICall<Terrain.set_drawInstancedDelegate>("UnityEngine.Terrain::set_drawInstanced");
			Terrain.get_normalmapTextureDelegateField = IL2CPP.ResolveICall<Terrain.get_normalmapTextureDelegate>("UnityEngine.Terrain::get_normalmapTexture");
			Terrain.get_drawTreesAndFoliageDelegateField = IL2CPP.ResolveICall<Terrain.get_drawTreesAndFoliageDelegate>("UnityEngine.Terrain::get_drawTreesAndFoliage");
			Terrain.set_drawTreesAndFoliageDelegateField = IL2CPP.ResolveICall<Terrain.set_drawTreesAndFoliageDelegate>("UnityEngine.Terrain::set_drawTreesAndFoliage");
			Terrain.get_treeLODBiasMultiplierDelegateField = IL2CPP.ResolveICall<Terrain.get_treeLODBiasMultiplierDelegate>("UnityEngine.Terrain::get_treeLODBiasMultiplier");
			Terrain.set_treeLODBiasMultiplierDelegateField = IL2CPP.ResolveICall<Terrain.set_treeLODBiasMultiplierDelegate>("UnityEngine.Terrain::set_treeLODBiasMultiplier");
			Terrain.get_collectDetailPatchesDelegateField = IL2CPP.ResolveICall<Terrain.get_collectDetailPatchesDelegate>("UnityEngine.Terrain::get_collectDetailPatches");
			Terrain.set_collectDetailPatchesDelegateField = IL2CPP.ResolveICall<Terrain.set_collectDetailPatchesDelegate>("UnityEngine.Terrain::set_collectDetailPatches");
			Terrain.get_editorRenderFlagsDelegateField = IL2CPP.ResolveICall<Terrain.get_editorRenderFlagsDelegate>("UnityEngine.Terrain::get_editorRenderFlags");
			Terrain.set_editorRenderFlagsDelegateField = IL2CPP.ResolveICall<Terrain.set_editorRenderFlagsDelegate>("UnityEngine.Terrain::set_editorRenderFlags");
			Terrain.FlushDelegateField = IL2CPP.ResolveICall<Terrain.FlushDelegate>("UnityEngine.Terrain::Flush");
			Terrain.SetSplatMaterialPropertyBlockDelegateField = IL2CPP.ResolveICall<Terrain.SetSplatMaterialPropertyBlockDelegate>("UnityEngine.Terrain::SetSplatMaterialPropertyBlock");
			Terrain.Internal_GetSplatMaterialPropertyBlockDelegateField = IL2CPP.ResolveICall<Terrain.Internal_GetSplatMaterialPropertyBlockDelegate>("UnityEngine.Terrain::Internal_GetSplatMaterialPropertyBlock");
			Terrain.get_preserveTreePrototypeLayersDelegateField = IL2CPP.ResolveICall<Terrain.get_preserveTreePrototypeLayersDelegate>("UnityEngine.Terrain::get_preserveTreePrototypeLayers");
			Terrain.set_preserveTreePrototypeLayersDelegateField = IL2CPP.ResolveICall<Terrain.set_preserveTreePrototypeLayersDelegate>("UnityEngine.Terrain::set_preserveTreePrototypeLayers");
			Terrain.get_heightmapFormatDelegateField = IL2CPP.ResolveICall<Terrain.get_heightmapFormatDelegate>("UnityEngine.Terrain::get_heightmapFormat");
			Terrain.get_normalmapFormatDelegateField = IL2CPP.ResolveICall<Terrain.get_normalmapFormatDelegate>("UnityEngine.Terrain::get_normalmapFormat");
			Terrain.get_holesFormatDelegateField = IL2CPP.ResolveICall<Terrain.get_holesFormatDelegate>("UnityEngine.Terrain::get_holesFormat");
			Terrain.get_compressedHolesFormatDelegateField = IL2CPP.ResolveICall<Terrain.get_compressedHolesFormatDelegate>("UnityEngine.Terrain::get_compressedHolesFormat");
			Terrain.get_activeTerrainDelegateField = IL2CPP.ResolveICall<Terrain.get_activeTerrainDelegate>("UnityEngine.Terrain::get_activeTerrain");
			Terrain.SetConnectivityDirtyDelegateField = IL2CPP.ResolveICall<Terrain.SetConnectivityDirtyDelegate>("UnityEngine.Terrain::SetConnectivityDirty");
			Terrain.Internal_FillActiveTerrainListDelegateField = IL2CPP.ResolveICall<Terrain.Internal_FillActiveTerrainListDelegate>("UnityEngine.Terrain::Internal_FillActiveTerrainList");
			Terrain.CreateTerrainGameObjectDelegateField = IL2CPP.ResolveICall<Terrain.CreateTerrainGameObjectDelegate>("UnityEngine.Terrain::CreateTerrainGameObject");
			Terrain.get_leftNeighborDelegateField = IL2CPP.ResolveICall<Terrain.get_leftNeighborDelegate>("UnityEngine.Terrain::get_leftNeighbor");
			Terrain.get_rightNeighborDelegateField = IL2CPP.ResolveICall<Terrain.get_rightNeighborDelegate>("UnityEngine.Terrain::get_rightNeighbor");
			Terrain.get_topNeighborDelegateField = IL2CPP.ResolveICall<Terrain.get_topNeighborDelegate>("UnityEngine.Terrain::get_topNeighbor");
			Terrain.get_bottomNeighborDelegateField = IL2CPP.ResolveICall<Terrain.get_bottomNeighborDelegate>("UnityEngine.Terrain::get_bottomNeighbor");
			Terrain.get_renderingLayerMaskDelegateField = IL2CPP.ResolveICall<Terrain.get_renderingLayerMaskDelegate>("UnityEngine.Terrain::get_renderingLayerMask");
			Terrain.set_renderingLayerMaskDelegateField = IL2CPP.ResolveICall<Terrain.set_renderingLayerMaskDelegate>("UnityEngine.Terrain::set_renderingLayerMask");
			Terrain.get_lightmapScaleOffset_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.get_lightmapScaleOffset_InjectedDelegate>("UnityEngine.Terrain::get_lightmapScaleOffset_Injected");
			Terrain.set_lightmapScaleOffset_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.set_lightmapScaleOffset_InjectedDelegate>("UnityEngine.Terrain::set_lightmapScaleOffset_Injected");
			Terrain.get_realtimeLightmapScaleOffset_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.get_realtimeLightmapScaleOffset_InjectedDelegate>("UnityEngine.Terrain::get_realtimeLightmapScaleOffset_Injected");
			Terrain.set_realtimeLightmapScaleOffset_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.set_realtimeLightmapScaleOffset_InjectedDelegate>("UnityEngine.Terrain::set_realtimeLightmapScaleOffset_Injected");
			Terrain.get_patchBoundsMultiplier_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.get_patchBoundsMultiplier_InjectedDelegate>("UnityEngine.Terrain::get_patchBoundsMultiplier_Injected");
			Terrain.set_patchBoundsMultiplier_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.set_patchBoundsMultiplier_InjectedDelegate>("UnityEngine.Terrain::set_patchBoundsMultiplier_Injected");
			Terrain.SampleHeight_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.SampleHeight_InjectedDelegate>("UnityEngine.Terrain::SampleHeight_Injected");
			Terrain.AddTreeInstance_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.AddTreeInstance_InjectedDelegate>("UnityEngine.Terrain::AddTreeInstance_Injected");
			Terrain.GetPosition_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.GetPosition_InjectedDelegate>("UnityEngine.Terrain::GetPosition_Injected");
			Terrain.RemoveTrees_InjectedDelegateField = IL2CPP.ResolveICall<Terrain.RemoveTrees_InjectedDelegate>("UnityEngine.Terrain::RemoveTrees_Injected");
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000028DD File Offset: 0x00000ADD
		public Terrain(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000028E8 File Offset: 0x00000AE8
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002900 File Offset: 0x00000B00
		public float splatmapDistance
		{
			get
			{
				return this.basemapDistance;
			}
			set
			{
				this.basemapDistance = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000290C File Offset: 0x00000B0C
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002927 File Offset: 0x00000B27
		public bool castShadows
		{
			get
			{
				return this.shadowCastingMode > ShadowCastingMode.Off;
			}
			set
			{
				this.shadowCastingMode = (value ? ShadowCastingMode.TwoSided : ShadowCastingMode.Off);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002938 File Offset: 0x00000B38
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000294B File Offset: 0x00000B4B
		public Terrain.MaterialType materialType
		{
			get
			{
				return Terrain.MaterialType.Custom;
			}
			set
			{
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002950 File Offset: 0x00000B50
		// (set) Token: 0x06000016 RID: 22 RVA: 0x0000294B File Offset: 0x00000B4B
		public Color legacySpecular
		{
			get
			{
				return Color.gray;
			}
			set
			{
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002968 File Offset: 0x00000B68
		// (set) Token: 0x06000018 RID: 24 RVA: 0x0000294B File Offset: 0x00000B4B
		public float legacyShininess
		{
			get
			{
				return 0.078125f;
			}
			set
			{
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000297F File Offset: 0x00000B7F
		public void ApplyDelayedHeightmapModification()
		{
			TerrainData terrainData = this.terrainData;
			if (terrainData != null)
			{
				terrainData.SyncHeightmap();
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000029AF File Offset: 0x00000BAF
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000029C1 File Offset: 0x00000BC1
		public float treeDistance
		{
			get
			{
				return Terrain.get_treeDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_treeDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000029D7 File Offset: 0x00000BD7
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000029E9 File Offset: 0x00000BE9
		public float treeBillboardDistance
		{
			get
			{
				return Terrain.get_treeBillboardDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_treeBillboardDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000029FF File Offset: 0x00000BFF
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002A11 File Offset: 0x00000C11
		public float treeCrossFadeLength
		{
			get
			{
				return Terrain.get_treeCrossFadeLengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_treeCrossFadeLengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002A27 File Offset: 0x00000C27
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002A39 File Offset: 0x00000C39
		public int treeMaximumFullLODCount
		{
			get
			{
				return Terrain.get_treeMaximumFullLODCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_treeMaximumFullLODCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002A4F File Offset: 0x00000C4F
		// (set) Token: 0x06000024 RID: 36 RVA: 0x00002A61 File Offset: 0x00000C61
		public float detailObjectDistance
		{
			get
			{
				return Terrain.get_detailObjectDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_detailObjectDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002A77 File Offset: 0x00000C77
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00002A89 File Offset: 0x00000C89
		public float detailObjectDensity
		{
			get
			{
				return Terrain.get_detailObjectDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_detailObjectDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002A9F File Offset: 0x00000C9F
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00002AB1 File Offset: 0x00000CB1
		public float heightmapPixelError
		{
			get
			{
				return Terrain.get_heightmapPixelErrorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_heightmapPixelErrorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002AC7 File Offset: 0x00000CC7
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00002AD9 File Offset: 0x00000CD9
		public int heightmapMaximumLOD
		{
			get
			{
				return Terrain.get_heightmapMaximumLODDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_heightmapMaximumLODDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002AEF File Offset: 0x00000CEF
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00002B01 File Offset: 0x00000D01
		public float basemapDistance
		{
			get
			{
				return Terrain.get_basemapDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_basemapDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002B17 File Offset: 0x00000D17
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002B29 File Offset: 0x00000D29
		public int lightmapIndex
		{
			get
			{
				return Terrain.get_lightmapIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_lightmapIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002B3F File Offset: 0x00000D3F
		// (set) Token: 0x06000030 RID: 48 RVA: 0x00002B51 File Offset: 0x00000D51
		public int realtimeLightmapIndex
		{
			get
			{
				return Terrain.get_realtimeLightmapIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_realtimeLightmapIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002B68 File Offset: 0x00000D68
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002B7E File Offset: 0x00000D7E
		public Vector4 lightmapScaleOffset
		{
			get
			{
				Vector4 vector;
				this.get_lightmapScaleOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_lightmapScaleOffset_Injected(ref value);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002B88 File Offset: 0x00000D88
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002B9E File Offset: 0x00000D9E
		public Vector4 realtimeLightmapScaleOffset
		{
			get
			{
				Vector4 vector;
				this.get_realtimeLightmapScaleOffset_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_realtimeLightmapScaleOffset_Injected(ref value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002BA8 File Offset: 0x00000DA8
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002BBA File Offset: 0x00000DBA
		public bool freeUnusedRenderingResources
		{
			get
			{
				return Terrain.get_freeUnusedRenderingResourcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_freeUnusedRenderingResourcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002BD0 File Offset: 0x00000DD0
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002BE2 File Offset: 0x00000DE2
		public bool keepUnusedRenderingResources
		{
			get
			{
				return Terrain.get_keepUnusedRenderingResourcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_keepUnusedRenderingResourcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002BF8 File Offset: 0x00000DF8
		public bool GetKeepUnusedCameraRenderingResources(int cameraInstanceID)
		{
			return Terrain.GetKeepUnusedCameraRenderingResourcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), cameraInstanceID);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002C0E File Offset: 0x00000E0E
		public void SetKeepUnusedCameraRenderingResources(int cameraInstanceID, bool keepUnused)
		{
			Terrain.SetKeepUnusedCameraRenderingResourcesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), cameraInstanceID, keepUnused);
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002C28 File Offset: 0x00000E28
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002C3A File Offset: 0x00000E3A
		public ShadowCastingMode shadowCastingMode
		{
			get
			{
				return Terrain.get_shadowCastingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_shadowCastingModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002C50 File Offset: 0x00000E50
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002C62 File Offset: 0x00000E62
		public ReflectionProbeUsage reflectionProbeUsage
		{
			get
			{
				return Terrain.get_reflectionProbeUsageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_reflectionProbeUsageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002C78 File Offset: 0x00000E78
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002CAD File Offset: 0x00000EAD
		public Material materialTemplate
		{
			get
			{
				IntPtr intPtr = Terrain.get_materialTemplateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				Terrain.set_materialTemplateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002CC8 File Offset: 0x00000EC8
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00002CDA File Offset: 0x00000EDA
		public bool drawHeightmap
		{
			get
			{
				return Terrain.get_drawHeightmapDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_drawHeightmapDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002D1C File Offset: 0x00000F1C
		// (set) Token: 0x06000046 RID: 70 RVA: 0x00002D2E File Offset: 0x00000F2E
		public bool drawInstanced
		{
			get
			{
				return Terrain.get_drawInstancedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_drawInstancedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002D44 File Offset: 0x00000F44
		public RenderTexture normalmapTexture
		{
			get
			{
				IntPtr intPtr = Terrain.get_normalmapTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002D79 File Offset: 0x00000F79
		// (set) Token: 0x06000049 RID: 73 RVA: 0x00002D8B File Offset: 0x00000F8B
		public bool drawTreesAndFoliage
		{
			get
			{
				return Terrain.get_drawTreesAndFoliageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_drawTreesAndFoliageDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002DA4 File Offset: 0x00000FA4
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002DBA File Offset: 0x00000FBA
		public Vector3 patchBoundsMultiplier
		{
			get
			{
				Vector3 vector;
				this.get_patchBoundsMultiplier_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_patchBoundsMultiplier_Injected(ref value);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002DC4 File Offset: 0x00000FC4
		public float SampleHeight(Vector3 worldPosition)
		{
			return this.SampleHeight_Injected(ref worldPosition);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002DCE File Offset: 0x00000FCE
		public void AddTreeInstance(TreeInstance instance)
		{
			this.AddTreeInstance_Injected(ref instance);
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002DD8 File Offset: 0x00000FD8
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002DEA File Offset: 0x00000FEA
		public float treeLODBiasMultiplier
		{
			get
			{
				return Terrain.get_treeLODBiasMultiplierDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_treeLODBiasMultiplierDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002E00 File Offset: 0x00001000
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002E12 File Offset: 0x00001012
		public bool collectDetailPatches
		{
			get
			{
				return Terrain.get_collectDetailPatchesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_collectDetailPatchesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002E28 File Offset: 0x00001028
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002E3A File Offset: 0x0000103A
		public TerrainRenderFlags editorRenderFlags
		{
			get
			{
				return Terrain.get_editorRenderFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_editorRenderFlagsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002E50 File Offset: 0x00001050
		public Vector3 GetPosition()
		{
			Vector3 vector;
			this.GetPosition_Injected(out vector);
			return vector;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002E66 File Offset: 0x00001066
		public void Flush()
		{
			Terrain.FlushDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002E78 File Offset: 0x00001078
		public void RemoveTrees(Vector2 position, float radius, int prototypeIndex)
		{
			this.RemoveTrees_Injected(ref position, radius, prototypeIndex);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002E84 File Offset: 0x00001084
		public void SetSplatMaterialPropertyBlock(MaterialPropertyBlock properties)
		{
			Terrain.SetSplatMaterialPropertyBlockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(properties));
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002EA0 File Offset: 0x000010A0
		public void GetSplatMaterialPropertyBlock(MaterialPropertyBlock dest)
		{
			bool flag = dest == null;
			if (flag)
			{
				throw new ArgumentNullException("dest");
			}
			this.Internal_GetSplatMaterialPropertyBlock(dest);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002EC9 File Offset: 0x000010C9
		public void Internal_GetSplatMaterialPropertyBlock(MaterialPropertyBlock dest)
		{
			Terrain.Internal_GetSplatMaterialPropertyBlockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(dest));
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002EE4 File Offset: 0x000010E4
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00002EF6 File Offset: 0x000010F6
		public bool preserveTreePrototypeLayers
		{
			get
			{
				return Terrain.get_preserveTreePrototypeLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_preserveTreePrototypeLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002F0C File Offset: 0x0000110C
		public static GraphicsFormat heightmapFormat
		{
			get
			{
				return Terrain.get_heightmapFormatDelegateField();
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00002F18 File Offset: 0x00001118
		public static TextureFormat heightmapTextureFormat
		{
			get
			{
				return GraphicsFormatUtility.GetTextureFormat(Terrain.heightmapFormat);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002F34 File Offset: 0x00001134
		public static RenderTextureFormat heightmapRenderTextureFormat
		{
			get
			{
				return GraphicsFormatUtility.GetRenderTextureFormat(Terrain.heightmapFormat);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00002F50 File Offset: 0x00001150
		public static GraphicsFormat normalmapFormat
		{
			get
			{
				return Terrain.get_normalmapFormatDelegateField();
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00002F5C File Offset: 0x0000115C
		public static TextureFormat normalmapTextureFormat
		{
			get
			{
				return GraphicsFormatUtility.GetTextureFormat(Terrain.normalmapFormat);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00002F78 File Offset: 0x00001178
		public static RenderTextureFormat normalmapRenderTextureFormat
		{
			get
			{
				return GraphicsFormatUtility.GetRenderTextureFormat(Terrain.normalmapFormat);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00002F94 File Offset: 0x00001194
		public static GraphicsFormat holesFormat
		{
			get
			{
				return Terrain.get_holesFormatDelegateField();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002FA0 File Offset: 0x000011A0
		public static RenderTextureFormat holesRenderTextureFormat
		{
			get
			{
				return GraphicsFormatUtility.GetRenderTextureFormat(Terrain.holesFormat);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00002FBC File Offset: 0x000011BC
		public static GraphicsFormat compressedHolesFormat
		{
			get
			{
				return Terrain.get_compressedHolesFormatDelegateField();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00002FC8 File Offset: 0x000011C8
		public static TextureFormat compressedHolesTextureFormat
		{
			get
			{
				return GraphicsFormatUtility.GetTextureFormat(Terrain.compressedHolesFormat);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002FE4 File Offset: 0x000011E4
		public static Terrain activeTerrain
		{
			get
			{
				IntPtr intPtr = Terrain.get_activeTerrainDelegateField();
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003013 File Offset: 0x00001213
		public static void SetConnectivityDirty()
		{
			Terrain.SetConnectivityDirtyDelegateField();
		}

		// Token: 0x06000068 RID: 104 RVA: 0x0000301F File Offset: 0x0000121F
		public static void GetActiveTerrains(List<Terrain> terrainList)
		{
			Terrain.Internal_FillActiveTerrainList(terrainList);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003029 File Offset: 0x00001229
		public static void Internal_FillActiveTerrainList(Object terrainList)
		{
			Terrain.Internal_FillActiveTerrainListDelegateField(IL2CPP.Il2CppObjectBaseToPtr(terrainList));
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003040 File Offset: 0x00001240
		public static GameObject CreateTerrainGameObject(TerrainData assignTerrain)
		{
			IntPtr intPtr = Terrain.CreateTerrainGameObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtr(assignTerrain));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003078 File Offset: 0x00001278
		public Terrain leftNeighbor
		{
			get
			{
				IntPtr intPtr = Terrain.get_leftNeighborDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000030B0 File Offset: 0x000012B0
		public Terrain rightNeighbor
		{
			get
			{
				IntPtr intPtr = Terrain.get_rightNeighborDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000030E8 File Offset: 0x000012E8
		public Terrain topNeighbor
		{
			get
			{
				IntPtr intPtr = Terrain.get_topNeighborDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003120 File Offset: 0x00001320
		public Terrain bottomNeighbor
		{
			get
			{
				IntPtr intPtr = Terrain.get_bottomNeighborDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Terrain>(intPtr2) : null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003155 File Offset: 0x00001355
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003167 File Offset: 0x00001367
		public uint renderingLayerMask
		{
			get
			{
				return Terrain.get_renderingLayerMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				Terrain.set_renderingLayerMaskDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000317D File Offset: 0x0000137D
		public void get_lightmapScaleOffset_Injected(out Vector4 ret)
		{
			Terrain.get_lightmapScaleOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003193 File Offset: 0x00001393
		public void set_lightmapScaleOffset_Injected(ref Vector4 value)
		{
			Terrain.set_lightmapScaleOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000031A9 File Offset: 0x000013A9
		public void get_realtimeLightmapScaleOffset_Injected(out Vector4 ret)
		{
			Terrain.get_realtimeLightmapScaleOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000031BF File Offset: 0x000013BF
		public void set_realtimeLightmapScaleOffset_Injected(ref Vector4 value)
		{
			Terrain.set_realtimeLightmapScaleOffset_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000031D5 File Offset: 0x000013D5
		public void get_patchBoundsMultiplier_Injected(out Vector3 ret)
		{
			Terrain.get_patchBoundsMultiplier_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000031EB File Offset: 0x000013EB
		public void set_patchBoundsMultiplier_Injected(ref Vector3 value)
		{
			Terrain.set_patchBoundsMultiplier_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003201 File Offset: 0x00001401
		public float SampleHeight_Injected(ref Vector3 worldPosition)
		{
			return Terrain.SampleHeight_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref worldPosition);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003217 File Offset: 0x00001417
		public void AddTreeInstance_Injected(ref TreeInstance instance)
		{
			Terrain.AddTreeInstance_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref instance);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000322D File Offset: 0x0000142D
		public void GetPosition_Injected(out Vector3 ret)
		{
			Terrain.GetPosition_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003243 File Offset: 0x00001443
		public void RemoveTrees_Injected(ref Vector2 position, float radius, int prototypeIndex)
		{
			Terrain.RemoveTrees_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, radius, prototypeIndex);
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_get_terrainData_Public_get_TerrainData_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr_get_allowAutoConnect_Public_get_Boolean_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_get_groupingID_Public_get_Int32_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_SetNeighbors_Public_Void_Terrain_Terrain_Terrain_Terrain_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_get_activeTerrains_Public_Static_get_Il2CppReferenceArray_1_Terrain_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000009 RID: 9
		private static readonly Terrain.set_terrainDataDelegate set_terrainDataDelegateField;

		// Token: 0x0400000A RID: 10
		private static readonly Terrain.get_treeDistanceDelegate get_treeDistanceDelegateField;

		// Token: 0x0400000B RID: 11
		private static readonly Terrain.set_treeDistanceDelegate set_treeDistanceDelegateField;

		// Token: 0x0400000C RID: 12
		private static readonly Terrain.get_treeBillboardDistanceDelegate get_treeBillboardDistanceDelegateField;

		// Token: 0x0400000D RID: 13
		private static readonly Terrain.set_treeBillboardDistanceDelegate set_treeBillboardDistanceDelegateField;

		// Token: 0x0400000E RID: 14
		private static readonly Terrain.get_treeCrossFadeLengthDelegate get_treeCrossFadeLengthDelegateField;

		// Token: 0x0400000F RID: 15
		private static readonly Terrain.set_treeCrossFadeLengthDelegate set_treeCrossFadeLengthDelegateField;

		// Token: 0x04000010 RID: 16
		private static readonly Terrain.get_treeMaximumFullLODCountDelegate get_treeMaximumFullLODCountDelegateField;

		// Token: 0x04000011 RID: 17
		private static readonly Terrain.set_treeMaximumFullLODCountDelegate set_treeMaximumFullLODCountDelegateField;

		// Token: 0x04000012 RID: 18
		private static readonly Terrain.get_detailObjectDistanceDelegate get_detailObjectDistanceDelegateField;

		// Token: 0x04000013 RID: 19
		private static readonly Terrain.set_detailObjectDistanceDelegate set_detailObjectDistanceDelegateField;

		// Token: 0x04000014 RID: 20
		private static readonly Terrain.get_detailObjectDensityDelegate get_detailObjectDensityDelegateField;

		// Token: 0x04000015 RID: 21
		private static readonly Terrain.set_detailObjectDensityDelegate set_detailObjectDensityDelegateField;

		// Token: 0x04000016 RID: 22
		private static readonly Terrain.get_heightmapPixelErrorDelegate get_heightmapPixelErrorDelegateField;

		// Token: 0x04000017 RID: 23
		private static readonly Terrain.set_heightmapPixelErrorDelegate set_heightmapPixelErrorDelegateField;

		// Token: 0x04000018 RID: 24
		private static readonly Terrain.get_heightmapMaximumLODDelegate get_heightmapMaximumLODDelegateField;

		// Token: 0x04000019 RID: 25
		private static readonly Terrain.set_heightmapMaximumLODDelegate set_heightmapMaximumLODDelegateField;

		// Token: 0x0400001A RID: 26
		private static readonly Terrain.get_basemapDistanceDelegate get_basemapDistanceDelegateField;

		// Token: 0x0400001B RID: 27
		private static readonly Terrain.set_basemapDistanceDelegate set_basemapDistanceDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly Terrain.get_lightmapIndexDelegate get_lightmapIndexDelegateField;

		// Token: 0x0400001D RID: 29
		private static readonly Terrain.set_lightmapIndexDelegate set_lightmapIndexDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly Terrain.get_realtimeLightmapIndexDelegate get_realtimeLightmapIndexDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly Terrain.set_realtimeLightmapIndexDelegate set_realtimeLightmapIndexDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly Terrain.get_freeUnusedRenderingResourcesDelegate get_freeUnusedRenderingResourcesDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly Terrain.set_freeUnusedRenderingResourcesDelegate set_freeUnusedRenderingResourcesDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly Terrain.get_keepUnusedRenderingResourcesDelegate get_keepUnusedRenderingResourcesDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly Terrain.set_keepUnusedRenderingResourcesDelegate set_keepUnusedRenderingResourcesDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly Terrain.GetKeepUnusedCameraRenderingResourcesDelegate GetKeepUnusedCameraRenderingResourcesDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly Terrain.SetKeepUnusedCameraRenderingResourcesDelegate SetKeepUnusedCameraRenderingResourcesDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly Terrain.get_shadowCastingModeDelegate get_shadowCastingModeDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly Terrain.set_shadowCastingModeDelegate set_shadowCastingModeDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly Terrain.get_reflectionProbeUsageDelegate get_reflectionProbeUsageDelegateField;

		// Token: 0x04000029 RID: 41
		private static readonly Terrain.set_reflectionProbeUsageDelegate set_reflectionProbeUsageDelegateField;

		// Token: 0x0400002A RID: 42
		private static readonly Terrain.get_materialTemplateDelegate get_materialTemplateDelegateField;

		// Token: 0x0400002B RID: 43
		private static readonly Terrain.set_materialTemplateDelegate set_materialTemplateDelegateField;

		// Token: 0x0400002C RID: 44
		private static readonly Terrain.get_drawHeightmapDelegate get_drawHeightmapDelegateField;

		// Token: 0x0400002D RID: 45
		private static readonly Terrain.set_drawHeightmapDelegate set_drawHeightmapDelegateField;

		// Token: 0x0400002E RID: 46
		private static readonly Terrain.set_allowAutoConnectDelegate set_allowAutoConnectDelegateField;

		// Token: 0x0400002F RID: 47
		private static readonly Terrain.set_groupingIDDelegate set_groupingIDDelegateField;

		// Token: 0x04000030 RID: 48
		private static readonly Terrain.get_drawInstancedDelegate get_drawInstancedDelegateField;

		// Token: 0x04000031 RID: 49
		private static readonly Terrain.set_drawInstancedDelegate set_drawInstancedDelegateField;

		// Token: 0x04000032 RID: 50
		private static readonly Terrain.get_normalmapTextureDelegate get_normalmapTextureDelegateField;

		// Token: 0x04000033 RID: 51
		private static readonly Terrain.get_drawTreesAndFoliageDelegate get_drawTreesAndFoliageDelegateField;

		// Token: 0x04000034 RID: 52
		private static readonly Terrain.set_drawTreesAndFoliageDelegate set_drawTreesAndFoliageDelegateField;

		// Token: 0x04000035 RID: 53
		private static readonly Terrain.get_treeLODBiasMultiplierDelegate get_treeLODBiasMultiplierDelegateField;

		// Token: 0x04000036 RID: 54
		private static readonly Terrain.set_treeLODBiasMultiplierDelegate set_treeLODBiasMultiplierDelegateField;

		// Token: 0x04000037 RID: 55
		private static readonly Terrain.get_collectDetailPatchesDelegate get_collectDetailPatchesDelegateField;

		// Token: 0x04000038 RID: 56
		private static readonly Terrain.set_collectDetailPatchesDelegate set_collectDetailPatchesDelegateField;

		// Token: 0x04000039 RID: 57
		private static readonly Terrain.get_editorRenderFlagsDelegate get_editorRenderFlagsDelegateField;

		// Token: 0x0400003A RID: 58
		private static readonly Terrain.set_editorRenderFlagsDelegate set_editorRenderFlagsDelegateField;

		// Token: 0x0400003B RID: 59
		private static readonly Terrain.FlushDelegate FlushDelegateField;

		// Token: 0x0400003C RID: 60
		private static readonly Terrain.SetSplatMaterialPropertyBlockDelegate SetSplatMaterialPropertyBlockDelegateField;

		// Token: 0x0400003D RID: 61
		private static readonly Terrain.Internal_GetSplatMaterialPropertyBlockDelegate Internal_GetSplatMaterialPropertyBlockDelegateField;

		// Token: 0x0400003E RID: 62
		private static readonly Terrain.get_preserveTreePrototypeLayersDelegate get_preserveTreePrototypeLayersDelegateField;

		// Token: 0x0400003F RID: 63
		private static readonly Terrain.set_preserveTreePrototypeLayersDelegate set_preserveTreePrototypeLayersDelegateField;

		// Token: 0x04000040 RID: 64
		private static readonly Terrain.get_heightmapFormatDelegate get_heightmapFormatDelegateField;

		// Token: 0x04000041 RID: 65
		private static readonly Terrain.get_normalmapFormatDelegate get_normalmapFormatDelegateField;

		// Token: 0x04000042 RID: 66
		private static readonly Terrain.get_holesFormatDelegate get_holesFormatDelegateField;

		// Token: 0x04000043 RID: 67
		private static readonly Terrain.get_compressedHolesFormatDelegate get_compressedHolesFormatDelegateField;

		// Token: 0x04000044 RID: 68
		private static readonly Terrain.get_activeTerrainDelegate get_activeTerrainDelegateField;

		// Token: 0x04000045 RID: 69
		private static readonly Terrain.SetConnectivityDirtyDelegate SetConnectivityDirtyDelegateField;

		// Token: 0x04000046 RID: 70
		private static readonly Terrain.Internal_FillActiveTerrainListDelegate Internal_FillActiveTerrainListDelegateField;

		// Token: 0x04000047 RID: 71
		private static readonly Terrain.CreateTerrainGameObjectDelegate CreateTerrainGameObjectDelegateField;

		// Token: 0x04000048 RID: 72
		private static readonly Terrain.get_leftNeighborDelegate get_leftNeighborDelegateField;

		// Token: 0x04000049 RID: 73
		private static readonly Terrain.get_rightNeighborDelegate get_rightNeighborDelegateField;

		// Token: 0x0400004A RID: 74
		private static readonly Terrain.get_topNeighborDelegate get_topNeighborDelegateField;

		// Token: 0x0400004B RID: 75
		private static readonly Terrain.get_bottomNeighborDelegate get_bottomNeighborDelegateField;

		// Token: 0x0400004C RID: 76
		private static readonly Terrain.get_renderingLayerMaskDelegate get_renderingLayerMaskDelegateField;

		// Token: 0x0400004D RID: 77
		private static readonly Terrain.set_renderingLayerMaskDelegate set_renderingLayerMaskDelegateField;

		// Token: 0x0400004E RID: 78
		private static readonly Terrain.get_lightmapScaleOffset_InjectedDelegate get_lightmapScaleOffset_InjectedDelegateField;

		// Token: 0x0400004F RID: 79
		private static readonly Terrain.set_lightmapScaleOffset_InjectedDelegate set_lightmapScaleOffset_InjectedDelegateField;

		// Token: 0x04000050 RID: 80
		private static readonly Terrain.get_realtimeLightmapScaleOffset_InjectedDelegate get_realtimeLightmapScaleOffset_InjectedDelegateField;

		// Token: 0x04000051 RID: 81
		private static readonly Terrain.set_realtimeLightmapScaleOffset_InjectedDelegate set_realtimeLightmapScaleOffset_InjectedDelegateField;

		// Token: 0x04000052 RID: 82
		private static readonly Terrain.get_patchBoundsMultiplier_InjectedDelegate get_patchBoundsMultiplier_InjectedDelegateField;

		// Token: 0x04000053 RID: 83
		private static readonly Terrain.set_patchBoundsMultiplier_InjectedDelegate set_patchBoundsMultiplier_InjectedDelegateField;

		// Token: 0x04000054 RID: 84
		private static readonly Terrain.SampleHeight_InjectedDelegate SampleHeight_InjectedDelegateField;

		// Token: 0x04000055 RID: 85
		private static readonly Terrain.AddTreeInstance_InjectedDelegate AddTreeInstance_InjectedDelegateField;

		// Token: 0x04000056 RID: 86
		private static readonly Terrain.GetPosition_InjectedDelegate GetPosition_InjectedDelegateField;

		// Token: 0x04000057 RID: 87
		private static readonly Terrain.RemoveTrees_InjectedDelegate RemoveTrees_InjectedDelegateField;

		// Token: 0x02000005 RID: 5
		public enum MaterialType
		{
			// Token: 0x04000059 RID: 89
			BuiltInStandard,
			// Token: 0x0400005A RID: 90
			BuiltInLegacyDiffuse,
			// Token: 0x0400005B RID: 91
			BuiltInLegacySpecular,
			// Token: 0x0400005C RID: 92
			Custom
		}

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600007C RID: 124
		private delegate void set_terrainDataDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x0600007E RID: 126
		private delegate float get_treeDistanceDelegate(IntPtr @this);

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x06000080 RID: 128
		private delegate void set_treeDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x06000082 RID: 130
		private delegate float get_treeBillboardDistanceDelegate(IntPtr @this);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000084 RID: 132
		private delegate void set_treeBillboardDistanceDelegate(IntPtr @this, float value);

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000086 RID: 134
		private delegate float get_treeCrossFadeLengthDelegate(IntPtr @this);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000088 RID: 136
		private delegate void set_treeCrossFadeLengthDelegate(IntPtr @this, float value);

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600008A RID: 138
		private delegate int get_treeMaximumFullLODCountDelegate(IntPtr @this);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x0600008C RID: 140
		private delegate void set_treeMaximumFullLODCountDelegate(IntPtr @this, int value);

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600008E RID: 142
		private delegate float get_detailObjectDistanceDelegate(IntPtr @this);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x06000090 RID: 144
		private delegate void set_detailObjectDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x06000092 RID: 146
		private delegate float get_detailObjectDensityDelegate(IntPtr @this);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000094 RID: 148
		private delegate void set_detailObjectDensityDelegate(IntPtr @this, float value);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000096 RID: 150
		private delegate float get_heightmapPixelErrorDelegate(IntPtr @this);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000098 RID: 152
		private delegate void set_heightmapPixelErrorDelegate(IntPtr @this, float value);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600009A RID: 154
		private delegate int get_heightmapMaximumLODDelegate(IntPtr @this);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600009C RID: 156
		private delegate void set_heightmapMaximumLODDelegate(IntPtr @this, int value);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600009E RID: 158
		private delegate float get_basemapDistanceDelegate(IntPtr @this);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x060000A0 RID: 160
		private delegate void set_basemapDistanceDelegate(IntPtr @this, float value);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x060000A2 RID: 162
		private delegate int get_lightmapIndexDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x060000A4 RID: 164
		private delegate void set_lightmapIndexDelegate(IntPtr @this, int value);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x060000A6 RID: 166
		private delegate int get_realtimeLightmapIndexDelegate(IntPtr @this);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x060000A8 RID: 168
		private delegate void set_realtimeLightmapIndexDelegate(IntPtr @this, int value);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x060000AA RID: 170
		private delegate bool get_freeUnusedRenderingResourcesDelegate(IntPtr @this);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x060000AC RID: 172
		private delegate void set_freeUnusedRenderingResourcesDelegate(IntPtr @this, bool value);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x060000AE RID: 174
		private delegate bool get_keepUnusedRenderingResourcesDelegate(IntPtr @this);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x060000B0 RID: 176
		private delegate void set_keepUnusedRenderingResourcesDelegate(IntPtr @this, bool value);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x060000B2 RID: 178
		private delegate bool GetKeepUnusedCameraRenderingResourcesDelegate(IntPtr @this, int cameraInstanceID);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x060000B4 RID: 180
		private delegate void SetKeepUnusedCameraRenderingResourcesDelegate(IntPtr @this, int cameraInstanceID, bool keepUnused);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x060000B6 RID: 182
		private delegate ShadowCastingMode get_shadowCastingModeDelegate(IntPtr @this);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x060000B8 RID: 184
		private delegate void set_shadowCastingModeDelegate(IntPtr @this, ShadowCastingMode value);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x060000BA RID: 186
		private delegate ReflectionProbeUsage get_reflectionProbeUsageDelegate(IntPtr @this);

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x060000BC RID: 188
		private delegate void set_reflectionProbeUsageDelegate(IntPtr @this, ReflectionProbeUsage value);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x060000BE RID: 190
		private delegate IntPtr get_materialTemplateDelegate(IntPtr @this);

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000C0 RID: 192
		private delegate void set_materialTemplateDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000C2 RID: 194
		private delegate bool get_drawHeightmapDelegate(IntPtr @this);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000C4 RID: 196
		private delegate void set_drawHeightmapDelegate(IntPtr @this, bool value);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000C6 RID: 198
		private delegate void set_allowAutoConnectDelegate(IntPtr @this, bool value);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000C8 RID: 200
		private delegate void set_groupingIDDelegate(IntPtr @this, int value);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000CA RID: 202
		private delegate bool get_drawInstancedDelegate(IntPtr @this);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000CC RID: 204
		private delegate void set_drawInstancedDelegate(IntPtr @this, bool value);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000CE RID: 206
		private delegate IntPtr get_normalmapTextureDelegate(IntPtr @this);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000D0 RID: 208
		private delegate bool get_drawTreesAndFoliageDelegate(IntPtr @this);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000D2 RID: 210
		private delegate void set_drawTreesAndFoliageDelegate(IntPtr @this, bool value);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060000D4 RID: 212
		private delegate float get_treeLODBiasMultiplierDelegate(IntPtr @this);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060000D6 RID: 214
		private delegate void set_treeLODBiasMultiplierDelegate(IntPtr @this, float value);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x060000D8 RID: 216
		private delegate bool get_collectDetailPatchesDelegate(IntPtr @this);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060000DA RID: 218
		private delegate void set_collectDetailPatchesDelegate(IntPtr @this, bool value);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x060000DC RID: 220
		private delegate TerrainRenderFlags get_editorRenderFlagsDelegate(IntPtr @this);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x060000DE RID: 222
		private delegate void set_editorRenderFlagsDelegate(IntPtr @this, TerrainRenderFlags value);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x060000E0 RID: 224
		private delegate void FlushDelegate(IntPtr @this);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x060000E2 RID: 226
		private delegate void SetSplatMaterialPropertyBlockDelegate(IntPtr @this, IntPtr properties);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x060000E4 RID: 228
		private delegate void Internal_GetSplatMaterialPropertyBlockDelegate(IntPtr @this, IntPtr dest);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x060000E6 RID: 230
		private delegate bool get_preserveTreePrototypeLayersDelegate(IntPtr @this);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x060000E8 RID: 232
		private delegate void set_preserveTreePrototypeLayersDelegate(IntPtr @this, bool value);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x060000EA RID: 234
		private delegate GraphicsFormat get_heightmapFormatDelegate();

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x060000EC RID: 236
		private delegate GraphicsFormat get_normalmapFormatDelegate();

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x060000EE RID: 238
		private delegate GraphicsFormat get_holesFormatDelegate();

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x060000F0 RID: 240
		private delegate GraphicsFormat get_compressedHolesFormatDelegate();

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x060000F2 RID: 242
		private delegate IntPtr get_activeTerrainDelegate();

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x060000F4 RID: 244
		private delegate void SetConnectivityDirtyDelegate();

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x060000F6 RID: 246
		private delegate void Internal_FillActiveTerrainListDelegate(IntPtr terrainList);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x060000F8 RID: 248
		private delegate IntPtr CreateTerrainGameObjectDelegate(IntPtr assignTerrain);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x060000FA RID: 250
		private delegate IntPtr get_leftNeighborDelegate(IntPtr @this);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x060000FC RID: 252
		private delegate IntPtr get_rightNeighborDelegate(IntPtr @this);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x060000FE RID: 254
		private delegate IntPtr get_topNeighborDelegate(IntPtr @this);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000100 RID: 256
		private delegate IntPtr get_bottomNeighborDelegate(IntPtr @this);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x06000102 RID: 258
		private delegate uint get_renderingLayerMaskDelegate(IntPtr @this);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x06000104 RID: 260
		private delegate void set_renderingLayerMaskDelegate(IntPtr @this, uint value);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x06000106 RID: 262
		private delegate void get_lightmapScaleOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000108 RID: 264
		private delegate void set_lightmapScaleOffset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x0600010A RID: 266
		private delegate void get_realtimeLightmapScaleOffset_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x0600010C RID: 268
		private delegate void set_realtimeLightmapScaleOffset_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x0600010E RID: 270
		private delegate void get_patchBoundsMultiplier_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x06000110 RID: 272
		private delegate void set_patchBoundsMultiplier_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x06000112 RID: 274
		private delegate float SampleHeight_InjectedDelegate(IntPtr @this, IntPtr worldPosition);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x06000114 RID: 276
		private delegate void AddTreeInstance_InjectedDelegate(IntPtr @this, IntPtr instance);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x06000116 RID: 278
		private delegate void GetPosition_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000118 RID: 280
		private delegate void RemoveTrees_InjectedDelegate(IntPtr @this, IntPtr position, float radius, int prototypeIndex);
	}
}
