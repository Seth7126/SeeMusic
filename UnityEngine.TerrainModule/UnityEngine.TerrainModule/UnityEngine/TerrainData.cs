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
	// Token: 0x02000058 RID: 88
	public sealed class TerrainData : Object
	{
		// Token: 0x06000133 RID: 307 RVA: 0x00003754 File Offset: 0x00001954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177908, XrefRangeEnd = 1177910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetBoundaryValue(TerrainData.BoundaryValueType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_GetBoundaryValue_Private_Static_Int32_BoundaryValueType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000037A8 File Offset: 0x000019A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177910, XrefRangeEnd = 1177919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TerrainData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TerrainData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000037F4 File Offset: 0x000019F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177919, XrefRangeEnd = 1177949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Internal_Create(TerrainData terrainData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(terrainData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_Internal_Create_Private_Static_Void_TerrainData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00003840 File Offset: 0x00001A40
		public unsafe RenderTexture heightmapTexture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1177951, RefRangeEnd = 1177952, XrefRangeStart = 1177949, XrefRangeEnd = 1177951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_heightmapTexture_Public_get_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00003898 File Offset: 0x00001A98
		public unsafe Vector3 heightmapScale
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1177954, RefRangeEnd = 1177955, XrefRangeStart = 1177952, XrefRangeEnd = 1177954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_heightmapScale_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000038E8 File Offset: 0x00001AE8
		// (set) Token: 0x06000162 RID: 354 RVA: 0x000044CF File Offset: 0x000026CF
		public unsafe Vector3 size
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177955, XrefRangeEnd = 1177957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_size_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.set_size_Injected(ref value);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00003938 File Offset: 0x00001B38
		public unsafe Bounds bounds
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1177959, RefRangeEnd = 1177960, XrefRangeStart = 1177957, XrefRangeEnd = 1177959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00003988 File Offset: 0x00001B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177960, XrefRangeEnd = 1177962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetAlphamapResolutionInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_GetAlphamapResolutionInternal_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000039D8 File Offset: 0x00001BD8
		public unsafe Il2CppReferenceArray<Terrain> users
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177962, XrefRangeEnd = 1177964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_users_Internal_get_Il2CppReferenceArray_1_Terrain_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Terrain>>(intPtr3) : null;
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00003A30 File Offset: 0x00001C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177964, XrefRangeEnd = 1177966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_heightmapScale_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_heightmapScale_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00003A88 File Offset: 0x00001C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177966, XrefRangeEnd = 1177968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_size_Injected(out Vector3 ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00003AE0 File Offset: 0x00001CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1177968, XrefRangeEnd = 1177970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void get_bounds_Injected(out Bounds ret)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainData.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00003B38 File Offset: 0x00001D38
		// Note: this type is marked as 'beforefieldinit'.
		static TerrainData()
		{
			Il2CppClassPointerStore<TerrainData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TerrainModule.dll", "UnityEngine", "TerrainData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainData>.NativeClassPtr);
			TerrainData.NativeFieldInfoPtr_k_MaximumResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MaximumResolution");
			TerrainData.NativeFieldInfoPtr_k_MinimumDetailResolutionPerPatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MinimumDetailResolutionPerPatch");
			TerrainData.NativeFieldInfoPtr_k_MaximumDetailResolutionPerPatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MaximumDetailResolutionPerPatch");
			TerrainData.NativeFieldInfoPtr_k_MaximumDetailPatchCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MaximumDetailPatchCount");
			TerrainData.NativeFieldInfoPtr_k_MaximumDetailsPerRes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MaximumDetailsPerRes");
			TerrainData.NativeFieldInfoPtr_k_MinimumAlphamapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MinimumAlphamapResolution");
			TerrainData.NativeFieldInfoPtr_k_MaximumAlphamapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MaximumAlphamapResolution");
			TerrainData.NativeFieldInfoPtr_k_MinimumBaseMapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MinimumBaseMapResolution");
			TerrainData.NativeFieldInfoPtr_k_MaximumBaseMapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, "k_MaximumBaseMapResolution");
			TerrainData.NativeMethodInfoPtr_GetBoundaryValue_Private_Static_Int32_BoundaryValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663311);
			TerrainData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663312);
			TerrainData.NativeMethodInfoPtr_Internal_Create_Private_Static_Void_TerrainData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663313);
			TerrainData.NativeMethodInfoPtr_get_heightmapTexture_Public_get_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663314);
			TerrainData.NativeMethodInfoPtr_get_heightmapScale_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663315);
			TerrainData.NativeMethodInfoPtr_get_size_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663316);
			TerrainData.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663317);
			TerrainData.NativeMethodInfoPtr_GetAlphamapResolutionInternal_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663318);
			TerrainData.NativeMethodInfoPtr_get_users_Internal_get_Il2CppReferenceArray_1_Terrain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663319);
			TerrainData.NativeMethodInfoPtr_get_heightmapScale_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663321);
			TerrainData.NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663322);
			TerrainData.NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainData>.NativeClassPtr, 100663323);
			TerrainData.get_internalHeightmapResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.get_internalHeightmapResolutionDelegate>("UnityEngine.TerrainData::get_internalHeightmapResolution");
			TerrainData.set_internalHeightmapResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.set_internalHeightmapResolutionDelegate>("UnityEngine.TerrainData::set_internalHeightmapResolution");
			TerrainData.get_enableHolesTextureCompressionDelegateField = IL2CPP.ResolveICall<TerrainData.get_enableHolesTextureCompressionDelegate>("UnityEngine.TerrainData::get_enableHolesTextureCompression");
			TerrainData.set_enableHolesTextureCompressionDelegateField = IL2CPP.ResolveICall<TerrainData.set_enableHolesTextureCompressionDelegate>("UnityEngine.TerrainData::set_enableHolesTextureCompression");
			TerrainData.IsHolesTextureCompressedDelegateField = IL2CPP.ResolveICall<TerrainData.IsHolesTextureCompressedDelegate>("UnityEngine.TerrainData::IsHolesTextureCompressed");
			TerrainData.GetHolesTextureDelegateField = IL2CPP.ResolveICall<TerrainData.GetHolesTextureDelegate>("UnityEngine.TerrainData::GetHolesTexture");
			TerrainData.GetCompressedHolesTextureDelegateField = IL2CPP.ResolveICall<TerrainData.GetCompressedHolesTextureDelegate>("UnityEngine.TerrainData::GetCompressedHolesTexture");
			TerrainData.GetHeightDelegateField = IL2CPP.ResolveICall<TerrainData.GetHeightDelegate>("UnityEngine.TerrainData::GetHeight");
			TerrainData.GetInterpolatedHeightDelegateField = IL2CPP.ResolveICall<TerrainData.GetInterpolatedHeightDelegate>("UnityEngine.TerrainData::GetInterpolatedHeight");
			TerrainData.GetPatchMinMaxHeightsDelegateField = IL2CPP.ResolveICall<TerrainData.GetPatchMinMaxHeightsDelegate>("UnityEngine.TerrainData::GetPatchMinMaxHeights");
			TerrainData.OverrideMinMaxPatchHeightsDelegateField = IL2CPP.ResolveICall<TerrainData.OverrideMinMaxPatchHeightsDelegate>("UnityEngine.TerrainData::OverrideMinMaxPatchHeights");
			TerrainData.GetMaximumHeightErrorDelegateField = IL2CPP.ResolveICall<TerrainData.GetMaximumHeightErrorDelegate>("UnityEngine.TerrainData::GetMaximumHeightError");
			TerrainData.OverrideMaximumHeightErrorDelegateField = IL2CPP.ResolveICall<TerrainData.OverrideMaximumHeightErrorDelegate>("UnityEngine.TerrainData::OverrideMaximumHeightError");
			TerrainData.Internal_IsHoleDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_IsHoleDelegate>("UnityEngine.TerrainData::Internal_IsHole");
			TerrainData.GetSteepnessDelegateField = IL2CPP.ResolveICall<TerrainData.GetSteepnessDelegate>("UnityEngine.TerrainData::GetSteepness");
			TerrainData.GetAdjustedSizeDelegateField = IL2CPP.ResolveICall<TerrainData.GetAdjustedSizeDelegate>("UnityEngine.TerrainData::GetAdjustedSize");
			TerrainData.get_wavingGrassStrengthDelegateField = IL2CPP.ResolveICall<TerrainData.get_wavingGrassStrengthDelegate>("UnityEngine.TerrainData::get_wavingGrassStrength");
			TerrainData.set_wavingGrassStrengthDelegateField = IL2CPP.ResolveICall<TerrainData.set_wavingGrassStrengthDelegate>("UnityEngine.TerrainData::set_wavingGrassStrength");
			TerrainData.get_wavingGrassAmountDelegateField = IL2CPP.ResolveICall<TerrainData.get_wavingGrassAmountDelegate>("UnityEngine.TerrainData::get_wavingGrassAmount");
			TerrainData.set_wavingGrassAmountDelegateField = IL2CPP.ResolveICall<TerrainData.set_wavingGrassAmountDelegate>("UnityEngine.TerrainData::set_wavingGrassAmount");
			TerrainData.get_wavingGrassSpeedDelegateField = IL2CPP.ResolveICall<TerrainData.get_wavingGrassSpeedDelegate>("UnityEngine.TerrainData::get_wavingGrassSpeed");
			TerrainData.set_wavingGrassSpeedDelegateField = IL2CPP.ResolveICall<TerrainData.set_wavingGrassSpeedDelegate>("UnityEngine.TerrainData::set_wavingGrassSpeed");
			TerrainData.get_detailWidthDelegateField = IL2CPP.ResolveICall<TerrainData.get_detailWidthDelegate>("UnityEngine.TerrainData::get_detailWidth");
			TerrainData.get_detailHeightDelegateField = IL2CPP.ResolveICall<TerrainData.get_detailHeightDelegate>("UnityEngine.TerrainData::get_detailHeight");
			TerrainData.Internal_SetDetailResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_SetDetailResolutionDelegate>("UnityEngine.TerrainData::Internal_SetDetailResolution");
			TerrainData.get_detailPatchCountDelegateField = IL2CPP.ResolveICall<TerrainData.get_detailPatchCountDelegate>("UnityEngine.TerrainData::get_detailPatchCount");
			TerrainData.get_detailResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.get_detailResolutionDelegate>("UnityEngine.TerrainData::get_detailResolution");
			TerrainData.get_detailResolutionPerPatchDelegateField = IL2CPP.ResolveICall<TerrainData.get_detailResolutionPerPatchDelegate>("UnityEngine.TerrainData::get_detailResolutionPerPatch");
			TerrainData.ResetDirtyDetailsDelegateField = IL2CPP.ResolveICall<TerrainData.ResetDirtyDetailsDelegate>("UnityEngine.TerrainData::ResetDirtyDetails");
			TerrainData.RefreshPrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.RefreshPrototypesDelegate>("UnityEngine.TerrainData::RefreshPrototypes");
			TerrainData.get_detailPrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.get_detailPrototypesDelegate>("UnityEngine.TerrainData::get_detailPrototypes");
			TerrainData.set_detailPrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.set_detailPrototypesDelegate>("UnityEngine.TerrainData::set_detailPrototypes");
			TerrainData.GetSupportedLayersDelegateField = IL2CPP.ResolveICall<TerrainData.GetSupportedLayersDelegate>("UnityEngine.TerrainData::GetSupportedLayers");
			TerrainData.ComputeDetailInstanceTransformsDelegateField = IL2CPP.ResolveICall<TerrainData.ComputeDetailInstanceTransformsDelegate>("UnityEngine.TerrainData::ComputeDetailInstanceTransforms");
			TerrainData.Internal_GetTreeInstancesDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_GetTreeInstancesDelegate>("UnityEngine.TerrainData::Internal_GetTreeInstances");
			TerrainData.SetTreeInstancesDelegateField = IL2CPP.ResolveICall<TerrainData.SetTreeInstancesDelegate>("UnityEngine.TerrainData::SetTreeInstances");
			TerrainData.get_treeInstanceCountDelegateField = IL2CPP.ResolveICall<TerrainData.get_treeInstanceCountDelegate>("UnityEngine.TerrainData::get_treeInstanceCount");
			TerrainData.get_treePrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.get_treePrototypesDelegate>("UnityEngine.TerrainData::get_treePrototypes");
			TerrainData.set_treePrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.set_treePrototypesDelegate>("UnityEngine.TerrainData::set_treePrototypes");
			TerrainData.RemoveTreePrototypeDelegateField = IL2CPP.ResolveICall<TerrainData.RemoveTreePrototypeDelegate>("UnityEngine.TerrainData::RemoveTreePrototype");
			TerrainData.RemoveDetailPrototypeDelegateField = IL2CPP.ResolveICall<TerrainData.RemoveDetailPrototypeDelegate>("UnityEngine.TerrainData::RemoveDetailPrototype");
			TerrainData.NeedUpgradeScaledTreePrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.NeedUpgradeScaledTreePrototypesDelegate>("UnityEngine.TerrainData::NeedUpgradeScaledTreePrototypes");
			TerrainData.UpgradeScaledTreePrototypeDelegateField = IL2CPP.ResolveICall<TerrainData.UpgradeScaledTreePrototypeDelegate>("UnityEngine.TerrainData::UpgradeScaledTreePrototype");
			TerrainData.get_alphamapLayersDelegateField = IL2CPP.ResolveICall<TerrainData.get_alphamapLayersDelegate>("UnityEngine.TerrainData::get_alphamapLayers");
			TerrainData.get_Internal_alphamapResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.get_Internal_alphamapResolutionDelegate>("UnityEngine.TerrainData::get_Internal_alphamapResolution");
			TerrainData.set_Internal_alphamapResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.set_Internal_alphamapResolutionDelegate>("UnityEngine.TerrainData::set_Internal_alphamapResolution");
			TerrainData.get_Internal_baseMapResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.get_Internal_baseMapResolutionDelegate>("UnityEngine.TerrainData::get_Internal_baseMapResolution");
			TerrainData.set_Internal_baseMapResolutionDelegateField = IL2CPP.ResolveICall<TerrainData.set_Internal_baseMapResolutionDelegate>("UnityEngine.TerrainData::set_Internal_baseMapResolution");
			TerrainData.SetBaseMapDirtyDelegateField = IL2CPP.ResolveICall<TerrainData.SetBaseMapDirtyDelegate>("UnityEngine.TerrainData::SetBaseMapDirty");
			TerrainData.GetAlphamapTextureDelegateField = IL2CPP.ResolveICall<TerrainData.GetAlphamapTextureDelegate>("UnityEngine.TerrainData::GetAlphamapTexture");
			TerrainData.get_alphamapTextureCountDelegateField = IL2CPP.ResolveICall<TerrainData.get_alphamapTextureCountDelegate>("UnityEngine.TerrainData::get_alphamapTextureCount");
			TerrainData.get_splatPrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.get_splatPrototypesDelegate>("UnityEngine.TerrainData::get_splatPrototypes");
			TerrainData.set_splatPrototypesDelegateField = IL2CPP.ResolveICall<TerrainData.set_splatPrototypesDelegate>("UnityEngine.TerrainData::set_splatPrototypes");
			TerrainData.get_terrainLayersDelegateField = IL2CPP.ResolveICall<TerrainData.get_terrainLayersDelegate>("UnityEngine.TerrainData::get_terrainLayers");
			TerrainData.set_terrainLayersDelegateField = IL2CPP.ResolveICall<TerrainData.set_terrainLayersDelegate>("UnityEngine.TerrainData::set_terrainLayers");
			TerrainData.AddTreeDelegateField = IL2CPP.ResolveICall<TerrainData.AddTreeDelegate>("UnityEngine.TerrainData::AddTree");
			TerrainData.Internal_DirtyHeightmapRegionDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_DirtyHeightmapRegionDelegate>("UnityEngine.TerrainData::Internal_DirtyHeightmapRegion");
			TerrainData.SyncHeightmapDelegateField = IL2CPP.ResolveICall<TerrainData.SyncHeightmapDelegate>("UnityEngine.TerrainData::SyncHeightmap");
			TerrainData.Internal_DirtyHolesRegionDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_DirtyHolesRegionDelegate>("UnityEngine.TerrainData::Internal_DirtyHolesRegion");
			TerrainData.Internal_SyncHolesDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_SyncHolesDelegate>("UnityEngine.TerrainData::Internal_SyncHoles");
			TerrainData.Internal_MarkAlphamapDirtyRegionDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_MarkAlphamapDirtyRegionDelegate>("UnityEngine.TerrainData::Internal_MarkAlphamapDirtyRegion");
			TerrainData.Internal_ClearAlphamapDirtyRegionDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_ClearAlphamapDirtyRegionDelegate>("UnityEngine.TerrainData::Internal_ClearAlphamapDirtyRegion");
			TerrainData.Internal_SyncAlphamapsDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_SyncAlphamapsDelegate>("UnityEngine.TerrainData::Internal_SyncAlphamaps");
			TerrainData.get_atlasFormatDelegateField = IL2CPP.ResolveICall<TerrainData.get_atlasFormatDelegate>("UnityEngine.TerrainData::get_atlasFormat");
			TerrainData.set_size_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.set_size_InjectedDelegate>("UnityEngine.TerrainData::set_size_Injected");
			TerrainData.GetInterpolatedNormal_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.GetInterpolatedNormal_InjectedDelegate>("UnityEngine.TerrainData::GetInterpolatedNormal_Injected");
			TerrainData.get_wavingGrassTint_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.get_wavingGrassTint_InjectedDelegate>("UnityEngine.TerrainData::get_wavingGrassTint_Injected");
			TerrainData.set_wavingGrassTint_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.set_wavingGrassTint_InjectedDelegate>("UnityEngine.TerrainData::set_wavingGrassTint_Injected");
			TerrainData.Internal_GetTreeInstance_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_GetTreeInstance_InjectedDelegate>("UnityEngine.TerrainData::Internal_GetTreeInstance_Injected");
			TerrainData.SetTreeInstance_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.SetTreeInstance_InjectedDelegate>("UnityEngine.TerrainData::SetTreeInstance_Injected");
			TerrainData.RemoveTrees_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.RemoveTrees_InjectedDelegate>("UnityEngine.TerrainData::RemoveTrees_Injected");
			TerrainData.Internal_CopyActiveRenderTextureToHeightmap_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_CopyActiveRenderTextureToHeightmap_InjectedDelegate>("UnityEngine.TerrainData::Internal_CopyActiveRenderTextureToHeightmap_Injected");
			TerrainData.Internal_CopyActiveRenderTextureToHoles_InjectedDelegateField = IL2CPP.ResolveICall<TerrainData.Internal_CopyActiveRenderTextureToHoles_InjectedDelegate>("UnityEngine.TerrainData::Internal_CopyActiveRenderTextureToHoles_Injected");
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00004153 File Offset: 0x00002353
		public TerrainData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000415C File Offset: 0x0000235C
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000417A File Offset: 0x0000237A
		public unsafe static int k_MaximumResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MaximumResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MaximumResolution, (void*)(&value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000418C File Offset: 0x0000238C
		// (set) Token: 0x06000144 RID: 324 RVA: 0x000041AA File Offset: 0x000023AA
		public unsafe static int k_MinimumDetailResolutionPerPatch
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MinimumDetailResolutionPerPatch, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MinimumDetailResolutionPerPatch, (void*)(&value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000041BC File Offset: 0x000023BC
		// (set) Token: 0x06000146 RID: 326 RVA: 0x000041DA File Offset: 0x000023DA
		public unsafe static int k_MaximumDetailResolutionPerPatch
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MaximumDetailResolutionPerPatch, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MaximumDetailResolutionPerPatch, (void*)(&value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000041EC File Offset: 0x000023EC
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000420A File Offset: 0x0000240A
		public unsafe static int k_MaximumDetailPatchCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MaximumDetailPatchCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MaximumDetailPatchCount, (void*)(&value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000421C File Offset: 0x0000241C
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000423A File Offset: 0x0000243A
		public unsafe static int k_MaximumDetailsPerRes
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MaximumDetailsPerRes, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MaximumDetailsPerRes, (void*)(&value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000424C File Offset: 0x0000244C
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000426A File Offset: 0x0000246A
		public unsafe static int k_MinimumAlphamapResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MinimumAlphamapResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MinimumAlphamapResolution, (void*)(&value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000427C File Offset: 0x0000247C
		// (set) Token: 0x0600014E RID: 334 RVA: 0x0000429A File Offset: 0x0000249A
		public unsafe static int k_MaximumAlphamapResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MaximumAlphamapResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MaximumAlphamapResolution, (void*)(&value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000042AC File Offset: 0x000024AC
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000042CA File Offset: 0x000024CA
		public unsafe static int k_MinimumBaseMapResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MinimumBaseMapResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MinimumBaseMapResolution, (void*)(&value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000042DC File Offset: 0x000024DC
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000042FA File Offset: 0x000024FA
		public unsafe static int k_MaximumBaseMapResolution
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TerrainData.NativeFieldInfoPtr_k_MaximumBaseMapResolution, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TerrainData.NativeFieldInfoPtr_k_MaximumBaseMapResolution, (void*)(&value));
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000430A File Offset: 0x0000250A
		public void UpdateDirtyRegion(int x, int y, int width, int height, bool syncHeightmapTextureImmediately)
		{
			this.DirtyHeightmapRegion(new RectInt(x, y, width, height), syncHeightmapTextureImmediately ? TerrainHeightmapSyncControl.HeightOnly : TerrainHeightmapSyncControl.None);
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00004326 File Offset: 0x00002526
		public int heightmapWidth
		{
			get
			{
				return this.heightmapResolution;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00004326 File Offset: 0x00002526
		public int heightmapHeight
		{
			get
			{
				return this.heightmapResolution;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00004330 File Offset: 0x00002530
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00004348 File Offset: 0x00002548
		public int heightmapResolution
		{
			get
			{
				return this.internalHeightmapResolution;
			}
			set
			{
				int num = value;
				bool flag = value < 0 || value > TerrainData.k_MaximumResolution;
				if (flag)
				{
					Debug.LogWarning("heightmapResolution is clamped to the range of [0, " + TerrainData.k_MaximumResolution.ToString() + "].");
					num = Math.Min(TerrainData.k_MaximumResolution, Math.Max(value, 0));
				}
				this.internalHeightmapResolution = num;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000158 RID: 344 RVA: 0x000043A9 File Offset: 0x000025A9
		// (set) Token: 0x06000159 RID: 345 RVA: 0x000043BB File Offset: 0x000025BB
		public int internalHeightmapResolution
		{
			get
			{
				return TerrainData.get_internalHeightmapResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_internalHeightmapResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000043D4 File Offset: 0x000025D4
		public Texture holesTexture
		{
			get
			{
				bool flag = this.IsHolesTextureCompressed();
				Texture texture;
				if (flag)
				{
					texture = this.GetCompressedHolesTexture();
				}
				else
				{
					texture = this.GetHolesTexture();
				}
				return texture;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00004401 File Offset: 0x00002601
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00004413 File Offset: 0x00002613
		public bool enableHolesTextureCompression
		{
			get
			{
				return TerrainData.get_enableHolesTextureCompressionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_enableHolesTextureCompressionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000442C File Offset: 0x0000262C
		public RenderTexture holesRenderTexture
		{
			get
			{
				return this.GetHolesTexture();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00004444 File Offset: 0x00002644
		public bool IsHolesTextureCompressed()
		{
			return TerrainData.IsHolesTextureCompressedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00004458 File Offset: 0x00002658
		public RenderTexture GetHolesTexture()
		{
			IntPtr intPtr = TerrainData.GetHolesTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00004490 File Offset: 0x00002690
		public Texture2D GetCompressedHolesTexture()
		{
			IntPtr intPtr = TerrainData.GetCompressedHolesTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000161 RID: 353 RVA: 0x000044C5 File Offset: 0x000026C5
		public int holesResolution
		{
			get
			{
				return this.heightmapResolution - 1;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000044DC File Offset: 0x000026DC
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000294B File Offset: 0x00000B4B
		public float thickness
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000044F3 File Offset: 0x000026F3
		public float GetHeight(int x, int y)
		{
			return TerrainData.GetHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000450D File Offset: 0x0000270D
		public float GetInterpolatedHeight(float x, float y)
		{
			return TerrainData.GetInterpolatedHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00004528 File Offset: 0x00002728
		public Il2CppStructArray<PatchExtents> GetPatchMinMaxHeights()
		{
			IntPtr intPtr = TerrainData.GetPatchMinMaxHeightsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<PatchExtents>>(intPtr2) : null;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000455D File Offset: 0x0000275D
		public void OverrideMinMaxPatchHeights(Il2CppStructArray<PatchExtents> minMaxHeights)
		{
			TerrainData.OverrideMinMaxPatchHeightsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(minMaxHeights));
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00004578 File Offset: 0x00002778
		public Il2CppStructArray<float> GetMaximumHeightError()
		{
			IntPtr intPtr = TerrainData.GetMaximumHeightErrorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000045AD File Offset: 0x000027AD
		public void OverrideMaximumHeightError(Il2CppStructArray<float> maxError)
		{
			TerrainData.OverrideMaximumHeightErrorDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(maxError));
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000045C8 File Offset: 0x000027C8
		public bool IsHole(int x, int y)
		{
			bool flag = x < 0 || x >= this.holesResolution || y < 0 || y >= this.holesResolution;
			if (flag)
			{
				throw new ArgumentException("Trying to access out-of-bounds terrain holes information.");
			}
			return this.Internal_IsHole(x, y);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00004612 File Offset: 0x00002812
		public bool Internal_IsHole(int x, int y)
		{
			return TerrainData.Internal_IsHoleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000462C File Offset: 0x0000282C
		public float GetSteepness(float x, float y)
		{
			return TerrainData.GetSteepnessDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y);
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00004648 File Offset: 0x00002848
		public Vector3 GetInterpolatedNormal(float x, float y)
		{
			Vector3 vector;
			this.GetInterpolatedNormal_Injected(x, y, out vector);
			return vector;
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00004660 File Offset: 0x00002860
		public int GetAdjustedSize(int size)
		{
			return TerrainData.GetAdjustedSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), size);
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00004676 File Offset: 0x00002876
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00004688 File Offset: 0x00002888
		public float wavingGrassStrength
		{
			get
			{
				return TerrainData.get_wavingGrassStrengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_wavingGrassStrengthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000469E File Offset: 0x0000289E
		// (set) Token: 0x06000173 RID: 371 RVA: 0x000046B0 File Offset: 0x000028B0
		public float wavingGrassAmount
		{
			get
			{
				return TerrainData.get_wavingGrassAmountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_wavingGrassAmountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000046C6 File Offset: 0x000028C6
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000046D8 File Offset: 0x000028D8
		public float wavingGrassSpeed
		{
			get
			{
				return TerrainData.get_wavingGrassSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_wavingGrassSpeedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000046F0 File Offset: 0x000028F0
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00004706 File Offset: 0x00002906
		public Color wavingGrassTint
		{
			get
			{
				Color color;
				this.get_wavingGrassTint_Injected(out color);
				return color;
			}
			set
			{
				this.set_wavingGrassTint_Injected(ref value);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00004710 File Offset: 0x00002910
		public int detailWidth
		{
			get
			{
				return TerrainData.get_detailWidthDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00004722 File Offset: 0x00002922
		public int detailHeight
		{
			get
			{
				return TerrainData.get_detailHeightDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00004734 File Offset: 0x00002934
		public static int maxDetailsPerRes
		{
			get
			{
				return TerrainData.k_MaximumDetailsPerRes;
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000474C File Offset: 0x0000294C
		public void SetDetailResolution(int detailResolution, int resolutionPerPatch)
		{
			bool flag = detailResolution < 0;
			if (flag)
			{
				Debug.LogWarning("detailResolution must not be negative.");
				detailResolution = 0;
			}
			bool flag2 = resolutionPerPatch < TerrainData.k_MinimumDetailResolutionPerPatch || resolutionPerPatch > TerrainData.k_MaximumDetailResolutionPerPatch;
			if (flag2)
			{
				Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(5L);
				il2CppReferenceArray[0] = "resolutionPerPatch is clamped to the range of [";
				il2CppReferenceArray[1] = TerrainData.k_MinimumDetailResolutionPerPatch.ToString();
				il2CppReferenceArray[2] = ", ";
				il2CppReferenceArray[3] = TerrainData.k_MaximumDetailResolutionPerPatch.ToString();
				il2CppReferenceArray[4] = "].";
				Debug.LogWarning(string.Concat(il2CppReferenceArray));
				resolutionPerPatch = Math.Min(TerrainData.k_MaximumDetailResolutionPerPatch, Math.Max(resolutionPerPatch, TerrainData.k_MinimumDetailResolutionPerPatch));
			}
			int num = detailResolution / resolutionPerPatch;
			bool flag3 = num > TerrainData.k_MaximumDetailPatchCount;
			if (flag3)
			{
				Debug.LogWarning("Patch count (detailResolution / resolutionPerPatch) is clamped to the range of [0, " + TerrainData.k_MaximumDetailPatchCount.ToString() + "].");
				num = Math.Min(TerrainData.k_MaximumDetailPatchCount, Math.Max(num, 0));
			}
			this.Internal_SetDetailResolution(num, resolutionPerPatch);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000483D File Offset: 0x00002A3D
		public void Internal_SetDetailResolution(int patchCount, int resolutionPerPatch)
		{
			TerrainData.Internal_SetDetailResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), patchCount, resolutionPerPatch);
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00004857 File Offset: 0x00002A57
		public int detailPatchCount
		{
			get
			{
				return TerrainData.get_detailPatchCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00004869 File Offset: 0x00002A69
		public int detailResolution
		{
			get
			{
				return TerrainData.get_detailResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000487B File Offset: 0x00002A7B
		public int detailResolutionPerPatch
		{
			get
			{
				return TerrainData.get_detailResolutionPerPatchDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000488D File Offset: 0x00002A8D
		public void ResetDirtyDetails()
		{
			TerrainData.ResetDirtyDetailsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0000489F File Offset: 0x00002A9F
		public void RefreshPrototypes()
		{
			TerrainData.RefreshPrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000048B4 File Offset: 0x00002AB4
		// (set) Token: 0x06000183 RID: 387 RVA: 0x000048E9 File Offset: 0x00002AE9
		public Il2CppReferenceArray<DetailPrototype> detailPrototypes
		{
			get
			{
				IntPtr intPtr = TerrainData.get_detailPrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DetailPrototype>>(intPtr2) : null;
			}
			set
			{
				TerrainData.set_detailPrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00004904 File Offset: 0x00002B04
		public Il2CppStructArray<int> GetSupportedLayers(int xBase, int yBase, int totalWidth, int totalHeight)
		{
			IntPtr intPtr = TerrainData.GetSupportedLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), xBase, yBase, totalWidth, totalHeight);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000494C File Offset: 0x00002B4C
		public Il2CppStructArray<DetailInstanceTransform> ComputeDetailInstanceTransforms(int patchX, int patchY, int layer, float density, out Bounds bounds)
		{
			IntPtr intPtr = TerrainData.ComputeDetailInstanceTransformsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), patchX, patchY, layer, density, out bounds);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<DetailInstanceTransform>>(intPtr2) : null;
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00004998 File Offset: 0x00002B98
		// (set) Token: 0x06000187 RID: 391 RVA: 0x000049B0 File Offset: 0x00002BB0
		public Il2CppStructArray<TreeInstance> treeInstances
		{
			get
			{
				return this.Internal_GetTreeInstances();
			}
			set
			{
				this.SetTreeInstances(value, false);
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000049BC File Offset: 0x00002BBC
		public Il2CppStructArray<TreeInstance> Internal_GetTreeInstances()
		{
			IntPtr intPtr = TerrainData.Internal_GetTreeInstancesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TreeInstance>>(intPtr2) : null;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000049F1 File Offset: 0x00002BF1
		public void SetTreeInstances(Il2CppStructArray<TreeInstance> instances, bool snapToHeightmap)
		{
			TerrainData.SetTreeInstancesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(instances), snapToHeightmap);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00004A10 File Offset: 0x00002C10
		public TreeInstance GetTreeInstance(int index)
		{
			bool flag = index < 0 || index >= this.treeInstanceCount;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.Internal_GetTreeInstance(index);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00004A4C File Offset: 0x00002C4C
		public TreeInstance Internal_GetTreeInstance(int index)
		{
			TreeInstance treeInstance;
			this.Internal_GetTreeInstance_Injected(index, out treeInstance);
			return treeInstance;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00004A63 File Offset: 0x00002C63
		public void SetTreeInstance(int index, TreeInstance instance)
		{
			this.SetTreeInstance_Injected(index, ref instance);
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00004A6E File Offset: 0x00002C6E
		public int treeInstanceCount
		{
			get
			{
				return TerrainData.get_treeInstanceCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00004A80 File Offset: 0x00002C80
		// (set) Token: 0x0600018F RID: 399 RVA: 0x00004AB5 File Offset: 0x00002CB5
		public Il2CppReferenceArray<TreePrototype> treePrototypes
		{
			get
			{
				IntPtr intPtr = TerrainData.get_treePrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TreePrototype>>(intPtr2) : null;
			}
			set
			{
				TerrainData.set_treePrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00004AD0 File Offset: 0x00002CD0
		public void RemoveTreePrototype(int index)
		{
			TerrainData.RemoveTreePrototypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00004AE6 File Offset: 0x00002CE6
		public void RemoveDetailPrototype(int index)
		{
			TerrainData.RemoveDetailPrototypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00004AFC File Offset: 0x00002CFC
		public bool NeedUpgradeScaledTreePrototypes()
		{
			return TerrainData.NeedUpgradeScaledTreePrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00004B0E File Offset: 0x00002D0E
		public void UpgradeScaledTreePrototype()
		{
			TerrainData.UpgradeScaledTreePrototypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00004B20 File Offset: 0x00002D20
		public int alphamapLayers
		{
			get
			{
				return TerrainData.get_alphamapLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00004B34 File Offset: 0x00002D34
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00004B4C File Offset: 0x00002D4C
		public int alphamapResolution
		{
			get
			{
				return this.Internal_alphamapResolution;
			}
			set
			{
				int num = value;
				bool flag = value < TerrainData.k_MinimumAlphamapResolution || value > TerrainData.k_MaximumAlphamapResolution;
				if (flag)
				{
					Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(5L);
					il2CppReferenceArray[0] = "alphamapResolution is clamped to the range of [";
					il2CppReferenceArray[1] = TerrainData.k_MinimumAlphamapResolution.ToString();
					il2CppReferenceArray[2] = ", ";
					il2CppReferenceArray[3] = TerrainData.k_MaximumAlphamapResolution.ToString();
					il2CppReferenceArray[4] = "].";
					Debug.LogWarning(string.Concat(il2CppReferenceArray));
					num = Math.Min(TerrainData.k_MaximumAlphamapResolution, Math.Max(value, TerrainData.k_MinimumAlphamapResolution));
				}
				this.Internal_alphamapResolution = num;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00004BDD File Offset: 0x00002DDD
		// (set) Token: 0x06000198 RID: 408 RVA: 0x00004BEF File Offset: 0x00002DEF
		public int Internal_alphamapResolution
		{
			get
			{
				return TerrainData.get_Internal_alphamapResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_Internal_alphamapResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00004C08 File Offset: 0x00002E08
		public int alphamapWidth
		{
			get
			{
				return this.alphamapResolution;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00004C20 File Offset: 0x00002E20
		public int alphamapHeight
		{
			get
			{
				return this.alphamapResolution;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00004C38 File Offset: 0x00002E38
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00004C50 File Offset: 0x00002E50
		public int baseMapResolution
		{
			get
			{
				return this.Internal_baseMapResolution;
			}
			set
			{
				int num = value;
				bool flag = value < TerrainData.k_MinimumBaseMapResolution || value > TerrainData.k_MaximumBaseMapResolution;
				if (flag)
				{
					Il2CppReferenceArray<string> il2CppReferenceArray = new Il2CppReferenceArray<string>(5L);
					il2CppReferenceArray[0] = "baseMapResolution is clamped to the range of [";
					il2CppReferenceArray[1] = TerrainData.k_MinimumBaseMapResolution.ToString();
					il2CppReferenceArray[2] = ", ";
					il2CppReferenceArray[3] = TerrainData.k_MaximumBaseMapResolution.ToString();
					il2CppReferenceArray[4] = "].";
					Debug.LogWarning(string.Concat(il2CppReferenceArray));
					num = Math.Min(TerrainData.k_MaximumBaseMapResolution, Math.Max(value, TerrainData.k_MinimumBaseMapResolution));
				}
				this.Internal_baseMapResolution = num;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00004CE1 File Offset: 0x00002EE1
		// (set) Token: 0x0600019E RID: 414 RVA: 0x00004CF3 File Offset: 0x00002EF3
		public int Internal_baseMapResolution
		{
			get
			{
				return TerrainData.get_Internal_baseMapResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				TerrainData.set_Internal_baseMapResolutionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00004D09 File Offset: 0x00002F09
		public void SetBaseMapDirty()
		{
			TerrainData.SetBaseMapDirtyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00004D1C File Offset: 0x00002F1C
		public Texture2D GetAlphamapTexture(int index)
		{
			IntPtr intPtr = TerrainData.GetAlphamapTextureDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00004D55 File Offset: 0x00002F55
		public int alphamapTextureCount
		{
			get
			{
				return TerrainData.get_alphamapTextureCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00004D68 File Offset: 0x00002F68
		public Il2CppReferenceArray<Texture2D> alphamapTextures
		{
			get
			{
				Il2CppReferenceArray<Texture2D> il2CppReferenceArray = new Il2CppReferenceArray<Texture2D>((long)this.alphamapTextureCount);
				for (int i = 0; i < il2CppReferenceArray.Length; i++)
				{
					il2CppReferenceArray[i] = this.GetAlphamapTexture(i);
				}
				return il2CppReferenceArray;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00004DA4 File Offset: 0x00002FA4
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00004DD9 File Offset: 0x00002FD9
		public Il2CppReferenceArray<SplatPrototype> splatPrototypes
		{
			get
			{
				IntPtr intPtr = TerrainData.get_splatPrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SplatPrototype>>(intPtr2) : null;
			}
			set
			{
				TerrainData.set_splatPrototypesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00004DF4 File Offset: 0x00002FF4
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00004E29 File Offset: 0x00003029
		public Il2CppReferenceArray<TerrainLayer> terrainLayers
		{
			get
			{
				IntPtr intPtr = TerrainData.get_terrainLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TerrainLayer>>(intPtr2) : null;
			}
			set
			{
				TerrainData.set_terrainLayersDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00004E44 File Offset: 0x00003044
		public void AddTree(ref TreeInstance tree)
		{
			TerrainData.AddTreeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref tree);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00004E5A File Offset: 0x0000305A
		public int RemoveTrees(Vector2 position, float radius, int prototypeIndex)
		{
			return this.RemoveTrees_Injected(ref position, radius, prototypeIndex);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00004E66 File Offset: 0x00003066
		public void Internal_CopyActiveRenderTextureToHeightmap(RectInt rect, int destX, int destY, TerrainHeightmapSyncControl syncControl)
		{
			this.Internal_CopyActiveRenderTextureToHeightmap_Injected(ref rect, destX, destY, syncControl);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00004E74 File Offset: 0x00003074
		public void Internal_DirtyHeightmapRegion(int x, int y, int width, int height, TerrainHeightmapSyncControl syncControl)
		{
			TerrainData.Internal_DirtyHeightmapRegionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y, width, height, syncControl);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00004E9A File Offset: 0x0000309A
		public void SyncHeightmap()
		{
			TerrainData.SyncHeightmapDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00004EAC File Offset: 0x000030AC
		public void Internal_CopyActiveRenderTextureToHoles(RectInt rect, int destX, int destY, bool allowDelayedCPUSync)
		{
			this.Internal_CopyActiveRenderTextureToHoles_Injected(ref rect, destX, destY, allowDelayedCPUSync);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00004EBA File Offset: 0x000030BA
		public void Internal_DirtyHolesRegion(int x, int y, int width, int height, bool allowDelayedCPUSync)
		{
			TerrainData.Internal_DirtyHolesRegionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y, width, height, allowDelayedCPUSync);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00004EE0 File Offset: 0x000030E0
		public void Internal_SyncHoles()
		{
			TerrainData.Internal_SyncHolesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00004EF2 File Offset: 0x000030F2
		public void Internal_MarkAlphamapDirtyRegion(int alphamapIndex, int x, int y, int width, int height)
		{
			TerrainData.Internal_MarkAlphamapDirtyRegionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), alphamapIndex, x, y, width, height);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00004F18 File Offset: 0x00003118
		public void Internal_ClearAlphamapDirtyRegion(int alphamapIndex)
		{
			TerrainData.Internal_ClearAlphamapDirtyRegionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), alphamapIndex);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00004F2E File Offset: 0x0000312E
		public void Internal_SyncAlphamaps()
		{
			TerrainData.Internal_SyncAlphamapsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00004F40 File Offset: 0x00003140
		public TextureFormat atlasFormat
		{
			get
			{
				return TerrainData.get_atlasFormatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001B3 RID: 435 RVA: 0x00004F54 File Offset: 0x00003154
		public static bool SupportsCopyTextureBetweenRTAndTexture
		{
			get
			{
				return (SystemInfo.copyTextureSupport & (CopyTextureSupport.TextureToRT | CopyTextureSupport.RTToTexture)) == (CopyTextureSupport.TextureToRT | CopyTextureSupport.RTToTexture);
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00004F74 File Offset: 0x00003174
		public void CopyActiveRenderTextureToHeightmap(RectInt sourceRect, Vector2Int dest, TerrainHeightmapSyncControl syncControl)
		{
			RenderTexture active = RenderTexture.active;
			bool flag = active == null;
			if (flag)
			{
				throw new InvalidOperationException("Active RenderTexture is null.");
			}
			bool flag2 = sourceRect.x < 0 || sourceRect.y < 0 || sourceRect.xMax > active.width || sourceRect.yMax > active.height;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("sourceRect");
			}
			bool flag3 = dest.x < 0 || dest.x + sourceRect.width > this.heightmapResolution;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("dest.x");
			}
			bool flag4 = dest.y < 0 || dest.y + sourceRect.height > this.heightmapResolution;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("dest.y");
			}
			this.Internal_CopyActiveRenderTextureToHeightmap(sourceRect, dest.x, dest.y, syncControl);
			TerrainCallbacks.InvokeHeightmapChangedCallback(this, new RectInt(dest.x, dest.y, sourceRect.width, sourceRect.height), syncControl == TerrainHeightmapSyncControl.HeightAndLod);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00005090 File Offset: 0x00003290
		public void DirtyHeightmapRegion(RectInt region, TerrainHeightmapSyncControl syncControl)
		{
			int heightmapResolution = this.heightmapResolution;
			bool flag = region.x < 0 || region.x >= heightmapResolution;
			if (flag)
			{
				throw new ArgumentOutOfRangeException("region.x");
			}
			bool flag2 = region.width <= 0 || region.xMax > heightmapResolution;
			if (flag2)
			{
				throw new ArgumentOutOfRangeException("region.width");
			}
			bool flag3 = region.y < 0 || region.y >= heightmapResolution;
			if (flag3)
			{
				throw new ArgumentOutOfRangeException("region.y");
			}
			bool flag4 = region.height <= 0 || region.yMax > heightmapResolution;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("region.height");
			}
			this.Internal_DirtyHeightmapRegion(region.x, region.y, region.width, region.height, syncControl);
			TerrainCallbacks.InvokeHeightmapChangedCallback(this, region, syncControl == TerrainHeightmapSyncControl.HeightAndLod);
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00005175 File Offset: 0x00003375
		public static string AlphamapTextureName
		{
			get
			{
				return "alphamap";
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x0000517C File Offset: 0x0000337C
		public static string HolesTextureName
		{
			get
			{
				return "holes";
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00005184 File Offset: 0x00003384
		public void CopyActiveRenderTextureToTexture(string textureName, int textureIndex, RectInt sourceRect, Vector2Int dest, bool allowDelayedCPUSync)
		{
			bool flag = string.IsNullOrEmpty(textureName);
			if (flag)
			{
				throw new ArgumentNullException("textureName");
			}
			RenderTexture active = RenderTexture.active;
			bool flag2 = active == null;
			if (flag2)
			{
				throw new InvalidOperationException("Active RenderTexture is null.");
			}
			bool flag3 = textureName == TerrainData.HolesTextureName;
			int num2;
			int num;
			if (flag3)
			{
				bool flag4 = textureIndex != 0;
				if (flag4)
				{
					throw new ArgumentOutOfRangeException("textureIndex");
				}
				bool flag5 = active == this.holesTexture;
				if (flag5)
				{
					throw new ArgumentException("source", "Active RenderTexture cannot be holesTexture.");
				}
				num = (num2 = this.holesResolution);
			}
			else
			{
				bool flag6 = textureName == TerrainData.AlphamapTextureName;
				if (!flag6)
				{
					throw new ArgumentException("Unrecognized terrain texture name: \"" + textureName + "\"");
				}
				bool flag7 = textureIndex < 0 || textureIndex >= this.alphamapTextureCount;
				if (flag7)
				{
					throw new ArgumentOutOfRangeException("textureIndex");
				}
				num = (num2 = this.alphamapResolution);
			}
			bool flag8 = sourceRect.x < 0 || sourceRect.y < 0 || sourceRect.xMax > active.width || sourceRect.yMax > active.height;
			if (flag8)
			{
				throw new ArgumentOutOfRangeException("sourceRect");
			}
			bool flag9 = dest.x < 0 || dest.x + sourceRect.width > num2;
			if (flag9)
			{
				throw new ArgumentOutOfRangeException("dest.x");
			}
			bool flag10 = dest.y < 0 || dest.y + sourceRect.height > num;
			if (flag10)
			{
				throw new ArgumentOutOfRangeException("dest.y");
			}
			bool flag11 = textureName == TerrainData.HolesTextureName;
			if (flag11)
			{
				this.Internal_CopyActiveRenderTextureToHoles(sourceRect, dest.x, dest.y, allowDelayedCPUSync);
			}
			else
			{
				Texture2D alphamapTexture = this.GetAlphamapTexture(textureIndex);
				allowDelayedCPUSync = allowDelayedCPUSync && TerrainData.SupportsCopyTextureBetweenRTAndTexture;
				bool flag12 = allowDelayedCPUSync;
				if (flag12)
				{
					bool flag13 = alphamapTexture.mipmapCount > 1;
					if (flag13)
					{
						RenderTexture temporary = RenderTexture.GetTemporary(new RenderTextureDescriptor(alphamapTexture.width, alphamapTexture.height, active.graphicsFormat, active.depthStencilFormat)
						{
							sRGB = false,
							useMipMap = true,
							autoGenerateMips = false
						});
						bool flag14 = !temporary.IsCreated();
						if (flag14)
						{
							temporary.Create();
						}
						Graphics.CopyTexture(alphamapTexture, 0, 0, temporary, 0, 0);
						Graphics.CopyTexture(active, 0, 0, sourceRect.x, sourceRect.y, sourceRect.width, sourceRect.height, temporary, 0, 0, dest.x, dest.y);
						temporary.GenerateMips();
						Graphics.CopyTexture(temporary, alphamapTexture);
						RenderTexture.ReleaseTemporary(temporary);
					}
					else
					{
						Graphics.CopyTexture(active, 0, 0, sourceRect.x, sourceRect.y, sourceRect.width, sourceRect.height, alphamapTexture, 0, 0, dest.x, dest.y);
					}
					this.Internal_MarkAlphamapDirtyRegion(textureIndex, dest.x, dest.y, sourceRect.width, sourceRect.height);
				}
				else
				{
					bool flag15 = SystemInfo.graphicsDeviceType == GraphicsDeviceType.Metal || !SystemInfo.graphicsUVStartsAtTop;
					if (flag15)
					{
						alphamapTexture.ReadPixels(new Rect((float)sourceRect.x, (float)sourceRect.y, (float)sourceRect.width, (float)sourceRect.height), dest.x, dest.y);
					}
					else
					{
						alphamapTexture.ReadPixels(new Rect((float)sourceRect.x, (float)(active.height - sourceRect.yMax), (float)sourceRect.width, (float)sourceRect.height), dest.x, dest.y);
					}
					alphamapTexture.Apply(true);
					this.Internal_ClearAlphamapDirtyRegion(textureIndex);
				}
				TerrainCallbacks.InvokeTextureChangedCallback(this, textureName, new RectInt(dest.x, dest.y, sourceRect.width, sourceRect.height), !allowDelayedCPUSync);
			}
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00005578 File Offset: 0x00003778
		public void DirtyTextureRegion(string textureName, RectInt region, bool allowDelayedCPUSync)
		{
			bool flag = string.IsNullOrEmpty(textureName);
			if (flag)
			{
				throw new ArgumentNullException("textureName");
			}
			bool flag2 = textureName == TerrainData.AlphamapTextureName;
			int num;
			if (flag2)
			{
				num = this.alphamapResolution;
			}
			else
			{
				bool flag3 = textureName == TerrainData.HolesTextureName;
				if (!flag3)
				{
					throw new ArgumentException("Unrecognized terrain texture name: \"" + textureName + "\"");
				}
				num = this.holesResolution;
			}
			bool flag4 = region.x < 0 || region.x >= num;
			if (flag4)
			{
				throw new ArgumentOutOfRangeException("region.x");
			}
			bool flag5 = region.width <= 0 || region.xMax > num;
			if (flag5)
			{
				throw new ArgumentOutOfRangeException("region.width");
			}
			bool flag6 = region.y < 0 || region.y >= num;
			if (flag6)
			{
				throw new ArgumentOutOfRangeException("region.y");
			}
			bool flag7 = region.height <= 0 || region.yMax > num;
			if (flag7)
			{
				throw new ArgumentOutOfRangeException("region.height");
			}
			bool flag8 = textureName == TerrainData.HolesTextureName;
			if (flag8)
			{
				this.Internal_DirtyHolesRegion(region.x, region.y, region.width, region.height, allowDelayedCPUSync);
			}
			else
			{
				this.Internal_MarkAlphamapDirtyRegion(-1, region.x, region.y, region.width, region.height);
				bool flag9 = !allowDelayedCPUSync;
				if (flag9)
				{
					this.SyncTexture(textureName);
				}
				else
				{
					TerrainCallbacks.InvokeTextureChangedCallback(this, textureName, region, false);
				}
			}
		}

		// Token: 0x060001BA RID: 442 RVA: 0x00005708 File Offset: 0x00003908
		public void SyncTexture(string textureName)
		{
			bool flag = string.IsNullOrEmpty(textureName);
			if (flag)
			{
				throw new ArgumentNullException("textureName");
			}
			bool flag2 = textureName == TerrainData.AlphamapTextureName;
			if (flag2)
			{
				this.Internal_SyncAlphamaps();
			}
			else
			{
				bool flag3 = textureName == TerrainData.HolesTextureName;
				if (!flag3)
				{
					throw new ArgumentException("Unrecognized terrain texture name: \"" + textureName + "\"");
				}
				bool flag4 = this.IsHolesTextureCompressed();
				if (flag4)
				{
					throw new InvalidOperationException("Holes texture is compressed. Compressed holes texture can not be read back from GPU. Use TerrainData.enableHolesTextureCompression to disable holes texture compression.");
				}
				this.Internal_SyncHoles();
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00005789 File Offset: 0x00003989
		public void set_size_Injected(ref Vector3 value)
		{
			TerrainData.set_size_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000579F File Offset: 0x0000399F
		public void GetInterpolatedNormal_Injected(float x, float y, out Vector3 ret)
		{
			TerrainData.GetInterpolatedNormal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), x, y, out ret);
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000057BD File Offset: 0x000039BD
		public void get_wavingGrassTint_Injected(out Color ret)
		{
			TerrainData.get_wavingGrassTint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000057D3 File Offset: 0x000039D3
		public void set_wavingGrassTint_Injected(ref Color value)
		{
			TerrainData.set_wavingGrassTint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000057E9 File Offset: 0x000039E9
		public void Internal_GetTreeInstance_Injected(int index, out TreeInstance ret)
		{
			TerrainData.Internal_GetTreeInstance_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, out ret);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00005803 File Offset: 0x00003A03
		public void SetTreeInstance_Injected(int index, ref TreeInstance instance)
		{
			TerrainData.SetTreeInstance_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index, ref instance);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000581D File Offset: 0x00003A1D
		public int RemoveTrees_Injected(ref Vector2 position, float radius, int prototypeIndex)
		{
			return TerrainData.RemoveTrees_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref position, radius, prototypeIndex);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000583B File Offset: 0x00003A3B
		public void Internal_CopyActiveRenderTextureToHeightmap_Injected(ref RectInt rect, int destX, int destY, TerrainHeightmapSyncControl syncControl)
		{
			TerrainData.Internal_CopyActiveRenderTextureToHeightmap_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rect, destX, destY, syncControl);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000585D File Offset: 0x00003A5D
		public void Internal_CopyActiveRenderTextureToHoles_Injected(ref RectInt rect, int destX, int destY, bool allowDelayedCPUSync)
		{
			TerrainData.Internal_CopyActiveRenderTextureToHoles_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref rect, destX, destY, allowDelayedCPUSync);
		}

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumResolution;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_k_MinimumDetailResolutionPerPatch;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumDetailResolutionPerPatch;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumDetailPatchCount;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumDetailsPerRes;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr_k_MinimumAlphamapResolution;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumAlphamapResolution;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr_k_MinimumBaseMapResolution;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumBaseMapResolution;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_GetBoundaryValue_Private_Static_Int32_BoundaryValueType_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Create_Private_Static_Void_TerrainData_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_heightmapTexture_Public_get_RenderTexture_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_get_heightmapScale_Public_get_Vector3_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Public_get_Vector3_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_GetAlphamapResolutionInternal_Internal_Single_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_get_users_Internal_get_Il2CppReferenceArray_1_Terrain_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_get_heightmapScale_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_get_size_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Injected_Private_Void_byref_Bounds_0;

		// Token: 0x0400007A RID: 122
		private static readonly TerrainData.get_internalHeightmapResolutionDelegate get_internalHeightmapResolutionDelegateField;

		// Token: 0x0400007B RID: 123
		private static readonly TerrainData.set_internalHeightmapResolutionDelegate set_internalHeightmapResolutionDelegateField;

		// Token: 0x0400007C RID: 124
		private static readonly TerrainData.get_enableHolesTextureCompressionDelegate get_enableHolesTextureCompressionDelegateField;

		// Token: 0x0400007D RID: 125
		private static readonly TerrainData.set_enableHolesTextureCompressionDelegate set_enableHolesTextureCompressionDelegateField;

		// Token: 0x0400007E RID: 126
		private static readonly TerrainData.IsHolesTextureCompressedDelegate IsHolesTextureCompressedDelegateField;

		// Token: 0x0400007F RID: 127
		private static readonly TerrainData.GetHolesTextureDelegate GetHolesTextureDelegateField;

		// Token: 0x04000080 RID: 128
		private static readonly TerrainData.GetCompressedHolesTextureDelegate GetCompressedHolesTextureDelegateField;

		// Token: 0x04000081 RID: 129
		private static readonly TerrainData.GetHeightDelegate GetHeightDelegateField;

		// Token: 0x04000082 RID: 130
		private static readonly TerrainData.GetInterpolatedHeightDelegate GetInterpolatedHeightDelegateField;

		// Token: 0x04000083 RID: 131
		private static readonly TerrainData.GetPatchMinMaxHeightsDelegate GetPatchMinMaxHeightsDelegateField;

		// Token: 0x04000084 RID: 132
		private static readonly TerrainData.OverrideMinMaxPatchHeightsDelegate OverrideMinMaxPatchHeightsDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly TerrainData.GetMaximumHeightErrorDelegate GetMaximumHeightErrorDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly TerrainData.OverrideMaximumHeightErrorDelegate OverrideMaximumHeightErrorDelegateField;

		// Token: 0x04000087 RID: 135
		private static readonly TerrainData.Internal_IsHoleDelegate Internal_IsHoleDelegateField;

		// Token: 0x04000088 RID: 136
		private static readonly TerrainData.GetSteepnessDelegate GetSteepnessDelegateField;

		// Token: 0x04000089 RID: 137
		private static readonly TerrainData.GetAdjustedSizeDelegate GetAdjustedSizeDelegateField;

		// Token: 0x0400008A RID: 138
		private static readonly TerrainData.get_wavingGrassStrengthDelegate get_wavingGrassStrengthDelegateField;

		// Token: 0x0400008B RID: 139
		private static readonly TerrainData.set_wavingGrassStrengthDelegate set_wavingGrassStrengthDelegateField;

		// Token: 0x0400008C RID: 140
		private static readonly TerrainData.get_wavingGrassAmountDelegate get_wavingGrassAmountDelegateField;

		// Token: 0x0400008D RID: 141
		private static readonly TerrainData.set_wavingGrassAmountDelegate set_wavingGrassAmountDelegateField;

		// Token: 0x0400008E RID: 142
		private static readonly TerrainData.get_wavingGrassSpeedDelegate get_wavingGrassSpeedDelegateField;

		// Token: 0x0400008F RID: 143
		private static readonly TerrainData.set_wavingGrassSpeedDelegate set_wavingGrassSpeedDelegateField;

		// Token: 0x04000090 RID: 144
		private static readonly TerrainData.get_detailWidthDelegate get_detailWidthDelegateField;

		// Token: 0x04000091 RID: 145
		private static readonly TerrainData.get_detailHeightDelegate get_detailHeightDelegateField;

		// Token: 0x04000092 RID: 146
		private static readonly TerrainData.Internal_SetDetailResolutionDelegate Internal_SetDetailResolutionDelegateField;

		// Token: 0x04000093 RID: 147
		private static readonly TerrainData.get_detailPatchCountDelegate get_detailPatchCountDelegateField;

		// Token: 0x04000094 RID: 148
		private static readonly TerrainData.get_detailResolutionDelegate get_detailResolutionDelegateField;

		// Token: 0x04000095 RID: 149
		private static readonly TerrainData.get_detailResolutionPerPatchDelegate get_detailResolutionPerPatchDelegateField;

		// Token: 0x04000096 RID: 150
		private static readonly TerrainData.ResetDirtyDetailsDelegate ResetDirtyDetailsDelegateField;

		// Token: 0x04000097 RID: 151
		private static readonly TerrainData.RefreshPrototypesDelegate RefreshPrototypesDelegateField;

		// Token: 0x04000098 RID: 152
		private static readonly TerrainData.get_detailPrototypesDelegate get_detailPrototypesDelegateField;

		// Token: 0x04000099 RID: 153
		private static readonly TerrainData.set_detailPrototypesDelegate set_detailPrototypesDelegateField;

		// Token: 0x0400009A RID: 154
		private static readonly TerrainData.GetSupportedLayersDelegate GetSupportedLayersDelegateField;

		// Token: 0x0400009B RID: 155
		private static readonly TerrainData.ComputeDetailInstanceTransformsDelegate ComputeDetailInstanceTransformsDelegateField;

		// Token: 0x0400009C RID: 156
		private static readonly TerrainData.Internal_GetTreeInstancesDelegate Internal_GetTreeInstancesDelegateField;

		// Token: 0x0400009D RID: 157
		private static readonly TerrainData.SetTreeInstancesDelegate SetTreeInstancesDelegateField;

		// Token: 0x0400009E RID: 158
		private static readonly TerrainData.get_treeInstanceCountDelegate get_treeInstanceCountDelegateField;

		// Token: 0x0400009F RID: 159
		private static readonly TerrainData.get_treePrototypesDelegate get_treePrototypesDelegateField;

		// Token: 0x040000A0 RID: 160
		private static readonly TerrainData.set_treePrototypesDelegate set_treePrototypesDelegateField;

		// Token: 0x040000A1 RID: 161
		private static readonly TerrainData.RemoveTreePrototypeDelegate RemoveTreePrototypeDelegateField;

		// Token: 0x040000A2 RID: 162
		private static readonly TerrainData.RemoveDetailPrototypeDelegate RemoveDetailPrototypeDelegateField;

		// Token: 0x040000A3 RID: 163
		private static readonly TerrainData.NeedUpgradeScaledTreePrototypesDelegate NeedUpgradeScaledTreePrototypesDelegateField;

		// Token: 0x040000A4 RID: 164
		private static readonly TerrainData.UpgradeScaledTreePrototypeDelegate UpgradeScaledTreePrototypeDelegateField;

		// Token: 0x040000A5 RID: 165
		private static readonly TerrainData.get_alphamapLayersDelegate get_alphamapLayersDelegateField;

		// Token: 0x040000A6 RID: 166
		private static readonly TerrainData.get_Internal_alphamapResolutionDelegate get_Internal_alphamapResolutionDelegateField;

		// Token: 0x040000A7 RID: 167
		private static readonly TerrainData.set_Internal_alphamapResolutionDelegate set_Internal_alphamapResolutionDelegateField;

		// Token: 0x040000A8 RID: 168
		private static readonly TerrainData.get_Internal_baseMapResolutionDelegate get_Internal_baseMapResolutionDelegateField;

		// Token: 0x040000A9 RID: 169
		private static readonly TerrainData.set_Internal_baseMapResolutionDelegate set_Internal_baseMapResolutionDelegateField;

		// Token: 0x040000AA RID: 170
		private static readonly TerrainData.SetBaseMapDirtyDelegate SetBaseMapDirtyDelegateField;

		// Token: 0x040000AB RID: 171
		private static readonly TerrainData.GetAlphamapTextureDelegate GetAlphamapTextureDelegateField;

		// Token: 0x040000AC RID: 172
		private static readonly TerrainData.get_alphamapTextureCountDelegate get_alphamapTextureCountDelegateField;

		// Token: 0x040000AD RID: 173
		private static readonly TerrainData.get_splatPrototypesDelegate get_splatPrototypesDelegateField;

		// Token: 0x040000AE RID: 174
		private static readonly TerrainData.set_splatPrototypesDelegate set_splatPrototypesDelegateField;

		// Token: 0x040000AF RID: 175
		private static readonly TerrainData.get_terrainLayersDelegate get_terrainLayersDelegateField;

		// Token: 0x040000B0 RID: 176
		private static readonly TerrainData.set_terrainLayersDelegate set_terrainLayersDelegateField;

		// Token: 0x040000B1 RID: 177
		private static readonly TerrainData.AddTreeDelegate AddTreeDelegateField;

		// Token: 0x040000B2 RID: 178
		private static readonly TerrainData.Internal_DirtyHeightmapRegionDelegate Internal_DirtyHeightmapRegionDelegateField;

		// Token: 0x040000B3 RID: 179
		private static readonly TerrainData.SyncHeightmapDelegate SyncHeightmapDelegateField;

		// Token: 0x040000B4 RID: 180
		private static readonly TerrainData.Internal_DirtyHolesRegionDelegate Internal_DirtyHolesRegionDelegateField;

		// Token: 0x040000B5 RID: 181
		private static readonly TerrainData.Internal_SyncHolesDelegate Internal_SyncHolesDelegateField;

		// Token: 0x040000B6 RID: 182
		private static readonly TerrainData.Internal_MarkAlphamapDirtyRegionDelegate Internal_MarkAlphamapDirtyRegionDelegateField;

		// Token: 0x040000B7 RID: 183
		private static readonly TerrainData.Internal_ClearAlphamapDirtyRegionDelegate Internal_ClearAlphamapDirtyRegionDelegateField;

		// Token: 0x040000B8 RID: 184
		private static readonly TerrainData.Internal_SyncAlphamapsDelegate Internal_SyncAlphamapsDelegateField;

		// Token: 0x040000B9 RID: 185
		private static readonly TerrainData.get_atlasFormatDelegate get_atlasFormatDelegateField;

		// Token: 0x040000BA RID: 186
		private static readonly TerrainData.set_size_InjectedDelegate set_size_InjectedDelegateField;

		// Token: 0x040000BB RID: 187
		private static readonly TerrainData.GetInterpolatedNormal_InjectedDelegate GetInterpolatedNormal_InjectedDelegateField;

		// Token: 0x040000BC RID: 188
		private static readonly TerrainData.get_wavingGrassTint_InjectedDelegate get_wavingGrassTint_InjectedDelegateField;

		// Token: 0x040000BD RID: 189
		private static readonly TerrainData.set_wavingGrassTint_InjectedDelegate set_wavingGrassTint_InjectedDelegateField;

		// Token: 0x040000BE RID: 190
		private static readonly TerrainData.Internal_GetTreeInstance_InjectedDelegate Internal_GetTreeInstance_InjectedDelegateField;

		// Token: 0x040000BF RID: 191
		private static readonly TerrainData.SetTreeInstance_InjectedDelegate SetTreeInstance_InjectedDelegateField;

		// Token: 0x040000C0 RID: 192
		private static readonly TerrainData.RemoveTrees_InjectedDelegate RemoveTrees_InjectedDelegateField;

		// Token: 0x040000C1 RID: 193
		private static readonly TerrainData.Internal_CopyActiveRenderTextureToHeightmap_InjectedDelegate Internal_CopyActiveRenderTextureToHeightmap_InjectedDelegateField;

		// Token: 0x040000C2 RID: 194
		private static readonly TerrainData.Internal_CopyActiveRenderTextureToHoles_InjectedDelegate Internal_CopyActiveRenderTextureToHoles_InjectedDelegateField;

		// Token: 0x02000059 RID: 89
		public enum BoundaryValueType
		{
			// Token: 0x040000C4 RID: 196
			MaxHeightmapRes,
			// Token: 0x040000C5 RID: 197
			MinDetailResPerPatch,
			// Token: 0x040000C6 RID: 198
			MaxDetailResPerPatch,
			// Token: 0x040000C7 RID: 199
			MaxDetailPatchCount,
			// Token: 0x040000C8 RID: 200
			MaxDetailsPerRes,
			// Token: 0x040000C9 RID: 201
			MinAlphamapRes,
			// Token: 0x040000CA RID: 202
			MaxAlphamapRes,
			// Token: 0x040000CB RID: 203
			MinBaseMapRes,
			// Token: 0x040000CC RID: 204
			MaxBaseMapRes
		}

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x060001C5 RID: 453
		private delegate int get_internalHeightmapResolutionDelegate(IntPtr @this);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x060001C7 RID: 455
		private delegate void set_internalHeightmapResolutionDelegate(IntPtr @this, int value);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x060001C9 RID: 457
		private delegate bool get_enableHolesTextureCompressionDelegate(IntPtr @this);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x060001CB RID: 459
		private delegate void set_enableHolesTextureCompressionDelegate(IntPtr @this, bool value);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x060001CD RID: 461
		private delegate bool IsHolesTextureCompressedDelegate(IntPtr @this);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x060001CF RID: 463
		private delegate IntPtr GetHolesTextureDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x060001D1 RID: 465
		private delegate IntPtr GetCompressedHolesTextureDelegate(IntPtr @this);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x060001D3 RID: 467
		private delegate float GetHeightDelegate(IntPtr @this, int x, int y);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x060001D5 RID: 469
		private delegate float GetInterpolatedHeightDelegate(IntPtr @this, float x, float y);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x060001D7 RID: 471
		private delegate IntPtr GetPatchMinMaxHeightsDelegate(IntPtr @this);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x060001D9 RID: 473
		private delegate void OverrideMinMaxPatchHeightsDelegate(IntPtr @this, IntPtr minMaxHeights);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x060001DB RID: 475
		private delegate IntPtr GetMaximumHeightErrorDelegate(IntPtr @this);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x060001DD RID: 477
		private delegate void OverrideMaximumHeightErrorDelegate(IntPtr @this, IntPtr maxError);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x060001DF RID: 479
		private delegate bool Internal_IsHoleDelegate(IntPtr @this, int x, int y);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x060001E1 RID: 481
		private delegate float GetSteepnessDelegate(IntPtr @this, float x, float y);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x060001E3 RID: 483
		private delegate int GetAdjustedSizeDelegate(IntPtr @this, int size);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x060001E5 RID: 485
		private delegate float get_wavingGrassStrengthDelegate(IntPtr @this);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x060001E7 RID: 487
		private delegate void set_wavingGrassStrengthDelegate(IntPtr @this, float value);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x060001E9 RID: 489
		private delegate float get_wavingGrassAmountDelegate(IntPtr @this);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x060001EB RID: 491
		private delegate void set_wavingGrassAmountDelegate(IntPtr @this, float value);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x060001ED RID: 493
		private delegate float get_wavingGrassSpeedDelegate(IntPtr @this);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x060001EF RID: 495
		private delegate void set_wavingGrassSpeedDelegate(IntPtr @this, float value);

		// Token: 0x02000070 RID: 112
		// (Invoke) Token: 0x060001F1 RID: 497
		private delegate int get_detailWidthDelegate(IntPtr @this);

		// Token: 0x02000071 RID: 113
		// (Invoke) Token: 0x060001F3 RID: 499
		private delegate int get_detailHeightDelegate(IntPtr @this);

		// Token: 0x02000072 RID: 114
		// (Invoke) Token: 0x060001F5 RID: 501
		private delegate void Internal_SetDetailResolutionDelegate(IntPtr @this, int patchCount, int resolutionPerPatch);

		// Token: 0x02000073 RID: 115
		// (Invoke) Token: 0x060001F7 RID: 503
		private delegate int get_detailPatchCountDelegate(IntPtr @this);

		// Token: 0x02000074 RID: 116
		// (Invoke) Token: 0x060001F9 RID: 505
		private delegate int get_detailResolutionDelegate(IntPtr @this);

		// Token: 0x02000075 RID: 117
		// (Invoke) Token: 0x060001FB RID: 507
		private delegate int get_detailResolutionPerPatchDelegate(IntPtr @this);

		// Token: 0x02000076 RID: 118
		// (Invoke) Token: 0x060001FD RID: 509
		private delegate void ResetDirtyDetailsDelegate(IntPtr @this);

		// Token: 0x02000077 RID: 119
		// (Invoke) Token: 0x060001FF RID: 511
		private delegate void RefreshPrototypesDelegate(IntPtr @this);

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x06000201 RID: 513
		private delegate IntPtr get_detailPrototypesDelegate(IntPtr @this);

		// Token: 0x02000079 RID: 121
		// (Invoke) Token: 0x06000203 RID: 515
		private delegate void set_detailPrototypesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200007A RID: 122
		// (Invoke) Token: 0x06000205 RID: 517
		private delegate IntPtr GetSupportedLayersDelegate(IntPtr @this, int xBase, int yBase, int totalWidth, int totalHeight);

		// Token: 0x0200007B RID: 123
		// (Invoke) Token: 0x06000207 RID: 519
		private delegate IntPtr ComputeDetailInstanceTransformsDelegate(IntPtr @this, int patchX, int patchY, int layer, float density, [Out] IntPtr bounds);

		// Token: 0x0200007C RID: 124
		// (Invoke) Token: 0x06000209 RID: 521
		private delegate IntPtr Internal_GetTreeInstancesDelegate(IntPtr @this);

		// Token: 0x0200007D RID: 125
		// (Invoke) Token: 0x0600020B RID: 523
		private delegate void SetTreeInstancesDelegate(IntPtr @this, IntPtr instances, bool snapToHeightmap);

		// Token: 0x0200007E RID: 126
		// (Invoke) Token: 0x0600020D RID: 525
		private delegate int get_treeInstanceCountDelegate(IntPtr @this);

		// Token: 0x0200007F RID: 127
		// (Invoke) Token: 0x0600020F RID: 527
		private delegate IntPtr get_treePrototypesDelegate(IntPtr @this);

		// Token: 0x02000080 RID: 128
		// (Invoke) Token: 0x06000211 RID: 529
		private delegate void set_treePrototypesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000081 RID: 129
		// (Invoke) Token: 0x06000213 RID: 531
		private delegate void RemoveTreePrototypeDelegate(IntPtr @this, int index);

		// Token: 0x02000082 RID: 130
		// (Invoke) Token: 0x06000215 RID: 533
		private delegate void RemoveDetailPrototypeDelegate(IntPtr @this, int index);

		// Token: 0x02000083 RID: 131
		// (Invoke) Token: 0x06000217 RID: 535
		private delegate bool NeedUpgradeScaledTreePrototypesDelegate(IntPtr @this);

		// Token: 0x02000084 RID: 132
		// (Invoke) Token: 0x06000219 RID: 537
		private delegate void UpgradeScaledTreePrototypeDelegate(IntPtr @this);

		// Token: 0x02000085 RID: 133
		// (Invoke) Token: 0x0600021B RID: 539
		private delegate int get_alphamapLayersDelegate(IntPtr @this);

		// Token: 0x02000086 RID: 134
		// (Invoke) Token: 0x0600021D RID: 541
		private delegate int get_Internal_alphamapResolutionDelegate(IntPtr @this);

		// Token: 0x02000087 RID: 135
		// (Invoke) Token: 0x0600021F RID: 543
		private delegate void set_Internal_alphamapResolutionDelegate(IntPtr @this, int value);

		// Token: 0x02000088 RID: 136
		// (Invoke) Token: 0x06000221 RID: 545
		private delegate int get_Internal_baseMapResolutionDelegate(IntPtr @this);

		// Token: 0x02000089 RID: 137
		// (Invoke) Token: 0x06000223 RID: 547
		private delegate void set_Internal_baseMapResolutionDelegate(IntPtr @this, int value);

		// Token: 0x0200008A RID: 138
		// (Invoke) Token: 0x06000225 RID: 549
		private delegate void SetBaseMapDirtyDelegate(IntPtr @this);

		// Token: 0x0200008B RID: 139
		// (Invoke) Token: 0x06000227 RID: 551
		private delegate IntPtr GetAlphamapTextureDelegate(IntPtr @this, int index);

		// Token: 0x0200008C RID: 140
		// (Invoke) Token: 0x06000229 RID: 553
		private delegate int get_alphamapTextureCountDelegate(IntPtr @this);

		// Token: 0x0200008D RID: 141
		// (Invoke) Token: 0x0600022B RID: 555
		private delegate IntPtr get_splatPrototypesDelegate(IntPtr @this);

		// Token: 0x0200008E RID: 142
		// (Invoke) Token: 0x0600022D RID: 557
		private delegate void set_splatPrototypesDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200008F RID: 143
		// (Invoke) Token: 0x0600022F RID: 559
		private delegate IntPtr get_terrainLayersDelegate(IntPtr @this);

		// Token: 0x02000090 RID: 144
		// (Invoke) Token: 0x06000231 RID: 561
		private delegate void set_terrainLayersDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000091 RID: 145
		// (Invoke) Token: 0x06000233 RID: 563
		private delegate void AddTreeDelegate(IntPtr @this, IntPtr tree);

		// Token: 0x02000092 RID: 146
		// (Invoke) Token: 0x06000235 RID: 565
		private delegate void Internal_DirtyHeightmapRegionDelegate(IntPtr @this, int x, int y, int width, int height, TerrainHeightmapSyncControl syncControl);

		// Token: 0x02000093 RID: 147
		// (Invoke) Token: 0x06000237 RID: 567
		private delegate void SyncHeightmapDelegate(IntPtr @this);

		// Token: 0x02000094 RID: 148
		// (Invoke) Token: 0x06000239 RID: 569
		private delegate void Internal_DirtyHolesRegionDelegate(IntPtr @this, int x, int y, int width, int height, bool allowDelayedCPUSync);

		// Token: 0x02000095 RID: 149
		// (Invoke) Token: 0x0600023B RID: 571
		private delegate void Internal_SyncHolesDelegate(IntPtr @this);

		// Token: 0x02000096 RID: 150
		// (Invoke) Token: 0x0600023D RID: 573
		private delegate void Internal_MarkAlphamapDirtyRegionDelegate(IntPtr @this, int alphamapIndex, int x, int y, int width, int height);

		// Token: 0x02000097 RID: 151
		// (Invoke) Token: 0x0600023F RID: 575
		private delegate void Internal_ClearAlphamapDirtyRegionDelegate(IntPtr @this, int alphamapIndex);

		// Token: 0x02000098 RID: 152
		// (Invoke) Token: 0x06000241 RID: 577
		private delegate void Internal_SyncAlphamapsDelegate(IntPtr @this);

		// Token: 0x02000099 RID: 153
		// (Invoke) Token: 0x06000243 RID: 579
		private delegate TextureFormat get_atlasFormatDelegate(IntPtr @this);

		// Token: 0x0200009A RID: 154
		// (Invoke) Token: 0x06000245 RID: 581
		private delegate void set_size_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200009B RID: 155
		// (Invoke) Token: 0x06000247 RID: 583
		private delegate void GetInterpolatedNormal_InjectedDelegate(IntPtr @this, float x, float y, [Out] IntPtr ret);

		// Token: 0x0200009C RID: 156
		// (Invoke) Token: 0x06000249 RID: 585
		private delegate void get_wavingGrassTint_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200009D RID: 157
		// (Invoke) Token: 0x0600024B RID: 587
		private delegate void set_wavingGrassTint_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200009E RID: 158
		// (Invoke) Token: 0x0600024D RID: 589
		private delegate void Internal_GetTreeInstance_InjectedDelegate(IntPtr @this, int index, [Out] IntPtr ret);

		// Token: 0x0200009F RID: 159
		// (Invoke) Token: 0x0600024F RID: 591
		private delegate void SetTreeInstance_InjectedDelegate(IntPtr @this, int index, IntPtr instance);

		// Token: 0x020000A0 RID: 160
		// (Invoke) Token: 0x06000251 RID: 593
		private delegate int RemoveTrees_InjectedDelegate(IntPtr @this, IntPtr position, float radius, int prototypeIndex);

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x06000253 RID: 595
		private delegate void Internal_CopyActiveRenderTextureToHeightmap_InjectedDelegate(IntPtr @this, IntPtr rect, int destX, int destY, TerrainHeightmapSyncControl syncControl);

		// Token: 0x020000A2 RID: 162
		// (Invoke) Token: 0x06000255 RID: 597
		private delegate void Internal_CopyActiveRenderTextureToHoles_InjectedDelegate(IntPtr @this, IntPtr rect, int destX, int destY, bool allowDelayedCPUSync);
	}
}
