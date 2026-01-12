using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000145 RID: 325
	public static class ShadowUtils : Object
	{
		// Token: 0x06001280 RID: 4736 RVA: 0x000537D4 File Offset: 0x000519D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736270, XrefRangeEnd = 736274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ExtractDirectionalLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowLightIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cascadeIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowmapWidth;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowmapHeight;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowResolution;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowNearPlane;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cascadeSplitDistance;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSliceData;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_ExtractDirectionalLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_Int32_Int32_Int32_Int32_Single_byref_Vector4_byref_ShadowSliceData_byref_Matrix4x4_byref_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00053908 File Offset: 0x00051B08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736289, RefRangeEnd = 736291, XrefRangeStart = 736274, XrefRangeEnd = 736289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ExtractDirectionalLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, int cascadeIndex, int shadowmapWidth, int shadowmapHeight, int shadowResolution, float shadowNearPlane, out Vector4 cascadeSplitDistance, out ShadowSliceData shadowSliceData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowLightIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cascadeIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowmapWidth;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowmapHeight;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowResolution;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowNearPlane;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cascadeSplitDistance;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSliceData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_ExtractDirectionalLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_Int32_Int32_Int32_Int32_Single_byref_Vector4_byref_ShadowSliceData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00053A14 File Offset: 0x00051C14
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736296, RefRangeEnd = 736297, XrefRangeStart = 736291, XrefRangeEnd = 736296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ExtractSpotLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, out Matrix4x4 shadowMatrix, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData splitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowLightIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowMatrix;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &splitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_ExtractSpotLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00053AE4 File Offset: 0x00051CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736302, RefRangeEnd = 736303, XrefRangeStart = 736297, XrefRangeEnd = 736302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ExtractPointLightMatrix(ref CullingResults cullResults, ref ShadowData shadowData, int shadowLightIndex, CubemapFace cubemapFace, float fovBias, out Matrix4x4 shadowMatrix, out Matrix4x4 viewMatrix, out Matrix4x4 projMatrix, out ShadowSplitData splitData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &cullResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowLightIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cubemapFace;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fovBias;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowMatrix;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &viewMatrix;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &projMatrix;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &splitData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_ExtractPointLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00053BDC File Offset: 0x00051DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736317, RefRangeEnd = 736318, XrefRangeStart = 736303, XrefRangeEnd = 736317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderShadowSlice(CommandBuffer cmd, ref ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref ShadowDrawingSettings settings, Matrix4x4 proj, Matrix4x4 view)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSliceData;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &settings;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref proj;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_RenderShadowSlice_Public_Static_Void_CommandBuffer_byref_ScriptableRenderContext_byref_ShadowSliceData_byref_ShadowDrawingSettings_Matrix4x4_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00053C88 File Offset: 0x00051E88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736335, RefRangeEnd = 736336, XrefRangeStart = 736318, XrefRangeEnd = 736335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderShadowSlice(CommandBuffer cmd, ref ScriptableRenderContext context, ref ShadowSliceData shadowSliceData, ref ShadowDrawingSettings settings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &context;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowSliceData;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &settings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_RenderShadowSlice_Public_Static_Void_CommandBuffer_byref_ScriptableRenderContext_byref_ShadowSliceData_byref_ShadowDrawingSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00053D10 File Offset: 0x00051F10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736336, RefRangeEnd = 736337, XrefRangeStart = 736336, XrefRangeEnd = 736336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMaxTileResolutionInAtlas(int atlasWidth, int atlasHeight, int tileCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref atlasWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasHeight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_GetMaxTileResolutionInAtlas_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00053D8C File Offset: 0x00051F8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736337, XrefRangeEnd = 736340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ApplySliceTransform(ref ShadowSliceData shadowSliceData, int atlasWidth, int atlasHeight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &shadowSliceData;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref atlasHeight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_ApplySliceTransform_Public_Static_Void_byref_ShadowSliceData_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00053DF8 File Offset: 0x00051FF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736384, RefRangeEnd = 736386, XrefRangeStart = 736340, XrefRangeEnd = 736384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetShadowBias(ref VisibleLight shadowLight, int shadowLightIndex, ref ShadowData shadowData, Matrix4x4 lightProjectionMatrix, float shadowResolution)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &shadowLight;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowLightIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(shadowData);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightProjectionMatrix;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowResolution;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_GetShadowBias_Public_Static_Vector4_byref_VisibleLight_Int32_byref_ShadowData_Matrix4x4_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00053EA0 File Offset: 0x000520A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736386, RefRangeEnd = 736388, XrefRangeStart = 736386, XrefRangeEnd = 736386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetScaleAndBiasForLinearDistanceFade(float fadeDistance, float border, out float scale, out float bias)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fadeDistance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref border;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_GetScaleAndBiasForLinearDistanceFade_Internal_Static_Void_Single_Single_byref_Single_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00053F20 File Offset: 0x00052120
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736401, RefRangeEnd = 736403, XrefRangeStart = 736388, XrefRangeEnd = 736401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupShadowCasterConstantBuffer(CommandBuffer cmd, ref VisibleLight shadowLight, Vector4 shadowBias)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &shadowLight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shadowBias;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_SetupShadowCasterConstantBuffer_Public_Static_Void_CommandBuffer_byref_VisibleLight_Vector4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00053F94 File Offset: 0x00052194
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 736420, RefRangeEnd = 736425, XrefRangeStart = 736403, XrefRangeEnd = 736420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTexture GetTemporaryShadowTexture(int width, int height, int bits)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_GetTemporaryShadowTexture_Public_Static_RenderTexture_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr3) : null;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00054014 File Offset: 0x00052214
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 736430, RefRangeEnd = 736433, XrefRangeStart = 736425, XrefRangeEnd = 736430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 GetShadowTransform(Matrix4x4 proj, Matrix4x4 view)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref proj;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref view;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowUtils.NativeMethodInfoPtr_GetShadowTransform_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0005407C File Offset: 0x0005227C
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowUtils()
		{
			Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowUtils");
			ShadowUtils.NativeFieldInfoPtr_m_ForceShadowPointSampling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, "m_ForceShadowPointSampling");
			ShadowUtils.NativeMethodInfoPtr_ExtractDirectionalLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_Int32_Int32_Int32_Int32_Single_byref_Vector4_byref_ShadowSliceData_byref_Matrix4x4_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665054);
			ShadowUtils.NativeMethodInfoPtr_ExtractDirectionalLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_Int32_Int32_Int32_Int32_Single_byref_Vector4_byref_ShadowSliceData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665055);
			ShadowUtils.NativeMethodInfoPtr_ExtractSpotLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665056);
			ShadowUtils.NativeMethodInfoPtr_ExtractPointLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665057);
			ShadowUtils.NativeMethodInfoPtr_RenderShadowSlice_Public_Static_Void_CommandBuffer_byref_ScriptableRenderContext_byref_ShadowSliceData_byref_ShadowDrawingSettings_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665058);
			ShadowUtils.NativeMethodInfoPtr_RenderShadowSlice_Public_Static_Void_CommandBuffer_byref_ScriptableRenderContext_byref_ShadowSliceData_byref_ShadowDrawingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665059);
			ShadowUtils.NativeMethodInfoPtr_GetMaxTileResolutionInAtlas_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665060);
			ShadowUtils.NativeMethodInfoPtr_ApplySliceTransform_Public_Static_Void_byref_ShadowSliceData_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665061);
			ShadowUtils.NativeMethodInfoPtr_GetShadowBias_Public_Static_Vector4_byref_VisibleLight_Int32_byref_ShadowData_Matrix4x4_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665062);
			ShadowUtils.NativeMethodInfoPtr_GetScaleAndBiasForLinearDistanceFade_Internal_Static_Void_Single_Single_byref_Single_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665063);
			ShadowUtils.NativeMethodInfoPtr_SetupShadowCasterConstantBuffer_Public_Static_Void_CommandBuffer_byref_VisibleLight_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665064);
			ShadowUtils.NativeMethodInfoPtr_GetTemporaryShadowTexture_Public_Static_RenderTexture_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665065);
			ShadowUtils.NativeMethodInfoPtr_GetShadowTransform_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowUtils>.NativeClassPtr, 100665066);
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ShadowUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x000541BC File Offset: 0x000523BC
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x000541DA File Offset: 0x000523DA
		public unsafe static bool m_ForceShadowPointSampling
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ShadowUtils.NativeFieldInfoPtr_m_ForceShadowPointSampling, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowUtils.NativeFieldInfoPtr_m_ForceShadowPointSampling, (void*)(&value));
			}
		}

		// Token: 0x04000D4E RID: 3406
		private static readonly IntPtr NativeFieldInfoPtr_m_ForceShadowPointSampling;

		// Token: 0x04000D4F RID: 3407
		private static readonly IntPtr NativeMethodInfoPtr_ExtractDirectionalLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_Int32_Int32_Int32_Int32_Single_byref_Vector4_byref_ShadowSliceData_byref_Matrix4x4_byref_Matrix4x4_0;

		// Token: 0x04000D50 RID: 3408
		private static readonly IntPtr NativeMethodInfoPtr_ExtractDirectionalLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_Int32_Int32_Int32_Int32_Single_byref_Vector4_byref_ShadowSliceData_0;

		// Token: 0x04000D51 RID: 3409
		private static readonly IntPtr NativeMethodInfoPtr_ExtractSpotLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04000D52 RID: 3410
		private static readonly IntPtr NativeMethodInfoPtr_ExtractPointLightMatrix_Public_Static_Boolean_byref_CullingResults_byref_ShadowData_Int32_CubemapFace_Single_byref_Matrix4x4_byref_Matrix4x4_byref_Matrix4x4_byref_ShadowSplitData_0;

		// Token: 0x04000D53 RID: 3411
		private static readonly IntPtr NativeMethodInfoPtr_RenderShadowSlice_Public_Static_Void_CommandBuffer_byref_ScriptableRenderContext_byref_ShadowSliceData_byref_ShadowDrawingSettings_Matrix4x4_Matrix4x4_0;

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeMethodInfoPtr_RenderShadowSlice_Public_Static_Void_CommandBuffer_byref_ScriptableRenderContext_byref_ShadowSliceData_byref_ShadowDrawingSettings_0;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxTileResolutionInAtlas_Public_Static_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr_ApplySliceTransform_Public_Static_Void_byref_ShadowSliceData_Int32_Int32_0;

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowBias_Public_Static_Vector4_byref_VisibleLight_Int32_byref_ShadowData_Matrix4x4_Single_0;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeMethodInfoPtr_GetScaleAndBiasForLinearDistanceFade_Internal_Static_Void_Single_Single_byref_Single_byref_Single_0;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeMethodInfoPtr_SetupShadowCasterConstantBuffer_Public_Static_Void_CommandBuffer_byref_VisibleLight_Vector4_0;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeMethodInfoPtr_GetTemporaryShadowTexture_Public_Static_RenderTexture_Int32_Int32_Int32_0;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowTransform_Private_Static_Matrix4x4_Matrix4x4_Matrix4x4_0;
	}
}
