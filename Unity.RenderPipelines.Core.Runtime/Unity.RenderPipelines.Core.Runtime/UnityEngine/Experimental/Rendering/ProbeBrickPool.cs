using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering
{
	// Token: 0x02000010 RID: 16
	public class ProbeBrickPool : Object
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000047B0 File Offset: 0x000029B0
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00004800 File Offset: 0x00002A00
		public unsafe int estimatedVMemCost
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004854 File Offset: 0x00002A54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921864, XrefRangeEnd = 921874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProbeBrickPool(int allocationSize, ProbeVolumeTextureMemoryBudget memoryBudget, ProbeVolumeSHBands shBands)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocationSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memoryBudget;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shBands;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr__ctor_Internal_Void_Int32_ProbeVolumeTextureMemoryBudget_ProbeVolumeSHBands_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000048D8 File Offset: 0x00002AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921874, XrefRangeEnd = 921881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureTextureValidity()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_EnsureTextureValidity_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0000491C File Offset: 0x00002B1C
		[CallerCount(0)]
		public unsafe int GetChunkSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_GetChunkSize_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000496C File Offset: 0x00002B6C
		[CallerCount(0)]
		public unsafe int GetChunkSizeInProbeCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_GetChunkSizeInProbeCount_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000049BC File Offset: 0x00002BBC
		[CallerCount(0)]
		public unsafe int GetPoolWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_GetPoolWidth_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004A0C File Offset: 0x00002C0C
		[CallerCount(0)]
		public unsafe int GetPoolHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_GetPoolHeight_Internal_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004A5C File Offset: 0x00002C5C
		[CallerCount(0)]
		public unsafe Vector3Int GetPoolDimensions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_GetPoolDimensions_Internal_Vector3Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004AAC File Offset: 0x00002CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921881, XrefRangeEnd = 921888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetRuntimeResources(ref ProbeReferenceVolume.RuntimeResources rr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(rr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004B08 File Offset: 0x00002D08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921888, XrefRangeEnd = 921891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_Clear_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004B4C File Offset: 0x00002D4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 921901, RefRangeEnd = 921902, XrefRangeStart = 921891, XrefRangeEnd = 921901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Allocate(int numberOfBrickChunks, List<ProbeBrickPool.BrickChunkAlloc> outAllocations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numberOfBrickChunks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outAllocations);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_Allocate_Internal_Void_Int32_List_1_BrickChunkAlloc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004BB8 File Offset: 0x00002DB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 921919, RefRangeEnd = 921921, XrefRangeStart = 921902, XrefRangeEnd = 921919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Deallocate(List<ProbeBrickPool.BrickChunkAlloc> allocations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(allocations);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_Deallocate_Internal_Void_List_1_BrickChunkAlloc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004C14 File Offset: 0x00002E14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 921940, RefRangeEnd = 921941, XrefRangeStart = 921921, XrefRangeEnd = 921940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(ProbeBrickPool.DataLocation source, List<ProbeBrickPool.BrickChunkAlloc> srcLocations, List<ProbeBrickPool.BrickChunkAlloc> dstLocations, ProbeVolumeSHBands bands)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(srcLocations);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dstLocations);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bands;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_Update_Internal_Void_DataLocation_List_1_BrickChunkAlloc_List_1_BrickChunkAlloc_ProbeVolumeSHBands_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004CB8 File Offset: 0x00002EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 921941, XrefRangeEnd = 921942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3Int ProbeCountToDataLocSize(int numProbes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numProbes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_ProbeCountToDataLocSize_Private_Static_Vector3Int_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004D0C File Offset: 0x00002F0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 921977, RefRangeEnd = 921982, XrefRangeStart = 921942, XrefRangeEnd = 921977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ProbeBrickPool.DataLocation CreateDataLocation(int numProbes, bool compressed, ProbeVolumeSHBands bands, out int allocatedBytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref numProbes;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compressed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bands;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &allocatedBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_CreateDataLocation_Public_Static_DataLocation_Int32_Boolean_ProbeVolumeSHBands_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ProbeBrickPool.DataLocation(intPtr);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004D94 File Offset: 0x00002F94
		[CallerCount(0)]
		public unsafe static void SetPixel(ref Il2CppStructArray<Color> data, int x, int y, int z, int dataLocWidth, int dataLocHeight, Color value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLocWidth;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLocHeight;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_SetPixel_Private_Static_Void_byref_Il2CppStructArray_1_Color_Int32_Int32_Int32_Int32_Int32_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004E54 File Offset: 0x00003054
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 922041, RefRangeEnd = 922042, XrefRangeStart = 921982, XrefRangeEnd = 922041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillDataLocation(ref ProbeBrickPool.DataLocation loc, Il2CppStructArray<SphericalHarmonicsL2> shl2, ProbeVolumeSHBands bands)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(loc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shl2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bands;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_FillDataLocation_Public_Static_Void_byref_DataLocation_Il2CppStructArray_1_SphericalHarmonicsL2_ProbeVolumeSHBands_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004ECC File Offset: 0x000030CC
		[CallerCount(0)]
		public unsafe void DerivePoolSizeFromBudget(int allocationSize, ProbeVolumeTextureMemoryBudget memoryBudget, out int width, out int height, out int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocationSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memoryBudget;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &depth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_DerivePoolSizeFromBudget_Private_Void_Int32_ProbeVolumeTextureMemoryBudget_byref_Int32_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004F70 File Offset: 0x00003170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 922042, XrefRangeEnd = 922043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004FB4 File Offset: 0x000031B4
		// Note: this type is marked as 'beforefieldinit'.
		static ProbeBrickPool()
		{
			Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering", "ProbeBrickPool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr);
			ProbeBrickPool.NativeFieldInfoPtr_kBrickCellCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "kBrickCellCount");
			ProbeBrickPool.NativeFieldInfoPtr_kBrickProbeCountPerDim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "kBrickProbeCountPerDim");
			ProbeBrickPool.NativeFieldInfoPtr_kBrickProbeCountTotal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "kBrickProbeCountTotal");
			ProbeBrickPool.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "<estimatedVMemCost>k__BackingField");
			ProbeBrickPool.NativeFieldInfoPtr_kMaxPoolWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "kMaxPoolWidth");
			ProbeBrickPool.NativeFieldInfoPtr_m_AllocationSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "m_AllocationSize");
			ProbeBrickPool.NativeFieldInfoPtr_m_MemoryBudget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "m_MemoryBudget");
			ProbeBrickPool.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "m_Pool");
			ProbeBrickPool.NativeFieldInfoPtr_m_NextFreeChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "m_NextFreeChunk");
			ProbeBrickPool.NativeFieldInfoPtr_m_FreeList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "m_FreeList");
			ProbeBrickPool.NativeFieldInfoPtr_m_SHBands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "m_SHBands");
			ProbeBrickPool.NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663350);
			ProbeBrickPool.NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663351);
			ProbeBrickPool.NativeMethodInfoPtr__ctor_Internal_Void_Int32_ProbeVolumeTextureMemoryBudget_ProbeVolumeSHBands_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663352);
			ProbeBrickPool.NativeMethodInfoPtr_EnsureTextureValidity_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663353);
			ProbeBrickPool.NativeMethodInfoPtr_GetChunkSize_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663354);
			ProbeBrickPool.NativeMethodInfoPtr_GetChunkSizeInProbeCount_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663355);
			ProbeBrickPool.NativeMethodInfoPtr_GetPoolWidth_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663356);
			ProbeBrickPool.NativeMethodInfoPtr_GetPoolHeight_Internal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663357);
			ProbeBrickPool.NativeMethodInfoPtr_GetPoolDimensions_Internal_Vector3Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663358);
			ProbeBrickPool.NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663359);
			ProbeBrickPool.NativeMethodInfoPtr_Clear_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663360);
			ProbeBrickPool.NativeMethodInfoPtr_Allocate_Internal_Void_Int32_List_1_BrickChunkAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663361);
			ProbeBrickPool.NativeMethodInfoPtr_Deallocate_Internal_Void_List_1_BrickChunkAlloc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663362);
			ProbeBrickPool.NativeMethodInfoPtr_Update_Internal_Void_DataLocation_List_1_BrickChunkAlloc_List_1_BrickChunkAlloc_ProbeVolumeSHBands_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663363);
			ProbeBrickPool.NativeMethodInfoPtr_ProbeCountToDataLocSize_Private_Static_Vector3Int_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663364);
			ProbeBrickPool.NativeMethodInfoPtr_CreateDataLocation_Public_Static_DataLocation_Int32_Boolean_ProbeVolumeSHBands_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663365);
			ProbeBrickPool.NativeMethodInfoPtr_SetPixel_Private_Static_Void_byref_Il2CppStructArray_1_Color_Int32_Int32_Int32_Int32_Int32_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663366);
			ProbeBrickPool.NativeMethodInfoPtr_FillDataLocation_Public_Static_Void_byref_DataLocation_Il2CppStructArray_1_SphericalHarmonicsL2_ProbeVolumeSHBands_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663367);
			ProbeBrickPool.NativeMethodInfoPtr_DerivePoolSizeFromBudget_Private_Void_Int32_ProbeVolumeTextureMemoryBudget_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663368);
			ProbeBrickPool.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, 100663369);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public ProbeBrickPool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00005250 File Offset: 0x00003450
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x0000526E File Offset: 0x0000346E
		public unsafe static int kBrickCellCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeBrickPool.NativeFieldInfoPtr_kBrickCellCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeBrickPool.NativeFieldInfoPtr_kBrickCellCount, (void*)(&value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005280 File Offset: 0x00003480
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000529E File Offset: 0x0000349E
		public unsafe static int kBrickProbeCountPerDim
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeBrickPool.NativeFieldInfoPtr_kBrickProbeCountPerDim, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeBrickPool.NativeFieldInfoPtr_kBrickProbeCountPerDim, (void*)(&value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AA RID: 170 RVA: 0x000052B0 File Offset: 0x000034B0
		// (set) Token: 0x060000AB RID: 171 RVA: 0x000052CE File Offset: 0x000034CE
		public unsafe static int kBrickProbeCountTotal
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeBrickPool.NativeFieldInfoPtr_kBrickProbeCountTotal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeBrickPool.NativeFieldInfoPtr_kBrickProbeCountTotal, (void*)(&value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000052E0 File Offset: 0x000034E0
		// (set) Token: 0x060000AD RID: 173 RVA: 0x00005308 File Offset: 0x00003508
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000532C File Offset: 0x0000352C
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000534A File Offset: 0x0000354A
		public unsafe static int kMaxPoolWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ProbeBrickPool.NativeFieldInfoPtr_kMaxPoolWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ProbeBrickPool.NativeFieldInfoPtr_kMaxPoolWidth, (void*)(&value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x0000535C File Offset: 0x0000355C
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00005384 File Offset: 0x00003584
		public unsafe int m_AllocationSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_AllocationSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_AllocationSize)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000053A8 File Offset: 0x000035A8
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000053D0 File Offset: 0x000035D0
		public unsafe ProbeVolumeTextureMemoryBudget m_MemoryBudget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_MemoryBudget);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_MemoryBudget)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000053F4 File Offset: 0x000035F4
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x00005426 File Offset: 0x00003626
		public ProbeBrickPool.DataLocation m_Pool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_Pool);
				return new ProbeBrickPool.DataLocation(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_Pool), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x0000545C File Offset: 0x0000365C
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00005484 File Offset: 0x00003684
		public unsafe ProbeBrickPool.BrickChunkAlloc m_NextFreeChunk
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_NextFreeChunk);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_NextFreeChunk)) = value;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000054A8 File Offset: 0x000036A8
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000054DC File Offset: 0x000036DC
		public unsafe Stack<ProbeBrickPool.BrickChunkAlloc> m_FreeList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_FreeList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stack<ProbeBrickPool.BrickChunkAlloc>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_FreeList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00005504 File Offset: 0x00003704
		// (set) Token: 0x060000BB RID: 187 RVA: 0x0000552C File Offset: 0x0000372C
		public unsafe ProbeVolumeSHBands m_SHBands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_SHBands);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.NativeFieldInfoPtr_m_SHBands)) = value;
			}
		}

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_kBrickCellCount;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_kBrickProbeCountPerDim;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_kBrickProbeCountTotal;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_kMaxPoolWidth;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocationSize;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_m_MemoryBudget;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_m_NextFreeChunk;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_m_FreeList;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_m_SHBands;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_estimatedVMemCost_Internal_get_Int32_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_set_estimatedVMemCost_Private_set_Void_Int32_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_ProbeVolumeTextureMemoryBudget_ProbeVolumeSHBands_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_EnsureTextureValidity_Internal_Void_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_GetChunkSize_Internal_Int32_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_GetChunkSizeInProbeCount_Internal_Int32_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_GetPoolWidth_Internal_Int32_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_GetPoolHeight_Internal_Int32_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_GetPoolDimensions_Internal_Vector3Int_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntimeResources_Internal_Void_byref_RuntimeResources_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Internal_Void_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_Allocate_Internal_Void_Int32_List_1_BrickChunkAlloc_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_Deallocate_Internal_Void_List_1_BrickChunkAlloc_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_Update_Internal_Void_DataLocation_List_1_BrickChunkAlloc_List_1_BrickChunkAlloc_ProbeVolumeSHBands_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_ProbeCountToDataLocSize_Private_Static_Vector3Int_Int32_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_CreateDataLocation_Public_Static_DataLocation_Int32_Boolean_ProbeVolumeSHBands_byref_Int32_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_SetPixel_Private_Static_Void_byref_Il2CppStructArray_1_Color_Int32_Int32_Int32_Int32_Int32_Color_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_FillDataLocation_Public_Static_Void_byref_DataLocation_Il2CppStructArray_1_SphericalHarmonicsL2_ProbeVolumeSHBands_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_DerivePoolSizeFromBudget_Private_Void_Int32_ProbeVolumeTextureMemoryBudget_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;

		// Token: 0x02000011 RID: 17
		[StructLayout(2)]
		public struct BrickChunkAlloc
		{
			// Token: 0x060000BC RID: 188 RVA: 0x00005550 File Offset: 0x00003750
			[CallerCount(0)]
			public unsafe int flattenIndex(int sx, int sy)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sx;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sy;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.BrickChunkAlloc.NativeMethodInfoPtr_flattenIndex_Internal_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000BD RID: 189 RVA: 0x000055B8 File Offset: 0x000037B8
			// Note: this type is marked as 'beforefieldinit'.
			static BrickChunkAlloc()
			{
				Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "BrickChunkAlloc");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr);
				ProbeBrickPool.BrickChunkAlloc.NativeFieldInfoPtr_x = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr, "x");
				ProbeBrickPool.BrickChunkAlloc.NativeFieldInfoPtr_y = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr, "y");
				ProbeBrickPool.BrickChunkAlloc.NativeFieldInfoPtr_z = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr, "z");
				ProbeBrickPool.BrickChunkAlloc.NativeMethodInfoPtr_flattenIndex_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr, 100663370);
			}

			// Token: 0x060000BE RID: 190 RVA: 0x00005633 File Offset: 0x00003833
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProbeBrickPool.BrickChunkAlloc>.NativeClassPtr, ref this));
			}

			// Token: 0x04000091 RID: 145
			private static readonly IntPtr NativeFieldInfoPtr_x;

			// Token: 0x04000092 RID: 146
			private static readonly IntPtr NativeFieldInfoPtr_y;

			// Token: 0x04000093 RID: 147
			private static readonly IntPtr NativeFieldInfoPtr_z;

			// Token: 0x04000094 RID: 148
			private static readonly IntPtr NativeMethodInfoPtr_flattenIndex_Internal_Int32_Int32_Int32_0;

			// Token: 0x04000095 RID: 149
			[FieldOffset(0)]
			public int x;

			// Token: 0x04000096 RID: 150
			[FieldOffset(4)]
			public int y;

			// Token: 0x04000097 RID: 151
			[FieldOffset(8)]
			public int z;
		}

		// Token: 0x02000012 RID: 18
		public sealed class DataLocation : ValueType
		{
			// Token: 0x060000BF RID: 191 RVA: 0x00005648 File Offset: 0x00003848
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 921859, RefRangeEnd = 921864, XrefRangeStart = 921842, XrefRangeEnd = 921859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Cleanup()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProbeBrickPool.DataLocation.NativeMethodInfoPtr_Cleanup_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x00005690 File Offset: 0x00003890
			// Note: this type is marked as 'beforefieldinit'.
			static DataLocation()
			{
				Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ProbeBrickPool>.NativeClassPtr, "DataLocation");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr);
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL0_L1rx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL0_L1rx");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL1_G_ry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL1_G_ry");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL1_B_rz = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL1_B_rz");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL2_0");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL2_1");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL2_2");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "TexL2_3");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "width");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "height");
				ProbeBrickPool.DataLocation.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, "depth");
				ProbeBrickPool.DataLocation.NativeMethodInfoPtr_Cleanup_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr, 100663371);
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x0000415B File Offset: 0x0000235B
			public DataLocation(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x00005797 File Offset: 0x00003997
			public DataLocation()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProbeBrickPool.DataLocation>.NativeClassPtr))
			{
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x000057AC File Offset: 0x000039AC
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x000057E0 File Offset: 0x000039E0
			public unsafe Texture3D TexL0_L1rx
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL0_L1rx);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL0_L1rx), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005808 File Offset: 0x00003A08
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000583C File Offset: 0x00003A3C
			public unsafe Texture3D TexL1_G_ry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL1_G_ry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL1_G_ry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005864 File Offset: 0x00003A64
			// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005898 File Offset: 0x00003A98
			public unsafe Texture3D TexL1_B_rz
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL1_B_rz);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL1_B_rz), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x060000C9 RID: 201 RVA: 0x000058C0 File Offset: 0x00003AC0
			// (set) Token: 0x060000CA RID: 202 RVA: 0x000058F4 File Offset: 0x00003AF4
			public unsafe Texture3D TexL2_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x060000CB RID: 203 RVA: 0x0000591C File Offset: 0x00003B1C
			// (set) Token: 0x060000CC RID: 204 RVA: 0x00005950 File Offset: 0x00003B50
			public unsafe Texture3D TexL2_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x060000CD RID: 205 RVA: 0x00005978 File Offset: 0x00003B78
			// (set) Token: 0x060000CE RID: 206 RVA: 0x000059AC File Offset: 0x00003BAC
			public unsafe Texture3D TexL2_2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x060000CF RID: 207 RVA: 0x000059D4 File Offset: 0x00003BD4
			// (set) Token: 0x060000D0 RID: 208 RVA: 0x00005A08 File Offset: 0x00003C08
			public unsafe Texture3D TexL2_3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture3D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_TexL2_3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005A30 File Offset: 0x00003C30
			// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005A58 File Offset: 0x00003C58
			public unsafe int width
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_width);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_width)) = value;
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005A7C File Offset: 0x00003C7C
			// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005AA4 File Offset: 0x00003CA4
			public unsafe int height
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_height);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_height)) = value;
				}
			}

			// Token: 0x1700003E RID: 62
			// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005AC8 File Offset: 0x00003CC8
			// (set) Token: 0x060000D6 RID: 214 RVA: 0x00005AF0 File Offset: 0x00003CF0
			public unsafe int depth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_depth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProbeBrickPool.DataLocation.NativeFieldInfoPtr_depth)) = value;
				}
			}

			// Token: 0x04000098 RID: 152
			private static readonly IntPtr NativeFieldInfoPtr_TexL0_L1rx;

			// Token: 0x04000099 RID: 153
			private static readonly IntPtr NativeFieldInfoPtr_TexL1_G_ry;

			// Token: 0x0400009A RID: 154
			private static readonly IntPtr NativeFieldInfoPtr_TexL1_B_rz;

			// Token: 0x0400009B RID: 155
			private static readonly IntPtr NativeFieldInfoPtr_TexL2_0;

			// Token: 0x0400009C RID: 156
			private static readonly IntPtr NativeFieldInfoPtr_TexL2_1;

			// Token: 0x0400009D RID: 157
			private static readonly IntPtr NativeFieldInfoPtr_TexL2_2;

			// Token: 0x0400009E RID: 158
			private static readonly IntPtr NativeFieldInfoPtr_TexL2_3;

			// Token: 0x0400009F RID: 159
			private static readonly IntPtr NativeFieldInfoPtr_width;

			// Token: 0x040000A0 RID: 160
			private static readonly IntPtr NativeFieldInfoPtr_height;

			// Token: 0x040000A1 RID: 161
			private static readonly IntPtr NativeFieldInfoPtr_depth;

			// Token: 0x040000A2 RID: 162
			private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Internal_Void_0;
		}
	}
}
