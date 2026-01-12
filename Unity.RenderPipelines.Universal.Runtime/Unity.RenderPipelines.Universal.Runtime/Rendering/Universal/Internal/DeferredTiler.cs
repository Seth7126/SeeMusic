using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.Internal
{
	// Token: 0x020001AC RID: 428
	public sealed class DeferredTiler : ValueType
	{
		// Token: 0x06001B69 RID: 7017 RVA: 0x00077188 File Offset: 0x00075388
		[CallerCount(0)]
		public unsafe DeferredTiler(int tilePixelWidth, int tilePixelHeight, int avgLightPerTile, int tilerLevel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tilePixelWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tilePixelHeight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avgLightPerTile;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tilerLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001B6A RID: 7018 RVA: 0x00077224 File Offset: 0x00075424
		public unsafe int TilerLevel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TilerLevel_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x0007727C File Offset: 0x0007547C
		public unsafe int TileXCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TileXCount_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001B6C RID: 7020 RVA: 0x000772D4 File Offset: 0x000754D4
		public unsafe int TileYCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TileYCount_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x0007732C File Offset: 0x0007552C
		public unsafe int TilePixelWidth
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TilePixelWidth_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06001B6E RID: 7022 RVA: 0x00077384 File Offset: 0x00075584
		public unsafe int TilePixelHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TilePixelHeight_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06001B6F RID: 7023 RVA: 0x000773DC File Offset: 0x000755DC
		public unsafe int TileHeaderSize
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TileHeaderSize_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06001B70 RID: 7024 RVA: 0x00077434 File Offset: 0x00075634
		public unsafe int MaxLightPerTile
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742968, XrefRangeEnd = 742969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_MaxLightPerTile_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06001B71 RID: 7025 RVA: 0x0007748C File Offset: 0x0007568C
		public unsafe int TileDataCapacity
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 742969, XrefRangeEnd = 742970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TileDataCapacity_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06001B72 RID: 7026 RVA: 0x000774E4 File Offset: 0x000756E4
		public unsafe NativeArray<ushort> Tiles
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_Tiles_Public_get_NativeArray_1_UInt16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<ushort>(intPtr);
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06001B73 RID: 7027 RVA: 0x00077534 File Offset: 0x00075734
		public unsafe NativeArray<uint> TileHeaders
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_get_TileHeaders_Public_get_NativeArray_1_UInt32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new NativeArray<uint>(intPtr);
			}
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00077584 File Offset: 0x00075784
		[CallerCount(0)]
		public unsafe void GetTileOffsetAndCount(int i, int j, out int offset, out int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &offset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_GetTileOffsetAndCount_Public_Void_Int32_Int32_byref_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x00077618 File Offset: 0x00075818
		[CallerCount(0)]
		public unsafe int GetTileHeaderOffset(int i, int j)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref j;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_GetTileHeaderOffset_Public_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B76 RID: 7030 RVA: 0x00077694 File Offset: 0x00075894
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742979, RefRangeEnd = 742980, XrefRangeStart = 742970, XrefRangeEnd = 742979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(int tileDataCapacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tileDataCapacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_Setup_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x000776F0 File Offset: 0x000758F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 742992, RefRangeEnd = 742993, XrefRangeStart = 742980, XrefRangeEnd = 742992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraCleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_OnCameraCleanup_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x00077738 File Offset: 0x00075938
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743000, RefRangeEnd = 743001, XrefRangeStart = 742993, XrefRangeEnd = 743000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PrecomputeTiles(Matrix4x4 proj, bool isOrthographic, int renderWidth, int renderHeight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref proj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isOrthographic;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_PrecomputeTiles_Public_Void_Matrix4x4_Boolean_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x000777CC File Offset: 0x000759CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 743029, RefRangeEnd = 743031, XrefRangeStart = 743001, XrefRangeEnd = 743029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CullFinalLights(ref NativeArray<DeferredTiler.PrePunctualLight> punctualLights, ref NativeArray<ushort> lightIndices, int lightStartIndex, int lightCount, int istart, int iend, int jstart, int jend)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(punctualLights);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightIndices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightStartIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref istart;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iend;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jstart;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jend;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_CullFinalLights_Public_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x000778B8 File Offset: 0x00075AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743031, XrefRangeEnd = 743048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CullIntermediateLights(ref NativeArray<DeferredTiler.PrePunctualLight> punctualLights, ref NativeArray<ushort> lightIndices, int lightStartIndex, int lightCount, int istart, int iend, int jstart, int jend)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(punctualLights);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightIndices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightStartIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref istart;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref iend;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jstart;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jend;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_CullIntermediateLights_Public_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_Int32_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x000779A4 File Offset: 0x00075BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743048, XrefRangeEnd = 743057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int AddTileData(ushort* lightData, ref int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lightData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_AddTileData_Private_Int32_ptr_UInt16_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00077A24 File Offset: 0x00075C24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 743059, RefRangeEnd = 743061, XrefRangeStart = 743057, XrefRangeEnd = 743059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IntersectionLineSphere(float3 centre, float radius, float3 raySource, float3 rayDirection, out float t0, out float t1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref centre;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref raySource;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rayDirection;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t0;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_IntersectionLineSphere_Private_Static_Boolean_float3_Single_float3_float3_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00077AD8 File Offset: 0x00075CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 743073, RefRangeEnd = 743074, XrefRangeStart = 743061, XrefRangeEnd = 743073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Clip(ref PreTile tile, float3 posVS, float radius)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &tile;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posVS;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_Clip_Private_Static_Boolean_byref_PreTile_float3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00077B54 File Offset: 0x00075D54
		[CallerCount(0)]
		public unsafe static DeferredTiler.ClipResult ClipPartial(float4 plane, float4 sidePlaneA, float4 sidePlaneB, float3 posVS, float radius, float radiusSq, ref int insideCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref plane;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sidePlaneA;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sidePlaneB;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref posVS;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radiusSq;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &insideCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_ClipPartial_Private_Static_ClipResult_float4_float4_float4_float3_Single_Single_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00077C1C File Offset: 0x00075E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 743074, XrefRangeEnd = 743075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4 MakePlane(float3 pb, float3 pc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pb;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_MakePlane_Private_Static_float4_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00077C84 File Offset: 0x00075E84
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 743076, RefRangeEnd = 743080, XrefRangeStart = 743075, XrefRangeEnd = 743076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float4 MakePlane(float3 pa, float3 pb, float3 pc)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pa;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pb;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_MakePlane_Private_Static_float4_float3_float3_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00077D00 File Offset: 0x00075F00
		[CallerCount(0)]
		public unsafe static float DistanceToPlane(float4 plane, float3 p)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref plane;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_DistanceToPlane_Private_Static_Single_float4_float3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00077D68 File Offset: 0x00075F68
		[CallerCount(0)]
		public unsafe static float SignedSq(float f)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref f;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_SignedSq_Private_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00077DBC File Offset: 0x00075FBC
		[CallerCount(0)]
		public unsafe static float min2(float a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_min2_Private_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00077E24 File Offset: 0x00076024
		[CallerCount(0)]
		public unsafe static float max2(float a, float b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_max2_Private_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00077E8C File Offset: 0x0007608C
		[CallerCount(0)]
		public unsafe static float max3(float a, float b, float c)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref c;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_max3_Private_Static_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x00077F08 File Offset: 0x00076108
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 743080, RefRangeEnd = 743082, XrefRangeStart = 743080, XrefRangeEnd = 743080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint _f32tof16(float x)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr__f32tof16_Public_Static_UInt32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B87 RID: 7047 RVA: 0x00077F5C File Offset: 0x0007615C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 731012, RefRangeEnd = 731013, XrefRangeStart = 731012, XrefRangeEnd = 731013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Align(int s, int alignment)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alignment;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DeferredTiler.NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00077FC4 File Offset: 0x000761C4
		// Note: this type is marked as 'beforefieldinit'.
		static DeferredTiler()
		{
			Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.Internal", "DeferredTiler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr);
			DeferredTiler.NativeFieldInfoPtr_m_TilePixelWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TilePixelWidth");
			DeferredTiler.NativeFieldInfoPtr_m_TilePixelHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TilePixelHeight");
			DeferredTiler.NativeFieldInfoPtr_m_TileXCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TileXCount");
			DeferredTiler.NativeFieldInfoPtr_m_TileYCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TileYCount");
			DeferredTiler.NativeFieldInfoPtr_m_TileHeaderSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TileHeaderSize");
			DeferredTiler.NativeFieldInfoPtr_m_AvgLightPerTile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_AvgLightPerTile");
			DeferredTiler.NativeFieldInfoPtr_m_TilerLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TilerLevel");
			DeferredTiler.NativeFieldInfoPtr_m_FrustumPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_FrustumPlanes");
			DeferredTiler.NativeFieldInfoPtr_m_IsOrthographic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_IsOrthographic");
			DeferredTiler.NativeFieldInfoPtr_m_Counters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_Counters");
			DeferredTiler.NativeFieldInfoPtr_m_TileData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TileData");
			DeferredTiler.NativeFieldInfoPtr_m_TileHeaders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_TileHeaders");
			DeferredTiler.NativeFieldInfoPtr_m_PreTiles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "m_PreTiles");
			DeferredTiler.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665686);
			DeferredTiler.NativeMethodInfoPtr_get_TilerLevel_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665687);
			DeferredTiler.NativeMethodInfoPtr_get_TileXCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665688);
			DeferredTiler.NativeMethodInfoPtr_get_TileYCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665689);
			DeferredTiler.NativeMethodInfoPtr_get_TilePixelWidth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665690);
			DeferredTiler.NativeMethodInfoPtr_get_TilePixelHeight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665691);
			DeferredTiler.NativeMethodInfoPtr_get_TileHeaderSize_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665692);
			DeferredTiler.NativeMethodInfoPtr_get_MaxLightPerTile_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665693);
			DeferredTiler.NativeMethodInfoPtr_get_TileDataCapacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665694);
			DeferredTiler.NativeMethodInfoPtr_get_Tiles_Public_get_NativeArray_1_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665695);
			DeferredTiler.NativeMethodInfoPtr_get_TileHeaders_Public_get_NativeArray_1_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665696);
			DeferredTiler.NativeMethodInfoPtr_GetTileOffsetAndCount_Public_Void_Int32_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665697);
			DeferredTiler.NativeMethodInfoPtr_GetTileHeaderOffset_Public_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665698);
			DeferredTiler.NativeMethodInfoPtr_Setup_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665699);
			DeferredTiler.NativeMethodInfoPtr_OnCameraCleanup_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665700);
			DeferredTiler.NativeMethodInfoPtr_PrecomputeTiles_Public_Void_Matrix4x4_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665701);
			DeferredTiler.NativeMethodInfoPtr_CullFinalLights_Public_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665702);
			DeferredTiler.NativeMethodInfoPtr_CullIntermediateLights_Public_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665703);
			DeferredTiler.NativeMethodInfoPtr_AddTileData_Private_Int32_ptr_UInt16_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665704);
			DeferredTiler.NativeMethodInfoPtr_IntersectionLineSphere_Private_Static_Boolean_float3_Single_float3_float3_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665705);
			DeferredTiler.NativeMethodInfoPtr_Clip_Private_Static_Boolean_byref_PreTile_float3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665706);
			DeferredTiler.NativeMethodInfoPtr_ClipPartial_Private_Static_ClipResult_float4_float4_float4_float3_Single_Single_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665707);
			DeferredTiler.NativeMethodInfoPtr_MakePlane_Private_Static_float4_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665708);
			DeferredTiler.NativeMethodInfoPtr_MakePlane_Private_Static_float4_float3_float3_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665709);
			DeferredTiler.NativeMethodInfoPtr_DistanceToPlane_Private_Static_Single_float4_float3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665710);
			DeferredTiler.NativeMethodInfoPtr_SignedSq_Private_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665711);
			DeferredTiler.NativeMethodInfoPtr_min2_Private_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665712);
			DeferredTiler.NativeMethodInfoPtr_max2_Private_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665713);
			DeferredTiler.NativeMethodInfoPtr_max3_Private_Static_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665714);
			DeferredTiler.NativeMethodInfoPtr__f32tof16_Public_Static_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665715);
			DeferredTiler.NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, 100665716);
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x0001105C File Offset: 0x0000F25C
		public DeferredTiler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001B8A RID: 7050 RVA: 0x00078364 File Offset: 0x00076564
		public DeferredTiler()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr))
		{
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x00078378 File Offset: 0x00076578
		// (set) Token: 0x06001B8C RID: 7052 RVA: 0x000783A0 File Offset: 0x000765A0
		public unsafe int m_TilePixelWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TilePixelWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TilePixelWidth)) = value;
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x000783C4 File Offset: 0x000765C4
		// (set) Token: 0x06001B8E RID: 7054 RVA: 0x000783EC File Offset: 0x000765EC
		public unsafe int m_TilePixelHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TilePixelHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TilePixelHeight)) = value;
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x00078410 File Offset: 0x00076610
		// (set) Token: 0x06001B90 RID: 7056 RVA: 0x00078438 File Offset: 0x00076638
		public unsafe int m_TileXCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileXCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileXCount)) = value;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x0007845C File Offset: 0x0007665C
		// (set) Token: 0x06001B92 RID: 7058 RVA: 0x00078484 File Offset: 0x00076684
		public unsafe int m_TileYCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileYCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileYCount)) = value;
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x000784A8 File Offset: 0x000766A8
		// (set) Token: 0x06001B94 RID: 7060 RVA: 0x000784D0 File Offset: 0x000766D0
		public unsafe int m_TileHeaderSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileHeaderSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileHeaderSize)) = value;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001B95 RID: 7061 RVA: 0x000784F4 File Offset: 0x000766F4
		// (set) Token: 0x06001B96 RID: 7062 RVA: 0x0007851C File Offset: 0x0007671C
		public unsafe int m_AvgLightPerTile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_AvgLightPerTile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_AvgLightPerTile)) = value;
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x00078540 File Offset: 0x00076740
		// (set) Token: 0x06001B98 RID: 7064 RVA: 0x00078568 File Offset: 0x00076768
		public unsafe int m_TilerLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TilerLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TilerLevel)) = value;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x0007858C File Offset: 0x0007678C
		// (set) Token: 0x06001B9A RID: 7066 RVA: 0x000785B4 File Offset: 0x000767B4
		public unsafe FrustumPlanes m_FrustumPlanes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_FrustumPlanes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_FrustumPlanes)) = value;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x000785D8 File Offset: 0x000767D8
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x00078600 File Offset: 0x00076800
		public unsafe bool m_IsOrthographic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_IsOrthographic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_IsOrthographic)) = value;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x00078624 File Offset: 0x00076824
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x00078656 File Offset: 0x00076856
		public NativeArray<int> m_Counters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_Counters);
				return new NativeArray<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_Counters), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x0007868C File Offset: 0x0007688C
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x000786BE File Offset: 0x000768BE
		public NativeArray<ushort> m_TileData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileData);
				return new NativeArray<ushort>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<ushort>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001BA1 RID: 7073 RVA: 0x000786F4 File Offset: 0x000768F4
		// (set) Token: 0x06001BA2 RID: 7074 RVA: 0x00078726 File Offset: 0x00076926
		public NativeArray<uint> m_TileHeaders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileHeaders);
				return new NativeArray<uint>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_TileHeaders), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<uint>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x0007875C File Offset: 0x0007695C
		// (set) Token: 0x06001BA4 RID: 7076 RVA: 0x0007878E File Offset: 0x0007698E
		public NativeArray<PreTile> m_PreTiles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_PreTiles);
				return new NativeArray<PreTile>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeArray<PreTile>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredTiler.NativeFieldInfoPtr_m_PreTiles), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<NativeArray<PreTile>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400135D RID: 4957
		private static readonly IntPtr NativeFieldInfoPtr_m_TilePixelWidth;

		// Token: 0x0400135E RID: 4958
		private static readonly IntPtr NativeFieldInfoPtr_m_TilePixelHeight;

		// Token: 0x0400135F RID: 4959
		private static readonly IntPtr NativeFieldInfoPtr_m_TileXCount;

		// Token: 0x04001360 RID: 4960
		private static readonly IntPtr NativeFieldInfoPtr_m_TileYCount;

		// Token: 0x04001361 RID: 4961
		private static readonly IntPtr NativeFieldInfoPtr_m_TileHeaderSize;

		// Token: 0x04001362 RID: 4962
		private static readonly IntPtr NativeFieldInfoPtr_m_AvgLightPerTile;

		// Token: 0x04001363 RID: 4963
		private static readonly IntPtr NativeFieldInfoPtr_m_TilerLevel;

		// Token: 0x04001364 RID: 4964
		private static readonly IntPtr NativeFieldInfoPtr_m_FrustumPlanes;

		// Token: 0x04001365 RID: 4965
		private static readonly IntPtr NativeFieldInfoPtr_m_IsOrthographic;

		// Token: 0x04001366 RID: 4966
		private static readonly IntPtr NativeFieldInfoPtr_m_Counters;

		// Token: 0x04001367 RID: 4967
		private static readonly IntPtr NativeFieldInfoPtr_m_TileData;

		// Token: 0x04001368 RID: 4968
		private static readonly IntPtr NativeFieldInfoPtr_m_TileHeaders;

		// Token: 0x04001369 RID: 4969
		private static readonly IntPtr NativeFieldInfoPtr_m_PreTiles;

		// Token: 0x0400136A RID: 4970
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400136B RID: 4971
		private static readonly IntPtr NativeMethodInfoPtr_get_TilerLevel_Public_get_Int32_0;

		// Token: 0x0400136C RID: 4972
		private static readonly IntPtr NativeMethodInfoPtr_get_TileXCount_Public_get_Int32_0;

		// Token: 0x0400136D RID: 4973
		private static readonly IntPtr NativeMethodInfoPtr_get_TileYCount_Public_get_Int32_0;

		// Token: 0x0400136E RID: 4974
		private static readonly IntPtr NativeMethodInfoPtr_get_TilePixelWidth_Public_get_Int32_0;

		// Token: 0x0400136F RID: 4975
		private static readonly IntPtr NativeMethodInfoPtr_get_TilePixelHeight_Public_get_Int32_0;

		// Token: 0x04001370 RID: 4976
		private static readonly IntPtr NativeMethodInfoPtr_get_TileHeaderSize_Public_get_Int32_0;

		// Token: 0x04001371 RID: 4977
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxLightPerTile_Public_get_Int32_0;

		// Token: 0x04001372 RID: 4978
		private static readonly IntPtr NativeMethodInfoPtr_get_TileDataCapacity_Public_get_Int32_0;

		// Token: 0x04001373 RID: 4979
		private static readonly IntPtr NativeMethodInfoPtr_get_Tiles_Public_get_NativeArray_1_UInt16_0;

		// Token: 0x04001374 RID: 4980
		private static readonly IntPtr NativeMethodInfoPtr_get_TileHeaders_Public_get_NativeArray_1_UInt32_0;

		// Token: 0x04001375 RID: 4981
		private static readonly IntPtr NativeMethodInfoPtr_GetTileOffsetAndCount_Public_Void_Int32_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x04001376 RID: 4982
		private static readonly IntPtr NativeMethodInfoPtr_GetTileHeaderOffset_Public_Int32_Int32_Int32_0;

		// Token: 0x04001377 RID: 4983
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_Int32_0;

		// Token: 0x04001378 RID: 4984
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraCleanup_Public_Void_0;

		// Token: 0x04001379 RID: 4985
		private static readonly IntPtr NativeMethodInfoPtr_PrecomputeTiles_Public_Void_Matrix4x4_Boolean_Int32_Int32_0;

		// Token: 0x0400137A RID: 4986
		private static readonly IntPtr NativeMethodInfoPtr_CullFinalLights_Public_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400137B RID: 4987
		private static readonly IntPtr NativeMethodInfoPtr_CullIntermediateLights_Public_Void_byref_NativeArray_1_PrePunctualLight_byref_NativeArray_1_UInt16_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x0400137C RID: 4988
		private static readonly IntPtr NativeMethodInfoPtr_AddTileData_Private_Int32_ptr_UInt16_byref_Int32_0;

		// Token: 0x0400137D RID: 4989
		private static readonly IntPtr NativeMethodInfoPtr_IntersectionLineSphere_Private_Static_Boolean_float3_Single_float3_float3_byref_Single_byref_Single_0;

		// Token: 0x0400137E RID: 4990
		private static readonly IntPtr NativeMethodInfoPtr_Clip_Private_Static_Boolean_byref_PreTile_float3_Single_0;

		// Token: 0x0400137F RID: 4991
		private static readonly IntPtr NativeMethodInfoPtr_ClipPartial_Private_Static_ClipResult_float4_float4_float4_float3_Single_Single_byref_Int32_0;

		// Token: 0x04001380 RID: 4992
		private static readonly IntPtr NativeMethodInfoPtr_MakePlane_Private_Static_float4_float3_float3_0;

		// Token: 0x04001381 RID: 4993
		private static readonly IntPtr NativeMethodInfoPtr_MakePlane_Private_Static_float4_float3_float3_float3_0;

		// Token: 0x04001382 RID: 4994
		private static readonly IntPtr NativeMethodInfoPtr_DistanceToPlane_Private_Static_Single_float4_float3_0;

		// Token: 0x04001383 RID: 4995
		private static readonly IntPtr NativeMethodInfoPtr_SignedSq_Private_Static_Single_Single_0;

		// Token: 0x04001384 RID: 4996
		private static readonly IntPtr NativeMethodInfoPtr_min2_Private_Static_Single_Single_Single_0;

		// Token: 0x04001385 RID: 4997
		private static readonly IntPtr NativeMethodInfoPtr_max2_Private_Static_Single_Single_Single_0;

		// Token: 0x04001386 RID: 4998
		private static readonly IntPtr NativeMethodInfoPtr_max3_Private_Static_Single_Single_Single_Single_0;

		// Token: 0x04001387 RID: 4999
		private static readonly IntPtr NativeMethodInfoPtr__f32tof16_Public_Static_UInt32_Single_0;

		// Token: 0x04001388 RID: 5000
		private static readonly IntPtr NativeMethodInfoPtr_Align_Private_Static_Int32_Int32_Int32_0;

		// Token: 0x020001AD RID: 429
		[StructLayout(2)]
		public struct PrePunctualLight
		{
			// Token: 0x06001BA5 RID: 7077 RVA: 0x000787C4 File Offset: 0x000769C4
			// Note: this type is marked as 'beforefieldinit'.
			static PrePunctualLight()
			{
				Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DeferredTiler>.NativeClassPtr, "PrePunctualLight");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr);
				DeferredTiler.PrePunctualLight.NativeFieldInfoPtr_posVS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr, "posVS");
				DeferredTiler.PrePunctualLight.NativeFieldInfoPtr_radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr, "radius");
				DeferredTiler.PrePunctualLight.NativeFieldInfoPtr_minDist = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr, "minDist");
				DeferredTiler.PrePunctualLight.NativeFieldInfoPtr_screenPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr, "screenPos");
				DeferredTiler.PrePunctualLight.NativeFieldInfoPtr_visLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr, "visLightIndex");
			}

			// Token: 0x06001BA6 RID: 7078 RVA: 0x00078853 File Offset: 0x00076A53
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<DeferredTiler.PrePunctualLight>.NativeClassPtr, ref this));
			}

			// Token: 0x04001389 RID: 5001
			private static readonly IntPtr NativeFieldInfoPtr_posVS;

			// Token: 0x0400138A RID: 5002
			private static readonly IntPtr NativeFieldInfoPtr_radius;

			// Token: 0x0400138B RID: 5003
			private static readonly IntPtr NativeFieldInfoPtr_minDist;

			// Token: 0x0400138C RID: 5004
			private static readonly IntPtr NativeFieldInfoPtr_screenPos;

			// Token: 0x0400138D RID: 5005
			private static readonly IntPtr NativeFieldInfoPtr_visLightIndex;

			// Token: 0x0400138E RID: 5006
			[FieldOffset(0)]
			public float3 posVS;

			// Token: 0x0400138F RID: 5007
			[FieldOffset(12)]
			public float radius;

			// Token: 0x04001390 RID: 5008
			[FieldOffset(16)]
			public float minDist;

			// Token: 0x04001391 RID: 5009
			[FieldOffset(20)]
			public float2 screenPos;

			// Token: 0x04001392 RID: 5010
			[FieldOffset(28)]
			public ushort visLightIndex;
		}

		// Token: 0x020001AE RID: 430
		public enum ClipResult
		{
			// Token: 0x04001394 RID: 5012
			Unknown,
			// Token: 0x04001395 RID: 5013
			In,
			// Token: 0x04001396 RID: 5014
			Out
		}
	}
}
