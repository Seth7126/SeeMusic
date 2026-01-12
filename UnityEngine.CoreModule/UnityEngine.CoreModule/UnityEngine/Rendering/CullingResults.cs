using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Collections;

namespace UnityEngine.Rendering
{
	// Token: 0x020008D7 RID: 2263
	[StructLayout(2)]
	public struct CullingResults
	{
		// Token: 0x06002E7B RID: 11899 RVA: 0x000945D4 File Offset: 0x000927D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843360, XrefRangeEnd = 843362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLightIndexCount(IntPtr cullingResultsPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetLightIndexCount_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E7C RID: 11900 RVA: 0x00094628 File Offset: 0x00092828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843362, XrefRangeEnd = 843364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetReflectionProbeIndexCount(IntPtr cullingResultsPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetReflectionProbeIndexCount_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x0009467C File Offset: 0x0009287C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843364, XrefRangeEnd = 843366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillLightAndReflectionProbeIndices(IntPtr cullingResultsPtr, ComputeBuffer computeBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(computeBuffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_FillLightAndReflectionProbeIndices_Private_Static_Void_IntPtr_ComputeBuffer_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x000946DC File Offset: 0x000928DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843366, XrefRangeEnd = 843368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetLightIndexMapSize(IntPtr cullingResultsPtr)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetLightIndexMapSize_Private_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x00094730 File Offset: 0x00092930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843368, XrefRangeEnd = 843370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillLightIndexMap(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexMapPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexMapSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_FillLightIndexMap_Private_Static_Void_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x0009479C File Offset: 0x0009299C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843370, XrefRangeEnd = 843372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLightIndexMap(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexMapPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexMapSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_SetLightIndexMap_Private_Static_Void_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x00094808 File Offset: 0x00092A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843372, XrefRangeEnd = 843374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetShadowCasterBounds(IntPtr cullingResultsPtr, int lightIndex, out Bounds bounds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetShadowCasterBounds_Private_Static_Boolean_IntPtr_Int32_byref_Bounds_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x00094884 File Offset: 0x00092A84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843374, XrefRangeEnd = 843376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ComputeSpotShadowMatricesAndCullingPrimitives(IntPtr cullingResultsPtr, int activeLightIndex, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activeLightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputeSpotShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x00094928 File Offset: 0x00092B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843376, XrefRangeEnd = 843378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ComputePointShadowMatricesAndCullingPrimitives(IntPtr cullingResultsPtr, int activeLightIndex, CubemapFace cubemapFace, float fovBias, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activeLightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fovBias;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputePointShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000949F0 File Offset: 0x00092BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843378, XrefRangeEnd = 843380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ComputeDirectionalShadowMatricesAndCullingPrimitives(IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activeLightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitRatio;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowResolution;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowNearPlaneOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_Int32_Int32_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x00094AF4 File Offset: 0x00092CF4
		public unsafe Unity.Collections.NativeArray<VisibleLight> visibleLights
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843383, RefRangeEnd = 843384, XrefRangeStart = 843380, XrefRangeEnd = 843383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_get_visibleLights_Public_get_NativeArray_1_VisibleLight_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Unity.Collections.NativeArray<VisibleLight>(intPtr);
			}
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x00094B30 File Offset: 0x00092D30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843384, RefRangeEnd = 843385, XrefRangeStart = 843384, XrefRangeEnd = 843384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Unity.Collections.NativeArray<T> GetNativeArray<T>(void* dataPointer, int length) where T : new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataPointer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.MethodInfoStoreGeneric_GetNativeArray_Private_NativeArray_1_T_ptr_Void_Int32_0<T>.Pointer, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Unity.Collections.NativeArray<T>(intPtr);
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x00094B98 File Offset: 0x00092D98
		public unsafe int lightAndReflectionProbeIndexCount
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 843389, RefRangeEnd = 843392, XrefRangeStart = 843385, XrefRangeEnd = 843389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_get_lightAndReflectionProbeIndexCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x00094BDC File Offset: 0x00092DDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843394, RefRangeEnd = 843396, XrefRangeStart = 843392, XrefRangeEnd = 843394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillLightAndReflectionProbeIndices(ComputeBuffer computeBuffer)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(computeBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_FillLightAndReflectionProbeIndices_Public_Void_ComputeBuffer_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x00094C28 File Offset: 0x00092E28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843407, RefRangeEnd = 843409, XrefRangeStart = 843396, XrefRangeEnd = 843407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Unity.Collections.NativeArray<int> GetLightIndexMap(Unity.Collections.Allocator allocator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref allocator;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetLightIndexMap_Public_NativeArray_1_Int32_Allocator_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Unity.Collections.NativeArray<int>(intPtr);
			}
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x00094C78 File Offset: 0x00092E78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843415, RefRangeEnd = 843417, XrefRangeStart = 843409, XrefRangeEnd = 843415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLightIndexMap(Unity.Collections.NativeArray<int> lightIndexMap)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lightIndexMap));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_SetLightIndexMap_Public_Void_NativeArray_1_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x00094CC8 File Offset: 0x00092EC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843419, RefRangeEnd = 843421, XrefRangeStart = 843417, XrefRangeEnd = 843419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetShadowCasterBounds(int lightIndex, out Bounds outBounds)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lightIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &outBounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetShadowCasterBounds_Public_Boolean_Int32_byref_Bounds_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x00094D30 File Offset: 0x00092F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843423, RefRangeEnd = 843424, XrefRangeStart = 843421, XrefRangeEnd = 843423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ComputeSpotShadowMatricesAndCullingPrimitives(int activeLightIndex, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeLightIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputeSpotShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x00094DC0 File Offset: 0x00092FC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843426, RefRangeEnd = 843427, XrefRangeStart = 843424, XrefRangeEnd = 843426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ComputePointShadowMatricesAndCullingPrimitives(int activeLightIndex, CubemapFace cubemapFace, float fovBias, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeLightIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fovBias;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputePointShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x00094E78 File Offset: 0x00093078
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843429, RefRangeEnd = 843430, XrefRangeStart = 843427, XrefRangeEnd = 843429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ComputeDirectionalShadowMatricesAndCullingPrimitives(int activeLightIndex, int splitIndex, int splitCount, Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref activeLightIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitRatio;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowResolution;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowNearPlaneOffset;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_Int32_Int32_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x00094F68 File Offset: 0x00093168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843430, XrefRangeEnd = 843434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CullingResults other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CullingResults_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E90 RID: 11920 RVA: 0x00094FBC File Offset: 0x000931BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843434, XrefRangeEnd = 843441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E91 RID: 11921 RVA: 0x00095014 File Offset: 0x00093214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843441, XrefRangeEnd = 843442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E92 RID: 11922 RVA: 0x00095058 File Offset: 0x00093258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843442, XrefRangeEnd = 843444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected(IntPtr cullingResultsPtr, int activeLightIndex, int splitIndex, int splitCount, ref Vector3 splitRatio, int shadowResolution, float shadowNearPlaneOffset, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData shadowSplitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResultsPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref activeLightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref splitCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &splitRatio;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowResolution;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowNearPlaneOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSplitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingResults.NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected_Private_Static_Boolean_IntPtr_Int32_Int32_Int32_byref_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E93 RID: 11923 RVA: 0x0009515C File Offset: 0x0009335C
		// Note: this type is marked as 'beforefieldinit'.
		static CullingResults()
		{
			Il2CppClassPointerStore<CullingResults>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "CullingResults");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CullingResults>.NativeClassPtr);
			CullingResults.NativeFieldInfoPtr_ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, "ptr");
			CullingResults.NativeFieldInfoPtr_m_AllocationInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, "m_AllocationInfo");
			CullingResults.NativeMethodInfoPtr_GetLightIndexCount_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666637);
			CullingResults.NativeMethodInfoPtr_GetReflectionProbeIndexCount_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666638);
			CullingResults.NativeMethodInfoPtr_FillLightAndReflectionProbeIndices_Private_Static_Void_IntPtr_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666639);
			CullingResults.NativeMethodInfoPtr_GetLightIndexMapSize_Private_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666640);
			CullingResults.NativeMethodInfoPtr_FillLightIndexMap_Private_Static_Void_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666641);
			CullingResults.NativeMethodInfoPtr_SetLightIndexMap_Private_Static_Void_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666642);
			CullingResults.NativeMethodInfoPtr_GetShadowCasterBounds_Private_Static_Boolean_IntPtr_Int32_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666643);
			CullingResults.NativeMethodInfoPtr_ComputeSpotShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666644);
			CullingResults.NativeMethodInfoPtr_ComputePointShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666645);
			CullingResults.NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_Int32_Int32_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666646);
			CullingResults.NativeMethodInfoPtr_get_visibleLights_Public_get_NativeArray_1_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666647);
			CullingResults.NativeMethodInfoPtr_GetNativeArray_Private_NativeArray_1_T_ptr_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666648);
			CullingResults.NativeMethodInfoPtr_get_lightAndReflectionProbeIndexCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666649);
			CullingResults.NativeMethodInfoPtr_FillLightAndReflectionProbeIndices_Public_Void_ComputeBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666650);
			CullingResults.NativeMethodInfoPtr_GetLightIndexMap_Public_NativeArray_1_Int32_Allocator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666651);
			CullingResults.NativeMethodInfoPtr_SetLightIndexMap_Public_Void_NativeArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666652);
			CullingResults.NativeMethodInfoPtr_GetShadowCasterBounds_Public_Boolean_Int32_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666653);
			CullingResults.NativeMethodInfoPtr_ComputeSpotShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666654);
			CullingResults.NativeMethodInfoPtr_ComputePointShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666655);
			CullingResults.NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_Int32_Int32_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666656);
			CullingResults.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CullingResults_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666657);
			CullingResults.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666658);
			CullingResults.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666659);
			CullingResults.NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected_Private_Static_Boolean_IntPtr_Int32_Int32_Int32_byref_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, 100666660);
			CullingResults.FillLightAndReflectionProbeIndicesGraphicsBufferDelegateField = IL2CPP.ResolveICall<CullingResults.FillLightAndReflectionProbeIndicesGraphicsBufferDelegate>("UnityEngine.Rendering.CullingResults::FillLightAndReflectionProbeIndicesGraphicsBuffer");
			CullingResults.GetReflectionProbeIndexMapSizeDelegateField = IL2CPP.ResolveICall<CullingResults.GetReflectionProbeIndexMapSizeDelegate>("UnityEngine.Rendering.CullingResults::GetReflectionProbeIndexMapSize");
			CullingResults.FillReflectionProbeIndexMapDelegateField = IL2CPP.ResolveICall<CullingResults.FillReflectionProbeIndexMapDelegate>("UnityEngine.Rendering.CullingResults::FillReflectionProbeIndexMap");
			CullingResults.SetReflectionProbeIndexMapDelegateField = IL2CPP.ResolveICall<CullingResults.SetReflectionProbeIndexMapDelegate>("UnityEngine.Rendering.CullingResults::SetReflectionProbeIndexMap");
		}

		// Token: 0x06002E94 RID: 11924 RVA: 0x000953D0 File Offset: 0x000935D0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CullingResults>.NativeClassPtr, ref this));
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002E95 RID: 11925 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<VisibleLight> visibleOffscreenVertexLights
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x06002E96 RID: 11926 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<VisibleReflectionProbe> visibleReflectionProbes
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002E97 RID: 11927 RVA: 0x000953E4 File Offset: 0x000935E4
		public int lightIndexCount
		{
			get
			{
				return CullingResults.GetLightIndexCount(this.ptr);
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06002E98 RID: 11928 RVA: 0x00095404 File Offset: 0x00093604
		public int reflectionProbeIndexCount
		{
			get
			{
				return CullingResults.GetReflectionProbeIndexCount(this.ptr);
			}
		}

		// Token: 0x06002E99 RID: 11929 RVA: 0x00095421 File Offset: 0x00093621
		public void FillLightAndReflectionProbeIndices(GraphicsBuffer buffer)
		{
			CullingResults.FillLightAndReflectionProbeIndicesGraphicsBuffer(this.ptr, buffer);
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x0000386C File Offset: 0x00001A6C
		public Unity.Collections.NativeArray<int> GetReflectionProbeIndexMap(Unity.Collections.Allocator allocator)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetReflectionProbeIndexMap(Unity.Collections.NativeArray<int> lightIndexMap)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x0000854F File Offset: 0x0000674F
		public void Validate()
		{
		}

		// Token: 0x06002E9D RID: 11933 RVA: 0x00095434 File Offset: 0x00093634
		public static bool operator ==(CullingResults left, CullingResults right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002E9E RID: 11934 RVA: 0x00095450 File Offset: 0x00093650
		public static bool operator !=(CullingResults left, CullingResults right)
		{
			return !left.Equals(right);
		}

		// Token: 0x06002E9F RID: 11935 RVA: 0x0009546D File Offset: 0x0009366D
		public static void FillLightAndReflectionProbeIndicesGraphicsBuffer(IntPtr cullingResultsPtr, GraphicsBuffer buffer)
		{
			CullingResults.FillLightAndReflectionProbeIndicesGraphicsBufferDelegateField(cullingResultsPtr, IL2CPP.Il2CppObjectBaseToPtr(buffer));
		}

		// Token: 0x06002EA0 RID: 11936 RVA: 0x00095486 File Offset: 0x00093686
		public static int GetReflectionProbeIndexMapSize(IntPtr cullingResultsPtr)
		{
			return CullingResults.GetReflectionProbeIndexMapSizeDelegateField(cullingResultsPtr);
		}

		// Token: 0x06002EA1 RID: 11937 RVA: 0x00095496 File Offset: 0x00093696
		public static void FillReflectionProbeIndexMap(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize)
		{
			CullingResults.FillReflectionProbeIndexMapDelegateField(cullingResultsPtr, indexMapPtr, indexMapSize);
		}

		// Token: 0x06002EA2 RID: 11938 RVA: 0x000954AE File Offset: 0x000936AE
		public static void SetReflectionProbeIndexMap(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize)
		{
			CullingResults.SetReflectionProbeIndexMapDelegateField(cullingResultsPtr, indexMapPtr, indexMapSize);
		}

		// Token: 0x04001CCD RID: 7373
		private static readonly IntPtr NativeFieldInfoPtr_ptr;

		// Token: 0x04001CCE RID: 7374
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocationInfo;

		// Token: 0x04001CCF RID: 7375
		private static readonly IntPtr NativeMethodInfoPtr_GetLightIndexCount_Private_Static_Int32_IntPtr_0;

		// Token: 0x04001CD0 RID: 7376
		private static readonly IntPtr NativeMethodInfoPtr_GetReflectionProbeIndexCount_Private_Static_Int32_IntPtr_0;

		// Token: 0x04001CD1 RID: 7377
		private static readonly IntPtr NativeMethodInfoPtr_FillLightAndReflectionProbeIndices_Private_Static_Void_IntPtr_ComputeBuffer_0;

		// Token: 0x04001CD2 RID: 7378
		private static readonly IntPtr NativeMethodInfoPtr_GetLightIndexMapSize_Private_Static_Int32_IntPtr_0;

		// Token: 0x04001CD3 RID: 7379
		private static readonly IntPtr NativeMethodInfoPtr_FillLightIndexMap_Private_Static_Void_IntPtr_IntPtr_Int32_0;

		// Token: 0x04001CD4 RID: 7380
		private static readonly IntPtr NativeMethodInfoPtr_SetLightIndexMap_Private_Static_Void_IntPtr_IntPtr_Int32_0;

		// Token: 0x04001CD5 RID: 7381
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowCasterBounds_Private_Static_Boolean_IntPtr_Int32_byref_Bounds_0;

		// Token: 0x04001CD6 RID: 7382
		private static readonly IntPtr NativeMethodInfoPtr_ComputeSpotShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CD7 RID: 7383
		private static readonly IntPtr NativeMethodInfoPtr_ComputePointShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CD8 RID: 7384
		private static readonly IntPtr NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Private_Static_Boolean_IntPtr_Int32_Int32_Int32_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CD9 RID: 7385
		private static readonly IntPtr NativeMethodInfoPtr_get_visibleLights_Public_get_NativeArray_1_VisibleLight_0;

		// Token: 0x04001CDA RID: 7386
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeArray_Private_NativeArray_1_T_ptr_Void_Int32_0;

		// Token: 0x04001CDB RID: 7387
		private static readonly IntPtr NativeMethodInfoPtr_get_lightAndReflectionProbeIndexCount_Public_get_Int32_0;

		// Token: 0x04001CDC RID: 7388
		private static readonly IntPtr NativeMethodInfoPtr_FillLightAndReflectionProbeIndices_Public_Void_ComputeBuffer_0;

		// Token: 0x04001CDD RID: 7389
		private static readonly IntPtr NativeMethodInfoPtr_GetLightIndexMap_Public_NativeArray_1_Int32_Allocator_0;

		// Token: 0x04001CDE RID: 7390
		private static readonly IntPtr NativeMethodInfoPtr_SetLightIndexMap_Public_Void_NativeArray_1_Int32_0;

		// Token: 0x04001CDF RID: 7391
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowCasterBounds_Public_Boolean_Int32_byref_Bounds_0;

		// Token: 0x04001CE0 RID: 7392
		private static readonly IntPtr NativeMethodInfoPtr_ComputeSpotShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CE1 RID: 7393
		private static readonly IntPtr NativeMethodInfoPtr_ComputePointShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CE2 RID: 7394
		private static readonly IntPtr NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Public_Boolean_Int32_Int32_Int32_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CE3 RID: 7395
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CullingResults_0;

		// Token: 0x04001CE4 RID: 7396
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001CE5 RID: 7397
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001CE6 RID: 7398
		private static readonly IntPtr NativeMethodInfoPtr_ComputeDirectionalShadowMatricesAndCullingPrimitives_Injected_Private_Static_Boolean_IntPtr_Int32_Int32_Int32_byref_Vector3_Int32_Single_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04001CE7 RID: 7399
		[FieldOffset(0)]
		public IntPtr ptr;

		// Token: 0x04001CE8 RID: 7400
		[FieldOffset(8)]
		public IntPtr m_AllocationInfo;

		// Token: 0x04001CE9 RID: 7401
		private static readonly CullingResults.FillLightAndReflectionProbeIndicesGraphicsBufferDelegate FillLightAndReflectionProbeIndicesGraphicsBufferDelegateField;

		// Token: 0x04001CEA RID: 7402
		private static readonly CullingResults.GetReflectionProbeIndexMapSizeDelegate GetReflectionProbeIndexMapSizeDelegateField;

		// Token: 0x04001CEB RID: 7403
		private static readonly CullingResults.FillReflectionProbeIndexMapDelegate FillReflectionProbeIndexMapDelegateField;

		// Token: 0x04001CEC RID: 7404
		private static readonly CullingResults.SetReflectionProbeIndexMapDelegate SetReflectionProbeIndexMapDelegateField;

		// Token: 0x020008D8 RID: 2264
		private sealed class MethodInfoStoreGeneric_GetNativeArray_Private_NativeArray_1_T_ptr_Void_Int32_0<T>
		{
			// Token: 0x04001CED RID: 7405
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CullingResults.NativeMethodInfoPtr_GetNativeArray_Private_NativeArray_1_T_ptr_Void_Int32_0, Il2CppClassPointerStore<CullingResults>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x020008D9 RID: 2265
		// (Invoke) Token: 0x06002EA5 RID: 11941
		private delegate void FillLightAndReflectionProbeIndicesGraphicsBufferDelegate(IntPtr cullingResultsPtr, IntPtr buffer);

		// Token: 0x020008DA RID: 2266
		// (Invoke) Token: 0x06002EA7 RID: 11943
		private delegate int GetReflectionProbeIndexMapSizeDelegate(IntPtr cullingResultsPtr);

		// Token: 0x020008DB RID: 2267
		// (Invoke) Token: 0x06002EA9 RID: 11945
		private delegate void FillReflectionProbeIndexMapDelegate(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize);

		// Token: 0x020008DC RID: 2268
		// (Invoke) Token: 0x06002EAB RID: 11947
		private delegate void SetReflectionProbeIndexMapDelegate(IntPtr cullingResultsPtr, IntPtr indexMapPtr, int indexMapSize);
	}
}
