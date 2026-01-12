using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000019 RID: 25
	public class ProbeReferenceVolume : Object
	{
		// Token: 0x06000107 RID: 263 RVA: 0x00006758 File Offset: 0x00004958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922142, XrefRangeEnd = 922146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvalidateAllCellRefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_InvalidateAllCellRefs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000108 RID: 264 RVA: 0x0000679C File Offset: 0x0000499C
		public unsafe bool isInitialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000067EC File Offset: 0x000049EC
		public unsafe bool enabledBySRP
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_enabledBySRP_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600010A RID: 266 RVA: 0x0000683C File Offset: 0x00004A3C
		public unsafe ProbeVolumeSHBands shBands
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_shBands_Public_get_ProbeVolumeSHBands_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600010B RID: 267 RVA: 0x0000688C File Offset: 0x00004A8C
		public unsafe ProbeVolumeTextureMemoryBudget memoryBudget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_memoryBudget_Public_get_ProbeVolumeTextureMemoryBudget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000068DC File Offset: 0x00004ADC
		public unsafe static ProbeReferenceVolume instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922146, XrefRangeEnd = 922150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_instance_Public_Static_get_ProbeReferenceVolume_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProbeReferenceVolume>(intPtr3) : null;
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006924 File Offset: 0x00004B24
		[CallerCount(0)]
		public unsafe void SetNumberOfCellsLoadedPerFrame(int numberOfCells)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numberOfCells;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_SetNumberOfCellsLoadedPerFrame_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00006978 File Offset: 0x00004B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922150, XrefRangeEnd = 922155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize([In] ref ProbeVolumeSystemParameters parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(parameters);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_Initialize_Public_Void_byref_ProbeVolumeSystemParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x000069D4 File Offset: 0x00004BD4
		[CallerCount(0)]
		public unsafe void SetEnableStateFromSRP(bool srpEnablesPV)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref srpEnablesPV;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_SetEnableStateFromSRP_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00006A28 File Offset: 0x00004C28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922155, XrefRangeEnd = 922157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForceSHBand(ProbeVolumeSHBands shBands)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref shBands;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_ForceSHBand_Internal_Void_ProbeVolumeSHBands_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006A7C File Offset: 0x00004C7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922157, XrefRangeEnd = 922172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_Cleanup_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00006AC0 File Offset: 0x00004CC0
		[CallerCount(0)]
		public unsafe int GetVideoMemoryCost()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetVideoMemoryCost_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00006B10 File Offset: 0x00004D10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922228, RefRangeEnd = 922229, XrefRangeStart = 922172, XrefRangeEnd = 922228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveCell(ProbeReferenceVolume.Cell cell)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cell);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_RemoveCell_Private_Void_Cell_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006B6C File Offset: 0x00004D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922254, RefRangeEnd = 922255, XrefRangeStart = 922229, XrefRangeEnd = 922254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddCell(ProbeReferenceVolume.Cell cell, List<ProbeBrickPool.BrickChunkAlloc> chunks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cell);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(chunks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_AddCell_Private_Void_Cell_List_1_BrickChunkAlloc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006BE0 File Offset: 0x00004DE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 922275, RefRangeEnd = 922277, XrefRangeStart = 922255, XrefRangeEnd = 922275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCompatibilityWithCollection(ProbeVolumeAsset asset, Dictionary<string, ProbeVolumeAsset> collection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(collection);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_CheckCompatibilityWithCollection_Private_Boolean_ProbeVolumeAsset_Dictionary_2_String_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006C60 File Offset: 0x00004E60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922334, RefRangeEnd = 922335, XrefRangeStart = 922277, XrefRangeEnd = 922334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPendingAssetLoading(ProbeVolumeAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_AddPendingAssetLoading_Internal_Void_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006CBC File Offset: 0x00004EBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 922345, RefRangeEnd = 922348, XrefRangeStart = 922335, XrefRangeEnd = 922345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPendingAssetRemoval(ProbeVolumeAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_AddPendingAssetRemoval_Internal_Void_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006D18 File Offset: 0x00004F18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922382, RefRangeEnd = 922383, XrefRangeStart = 922348, XrefRangeEnd = 922382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePendingAsset(ProbeVolumeAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_RemovePendingAsset_Internal_Void_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006D74 File Offset: 0x00004F74
		[CallerCount(0)]
		public unsafe void PerformPendingIndexChangeAndInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingIndexChangeAndInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00006DB8 File Offset: 0x00004FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922383, XrefRangeEnd = 922394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMinBrickAndMaxSubdiv(float minBrickSize, int maxSubdiv)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minBrickSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSubdiv;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_SetMinBrickAndMaxSubdiv_Internal_Void_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00006E20 File Offset: 0x00005020
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 922432, RefRangeEnd = 922434, XrefRangeStart = 922394, XrefRangeEnd = 922432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadAsset(ProbeVolumeAsset asset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(asset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_LoadAsset_Private_Void_ProbeVolumeAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00006E7C File Offset: 0x0000507C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922490, RefRangeEnd = 922491, XrefRangeStart = 922434, XrefRangeEnd = 922490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformPendingLoading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingLoading_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00006EC0 File Offset: 0x000050C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922514, RefRangeEnd = 922515, XrefRangeStart = 922491, XrefRangeEnd = 922514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformPendingDeletion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingDeletion_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00006F04 File Offset: 0x00005104
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922567, RefRangeEnd = 922568, XrefRangeStart = 922515, XrefRangeEnd = 922567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetNumberOfBricksAtSubdiv(ProbeReferenceVolume.Cell cell, out Vector3Int minValidLocalIdxAtMaxRes, out Vector3Int sizeOfValidIndicesAtMaxRes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cell);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &minValidLocalIdxAtMaxRes;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sizeOfValidIndicesAtMaxRes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetNumberOfBricksAtSubdiv_Private_Int32_Cell_byref_Vector3Int_byref_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00006F94 File Offset: 0x00005194
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922579, RefRangeEnd = 922580, XrefRangeStart = 922568, XrefRangeEnd = 922579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetCellIndexUpdate(ProbeReferenceVolume.Cell cell, out ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cell);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cellUpdateInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetCellIndexUpdate_Private_Boolean_Cell_byref_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00007010 File Offset: 0x00005210
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922617, RefRangeEnd = 922618, XrefRangeStart = 922580, XrefRangeEnd = 922617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadPendingCells(bool loadAll = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref loadAll;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_LoadPendingCells_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00007064 File Offset: 0x00005264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922618, XrefRangeEnd = 922624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PerformPendingOperations(bool loadAllCells = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref loadAllCells;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingOperations_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000070B8 File Offset: 0x000052B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 922654, RefRangeEnd = 922657, XrefRangeStart = 922624, XrefRangeEnd = 922654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitProbeReferenceVolume(int allocationSize, ProbeVolumeTextureMemoryBudget memoryBudget, ProbeVolumeSHBands shBands)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocationSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memoryBudget;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shBands;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_InitProbeReferenceVolume_Private_Void_Int32_ProbeVolumeTextureMemoryBudget_ProbeVolumeSHBands_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007134 File Offset: 0x00005334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922657, XrefRangeEnd = 922672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SortPendingCells(Vector3 cameraPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraPosition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_SortPendingCells_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007188 File Offset: 0x00005388
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922672, XrefRangeEnd = 922786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeReferenceVolume()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000071D4 File Offset: 0x000053D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922786, XrefRangeEnd = 922797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeReferenceVolume.RuntimeResources GetRuntimeResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetRuntimeResources_Public_RuntimeResources_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ProbeReferenceVolume.RuntimeResources(intPtr);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007220 File Offset: 0x00005420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922797, XrefRangeEnd = 922800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTRS(Vector3 position, Quaternion rotation, float minBrickSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minBrickSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_SetTRS_Internal_Void_Vector3_Quaternion_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x0000729C File Offset: 0x0000549C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922800, XrefRangeEnd = 922804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaxSubdivision(int maxSubdivision)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxSubdivision;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_SetMaxSubdivision_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x000072F0 File Offset: 0x000054F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922804, XrefRangeEnd = 922805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CellSize(int subdivisionLevel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref subdivisionLevel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_CellSize_Internal_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007344 File Offset: 0x00005544
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 922809, RefRangeEnd = 922820, XrefRangeStart = 922805, XrefRangeEnd = 922809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float BrickSize(int subdivisionLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref subdivisionLevel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_BrickSize_Internal_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000073A8 File Offset: 0x000055A8
		[CallerCount(0)]
		public unsafe float MinBrickSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_MinBrickSize_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000073F8 File Offset: 0x000055F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922820, XrefRangeEnd = 922821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float MaxBrickSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_MaxBrickSize_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00007448 File Offset: 0x00005648
		[CallerCount(0)]
		public unsafe Matrix4x4 GetRefSpaceToWS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetRefSpaceToWS_Internal_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00007498 File Offset: 0x00005698
		[CallerCount(0)]
		public unsafe ProbeReferenceVolume.RefVolTransform GetTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetTransform_Internal_RefVolTransform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x000074E8 File Offset: 0x000056E8
		[CallerCount(0)]
		public unsafe int GetMaxSubdivision()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetMaxSubdivision_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00007538 File Offset: 0x00005738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922821, XrefRangeEnd = 922825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMaxSubdivision(float multiplier)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref multiplier;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetMaxSubdivision_Internal_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000759C File Offset: 0x0000579C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922825, XrefRangeEnd = 922826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetDistanceBetweenProbes(int subdivisionLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref subdivisionLevel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_GetDistanceBetweenProbes_Internal_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00007600 File Offset: 0x00005800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922826, XrefRangeEnd = 922827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float MinDistanceBetweenProbes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_MinDistanceBetweenProbes_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00007650 File Offset: 0x00005850
		[CallerCount(0)]
		public unsafe bool DataHasBeenLoaded()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_DataHasBeenLoaded_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x000076A0 File Offset: 0x000058A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922827, XrefRangeEnd = 922842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000076E4 File Offset: 0x000058E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922868, RefRangeEnd = 922869, XrefRangeStart = 922842, XrefRangeEnd = 922868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeReferenceVolume.RegId AddBricks(List<ProbeBrickIndex.Brick> bricks, ProbeBrickPool.DataLocation dataloc, ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo, out List<ProbeBrickPool.BrickChunkAlloc> ch_list)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bricks);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(dataloc));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellUpdateInfo;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_AddBricks_Private_RegId_List_1_Brick_DataLocation_CellIndexUpdateInfo_byref_List_1_BrickChunkAlloc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ch_list = ((intPtr4 == 0) ? null : new List(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000077AC File Offset: 0x000059AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922869, XrefRangeEnd = 922886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseBricks(ProbeReferenceVolume.RegId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_ReleaseBricks_Private_Void_RegId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00007800 File Offset: 0x00005A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922886, XrefRangeEnd = 922896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateConstantBuffer(CommandBuffer cmd, ProbeVolumeShadingParameters parameters)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parameters;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_UpdateConstantBuffer_Public_Void_CommandBuffer_ProbeVolumeShadingParameters_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000786C File Offset: 0x00005A6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 922909, RefRangeEnd = 922912, XrefRangeStart = 922896, XrefRangeEnd = 922909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanupLoadedData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_CleanupLoadedData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000138 RID: 312 RVA: 0x000078B0 File Offset: 0x00005AB0
		public unsafe ProbeVolumeDebug debugDisplay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_debugDisplay_Internal_get_ProbeVolumeDebug_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProbeVolumeDebug>(intPtr3) : null;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00007908 File Offset: 0x00005B08
		public unsafe Il2CppStructArray<Color> subdivisionDebugColors
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_get_subdivisionDebugColors_Public_get_Il2CppStructArray_1_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr3) : null;
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00007960 File Offset: 0x00005B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922912, XrefRangeEnd = 922915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderDebug(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_RenderDebug_Public_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000079BC File Offset: 0x00005BBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922925, RefRangeEnd = 922926, XrefRangeStart = 922915, XrefRangeEnd = 922925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeDebug(Mesh debugProbeMesh, Shader debugProbeShader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(debugProbeMesh);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(debugProbeShader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_InitializeDebug_Private_Void_Mesh_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00007A30 File Offset: 0x00005C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922926, XrefRangeEnd = 922939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanupDebug()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_CleanupDebug_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00007A74 File Offset: 0x00005C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922939, XrefRangeEnd = 922941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshDebug<T>(DebugUI.Field<T> field, T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.MethodInfoStoreGeneric_RefreshDebug_Private_Void_Field_1_T_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007B24 File Offset: 0x00005D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922941, XrefRangeEnd = 922942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugCellIndexChanged<T>(DebugUI.Field<T> field, T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(field);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.MethodInfoStoreGeneric_DebugCellIndexChanged_Private_Void_Field_1_T_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007BD4 File Offset: 0x00005DD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 923305, RefRangeEnd = 923307, XrefRangeStart = 922942, XrefRangeEnd = 923305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDebug()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_RegisterDebug_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007C18 File Offset: 0x00005E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 923322, RefRangeEnd = 923323, XrefRangeStart = 923307, XrefRangeEnd = 923322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterDebug(bool destroyPanel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref destroyPanel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_UnregisterDebug_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007C6C File Offset: 0x00005E6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 923340, RefRangeEnd = 923341, XrefRangeStart = 923323, XrefRangeEnd = 923340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldCullCell(Vector3 cellPosition, Transform cameraTransform, Il2CppStructArray<Plane> frustumPlanes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cellPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cameraTransform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(frustumPlanes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_ShouldCullCell_Private_Boolean_Vector3_Transform_Il2CppStructArray_1_Plane_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007D00 File Offset: 0x00005F00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 923397, RefRangeEnd = 923398, XrefRangeStart = 923341, XrefRangeEnd = 923397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawProbeDebug(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_DrawProbeDebug_Private_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007D5C File Offset: 0x00005F5C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 923404, RefRangeEnd = 923408, XrefRangeStart = 923398, XrefRangeEnd = 923404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearDebugData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_ClearDebugData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007DA0 File Offset: 0x00005FA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 923519, RefRangeEnd = 923520, XrefRangeStart = 923408, XrefRangeEnd = 923519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateInstancedProbes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_CreateInstancedProbes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00007DE4 File Offset: 0x00005FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnClearLightingdata()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr_OnClearLightingdata_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00007E28 File Offset: 0x00006028
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__119_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_0_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00007E78 File Offset: 0x00006078
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_1(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_1_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00007ECC File Offset: 0x000060CC
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__119_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_2_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00007F1C File Offset: 0x0000611C
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_3(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_3_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00007F70 File Offset: 0x00006170
		[CallerCount(0)]
		public unsafe float _RegisterDebug_b__119_4()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_4_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00007FC0 File Offset: 0x000061C0
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_5(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_5_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00008014 File Offset: 0x00006214
		[CallerCount(0)]
		public unsafe bool _RegisterDebug_b__119_7()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_7_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00008064 File Offset: 0x00006264
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_8(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_8_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000080B8 File Offset: 0x000062B8
		[CallerCount(0)]
		public unsafe int _RegisterDebug_b__119_9()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_9_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00008108 File Offset: 0x00006308
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_10(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_10_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000815C File Offset: 0x0000635C
		[CallerCount(0)]
		public unsafe int _RegisterDebug_b__119_11()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_11_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000081AC File Offset: 0x000063AC
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_12(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_12_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00008200 File Offset: 0x00006400
		[CallerCount(0)]
		public unsafe float _RegisterDebug_b__119_13()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_13_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00008250 File Offset: 0x00006450
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_14(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_14_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000082A4 File Offset: 0x000064A4
		[CallerCount(0)]
		public unsafe float _RegisterDebug_b__119_17()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_17_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000082F4 File Offset: 0x000064F4
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_18(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_18_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00008348 File Offset: 0x00006548
		[CallerCount(0)]
		public unsafe float _RegisterDebug_b__119_19()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_19_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008398 File Offset: 0x00006598
		[CallerCount(0)]
		public unsafe void _RegisterDebug_b__119_20(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_20_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000083EC File Offset: 0x000065EC
		[CallerCount(0)]
		public unsafe int _RegisterDebug_b__119_22()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_22_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000843C File Offset: 0x0000663C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 923520, XrefRangeEnd = 923527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RegisterDebug_b__119_23(int v)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_23_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00008490 File Offset: 0x00006690
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeReferenceVolume()
		{
			Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeReferenceVolume");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr);
			ProbeReferenceVolume.NativeFieldInfoPtr_kProbeIndexPoolAllocationSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "kProbeIndexPoolAllocationSize");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_IsInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_IsInitialized");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_ID");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_Transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_Transform");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_MaxSubdivision = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_MaxSubdivision");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_Pool");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_Index");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CellIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CellIndices");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_TmpSrcChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_TmpSrcChunks");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_PositionOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_PositionOffsets");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_Registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_Registry");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CurrGlobalBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CurrGlobalBounds");
			ProbeReferenceVolume.NativeFieldInfoPtr_cells = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "cells");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_ChunkInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_ChunkInfo");
			ProbeReferenceVolume.NativeFieldInfoPtr_sceneData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "sceneData");
			ProbeReferenceVolume.NativeFieldInfoPtr_retrieveExtraDataAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "retrieveExtraDataAction");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_BricksLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_BricksLoaded");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CellToBricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CellToBricks");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_BricksToCellUpdateInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_BricksToCellUpdateInfo");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingAssetsToBeLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_PendingAssetsToBeLoaded");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingAssetsToBeUnloaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_PendingAssetsToBeUnloaded");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_ActiveAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_ActiveAssets");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CellsToBeLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CellsToBeLoaded");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CellRefCounting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CellRefCounting");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_NeedLoadAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_NeedLoadAsset");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_ProbeReferenceVolumeInit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_ProbeReferenceVolumeInit");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_EnabledBySRP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_EnabledBySRP");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingInitInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_PendingInitInfo");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_NeedsIndexRebuild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_NeedsIndexRebuild");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_HasChangedIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_HasChangedIndex");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CBShaderID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CBShaderID");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_NumberOfCellsLoadedPerFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_NumberOfCellsLoadedPerFrame");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_MemoryBudget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_MemoryBudget");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_SHBands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_SHBands");
			ProbeReferenceVolume.NativeFieldInfoPtr_clearAssetsOnVolumeClear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "clearAssetsOnVolumeClear");
			ProbeReferenceVolume.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "_instance");
			ProbeReferenceVolume.NativeFieldInfoPtr_kProbesPerBatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "kProbesPerBatch");
			ProbeReferenceVolume.NativeFieldInfoPtr_field_Private_ProbeVolumeDebug_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "<debugDisplay>k__BackingField");
			ProbeReferenceVolume.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "<subdivisionDebugColors>k__BackingField");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_DebugItems");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_DebugMesh");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_DebugMaterial");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_CellDebugData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_CellDebugData");
			ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugFrustumPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "m_DebugFrustumPlanes");
			ProbeReferenceVolume.NativeFieldInfoPtr_dilationValidtyThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "dilationValidtyThreshold");
			ProbeReferenceVolume.NativeFieldInfoPtr_realtimeSubdivisionInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "realtimeSubdivisionInfo");
			ProbeReferenceVolume.NativeMethodInfoPtr_InvalidateAllCellRefs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663385);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663386);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_enabledBySRP_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663387);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_shBands_Public_get_ProbeVolumeSHBands_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663388);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_memoryBudget_Public_get_ProbeVolumeTextureMemoryBudget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663389);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_instance_Public_Static_get_ProbeReferenceVolume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663390);
			ProbeReferenceVolume.NativeMethodInfoPtr_SetNumberOfCellsLoadedPerFrame_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663391);
			ProbeReferenceVolume.NativeMethodInfoPtr_Initialize_Public_Void_byref_ProbeVolumeSystemParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663392);
			ProbeReferenceVolume.NativeMethodInfoPtr_SetEnableStateFromSRP_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663393);
			ProbeReferenceVolume.NativeMethodInfoPtr_ForceSHBand_Internal_Void_ProbeVolumeSHBands_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663394);
			ProbeReferenceVolume.NativeMethodInfoPtr_Cleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663395);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetVideoMemoryCost_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663396);
			ProbeReferenceVolume.NativeMethodInfoPtr_RemoveCell_Private_Void_Cell_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663397);
			ProbeReferenceVolume.NativeMethodInfoPtr_AddCell_Private_Void_Cell_List_1_BrickChunkAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663398);
			ProbeReferenceVolume.NativeMethodInfoPtr_CheckCompatibilityWithCollection_Private_Boolean_ProbeVolumeAsset_Dictionary_2_String_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663399);
			ProbeReferenceVolume.NativeMethodInfoPtr_AddPendingAssetLoading_Internal_Void_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663400);
			ProbeReferenceVolume.NativeMethodInfoPtr_AddPendingAssetRemoval_Internal_Void_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663401);
			ProbeReferenceVolume.NativeMethodInfoPtr_RemovePendingAsset_Internal_Void_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663402);
			ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingIndexChangeAndInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663403);
			ProbeReferenceVolume.NativeMethodInfoPtr_SetMinBrickAndMaxSubdiv_Internal_Void_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663404);
			ProbeReferenceVolume.NativeMethodInfoPtr_LoadAsset_Private_Void_ProbeVolumeAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663405);
			ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingLoading_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663406);
			ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingDeletion_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663407);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetNumberOfBricksAtSubdiv_Private_Int32_Cell_byref_Vector3Int_byref_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663408);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetCellIndexUpdate_Private_Boolean_Cell_byref_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663409);
			ProbeReferenceVolume.NativeMethodInfoPtr_LoadPendingCells_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663410);
			ProbeReferenceVolume.NativeMethodInfoPtr_PerformPendingOperations_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663411);
			ProbeReferenceVolume.NativeMethodInfoPtr_InitProbeReferenceVolume_Private_Void_Int32_ProbeVolumeTextureMemoryBudget_ProbeVolumeSHBands_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663412);
			ProbeReferenceVolume.NativeMethodInfoPtr_SortPendingCells_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663413);
			ProbeReferenceVolume.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663414);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetRuntimeResources_Public_RuntimeResources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663415);
			ProbeReferenceVolume.NativeMethodInfoPtr_SetTRS_Internal_Void_Vector3_Quaternion_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663416);
			ProbeReferenceVolume.NativeMethodInfoPtr_SetMaxSubdivision_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663417);
			ProbeReferenceVolume.NativeMethodInfoPtr_CellSize_Internal_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663418);
			ProbeReferenceVolume.NativeMethodInfoPtr_BrickSize_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663419);
			ProbeReferenceVolume.NativeMethodInfoPtr_MinBrickSize_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663420);
			ProbeReferenceVolume.NativeMethodInfoPtr_MaxBrickSize_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663421);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetRefSpaceToWS_Internal_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663422);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetTransform_Internal_RefVolTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663423);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetMaxSubdivision_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663424);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetMaxSubdivision_Internal_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663425);
			ProbeReferenceVolume.NativeMethodInfoPtr_GetDistanceBetweenProbes_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663426);
			ProbeReferenceVolume.NativeMethodInfoPtr_MinDistanceBetweenProbes_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663427);
			ProbeReferenceVolume.NativeMethodInfoPtr_DataHasBeenLoaded_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663428);
			ProbeReferenceVolume.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663429);
			ProbeReferenceVolume.NativeMethodInfoPtr_AddBricks_Private_RegId_List_1_Brick_DataLocation_CellIndexUpdateInfo_byref_List_1_BrickChunkAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663430);
			ProbeReferenceVolume.NativeMethodInfoPtr_ReleaseBricks_Private_Void_RegId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663431);
			ProbeReferenceVolume.NativeMethodInfoPtr_UpdateConstantBuffer_Public_Void_CommandBuffer_ProbeVolumeShadingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663432);
			ProbeReferenceVolume.NativeMethodInfoPtr_CleanupLoadedData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663433);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_debugDisplay_Internal_get_ProbeVolumeDebug_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663434);
			ProbeReferenceVolume.NativeMethodInfoPtr_get_subdivisionDebugColors_Public_get_Il2CppStructArray_1_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663435);
			ProbeReferenceVolume.NativeMethodInfoPtr_RenderDebug_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663436);
			ProbeReferenceVolume.NativeMethodInfoPtr_InitializeDebug_Private_Void_Mesh_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663437);
			ProbeReferenceVolume.NativeMethodInfoPtr_CleanupDebug_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663438);
			ProbeReferenceVolume.NativeMethodInfoPtr_RefreshDebug_Private_Void_Field_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663439);
			ProbeReferenceVolume.NativeMethodInfoPtr_DebugCellIndexChanged_Private_Void_Field_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663440);
			ProbeReferenceVolume.NativeMethodInfoPtr_RegisterDebug_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663441);
			ProbeReferenceVolume.NativeMethodInfoPtr_UnregisterDebug_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663442);
			ProbeReferenceVolume.NativeMethodInfoPtr_ShouldCullCell_Private_Boolean_Vector3_Transform_Il2CppStructArray_1_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663443);
			ProbeReferenceVolume.NativeMethodInfoPtr_DrawProbeDebug_Private_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663444);
			ProbeReferenceVolume.NativeMethodInfoPtr_ClearDebugData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663445);
			ProbeReferenceVolume.NativeMethodInfoPtr_CreateInstancedProbes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663446);
			ProbeReferenceVolume.NativeMethodInfoPtr_OnClearLightingdata_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663447);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_0_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663449);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_1_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663450);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_2_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663451);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_3_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663452);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_4_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663453);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_5_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663454);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_7_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663455);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_8_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663456);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_9_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663457);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_10_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663458);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_11_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663459);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_12_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663460);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_13_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663461);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_14_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663462);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_17_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663463);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_18_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663464);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_19_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663465);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_20_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663466);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_22_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663467);
			ProbeReferenceVolume.NativeMethodInfoPtr__RegisterDebug_b__119_23_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, 100663468);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProbeReferenceVolume(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00008ED4 File Offset: 0x000070D4
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00008EF2 File Offset: 0x000070F2
		public unsafe static int kProbeIndexPoolAllocationSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.NativeFieldInfoPtr_kProbeIndexPoolAllocationSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.NativeFieldInfoPtr_kProbeIndexPoolAllocationSize, (void*)(&value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00008F04 File Offset: 0x00007104
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00008F2C File Offset: 0x0000712C
		public unsafe bool m_IsInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_IsInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_IsInitialized)) = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00008F50 File Offset: 0x00007150
		// (set) Token: 0x06000161 RID: 353 RVA: 0x00008F78 File Offset: 0x00007178
		public unsafe int m_ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ID)) = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00008F9C File Offset: 0x0000719C
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00008FC4 File Offset: 0x000071C4
		public unsafe ProbeReferenceVolume.RefVolTransform m_Transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Transform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Transform)) = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00008FE8 File Offset: 0x000071E8
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00009010 File Offset: 0x00007210
		public unsafe int m_MaxSubdivision
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_MaxSubdivision);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_MaxSubdivision)) = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00009034 File Offset: 0x00007234
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00009068 File Offset: 0x00007268
		public unsafe ProbeBrickPool m_Pool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Pool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeBrickPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Pool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00009090 File Offset: 0x00007290
		// (set) Token: 0x06000169 RID: 361 RVA: 0x000090C4 File Offset: 0x000072C4
		public unsafe ProbeBrickIndex m_Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Index);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeBrickIndex>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Index), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000090EC File Offset: 0x000072EC
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00009120 File Offset: 0x00007320
		public unsafe ProbeCellIndices m_CellIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeCellIndices>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00009148 File Offset: 0x00007348
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0000917C File Offset: 0x0000737C
		public unsafe List<ProbeBrickPool.BrickChunkAlloc> m_TmpSrcChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_TmpSrcChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeBrickPool.BrickChunkAlloc>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_TmpSrcChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600016E RID: 366 RVA: 0x000091A4 File Offset: 0x000073A4
		// (set) Token: 0x0600016F RID: 367 RVA: 0x000091D8 File Offset: 0x000073D8
		public unsafe Il2CppStructArray<float> m_PositionOffsets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PositionOffsets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PositionOffsets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00009200 File Offset: 0x00007400
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00009234 File Offset: 0x00007434
		public unsafe Dictionary<ProbeReferenceVolume.RegId, List<ProbeBrickPool.BrickChunkAlloc>> m_Registry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Registry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ProbeReferenceVolume.RegId, List<ProbeBrickPool.BrickChunkAlloc>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_Registry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000925C File Offset: 0x0000745C
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00009284 File Offset: 0x00007484
		public unsafe Bounds m_CurrGlobalBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CurrGlobalBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CurrGlobalBounds)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000092A8 File Offset: 0x000074A8
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000092DC File Offset: 0x000074DC
		public unsafe Dictionary<int, ProbeReferenceVolume.Cell> cells
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_cells);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ProbeReferenceVolume.Cell>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_cells), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00009304 File Offset: 0x00007504
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00009338 File Offset: 0x00007538
		public unsafe Dictionary<int, ProbeReferenceVolume.CellChunkInfo> m_ChunkInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ChunkInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, ProbeReferenceVolume.CellChunkInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ChunkInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00009360 File Offset: 0x00007560
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00009394 File Offset: 0x00007594
		public unsafe ProbeVolumeSceneData sceneData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_sceneData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeVolumeSceneData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_sceneData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000093BC File Offset: 0x000075BC
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000093F0 File Offset: 0x000075F0
		public unsafe Action<ProbeReferenceVolume.ExtraDataActionInput> retrieveExtraDataAction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_retrieveExtraDataAction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ProbeReferenceVolume.ExtraDataActionInput>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_retrieveExtraDataAction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00009418 File Offset: 0x00007618
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00009440 File Offset: 0x00007640
		public unsafe bool m_BricksLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_BricksLoaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_BricksLoaded)) = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00009464 File Offset: 0x00007664
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00009498 File Offset: 0x00007698
		public unsafe Dictionary<ProbeReferenceVolume.Cell, ProbeReferenceVolume.RegId> m_CellToBricks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellToBricks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ProbeReferenceVolume.Cell, ProbeReferenceVolume.RegId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellToBricks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000180 RID: 384 RVA: 0x000094C0 File Offset: 0x000076C0
		// (set) Token: 0x06000181 RID: 385 RVA: 0x000094F4 File Offset: 0x000076F4
		public unsafe Dictionary<ProbeReferenceVolume.RegId, ProbeBrickIndex.CellIndexUpdateInfo> m_BricksToCellUpdateInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_BricksToCellUpdateInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ProbeReferenceVolume.RegId, ProbeBrickIndex.CellIndexUpdateInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_BricksToCellUpdateInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000951C File Offset: 0x0000771C
		// (set) Token: 0x06000183 RID: 387 RVA: 0x00009550 File Offset: 0x00007750
		public unsafe Dictionary<string, ProbeVolumeAsset> m_PendingAssetsToBeLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingAssetsToBeLoaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ProbeVolumeAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingAssetsToBeLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00009578 File Offset: 0x00007778
		// (set) Token: 0x06000185 RID: 389 RVA: 0x000095AC File Offset: 0x000077AC
		public unsafe Dictionary<string, ProbeVolumeAsset> m_PendingAssetsToBeUnloaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingAssetsToBeUnloaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ProbeVolumeAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingAssetsToBeUnloaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000095D4 File Offset: 0x000077D4
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00009608 File Offset: 0x00007808
		public unsafe Dictionary<string, ProbeVolumeAsset> m_ActiveAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ActiveAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ProbeVolumeAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ActiveAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00009630 File Offset: 0x00007830
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00009664 File Offset: 0x00007864
		public unsafe List<ProbeReferenceVolume.CellSortInfo> m_CellsToBeLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellsToBeLoaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeReferenceVolume.CellSortInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellsToBeLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000968C File Offset: 0x0000788C
		// (set) Token: 0x0600018B RID: 395 RVA: 0x000096C0 File Offset: 0x000078C0
		public unsafe Dictionary<int, int> m_CellRefCounting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellRefCounting);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellRefCounting), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000096E8 File Offset: 0x000078E8
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00009710 File Offset: 0x00007910
		public unsafe bool m_NeedLoadAsset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_NeedLoadAsset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_NeedLoadAsset)) = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00009734 File Offset: 0x00007934
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000975C File Offset: 0x0000795C
		public unsafe bool m_ProbeReferenceVolumeInit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ProbeReferenceVolumeInit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_ProbeReferenceVolumeInit)) = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000190 RID: 400 RVA: 0x00009780 File Offset: 0x00007980
		// (set) Token: 0x06000191 RID: 401 RVA: 0x000097A8 File Offset: 0x000079A8
		public unsafe bool m_EnabledBySRP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_EnabledBySRP);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_EnabledBySRP)) = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000192 RID: 402 RVA: 0x000097CC File Offset: 0x000079CC
		// (set) Token: 0x06000193 RID: 403 RVA: 0x000097F4 File Offset: 0x000079F4
		public unsafe ProbeReferenceVolume.InitInfo m_PendingInitInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingInitInfo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_PendingInitInfo)) = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00009818 File Offset: 0x00007A18
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00009840 File Offset: 0x00007A40
		public unsafe bool m_NeedsIndexRebuild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_NeedsIndexRebuild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_NeedsIndexRebuild)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00009864 File Offset: 0x00007A64
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0000988C File Offset: 0x00007A8C
		public unsafe bool m_HasChangedIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_HasChangedIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_HasChangedIndex)) = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000098B0 File Offset: 0x00007AB0
		// (set) Token: 0x06000199 RID: 409 RVA: 0x000098D8 File Offset: 0x00007AD8
		public unsafe int m_CBShaderID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CBShaderID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CBShaderID)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000098FC File Offset: 0x00007AFC
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00009924 File Offset: 0x00007B24
		public unsafe int m_NumberOfCellsLoadedPerFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_NumberOfCellsLoadedPerFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_NumberOfCellsLoadedPerFrame)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00009948 File Offset: 0x00007B48
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00009970 File Offset: 0x00007B70
		public unsafe ProbeVolumeTextureMemoryBudget m_MemoryBudget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_MemoryBudget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_MemoryBudget)) = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00009994 File Offset: 0x00007B94
		// (set) Token: 0x0600019F RID: 415 RVA: 0x000099BC File Offset: 0x00007BBC
		public unsafe ProbeVolumeSHBands m_SHBands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_SHBands);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_SHBands)) = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000099E0 File Offset: 0x00007BE0
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00009A08 File Offset: 0x00007C08
		public unsafe bool clearAssetsOnVolumeClear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_clearAssetsOnVolumeClear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_clearAssetsOnVolumeClear)) = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00009A2C File Offset: 0x00007C2C
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00009A57 File Offset: 0x00007C57
		public unsafe static ProbeReferenceVolume _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeReferenceVolume>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00009A6C File Offset: 0x00007C6C
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00009A8A File Offset: 0x00007C8A
		public unsafe static int kProbesPerBatch
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.NativeFieldInfoPtr_kProbesPerBatch, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.NativeFieldInfoPtr_kProbesPerBatch, (void*)(&value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00009A9C File Offset: 0x00007C9C
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00009AD0 File Offset: 0x00007CD0
		public unsafe ProbeVolumeDebug field_Private_ProbeVolumeDebug_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_field_Private_ProbeVolumeDebug_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeVolumeDebug>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_field_Private_ProbeVolumeDebug_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00009AF8 File Offset: 0x00007CF8
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00009B2C File Offset: 0x00007D2C
		public unsafe Il2CppStructArray<Color> field_Private_Il2CppStructArray_1_Color_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Color>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00009B54 File Offset: 0x00007D54
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00009B88 File Offset: 0x00007D88
		public unsafe Il2CppReferenceArray<DebugUI.Widget> m_DebugItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugUI.Widget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00009BB0 File Offset: 0x00007DB0
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00009BE4 File Offset: 0x00007DE4
		public unsafe Mesh m_DebugMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00009C0C File Offset: 0x00007E0C
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00009C40 File Offset: 0x00007E40
		public unsafe Material m_DebugMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00009C68 File Offset: 0x00007E68
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00009C9C File Offset: 0x00007E9C
		public unsafe List<ProbeReferenceVolume.CellInstancedDebugProbes> m_CellDebugData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellDebugData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeReferenceVolume.CellInstancedDebugProbes>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_CellDebugData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00009CC4 File Offset: 0x00007EC4
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00009CF8 File Offset: 0x00007EF8
		public unsafe Il2CppStructArray<Plane> m_DebugFrustumPlanes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugFrustumPlanes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Plane>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_m_DebugFrustumPlanes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00009D20 File Offset: 0x00007F20
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00009D48 File Offset: 0x00007F48
		public unsafe float dilationValidtyThreshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_dilationValidtyThreshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_dilationValidtyThreshold)) = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009D6C File Offset: 0x00007F6C
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x00009DA0 File Offset: 0x00007FA0
		public unsafe Dictionary<ProbeReferenceVolume.Volume, List<ProbeBrickIndex.Brick>> realtimeSubdivisionInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_realtimeSubdivisionInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ProbeReferenceVolume.Volume, List<ProbeBrickIndex.Brick>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.NativeFieldInfoPtr_realtimeSubdivisionInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeFieldInfoPtr_kProbeIndexPoolAllocationSize;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr_m_IsInitialized;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeFieldInfoPtr_m_ID;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr_m_Transform;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxSubdivision;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_m_Index;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_m_CellIndices;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_m_TmpSrcChunks;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_m_PositionOffsets;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_m_Registry;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrGlobalBounds;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr_cells;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_m_ChunkInfo;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_sceneData;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_retrieveExtraDataAction;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_m_BricksLoaded;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr_m_CellToBricks;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr_m_BricksToCellUpdateInfo;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingAssetsToBeLoaded;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingAssetsToBeUnloaded;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveAssets;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeFieldInfoPtr_m_CellsToBeLoaded;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeFieldInfoPtr_m_CellRefCounting;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr_m_NeedLoadAsset;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeFieldInfoPtr_m_ProbeReferenceVolumeInit;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeFieldInfoPtr_m_EnabledBySRP;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingInitInfo;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeFieldInfoPtr_m_NeedsIndexRebuild;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeFieldInfoPtr_m_HasChangedIndex;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeFieldInfoPtr_m_CBShaderID;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeFieldInfoPtr_m_NumberOfCellsLoadedPerFrame;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeFieldInfoPtr_m_MemoryBudget;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeFieldInfoPtr_m_SHBands;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeFieldInfoPtr_clearAssetsOnVolumeClear;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeFieldInfoPtr_kProbesPerBatch;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProbeVolumeDebug_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Color_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugItems;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugMesh;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugMaterial;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeFieldInfoPtr_m_CellDebugData;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugFrustumPlanes;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeFieldInfoPtr_dilationValidtyThreshold;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeFieldInfoPtr_realtimeSubdivisionInfo;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_InvalidateAllCellRefs_Private_Void_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_get_isInitialized_Internal_get_Boolean_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_get_enabledBySRP_Internal_get_Boolean_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_get_shBands_Public_get_ProbeVolumeSHBands_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_get_memoryBudget_Public_get_ProbeVolumeTextureMemoryBudget_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_ProbeReferenceVolume_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_SetNumberOfCellsLoadedPerFrame_Public_Void_Int32_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_byref_ProbeVolumeSystemParameters_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_SetEnableStateFromSRP_Public_Void_Boolean_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_ForceSHBand_Internal_Void_ProbeVolumeSHBands_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Void_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoMemoryCost_Public_Int32_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCell_Private_Void_Cell_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_AddCell_Private_Void_Cell_List_1_BrickChunkAlloc_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_CheckCompatibilityWithCollection_Private_Boolean_ProbeVolumeAsset_Dictionary_2_String_ProbeVolumeAsset_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_AddPendingAssetLoading_Internal_Void_ProbeVolumeAsset_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_AddPendingAssetRemoval_Internal_Void_ProbeVolumeAsset_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_RemovePendingAsset_Internal_Void_ProbeVolumeAsset_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_PerformPendingIndexChangeAndInit_Private_Void_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_SetMinBrickAndMaxSubdiv_Internal_Void_Single_Int32_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_LoadAsset_Private_Void_ProbeVolumeAsset_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_PerformPendingLoading_Private_Void_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_PerformPendingDeletion_Private_Void_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_GetNumberOfBricksAtSubdiv_Private_Int32_Cell_byref_Vector3Int_byref_Vector3Int_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_GetCellIndexUpdate_Private_Boolean_Cell_byref_CellIndexUpdateInfo_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_LoadPendingCells_Private_Void_Boolean_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_PerformPendingOperations_Public_Void_Boolean_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_InitProbeReferenceVolume_Private_Void_Int32_ProbeVolumeTextureMemoryBudget_ProbeVolumeSHBands_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_SortPendingCells_Public_Void_Vector3_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeResources_Public_RuntimeResources_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_SetTRS_Internal_Void_Vector3_Quaternion_Single_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_SetMaxSubdivision_Internal_Void_Int32_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_CellSize_Internal_Static_Int32_Int32_0;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeMethodInfoPtr_BrickSize_Internal_Single_Int32_0;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeMethodInfoPtr_MinBrickSize_Internal_Single_0;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeMethodInfoPtr_MaxBrickSize_Internal_Single_0;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_GetRefSpaceToWS_Internal_Matrix4x4_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr_GetTransform_Internal_RefVolTransform_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxSubdivision_Internal_Int32_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxSubdivision_Internal_Int32_Single_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_GetDistanceBetweenProbes_Internal_Single_Int32_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_MinDistanceBetweenProbes_Internal_Single_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_DataHasBeenLoaded_Public_Boolean_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_AddBricks_Private_RegId_List_1_Brick_DataLocation_CellIndexUpdateInfo_byref_List_1_BrickChunkAlloc_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseBricks_Private_Void_RegId_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_UpdateConstantBuffer_Public_Void_CommandBuffer_ProbeVolumeShadingParameters_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_CleanupLoadedData_Private_Void_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_get_debugDisplay_Internal_get_ProbeVolumeDebug_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_get_subdivisionDebugColors_Public_get_Il2CppStructArray_1_Color_0;

		// Token: 0x04000135 RID: 309
		private static readonly IntPtr NativeMethodInfoPtr_RenderDebug_Public_Void_Camera_0;

		// Token: 0x04000136 RID: 310
		private static readonly IntPtr NativeMethodInfoPtr_InitializeDebug_Private_Void_Mesh_Shader_0;

		// Token: 0x04000137 RID: 311
		private static readonly IntPtr NativeMethodInfoPtr_CleanupDebug_Private_Void_0;

		// Token: 0x04000138 RID: 312
		private static readonly IntPtr NativeMethodInfoPtr_RefreshDebug_Private_Void_Field_1_T_T_0;

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeMethodInfoPtr_DebugCellIndexChanged_Private_Void_Field_1_T_T_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDebug_Private_Void_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterDebug_Private_Void_Boolean_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeMethodInfoPtr_ShouldCullCell_Private_Boolean_Vector3_Transform_Il2CppStructArray_1_Plane_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeMethodInfoPtr_DrawProbeDebug_Private_Void_Camera_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeMethodInfoPtr_ClearDebugData_Private_Void_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeMethodInfoPtr_CreateInstancedProbes_Private_Void_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeMethodInfoPtr_OnClearLightingdata_Private_Void_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_0_Private_Boolean_0;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_1_Private_Void_Boolean_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_2_Private_Boolean_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_3_Private_Void_Boolean_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_4_Private_Single_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_5_Private_Void_Single_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_7_Private_Boolean_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_8_Private_Void_Boolean_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_9_Private_Int32_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_10_Private_Void_Int32_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_11_Private_Int32_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_12_Private_Void_Int32_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_13_Private_Single_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_14_Private_Void_Single_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_17_Private_Single_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_18_Private_Void_Single_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_19_Private_Single_0;

		// Token: 0x04000152 RID: 338
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_20_Private_Void_Single_0;

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_22_Private_Int32_0;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_23_Private_Void_Int32_0;

		// Token: 0x0200001A RID: 26
		[Serializable]
		public class Cell : Object
		{
			// Token: 0x060001B8 RID: 440 RVA: 0x00009DC8 File Offset: 0x00007FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922085, XrefRangeEnd = 922086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Cell()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Cell.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x00009E14 File Offset: 0x00008014
			// Note: this type is marked as 'beforefieldinit'.
			static Cell()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "Cell");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr);
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "index");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "position");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_bricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "bricks");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_probePositions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "probePositions");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_sh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "sh");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_validity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "validity");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_minSubdiv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "minSubdiv");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_flatIdxInCellIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "flatIdxInCellIndices");
				ProbeReferenceVolume.Cell.NativeFieldInfoPtr_loaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, "loaded");
				ProbeReferenceVolume.Cell.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Cell>.NativeClassPtr, 100663469);
			}

			// Token: 0x060001BA RID: 442 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public Cell(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x060001BB RID: 443 RVA: 0x00009F08 File Offset: 0x00008108
			// (set) Token: 0x060001BC RID: 444 RVA: 0x00009F30 File Offset: 0x00008130
			public unsafe int index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_index)) = value;
				}
			}

			// Token: 0x17000083 RID: 131
			// (get) Token: 0x060001BD RID: 445 RVA: 0x00009F54 File Offset: 0x00008154
			// (set) Token: 0x060001BE RID: 446 RVA: 0x00009F7C File Offset: 0x0000817C
			public unsafe Vector3Int position
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_position);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_position)) = value;
				}
			}

			// Token: 0x17000084 RID: 132
			// (get) Token: 0x060001BF RID: 447 RVA: 0x00009FA0 File Offset: 0x000081A0
			// (set) Token: 0x060001C0 RID: 448 RVA: 0x00009FD4 File Offset: 0x000081D4
			public unsafe List<ProbeBrickIndex.Brick> bricks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_bricks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeBrickIndex.Brick>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_bricks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000085 RID: 133
			// (get) Token: 0x060001C1 RID: 449 RVA: 0x00009FFC File Offset: 0x000081FC
			// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000A030 File Offset: 0x00008230
			public unsafe Il2CppStructArray<Vector3> probePositions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_probePositions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_probePositions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000086 RID: 134
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000A058 File Offset: 0x00008258
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000A08C File Offset: 0x0000828C
			public unsafe Il2CppStructArray<SphericalHarmonicsL2> sh
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_sh);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<SphericalHarmonicsL2>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_sh), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000087 RID: 135
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000A0B4 File Offset: 0x000082B4
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000A0E8 File Offset: 0x000082E8
			public unsafe Il2CppStructArray<float> validity
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_validity);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_validity), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000088 RID: 136
			// (get) Token: 0x060001C7 RID: 455 RVA: 0x0000A110 File Offset: 0x00008310
			// (set) Token: 0x060001C8 RID: 456 RVA: 0x0000A138 File Offset: 0x00008338
			public unsafe int minSubdiv
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_minSubdiv);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_minSubdiv)) = value;
				}
			}

			// Token: 0x17000089 RID: 137
			// (get) Token: 0x060001C9 RID: 457 RVA: 0x0000A15C File Offset: 0x0000835C
			// (set) Token: 0x060001CA RID: 458 RVA: 0x0000A184 File Offset: 0x00008384
			public unsafe int flatIdxInCellIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_flatIdxInCellIndices);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_flatIdxInCellIndices)) = value;
				}
			}

			// Token: 0x1700008A RID: 138
			// (get) Token: 0x060001CB RID: 459 RVA: 0x0000A1A8 File Offset: 0x000083A8
			// (set) Token: 0x060001CC RID: 460 RVA: 0x0000A1D0 File Offset: 0x000083D0
			public unsafe bool loaded
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_loaded);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.Cell.NativeFieldInfoPtr_loaded)) = value;
				}
			}

			// Token: 0x04000155 RID: 341
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000156 RID: 342
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x04000157 RID: 343
			private static readonly IntPtr NativeFieldInfoPtr_bricks;

			// Token: 0x04000158 RID: 344
			private static readonly IntPtr NativeFieldInfoPtr_probePositions;

			// Token: 0x04000159 RID: 345
			private static readonly IntPtr NativeFieldInfoPtr_sh;

			// Token: 0x0400015A RID: 346
			private static readonly IntPtr NativeFieldInfoPtr_validity;

			// Token: 0x0400015B RID: 347
			private static readonly IntPtr NativeFieldInfoPtr_minSubdiv;

			// Token: 0x0400015C RID: 348
			private static readonly IntPtr NativeFieldInfoPtr_flatIdxInCellIndices;

			// Token: 0x0400015D RID: 349
			private static readonly IntPtr NativeFieldInfoPtr_loaded;

			// Token: 0x0400015E RID: 350
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001B RID: 27
		public class CellChunkInfo : Object
		{
			// Token: 0x060001CD RID: 461 RVA: 0x0000A1F4 File Offset: 0x000083F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CellChunkInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume.CellChunkInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.CellChunkInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001CE RID: 462 RVA: 0x0000A240 File Offset: 0x00008440
			// Note: this type is marked as 'beforefieldinit'.
			static CellChunkInfo()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.CellChunkInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "CellChunkInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.CellChunkInfo>.NativeClassPtr);
				ProbeReferenceVolume.CellChunkInfo.NativeFieldInfoPtr_chunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellChunkInfo>.NativeClassPtr, "chunks");
				ProbeReferenceVolume.CellChunkInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.CellChunkInfo>.NativeClassPtr, 100663470);
			}

			// Token: 0x060001CF RID: 463 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public CellChunkInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700008B RID: 139
			// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000A294 File Offset: 0x00008494
			// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000A2C8 File Offset: 0x000084C8
			public unsafe List<ProbeBrickPool.BrickChunkAlloc> chunks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellChunkInfo.NativeFieldInfoPtr_chunks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeBrickPool.BrickChunkAlloc>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellChunkInfo.NativeFieldInfoPtr_chunks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400015F RID: 351
			private static readonly IntPtr NativeFieldInfoPtr_chunks;

			// Token: 0x04000160 RID: 352
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001C RID: 28
		public class CellSortInfo : Object
		{
			// Token: 0x060001D2 RID: 466 RVA: 0x0000A2F0 File Offset: 0x000084F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922086, XrefRangeEnd = 922088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int CompareTo(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.CellSortInfo.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001D3 RID: 467 RVA: 0x0000A358 File Offset: 0x00008558
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CellSortInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.CellSortInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001D4 RID: 468 RVA: 0x0000A3A4 File Offset: 0x000085A4
			// Note: this type is marked as 'beforefieldinit'.
			static CellSortInfo()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "CellSortInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr);
				ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_sourceAsset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr, "sourceAsset");
				ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_cell = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr, "cell");
				ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_distanceToCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr, "distanceToCamera");
				ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr, "position");
				ProbeReferenceVolume.CellSortInfo.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr, 100663471);
				ProbeReferenceVolume.CellSortInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.CellSortInfo>.NativeClassPtr, 100663472);
			}

			// Token: 0x060001D5 RID: 469 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public CellSortInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700008C RID: 140
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000A448 File Offset: 0x00008648
			// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000A471 File Offset: 0x00008671
			public unsafe string sourceAsset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_sourceAsset);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_sourceAsset), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700008D RID: 141
			// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000A498 File Offset: 0x00008698
			// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000A4CC File Offset: 0x000086CC
			public unsafe ProbeReferenceVolume.Cell cell
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_cell);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeReferenceVolume.Cell>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_cell), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700008E RID: 142
			// (get) Token: 0x060001DA RID: 474 RVA: 0x0000A4F4 File Offset: 0x000086F4
			// (set) Token: 0x060001DB RID: 475 RVA: 0x0000A51C File Offset: 0x0000871C
			public unsafe float distanceToCamera
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_distanceToCamera);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_distanceToCamera)) = value;
				}
			}

			// Token: 0x1700008F RID: 143
			// (get) Token: 0x060001DC RID: 476 RVA: 0x0000A540 File Offset: 0x00008740
			// (set) Token: 0x060001DD RID: 477 RVA: 0x0000A568 File Offset: 0x00008768
			public unsafe Vector3 position
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_position);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellSortInfo.NativeFieldInfoPtr_position)) = value;
				}
			}

			// Token: 0x04000161 RID: 353
			private static readonly IntPtr NativeFieldInfoPtr_sourceAsset;

			// Token: 0x04000162 RID: 354
			private static readonly IntPtr NativeFieldInfoPtr_cell;

			// Token: 0x04000163 RID: 355
			private static readonly IntPtr NativeFieldInfoPtr_distanceToCamera;

			// Token: 0x04000164 RID: 356
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x04000165 RID: 357
			private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

			// Token: 0x04000166 RID: 358
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001D RID: 29
		[StructLayout(2)]
		public struct Volume
		{
			// Token: 0x060001DE RID: 478 RVA: 0x0000A58C File Offset: 0x0000878C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922088, XrefRangeEnd = 922092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Volume(Matrix4x4 trs, float maxSubdivision, float minSubdivision)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref trs;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSubdivision;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSubdivision;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr__ctor_Public_Void_Matrix4x4_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001DF RID: 479 RVA: 0x0000A5F8 File Offset: 0x000087F8
			[CallerCount(0)]
			public unsafe Volume(Vector3 corner, Vector3 X, Vector3 Y, Vector3 Z, float maxSubdivision = 1f, float minSubdivision = 0f)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref corner;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref X;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Y;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref Z;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSubdivision;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSubdivision;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Vector3_Vector3_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E0 RID: 480 RVA: 0x0000A69C File Offset: 0x0000889C
			[CallerCount(0)]
			public unsafe Volume(ProbeReferenceVolume.Volume copy)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref copy;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr__ctor_Public_Void_Volume_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E1 RID: 481 RVA: 0x0000A6E4 File Offset: 0x000088E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922092, XrefRangeEnd = 922093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Bounds CalculateAABB()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr_CalculateAABB_Public_Bounds_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060001E2 RID: 482 RVA: 0x0000A728 File Offset: 0x00008928
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922093, XrefRangeEnd = 922096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void CalculateCenterAndSize(out Vector3 center, out Vector3 size)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &center;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr_CalculateCenterAndSize_Public_Void_byref_Vector3_byref_Vector3_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001E3 RID: 483 RVA: 0x0000A784 File Offset: 0x00008984
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922096, XrefRangeEnd = 922100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Transform(Matrix4x4 trs)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref trs;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr_Transform_Public_Void_Matrix4x4_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001E4 RID: 484 RVA: 0x0000A7CC File Offset: 0x000089CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922100, XrefRangeEnd = 922128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060001E5 RID: 485 RVA: 0x0000A808 File Offset: 0x00008A08
			[CallerCount(0)]
			public unsafe bool Equals(ProbeReferenceVolume.Volume other)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref other;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.Volume.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Volume_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060001E6 RID: 486 RVA: 0x0000A85C File Offset: 0x00008A5C
			// Note: this type is marked as 'beforefieldinit'.
			static Volume()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "Volume");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr);
				ProbeReferenceVolume.Volume.NativeFieldInfoPtr_corner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, "corner");
				ProbeReferenceVolume.Volume.NativeFieldInfoPtr_X = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, "X");
				ProbeReferenceVolume.Volume.NativeFieldInfoPtr_Y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, "Y");
				ProbeReferenceVolume.Volume.NativeFieldInfoPtr_Z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, "Z");
				ProbeReferenceVolume.Volume.NativeFieldInfoPtr_maxSubdivisionMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, "maxSubdivisionMultiplier");
				ProbeReferenceVolume.Volume.NativeFieldInfoPtr_minSubdivisionMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, "minSubdivisionMultiplier");
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr__ctor_Public_Void_Matrix4x4_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663473);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Vector3_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663474);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr__ctor_Public_Void_Volume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663475);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr_CalculateAABB_Public_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663476);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr_CalculateCenterAndSize_Public_Void_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663477);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr_Transform_Public_Void_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663478);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663479);
				ProbeReferenceVolume.Volume.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Volume_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, 100663480);
			}

			// Token: 0x060001E7 RID: 487 RVA: 0x0000A99F File Offset: 0x00008B9F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeReferenceVolume.Volume>.NativeClassPtr, ref this));
			}

			// Token: 0x04000167 RID: 359
			private static readonly IntPtr NativeFieldInfoPtr_corner;

			// Token: 0x04000168 RID: 360
			private static readonly IntPtr NativeFieldInfoPtr_X;

			// Token: 0x04000169 RID: 361
			private static readonly IntPtr NativeFieldInfoPtr_Y;

			// Token: 0x0400016A RID: 362
			private static readonly IntPtr NativeFieldInfoPtr_Z;

			// Token: 0x0400016B RID: 363
			private static readonly IntPtr NativeFieldInfoPtr_maxSubdivisionMultiplier;

			// Token: 0x0400016C RID: 364
			private static readonly IntPtr NativeFieldInfoPtr_minSubdivisionMultiplier;

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Matrix4x4_Single_Single_0;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Vector3_Vector3_Vector3_Vector3_Single_Single_0;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Volume_0;

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeMethodInfoPtr_CalculateAABB_Public_Bounds_0;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeMethodInfoPtr_CalculateCenterAndSize_Public_Void_byref_Vector3_byref_Vector3_0;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeMethodInfoPtr_Transform_Public_Void_Matrix4x4_0;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Volume_0;

			// Token: 0x04000175 RID: 373
			[FieldOffset(0)]
			public Vector3 corner;

			// Token: 0x04000176 RID: 374
			[FieldOffset(12)]
			public Vector3 X;

			// Token: 0x04000177 RID: 375
			[FieldOffset(24)]
			public Vector3 Y;

			// Token: 0x04000178 RID: 376
			[FieldOffset(36)]
			public Vector3 Z;

			// Token: 0x04000179 RID: 377
			[FieldOffset(48)]
			public float maxSubdivisionMultiplier;

			// Token: 0x0400017A RID: 378
			[FieldOffset(52)]
			public float minSubdivisionMultiplier;
		}

		// Token: 0x0200001E RID: 30
		[StructLayout(2)]
		public struct RefVolTransform
		{
			// Token: 0x060001E8 RID: 488 RVA: 0x0000A9B4 File Offset: 0x00008BB4
			// Note: this type is marked as 'beforefieldinit'.
			static RefVolTransform()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "RefVolTransform");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr);
				ProbeReferenceVolume.RefVolTransform.NativeFieldInfoPtr_refSpaceToWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr, "refSpaceToWS");
				ProbeReferenceVolume.RefVolTransform.NativeFieldInfoPtr_posWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr, "posWS");
				ProbeReferenceVolume.RefVolTransform.NativeFieldInfoPtr_rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr, "rot");
				ProbeReferenceVolume.RefVolTransform.NativeFieldInfoPtr_scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr, "scale");
			}

			// Token: 0x060001E9 RID: 489 RVA: 0x0000AA2F File Offset: 0x00008C2F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeReferenceVolume.RefVolTransform>.NativeClassPtr, ref this));
			}

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr_refSpaceToWS;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeFieldInfoPtr_posWS;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeFieldInfoPtr_rot;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeFieldInfoPtr_scale;

			// Token: 0x0400017F RID: 383
			[FieldOffset(0)]
			public Matrix4x4 refSpaceToWS;

			// Token: 0x04000180 RID: 384
			[FieldOffset(64)]
			public Vector3 posWS;

			// Token: 0x04000181 RID: 385
			[FieldOffset(76)]
			public Quaternion rot;

			// Token: 0x04000182 RID: 386
			[FieldOffset(92)]
			public float scale;
		}

		// Token: 0x0200001F RID: 31
		public sealed class RuntimeResources : ValueType
		{
			// Token: 0x060001EA RID: 490 RVA: 0x0000AA44 File Offset: 0x00008C44
			// Note: this type is marked as 'beforefieldinit'.
			static RuntimeResources()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "RuntimeResources");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr);
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "index");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_cellIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "cellIndices");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L0_L1rx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L0_L1rx");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L1_G_ry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L1_G_ry");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L1_B_rz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L1_B_rz");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L2_0");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L2_1");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L2_2");
				ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr, "L2_3");
			}

			// Token: 0x060001EB RID: 491 RVA: 0x0000415B File Offset: 0x0000235B
			public RuntimeResources(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060001EC RID: 492 RVA: 0x0000AB23 File Offset: 0x00008D23
			public RuntimeResources()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume.RuntimeResources>.NativeClassPtr))
			{
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x060001ED RID: 493 RVA: 0x0000AB38 File Offset: 0x00008D38
			// (set) Token: 0x060001EE RID: 494 RVA: 0x0000AB6C File Offset: 0x00008D6C
			public unsafe ComputeBuffer index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_index);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_index), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x060001EF RID: 495 RVA: 0x0000AB94 File Offset: 0x00008D94
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000ABC8 File Offset: 0x00008DC8
			public unsafe ComputeBuffer cellIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_cellIndices);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_cellIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000ABF0 File Offset: 0x00008DF0
			// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000AC24 File Offset: 0x00008E24
			public unsafe Texture3D L0_L1rx
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L0_L1rx);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L0_L1rx), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000AC4C File Offset: 0x00008E4C
			// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000AC80 File Offset: 0x00008E80
			public unsafe Texture3D L1_G_ry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L1_G_ry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L1_G_ry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000ACA8 File Offset: 0x00008EA8
			// (set) Token: 0x060001F6 RID: 502 RVA: 0x0000ACDC File Offset: 0x00008EDC
			public unsafe Texture3D L1_B_rz
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L1_B_rz);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L1_B_rz), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000AD04 File Offset: 0x00008F04
			// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000AD38 File Offset: 0x00008F38
			public unsafe Texture3D L2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000AD60 File Offset: 0x00008F60
			// (set) Token: 0x060001FA RID: 506 RVA: 0x0000AD94 File Offset: 0x00008F94
			public unsafe Texture3D L2_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060001FB RID: 507 RVA: 0x0000ADBC File Offset: 0x00008FBC
			// (set) Token: 0x060001FC RID: 508 RVA: 0x0000ADF0 File Offset: 0x00008FF0
			public unsafe Texture3D L2_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060001FD RID: 509 RVA: 0x0000AE18 File Offset: 0x00009018
			// (set) Token: 0x060001FE RID: 510 RVA: 0x0000AE4C File Offset: 0x0000904C
			public unsafe Texture3D L2_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.RuntimeResources.NativeFieldInfoPtr_L2_3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000183 RID: 387
			private static readonly IntPtr NativeFieldInfoPtr_index;

			// Token: 0x04000184 RID: 388
			private static readonly IntPtr NativeFieldInfoPtr_cellIndices;

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeFieldInfoPtr_L0_L1rx;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeFieldInfoPtr_L1_G_ry;

			// Token: 0x04000187 RID: 391
			private static readonly IntPtr NativeFieldInfoPtr_L1_B_rz;

			// Token: 0x04000188 RID: 392
			private static readonly IntPtr NativeFieldInfoPtr_L2_0;

			// Token: 0x04000189 RID: 393
			private static readonly IntPtr NativeFieldInfoPtr_L2_1;

			// Token: 0x0400018A RID: 394
			private static readonly IntPtr NativeFieldInfoPtr_L2_2;

			// Token: 0x0400018B RID: 395
			private static readonly IntPtr NativeFieldInfoPtr_L2_3;
		}

		// Token: 0x02000020 RID: 32
		[StructLayout(2)]
		public struct RegId
		{
			// Token: 0x060001FF RID: 511 RVA: 0x0000AE74 File Offset: 0x00009074
			[CallerCount(0)]
			public unsafe bool IsValid()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.RegId.NativeMethodInfoPtr_IsValid_Public_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000200 RID: 512 RVA: 0x0000AEB8 File Offset: 0x000090B8
			[CallerCount(0)]
			public unsafe void Invalidate()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.RegId.NativeMethodInfoPtr_Invalidate_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000201 RID: 513 RVA: 0x0000AEEC File Offset: 0x000090EC
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 141888, RefRangeEnd = 141895, XrefRangeStart = 141888, XrefRangeEnd = 141895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool operator ==(ProbeReferenceVolume.RegId lhs, ProbeReferenceVolume.RegId rhs)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref lhs;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.RegId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RegId_RegId_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000202 RID: 514 RVA: 0x0000AF54 File Offset: 0x00009154
			[CallerCount(0)]
			public unsafe static bool operator !=(ProbeReferenceVolume.RegId lhs, ProbeReferenceVolume.RegId rhs)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref lhs;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rhs;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.RegId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RegId_RegId_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000203 RID: 515 RVA: 0x0000AFBC File Offset: 0x000091BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922128, XrefRangeEnd = 922135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.RegId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000204 RID: 516 RVA: 0x0000B014 File Offset: 0x00009214
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.RegId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000205 RID: 517 RVA: 0x0000B058 File Offset: 0x00009258
			// Note: this type is marked as 'beforefieldinit'.
			static RegId()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "RegId");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr);
				ProbeReferenceVolume.RegId.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, "id");
				ProbeReferenceVolume.RegId.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, 100663481);
				ProbeReferenceVolume.RegId.NativeMethodInfoPtr_Invalidate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, 100663482);
				ProbeReferenceVolume.RegId.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RegId_RegId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, 100663483);
				ProbeReferenceVolume.RegId.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RegId_RegId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, 100663484);
				ProbeReferenceVolume.RegId.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, 100663485);
				ProbeReferenceVolume.RegId.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, 100663486);
			}

			// Token: 0x06000206 RID: 518 RVA: 0x0000B10F File Offset: 0x0000930F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeReferenceVolume.RegId>.NativeClassPtr, ref this));
			}

			// Token: 0x0400018C RID: 396
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400018D RID: 397
			private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;

			// Token: 0x0400018E RID: 398
			private static readonly IntPtr NativeMethodInfoPtr_Invalidate_Public_Void_0;

			// Token: 0x0400018F RID: 399
			private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_RegId_RegId_0;

			// Token: 0x04000190 RID: 400
			private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_RegId_RegId_0;

			// Token: 0x04000191 RID: 401
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x04000193 RID: 403
			[FieldOffset(0)]
			public int id;
		}

		// Token: 0x02000021 RID: 33
		[StructLayout(2)]
		public struct ExtraDataActionInput
		{
			// Token: 0x06000207 RID: 519 RVA: 0x0000B121 File Offset: 0x00009321
			// Note: this type is marked as 'beforefieldinit'.
			static ExtraDataActionInput()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.ExtraDataActionInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "ExtraDataActionInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.ExtraDataActionInput>.NativeClassPtr);
			}

			// Token: 0x06000208 RID: 520 RVA: 0x0000B141 File Offset: 0x00009341
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeReferenceVolume.ExtraDataActionInput>.NativeClassPtr, ref this));
			}
		}

		// Token: 0x02000022 RID: 34
		[StructLayout(2)]
		public struct InitInfo
		{
			// Token: 0x06000209 RID: 521 RVA: 0x0000B154 File Offset: 0x00009354
			// Note: this type is marked as 'beforefieldinit'.
			static InitInfo()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.InitInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "InitInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.InitInfo>.NativeClassPtr);
				ProbeReferenceVolume.InitInfo.NativeFieldInfoPtr_pendingMinCellPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.InitInfo>.NativeClassPtr, "pendingMinCellPosition");
				ProbeReferenceVolume.InitInfo.NativeFieldInfoPtr_pendingMaxCellPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.InitInfo>.NativeClassPtr, "pendingMaxCellPosition");
			}

			// Token: 0x0600020A RID: 522 RVA: 0x0000B1A7 File Offset: 0x000093A7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeReferenceVolume.InitInfo>.NativeClassPtr, ref this));
			}

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr_pendingMinCellPosition;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr_pendingMaxCellPosition;

			// Token: 0x04000196 RID: 406
			[FieldOffset(0)]
			public Vector3Int pendingMinCellPosition;

			// Token: 0x04000197 RID: 407
			[FieldOffset(12)]
			public Vector3Int pendingMaxCellPosition;
		}

		// Token: 0x02000023 RID: 35
		public class CellInstancedDebugProbes : Object
		{
			// Token: 0x0600020B RID: 523 RVA: 0x0000B1BC File Offset: 0x000093BC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CellInstancedDebugProbes()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.CellInstancedDebugProbes.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020C RID: 524 RVA: 0x0000B208 File Offset: 0x00009408
			// Note: this type is marked as 'beforefieldinit'.
			static CellInstancedDebugProbes()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "CellInstancedDebugProbes");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr);
				ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_probeBuffers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr, "probeBuffers");
				ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_props = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr, "props");
				ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_cellHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr, "cellHash");
				ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_cellPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr, "cellPosition");
				ProbeReferenceVolume.CellInstancedDebugProbes.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.CellInstancedDebugProbes>.NativeClassPtr, 100663487);
			}

			// Token: 0x0600020D RID: 525 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public CellInstancedDebugProbes(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600020E RID: 526 RVA: 0x0000B298 File Offset: 0x00009498
			// (set) Token: 0x0600020F RID: 527 RVA: 0x0000B2CC File Offset: 0x000094CC
			public unsafe List<Il2CppStructArray<Matrix4x4>> probeBuffers
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_probeBuffers);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Il2CppStructArray<Matrix4x4>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_probeBuffers), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000210 RID: 528 RVA: 0x0000B2F4 File Offset: 0x000094F4
			// (set) Token: 0x06000211 RID: 529 RVA: 0x0000B328 File Offset: 0x00009528
			public unsafe List<MaterialPropertyBlock> props
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_props);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MaterialPropertyBlock>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_props), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x06000212 RID: 530 RVA: 0x0000B350 File Offset: 0x00009550
			// (set) Token: 0x06000213 RID: 531 RVA: 0x0000B378 File Offset: 0x00009578
			public unsafe Hash128 cellHash
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_cellHash);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_cellHash)) = value;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x06000214 RID: 532 RVA: 0x0000B39C File Offset: 0x0000959C
			// (set) Token: 0x06000215 RID: 533 RVA: 0x0000B3C4 File Offset: 0x000095C4
			public unsafe Vector3 cellPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_cellPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeReferenceVolume.CellInstancedDebugProbes.NativeFieldInfoPtr_cellPosition)) = value;
				}
			}

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeFieldInfoPtr_probeBuffers;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeFieldInfoPtr_props;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeFieldInfoPtr_cellHash;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeFieldInfoPtr_cellPosition;

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000024 RID: 36
		[ObfuscatedName("UnityEngine.Experimental.Rendering.ProbeReferenceVolume/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique : Object
		{
			// Token: 0x06000216 RID: 534 RVA: 0x0000B3E8 File Offset: 0x000095E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000217 RID: 535 RVA: 0x0000B434 File Offset: 0x00009634
			[CallerCount(0)]
			public unsafe float _RegisterDebug_b__119_6()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_6_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000218 RID: 536 RVA: 0x0000B484 File Offset: 0x00009684
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 737624, RefRangeEnd = 737626, XrefRangeStart = 737624, XrefRangeEnd = 737626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _RegisterDebug_b__119_15()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_15_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000219 RID: 537 RVA: 0x0000B4D4 File Offset: 0x000096D4
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 737621, RefRangeEnd = 737624, XrefRangeStart = 737621, XrefRangeEnd = 737624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _RegisterDebug_b__119_16()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_16_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021A RID: 538 RVA: 0x0000B524 File Offset: 0x00009724
			[CallerCount(0)]
			public unsafe float _RegisterDebug_b__119_21()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_21_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021B RID: 539 RVA: 0x0000B574 File Offset: 0x00009774
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _RegisterDebug_b__119_24()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_24_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x0000B5C4 File Offset: 0x000097C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922135, XrefRangeEnd = 922142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _RegisterDebug_b__119_25()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_25_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600021D RID: 541 RVA: 0x0000B614 File Offset: 0x00009814
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique()
			{
				Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9__119_6");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9__119_15");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9__119_16");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9__119_21");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9__119_24");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, "<>9__119_25");
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663489);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_6_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663490);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_15_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663491);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_16_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663492);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_21_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663493);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_24_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663494);
				ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeMethodInfoPtr__RegisterDebug_b__119_25_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>.NativeClassPtr, 100663495);
			}

			// Token: 0x0600021E RID: 542 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x0600021F RID: 543 RVA: 0x0000B758 File Offset: 0x00009958
			// (set) Token: 0x06000220 RID: 544 RVA: 0x0000B783 File Offset: 0x00009983
			public unsafe static ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000221 RID: 545 RVA: 0x0000B798 File Offset: 0x00009998
			// (set) Token: 0x06000222 RID: 546 RVA: 0x0000B7C3 File Offset: 0x000099C3
			public unsafe static Func<float> __9__119_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000223 RID: 547 RVA: 0x0000B7D8 File Offset: 0x000099D8
			// (set) Token: 0x06000224 RID: 548 RVA: 0x0000B803 File Offset: 0x00009A03
			public unsafe static Func<float> __9__119_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x06000225 RID: 549 RVA: 0x0000B818 File Offset: 0x00009A18
			// (set) Token: 0x06000226 RID: 550 RVA: 0x0000B843 File Offset: 0x00009A43
			public unsafe static Func<float> __9__119_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x06000227 RID: 551 RVA: 0x0000B858 File Offset: 0x00009A58
			// (set) Token: 0x06000228 RID: 552 RVA: 0x0000B883 File Offset: 0x00009A83
			public unsafe static Func<float> __9__119_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x06000229 RID: 553 RVA: 0x0000B898 File Offset: 0x00009A98
			// (set) Token: 0x0600022A RID: 554 RVA: 0x0000B8C3 File Offset: 0x00009AC3
			public unsafe static Func<int> __9__119_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x0600022B RID: 555 RVA: 0x0000B8D8 File Offset: 0x00009AD8
			// (set) Token: 0x0600022C RID: 556 RVA: 0x0000B903 File Offset: 0x00009B03
			public unsafe static Func<int> __9__119_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ProbeReferenceVolume.ObjectCompilerGeneratedNPrivateSealedObFu1SiInFu1SiInFuUnique.NativeFieldInfoPtr___9__119_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeFieldInfoPtr___9__119_6;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeFieldInfoPtr___9__119_15;

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeFieldInfoPtr___9__119_16;

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeFieldInfoPtr___9__119_21;

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeFieldInfoPtr___9__119_24;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeFieldInfoPtr___9__119_25;

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_6_Internal_Single_0;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_15_Internal_Single_0;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_16_Internal_Single_0;

			// Token: 0x040001A8 RID: 424
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_21_Internal_Single_0;

			// Token: 0x040001A9 RID: 425
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_24_Internal_Int32_0;

			// Token: 0x040001AA RID: 426
			private static readonly IntPtr NativeMethodInfoPtr__RegisterDebug_b__119_25_Internal_Int32_0;
		}

		// Token: 0x02000025 RID: 37
		private sealed class MethodInfoStoreGeneric_RefreshDebug_Private_Void_Field_1_T_T_0<T>
		{
			// Token: 0x040001AB RID: 427
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ProbeReferenceVolume.NativeMethodInfoPtr_RefreshDebug_Private_Void_Field_1_T_T_0, Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000026 RID: 38
		private sealed class MethodInfoStoreGeneric_DebugCellIndexChanged_Private_Void_Field_1_T_T_0<T>
		{
			// Token: 0x040001AC RID: 428
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ProbeReferenceVolume.NativeMethodInfoPtr_DebugCellIndexChanged_Private_Void_Field_1_T_T_0, Il2CppClassPointerStore<ProbeReferenceVolume>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
