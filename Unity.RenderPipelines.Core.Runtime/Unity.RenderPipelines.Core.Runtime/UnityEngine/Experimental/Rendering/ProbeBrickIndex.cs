using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000008 RID: 8
	public class ProbeBrickIndex : Object
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000030EC File Offset: 0x000012EC
		// (set) Token: 0x0600003E RID: 62 RVA: 0x0000313C File Offset: 0x0000133C
		public unsafe int estimatedVMemCost
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003190 File Offset: 0x00001390
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 921517, RefRangeEnd = 921521, XrefRangeStart = 921510, XrefRangeEnd = 921517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetVoxelSubdivLevel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_GetVoxelSubdivLevel_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x000031E0 File Offset: 0x000013E0
		[CallerCount(0)]
		public unsafe int SizeOfPhysicalIndexFromBudget(ProbeVolumeTextureMemoryBudget memoryBudget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref memoryBudget;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_SizeOfPhysicalIndexFromBudget_Private_Int32_ProbeVolumeTextureMemoryBudget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003244 File Offset: 0x00001444
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 921557, RefRangeEnd = 921558, XrefRangeStart = 921521, XrefRangeEnd = 921557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeBrickIndex(ProbeVolumeTextureMemoryBudget memoryBudget)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref memoryBudget;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr__ctor_Internal_Void_ProbeVolumeTextureMemoryBudget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000032A4 File Offset: 0x000014A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921558, XrefRangeEnd = 921559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UploadIndexData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_UploadIndexData_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x000032E8 File Offset: 0x000014E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921569, RefRangeEnd = 921571, XrefRangeStart = 921559, XrefRangeEnd = 921569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000332C File Offset: 0x0000152C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 921595, RefRangeEnd = 921596, XrefRangeStart = 921571, XrefRangeEnd = 921595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MapBrickToVoxels(ProbeBrickIndex.Brick brick, HashSet<Vector3Int> voxels)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref brick;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(voxels);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_MapBrickToVoxels_Private_Void_Brick_HashSet_1_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003398 File Offset: 0x00001598
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921599, RefRangeEnd = 921601, XrefRangeStart = 921596, XrefRangeEnd = 921599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearVoxel(Vector3Int pos, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_ClearVoxel_Private_Void_Vector3Int_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003400 File Offset: 0x00001600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921601, XrefRangeEnd = 921604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(rr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000345C File Offset: 0x0000165C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921604, XrefRangeEnd = 921609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000034A0 File Offset: 0x000016A0
		[CallerCount(0)]
		public unsafe int MergeIndex(int index, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_MergeIndex_Private_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003518 File Offset: 0x00001718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921609, XrefRangeEnd = 921615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AssignIndexChunksToCell(ProbeReferenceVolume.Cell cell, int bricksCount, ref ProbeBrickIndex.CellIndexUpdateInfo cellUpdateInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cell);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bricksCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cellUpdateInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_AssignIndexChunksToCell_Internal_Boolean_Cell_Int32_byref_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000035A8 File Offset: 0x000017A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 921719, RefRangeEnd = 921720, XrefRangeStart = 921615, XrefRangeEnd = 921719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddBricks(ProbeReferenceVolume.RegId id, List<ProbeBrickIndex.Brick> bricks, List<ProbeBrickPool.BrickChunkAlloc> allocations, int allocationSize, int poolWidth, int poolHeight, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bricks);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(allocations);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allocationSize;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref poolWidth;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref poolHeight;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_AddBricks_Public_Void_RegId_List_1_Brick_List_1_BrickChunkAlloc_Int32_Int32_Int32_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003678 File Offset: 0x00001878
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921771, RefRangeEnd = 921773, XrefRangeStart = 921720, XrefRangeEnd = 921771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveBricks(ProbeReferenceVolume.RegId id, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_RemoveBricks_Public_Void_RegId_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000036E0 File Offset: 0x000018E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921795, RefRangeEnd = 921797, XrefRangeStart = 921773, XrefRangeEnd = 921795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIndexForVoxel(Vector3Int voxel, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref voxel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_UpdateIndexForVoxel_Private_Void_Vector3Int_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003748 File Offset: 0x00001948
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921808, RefRangeEnd = 921810, XrefRangeStart = 921797, XrefRangeEnd = 921808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdatePhysicalIndex(Vector3Int brickMin, Vector3Int brickMax, int value, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref brickMin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref brickMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_UpdatePhysicalIndex_Private_Void_Vector3Int_Vector3Int_Int32_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000037D8 File Offset: 0x000019D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921816, RefRangeEnd = 921818, XrefRangeStart = 921810, XrefRangeEnd = 921816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClipToIndexSpace(Vector3Int pos, int subdiv, out Vector3Int outMinpos, out Vector3Int outMaxpos, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subdiv;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outMinpos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outMaxpos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_ClipToIndexSpace_Private_Void_Vector3Int_Int32_byref_Vector3Int_byref_Vector3Int_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000387C File Offset: 0x00001A7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 921841, RefRangeEnd = 921842, XrefRangeStart = 921818, XrefRangeEnd = 921841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIndexForVoxel(Vector3Int voxel, List<ProbeBrickIndex.ReservedBrick> bricks, List<ushort> indices, ProbeBrickIndex.CellIndexUpdateInfo cellInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref voxel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bricks);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indices);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cellInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.NativeMethodInfoPtr_UpdateIndexForVoxel_Private_Void_Vector3Int_List_1_ReservedBrick_List_1_UInt16_CellIndexUpdateInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003914 File Offset: 0x00001B14
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeBrickIndex()
		{
			Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeBrickIndex");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr);
			ProbeBrickIndex.NativeFieldInfoPtr_kMaxSubdivisionLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "kMaxSubdivisionLevels");
			ProbeBrickIndex.NativeFieldInfoPtr_kIndexChunkSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "kIndexChunkSize");
			ProbeBrickIndex.NativeFieldInfoPtr_m_IndexChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_IndexChunks");
			ProbeBrickIndex.NativeFieldInfoPtr_m_IndexInChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_IndexInChunks");
			ProbeBrickIndex.NativeFieldInfoPtr_m_NextFreeChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_NextFreeChunk");
			ProbeBrickIndex.NativeFieldInfoPtr_m_PhysicalIndexBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_PhysicalIndexBuffer");
			ProbeBrickIndex.NativeFieldInfoPtr_m_PhysicalIndexBufferData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_PhysicalIndexBufferData");
			ProbeBrickIndex.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "<estimatedVMemCost>k__BackingField");
			ProbeBrickIndex.NativeFieldInfoPtr_m_CenterRS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_CenterRS");
			ProbeBrickIndex.NativeFieldInfoPtr_m_VoxelToBricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_VoxelToBricks");
			ProbeBrickIndex.NativeFieldInfoPtr_m_BricksToVoxels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_BricksToVoxels");
			ProbeBrickIndex.NativeFieldInfoPtr_m_NeedUpdateIndexComputeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "m_NeedUpdateIndexComputeBuffer");
			ProbeBrickIndex.NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663325);
			ProbeBrickIndex.NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663326);
			ProbeBrickIndex.NativeMethodInfoPtr_GetVoxelSubdivLevel_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663327);
			ProbeBrickIndex.NativeMethodInfoPtr_SizeOfPhysicalIndexFromBudget_Private_Int32_ProbeVolumeTextureMemoryBudget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663328);
			ProbeBrickIndex.NativeMethodInfoPtr__ctor_Internal_Void_ProbeVolumeTextureMemoryBudget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663329);
			ProbeBrickIndex.NativeMethodInfoPtr_UploadIndexData_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663330);
			ProbeBrickIndex.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663331);
			ProbeBrickIndex.NativeMethodInfoPtr_MapBrickToVoxels_Private_Void_Brick_HashSet_1_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663332);
			ProbeBrickIndex.NativeMethodInfoPtr_ClearVoxel_Private_Void_Vector3Int_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663333);
			ProbeBrickIndex.NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663334);
			ProbeBrickIndex.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663335);
			ProbeBrickIndex.NativeMethodInfoPtr_MergeIndex_Private_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663336);
			ProbeBrickIndex.NativeMethodInfoPtr_AssignIndexChunksToCell_Internal_Boolean_Cell_Int32_byref_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663337);
			ProbeBrickIndex.NativeMethodInfoPtr_AddBricks_Public_Void_RegId_List_1_Brick_List_1_BrickChunkAlloc_Int32_Int32_Int32_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663338);
			ProbeBrickIndex.NativeMethodInfoPtr_RemoveBricks_Public_Void_RegId_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663339);
			ProbeBrickIndex.NativeMethodInfoPtr_UpdateIndexForVoxel_Private_Void_Vector3Int_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663340);
			ProbeBrickIndex.NativeMethodInfoPtr_UpdatePhysicalIndex_Private_Void_Vector3Int_Vector3Int_Int32_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663341);
			ProbeBrickIndex.NativeMethodInfoPtr_ClipToIndexSpace_Private_Void_Vector3Int_Int32_byref_Vector3Int_byref_Vector3Int_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663342);
			ProbeBrickIndex.NativeMethodInfoPtr_UpdateIndexForVoxel_Private_Void_Vector3Int_List_1_ReservedBrick_List_1_UInt16_CellIndexUpdateInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, 100663343);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProbeBrickIndex(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003BBC File Offset: 0x00001DBC
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00003BDA File Offset: 0x00001DDA
		public unsafe static int kMaxSubdivisionLevels
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeBrickIndex.NativeFieldInfoPtr_kMaxSubdivisionLevels, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeBrickIndex.NativeFieldInfoPtr_kMaxSubdivisionLevels, (void*)(&value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003BEC File Offset: 0x00001DEC
		// (set) Token: 0x06000055 RID: 85 RVA: 0x00003C0A File Offset: 0x00001E0A
		public unsafe static int kIndexChunkSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeBrickIndex.NativeFieldInfoPtr_kIndexChunkSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeBrickIndex.NativeFieldInfoPtr_kIndexChunkSize, (void*)(&value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003C1C File Offset: 0x00001E1C
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003C50 File Offset: 0x00001E50
		public unsafe BitArray m_IndexChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_IndexChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BitArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_IndexChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003C78 File Offset: 0x00001E78
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00003CA0 File Offset: 0x00001EA0
		public unsafe int m_IndexInChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_IndexInChunks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_IndexInChunks)) = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003CC4 File Offset: 0x00001EC4
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003CEC File Offset: 0x00001EEC
		public unsafe int m_NextFreeChunk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_NextFreeChunk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_NextFreeChunk)) = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003D10 File Offset: 0x00001F10
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003D44 File Offset: 0x00001F44
		public unsafe ComputeBuffer m_PhysicalIndexBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_PhysicalIndexBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_PhysicalIndexBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00003D6C File Offset: 0x00001F6C
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003DA0 File Offset: 0x00001FA0
		public unsafe Il2CppStructArray<int> m_PhysicalIndexBufferData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_PhysicalIndexBufferData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_PhysicalIndexBufferData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003DC8 File Offset: 0x00001FC8
		// (set) Token: 0x06000061 RID: 97 RVA: 0x00003DF0 File Offset: 0x00001FF0
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003E14 File Offset: 0x00002014
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003E3C File Offset: 0x0000203C
		public unsafe Vector3Int m_CenterRS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_CenterRS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_CenterRS)) = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003E60 File Offset: 0x00002060
		// (set) Token: 0x06000065 RID: 101 RVA: 0x00003E94 File Offset: 0x00002094
		public unsafe Dictionary<Vector3Int, List<ProbeBrickIndex.VoxelMeta>> m_VoxelToBricks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_VoxelToBricks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3Int, List<ProbeBrickIndex.VoxelMeta>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_VoxelToBricks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003EBC File Offset: 0x000020BC
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003EF0 File Offset: 0x000020F0
		public unsafe Dictionary<ProbeReferenceVolume.RegId, ProbeBrickIndex.BrickMeta> m_BricksToVoxels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_BricksToVoxels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ProbeReferenceVolume.RegId, ProbeBrickIndex.BrickMeta>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_BricksToVoxels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003F18 File Offset: 0x00002118
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003F40 File Offset: 0x00002140
		public unsafe bool m_NeedUpdateIndexComputeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_NeedUpdateIndexComputeBuffer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.NativeFieldInfoPtr_m_NeedUpdateIndexComputeBuffer)) = value;
			}
		}

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_kMaxSubdivisionLevels;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_kIndexChunkSize;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexChunks;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_m_IndexInChunks;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeFieldInfoPtr_m_NextFreeChunk;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeFieldInfoPtr_m_PhysicalIndexBuffer;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeFieldInfoPtr_m_PhysicalIndexBufferData;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeFieldInfoPtr_m_CenterRS;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeFieldInfoPtr_m_VoxelToBricks;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_m_BricksToVoxels;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_m_NeedUpdateIndexComputeBuffer;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_GetVoxelSubdivLevel_Private_Int32_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_SizeOfPhysicalIndexFromBudget_Private_Int32_ProbeVolumeTextureMemoryBudget_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ProbeVolumeTextureMemoryBudget_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_UploadIndexData_Internal_Void_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_MapBrickToVoxels_Private_Void_Brick_HashSet_1_Vector3Int_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_ClearVoxel_Private_Void_Vector3Int_CellIndexUpdateInfo_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_MergeIndex_Private_Int32_Int32_Int32_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_AssignIndexChunksToCell_Internal_Boolean_Cell_Int32_byref_CellIndexUpdateInfo_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_AddBricks_Public_Void_RegId_List_1_Brick_List_1_BrickChunkAlloc_Int32_Int32_Int32_CellIndexUpdateInfo_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_RemoveBricks_Public_Void_RegId_CellIndexUpdateInfo_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIndexForVoxel_Private_Void_Vector3Int_CellIndexUpdateInfo_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_UpdatePhysicalIndex_Private_Void_Vector3Int_Vector3Int_Int32_CellIndexUpdateInfo_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_ClipToIndexSpace_Private_Void_Vector3Int_Int32_byref_Vector3Int_byref_Vector3Int_CellIndexUpdateInfo_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIndexForVoxel_Private_Void_Vector3Int_List_1_ReservedBrick_List_1_UInt16_CellIndexUpdateInfo_0;

		// Token: 0x02000009 RID: 9
		[Serializable]
		[StructLayout(2)]
		public struct Brick
		{
			// Token: 0x0600006A RID: 106 RVA: 0x00003F64 File Offset: 0x00002164
			[CallerCount(0)]
			public unsafe Brick(Vector3Int position, int subdivisionLevel)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref position;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subdivisionLevel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.Brick.NativeMethodInfoPtr__ctor_Internal_Void_Vector3Int_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00003FBC File Offset: 0x000021BC
			[CallerCount(0)]
			public unsafe bool Equals(ProbeBrickIndex.Brick other)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref other;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.Brick.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Brick_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600006C RID: 108 RVA: 0x00004010 File Offset: 0x00002210
			// Note: this type is marked as 'beforefieldinit'.
			static Brick()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "Brick");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr);
				ProbeBrickIndex.Brick.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr, "position");
				ProbeBrickIndex.Brick.NativeFieldInfoPtr_subdivisionLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr, "subdivisionLevel");
				ProbeBrickIndex.Brick.NativeMethodInfoPtr__ctor_Internal_Void_Vector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr, 100663344);
				ProbeBrickIndex.Brick.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Brick_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr, 100663345);
			}

			// Token: 0x0600006D RID: 109 RVA: 0x0000408B File Offset: 0x0000228B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeBrickIndex.Brick>.NativeClassPtr, ref this));
			}

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeFieldInfoPtr_subdivisionLevel;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Vector3Int_Int32_0;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Brick_0;

			// Token: 0x04000054 RID: 84
			[FieldOffset(0)]
			public Vector3Int position;

			// Token: 0x04000055 RID: 85
			[FieldOffset(12)]
			public int subdivisionLevel;
		}

		// Token: 0x0200000A RID: 10
		[StructLayout(2)]
		public struct ReservedBrick
		{
			// Token: 0x0600006E RID: 110 RVA: 0x000040A0 File Offset: 0x000022A0
			// Note: this type is marked as 'beforefieldinit'.
			static ReservedBrick()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.ReservedBrick>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "ReservedBrick");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.ReservedBrick>.NativeClassPtr);
				ProbeBrickIndex.ReservedBrick.NativeFieldInfoPtr_brick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.ReservedBrick>.NativeClassPtr, "brick");
				ProbeBrickIndex.ReservedBrick.NativeFieldInfoPtr_flattenedIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.ReservedBrick>.NativeClassPtr, "flattenedIdx");
			}

			// Token: 0x0600006F RID: 111 RVA: 0x000040F3 File Offset: 0x000022F3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeBrickIndex.ReservedBrick>.NativeClassPtr, ref this));
			}

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeFieldInfoPtr_brick;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeFieldInfoPtr_flattenedIdx;

			// Token: 0x04000058 RID: 88
			[FieldOffset(0)]
			public ProbeBrickIndex.Brick brick;

			// Token: 0x04000059 RID: 89
			[FieldOffset(16)]
			public int flattenedIdx;
		}

		// Token: 0x0200000B RID: 11
		public sealed class VoxelMeta : ValueType
		{
			// Token: 0x06000070 RID: 112 RVA: 0x00004108 File Offset: 0x00002308
			// Note: this type is marked as 'beforefieldinit'.
			static VoxelMeta()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.VoxelMeta>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "VoxelMeta");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.VoxelMeta>.NativeClassPtr);
				ProbeBrickIndex.VoxelMeta.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.VoxelMeta>.NativeClassPtr, "id");
				ProbeBrickIndex.VoxelMeta.NativeFieldInfoPtr_brickIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.VoxelMeta>.NativeClassPtr, "brickIndices");
			}

			// Token: 0x06000071 RID: 113 RVA: 0x0000415B File Offset: 0x0000235B
			public VoxelMeta(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000072 RID: 114 RVA: 0x00004164 File Offset: 0x00002364
			public VoxelMeta()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickIndex.VoxelMeta>.NativeClassPtr))
			{
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000073 RID: 115 RVA: 0x00004178 File Offset: 0x00002378
			// (set) Token: 0x06000074 RID: 116 RVA: 0x000041A0 File Offset: 0x000023A0
			public unsafe ProbeReferenceVolume.RegId id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.VoxelMeta.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.VoxelMeta.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000075 RID: 117 RVA: 0x000041C4 File Offset: 0x000023C4
			// (set) Token: 0x06000076 RID: 118 RVA: 0x000041F8 File Offset: 0x000023F8
			public unsafe List<ushort> brickIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.VoxelMeta.NativeFieldInfoPtr_brickIndices);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ushort>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.VoxelMeta.NativeFieldInfoPtr_brickIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeFieldInfoPtr_brickIndices;
		}

		// Token: 0x0200000C RID: 12
		public sealed class BrickMeta : ValueType
		{
			// Token: 0x06000077 RID: 119 RVA: 0x00004220 File Offset: 0x00002420
			// Note: this type is marked as 'beforefieldinit'.
			static BrickMeta()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.BrickMeta>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "BrickMeta");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.BrickMeta>.NativeClassPtr);
				ProbeBrickIndex.BrickMeta.NativeFieldInfoPtr_voxels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.BrickMeta>.NativeClassPtr, "voxels");
				ProbeBrickIndex.BrickMeta.NativeFieldInfoPtr_bricks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.BrickMeta>.NativeClassPtr, "bricks");
			}

			// Token: 0x06000078 RID: 120 RVA: 0x0000415B File Offset: 0x0000235B
			public BrickMeta(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00004273 File Offset: 0x00002473
			public BrickMeta()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickIndex.BrickMeta>.NativeClassPtr))
			{
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600007A RID: 122 RVA: 0x00004288 File Offset: 0x00002488
			// (set) Token: 0x0600007B RID: 123 RVA: 0x000042BC File Offset: 0x000024BC
			public unsafe HashSet<Vector3Int> voxels
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.BrickMeta.NativeFieldInfoPtr_voxels);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<Vector3Int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.BrickMeta.NativeFieldInfoPtr_voxels), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600007C RID: 124 RVA: 0x000042E4 File Offset: 0x000024E4
			// (set) Token: 0x0600007D RID: 125 RVA: 0x00004318 File Offset: 0x00002518
			public unsafe List<ProbeBrickIndex.ReservedBrick> bricks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.BrickMeta.NativeFieldInfoPtr_bricks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ProbeBrickIndex.ReservedBrick>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.BrickMeta.NativeFieldInfoPtr_bricks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeFieldInfoPtr_voxels;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeFieldInfoPtr_bricks;
		}

		// Token: 0x0200000D RID: 13
		[StructLayout(2)]
		public struct CellIndexUpdateInfo
		{
			// Token: 0x0600007E RID: 126 RVA: 0x00004340 File Offset: 0x00002540
			// Note: this type is marked as 'beforefieldinit'.
			static CellIndexUpdateInfo()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "CellIndexUpdateInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr);
				ProbeBrickIndex.CellIndexUpdateInfo.NativeFieldInfoPtr_firstChunkIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, "firstChunkIndex");
				ProbeBrickIndex.CellIndexUpdateInfo.NativeFieldInfoPtr_numberOfChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, "numberOfChunks");
				ProbeBrickIndex.CellIndexUpdateInfo.NativeFieldInfoPtr_minSubdivInCell = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, "minSubdivInCell");
				ProbeBrickIndex.CellIndexUpdateInfo.NativeFieldInfoPtr_minValidBrickIndexForCellAtMaxRes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, "minValidBrickIndexForCellAtMaxRes");
				ProbeBrickIndex.CellIndexUpdateInfo.NativeFieldInfoPtr_maxValidBrickIndexForCellAtMaxResPlusOne = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, "maxValidBrickIndexForCellAtMaxResPlusOne");
				ProbeBrickIndex.CellIndexUpdateInfo.NativeFieldInfoPtr_cellPositionInBricksAtMaxRes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, "cellPositionInBricksAtMaxRes");
			}

			// Token: 0x0600007F RID: 127 RVA: 0x000043E3 File Offset: 0x000025E3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeBrickIndex.CellIndexUpdateInfo>.NativeClassPtr, ref this));
			}

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeFieldInfoPtr_firstChunkIndex;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr_numberOfChunks;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeFieldInfoPtr_minSubdivInCell;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeFieldInfoPtr_minValidBrickIndexForCellAtMaxRes;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeFieldInfoPtr_maxValidBrickIndexForCellAtMaxResPlusOne;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeFieldInfoPtr_cellPositionInBricksAtMaxRes;

			// Token: 0x04000064 RID: 100
			[FieldOffset(0)]
			public int firstChunkIndex;

			// Token: 0x04000065 RID: 101
			[FieldOffset(4)]
			public int numberOfChunks;

			// Token: 0x04000066 RID: 102
			[FieldOffset(8)]
			public int minSubdivInCell;

			// Token: 0x04000067 RID: 103
			[FieldOffset(12)]
			public Vector3Int minValidBrickIndexForCellAtMaxRes;

			// Token: 0x04000068 RID: 104
			[FieldOffset(24)]
			public Vector3Int maxValidBrickIndexForCellAtMaxResPlusOne;

			// Token: 0x04000069 RID: 105
			[FieldOffset(36)]
			public Vector3Int cellPositionInBricksAtMaxRes;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("UnityEngine.Experimental.Rendering.ProbeBrickIndex/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0 : Object
		{
			// Token: 0x06000080 RID: 128 RVA: 0x000043F8 File Offset: 0x000025F8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00004444 File Offset: 0x00002644
			[CallerCount(0)]
			public unsafe bool _AddBricks_b__0(ProbeBrickIndex.VoxelMeta lhs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeMethodInfoPtr__AddBricks_b__0_Internal_Boolean_VoxelMeta_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000082 RID: 130 RVA: 0x000044B0 File Offset: 0x000026B0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr);
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr, "id");
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr, "<>9__0");
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr, 100663346);
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeMethodInfoPtr__AddBricks_b__0_Internal_Boolean_VoxelMeta_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0>.NativeClassPtr, 100663347);
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000084 RID: 132 RVA: 0x0000452C File Offset: 0x0000272C
			// (set) Token: 0x06000085 RID: 133 RVA: 0x00004554 File Offset: 0x00002754
			public unsafe ProbeReferenceVolume.RegId id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000086 RID: 134 RVA: 0x00004578 File Offset: 0x00002778
			// (set) Token: 0x06000087 RID: 135 RVA: 0x000045AC File Offset: 0x000027AC
			public unsafe Predicate<ProbeBrickIndex.VoxelMeta> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<ProbeBrickIndex.VoxelMeta>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400006A RID: 106
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400006B RID: 107
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400006C RID: 108
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400006D RID: 109
			private static readonly IntPtr NativeMethodInfoPtr__AddBricks_b__0_Internal_Boolean_VoxelMeta_0;
		}

		// Token: 0x0200000F RID: 15
		[ObfuscatedName("UnityEngine.Experimental.Rendering.ProbeBrickIndex/<>c__DisplayClass32_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1 : Object
		{
			// Token: 0x06000088 RID: 136 RVA: 0x000045D4 File Offset: 0x000027D4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000089 RID: 137 RVA: 0x00004620 File Offset: 0x00002820
			[CallerCount(0)]
			public unsafe bool _RemoveBricks_b__0(ProbeBrickIndex.VoxelMeta lhs)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeMethodInfoPtr__RemoveBricks_b__0_Internal_Boolean_VoxelMeta_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600008A RID: 138 RVA: 0x0000468C File Offset: 0x0000288C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1()
			{
				Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickIndex>.NativeClassPtr, "<>c__DisplayClass32_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr);
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr, "id");
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr, "<>9__0");
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr, 100663348);
				ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeMethodInfoPtr__RemoveBricks_b__0_Internal_Boolean_VoxelMeta_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1>.NativeClassPtr, 100663349);
			}

			// Token: 0x0600008B RID: 139 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600008C RID: 140 RVA: 0x00004708 File Offset: 0x00002908
			// (set) Token: 0x0600008D RID: 141 RVA: 0x00004730 File Offset: 0x00002930
			public unsafe ProbeReferenceVolume.RegId id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600008E RID: 142 RVA: 0x00004754 File Offset: 0x00002954
			// (set) Token: 0x0600008F RID: 143 RVA: 0x00004788 File Offset: 0x00002988
			public unsafe Predicate<ProbeBrickIndex.VoxelMeta> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<ProbeBrickIndex.VoxelMeta>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickIndex.ObjectCompilerGeneratedNPrivateSealedReidPr1VoBoVolhVo1.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400006E RID: 110
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0400006F RID: 111
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x04000070 RID: 112
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000071 RID: 113
			private static readonly IntPtr NativeMethodInfoPtr__RemoveBricks_b__0_Internal_Boolean_VoxelMeta_0;
		}
	}
}
